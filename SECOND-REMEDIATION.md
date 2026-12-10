# Second remediation

The independent audit was preserved at `7fdc7b5`. The functional build and packaged source were committed as `0dfffcb018df16233a5137fff0d61eac8dd04f07` on `final-remediation-02`. Statuses below describe local evidence for Claude's reverification.

## Findings

| ID | Local disposition | Evidence and remaining work |
|---|---|---|
| C01 | Verified locally | A freshly migrated database accepted two identical Production bootstrap runs. The real Administrator HTTP workflow granted Organizer and SQL confirmed the membership. The operator procedure requires an existing verified Identity account. |
| C02 | Verified locally | Deterministic role and Category collisions yielded controlled HTTP responses. SQL-backed tests covered both orders of an Event/Category race and verified the final persisted state. |
| C03 | Verified locally | Account form length is capped at 256. The long-email HTTP test checks the message and verifies zero inserted users. |
| C04 | Updated | The RTM incorporates the current 137-case release, negative HTTP scenarios and the clean-install UC-007 proof. It retains outstanding hosted and operational rows. |
| C05 | Verified locally | The archive was built and tested from a Git archive of the functional commit. ProductVersion embeds the full commit and the verified SHA-256 appears below. |
| C06 | Verified locally | A challenged registration POST returns through login to GET Details. SQL verifies that the operation was never replayed. |
| C07 | Verified locally | Integration tests verify HTTP 400, 404 and 405 status, the custom pages and `Allow: POST` for the two POST-only command URLs. |
| C08 | Verified locally | The confirmation GET remains read-only. The confirmation form retains the protected cancellation POST and the tests verify the SQL state transition. |
| C09 | Verified by offline reclassification | The original campaign's JSON retains five KILLED and three INCONCLUSIVE independent groups. After tightening signatures for native HTTP aliases and the FK diagnostic, a separate reclassification identifies all eight. The unchanged combined TRX contains the same 12 attributable failures. |
| C10 | Updated | README and handoff document `final-remediation-02`, integration through `main`, owner approval and the bootstrap procedure. Hosted workflows remain pending. |
| C11 | Verified locally | Immediate live Administrator authorization denies existing-cookie GET and POST after SQL removes the membership. The previous Organizer revocation tests also passed. |
| C12 | Partial | Unknown accounts incur a password hash verification and responses remain generic. The existing IP limiter and recovery tests passed. Replayed copied tickets after logout and timing under hosted load remain open. |
| C13 | Verified locally | HTTPS integration tests verified CSP, nosniff and Referrer-Policy alongside protected pages and expected errors. |
| C14 | Implemented | MVC applies title/location limits of 200 and a description limit of 4,000. The SQL columns remain compatible with historical records. Explicit limit-boundary coverage remains pending. |
| C15 | Accepted locally | The SRS leaves published rescheduling into the past open. Existing catalog and registration eligibility continue to exclude started events. A stricter policy requires an instructor decision. |
| C16 | Partial | Added a skip link, stronger focus and feedback styling, and uniquely named cancellation actions. Before/after Edge evidence covers five public pages at six widths. The mobile navigation wraps at 360 and 390 px, with Login alone on a second row at 390 px. Full role-page, contrast, assistive technology, zoom and WCAG 2.2 AA checks remain pending. |
| C17 | Verified locally | The unexpected-error log preserves the recovery reference and includes bounded cause type and SQL number. No exception message is needed for correlation. |
| C18 | Open | Artifact Actions updates and immutable pins remain pending. Hosted runner and OIDC validity remain unverified. |
| C19 | Documented | Production instructions use classic `sqlcmd -I -b`. Claude's execution and the earlier SQL diagnostics retain the rationale for `QUOTED_IDENTIFIER`. |

## Regression and package

| Evidence | Result |
|---|---|
| Debug | 137 approved, zero failures or omissions, zero build errors and warnings. |
| Release | 137 approved, zero failures or omissions, zero build errors and warnings. All 115 historical cases matched by name in both configurations. |
| Mutation | Eight individual groups applied in fresh copies. Each clean baseline passed. The combined run reported 125 passed and 12 failed out of the same 137. Offline validation attributed all failures, passed 11 negative controls and matched all 12 cases across the runs. |
| Original evidence | 95 SHA-256 checks remained identical during offline reclassification. The original result file still records the initial automatic dispositions. |
| Reclassified script | SHA-256 `7996ED61736FFFCAF00F0EB21B0663B62469321C8E1872079917A67A4FAA4C98` |
| Package | `artifacts/second-remediation/cems-release-0dfffcb.zip`, 144 entries. ProductVersion `1.0.0+0dfffcb018df16233a5137fff0d61eac8dd04f07`. |
| Package SHA-256 | `0601B1A72F59D55EDD5A7B47C12AEBCC53A71F1D73F7F4A9D0926EC246093961`. No development settings, test runner, TRX, local database, private-key file or matching credential pattern in the inspected package. |

The mutation campaign's retained folder is `%TEMP%\cems-mutations-1050a5075af8423995b46a1ec6886fce`. It contains `results.json`, `results-reclassified.json`, 18 TRX files and the per-run outputs. The Release TRX and checksum are alongside the ZIP.

## HTTPS and browser evidence

- **Last seat.** Running the extracted, hash-verified ZIP over localhost HTTPS, two independently authenticated sessions fetched separate antiforgery tokens and sent concurrent registration POSTs. Both returned 302. One session saw confirmation and the other saw the full-event message. SQL Server returned `capacity=1`, `registrations=1` and `READ_COMMITTED_SNAPSHOT=ON` in the disposable catalog.
- **Safe unexpected error.** The same ZIP bound to a separate localhost origin with an absent catalog returned Home 200 and Events 500. The generic page and log both recorded `0HNQMD51DSMRB:00000003`. The tested catalog, instance and connection fields were absent from the client response and tested log sink.
- **Responsive and accessibility checks.** Edge captured Home, catalog, event details, login and registration in both releases at 360, 390, 768, 1024, 1440 and 1920 px. All 60 public views fit the viewport horizontally, had one H1, one main landmark, an English document language and zero unlabeled inputs in the DOM checks. At 390 px, the first Tab on Login reached CampusEvents in the older build and Skip to main content in the new build. The 60 reviewed PNGs, two comparison sheets and the browser metrics are in `artifacts/second-remediation/visual`.
- **Integrity and cleanup.** JavaScript SHA-256 `402EAE88E9AA0CACD17AC7D3C96C4DDD3F927EE0F94327F64D30DC7CD6283DEE`. Launcher SHA-256 `35E972B84D14A2D4D4C6EFF31AFE56C9C4039196B49305E2CF0A70A2FF193EBD`. The historical ZIP retained SHA-256 `36B363DECF70626868F6B16539C112419C72E43801FFF9A39F19E6643E37268D`. The catalog fingerprint was unchanged during the version comparison. Afterwards none of the verification ports was listening and LocalDB returned zero matching disposable catalogs. The screenshots contain unfilled authentication forms and fictional catalog data.

## Hosted verification

Actual Azure SQL and App Service compatibility, hosted CI/CD, identity and key persistence across App Service instances, hosted performance, deployment URL and institutional decisions remain **NOT VERIFIED**. Local RCSI uses the same SQL Server option and exercises the application transaction, but it does not cover Azure retries, failover or hosting configuration. Preserve the current bounded operation and surface transient failure until transaction-replay semantics and commit verification are tested on the approved host.
