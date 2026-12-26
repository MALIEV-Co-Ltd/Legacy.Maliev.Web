# Legacy.Maliev.Web agent guidance

- Preserve the public and member URL contracts, SEO metadata, canonical and alternate-language links, and Thai/English behavior captured from `maliev-web`.
- Keep the .NET 11 Blazor Web App and same-origin backend-for-frontend. Use static SSR for crawlable pages. The 3D instant quotation mounts scoped interactive server components. Preserve Razor Pages POST handlers, antiforgery, route flags, authorization and fallback renderers until the corresponding replacements pass their route and browser checks.
- Build app-owned Razor components and styles. Keep keyboard cues, responsive layouts and consent behavior accessible. Run the locked browser asset build when changing source styles or scripts and commit the reviewed generated output.
- Web owns no domain database. Keep the shared runtime's EF and health-check compatibility references pinned. Do not introduce a legacy `DbContext`, data project, direct database calls, PayPal, a server-side PDF renderer or database logger.
- Cross-domain reads and writes use typed HTTP clients and explicit DTO contracts. Keep access and refresh tokens on the server. Browser JavaScript must never receive service tokens.
- Preserve consent-safe GTM, GA4, Google Ads, and Search Console instrumentation. No Universal Analytics, PII-bearing analytics events, or tags loaded before consent.
- Google APIs use ADC or Workload Identity for server credentials. Browser identifiers must be configuration-driven and appropriately restricted. Never copy credentials or private source history.
- Barcode rendering, if retained, is a browser concern. Payment UI must not integrate Omise until the dedicated future workflow is approved, and all PayPal behavior is removed.
- Follow the SDK, dependency selection and validation commands in [README.md](README.md). Use Scalar/OpenAPI, MALIEV service defaults, built-in structured logging, output caching, response compression and resilient typed clients. Preserve the separately pinned runtimes for historical proof projects.
- Test product behavior on isolated synthetic fixtures. Use the hosted workflows for their disposable database and service journeys. Production credentials, customer data, real payment activity and deployments are outside migration validation.
- Keep deployments gated for separate explicit approval. Existing GKE and namespace `maliev-legacy` only. Do not add node pools, Cloud SQL, or other paid infrastructure.
- Validate release build, route/SEO/analytics/auth contract tests, browser accessibility, dependency vulnerabilities, container health, and gitleaks before coherent commits.
