---
paths:
  - "src/Common/Common.Application/Options/**"
  - "src/Host/Host/Configurations/**"
---

## 9. Options

One `{Name}Options` with its validator in one file, one `Configurations/{name}.json` whose top-level key is the class name, one line in `Configurations/Setup.cs`.

- Never trust `required`: the binder leaves a missing key at the CLR default. A number needs a rule that the default fails. Where the default is a valid value, the property is nullable with `NotNull`. A dictionary starts as `= []` and has `NotNull`.
- Never give a property a C# default to tolerate a missing key.
- Never leave a text setting whose name ends in a secret word (`Password`, `ApiKey`, `ConnectionString`, `Token`) unmarked: `[SecretSetting]`, or `[PublicSetting("reason")]` when it is not one (`SecretSettingTests`, and `make reference-docs` fails on it too).
- Never call `services.Configure<T>` by hand: `AddCommonOptions` binds and validates every `*Options`.
- Never add a field to a deployed options class without telling the user its name, its value and that the live configuration of every environment needs it before the next deploy: validation fails at startup without it.
