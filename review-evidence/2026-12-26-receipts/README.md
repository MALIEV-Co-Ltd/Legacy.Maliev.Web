# Web submission and recovery checks

These captures show the local Release application in Chromium with controlled responses and synthetic form submissions. Nothing was delivered to a live customer or service. The [manifest](manifest.json) records the source trees, tested assemblies, report hashes and image hashes. These are separate verification builds, pending protected-main qualification.

| Area | Scenarios | What was checked |
| --- | ---: | --- |
| Contact and manual quotations | 10 | One submission, a redirect, one receipt and no receipt on refresh, including the rejected-upload outcome |
| Accounts | 28 | Explicit signup prompt, one-time notifications, failed delivery and a separate ordinary visit to Login |
| Incomplete confirmation links | 24 | Localized HTTP 400 with keyboard recovery and no data reflection or authentication completion |

English desktop and Thai mobile scenarios ran with the active and retained renderers. The screenshots show the active implementation. Back and reload requested new documents in these runs. No browser history cache restoration was observed.


- [inquiries/active/contact-en-1440.jpg](inquiries/active/contact-en-1440.jpg)

- [inquiries/active/contact-th-390.jpg](inquiries/active/contact-th-390.jpg)

- [inquiries/active/quotation-en-1440.jpg](inquiries/active/quotation-en-1440.jpg)

- [inquiries/active/quotation-th-390.jpg](inquiries/active/quotation-th-390.jpg)

- [inquiries/rejected/quotation-en-1440.jpg](inquiries/rejected/quotation-en-1440.jpg)

- [inquiries/rejected/quotation-th-390.jpg](inquiries/rejected/quotation-th-390.jpg)

- [accounts/active-en/change-en-1440.jpg](accounts/active-en/change-en-1440.jpg)

- [accounts/active-en/confirmation-en-1440.jpg](accounts/active-en/confirmation-en-1440.jpg)

- [accounts/active-en/recovery-en-1440.jpg](accounts/active-en/recovery-en-1440.jpg)

- [accounts/active-en/signup-en-1440.jpg](accounts/active-en/signup-en-1440.jpg)

- [accounts/active-th/change-th-390.jpg](accounts/active-th/change-th-390.jpg)

- [accounts/active-th/confirmation-th-390.jpg](accounts/active-th/confirmation-th-390.jpg)

- [accounts/active-th/recovery-th-390.jpg](accounts/active-th/recovery-th-390.jpg)

- [accounts/active-th/signup-th-390.jpg](accounts/active-th/signup-th-390.jpg)

- [incomplete/active-en/recovery-en-1440.jpg](incomplete/active-en/recovery-en-1440.jpg)

- [incomplete/active-th/recovery-th-390.jpg](incomplete/active-th/recovery-th-390.jpg)
