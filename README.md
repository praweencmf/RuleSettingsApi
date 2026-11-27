# RuleSettings API

.NET 8 Web API migrated from the legacy WebForms *Rule-based Control* app. Same Oracle PL/SQL packages, same behaviour; API only (UI comes later).

```
src/RuleSettings.Domain          Entities/                      one file per entity
src/RuleSettings.Application     Interfaces/  service + repository interfaces (IModuleService, IModuleRepository, ...)
                                 Services/    business logic (ModuleService, ...)
                                 Dtos/        request/response DTOs (ModuleRequest, ModuleResponse, ...)
                                 Mapping/     AutoMapper profiles (ModulesProfile, ...)
                                 Common/      exceptions, messages, menu keys, guards
src/RuleSettings.Infrastructure  Data/ (DbSession, DbRepository over ClassLibrary1), Security/ (crypto, JWT),
                                 Repositories/ (flat, one Oracle repository per file)
src/RuleSettings.Api             Controllers/ (one per file), Middleware/, Security/ (policies), Program.cs
tests/RuleSettings.Tests         one test class per file
```

To add a controller: add an interface, service, DTOs, profile (and repository) to the flat folders above, no new folders. One type per file; file name = type name; namespaces match folders. `/health` is a health-check endpoint (no controller).

Dependencies point inward (Api -> Application/Infrastructure -> Domain); everything is wired through DI interfaces.

## Configuration

| Setting | Where | Notes |
|---|---|---|
| `ConnectionStrings:Default` | `appsettings.json` | Q DB, password is `Password=ENC:<base64>` (placeholder committed) |
| `RULESETTINGS_CRYPTO_KEY` | env var / user-secrets | AES key; never committed |
| `Jwt:Secret` (`Jwt__Secret`) | env var / user-secrets | >= 32 chars; never committed |
| `Login:AppName` / `Login:AppVersion` / `Login:Terminal` | appsettings (optional) | passed to `sp_validate_user_login`; defaults `RuleSettingsApp` / empty (as the legacy app) / machine name |
| `Jwt:Issuer/Audience/ExpiryMinutes` | `appsettings.json` | token lifetime 30 min |

Development with user-secrets:

```powershell
cd src\RuleSettings.Api
dotnet user-secrets set RULESETTINGS_CRYPTO_KEY "<key>"
dotnet user-secrets set Jwt:Secret "<random string, 32+ chars>"
```

For local testing with a plain DB password, keep it out of git by putting the whole connection string in user-secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:Default" "Data Source=...;User Id=RTT_ADMIN;Password=<plain>;" --project src\RuleSettings.Api
```

`Jwt:Secret` is validated at startup: the app refuses to start with a clear message if it is missing or shorter than 32 characters (without it every login would fail with a 500). Unhandled 500s are logged with the full exception, request path and `traceId` (the same `traceId` returned in the ProblemDetails).

Containers/CI: set the same names as environment variables (`Jwt__Secret`, `RULESETTINGS_CRYPTO_KEY`). Logs go to stdout via Serilog (configured in the `Serilog` section).

### Using Swagger with the JWT

1. Run `POST /api/auth/login` and copy the `token` value from the response.
2. Click **Authorize** (top right), paste **only the raw token** (no `Bearer ` prefix) into the Bearer box, then **Authorize** and **Close**. Protected endpoints show a closed lock.
3. Call any endpoint. The generated curl must contain `-H 'Authorization: Bearer ...'`; if it does not, the token was not authorized (a 401 with `www-authenticate: Bearer` means no valid token was sent). The authorization is kept across page reloads; the token expires after 30 minutes, so log in again.
After changing the code, restart the running API.

### Generate the `ENC:` password

```powershell
dotnet run --project src\RuleSettings.Api -- --encrypt "<real db password>"
# prints ENC:xxxxxxxx  -> paste it as Password=ENC:xxxxxxxx in ConnectionStrings:Default (or user-secrets / env var)
```

The same `RULESETTINGS_CRYPTO_KEY` must be present when generating and when running. Do not commit the real password or key.

## Run

```powershell
dotnet build
dotnet test
dotnet run --project src\RuleSettings.Api    # http://localhost:5266/swagger
```

In Swagger: call `POST /api/auth/login`, click **Authorize**, paste the token.

## Data access: ClassLibrary1

Like the legacy app (`<Reference Include="ClassLibrary1">` with HintPath `..\Libraries\ClassLibrary1.dll`), the Infrastructure project references the .NET 8 build of `ClassLibrary1` from `Libraries\ClassLibrary1.dll`. Every repository derives from `Data\DbRepository` and calls `DbMgr.ExecProc` / `DbMgr.ExecProcRetDataView` literally in its own methods, exactly like the legacy DAL (e.g. `DbMgr.ExecProc("PKG_USER_LOG_IN.sp_validate_user_login", pars)` in `Repositories\AuthRepository.cs`; `DbTrans` is used inside a unit of work). DB errors are translated to 409/500 centrally in the exception middleware with `DbParInt32` / `DbParVarChar2` parameters (see e.g. `Repositories\ModuleRepository.cs`), the same PL/SQL packages as the legacy DAL. `Data\DbSession` configures `DbMgr` and owns the transaction. There is no inline SQL apart from sequence `NEXTVAL` (also via `DbMgr`). Logging stays on Serilog.

Linux: the library's only Windows-only code (`WindowsIdentity`, AD `AccountManagement`) is not on the DbMgr path, and `System.DirectoryServices.AccountManagement` is not copied to the publish output. A `linux-x64` self-contained publish was run under WSL2 Ubuntu against Q3: `/health` Healthy and login 41965 returned a JWT. Not tested in Docker.

## Access control

All controllers require a JWT and a per-page policy named after the menu key (exact match against the token's `menu` claims, derived from each menu item's `PageUrl` file name). Login and `/health` are anonymous. Claims: `sub`, `group`, `role`, `menu`.

## Endpoints

| Area (policy) | Endpoints |
|---|---|
| Auth | `POST /api/auth/login`, `GET /api/auth/me` |
| Health | `GET /health` |
| Modules (`Modules`) | `GET /api/modules?name`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Menu items (`MenuItems`) | `GET /api/menu-items`, `GET /special?moduleId`, `GET /modules`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Roles (`Roles`) | `GET /api/roles?name`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| User group roles (`UserGroupRole`) | `GET /api/user-group-roles?name`, `POST`, `PUT /{id}`, `DELETE /{id}` |
| Menu roles (`MenuRole`) | `GET /api/menu-roles/by-role/{id}`, `/by-menu/{id}`, `/roles`; `POST` (replaces the role's menu items); `DELETE /by-role/{id}` |
| User group menu roles (`UserGroupMenuRole`) | `GET /api/user-group-menu-roles/by-role/{id}`, `/by-user/{id}`, `/roles`, `/user-groups`; `POST` (replaces the group's roles); `DELETE /by-user/{id}` |
| SPC rules (`SPCRuleSettings`) | `GET /api/spc-rules`, `/facilities`, `/products?facility&prodLevel&masterId`; `POST`; `PUT /{id}`; `DELETE /{id}` |
| SPC lookups (`SPCRuleSettings`) | `GET /api/spc-rules/lookups/rule-types`, `rule-parameters?name`, `rule-masters?name`, `rule-groups?masterId`, `rule-definitions?groupId&parameterId` |

Errors are `application/problem+json`: not found 404, duplicate 409, child records 409, invalid login 401, validation 400, others 500.

## Deviations from the legacy app

- `GET /api/menu-items/special` takes a `moduleId` (parameterized) instead of the legacy raw-SQL `GetSpecialMenus(query)`.
- Module delete check uses unqualified `S_MENU_ITEMS` (legacy used schema `DQC_ADMIN`).
- Access is an exact menu-key match (legacy used `PageUrl.Contains`).
- Extra lookup endpoints mirror the legacy page web methods.

## Verification status

Verified here (no Oracle access): `dotnet build` (0 warnings/errors), `dotnet test` (9 passing: crypto, connection-string decryption, AutoMapper config validity, exception middleware), app starts, `/health` 200, Swagger lists 42 operations, protected endpoint returns 401 without a token, request validation returns 400, `--encrypt` works.

**Must be verified against the Q DB** (nothing database-related has been executed):

1. Login and group/role/menu loading with real credentials.
2. Procedure parameters are bound **positionally** in the legacy order, with the `p_RecordSet` ref cursor last; check every CRUD endpoint.
3. Whether the `get` procedures return soft-deleted rows (Roles and User group roles are filtered in the service like the legacy pages; others are not).
4. SPC create/update/delete (sequences `SEQ_S_RULE_MASTER_ID`, `SEQ_S_RULE_GROUP_ID`, `SEQ_S_RULE_DEFINITION_ID`, transaction rollback, duplicate-product check).
5. `Oracle.ManagedDataAccess.Core` compatibility with the Q DB, and the `RTT_ADMIN` schema for the module-delete check.
6. Token claims / policy access for a real user.


**Refreshing ClassLibrary1:** `Libraries\ClassLibrary1.dll` is copied from the .NET 8 project `C:\Users\adminpen.pku\Desktop\pts\net8+\ClassLibrary1\bin\Release\net8.0\ClassLibrary1.dll` (never from the old app's Libraries folder). After rebuilding that project (`dotnet build -c Release`), copy the DLL over `Libraries\ClassLibrary1.dll`.

## Hosting in IIS

Prerequisites on the server: [.NET 8 Hosting Bundle](https://dotnet.microsoft.com/download/dotnet/8.0) (install, then `iisreset`), IIS with the ASP.NET Core Module V2, and network access from the server to the Oracle DB (host/port 1521).

1. Publish (framework-dependent): `dotnet publish src\RuleSettings.Api -c Release -r win-x64 --self-contained false -o C:\inetpub\RuleSettingsApi`. The output contains `web.config` (AspNetCoreModuleV2, in-process), `ClassLibrary1.dll`, `Oracle.ManagedDataAccess.dll`.
2. IIS: create an application pool with **.NET CLR version = No Managed Code**, then a site/application pointing at the publish folder using that pool.
3. Permissions: grant the app pool identity (`IIS AppPool\<PoolName>`) **Read & Execute** on the folder; **Modify** only on `logs\` if you enable stdout logging (`stdoutLogEnabled="true"` in `web.config`, create the `logs` folder).
4. Configuration (user-secrets do not exist on the server). Set as environment variables on the app pool or in `web.config` under `<aspNetCore>` -> `<environmentVariables>` (restrict the file's ACL; never commit it):
   - `ConnectionStrings__Default` - Oracle connection string (plain password, or `Password=ENC:<value>` together with the crypto key)
   - `Jwt__Secret` - random string, 32+ characters
   - `RULESETTINGS_CRYPTO_KEY` - only needed (and only checked) when the connection string uses `Password=ENC:...`; not required for a plain password
   - `ASPNETCORE_ENVIRONMENT` - `Production` (default on servers)
   - `Swagger__Enabled` - `true`/`false` (default `true`); set `false` to hide Swagger in production
5. Test: `http://<server>/health` returns `Healthy`; `http://<server>/swagger` (if enabled); `POST /api/auth/login`. If the site fails to start, enable stdout logging or check Event Viewer (Application log).
6. CORS: not configured yet; when the Angular UI is hosted on a different origin, add `AddCors`/`UseCors` with that origin.

Verified: the published win-x64 output was run directly (`RuleSettings.Api.exe`, Production, config via environment variables) against Q3: `/health` 200, login 41965/TEST returned a JWT, Swagger JSON 200. IIS itself was not tested.
