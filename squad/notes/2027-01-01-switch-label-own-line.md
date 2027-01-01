# switch-label-own-line

| | |
|---|---|
| Date | 2027-01-01 |
| Run | issue #1560 |
| Pull request | #2572 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question, escalation 5 | One new rule or two, and their texts | Two: RH5122 for labels, RH5123 for the first statement | yes |
| 2 | output question | Which labels are reported | Every label on the line of the code in front of it | yes |
| 3 | output question | Blocks, and a statement behind a stray `;` on the label's line | Both reported, the second without a fix | yes |
| 4 | output question | What the RH5123 fix writes | It moves only the line on which the statement starts | yes |
| 5 | output question | The column of a moved label | Under the closest label above that starts its line, otherwise one level below the line of the `{` | yes |
| 6 | output question | The column the fixes of RH5011, RH5405, RH5406, and RH5407 give a label behind their code | The same as RH5122 | yes |
| 7 | output question | A statement behind a stray `;` below the label | Not reported | yes |

## Cost

Two stops, both output questions before the tests (5 and 2 questions). Two repair rounds. The first came from the spec checker: a claim about which fixes move a label was too wide, in the specs and in two comments. The second came from the full audit: Fix All of RH5405 to RH5407 had moved to the document-order provider, whose cost is quadratic on ordinary code. The audit of that repair passed without a finding. No repair round was caused by the validator.

Spawned more than once: the spec author, five times (shape questions; full draft; amendment after the answers; each repair, the first with a merge of `main`); the implementer, the cleaner, and the spec checker, three times each; the test implementer and the auditor, twice. Every follow-up went to a fresh agent, because the earlier one was large or its cache cold.

The second repair was the most expensive part: its spec author, test implementer, and implementer together took about an hour. `main` was merged three times while the run was open, once with a conflict in the `Uses` row of `sdd/specs/shared/code-fixes.md`.

## Usage

Session `2e4fe804-a1cd-597a-b365-bdecb8c6be83`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 25 | 71 | 145 | 49.919 | 5.235 | 13.659.143 | 248.321 | 0 | 248.321 | 58.570 | 235.661 | 0:10:26 |
| spec-author | 1 | a3c80b7fbb4890657 | Spec author for #1560 | large | medium | 1 | 12 | 24 | 21.234 | 8.776 | 877.253 | 592.130 | 592.130 | 0 | 14.736 | 153.855 | 0:34:34 |
| spec-author | 2 | a86d9c67e7c023902 | Full spec draft for #1560 | large | medium | 1 | 15 | 30 | 46.559 | 18.094 | 1.979.856 | 226.634 | 226.634 | 0 | 15.018 | 218.103 | 0:10:09 |
| skeptic | 1 | a44b0229fd62dbe77 | Skeptic for #1560 | large | high | 1 | 20 | 40 | 39.412 | 21.725 | 2.781.404 | 212.715 | 212.715 | 0 | 14.400 | 203.698 | 0:12:05 |
| spec-author | 3 | a578452e43f8a3e5e | Amend spec draft for #1560 | large | medium | 2 | 10 | 20 | 22.689 | 7.884 | 971.660 | 164.681 | 164.681 | 0 | 15.149 | 156.019 | 0:06:55 |
| test-implementer | 1 | ad4c08ce93f4ae011 | Tests for #1560 | large | medium | 1 | 25 | 50 | 67.841 | 19.022 | 4.933.234 | 285.211 | 285.211 | 0 | 14.961 | 276.094 | 0:14:50 |
| implementer | 1 | a13a5f61d1aa103e6 | Implement #1560 | large | medium | 1 | 16 | 32 | 33.071 | 9.826 | 2.119.550 | 209.994 | 209.994 | 0 | 15.020 | 200.818 | 0:11:27 |
| cleaner | 1 | a4824518900163112 | Clean up #1560 | medium | low | 1 | 11 | 22 | 3.696 | 416 | 380.954 | 49.721 | 49.721 | 0 | 14.861 | 34.862 | 0:03:07 |
| spec-checker | 1 | aec361068d87363da | Spec check for #1560 | medium | medium | 2 | 14 | 28 | 18.255 | 10.968 | 1.377.378 | 161.595 | 161.595 | 0 | 14.521 | 147.076 | 0:02:32 |
| spec-author | 4 | ab0d5dc2643f1e007 | Spec repair and main merge | large | medium | 1 | 20 | 40 | 20.973 | 5.425 | 1.718.222 | 125.007 | 125.007 | 0 | 15.059 | 116.435 | 0:12:18 |
| implementer | 2 | a637e948d47c6b70d | Repair comment finding 2 | large | medium | 1 | 8 | 16 | 5.669 | 608 | 329.155 | 55.591 | 55.591 | 0 | 14.959 | 47.118 | 0:04:19 |
| cleaner | 2 | ae6b0fe25f8b4c6c7 | Clean merged tree #1560 | medium | low | 1 | 6 | 12 | 1.783 | 182 | 121.118 | 21.254 | 21.254 | 0 | 14.879 | 12.863 | 0:02:06 |
| spec-checker | 2 | a517dce41fc16da28 | Repeat spec check #1560 | medium | medium | 1 | 10 | 20 | 10.612 | 5.955 | 632.608 | 120.285 | 120.285 | 0 | 14.514 | 105.773 | 0:03:36 |
| auditor | 1 | af073c273f779bcd8 | Full audit for #1560 | large | high | 1 | 22 | 44 | 43.442 | 18.077 | 4.695.158 | 323.210 | 323.210 | 0 | 14.554 | 308.658 | 0:12:29 |
| spec-author | 5 | ab78ea385b3fa187f | Spec repair round 2 | large | medium | 1 | 18 | 36 | 39.307 | 16.745 | 2.014.270 | 174.409 | 174.409 | 0 | 15.011 | 159.400 | 0:16:56 |
| test-implementer | 2 | aed310494ebf08676 | Tests for repair round 2 | large | medium | 1 | 27 | 54 | 56.547 | 17.534 | 3.964.691 | 667.419 | 667.419 | 0 | 15.078 | 221.474 | 0:32:17 |
| implementer | 3 | ad3afac964a56fc2b | Implement repair round 2 | large | medium | 1 | 15 | 30 | 33.718 | 10.480 | 1.549.702 | 159.612 | 159.612 | 0 | 15.074 | 151.024 | 0:11:49 |
| cleaner | 3 | ae3aab249156e8315 | Clean repair round 2 | medium | low | 1 | 8 | 16 | 2.565 | 490 | 221.848 | 41.490 | 41.490 | 0 | 14.848 | 26.644 | 0:02:44 |
| spec-checker | 3 | a25748d2ddb32d911 | Spec check round 2 | medium | medium | 1 | 12 | 24 | 16.599 | 10.070 | 999.172 | 153.533 | 153.533 | 0 | 14.516 | 139.019 | 0:04:11 |
| auditor | 2 | aded90844c9edf476 | Audit of repair round 2 | large | high | 1 | 19 | 38 | 30.404 | 12.330 | 2.600.963 | 191.162 | 191.162 | 0 | 14.654 | 182.533 | 0:07:29 |
| validator | 1 | a68bcd51c47df09c0 | Validate final tree | small | low | 1 | 11 | 22 | 4.305 | 367 | 320.162 | 211.503 | 211.503 | 0 | 14.492 | 40.831 | 0:27:14 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 298 | 599 | 510.785 | 171.761 | 44.194.261 | 3.636.096 | 3.387.775 | 248.321 |
| medium | 61 | 122 | 53.510 | 28.081 | 3.733.078 | 547.878 | 547.878 | 0 |
| small | 11 | 22 | 4.305 | 367 | 320.162 | 211.503 | 211.503 | 0 |
| **Total** | 370 | 743 | 568.600 | 200.209 | 48.247.501 | 4.395.477 | 4.147.156 | 248.321 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: builds 1 (58 s); test runs ArchitectureTests 4 full, Analyzer.Test 1 focused (471 s).
- skeptic: test runs ArchitectureTests 1 full (111 s).
- test-implementer: builds 4 (134 s); test runs Analyzer.Test 9 focused, Formatter.Test 4 focused, ArchitectureTests 3 full, ArchitectureTests 1 focused (716 s).
- implementer: builds 3 (157 s); test runs Analyzer.Test 13 focused, Formatter.Test 4 focused, ArchitectureTests 4 full (878 s).
- cleaner: builds 4 (194 s); test runs Analyzer.Test 6 focused, Formatter.Test 2 focused (198 s).
- spec-checker: test runs ArchitectureTests 3 full, Analyzer.Test 2 focused (407 s).
- lead: builds 1 (67 s).
- validator: builds 1 (69 s); test runs Analyzer.Test 1 full, Formatter.Test 1 full, Core.Test 1 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (1145 s).

## Decisions taken

10. Worth the maintainer's eye: the fix of RH5405 to RH5407 is withheld for a label behind the body whose column another fix can change, a rare class the answers did not name; and these three rules got a Fix All of their own, because the document-order provider is slow on ordinary code and the batch fixer, used on `main`, drops a closing brace when two reported bodies end at the same token. Both are in the pull request.

## Suggestions

- Question 6 told the maintainer that every other fix leaves a label where it is. That was wrong for nine rules whose fixes lay out a whole construct; the skeptic had not run them, and the spec checker found it after the implementation. A claim of completeness in a question could name the command that checked it.
- The lead took a switch of the Fix All provider into the run (decision 6) without asking what it costs, and no role measured it before the audit. Where a run changes a Fix All provider, the test implementer could write the cost test at once.
- The two corrections of decision 6 (decisions 8 and 9) came one after another, because the lead named a mechanism, the batch fixer, before anyone had compared its results. A decision on a repair could state the required result only.
- The register's rules let an entry go only as an issue, a done cleanup, or by the maintainer. An entry for a rare shape that a run has since specified and tested fits none of them, so the run had to ask the maintainer, who dropped `rh5011-label-behind-break-on-one-line.md`.
