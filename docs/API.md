# API reference

Base URL for local HTTPS: `https://localhost:7248`.

| Method | Route | Authorization | Success |
|---|---|---|---|
| GET | /health | Anonymous | 200 |
| POST | /api/auth/login | Anonymous (rate limited) | 200 |
| GET | /api/vehicles?offset=0&pageSize=20 | Admin, Reader | 200 |
| GET | /api/vehicles/{id} | Admin, Reader | 200 |
| POST | /api/vehicles | Admin | 201 |
| PUT | /api/vehicles/{id} | Admin | 200 |
| DELETE | /api/vehicles/{id} | Admin | 204 |
| GET | /api/drivers?offset=0&pageSize=20 | Admin, Reader | 200 |
| GET | /api/drivers/{id} | Admin, Reader | 200 |
| POST | /api/drivers | Admin | 201 |
| PUT | /api/drivers/{id} | Admin | 200 |
| DELETE | /api/drivers/{id} | Admin | 204 |

### Login payload (replace placeholders)

```json
{"email":"demo@example.invalid","password":"YOUR_LOCAL_DEMO_PASSWORD"}
```

Response fields: accessToken, tokenType, expiresAtUtc, role.
Protected calls: `Authorization: Bearer <accessToken>`.

Vehicle POST/PUT:

```json
{"registrationNumber":"DEMO-VEH-002","makeModel":"Demo Truck","isActive":true}
```

Driver POST/PUT:

```json
{"licenseNumber":"DEMO-LIC-002","fullName":"Example Driver","isActive":true}
```

Returned model adds an integer id; PUT replaces all editable fields. Pagination
accepts offset 0–1,000,000 and pageSize 1–100. Responses are plain arrays without
a total count. IDs must be positive integers.

| Error | Meaning |
|---|---|
| 400 | Invalid request body or pagination |
| 401 | Invalid login or missing, expired, invalid JWT |
| 403 | Authenticated user lacks required role |
| 404 | Record missing or invalid route |
| 409 | Duplicate unique registration/license number |
| 429 | Login rate limit exceeded |
| 500 | Unexpected failure; check server logs using traceId |

## SQL mapping

| API operation | Stored procedure |
|---|---|
| Login | dbo.User_FindByEmail |
| Local provisioning | dbo.User_Upsert |
| Vehicle list/get/create/update/delete | dbo.Vehicle_List / Get / Create / Update / Delete |
| Driver list/get/create/update/delete | dbo.Driver_List / Get / Create / Update / Delete |

## Manual integration checklist

- [ ] Database scripts run and fictional rows appear.
- [ ] Valid login returns JWT; invalid login returns 401.
- [ ] Unauthenticated GET vehicles returns 401.
- [ ] Reader GET returns 200; Reader POST returns 403.
- [ ] Admin vehicle/driver POST returns 201 and a Location header.
- [ ] Clicking Location or GET by ID finds the record.
- [ ] PUT changes the requested record.
- [ ] Duplicate registration/license gives 409; bad DTO gives 400.
- [ ] DELETE returns 204; GET of deleted ID returns 404.
- [ ] Pagination returns at most pageSize records.
- [ ] /health returns 200; confirm DB connectivity separately via a protected GET.
- [ ] Tests pass locally and GitHub Actions is green.
