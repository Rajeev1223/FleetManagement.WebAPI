# Architecture and design decisions

## Components

| Layer | Responsibility |
|---|---|
| Controllers | Bind HTTP requests, enforce role policies, return appropriate HTTP status codes. |
| DTOs | Validate input and keep request contracts separate from stored models. |
| Services | Normalize business identifiers and coordinate repository calls; authentication verifies passwords and issues JWTs. |
| Interfaces | Define contracts so implementation can be substituted in tests. |
| Repositories | Map stored procedure parameters and data-reader rows to typed records. |
| Data | Construct connections and execute parameterized, async ADO.NET commands. |
| Database | Unique keys, data integrity and reusable stored procedures. |
| Middleware | Request logging, HTTPS redirect, authentication/authorization and exception handling. |

```mermaid
sequenceDiagram
    participant Client
    participant Controller
    participant Service
    participant Repo as Repository
    participant SQL as SQL Server
    Client->>Controller: POST /api/vehicles + JWT
    Note over Client,Controller: Authentication and Admin authorization run first
    Controller->>Service: CreateAsync(validated DTO)
    Service->>Repo: CreateAsync(normalized DTO)
    Repo->>SQL: dbo.Vehicle_Create (typed parameters)
    SQL-->>Repo: Inserted row
    Repo-->>Service: Vehicle model
    Service-->>Controller: Vehicle model
    Controller-->>Client: 201 Created + Location
```

## Login sequence

```mermaid
sequenceDiagram
    participant Client
    participant Auth as AuthController
    participant S as AuthService
    participant U as UserRepository
    participant DB as SQL Server
    participant T as TokenService
    Client->>Auth: POST /api/auth/login
    Auth->>S: LoginAsync
    S->>U: FindByEmailAsync
    U->>DB: dbo.User_FindByEmail
    DB-->>U: User + password hash
    U-->>S: AppUser
    Note over S: Verify password with PasswordHasher
    alt Valid credentials
        S->>T: Create(user)
        T-->>S: Signed JWT + expiry
        S-->>Auth: TokenResponse
        Auth-->>Client: 200 OK
    else Invalid credentials
        S-->>Auth: null
        Auth-->>Client: 401 Unauthorized
    end
```

JWT contains the user ID, role, unique token ID, issuer, audience and expiry.
The authentication middleware checks the signature, expected issuer/audience,
algorithm and expiration before authorization uses the role. No password or
connection string is embedded in the token. JWTs are signed, not encrypted.

## Data model

```mermaid
erDiagram
    AppUsers {
        int Id PK
        nvarchar Email UK
        nvarchar PasswordHash
        nvarchar Role
    }
    Vehicles {
        int Id PK
        nvarchar RegistrationNumber UK
        nvarchar MakeModel
        bit IsActive
    }
    Drivers {
        int Id PK
        nvarchar LicenseNumber UK
        nvarchar FullName
        bit IsActive
    }
```

The three tables are independent in this deliberately small sample. There are no
implied or actual foreign-key relationships; real fleets would typically have
a temporal DriverVehicleAssignment entity and tenant scoping.

## Dependency injection

- Singleton: connection factory (holds configuration, never a shared open
  connection), immutable-in-practice JWT configuration and stateless token service.
- Scoped: repository, SQL executor, business services and password hasher.
  One scope per HTTP request; no mutable state is shared across requests.
- Each database operation opens/disposes its own connection. SQL Client connection
  pooling can reuse physical connections without sharing SqlConnection instances.

Interfaces keep the service independent of ADO.NET. The xUnit tests substitute fake
repositories and exercise the actual normalization and authentication logic.

## Trade-offs

- **Layered monolith vs microservices:** one deployable application and one DB simplify
  local development and transactions. Separate independent services only when scale,
  ownership and deployment needs justify it.
- **ADO.NET vs ORM:** stored procedures provide explicit SQL contracts and suit
  existing SQL-heavy systems. Trade-off: more manual parameter mapping and schema
  coordination than EF Core.
- **Offset pagination:** simple and deterministic due to ORDER BY Id. For very large
  changing datasets, keyset pagination may be faster and more stable.
- **JWT:** avoids server-side session state. Revocation/role changes do not take
  immediate effect until token expiry; production needs an identity provider and
  explicit session/revocation policy.
- **DELETE:** physically removes independent demo rows. Production would normally
  enforce references and consider soft delete/auditing and retention rules.

## Security and production evolution

The sample validates DTOs, parameterizes SQL, hashes passwords with ASP.NET Identity,
restricts write operations to Admin, rate-limits login per IP in process, and hides
internal exceptions from HTTP responses. Development-only Swagger and local account
provisioning are deliberate.

For a real application:
- Upgrade the unsupported .NET 8 runtime and review all NuGet dependencies and
  advisories. Run integration, authorization and load tests.
- Replace demo login with a maintained identity provider (OIDC/OAuth 2.0), managed
  keys, key rotation, revocation and refresh-token handling as needed.
- Add login account throttling, lockout, MFA, monitoring and timing-equalized
  credential verification; the demo only rate-limits by IP in one process.
- Use HTTPS at the edge, trusted SQL certificates, secret manager, parameterized
  migrations and a least-privilege runtime SQL principal with EXECUTE rights only
  on required procedures. Provisioning rights must be separate.
- Add multi-tenant resource authorization, vulnerability scanning, audit trails,
  structured log sinks with retention and redaction, backups and health/readiness
  checks. Current /health is liveness only, not a database connectivity check.
- Treat request logging as metadata only; never add raw login bodies or tokens.
  Restrict access to server logs. In a proxy deployment configure forwarded headers
  securely before IP-based rate limiting.
- Extend live telemetry separately: queue ingestion, latest-state cache (e.g. Redis),
  durable GPS history, idempotency and monitoring.

These are suggested future enhancements, not implemented features.
