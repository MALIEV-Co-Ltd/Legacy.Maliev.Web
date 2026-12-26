# Homepage and member workflows

Chromium captures of isolated .NET 11 Release builds. The account scenarios use synthetic fixtures with no real customer, order, quotation or payment. No production traffic or release. The [manifest](manifest.json) binds each image to its exact build and report. Local source and tree IDs identify the candidates under test. The gallery branch only stores review evidence.

| Issue | What the captures show |
| --- | --- |
| #818 | English desktop and Thai mobile service previews, then keyboard focus on the directory link. The decorative progress line has five steps. Pointer and keyboard text contrast both measured 17.83 to 1. |
| #866 | English order creation, cancellation and quotation decline notices. Simultaneous tabs, reloads and unrelated navigation produced 32 correct reads across both renderers and languages, up from 16. The first Thai mobile table still overflowed in this run. |
| #868 | The first and last columns of both Thai mobile tables can be reached inside the focused region, with no document overflow. The English desktop tables fit without scrolling. The ring here marks deliberate keyboard focus. All 16 separate touch cases reached the last column. |

The two member capture trees include additional test-only files. Application sources match their listed product commits. The separate touch build includes a quotation validation patch and has its own recorded identity. These results do not establish a protected-main merge, complete route coverage or deployment.
