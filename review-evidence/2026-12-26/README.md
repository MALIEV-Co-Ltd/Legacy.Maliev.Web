# Web browser evidence · 26 December 2026

The captures come from three separate local .NET 11 Release candidates running on Kestrel in the Testing environment. Chromium visited loopback pages with outgoing browser connections blocked. The account forms are empty. The career page uses a synthetic job listing. No production session or customer data was used.

The [manifest](manifest.json) identifies each candidate commit and Git tree, viewport width, captured height, file size and SHA-256. The captures document a particular rendering. Recheck the final combined source and hosted workflows before route acceptance.

| Review | Coverage | Captures |
|---|---|---:|
| [Service pages](service-pages) · #844 and #823 | Eight service pages in Thai at 375px and English at 1440px | 16 |
| [Consent](consent) · #857 | English and Thai from 320px to 1440px, before selection | 14 |
| [Routes](routes) · #824 and #858 | Career, services, sign in and registration at 375px and 1440px | 8 |

The consent captures retain the initial renderer, including previously observed page overflow at some widths. The registration captures retain the initial desktop field layout. Neither issue is accepted as final design. Browser tests separately check keyboard access, persisted decisions and route behavior.
