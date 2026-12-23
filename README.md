# FleetManagement.WebAPI

An original, interview-oriented ASP.NET Core Web API sample demonstrating a fleet
vehicle and driver registry, layered architecture, SQL Server stored procedures and JWT
role-based access. All records are fictional. No company code, customer data or real
credentials are included.

> **Compatibility:** This project targets .NET 8 / C# 12 specifically for Visual Studio
> 2022 (17.8 or newer). .NET 8 reached end of support on November 10, 2026. Use it only
> as a local learning sample. For a deployed service, migrate to supported .NET 10 LTS
> with Visual Studio 2026, update dependencies and perform security and integration tests.

## Architecture

```mermaid
flowchart LR
    A[Swagger / Client] --> B[ASP.NET Core middleware]
    B --> C[Controllers]
    C --> D[Service interfaces]
    D --> E[Service implementations]
    E --> F[Repository interfaces]
    F --> G[ADO.NET repositories]
    G --> H[SQL Server stored procedures]
    H --> I[(FleetPortfolio DB)]
    E --> J[Password hasher / JWT issuer]
```

See [architecture and design decisions](docs/ARCHITECTURE.md), [API reference](docs/API.md)
and [interview preparation](docs/INTERVIEW.md).

## What's included

- Vehicle and driver CRUD, pagination and input validation.
- User login using stored password hashes and signed, expiring JWTs.
- Admin and Reader role authorization, login request rate limiting.
- Controller → Service → Repository → SQL stored procedure pattern.
- Dependency injection, async ADO.NET and cancellation tokens.
- Serilog console request logging and centralized exception handling.
- Development Swagger UI with Bearer-token authorization.
- xUnit unit tests, HTTP request samples and GitHub Actions build/test workflow.

## Prerequisites

- Windows, Visual Studio 2022 17.8+ with **ASP.NET and web development** workload.
- .NET 8 SDK (install the final available patch through Visual Studio Installer).
- SQL Server Express LocalDB (installed with appropriate VS components), SQL Server
  Express or Developer edition; SQL Server 2016 SP1+ supports the scripts' syntax.
- SQL Server Management Studio (SSMS).
- Git for the portfolio upload.

## 1. Open the project

Extract the ZIP into an ordinary folder, e.g. `C:\Projects\FleetManagement.WebAPI`.
Open `FleetManagement.WebAPI.sln` in Visual Studio 2022. Set
`FleetManagement.WebAPI` as the startup project, then select **Build > Build Solution**.
Restore NuGet packages when prompted.

## 2. Create the database

In SSMS connect to `(localdb)\MSSQLLocalDB` using Windows Authentication. Execute
these files in order (whole files, including their GO batches):

1. `database/01_CreateDatabase.sql` — creates FleetPortfolio and three tables.
2. `database/02_StoredProcedures.sql` — creates 12 stored procedures.
3. `database/03_SampleData.sql` — optional fictional vehicle and driver.

The scripts are repeatable for a fresh or unchanged demo schema; they are not a
versioned database migration system. Do not run against an existing company database.

The default connection string uses LocalDB with Windows Authentication. For another
SQL instance, override it with user secrets. The default trusts a local development
certificate; for a deployed service require a trusted SQL Server certificate and
least-privilege DB credentials.

## 3. Configure secrets and provision a local user

Open PowerShell from the extracted solution directory and run:

```powershell
cd src/FleetManagement.WebAPI
dotnet dev-certs https --trust

# Generate a fresh 256-bit signing key (do not copy it into appsettings.json).
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$key = [Convert]::ToBase64String($bytes)
dotnet user-secrets set "Jwt:SigningKey" $key | Out-Null
if ($LASTEXITCODE -ne 0) { throw "JWT key setup failed." }
Remove-Variable key,bytes

# Optional if using a different local SQL instance:
# dotnet user-secrets set "ConnectionStrings:FleetDb" "Server=localhost;Database=FleetPortfolio;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"

# Provision a fictional user. Use your own unique local demo password (12-128 characters).
dotnet user-secrets set "DemoUser:Email" "demo@example.invalid"
dotnet user-secrets set "DemoUser:Role" "Admin"
$secret = Read-Host "Enter local demo password" -AsSecureString
$ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secret)
try {
    $plain = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)
    dotnet user-secrets set "DemoUser:Password" $plain | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "Secret setup failed." }
    $env:ASPNETCORE_ENVIRONMENT = "Development"
    dotnet run --no-launch-profile -- --seed-demo-user
    if ($LASTEXITCODE -ne 0) { throw "Demo provisioning failed. Check database and secrets." }
} finally {
    dotnet user-secrets remove "DemoUser:Password"
    Remove-Variable plain -ErrorAction SilentlyContinue
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)
}
```

The provisioning command creates or updates the local account and stores only a
salted ASP.NET Identity password hash in SQL Server. It exits without starting an
HTTP server. It is restricted to Development. User secrets keep values outside the
repository but are **not an encrypted vault**. Never reuse a real password here.
For a Reader account repeat the provisioning steps with another fictional email
and role `Reader`, but do not regenerate the signing key.

## 4. Run and test in Swagger

Return to the solution in Visual Studio. Choose the **https** launch profile and
press F5. Swagger opens at <https://localhost:7248/swagger>.

1. Expand **POST /api/auth/login** and click **Try it out**.
2. Enter the email and password you set in step 3.
3. Execute; copy the response's `accessToken` value.
4. Click **Authorize**, paste the raw JWT (no Bearer prefix) and close the dialog.
5. Try **GET /api/vehicles** and **GET /api/drivers**.
6. Try **POST /api/vehicles**, for example:

```json
{
  "registrationNumber": "DEMO-VEH-002",
  "makeModel": "Demo Truck",
  "isActive": true
}
```

7. Use the returned ID for GET, PUT and DELETE. Repeat for drivers.
8. Log out of Swagger authorization and try a protected endpoint (401).
9. Login as Reader, verify GET works and POST returns 403.

You can also copy `samples/FleetManagement.http` to
`samples/FleetManagement.local.http` (ignored by Git) and test in the VS HTTP editor.

## 5. Unit tests and CI

From the solution directory:

```powershell
dotnet restore FleetManagement.WebAPI.sln
dotnet build FleetManagement.WebAPI.sln
dotnet test FleetManagement.WebAPI.sln
```

The tests use in-memory fake repositories and real password-hashing/JWT components,
so they don't need SQL Server or local secrets. Visual Studio: **Test > Test Explorer >
Run All Tests**. GitHub Actions runs restore, build and tests on push and PR.

**Validation status:** Built in Release configuration with .NET SDK 8.0.428: zero
warnings, zero errors. All 11 xUnit test cases passed on .NET 8.0.34. SQL Server
was not available, so actual stored procedure execution and full API/database
integration still require the local manual checklist. Run the commands above on
your machine before publishing.

## 6. Push to GitHub

Read the code and run tests yourself before sharing. Do not represent the demo as
production work or as a previously completed client project.

Option A: in Visual Studio, open **Git > Create Git Repository**, select GitHub,
sign in, choose a repository name (e.g. FleetManagement.WebAPI) and create/push.

Option B: create an empty repository in GitHub, then from the extracted root:

```bash
git init
git add .
git status
git diff --cached
git commit -m "Add original fleet management API portfolio sample"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/FleetManagement.WebAPI.git
git push -u origin main
```

Confirm no local configuration, passwords or tokens are staged before committing.
Review the GitHub Actions result and fix build/test issues before sharing the repository
URL. Public visibility is optional; choose it only if you want the interviewer to
access the code without an invitation.

## Troubleshooting

| Symptom | Check |
|---|---|
| SDK not found | Install .NET 8 SDK and VS ASP.NET workload; run `dotnet --list-sdks`. |
| JWT config error | Run user-secrets commands from the API project directory. |
| SQL login/connection error | Check SQL instance, connection string and Windows account permissions. |
| Could not find stored procedure | Execute script 02 in FleetPortfolio. |
| Login returns 401 | Ensure the setup command succeeded and email/password match. |
| Protected endpoint returns 401 | Paste current raw token into Swagger Authorize. |
| 403 | Reader cannot write; use an Admin token for CRUD writes. |
| 409 | A registration or license number already exists. |
| HTTPS certificate warning | Run `dotnet dev-certs https --trust` and restart VS/browser. |
| Swagger not visible | Use Development environment and the https launch profile. |

## Scope

This demo intentionally omits live GPS ingestion, multi-tenant isolation, refresh tokens,
driver-to-vehicle assignment, audit trails, account recovery and production deployment.
The DELETE endpoints hard-delete independent demo records. See the architecture
document for production evolution. The included tests do not replace integration testing.
