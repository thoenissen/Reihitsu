# 2291-tabs-withhold-fixes

| | |
|---|---|
| Date | 2026-12-24 |
| Run | issue #2291 |
| Pull request | #2454 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Is no fix but RH5601's offered while the file holds a tab RH5601 reports, with that as the whole exception list | Yes | yes |
| 2 | output question | Does a tab count where RH5601 is turned off | Yes | yes |
| 3 | output question | Is a fix offered for a tab in front of a later line of a verbatim or raw string | Yes | yes |
| 4 | output question | Does a tab in another file the fix changes withhold it | No, only the diagnostic's own file counts | yes |
| 5 | output question | Is a fix offered for a tab in front of a later line of a `///` comment | Yes | yes |
| 6 | output question | Does RH5202 keep its condition for a nested tab-indented raw string | Yes | yes |
| 7 | output question | Does a fix that lays out a construct around kept code write a raw string's tab indentation as spaces | Yes | yes |
| 8 | output question | Is a tab copied from a line that begins inside a comment or string written as a space | Yes, one space | yes |
| 9 | output question | Text of the general notes | The corrected text | yes |
| 10 | output question | Do the separate-line attribute rules count a tab in front of the enclosing brace as one column | Yes | yes |
| 11 | output question | Do RH8304, RH8305, and RH8307 keep a copied tab in front of a new later `///` line | Yes | yes |

## Cost

Three question stops: the spec author's first batch (1 to 4), one after the skeptic (5 to 10), and one after the amendment (11). A fourth stop was no question: the session reached its usage limit while the test implementer worked, and the maintainer continued it.

Two repair rounds. The first came from the first spec check: the lead had accepted that a withheld name drops out of its group in a casing Fix All, against SHARED-CASING-010, and the code followed that decision. The second came from the full audit: the RH5110 fix deleted a comment or a directive between a type's closing brace and its semicolon when the body is laid out in full, which this change made reachable for more inputs. The lead first decided to remove the semicolon and keep the text; the tests showed the class to be wider, and the semicolon stays instead, so the test implementer ran twice in that round. No validator failure.

Spawned more than once: spec author six times (questions, full draft, amendment, answer and merge, change-doc repair, the kept semicolon), test implementer seven times (tests, third answer, merge conflict, casing groups, third document, audit finding, changed decision), implementer and spec checker three times each, cleaner four times, auditor twice. No role was skipped. `main` was merged once, with conflicts in one spec and one test file. The run was most expensive in the first test stage (45:54) and the full spec draft (28:38).

## Usage

Session `210b4f07-69da-5c10-9706-9def78812f5f`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 33 | 92 | 180 | 76.155 | 9.788 | 19.926.352 | 647.015 | 0 | 647.015 | 70.752 | 118.538 | 0:30:00 |
| spec-author | 1 | a2a164dba5677c6b0 | Spec author for #2291 | large | medium | 1 | 14 | 28 | 23.066 | 7.742 | 1.421.614 | 151.740 | 151.740 | 0 | 15.760 | 142.884 | 0:06:14 |
| spec-author | 2 | ab4dc8f25f0fe7a96 | Spec author full draft #2291 | large | medium | 1 | 29 | 58 | 63.279 | 21.011 | 5.978.295 | 970.447 | 970.447 | 0 | 15.852 | 329.790 | 0:28:38 |
| skeptic | 1 | ab70f983758b8b3ec | Skeptic for #2291 | large | high | 1 | 24 | 48 | 54.309 | 23.004 | 5.001.732 | 311.698 | 311.698 | 0 | 15.391 | 302.751 | 0:22:29 |
| spec-author | 3 | a80a1a5b2aa497aad | Spec author amendment #2291 | large | medium | 1 | 22 | 44 | 48.067 | 13.090 | 4.686.312 | 311.993 | 311.993 | 0 | 16.122 | 302.775 | 0:13:55 |
| test-implementer | 1 | a859ea513abb3f13c | Test implementer for #2291 | large | medium | 2 | 62 | 124 | 112.500 | 29.780 | 14.117.106 | 883.407 | 883.407 | 0 | 15.981 | 324.678 | 0:45:54 |
| implementer | 1 | a56fb309daecb70a2 | Implementer for #2291 | large | medium | 1 | 20 | 40 | 40.257 | 10.104 | 3.786.542 | 279.084 | 279.084 | 0 | 16.100 | 269.887 | 0:15:30 |
| cleaner | 1 | a8beefe05accfc720 | Cleaner for #2291 | medium | low | 1 | 8 | 16 | 2.982 | 314 | 257.479 | 39.197 | 39.197 | 0 | 15.840 | 30.262 | 0:06:45 |
| test-implementer | 2 | a600149bd2525d03a | Tests for the third answer | large | medium | 1 | 8 | 16 | 7.181 | 892 | 489.491 | 95.129 | 95.129 | 0 | 16.075 | 85.960 | 0:04:57 |
| spec-author | 4 | a1f845427499d30b2 | Spec author follow-up #2291 | large | medium | 3 | 13 | 28 | 13.758 | 2.421 | 1.053.212 | 125.269 | 125.269 | 0 | 16.195 | 115.978 | 0:01:50 |
| test-implementer | 3 | aeac34db36beb128d | Resolve RH5108 test conflict | large | medium | 2 | 7 | 14 | 6.360 | 1.100 | 261.106 | 54.802 | 54.802 | 0 | 16.230 | 45.478 | 0:05:39 |
| spec-checker | 1 | a79f9cbf462850298 | Spec checker for #2291 | medium | medium | 1 | 19 | 38 | 23.395 | 12.713 | 2.401.372 | 196.489 | 196.489 | 0 | 15.634 | 180.857 | 0:05:17 |
| cleaner | 2 | aeceb33aed0772ddf | Cleaner on merged tree | medium | low | 2 | 8 | 16 | 3.841 | 1.040 | 216.972 | 85.748 | 85.748 | 0 | 15.975 | 29.106 | 0:02:20 |
| spec-author | 5 | a6a5f99ffc0b7ca30 | Change doc repair #2291 | large | medium | 1 | 5 | 10 | 2.089 | 82 | 141.934 | 35.060 | 35.060 | 0 | 15.865 | 26.099 | 0:02:22 |
| test-implementer | 4 | aab90611c48d1a3a7 | Casing Fix All group tests | large | medium | 2 | 10 | 20 | 10.816 | 2.659 | 475.200 | 81.050 | 81.050 | 0 | 16.141 | 71.815 | 0:02:14 |
| implementer | 2 | a5fc5da9886f028df | Repair casing Fix All group | large | medium | 1 | 10 | 20 | 13.820 | 3.424 | 575.966 | 99.505 | 99.505 | 0 | 16.060 | 90.348 | 0:07:27 |
| test-implementer | 5 | a89446b9396997c0a | Test for third-document carrier | large | medium | 1 | 9 | 18 | 10.252 | 1.872 | 440.829 | 74.725 | 74.725 | 0 | 16.123 | 65.508 | 0:06:18 |
| spec-checker | 2 | a94bf41ea17a12e4e | Spec check of repair 1 | medium | medium | 1 | 11 | 22 | 12.552 | 6.977 | 739.878 | 116.936 | 116.936 | 0 | 15.595 | 107.786 | 0:03:13 |
| cleaner | 3 | a92b926520b52b39f | Cleaner after repair 1 | medium | low | 2 | 6 | 12 | 1.723 | 34 | 119.075 | 22.681 | 22.681 | 0 | 15.944 | 13.642 | 0:00:09 |
| auditor | 1 | a6c4a2c4eb7d3a791 | Full audit for #2291 | large | high | 1 | 45 | 90 | 58.344 | 19.713 | 10.580.959 | 476.253 | 476.253 | 0 | 15.745 | 106.826 | 0:24:50 |
| test-implementer | 6 | a539d4bd268ace542 | Tests for the audit finding | large | medium | 1 | 21 | 42 | 34.444 | 10.173 | 2.517.055 | 179.770 | 179.770 | 0 | 16.230 | 170.446 | 0:09:49 |
| spec-author | 6 | afd815d33b4f43ce2 | Spec for the kept semicolon | large | medium | 1 | 18 | 36 | 32.723 | 8.480 | 3.093.950 | 259.391 | 259.391 | 0 | 16.184 | 249.051 | 0:14:41 |
| test-implementer | 7 | aa641738e074aeb2c | Adjust semicolon tests | large | medium | 1 | 13 | 26 | 26.633 | 3.433 | 1.407.501 | 182.005 | 182.005 | 0 | 16.200 | 172.711 | 0:07:20 |
| implementer | 3 | acf924329a0fd094d | Implement the kept semicolon | large | medium | 1 | 10 | 20 | 12.643 | 2.243 | 887.853 | 156.386 | 156.386 | 0 | 15.720 | 146.510 | 0:05:48 |
| cleaner | 4 | ab8f88bf85a090e1d | Clean up repair 2 | medium | low | 1 | 6 | 12 | 1.940 | 74 | 140.928 | 34.702 | 34.702 | 0 | 15.488 | 19.216 | 0:03:16 |
| spec-checker | 3 | a73fb763d0639ed4b | Spec check of repair 2 | medium | medium | 1 | 13 | 26 | 15.095 | 8.782 | 1.038.164 | 130.949 | 130.949 | 0 | 15.133 | 121.199 | 0:04:33 |
| auditor | 2 | a85b20ae48b93c432 | Audit of repair 2 | large | high | 1 | 15 | 30 | 19.754 | 6.583 | 1.957.164 | 197.820 | 197.820 | 0 | 15.121 | 189.141 | 0:06:36 |
| validator | 1 | a5f25a78c7774e976 | Validate the final tree | small | low | 2 | 12 | 24 | 4.902 | 947 | 367.772 | 128.630 | 128.630 | 0 | 15.060 | 34.684 | 0:10:26 |
| issue-manager | 1 | a291121653ea440c7 | File the follow-up issue | medium | medium | 1 | 11 | 22 | 6.863 | 2.390 | 526.000 | 78.991 | 78.991 | 0 | 14.807 | 64.186 | 0:02:03 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 447 | 892 | 666.450 | 177.594 | 78.800.173 | 5.572.549 | 4.925.534 | 647.015 |
| medium | 82 | 164 | 68.391 | 32.324 | 5.439.868 | 705.693 | 705.693 | 0 |
| small | 12 | 24 | 4.902 | 947 | 367.772 | 128.630 | 128.630 | 0 |
| **Total** | 541 | 1.080 | 739.743 | 210.865 | 84.607.813 | 6.406.872 | 5.759.857 | 647.015 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 6 full, ArchitectureTests 1 focused (583 s).
- test-implementer: 1 build (79 s); test runs Analyzer.Test 33 focused, ArchitectureTests 9 full, ArchitectureTests 1 focused, Formatter.Test 9 focused (3017 s).
- implementer: 1 build (45 s); test runs Analyzer.Test 8 focused, Formatter.Test 3 focused, Core.Test 1 full, ArchitectureTests 4 full, Core.Test 1 focused, Formatter.Test 1 full (1305 s).
- cleaner: 4 builds (228 s); test runs Analyzer.Test 7 focused, Formatter.Test 7 focused, Core.Test 2 full, ArchitectureTests 4 full, Core.Test 1 focused (948 s).
- spec-checker: test runs ArchitectureTests 3 full, Analyzer.Test 2 focused, Formatter.Test 1 focused (333 s).
- validator: 1 build (57 s); test runs Analyzer.Test 1 full, Formatter.Test 1 full, Core.Test 1 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (1100 s).

## Decisions taken

26. Two were wrong at first and replaced: the casing group above, and the removal of the semicolon.

## Suggestions

- The test implementer enumerated the failing class of the audit finding more widely than the auditor's table did, and that changed the lead's decision. When a finding leaves the lead a choice between repairs, having the class run before the choice is made would have saved one test-implementer spawn here.
