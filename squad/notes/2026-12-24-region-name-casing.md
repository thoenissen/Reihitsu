# region-name-casing

| | |
|---|---|
| Date | 2026-12-24 |
| Run | issue #1354 |
| Pull request | #2464 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH7308 on a member in a region whose name another rule requires | A: not reported; the list of rules that ignore a required name is complete | yes |
| 2 | output question | RH7311 on two required names that differ only in casing | A: not reported | yes |
| 3 | output question | RH7302, RH7306, RH7307: region and override in a branch the build does not compile | A: a region named after any base type or interface is ignored there | yes |
| 4 | output question | A required name on a region that does not hold the member | A: ignored, the name decides | yes |
| 5 | output question | A sentence about the exception on the RH7302 rule page | A: page unchanged | yes |
| 6 | output question | The whole type, or its base list, is excluded | A: stays reported | yes |
| 7 | output question | The region is compiled, only the override inside it is excluded | A: ignored when the region contains an excluded branch | yes |
| 8 | output question | The region opens before the type's opening brace | A: judged as a region of the type | yes |

## Cost

- Stops: three batches of output questions: five questions after the skeptic, one after the first spec check, two after the first audit. The first audit's agent was stopped by a usage limit after it had committed its handover; nothing was repeated.
- Repair rounds: two. The first followed the first audit: an undecided output for a compiled region around an excluded override, two owners of the type a region directive belongs to, and a sentence of the change doc. The second followed the second audit and changed tests only: two tests that pinned RH7305 and RH7309 against their spec, which the lead had asked for, and a cost test that could not fail for the regression it names. No validator failure caused a round. A smaller correction of spec and one test after the first spec check came before the first audit.
- Spawned more than once: spec author five times (draft, answers, correction after the spec check, round 1, one case in the change doc), test implementer four times, spec checker four times, auditor three times, cleaner three times, implementer twice.
- Most expensive: the first test implementer, then the first auditor and the skeptic. The longest spawns were the validator and the test implementer of round 2, which ran slowed-down versions of the code in a clone.

## Usage

Session `6f070cf4-ba3b-5c6c-98c5-43381f21a32b`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 28 | 72 | 146 | 50.812 | 6.431 | 15.115.885 | 632.111 | 0 | 632.111 | 71.525 | 231.779 | 0:12:17 |
| spec-author | 1 | ae43da603706f15b7 | Spec author for issue 1354 | large | medium | 1 | 14 | 28 | 33.660 | 11.240 | 1.455.127 | 166.951 | 166.951 | 0 | 15.847 | 158.008 | 0:11:15 |
| skeptic | 1 | a7d22f487d7b8ea98 | Skeptic for issue 1354 | large | high | 1 | 13 | 26 | 30.812 | 12.619 | 1.644.942 | 198.253 | 198.253 | 0 | 15.443 | 189.254 | 0:08:01 |
| spec-author | 2 | aa19c3a8c670a2bd2 | Amend specs with maintainer answers | large | medium | 1 | 11 | 22 | 24.795 | 7.257 | 1.185.559 | 163.147 | 163.147 | 0 | 15.865 | 154.186 | 0:09:14 |
| test-implementer | 1 | a70359bbb68f19d3d | Tests for issue 1354 | large | medium | 1 | 19 | 38 | 46.003 | 9.121 | 3.540.027 | 288.102 | 288.102 | 0 | 15.641 | 279.367 | 0:09:03 |
| implementer | 1 | ae6f0645196813883 | Implement issue 1354 | large | medium | 1 | 14 | 28 | 27.521 | 9.289 | 1.601.271 | 177.724 | 177.724 | 0 | 15.615 | 169.012 | 0:09:04 |
| cleaner | 1 | ab589b818a13ce606 | Clean up issue 1354 diff | medium | low | 1 | 8 | 16 | 2.593 | 384 | 232.823 | 33.187 | 33.187 | 0 | 15.525 | 24.567 | 0:03:42 |
| spec-checker | 1 | a665bb81c7ac1750f | Spec check for issue 1354 | medium | medium | 1 | 10 | 20 | 16.761 | 10.209 | 756.251 | 133.497 | 133.497 | 0 | 15.112 | 124.830 | 0:04:21 |
| spec-author | 3 | adbe74d1e762d0cc2 | Repair spec findings with answer | large | medium | 1 | 9 | 18 | 8.746 | 1.914 | 521.247 | 84.572 | 84.572 | 0 | 15.862 | 75.614 | 0:04:23 |
| test-implementer | 2 | a3c6030b5efe17595 | Test for excluded base list | large | medium | 1 | 6 | 12 | 3.685 | 241 | 162.207 | 35.331 | 35.331 | 0 | 15.855 | 26.382 | 0:03:45 |
| spec-checker | 2 | a8bf4118e9c83be2b | Second spec check, issue 1354 | medium | medium | 1 | 8 | 16 | 7.694 | 4.292 | 337.925 | 63.085 | 63.085 | 0 | 15.275 | 54.255 | 0:03:11 |
| auditor | 1 | a97b95b27f6ef4579 | Audit issue 1354 | large | high | 1 | 13 | 26 | 28.920 | 14.175 | 1.817.524 | 247.072 | 247.072 | 0 | 15.286 | 238.228 | 0:08:57 |
| spec-author | 4 | a5ba677297827ff76 | Repair round 1 spec changes | large | medium | 1 | 11 | 22 | 30.140 | 11.413 | 1.211.933 | 170.613 | 170.613 | 0 | 16.190 | 161.327 | 0:12:10 |
| spec-author | 5 | a435a3cb2fe0ab305 | List one case in change doc | large | medium | 1 | 5 | 10 | 2.905 | 609 | 133.138 | 33.602 | 33.602 | 0 | 15.950 | 24.556 | 0:00:23 |
| test-implementer | 3 | ac39a7b2a3fc1fe92 | Repair round 1 tests | large | medium | 2 | 13 | 26 | 27.342 | 6.545 | 1.273.803 | 158.814 | 158.814 | 0 | 16.077 | 149.643 | 0:07:26 |
| implementer | 2 | a202afda9b50088ab | Repair round 1 implementation | large | medium | 1 | 7 | 14 | 8.768 | 2.037 | 300.870 | 65.855 | 65.855 | 0 | 15.967 | 56.791 | 0:04:32 |
| cleaner | 2 | a4c757dbb8a4ae1f0 | Clean up repair round 1 | medium | low | 1 | 7 | 14 | 2.252 | 192 | 192.853 | 31.877 | 31.877 | 0 | 15.879 | 22.903 | 0:03:17 |
| spec-checker | 3 | adc7e98760521d36d | Spec check after repair 1 | medium | medium | 1 | 9 | 18 | 9.999 | 5.080 | 521.822 | 121.779 | 121.779 | 0 | 15.458 | 106.323 | 0:03:52 |
| auditor | 2 | aa51b1eb98d2aef9a | Audit repair round 1 | large | high | 1 | 14 | 28 | 25.574 | 11.602 | 1.432.698 | 338.000 | 338.000 | 0 | 15.633 | 168.126 | 0:17:54 |
| test-implementer | 4 | a0e2923225787cc42 | Repair round 2 tests | large | medium | 1 | 14 | 28 | 13.523 | 3.872 | 823.927 | 270.991 | 270.991 | 0 | 16.039 | 83.821 | 0:29:53 |
| cleaner | 3 | ab24e2f7fd1b2b47a | Clean up repair round 2 | medium | low | 1 | 7 | 14 | 2.570 | 408 | 130.257 | 24.915 | 24.915 | 0 | 15.865 | 9.052 | 0:05:43 |
| spec-checker | 4 | ada13697705312b55 | Spec check after repair 2 | medium | medium | 1 | 6 | 12 | 3.659 | 1.022 | 187.673 | 55.315 | 55.315 | 0 | 15.485 | 46.275 | 0:02:54 |
| auditor | 3 | a753894f9fc0d6be9 | Audit repair round 2 | large | high | 1 | 7 | 14 | 8.569 | 3.002 | 394.856 | 90.459 | 90.459 | 0 | 15.571 | 81.330 | 0:05:05 |
| validator | 1 | a285b0d155265034e | Validate issue 1354 | small | low | 2 | 12 | 24 | 3.490 | 131 | 234.922 | 95.604 | 95.604 | 0 | 15.415 | 18.061 | 0:30:14 |
| issue-manager | 1 | af8d0ab4d57f764af | File follow-up issue | medium | medium | 1 | 8 | 16 | 4.920 | 1.719 | 287.956 | 56.353 | 56.353 | 0 | 15.386 | 46.350 | 0:00:39 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 242 | 486 | 371.775 | 111.367 | 32.615.014 | 3.121.597 | 2.489.486 | 632.111 |
| medium | 63 | 126 | 50.448 | 23.306 | 2.647.560 | 520.008 | 520.008 | 0 |
| small | 12 | 24 | 3.490 | 131 | 234.922 | 95.604 | 95.604 | 0 |
| **Total** | 317 | 636 | 425.713 | 134.804 | 35.497.496 | 3.737.209 | 3.105.098 | 632.111 |

The first session, which made the claim and the intake check, is not in the table.

## Time

Durations per spawn, from the table above: lead (main session) 0:12:17 up to the validator's result; spec-author 0:11:15 + 0:09:14 + 0:04:23 + 0:12:10 + 0:00:23; skeptic 0:08:01; test-implementer 0:09:03 + 0:03:45 + 0:07:26 + 0:29:53; implementer 0:09:04 + 0:04:32; cleaner 0:03:42 + 0:03:17 + 0:05:43; spec-checker 0:04:21 + 0:03:11 + 0:03:52 + 0:02:54; auditor 0:08:57 + 0:17:54 + 0:05:05; validator 0:30:14; issue-manager 0:00:39.

From the timing log, which holds this session's lines (builds 396 s, test runs 7148 s in all):

| Role | Builds | Full test runs | Focused test runs |
|---|---|---|---|
| spec-author | - | 6 ArchitectureTests (666 s) | 1 ArchitectureTests (72 s) |
| test-implementer | - | 4 ArchitectureTests (358 s) | 20 Formatter (95 s), 27 Analyzer (2070 s) |
| implementer | 1 (43 s) | 2 ArchitectureTests (145 s) | 5 Formatter (61 s), 9 Analyzer (252 s) |
| cleaner | 3 (227 s) | 3 ArchitectureTests (214 s) | 6 Formatter (38 s), 7 Analyzer (156 s) |
| spec-checker | - | 4 ArchitectureTests (528 s) | 2 Analyzer (26 s) |
| lead | 1 (54 s) | - | - |
| auditor | - | - | 8 Analyzer (1079 s), 8 Formatter (28 s) |
| validator | 1 (72 s) | 1 each of Analyzer (407 s), Formatter (91 s), Core (11 s), Cli (90 s), ArchitectureTests (124 s), Tooling (530 s), Playground (12 s) | 1 SelfHosting (95 s) |

## Decisions taken

Eighteen. Five carry an answer to a case it does not name, and the pull request shows each as an input: other members in a region with a required name (RH7308), the base interface of an interface in an excluded branch, a nested type that is excluded as a whole, a region in front of a trailing `;`, and an excluded branch that is empty or lies deeper in the region. The others are internal: requirement IDs and their owners, one shared owner for the override names and one for the type of a region directive, the README row, two extra tests, and process steps. Two departures from the process: the amendments the skeptic asked for were written together with the first answers, not before the questions, and the cleaner did not run again for one added test. The candidate about the word "braces" in the spec of RH7305 and RH7309 got no register entry, because the follow-up issue on RH7309 carries that question.

## Suggestions

- When an output question depends on what `#if` excludes, ask it as a table over region, override, and base list, each compiled or excluded. This run asked about the same matrix in three batches, because each role found the next cell; the auditor's table in the first audit showed all six cells at once.
- A cost test for code that caches per syntax tree or per compilation needs a fresh tree for each measured analysis. The verifier now does this in the mode that reads symbols; the failure-class catalog's matrix on cost could name the trap.
