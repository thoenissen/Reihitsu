# token-alone-joins

| | |
|---|---|
| Date | 2026-12-21 |
| Run | issues #2103, #2104, #2108 |
| Pull request | #2382 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Join `yield⏎return` / `yield⏎break` | 1A, join | Yes |
| 2 | output question | Join the other statement/directive keyword pairs (`goto⏎case`, `extern⏎alias`, `global⏎using`, `using⏎static`, `using⏎X =`) | 2A, all | Yes |
| 3 | 10 | Declare a comment or directive between those keywords unsupported | 3A, declare | Yes |
| 4 | output question | A range's `..` wrapped outside a list | 4A, join tight | Yes |
| 5 | output question | Spread's and slice's `..` split from what follows | 5A, join | Yes |
| 6 | 10 | Declare a comment or directive next to a range's `..` unsupported | 6A, declare | Yes |
| 7 | output question | Which declaration/directive `;` is joined (rows a–h) | 7A, every row | Yes |
| 8 | 10 | A comment or directive in front of such a `;` | 8A, comment refused, directive kept | Yes |
| 9 | output question | Join behind a directive's / `goto`'s head keyword | 9A, join (and declare comments there) | Yes |
| 10 | output question | Three refusal reason texts | 10A | Yes |
| 11 | 10 | Comment in front of a property initializer's / bodyless accessor's `;` | 11A, declare | Yes |
| 12 | output question | Slice's wrapped property/parenthesized pattern | 12B, join onto `..` | Yes |
| 13 | output question | Attributed accessor's `;` in a one-line list | 13A, list stays one line | Yes |
| 14 | output question | RH5113 rule page sentence on expression-bodied properties | 14A, shorten | Yes |
| 15 | output question | Comment in front of a kept expression body's `;` (confirm 8A's reach, withholds RH3209/RH3210/RH5401 fixes) | 15A, refused | Yes |
| 16 | output question | Reason texts for the gaps 9A declared | 16A | Yes |
| 17 | output question | `..(` vs `.. (` for 12B (question 12 had shown `.. (`) | 17A, `..(` | Yes |

## Cost

- Stops: three question batches (1–8 shape batch; 9–15 before the test implementer; 16–17, raised by the spec author's amendment, before the test implementer).
- The issues' recorded "1.9.0 question round" answers carried the agent footer, so questions 1, 4, and 7 were asked again; the maintainer confirmed each as recorded. A recorded round answer that counts would have saved nothing here (the batch was needed for the neighbours), but questions 16 and 17 cost a third stop: the amendment found reason texts and a spacing that the earlier batches had not shown.
- Spec author spawned eight times: shape question, full draft (fresh: first agent above the cold threshold), amendment after batch 2, recording 16A/17A, three small spec-finding passes (test implementer's and implementer's findings, FMT-SPACE-033), repair round 1.
- One repair round (audit finding #1, high: two rewriters decided a slice's brace — an architecture finding decided as a shared predicate; #2 medium, an untested join; two comment findings). No validator failure caused a repair round.
- The test implementer's first pass missed 19 existing tests that asserted newly refused or joined shapes; the implementer's focused runs found them, and a second test-implementer pass converted them and searched for more (found three). A first-pass search of the test projects for the newly refused shapes would have saved one round trip.
- Most expensive: the first test implementer (640k cache write, 30 min), the first auditor, the skeptic, and the full-draft spec author.

## Usage

Session `08c50be1-bd1b-5acb-9727-f2c069dfbb58`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 26 | 99 | 196 | 59.164 | 8.142 | 18.729.826 | 412.106 | 0 | 412.106 | 66.208 | 205.688 | 0:12:18 |
| spec-author | 1 | a10f1d4150fc18dc8 | Spec author for token-alone-joins | large | medium | 1 | 46 | 92 | 37.834 | 19.103 | 3.900.561 | 125.187 | 125.187 | 0 | 15.591 | 115.441 | 0:06:47 |
| spec-author | 2 | aff1da6dd295815d8 | Spec author full draft | large | medium | 1 | 105 | 212 | 113.374 | 49.303 | 18.697.774 | 272.182 | 272.182 | 0 | 15.713 | 256.471 | 0:23:52 |
| skeptic | 1 | a28bdc43d86c297f7 | Skeptic for token-alone-joins | large | high | 1 | 60 | 120 | 91.700 | 63.042 | 9.549.456 | 259.355 | 259.355 | 0 | 15.085 | 244.272 | 0:14:18 |
| spec-author | 3 | a3d3441deb45a485d | Spec author amendment | large | medium | 1 | 61 | 122 | 52.760 | 18.509 | 6.750.366 | 170.129 | 170.129 | 0 | 16.164 | 153.967 | 0:10:47 |
| test-implementer | 1 | a75723ba9730d3043 | Test implementer token-alone-joins | large | medium | 2 | 211 | 422 | 170.226 | 49.843 | 41.125.458 | 639.586 | 639.586 | 0 | 15.898 | 264.546 | 0:30:11 |
| spec-author | 4 | a034dc1128762aedc | Record answers 16A/17A | large | medium | 1 | 7 | 14 | 4.583 | 355 | 175.183 | 39.068 | 39.068 | 0 | 15.732 | 23.338 | 0:00:35 |
| implementer | 1 | a02aab4ff74bb5580 | Implementer token-alone-joins | large | medium | 2 | 84 | 168 | 71.950 | 25.422 | 15.395.606 | 270.171 | 270.171 | 0 | 16.014 | 260.002 | 0:16:25 |
| spec-author | 5 | a81351548203e73d4 | Spec author repair of findings | large | medium | 1 | 32 | 64 | 20.981 | 7.922 | 2.396.486 | 107.688 | 107.688 | 0 | 15.875 | 97.658 | 0:03:00 |
| test-implementer | 2 | acce89a8ed9e0da88 | Test implementer disputed tests | large | medium | 2 | 79 | 158 | 57.487 | 13.005 | 10.209.959 | 202.535 | 202.535 | 0 | 16.157 | 192.223 | 0:13:13 |
| spec-author | 6 | ac3b8e3cee68b24c1 | Spec author architecture doc fix | large | medium | 1 | 12 | 24 | 4.723 | 415 | 415.194 | 43.740 | 43.740 | 0 | 15.870 | 33.715 | 0:00:40 |
| cleaner | 1 | ab8aa695d402046a8 | Cleaner token-alone-joins | medium | low | 2 | 8 | 16 | 3.931 | 95 | 172.461 | 32.352 | 32.352 | 0 | 15.891 | 16.463 | 0:01:58 |
| spec-author | 7 | acd15e50100aa513b | Spec author FMT-SPACE-033 fix | large | medium | 1 | 11 | 22 | 6.607 | 1.007 | 329.702 | 35.713 | 35.713 | 0 | 15.798 | 26.820 | 0:00:53 |
| test-implementer | 3 | a001fa2c801137c9d | Test implementer FMT-SPACE-033 test | large | medium | 1 | 8 | 16 | 2.705 | 30 | 174.004 | 20.888 | 20.888 | 0 | 15.867 | 11.928 | 0:02:36 |
| spec-checker | 1 | acb73d002deffdcde | Spec checker token-alone-joins | medium | medium | 1 | 14 | 28 | 6.018 | 1.131 | 512.901 | 61.429 | 61.429 | 0 | 15.366 | 46.065 | 0:02:38 |
| auditor | 1 | a23aef73df338cf08 | Auditor token-alone-joins | large | high | 1 | 98 | 196 | 95.703 | 59.590 | 20.316.560 | 322.419 | 322.419 | 0 | 15.362 | 307.059 | 0:22:38 |
| spec-author | 8 | a1a72f97c8ed50497 | Repair 1 spec author | large | medium | 1 | 20 | 40 | 13.598 | 3.342 | 960.067 | 64.228 | 64.228 | 0 | 15.820 | 54.253 | 0:01:54 |
| test-implementer | 4 | ada5821ac9f700a47 | Repair 1 test implementer | large | medium | 1 | 32 | 64 | 27.804 | 8.872 | 2.099.571 | 94.904 | 94.904 | 0 | 15.967 | 85.844 | 0:07:32 |
| implementer | 2 | a49befdc09cd053af | Repair 1 implementer | large | medium | 1 | 16 | 32 | 11.325 | 1.541 | 647.371 | 53.733 | 53.733 | 0 | 15.892 | 44.745 | 0:05:17 |
| cleaner | 2 | af5f25d5891197a0c | Repair 1 cleaner | medium | low | 1 | 8 | 16 | 3.147 | 226 | 167.466 | 22.607 | 22.607 | 0 | 15.805 | 13.708 | 0:01:42 |
| spec-checker | 2 | a1546242291b0f646 | Repair 1 spec checker | medium | medium | 1 | 9 | 18 | 3.112 | 73 | 274.665 | 38.930 | 38.930 | 0 | 15.351 | 30.025 | 0:04:03 |
| auditor | 2 | a40ead9cb06354fbd | Auditor repair round 1 | large | high | 1 | 29 | 58 | 29.234 | 15.941 | 2.977.656 | 150.748 | 150.748 | 0 | 15.396 | 141.795 | 0:05:17 |
| validator | 1 | ae88505033df64d07 | Validator token-alone-joins | small | low | 1 | 11 | 22 | 4.068 | 548 | 245.667 | 133.579 | 133.579 | 0 | 15.248 | 26.870 | 0:30:16 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 1.010 | 2.020 | 871.758 | 345.384 | 154.850.800 | 3.284.380 | 2.872.274 | 412.106 |
| medium | 39 | 78 | 16.208 | 1.525 | 1.127.493 | 155.318 | 155.318 | 0 |
| small | 11 | 22 | 4.068 | 548 | 245.667 | 133.579 | 133.579 | 0 |
| **Total** | 1.060 | 2.120 | 892.034 | 347.457 | 156.223.960 | 3.573.277 | 3.161.171 | 412.106 |

## Time

Spawn durations are the `Duration` column above. From the timing log:

| Role | Full test runs | Focused test runs | Builds | Test time (s) | Build time (s) |
|---|---|---|---|---|---|
| spec-author | 3 (Architecture) | 0 | 0 | 368 | 0 |
| test-implementer | 4 (Architecture) | 16 (Formatter 11, Analyzer 3, Cli 2) | 0 | 903 | 0 |
| implementer | 2 (Architecture) | 12 (Formatter 8, Analyzer 3, Cli 1) | 3 | 469 | 162 |
| cleaner | 1 (Formatter) | 0 | 2 | 89 | 132 |
| spec-checker | 2 (Architecture) | 0 | 0 | 252 | 0 |
| auditor | 3 (Formatter, Analyzer, Cli; mutation run) | 0 | 0 | 427 | 0 |
| validator | 7 (Analyzer, Formatter, Core, Cli, Architecture, Tooling, Playground) | 1 (SelfHosting line-count rows) | 1 | 887 | 52 |
| lead | 0 | 0 | 2 | 0 | 110 |

## Decisions taken

19 decisions. Worth the maintainer's eye: decision 3 (the declaration `;` gap given one owner, `JoinedGapUtilities.GetSemicolonGap`, read by the joins and the precheck, about 110 added production lines, no new type — at the escalation-9 bound but not over it in new structure); decision 16 (a slice's brace through `and`/`or` left operands decided by one predicate both rewriters read; output `.. {` taken as 12B's pattern); decisions 4–7 (answered patterns, listed in the PR).

## Suggestions

- The shape question's batch showed "After" outputs for refused shapes but not their reason texts; questions 10 and 16 followed in two later batches. When an option declares a shape, the spec author's shape question should show the reason text for every gap the option refuses, neighbours included.
- The test implementer's first pass should search the test projects for every newly refused or joined shape (as its second pass did with a script) before handing over; 19 tests reached the implementer as disputes.
