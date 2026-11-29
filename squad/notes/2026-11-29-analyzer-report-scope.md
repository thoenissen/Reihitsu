# analyzer-report-scope

| | |
|---|---|
| Date | 2026-11-29 |
| Run | issues #973, #1298, #1300, #1350, #1452 |
| Pull request | #2020 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | 8 | Batch of five issues over six rules shares no mechanism: keep one run, split in five, or in two | A (one run) | yes |
| 2 | output question | RH1003: a numeric addition counts as one part (`x + y + "a"`, `"a" + (x + y)` not reported) | A | yes |
| 3 | output question | RH1003: a chain converted to `object` is reported | A | yes |
| 4 | output question | RH2006/RH2007: `string.Empty` and conditionals without text are reported | A | yes |
| 5 | output question | RH2006: a `switch` expression without text on any arm is reported | A | yes |
| 6 | output question | RH2002: `async void` explicit interface implementations are reported | A | yes |
| 7 | output question | RH8501: `UnconditionalSuppressMessage` is reported like `SuppressMessage` | A | yes |
| 8 | output question | RH8501: placeholder justification = exact `<Pending>` plus Roslyn's 13 translations | A | yes |
| 9 | output question | RH2109: `@functions` is reported like `@code` | A | yes |
| 10 | output question | RH2109: title and message name `@functions` too | A | yes |
| 11 | output question | RH1003: a `dynamic` chain used as `string` keeps `main`'s report (audit finding) | B | yes |
| 12 | output question | RH1003: `d + (x + y)` with an `int` addition is two parts, not reported | A | yes |

## Cost

Stops: the escalation 8 before the claim, one output-question batch of nine before the test implementer (five of them confirmations of base changes whose only source was agent relay comments), and two single questions asked at once (the audit finding, and a follow-on question the spec author found while applying it, which blocked a test). One repair round, for #973 only: the change from converted type to own type in RH1003 silently dropped `dynamic`-typed chains; the repair added 118 production lines to model `dynamic` chains. After the repair audit, one documentation-only fix proved text-only. The first spec author, test implementer, skeptic, and auditor were the expensive spawns (each about 150-190 thousand context growth), driven by handling five issues over six rules in one agent each.

## Usage

Session `053b13c2-8d7a-57e0-96ab-80d0ea3e48f9`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 23 | 82 | 200 | 36.274 | 5.853 | 10.794.275 | 144.348 | 0 | 144.348 | 53.361 | 127.070 |
| spec-author | 1 | aea9fa715ab804077 | Spec author for five issues | large | medium | 1 | 68 | 136 | 72.900 | 25.015 | 8.569.051 | 186.520 | 186.520 | 0 | 14.263 | 179.216 |
| skeptic | 1 | acc02e865dc642d1d | Skeptic for five issues | large | high | 1 | 49 | 98 | 49.937 | 22.967 | 4.540.557 | 150.792 | 150.792 | 0 | 13.841 | 136.953 |
| spec-author | 2 | af07cd211b23d512f | Spec author: apply maintainer answers | large | medium | 1 | 30 | 60 | 20.847 | 2.976 | 1.777.820 | 79.865 | 79.865 | 0 | 14.582 | 72.242 |
| test-implementer | 1 | a2433471e57369fe2 | Test implementer for five issues | large | medium | 1 | 55 | 110 | 64.480 | 11.245 | 6.275.385 | 189.724 | 189.724 | 0 | 14.299 | 181.741 |
| implementer | 1 | a16e05c036415e957 | Implementer for five issues | large | medium | 1 | 30 | 60 | 26.321 | 3.209 | 2.356.503 | 209.769 | 209.769 | 0 | 14.277 | 100.751 |
| cleaner | 1 | a050a2f4c4ccb531e | Cleaner for five issues | medium | low | 1 | 5 | 10 | 1.809 | 0 | 90.120 | 26.425 | 26.425 | 0 | 13.675 | 12.752 |
| spec-checker | 1 | ae7830673962368e9 | Spec checker for five issues | medium | medium | 1 | 9 | 18 | 3.806 | 217 | 228.639 | 39.790 | 39.790 | 0 | 13.234 | 26.558 |
| auditor | 1 | a74f80de4518a001d | Auditor for five issues | large | high | 1 | 41 | 82 | 40.322 | 21.847 | 4.660.965 | 185.432 | 185.432 | 0 | 13.839 | 171.595 |
| spec-author | 3 | a323faed161576d5b | Spec author: repair round 1 | large | medium | 2 | 22 | 46 | 27.225 | 11.256 | 1.156.782 | 138.284 | 138.284 | 0 | 14.570 | 63.884 |
| test-implementer | 2 | a359e2e21cca18cfa | Test implementer: repair round 1 | large | medium | 1 | 14 | 28 | 10.932 | 1.940 | 598.428 | 55.533 | 55.533 | 0 | 14.401 | 47.448 |
| implementer | 2 | a74f3ca1b345f5f89 | Implementer: repair round 1 | large | medium | 1 | 12 | 24 | 11.777 | 3.178 | 445.319 | 49.110 | 49.110 | 0 | 14.364 | 41.062 |
| cleaner | 2 | a8d4dd757890621d8 | Cleaner: repair round 1 | medium | low | 1 | 4 | 8 | 1.174 | 0 | 47.776 | 17.758 | 17.758 | 0 | 13.700 | 4.060 |
| spec-checker | 2 | a3ba67c598f0d30a5 | Spec checker: repair round 1 | medium | medium | 1 | 6 | 12 | 2.593 | 113 | 124.625 | 38.381 | 38.381 | 0 | 13.312 | 25.071 |
| auditor | 2 | a51ce192adb38b2db | Auditor: repair round 1 | large | high | 1 | 22 | 44 | 28.106 | 17.412 | 1.338.453 | 97.763 | 97.763 | 0 | 13.906 | 83.859 |
| spec-author | 4 | aa6d801925b2d02fb | Spec author: audit doc finding | large | medium | 1 | 9 | 18 | 5.903 | 735 | 285.637 | 48.323 | 48.323 | 0 | 14.396 | 33.929 |
| validator | 1 | a7305924ace61f0db | Validator for final tree | small | low | 1 | 11 | 22 | 4.119 | 331 | 182.920 | 75.473 | 75.473 | 0 | 13.213 | 14.571 |
| issue-manager | 1 | a827c27ce83f6cb43 | Issue manager for follow-ups | medium | medium | 1 | 7 | 14 | 5.574 | 830 | 195.891 | 45.392 | 45.392 | 0 | 17.169 | 28.225 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 434 | 906 | 395.024 | 127.633 | 42.799.175 | 1.535.463 | 1.391.115 | 144.348 |
| medium | 31 | 62 | 14.956 | 1.160 | 687.051 | 167.746 | 167.746 | 0 |
| small | 11 | 22 | 4.119 | 331 | 182.920 | 75.473 | 75.473 | 0 |
| **Total** | 476 | 990 | 414.099 | 129.124 | 43.669.146 | 1.778.682 | 1.634.334 | 144.348 |

## Decisions taken

Ten. Worth a look: decision 4 dropped a user-defined `+` returning `string` in RH1003 as a rare class (still flattened and reported); decision 5 kept a third copy of the SHARED-DIAG-005 walk for RH2006/RH2007 and filed the unification as #2029.

## Suggestions

- Agent-written issues that say "decided by round N (maintainer)" carry no verifiable answer in the issue itself; the run re-asked five such base changes as confirmations. A coordinator that files such issues could link the maintainer's own answer comment, so a run can cite it instead of re-asking.
- Changing which type an analyzer reads (converted vs own type) is a failure class worth a matrix row in `failure-classes.md`: the skeptic enumerated the `object` side but not the `dynamic` side, and the auditor found it.
