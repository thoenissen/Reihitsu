# rh3002-remaining-positions

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #2076 |
| Pull request | #2249 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1–6 | output question (shape batch) | Per position group: delimited positions (any content), `?:` condition, prefix `&`/`*`/`^`, range operands, before `switch`/`with`, postfix `++`/`--`/`!` operand | 1A, 2A, 3A, 4A, 5A, 6B | yes (6B departs from the issue) |
| 7 | output question | Range variable alone in `select`/`group` (`select (x)`, `group (x) by`) | B: keep | yes |
| 8 | 9 | New 86-line type only for the stack-depth fallback | A: keep the type; the rule against growing the source for rare cases targets the formatter, not analysis | no (lead recommended B) |
| 9 | output question | `[((..a).ToString()).Length]` and siblings: keep the outer pair although `main` reports it | A: keep | yes |

## Cost

Three question stops plus one escalation. Two repair rounds (audit 10; spec checker 30 — a missing change-doc `Decisions` entry) and three architecture-finding decisions (audits 17, 23, 33), all on one class: how RH3002-013/014 decide a pair when the re-parse is refused for stack depth (statements of ~100 000 terms). The first two fixes stated the decision by position, then by enumerated arms and a value-text spelling; only stating both requirements by their cause as one guard at every depth (decision 18) and then by the parser's exact `with` spelling (decision 21) ended the loop. That loop cost five auditor passes and roughly half of the run's tokens. Two disputed tests (a cost test the spec contradicted; deep tests whose 20 000-term input did not exhaust the stack under optimized JIT). One validator rerun after a formatter wall-clock cost test missed its bound (16.12 vs 16) in a run that changes no formatter path; the rerun passed every project.

## Usage

Session `73a05eae-6212-5390-b51d-68d38b893d63`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 48 | 141 | 352 | 76.678 | 13.638 | 26.282.048 | 549.956 | 0 | 549.956 | 52.775 | 239.803 |
| spec-author | 1 | a34fc8c8e8a252097 | Spec author for #2076 | large | medium | 1 | 23 | 46 | 25.721 | 13.562 | 1.652.481 | 102.640 | 102.640 | 0 | 13.490 | 95.608 |
| spec-author | 2 | a18fa5644be5df111 | Spec author full draft #2076 | large | medium | 1 | 39 | 78 | 60.485 | 35.247 | 3.914.562 | 154.511 | 154.511 | 0 | 13.567 | 147.402 |
| skeptic | 1 | a9accee345643da2d | Skeptic for #2076 | large | high | 1 | 51 | 102 | 88.627 | 64.423 | 6.698.066 | 435.470 | 435.470 | 0 | 13.002 | 222.989 |
| spec-author | 3 | a5b70343fc45ea3e5 | Spec author amendment #2076 | large | medium | 1 | 36 | 72 | 35.564 | 11.791 | 2.419.888 | 98.445 | 98.445 | 0 | 13.631 | 84.816 |
| test-implementer | 1 | afad0e31403d22f9d | Test implementer #2076 | large | medium | 1 | 68 | 136 | 89.276 | 36.878 | 9.734.693 | 229.281 | 229.281 | 0 | 13.489 | 221.607 |
| implementer | 1 | a8a3553ccd11fa62c | Implementer #2076 | large | medium | 1 | 23 | 46 | 19.069 | 7.511 | 1.365.256 | 179.265 | 179.265 | 0 | 13.482 | 83.498 |
| test-implementer | 2 | a51c6ce8aab4d5435 | Test implementer correction #2076 | large | medium | 1 | 12 | 24 | 9.752 | 2.814 | 430.763 | 49.163 | 49.163 | 0 | 13.700 | 41.278 |
| cleaner | 1 | a5c6201dd2faa95bc | Cleaner #2076 | medium | low | 1 | 5 | 10 | 1.112 | 0 | 64.565 | 18.427 | 18.427 | 0 | 13.428 | 5.001 |
| spec-checker | 1 | a45b42b4d702510b5 | Spec checker #2076 | medium | medium | 1 | 8 | 16 | 3.365 | 390 | 179.750 | 40.139 | 40.139 | 0 | 12.963 | 27.178 |
| auditor | 1 | a60d57ad52659b7c6 | Auditor #2076 | large | high | 2 | 64 | 128 | 79.180 | 57.823 | 11.020.018 | 256.359 | 256.359 | 0 | 13.022 | 243.339 |
| spec-author | 4 | abc61c4343d438050 | Spec author repair #2076 | large | medium | 1 | 27 | 54 | 22.710 | 9.778 | 1.745.868 | 98.338 | 98.338 | 0 | 13.587 | 84.753 |
| test-implementer | 3 | afdfbbc102a446142 | Test implementer repair #2076 | large | medium | 1 | 37 | 74 | 28.288 | 8.831 | 2.497.109 | 101.855 | 101.855 | 0 | 13.554 | 94.116 |
| implementer | 2 | a1b98f503098354fa | Implementer repair #2076 | large | medium | 1 | 28 | 56 | 16.844 | 4.875 | 1.105.309 | 172.481 | 172.481 | 0 | 13.528 | 51.337 |
| test-implementer | 4 | aaa076345cf2e8bb5 | Test depth correction #2076 | large | medium | 1 | 22 | 44 | 14.915 | 6.423 | 704.845 | 147.123 | 147.123 | 0 | 13.600 | 39.838 |
| cleaner | 2 | adc96b5cd002af325 | Cleaner repair #2076 | medium | low | 1 | 4 | 8 | 894 | 0 | 54.211 | 20.911 | 20.911 | 0 | 13.434 | 7.479 |
| spec-checker | 2 | a465628377b6ff615 | Spec checker repair #2076 | medium | medium | 1 | 7 | 14 | 2.609 | 225 | 153.607 | 35.959 | 35.959 | 0 | 12.984 | 22.977 |
| auditor | 2 | a5c2b835fa8814beb | Auditor repair #2076 | large | high | 1 | 30 | 60 | 44.881 | 31.632 | 2.744.695 | 148.100 | 148.100 | 0 | 13.105 | 134.997 |
| spec-author | 5 | a90701889f831ded9 | Spec author arch fix #2076 | large | medium | 1 | 30 | 60 | 22.812 | 9.579 | 1.702.885 | 91.927 | 91.927 | 0 | 13.626 | 78.303 |
| test-implementer | 5 | acec8bf56491599da | Test implementer arch fix #2076 | large | medium | 1 | 28 | 56 | 27.948 | 10.324 | 1.782.508 | 90.516 | 90.516 | 0 | 13.590 | 82.741 |
| implementer | 3 | a3bd16633f3639211 | Implementer arch fix #2076 | large | medium | 1 | 26 | 52 | 16.376 | 4.301 | 1.297.425 | 138.101 | 138.101 | 0 | 13.590 | 61.508 |
| cleaner | 3 | a64e4aeb795d0966f | Cleaner after arch fix #2076 | medium | low | 1 | 5 | 10 | 961 | 0 | 64.945 | 17.811 | 17.811 | 0 | 13.428 | 4.385 |
| spec-checker | 3 | a30eb6af1af73899f | Spec checker after arch fix #2076 | medium | medium | 1 | 9 | 18 | 4.004 | 680 | 231.399 | 50.530 | 50.530 | 0 | 12.986 | 37.546 |
| auditor | 3 | a33933ff0dc8f46db | Auditor after arch fix #2076 | large | high | 1 | 31 | 62 | 49.265 | 33.376 | 2.908.999 | 150.196 | 150.196 | 0 | 13.130 | 137.068 |
| spec-author | 6 | a9211634e644949a5 | Spec author decision 18 #2076 | large | medium | 1 | 38 | 76 | 62.200 | 33.316 | 2.996.061 | 122.581 | 122.581 | 0 | 13.629 | 114.767 |
| test-implementer | 6 | a408844ef1b422635 | Test implementer decision 18 #2076 | large | medium | 1 | 37 | 74 | 41.841 | 13.157 | 3.158.625 | 141.399 | 141.399 | 0 | 13.658 | 134.201 |
| implementer | 4 | a354868167c61045e | Implementer decision 18 #2076 | large | medium | 1 | 28 | 56 | 20.082 | 6.295 | 1.557.533 | 145.367 | 145.367 | 0 | 13.652 | 68.744 |
| spec-author | 7 | a772a0176ef58ac67 | Spec author wording fix #2076 | large | medium | 1 | 12 | 24 | 8.791 | 2.259 | 371.623 | 37.875 | 37.875 | 0 | 13.556 | 30.777 |
| test-implementer | 7 | ae4b8b4f6c8a28e6f | Test q10 cell #2076 | large | medium | 1 | 16 | 32 | 10.328 | 2.423 | 613.739 | 47.844 | 47.844 | 0 | 13.545 | 40.759 |
| cleaner | 4 | ab01d459b92a047bd | Cleaner 29 #2076 | medium | low | 1 | 7 | 14 | 1.571 | 30 | 109.718 | 13.166 | 13.166 | 0 | 13.441 | 6.184 |
| spec-checker | 4 | a8b23967e67f5a960 | Spec checker 30 #2076 | medium | medium | 1 | 11 | 22 | 4.134 | 422 | 340.364 | 39.750 | 39.750 | 0 | 13.013 | 32.736 |
| spec-author | 8 | a3e9f5c43f987148d | Spec author batch 3 entry #2076 | large | medium | 1 | 8 | 16 | 3.890 | 323 | 218.444 | 34.091 | 34.091 | 0 | 13.522 | 26.384 |
| spec-checker | 5 | aabfb39fa317b4833 | Spec checker 32 #2076 | medium | medium | 1 | 6 | 12 | 1.876 | 0 | 125.105 | 23.268 | 23.268 | 0 | 13.004 | 16.263 |
| auditor | 4 | ab95db9ba233222f3 | Auditor 33 #2076 | large | high | 1 | 35 | 70 | 45.284 | 28.933 | 3.692.372 | 171.014 | 171.014 | 0 | 13.161 | 163.849 |
| spec-author | 9 | ad6638710f52c06ff | Spec author decision 21 #2076 | large | medium | 1 | 29 | 58 | 23.004 | 6.406 | 1.408.998 | 80.727 | 80.727 | 0 | 13.655 | 67.074 |
| test-implementer | 8 | aa65d1b9d2201d8b4 | Test implementer decision 21 #2076 | large | medium | 1 | 21 | 42 | 14.101 | 2.842 | 975.094 | 66.814 | 66.814 | 0 | 13.623 | 59.006 |
| implementer | 5 | ac5c005248eefccee | Implementer decision 21 #2076 | large | medium | 1 | 16 | 32 | 6.260 | 173 | 458.275 | 63.920 | 63.920 | 0 | 13.570 | 26.876 |
| cleaner | 5 | ada12afeab5542faa | Cleaner 37 #2076 | medium | low | 1 | 6 | 12 | 977 | 0 | 89.700 | 12.262 | 12.262 | 0 | 13.447 | 5.274 |
| spec-checker | 6 | af0567df674400be8 | Spec checker 38 #2076 | medium | medium | 1 | 9 | 18 | 2.932 | 174 | 225.849 | 35.686 | 35.686 | 0 | 12.980 | 28.705 |
| auditor | 5 | ab230a3bfc9ef089d | Auditor 39 #2076 | large | high | 1 | 28 | 56 | 17.920 | 6.072 | 2.037.900 | 109.099 | 109.099 | 0 | 13.123 | 101.972 |
| validator | 1 | a4583fdd4b3f8f06d | Validator #2076 | small | low | 3 | 12 | 26 | 5.588 | 1.163 | 338.216 | 65.637 | 65.637 | 0 | 12.993 | 29.241 |
| issue-manager | 1 | a99c59706e11e724b | Issue manager #2076 | medium | medium | 1 | 9 | 18 | 4.244 | 733 | 265.471 | 37.337 | 37.337 | 0 | 13.005 | 30.308 |
| validator | 2 | a25ae5ea19baa41f9 | Validator rerun #2076 | small | low | 1 | 13 | 26 | 3.736 | 360 | 317.680 | 49.684 | 49.684 | 0 | 12.995 | 19.666 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 984 | 2.038 | 982.092 | 465.005 | 97.496.082 | 4.214.458 | 3.664.502 | 549.956 |
| medium | 86 | 172 | 28.679 | 2.654 | 1.904.684 | 345.246 | 345.246 | 0 |
| small | 25 | 52 | 9.324 | 1.523 | 655.896 | 115.321 | 115.321 | 0 |
| **Total** | 1.095 | 2.262 | 1.020.095 | 469.182 | 100.056.662 | 4.675.025 | 4.125.069 | 549.956 |

## Decisions taken

22 decisions. Worth the maintainer's eye: decision 1 and the RH3002-014 reading that keeps a pair in front of `into` whenever a query ends at the content's last token (also behind kept pairs, decisions 9/19/20); decision 18, which keeps `[((..a) + b)]` (an earlier decision had it reported); and decision 21, which reverses a role's claim that a Unicode-escaped `with` is the keyword — the compiler reads only the exact spelling as the keyword.

## Suggestions

- A fallback that stands in for a parse check (here: a refused re-parse) repeated its class three audits running because each fix restated the parse's result by a different input fact. When a check like this is refused, the lead could route the requirement's own cause as a guard at every depth from the first finding, instead of a fallback-only rule (evidence: audits 10, 17, 23, 33).
- Byte-exact escapes: two roles lost a `\u` escape through a here-document and one built a requirement on the decoded text; the README rule exists, but a role that cites compiler evidence for an escaped spelling could be required to show the `od -c` bytes in its handover.
