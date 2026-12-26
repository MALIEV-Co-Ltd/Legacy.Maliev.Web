# Legacy.Maliev.Web

Public clean-history migration of the MALIEV website from the private `maliev-web` monorepo.

## Architecture

- `Legacy.Maliev.Web` — .NET 11 Blazor Web App and same-origin backend-for-frontend. Public and member GET routes use static SSR. The 3D instant quotation loads the Blazor runtime only for its interactive server components. Razor Pages still handle selected GETs, server-side writes, antiforgery and fallback rendering.
- `Legacy.Maliev.Web.Application` — browser-facing contracts and service endpoint options.
- `Legacy.Maliev.Web.Infrastructure` — resilient typed HTTP clients for independently deployed legacy services.
- `Legacy.Maliev.Web.Tests` — route, security, SEO, analytics, auth, and architecture compatibility gates.

The Web process owns no domain database and contains no PayPal, PDF generation, barcode service, or database logging implementation. Service credentials are supplied by Workload Identity/ADC and the consolidated `maliev-legacy-secrets` deployment contract; no credentials belong in this repository.

The public Contact form uses reCAPTCHA Enterprise through Application Default Credentials, reads countries anonymously from `Legacy.Maliev.CountryService`, and writes messages with a short-lived server-only service JWT. The deployment maps the Web client secret from `maliev-legacy-secrets` to `ServiceAuthentication__ClientSecret` and supplies the public reCAPTCHA site key as `Recaptcha__SiteKey`; neither value is stored in source. Unsafe HTTP methods are not retried automatically, preventing duplicate contact records.

The manual Quotation form uses a stable per-form idempotency key, streams optional files through `Legacy.Maliev.FileService` quarantine and malware scanning, and stores only the resulting bucket/object metadata in `Legacy.Maliev.QuotationService`. Browser uploads are limited to 10 files and 100 MB combined. If metadata linking fails, the Web BFF attempts to remove objects that were not linked; an already persisted quotation reference is always shown as received so the customer does not submit it twice.

Persisted Contact and Quotation requests trigger separate customer and internal messages through the authenticated NotificationService JSON API. Recipient data and bodies stay in JSON rather than URL query strings, user-provided values are HTML-encoded for internal email, and notification failure never hides an already persisted reference or tells the customer to resubmit it.

Customer account routes use the modern AuthService login, rotating refresh,
revocation, registration, email-confirmation, and password-recovery JSON APIs.
The browser receives only a secure, HTTP-only, host-only opaque cookie. Access and
refresh tokens are data-protected in the existing Redis deployment; Redis also
coordinates refreshes across replicas so a single-use refresh token is never
replayed concurrently. Data-protection keys use the same Redis deployment and no
new database, node pool, or managed cloud service.

Signup is a compensating BFF workflow: it creates the CustomerService profile,
creates the AuthService identity, deletes the profile if identity creation fails,
then sends a one-time confirmation link through NotificationService. Password
recovery never reveals whether an account exists. The `legacy-web` service identity
therefore requires only `legacy-auth.customer-self-service`,
`legacy-customer.customers.create`, `legacy-customer.customers.delete`, and the
previously documented contact, quotation, file, and notification permissions.
Authenticated Member address management additionally uses the server-held
`legacy_database_id` from the Auth-issued access token and requires only
`legacy-customer.customers.read`, `legacy-customer.customers.update`,
`legacy-customer.addresses.create`, and `legacy-customer.addresses.update`.
The BFF reloads the customer and address IDs
from CustomerService before every write; browser form data cannot select another
customer or address record.
Member profile management follows the same ownership rule and reloads customer,
company, address, and relationship IDs before every write. Company operations
use only the corresponding least-privilege CustomerService permissions. Email
and password changes use the customer's short-lived access token, verify the
current password in AuthService, revoke all refresh sessions, and return the
browser to login; raw credentials never appear in logs or URLs. The legacy
passwordless `CreatePassword` route redirects to the supported password-change
flow because the migrated identity boundary has no external-login-only account.
Runtime Redis and service credentials are projected from the single
`maliev-legacy-secrets` secret; source configuration contains no credential. The
same projection supplies `DataProtection__CertificatePfxBase64` and
`DataProtection__CertificatePassword`, which encrypt the shared Redis key ring at
rest. Production fails closed if Redis or this certificate material is missing.

## Local validation

Use the .NET 11.0.100 SDK for Web and Node.js 24 for the locked browser modules. The [build workflow](.github/workflows/_build-and-test.yml) also installs .NET 8.0.x for the original Career materialization tests and .NET 10.0.x for isolated service fixtures. The billing, shipping and member-company workflows select 10.0.404 alongside 11.0.100. Keep their .NET 10 outputs separate from Web's `net11.0` output.

Start in this repository with clean sibling checkouts at the exact Web revisions below. Set `MalievWorkspaceRoot` to their parent directory. Alternatively, use the workflow's `.dependencies` directory with those same two checkouts. Run these focused checks from PowerShell.

```powershell
$env:MalievWorkspaceRoot = (Resolve-Path ..).Path
$tests = './Legacy.Maliev.Web.Tests/Legacy.Maliev.Web.Tests.csproj'
npm --prefix ./Legacy.Maliev.Web run ci
git diff --exit-code HEAD -- Legacy.Maliev.Web/wwwroot/dist Legacy.Maliev.Web/wwwroot/src/vendor/three
dotnet restore ./Legacy.Maliev.Web.slnx
dotnet build $tests -c Release --no-restore -warnaserror
dotnet test $tests -c Release --no-build --no-restore --filter 'FullyQualifiedName~LegacyServiceDefaultsIdentityContractTests|FullyQualifiedName~ThaiLookupRetryPolicyTests|FullyQualifiedName~AdditiveOrderCostCalculatorTests|FullyQualifiedName~ResinBuildProfileEvidenceTests|FullyQualifiedName~AdditiveQuoteTicketServiceTests'
dotnet list ./Legacy.Maliev.Web.slnx package --vulnerable --include-transitive --no-restore
dotnet list ./tools/additive-benchmark/Maliev.AdditiveBenchmark.csproj package --vulnerable --include-transitive --no-restore
```

Building the test project in Release also builds the referenced service defaults and benchmark. For browser tests, install Chromium with the generated `Legacy.Maliev.Web.Tests/bin/Release/net11.0/playwright.ps1` script. Use only approved loopback fixtures. The full workflow prepares its pinned producers and disposable test services before the complete suite, coverage gate and artifact checks. The [member-company proof](acceptance/MemberCompanyCatalogPersistence/README.md) reserves native builds and synthetic database execution for hosted Ubuntu runners.

`Legacy.Maliev.AppHost` models the existing service topology. Keep local previews private and isolated from production services.

The reproducible local resource and latency measurement command and the Razor Pages/jQuery-to-Blazor comparison are recorded in [the migration performance evidence](docs/blazor-migration-performance.md). These checks use loopback/Aspire only and provision no cloud resources.

## Migration status

The .NET 11 candidate retains Scalar/OpenAPI, health endpoints, typed service clients, a localized XML sitemap and consent-gated analytics. The initial password route still uses a Razor Page with a Blazor content component. Verify public aliases, redirects, member challenges and writes individually against the original site. Track runtime validation in [#822](https://github.com/MALIEV-Co-Ltd/Legacy.Maliev.Web/issues/822), alias parity in [#824](https://github.com/MALIEV-Co-Ltd/Legacy.Maliev.Web/issues/824) and integration in [the migration project](https://github.com/orgs/MALIEV-Co-Ltd/projects/2).

Keep production deployment deferred for Aspire review and explicit approval. The [image publishing workflow](.github/workflows/publish-image.yml) can publish on a main push only when `LEGACY_DEPLOY_ENABLED` is true. Leave deployment disabled during qualification. A passing PR or packaged-image check grants no rollout approval. Live GTM, GA4, Ads and Search Console verification requires independent external-console evidence.

## Current shared dependency and private observation

| Consumer | ServiceDefaults commit | CompatibilityContracts commit |
| --- | --- | --- |
| Web build, Dockerfile, billing, shipping and member-company Web host | `abfd1a32cd6b4e96cd7657eb662d90f0d3dd9de0` | `fe17b8cea8ace3eef5434f8b29c9038f5c975613` |
| Frozen [joined financial proof](tests/fx-joined/candidate-graph.json), Web host | `c9f21151639f1911c780f2084dd2d757b4fb3e73` | `78e48ffc4ee000df0510cba5e7c7a3c4c4d539d7` |

The Web runtime revision retains the reviewed 173d632 graph with Microsoft.Bcl.Cryptography 10.0.16. Historical fixture runtimes use their own pinned preparation scripts. Keep the consumer and fixture graphs independent.

`Program` registers `AddPrivateRequestObservation("web")`. GET `/web/liveness` and `/web/readiness` identify the serving host with an uncached process marker. The private `/internal/diagnostics/observability` probe requires the original connection peer to be loopback and exactly one valid nonce; forwarded headers cannot grant access. This source draft requires hosted consumer and joined validation before acceptance.

## Private Web console boundary

Web selects the existing `PrivateFailureConsoleFormatter` from the Web runtime
revision in the table above after `AddServiceDefaults`. Only the built-in
console logging provider is retained; raw OpenTelemetry log export is excluded.
The shared metrics and tracing registrations and configured exporters remain
unchanged. No other service's default logging provider is changed.

This is the native-console adaptation of original
`f14d3ef9c294783a34d1196050f51f682aab8316`, not a claim that every logging
provider filters customer data. The formatter suppresses Information, Debug and
Trace records even when console category configuration enables them. Failure
records use a fixed message, runtime UTC/assembly/exception provenance, actual W3C
trace/span correlation and bounded scalar fields. Messages, request values,
objects and raw scopes are not serialized.

The five source business codes remain exact. Modern response incidents retain
their nonempty GUID-N identifier and exact round-trip incident time normalized to
UTC; historical arbitrary request trace identifiers are not copied. The
formatter's lowercase timestamp and runtime provenance remain authoritative.
The Web incident logger passes the original exception only to this selected
private sink so its runtime type can be preserved without its message or stack.

Ordinary non-Testing entry-point failures use `PrivateStartupBoundary` and set
exit code 1. Testing startup validation and cancellation failures are rethrown
unchanged without changing the process exit code, so WebApplicationFactory
observes the original failed startup rather than successful completion.
`HostAbortedException` is rethrown unchanged for host discovery/tooling. Startup
tests use an isolated entry writer. Actual incident regressions retain their
serialized console capture and drain the host before checking the selected
private formatter's wire output and request correlation. Existing request observation continues
to own handled-failure and bounded/resettable health records.

The original shared formatter came from PR #93. Preserve its protected-main
verification and confirm each successor at the selected revision before publication.
The Web consumer still requires a reviewed Release build, focused and full tests,
formatting, security and coverage checks for the exact candidate, followed by
protected-main verification. Preserve the historical disposition of [#469](https://github.com/MALIEV-Co-Ltd/Legacy.Maliev.Web/issues/469).
The independent diagnostics requirements in [#466](https://github.com/MALIEV-Co-Ltd/Legacy.Maliev.Web/issues/466)
still need their own runtime evidence.
