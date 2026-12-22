---
paths:
  - "src/**/*.cs"
---

## 5. Endpoints and C#

- Never log outside a `[LoggerMessage]` method, and never log a secret or put one into an exception message.
- Never read a text past `IResxLocalizer`. A key that exists only at run time goes through `IStringLocalizer<ResxLocalizer>`, with a test that every key the data can name has its text in every culture.
- Never branch on a raw `string` route or query value: use an enum or a typed value.
- Never write a tunable (timeout, limit, interval, cron, template) as a literal: §9.
- Never let the failure of a third party cascade: every outbound call has a timeout and resilience.
- Never put `[FromForm]` on an `IFormFile`: it breaks the API document. Uploads need `.DisableAntiforgery()` and a `.LimitRequestBody(...)` from options. An image's type comes from its bytes.
- Never leave an anonymous endpoint that writes or costs money without a named rate limit policy.
- Never map an endpoint that carries a credential or personal data without `.RedactRequestBodyInLogs()`, `.RedactResponseBodyInLogs()` or `.RedactQueryStringInLogs()`. `LogRedactionCoverageTests` finds them by member name only: a secret under a neutral name gets its own row there.
- Never call an address that a caller typed in without both guards, and both ask one `IOutboundAddressRule` (`PublicAddressesOnly`): the validator of the request, and `.GuardOutboundAddresses(...)` on the HTTP client, which checks the resolved address, follows no redirect and uses no proxy.
- Never let a `Dummy` provider start in Production.
- Never write `.Produces` for the success response: the result transformers declare it.

An API change ends with `make openapi` and the committed file. A new interface or class that sends, stores or calls an outside service is marked `[Outbound]` (`Common.Domain.Outbound`): every method of it is then an effect, and a method that makes no call outside says so with `[StaysInProcess("why")]`. A factory that builds such an object at call time is marked `[OutboundFactory]`, and a way out a library declares is marked with `[assembly: OutboundLibraryType]`. A new package says `LeavesSystem` on its line of `Directory.Packages.props`. A class that uses a way out type without sitting behind a mark is listed with its reason in `tools/BehaviorTracer/non-effects.json`, a product's own in `behavior-non-effects.json` at the repository root.
