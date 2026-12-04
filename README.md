# RuleSettings API

.NET 10 Web API migrated from the legacy WebForms *Rule-based Control* app. Same Oracle PL/SQL packages, same behaviour; API only (UI comes later).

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
| `RateLimiting:Login:PermitLimit` / `RateLimiting:Login:WindowSeconds` | appsettings or `RateLimiting__Login__PermitLimit` / `RateLimiting__Login__WindowSeconds` | positive integers; defaults: 5 requests per client IP per 60 seconds |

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

`Jwt:Secret` is validated at startup: the app refuses to start with a clear message if it is missing or shorter than 32 characters (without it every login would fail with a 500).

Containers/CI: set the same names as environment variables (`Jwt__Secret`, `RULESETTINGS_CRYPTO_KEY`).

### Logs

API request and error entries use the referenced .NET 10 `ClassLibrary1.LogMgr` with its `Log4NetTraceListener` and log4net rolling files: `logs\rulesettings-info-YYYYMMDD.log` and `logs\rulesettings-error-YYYYMMDD.log` under the API content root. Files roll daily or at 10 MB; like the legacy configuration, old files are not automatically deleted, so arrange retention and disk monitoring. Override the directory with `Logging:Directory` or `Logging__Directory`; relative paths use the content root. For containers, mount a writable volume for persistent files.

Request entries include method, route template, status, duration, trace ID and the authenticated user ID when available. Error entries record the exception type and the same trace ID as `ProblemDetails`. The application does not put request bodies, raw URLs, headers, credentials, or exception messages in these entries. Restrict access to the log directory because it contains authenticated user IDs.

The middleware calls `LogMgr.Trace(LogTraceNames.Info, LogTraceType.Information, message)` (and `LogTraceNames.Error` / `LogTraceType.Error` for errors) directly. The API configures the trace sources and rolling appenders in `Program.cs`. The library also requires the log4net section in `App.config`, which is published as `RuleSettings.Api.dll.config`. ASP.NET Core framework logs continue to use Serilog on stdout.

### SMTP test

The legacy exception-email call was commented out, so the API does not send automatic alerts. To send one explicit test message through the referenced .NET 10 `ClassLibrary1.EMailMgr`, set `EmailTest__SmtpHost`, `EmailTest__From` and `EmailTest__To`, then run `dotnet RuleSettings.Api.dll --test-email` from the publish folder. Use a test recipient and an approved relay, or a local SMTP capture server. The library uses synchronous SMTP on port 25 and does not expose per-message TLS/authentication settings. A successful command confirms SMTP acceptance, not inbox delivery.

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

Like the legacy app (`<Reference Include="ClassLibrary1">` with HintPath `..\Libraries\ClassLibrary1.dll`), the Infrastructure project references the .NET 10 build of `ClassLibrary1` from `Libraries\ClassLibrary1.dll`. Every repository derives from `Data\DbRepository` and calls `DbMgr.ExecProc` / `DbMgr.ExecProcRetDataView` literally in its own methods, exactly like the legacy DAL (e.g. `DbMgr.ExecProc("PKG_USER_LOG_IN.sp_validate_user_login", pars)` in `Repositories\AuthRepository.cs`; `DbTrans` is used inside a unit of work). DB errors are translated to 409/500 centrally in the exception middleware with `DbParInt32` / `DbParVarChar2` parameters (see e.g. `Repositories\ModuleRepository.cs`), the same PL/SQL packages as the legacy DAL. `Data\DbSession` configures `DbMgr` and owns the transaction. There is no inline SQL apart from sequence `NEXTVAL` (also via `DbMgr`). ASP.NET Core framework logs use Serilog.

Linux: the previous .NET 8 library was tested under WSL2 Ubuntu against Q3. The .NET 10 library and Docker deployment have not yet been verified on Linux.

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

Errors are `application/problem+json`: not found 404, duplicate 409, child records 409, invalid login 401, validation 400, login rate limit 429, others 500.

SPC create/update requires a check frequency from 0 to 99 and criteria `AND` or `OR`, matching the legacy form. `SPC_GROUP` needs at least one product; `SPC_REFERENCE` needs a product and at least one series product. Although the legacy lookup lists `COUNT_LOT` and `COUNT_DAY`, its SPC save logic implements only the two SPC types, so the API rejects the count types. Create/update returns the saved rule as read back from Oracle, including its type ID and audit date. Oracle audit dates are returned without a timezone offset; clients should not assume they are UTC.

Only `POST /api/auth/login` is rate-limited. Requests over the limit get `429` with a `Retry-After` header (seconds), without calling the login service. The limiter uses the connection's client IP and does not read raw forwarded headers. Behind a reverse proxy, configure trusted forwarded headers before the limiter so clients do not share the proxy's IP bucket. Limits are in memory per instance; use a shared gateway limit for multiple instances.

### Temporary login email notifications

The temporary email feature always sends to the two addresses hardcoded in `LoginEmailNotifier`; it does not use an enable flag or configurable recipients. It defaults to the legacy SMTP relay and `EMailMgr.ServerName` display name. `LoginEmail:SmtpHost`, `LoginEmail:FromName`, and `LoginEmail:From` can override the relay, display name, and sender address. Without a sender override, the library uses a machine-derived address. In IIS use environment names with `__` in place of `:`.

One email is attempted after a successful login or rejected credentials; throttled requests and infrastructure failures do not trigger one. The email contains the user ID but no password or token. Failure to send is logged without mail error details and does not change the login response. `ClassLibrary1` sends synchronously on SMTP port 25 without per-message TLS or authentication settings; use an approved relay. Remove the temporary notification code when testing is finished.

## Deviations from the legacy app

- `GET /api/menu-items/special` takes a `moduleId` (parameterized) instead of the legacy raw-SQL `GetSpecialMenus(query)`.
- Module delete check uses unqualified `S_MENU_ITEMS` (legacy used schema `DQC_ADMIN`).
- Access is an exact menu-key match (legacy used `PageUrl.Contains`).
- Extra lookup endpoints mirror the legacy page web methods.

## Verification status

Local automated tests cover crypto, connection-string decryption, AutoMapper configuration, exception handling, request logging, and login rate limiting. Live Oracle behavior requires separate verification.

**Must be verified against the Q DB** (nothing database-related has been executed):

1. Login and group/role/menu loading with real credentials.
2. Procedure parameters are bound **positionally** in the legacy order, with the `p_RecordSet` ref cursor last; check every CRUD endpoint.
3. Whether the `get` procedures return soft-deleted rows (Roles and User group roles are filtered in the service like the legacy pages; others are not).
4. SPC create/update/delete (sequences `SEQ_S_RULE_MASTER_ID`, `SEQ_S_RULE_GROUP_ID`, `SEQ_S_RULE_DEFINITION_ID`, transaction rollback, duplicate-product check).
5. `Oracle.ManagedDataAccess.Core` compatibility with the Q DB, and the `RTT_ADMIN` schema for the module-delete check.
6. Token claims / policy access for a real user.


**Refreshing ClassLibrary1:** `Libraries\ClassLibrary1.dll` is copied from the supplied .NET 10 build at `C:\Users\adminpen.pku\Downloads\Projects\RuleSettings-Migration\ClassLibrary1.dll`. Obtain a verified .NET 10 build when updating it; do not use the legacy .NET Framework DLL.

## Hosting in IIS

Prerequisites on the server: [.NET 10 Hosting Bundle](https://dotnet.microsoft.com/download/dotnet/10.0) (install, then `iisreset`), IIS with the ASP.NET Core Module V2, and network access from the server to the Oracle DB (host/port 1521).

1. Publish (framework-dependent): `dotnet publish src\RuleSettings.Api -c Release -r win-x64 --self-contained false -o C:\inetpub\RuleSettingsApi`. The output contains `web.config` (AspNetCoreModuleV2, in-process), `ClassLibrary1.dll`, `Oracle.ManagedDataAccess.dll`.
2. IIS: create an application pool with **.NET CLR version = No Managed Code**, then a site/application pointing at the publish folder using that pool.
3. Permissions: grant the app pool identity (`IIS AppPool\<PoolName>`) **Read & Execute** on the publish folder. Create `logs\` (or the configured log directory) and grant **Modify** only there for the rolling files. IIS stdout capture (`stdoutLogEnabled="true"` in `web.config`) is separate; enable it temporarily for startup troubleshooting.
4. Configuration (user-secrets do not exist on the server). Set as environment variables on the app pool or in `web.config` under `<aspNetCore>` -> `<environmentVariables>` (restrict the file's ACL; never commit it):
   - `ConnectionStrings__Default` - Oracle connection string (plain password, or `Password=ENC:<value>` together with the crypto key)
   - `Jwt__Secret` - random string, 32+ characters
   - `RULESETTINGS_CRYPTO_KEY` - only needed (and only checked) when the connection string uses `Password=ENC:...`; not required for a plain password
   - `ASPNETCORE_ENVIRONMENT` - `Production` (default on servers)
   - `Swagger__Enabled` - `true`/`false` (default `true`); set `false` to hide Swagger in production
5. Test: `http://<server>/health` returns `Healthy`; `http://<server>/swagger` (if enabled); `POST /api/auth/login`. If the site fails to start, enable stdout logging or check Event Viewer (Application log).
6. CORS: not configured yet; when the Angular UI is hosted on a different origin, add `AddCors`/`UseCors` with that origin.

The previous .NET 8 win-x64 publish was run against Q3; the .NET 10 publish and IIS deployment still require integration verification.
