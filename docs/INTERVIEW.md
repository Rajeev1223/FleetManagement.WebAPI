# Portfolio walkthrough: technical interview

## 60-second project introduction

This is an independent portfolio sample I can use to explain fleet-management API
architecture. It demonstrates vehicle and driver management in ASP.NET Core using
Controller-Service-Repository separation, asynchronous ADO.NET stored procedures,
dependency injection, JWT authorization, Serilog and xUnit tests. I designed it as
a small layered monolith to make the architecture easy to review; it is not client
software or a complete production fleet platform.

## Questions to prepare

| Question | Talking points |
|---|---|
| Why three layers? | HTTP concerns, business logic and data access change independently. Interfaces make business logic testable. |
| Why scoped services? | Per-request lifetime; repositories have no shared open connections. The singleton factory creates fresh connections. |
| How does a JWT work? | Login verifies the stored password hash, issues a signed token; middleware validates signature, expiry, audience and issuer. Roles restrict endpoints. |
| Authentication vs authorization? | Authentication identifies the caller; authorization determines which operations that caller may perform. |
| Why async/await? | Avoid holding a request thread while awaiting I/O; doesn't make individual SQL queries inherently faster. |
| SQL injection prevention? | Fixed stored procedure names, typed parameters and no concatenated SQL. |
| How are errors managed? | Central middleware logs unexpected exceptions and returns safe ProblemDetails with trace ID; database uniqueness maps to 409. |
| How is logging handled? | Serilog request summary and structured error logs. Avoid logging secret or personal payloads. |
| What does CI automate? | Restore, build and unit tests on push and pull request. It does not deploy this sample. |
| How would you scale it? | Stateless API instances behind a load balancer, connection pool tuning, indexes/pagination, then independent services for GPS ingestion and notifications if justified. |
| Why keep a single DB? | Simplicity within a monolith; separate schemas/ownership and migrate to separate service databases only if necessary. |
| What is missing for production? | Supported runtime, identity provider, secrets manager, tenant isolation, integration tests, retries/idempotency, monitoring, audit and secure deployment. |

## Git exercise

1. Create a branch: `git switch -c feature/vehicle-validation`.
2. Add a validation change and at least one test. Run `dotnet test`.
3. Inspect and commit: `git status`, `git diff`, `git add <files>`,
   `git commit -m "Validate vehicle identifiers"`.
4. Push: `git push -u origin feature/vehicle-validation`.
5. Open a pull request, review the diff and CI checks, then merge.

Be transparent about using AI-assisted development and be prepared to explain
every part of the code; customize the repository through your own tested work.
