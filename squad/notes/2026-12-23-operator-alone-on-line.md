# operator-alone-on-line

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issue #1273 |
| Pull request | #2467 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | 8 | An existing claim of the maintainer's own: take it over? | Yes, answered in the prompt | - |
| 2 | output question | RH5302, RH5308: report an operator alone on its line in its column? | Report, with the existing fix | yes |
| 3 | output question | RH5302, RH5308: report it with a comment, directive, or disabled text between it and its operand? | Report, without a fix | yes |
| 4 | output question | RH5302, RH5308: report it behind a comment on its line? | Report, with the fix | yes |
| 5 | output question | Rule pages RH5302 and RH5308: the four new texts? | The new texts | yes |

## Cost

One stop: the batch of four output questions before the test implementer. Lane: behavior-change, every role ran; no issue manager, because no candidate became an issue.

Three repair rounds, none caused by a validator failure:

- Round 1, spec checker: RH5308-004 did not state the one-line result in a `for` header and a tuple, and the change doc did not say what decides the tuple. Spec author, then the test implementer for the new example.
- Round 2, spec checker: the sentence round 1 added claimed too much. Spec author, then the test implementer for the cases the new wording states.
- Round 3, auditor: the new check of RH5308 read the whole span of each branch, which costs quadratic time in nested `false` branches (FC-046, low). Cost test, then a repair of a few lines.

A passing audit with one comment finding followed; the cleaner corrected it under a text-only proof.

Spawned more than once: spec author 4 (draft, answers, two repairs), test implementer 4 (matrix, two repairs, cost test), implementer 2, cleaner 5, spec checker 4, auditor 2. The most expensive spawns were the fourth test implementer, whose cost test needed repeated measurements and two new test helpers, the lead, and the first audit. A usage limit interrupted the fourth test implementer for about two hours; it was continued and lost nothing.

The production change is about 30 lines in two analyzers; most of the run went into the spec sentence on `for` headers and tuples and into the cost test.

## Usage

Session `b7b1026b-6196-5bec-8f4a-d233ff7fdfa6`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 26 | 60 | 118 | 45.613 | 2.942 | 11.517.163 | 407.395 | 0 | 407.395 | 71.823 | 194.716 | 0:08:39 |
| spec-author | 1 | aa473059f434daca4 | Spec author for issue 1273 | large | medium | 1 | 11 | 22 | 25.789 | 7.829 | 928.639 | 139.572 | 139.572 | 0 | 15.983 | 130.493 | 0:10:13 |
| skeptic | 1 | a1c190498ce06e7ea | Skeptic for issue 1273 | large | high | 1 | 14 | 28 | 33.850 | 14.697 | 1.621.560 | 181.955 | 181.955 | 0 | 15.591 | 172.808 | 0:07:40 |
| spec-author | 2 | abced4e4b22843a45 | Amend spec after answers | large | medium | 1 | 7 | 14 | 13.593 | 2.879 | 413.950 | 101.824 | 101.824 | 0 | 15.988 | 92.740 | 0:04:33 |
| test-implementer | 1 | ad5565cd3f5a09516 | Tests for issue 1273 | large | medium | 1 | 15 | 30 | 38.527 | 10.452 | 1.927.158 | 194.303 | 194.303 | 0 | 15.814 | 185.395 | 0:09:10 |
| implementer | 1 | a1d1d553539a21c1c | Implement issue 1273 | large | medium | 1 | 6 | 12 | 6.400 | 1.052 | 294.748 | 78.603 | 78.603 | 0 | 15.777 | 69.729 | 0:03:40 |
| cleaner | 1 | a2d08279399775b89 | Clean the change | medium | low | 1 | 6 | 12 | 2.020 | 117 | 143.910 | 26.186 | 26.186 | 0 | 15.647 | 17.444 | 0:01:31 |
| spec-checker | 1 | a0a9e7cf4cd8726de | Spec check for 1273 | medium | medium | 1 | 8 | 16 | 11.139 | 6.886 | 445.347 | 104.139 | 104.139 | 0 | 15.265 | 95.319 | 0:03:07 |
| spec-author | 3 | a7908d24027e44404 | Repair two spec findings | large | medium | 1 | 7 | 14 | 6.201 | 1.030 | 371.698 | 81.129 | 81.129 | 0 | 15.834 | 72.199 | 0:03:10 |
| test-implementer | 2 | af2c2bf45e88fef20 | Cover the new RH5308-004 example | large | medium | 1 | 6 | 12 | 5.052 | 1.018 | 276.806 | 80.425 | 80.425 | 0 | 15.815 | 71.516 | 0:02:55 |
| cleaner | 2 | afbd96b192619f5d6 | Clean after the repair | medium | low | 1 | 4 | 8 | 1.470 | 126 | 69.955 | 18.241 | 18.241 | 0 | 15.694 | 9.452 | 0:01:30 |
| spec-checker | 2 | ab44c9edd45c33d13 | Spec check of the repair | medium | medium | 1 | 10 | 20 | 10.053 | 4.945 | 454.329 | 73.025 | 73.025 | 0 | 15.307 | 64.163 | 0:03:26 |
| spec-author | 4 | a3971fe847a6dd0d2 | Repair RH5308-004 sentence | large | medium | 1 | 10 | 20 | 19.212 | 6.841 | 870.927 | 151.601 | 151.601 | 0 | 15.948 | 142.557 | 0:06:17 |
| test-implementer | 3 | aa8e8ec3b50cf694b | Cover repaired RH5308-004 cases | large | medium | 1 | 8 | 16 | 10.068 | 2.927 | 595.600 | 121.509 | 121.509 | 0 | 15.971 | 112.444 | 0:03:44 |
| cleaner | 3 | ad7c1609dac14f277 | Clean after second repair | medium | low | 1 | 5 | 10 | 1.640 | 70 | 96.740 | 19.285 | 19.285 | 0 | 15.693 | 10.497 | 0:01:32 |
| spec-checker | 3 | a8e5eb4ebb6e903cb | Spec check of second repair | medium | medium | 1 | 9 | 18 | 9.604 | 5.223 | 414.788 | 83.642 | 83.642 | 0 | 15.302 | 74.785 | 0:03:12 |
| auditor | 1 | aa7f288d50e630283 | Full audit for 1273 | large | high | 1 | 20 | 40 | 32.655 | 12.973 | 3.192.670 | 244.473 | 244.473 | 0 | 15.394 | 235.521 | 0:08:26 |
| test-implementer | 4 | aab2eb5c29460e8b9 | Cost test for RH5308 | large | medium | 2 | 31 | 62 | 53.903 | 18.765 | 3.501.281 | 342.041 | 342.041 | 0 | 15.901 | 167.601 | 0:29:03 |
| implementer | 2 | a7b00d0ebdf63ad0a | Repair RH5308 check cost | large | medium | 1 | 7 | 14 | 5.162 | 1.023 | 283.403 | 58.888 | 58.888 | 0 | 15.928 | 49.863 | 0:03:09 |
| cleaner | 4 | a8e69bd414327b30c | Clean after third repair | medium | low | 1 | 7 | 14 | 2.186 | 181 | 164.229 | 24.237 | 24.237 | 0 | 15.788 | 15.354 | 0:02:14 |
| spec-checker | 4 | aa5a12c0ac46bc81a | Spec check of third repair | medium | medium | 1 | 8 | 16 | 5.616 | 2.026 | 334.023 | 79.777 | 79.777 | 0 | 15.483 | 70.739 | 0:02:11 |
| auditor | 2 | acfa14cd71de91454 | Audit the cost repair | large | high | 1 | 11 | 22 | 20.756 | 8.346 | 948.915 | 138.290 | 138.290 | 0 | 15.628 | 122.664 | 0:03:08 |
| cleaner | 5 | a36ce08f935c481a2 | Correct one test comment | medium | low | 1 | 7 | 14 | 3.390 | 740 | 192.918 | 34.892 | 34.892 | 0 | 16.001 | 25.796 | 0:01:22 |
| validator | 1 | a4782786824a78b60 | Validate the final tree | small | low | 1 | 15 | 30 | 4.976 | 640 | 386.779 | 59.204 | 59.204 | 0 | 15.384 | 19.394 | 0:15:07 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 213 | 424 | 316.781 | 92.774 | 26.744.518 | 2.322.008 | 1.914.613 | 407.395 |
| medium | 64 | 128 | 47.118 | 20.314 | 2.316.239 | 463.424 | 463.424 | 0 |
| small | 15 | 30 | 4.976 | 640 | 386.779 | 59.204 | 59.204 | 0 |
| **Total** | 292 | 582 | 368.875 | 113.728 | 29.447.536 | 2.844.636 | 2.437.241 | 407.395 |

## Time

Durations per spawn, from the table above: lead (main session) 0:08:39 up to the validator's result; spec-author 0:10:13 + 0:04:33 + 0:03:10 + 0:06:17; skeptic 0:07:40; test-implementer 0:09:10 + 0:02:55 + 0:03:44 + 0:29:03; implementer 0:03:40 + 0:03:09; cleaner 0:01:31 + 0:01:30 + 0:01:32 + 0:02:14 + 0:01:22; spec-checker 0:03:07 + 0:03:26 + 0:03:12 + 0:02:11; auditor 0:08:26 + 0:03:08; validator 0:15:07.

From the timing log, which holds only this session's lines; the first session ran no role to its end:

| Role | Builds | Full test runs | Focused test runs | Test time |
|---|---|---|---|---|
| spec-author | - | 4 ArchitectureTests | 1 Analyzer, 1 ArchitectureTests | 438 s |
| test-implementer | - | 4 ArchitectureTests | 16 Analyzer, 8 Formatter | 727 s |
| implementer | - | 2 ArchitectureTests | 6 Analyzer, 3 Formatter | 311 s |
| cleaner | 5 (226 s) | 1 ArchitectureTests | 8 Analyzer, 8 Formatter | 157 s |
| spec-checker | - | 4 ArchitectureTests | - | 401 s |
| auditor | 2 (53 s) | - | - | - |
| validator | 1 (39 s) | 1 each of Analyzer, Formatter, Core, Cli, ArchitectureTests, Tooling, Playground | 1 SelfHosting | 832 s |

Runs of the `cost` project appear as one Analyzer and one Formatter line each; one auditor build is a call that failed on its argument.

## Decisions taken

Six, none about visible output: a requirement of its own per rule, a pointer instead of a restated rule in FMT-BREAK-017, the change doc's wording, asking the base case although issue comments call it decided (they carry the agent footer), amending the draft after the answers in one spawn instead of before, and merging the commits of `main` that arrived after the audit without a second audit: one changes another requirement of a spec file this run also changes, the others touch nothing the run changes apart from the requirement-ID list and the list of cost test classes, and CI checks the merged tree.

## Suggestions

- When a repair adds a sentence to a requirement, the spec author runs the sentence's own condition against inputs on both sides of it before handing over. Round 2 only repaired a sentence round 1 had added: it named a condition ("cannot stand on one line") without checking the constructs that FMT-BREAK-099 and FMT-BREAK-100 count under it.
- The implementer checks the matrix *Cost on the analyzer path* when it adds a read of a node's location or span to a check that runs per nesting level. The finding of round 3 was one such read, and it cost five spawns.
- Skip the cleaner after a repair that adds only data rows to a test, when the test implementer's handover already shows an unchanged `scripts/format.sh` run and a warning-free Release build. Two of the five cleaner spawns repeated exactly these checks.
