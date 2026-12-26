# Web browser evidence · follow-up

The [manifest](manifest.json) associates each set with its separate local .NET 11 source commit, tree, tested application assembly and screenshot digests. Each image is an unmodified Chromium capture of the application running on the loopback interface. Browser requests for external reCAPTCHA scripts were blocked on the four service fallback pages. The only allowed fallback POST changed the local test language. No production session, employee or customer record was used. The shown forms are empty.

| Subject | What to inspect | Captures |
|---|---|---:|
| [Registration](registration) | Form priority at 375px in Thai and desktop layout in English | 2 |
| [Account setup](account-setup) | English and Thai with keyboard focus on the submit action after tabbing through both blank password inputs | 4 |
| [Mobile](mobile) | Open service details for CNC and design at 320px and 375px | 4 |
| [Fallback](fallback) | Five pages rendered with both service and contact route switches off | 10 |
| [Policy](policy) | Published policy text with browser scripting disabled | 7 |

These are local review captures for issues #797, #824, #825, #857, #858 and #859. See each issue for behavioral tests. Route acceptance requires separate verification of the final delivery candidate.
