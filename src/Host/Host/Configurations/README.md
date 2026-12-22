# Configurations: deploy-time materialized config

These `*.json` files are **placeholders / local-dev defaults**. They are intentionally
**excluded from the published Docker image** (`CopyToPublishDirectory=Never` in `Host.csproj`).
The real, environment-specific values are materialized at **deploy time** by devops, using the
**same file names** under `/app/Configurations` (the app's `ContentRoot`).

## Why this pattern

- This repo has **no HashiCorp Vault-like secret integration**. Rather than maintaining
  per-environment `*.{Environment}.json` overrides (complex and confusing for a deploy-time
  materialization flow), each environment injects **one** fully-materialized set of files.
- Secrets never live in the image. The same image artifact promotes dev → staging → prod
  unchanged; only the mounted config differs.
- **Fail-loud:** `Host/Configurations/Setup.cs` loads every file with `optional: false`.
  A deploy that forgets to mount the config volume **crashes at startup** instead of silently
  booting with placeholder values.
- **Validated:** every file binds to an `*Options` class with a validator, and `AddCommonOptions`
  validates all of them at startup. A bad or missing value stops the host with a message that
  names the option. In `Production` the validators also reject placeholder providers (see below).

## How config is loaded

`Setup.cs` → `AddConfigurations()`:

```
configuration.AddJsonFile($"{filePath}.json", optional: false, reloadOnChange: true);
// per-environment overrides are intentionally disabled: see Setup.cs
configuration.AddEnvironmentVariables();   // env vars win over JSON
configuration.AddCommandLine(args);        // command line wins over both
```

Precedence (low → high): JSON files → environment variables → command line. So any value can be overridden
at runtime with `Section__Key=...` env vars (double underscore = nested key), for example
`RabbitMqOptions__Host=mq.internal` or `ModulesOptions__EnabledModules__0=Products`.

## Local development

Local dev usually runs through docker-compose. The image has no config files, so
`docker-compose.yml` mounts these committed placeholders read-only:

```yaml
volumes:
  - ./src/Host/Host/Configurations:/app/Configurations:ro
```

Values that differ inside the compose network (database host, RabbitMQ host, Keycloak URL,
OTLP endpoint) are overridden by the `environment:` block in `docker-compose.yml`, which wins over
the mounted JSON. `dotnet run --project src/Host/Host` also works, because the files are copied to
the build output; the committed values point at `localhost` and the ports compose publishes.

## The files

Each file's top-level key is the options class it binds to (the class lives in
`src/Common/Common.Application/Options`). `featureFlags.json` binds to the
`FeatureManagement` section instead. What each file controls and what each setting in it is, with its type,
default and validation rule, is generated from the code: `make reference-docs` writes
`build/knowledge/settings-reference.json`.

A new options class gets its own file here and an entry in the `AddJsonFile(...)` list in
`Setup.cs`.

## Deploying to a real environment (devops responsibility)

Mount a materialized copy of every `*.json` over `/app/Configurations` via a sidecar /
init-container / secret volume. Checklist:

1. Provide **every** file name present in this directory (missing file → startup crash).
2. Replace all placeholder secrets with real values:
   - `database.json` → `DatabaseOptions.ConnectionString`
   - `eventBus.json` → `RabbitMqOptions.Username`, `RabbitMqOptions.Password` and the host
   - `caching.json` → `CachingOptions.Redis.*`
   - `signalR.json` → `SignalROptions.RedisConnectionString`
   - `keycloak.json` → `KeycloakOptions.BaseUrl`, `ResourceClientSecret`, `TrustedLoginClientSecret`,
     and `RequireHttpsMetadata: true`
   - `sms.json` → `SmsOptions.Provider` plus `UserCode`, `Password`, `MsgHeader`
   - `email.json` → `EmailOptions.Provider` plus `ApiKey`, `SenderEmail`
   - `push.json` → `PushOptions.Provider` plus the `ServiceAccount` block
   - `captcha.json` → `CaptchaOptions.Provider` plus `ClientKey`, `SecretKey`
   - `inventory.json` holds no secrets: warehouse credentials and webhook secrets are created per store
     through `POST /v1/warehouse-connections` (or `POST /v1/warehouse-connections/my`) and stored encrypted with the
     `secretProtection.json` key. Keep `AllowPrivateWarehouseAddresses` at `false`: the validator rejects `true`
     in `Production`
   - `objectStorage.json` → endpoint, `AccessKey`, `SecretKey`, bucket names, public base URL
   - `otp.json` → remove `DummyCode`
   - `secretProtection.json` → `SecretProtectionOptions.EncryptionKey` (the checked-in key is rejected outside
     `Development`, also inside `PreviousEncryptionKeys`). To rotate it, move the old key to
     `PreviousEncryptionKeys`, set the new one and deploy, wait until every enabled module that stores a value
     through `SecretProtector` has rewritten its values, then remove the old key. Each such module has a
     re-protect sweep of its own, for example `WarehouseSecretReprotectCron` in `inventory.json`, and the sweep
     of a module that is not enabled does not run. A value whose key is in neither place cannot be decrypted
3. Set the structural values for your network: `reverseProxy.json` `TrustedNetworks`,
   `cors.json` `AllowedOrigins`, `modules.json` `EnabledModules`. Check the values that depend on your
   business: `alertRecipients.json` `RoleName` (a realm role that has members) and the alert email
   templates, `inventory.json` `BusinessTimeZoneId` (an IANA zone id known to the host; it decides where a
   business day starts for the daily totals, when they are counted and when they are read), and
   `auditLog.json` `PerSchemaRetentionDays`.
4. Alternatively, override individual secrets via `Section__Key` environment variables
   (they win over the mounted JSON) and mount only the non-secret structural files.
5. Apply the idempotent SQL scripts under `migrations/{Module}` before the deploy; the app refuses to start
   with pending migrations.
6. Keycloak imports the realm file only when the realm does not exist yet. A realm created from an earlier
   version of `keycloak/realm-modular-monolith.json` needs the `store-owner` realm role, the `Store Owner Role
   Policy` and the newer resources, scopes and permissions added by hand (the checklist is in
   `keycloak/README.md`). Without the role, the consumer that grants it on store approval throws and the bus
   retries it. The scopes `stock-levels:view` and `stock-reservations:view` no longer exist; their replacements
   are `-view-all` and `-view-own`.

In `Production` the host refuses to start with `Dummy` SMS, email, push or captcha providers, a fixed
OTP `DummyCode`, an in-memory-only cache (unless `AllowInMemoryOnlyInProduction` is set) or SignalR
without a Redis backplane (unless `RequireRedisBackplaneInProduction` is off). A deployment without SMS, email,
push or captcha sets that `Provider` to `None` instead of inventing credentials. In every environment
other than `Development` it also refuses the checked-in `secretProtection.json` key.

## Adding a field to an options class that is already deployed

Keep the field `required`. Then tell whoever owns each deployed environment which class got which
field and its value, because a configuration that predates the field fails validation at startup.
