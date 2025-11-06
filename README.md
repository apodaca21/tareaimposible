# ProductivityApi (Auth + Sharing)

### Quickstart
```bash
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef migrations add Initial --project ProductivityApi
dotnet ef database update --project ProductivityApi
dotnet run --project ProductivityApi
```
Open Swagger at `/swagger`.

### Auth Endpoints
- `POST /auth/register` `{ "userName":"max", "password":"1234" }`
- `POST /auth/login` -> returns `{ token, expiresAtUtc }`
- `POST /auth/logout` (send `Authorization: Bearer <token>`)

### Items
- `GET /items` -> shows owned & shared
- `POST /items` -> create item + optional shares from creation
```json
{
  "kind": 0,
  "title": "Primera nota",
  "content": "hola",
  "dueAtUtc": "2025-11-06T01:00:00Z",
  "shares": [
    { "userName": "apodaca", "role": 1 },
    { "userName": "mendivil", "role": 0 }
  ]
}
```
- `GET /items/{id}` (owner or any shared role)
- `PUT /items/{id}` (owner or Write/Admin)
- `DELETE /items/{id}` (owner or Admin)
- `POST /items/{id}/share` body: `{ "userName": "apodaca", "role": 2 }`
- `DELETE /items/{id}/share/{userName}`

### Notes
- Bearer tokens: 256-bit, 60 minutes, persisted in DB, revocable on logout.
- Ownership: 401 on missing/invalid token; 403 when trying to use another user's resource.
- Roles: Read / Write / Admin implemented.
- DB: SQLite `productivity.db`.
```