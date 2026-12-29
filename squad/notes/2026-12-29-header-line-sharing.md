# header-line-sharing

| | |
|---|---|
| Date | 2026-12-29 |
| Run | issues #2252, #2251 |
| Pull request | #2539 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Whether RH5114 reports a using directive behind an extern alias directive or a file-scoped namespace head | A: report and fix; a rule for the extern alias directive itself is wanted too (#2541) | yes |
| 2 | output question | Whether RH5501 and RH5503 report a list behind a directive, with one fix for both sides | A: report and fix; the other own-line attribute rules are wanted too (#2542) | yes |
| 3 | output question | Whether a comment on that line hides the diagnostic | A: report, no fix until the comment is moved | yes |
| 4 | output question | Whether the fix shifts the later lines of a list that spans lines | A: they stay as written | yes |
| 5 | output question | The *How to fix it* text of the two rule pages | A: the new text | yes |

The maintainer added a request for blank lines between the header parts (#2543).

## Cost

One stop, before the tests, and one repair round, caused by the first spec check: four wording findings. While repairing them, the spec author read in the code that the shared separate-line fix deletes text the parser skipped behind a list; it reproduced, on `main` as well, and the run repaired it as an adjacent fix. The full audit passed at once with three text findings, and the one validation passed.

Spawned more than once: the spec author, six times (draft; answers and amendments; four wording findings; the skipped-text requirement, continued once for a note about `main`; one wording finding of the second spec check; one sentence after the audit), the cleaner, three times, and the test implementer, the implementer, and the spec checker, twice each. The two follow-ups to the first repair came from the added defect.

The most expensive spawns were the auditor, the test implementer, and the first spec author, with a context growth of about 277, 204, and 171 thousand tokens. The validation took about 22 minutes, nearly all of it the default test run.

## Usage

Session `8587d726-3cca-56df-ac88-bd6e7b49415f`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 20 | 50 | 95 | 41.384 | 3.896 | 9.039.651 | 216.470 | 0 | 216.470 | 64.757 | 191.814 | 0:13:00 |
| spec-author | 1 | a56437f6cda5d119e | Spec author for #2252, #2251 | large | medium | 1 | 12 | 24 | 34.947 | 13.317 | 1.270.589 | 186.259 | 186.259 | 0 | 15.607 | 170.654 | 0:10:41 |
| skeptic | 1 | aab7077588f38edb0 | Skeptic for #2252, #2251 | large | high | 1 | 11 | 22 | 27.659 | 12.647 | 1.114.188 | 167.389 | 167.389 | 0 | 15.189 | 152.202 | 0:07:15 |
| spec-author | 2 | a28ac2ce7213e3613 | Finish spec after answers | large | medium | 1 | 7 | 14 | 10.814 | 1.801 | 394.034 | 108.000 | 108.000 | 0 | 15.970 | 98.934 | 0:08:04 |
| test-implementer | 1 | a7ec0a37dac9ca6de | Tests for #2252, #2251 | large | medium | 1 | 12 | 24 | 32.388 | 9.311 | 1.571.501 | 213.580 | 213.580 | 0 | 15.845 | 203.579 | 0:07:44 |
| implementer | 1 | a34e5ee2fcbb8045a | Implement #2252, #2251 | large | medium | 1 | 12 | 24 | 22.982 | 5.535 | 1.004.111 | 140.278 | 140.278 | 0 | 15.837 | 130.285 | 0:07:56 |
| cleaner | 1 | ac98e24c266b5d9f6 | Clean #2252, #2251 | medium | low | 1 | 7 | 14 | 2.657 | 282 | 159.758 | 38.021 | 38.021 | 0 | 15.711 | 22.312 | 0:03:30 |
| spec-checker | 1 | a633f1cace21bb5d3 | Spec check #2252, #2251 | medium | medium | 1 | 10 | 20 | 17.025 | 11.150 | 766.984 | 136.159 | 136.159 | 0 | 15.283 | 120.878 | 0:03:51 |
| test-implementer | 2 | a304aa57f7a07fb59 | Test for skipped-text withholding | large | medium | 2 | 14 | 30 | 15.450 | 3.010 | 1.261.881 | 125.879 | 125.879 | 0 | 15.892 | 115.831 | 0:06:14 |
| spec-author | 3 | ae414a172e4ee84fc | Repair spec wording findings | large | medium | 1 | 11 | 22 | 13.097 | 3.931 | 914.410 | 122.276 | 122.276 | 0 | 15.777 | 113.403 | 0:02:07 |
| spec-author | 4 | ac8833bad463be17f | State skipped-text withholding | large | medium | 2 | 11 | 24 | 10.249 | 2.883 | 813.183 | 99.952 | 99.952 | 0 | 15.818 | 91.038 | 0:01:24 |
| implementer | 2 | a7a36b05d9bf75edc | Withhold fix for skipped text | large | medium | 2 | 6 | 12 | 6.711 | 1.174 | 209.732 | 52.668 | 52.668 | 0 | 15.875 | 42.637 | 0:00:44 |
| cleaner | 2 | a6ad00cd8bb8cf51b | Clean after repair round 1 | medium | low | 2 | 6 | 12 | 2.175 | 134 | 125.324 | 29.373 | 29.373 | 0 | 15.786 | 13.589 | 0:01:57 |
| spec-checker | 2 | a8d846fee28cec153 | Spec check of repair 1 | medium | medium | 1 | 7 | 14 | 13.330 | 8.283 | 326.226 | 104.674 | 104.674 | 0 | 15.355 | 89.321 | 0:01:22 |
| spec-author | 5 | a5c7e5b352f8c106f | Fix SHARED-ATTR-008 wording | large | medium | 1 | 7 | 14 | 4.265 | 917 | 247.028 | 48.093 | 48.093 | 0 | 15.748 | 39.249 | 0:03:34 |
| auditor | 1 | afbf5af8eaabfa8f1 | Full audit #2252, #2251 | large | high | 1 | 17 | 34 | 40.516 | 20.495 | 3.102.603 | 292.820 | 292.820 | 0 | 15.396 | 277.426 | 0:10:17 |
| issue-manager | 1 | a3cfe2698cb2290bf | File three follow-up issues | medium | medium | 3 | 11 | 22 | 12.908 | 4.045 | 641.731 | 91.272 | 91.272 | 0 | 15.347 | 75.927 | 0:00:59 |
| cleaner | 3 | ac4e6e86f2ef27a51 | Fix two outdated comments | medium | low | 2 | 6 | 12 | 2.843 | 361 | 133.935 | 34.198 | 34.198 | 0 | 15.794 | 18.406 | 0:00:11 |
| spec-author | 6 | ac3ef40865e722d24 | Fix SHARED-USING-010 sentence | large | medium | 1 | 6 | 12 | 3.248 | 681 | 170.578 | 47.024 | 47.024 | 0 | 15.664 | 37.204 | 0:00:27 |
| validator | 1 | a9983032eafd24ef5 | Full validation #2252, #2251 | small | low | 1 | 10 | 20 | 3.898 | 520 | 168.288 | 84.749 | 84.749 | 0 | 15.258 | 15.789 | 0:22:09 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 176 | 351 | 263.710 | 79.598 | 21.113.489 | 1.820.688 | 1.604.218 | 216.470 |
| medium | 47 | 94 | 50.938 | 24.255 | 2.153.958 | 433.697 | 433.697 | 0 |
| small | 10 | 20 | 3.898 | 520 | 168.288 | 84.749 | 84.749 | 0 |
| **Total** | 233 | 465 | 318.546 | 104.373 | 23.435.735 | 2.339.134 | 2.122.664 | 216.470 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 5 full, Analyzer.Test 1 focused (549 s).
- test-implementer: test runs Analyzer.Test 4 focused, ArchitectureTests 2 full (352 s).
- implementer: builds 3 (153 s); test runs Analyzer.Test 6 focused, SelfHosting.Test 1 focused, Formatter.Test 1 focused, ArchitectureTests 2 full (368 s).
- cleaner: builds 3 (175 s); test runs Analyzer.Test 4 focused, Formatter.Test 1 focused, ArchitectureTests 2 full (216 s).
- spec-checker: test runs ArchitectureTests 1 full (123 s).
- auditor: test runs Analyzer.Test 2 focused, Formatter.Test 1 focused (64 s).
- validator: builds 1 (55 s); test runs Analyzer.Test 1 full, Formatter.Test 1 full, Core.Test 1 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (1252 s).

The lead's check of the defect on `main`, three runs of the Analyzer test project in a separate worktree, is not in the log.

## Decisions taken

17, among them the shared `Reihitsu.Core` helper for the end of a header element and the adjacent fix for skipped text. The cases the pull request's review notes name are the ones worth the maintainer's look.

## Suggestions

- The fixes of a shared base were checked for skipped text only because a role happened to read the neighbouring gap. A failure-class entry "a rewrite of a gap deletes the text the parser skipped in it" would let the skeptic and the auditor look for it in every fix that replaces a gap.
- A requirement whose scope a new requirement narrows (SHARED-ATTR-008 beside SHARED-ATTR-032) was missed by the spec author and the skeptic. Listing the unchanged requirements of the same file that decide the same gap, in the spec author's handover, would have shown it before the tests.
