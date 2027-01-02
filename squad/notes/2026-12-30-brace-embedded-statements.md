# brace-embedded-statements

| | |
|---|---|
| Date | 2026-12-30 |
| Run | issue #2412 |
| Pull request | #2546 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Which bodies get braces, nested statements of one kind included | A: every body | yes |
| 2 | output question | Whether an empty statement gets braces | A: yes | yes |
| 3 | output question, with escalation 10 as option C | Whether comments and directives keep a body unbraced | A: as for `if` today | yes |
| 4 | output question | Whether RH5405 and RH5406 change | A: no | yes |
| 5 | output question, with escalation 10 as option B | A documentation comment in a C# 10 interpolation | A: the body stays unbraced | yes |
| 6 | output question | A conditional group from the header into the body | confirmed: unbraced | yes |
| 7 | output question | Uncompiled `else`, `catch`, or `finally` behind the body | 1A: unbraced | yes |
| 8 | output question | Uncompiled statement inside the body | 2A: unbraced when it holds a `;` | yes |
| 9 | output question | A body in one branch of a group in front of its owner | 1A: braces | yes |
| 10 | output question | An uncompiled statement without a `;` | 2A: unbraced | yes |
| 11 | output question | Which characters of uncompiled code decide | 1A: a `;` or a `}` | yes |
| 12 | output question, with escalation 10 as option C | One rule by cause instead of reading uncompiled code | A: a conditional directive in or behind the body | yes |
| 13 | output question | A conditional directive in the header | a principle instead of an option: what cannot be formatted safely is not formatted, braces are a service and no duty | yes |

## Cost

Seven stops, all output questions, five of them about conditional directives. The maintainer asked at the seventh how many more would come. The answer to it closes the whole class, and it would have fitted the first question about directives.

Repair rounds: two, and one architecture finding between them. Round 1: the first audit found braces that cut off an uncompiled `else`; the repair read the uncompiled code, one condition per shape. The second audit found five more shapes of the same class, so the conditions were replaced by one check on the directives, without reading uncompiled code. Round 2: the validator failed on `CodeBehindEmptyStatementTests.EmptyStatementThatEndsAnotherStatementKeepsItsNeighborsAsAnyOtherStatement` (formatter), which a merge of `origin/main` had brought in with the old output of an empty loop body. The lead's check after the merge was a build and a format check only; no role's focused run covered the merged test.

Spawned more than once: the spec author thirteen times, the test implementer seven times, the spec checker six times, the auditor and the cleaner four times each, the implementer three times, the validator twice. Most of it is the work on the withdrawn conditions.

## Usage

Session `9079919f-ac13-58e4-9b71-478f81e6edd2`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 53 | 122 | 241 | 94.257 | 16.935 | 28.682.822 | 472.857 | 0 | 472.857 | 70.688 | 118.822 | 0:19:31 |
| spec-author | 1 | aae708ca228c61038 | Spec author for #2412 | large | medium | 1 | 11 | 22 | 18.984 | 6.704 | 763.998 | 110.541 | 110.541 | 0 | 15.732 | 101.713 | 0:04:19 |
| spec-author | 2 | a0e9e160bf2ba1829 | Spec author full draft | large | medium | 1 | 21 | 42 | 49.753 | 14.114 | 3.680.216 | 280.009 | 280.009 | 0 | 15.732 | 271.181 | 0:14:20 |
| skeptic | 1 | a854e196688481ec4 | Skeptic for #2412 | large | high | 1 | 19 | 38 | 40.660 | 17.750 | 2.878.527 | 227.026 | 227.026 | 0 | 15.166 | 218.304 | 0:10:15 |
| spec-author | 3 | a33cd7c59d973b07e | Spec amendment after skeptic | large | medium | 1 | 11 | 22 | 16.069 | 3.575 | 948.566 | 143.121 | 143.121 | 0 | 15.923 | 134.102 | 0:05:48 |
| test-implementer | 1 | af82eba4440106cf5 | Test implementer for #2412 | large | medium | 1 | 26 | 52 | 62.254 | 12.386 | 5.778.661 | 329.681 | 329.681 | 0 | 15.786 | 320.801 | 0:11:09 |
| implementer | 1 | ace3b092cd6cdf180 | Implementer for #2412 | large | medium | 1 | 12 | 24 | 18.656 | 5.640 | 942.062 | 235.442 | 235.442 | 0 | 15.785 | 120.783 | 0:11:41 |
| test-implementer | 2 | a4bbb2fb0f6d69be4 | Fix the disputed test | large | medium | 1 | 6 | 12 | 3.519 | 446 | 181.635 | 42.477 | 42.477 | 0 | 15.747 | 32.574 | 0:02:42 |
| cleaner | 1 | a82ccb6e82211d647 | Cleaner for #2412 | medium | low | 1 | 6 | 12 | 1.835 | 265 | 131.836 | 24.003 | 24.003 | 0 | 15.649 | 15.259 | 0:02:06 |
| spec-checker | 1 | af247b1dd6d8c5b3a | Spec checker for #2412 | medium | medium | 1 | 9 | 18 | 11.933 | 6.441 | 635.515 | 131.301 | 131.301 | 0 | 15.235 | 122.511 | 0:03:52 |
| spec-author | 4 | a92bced59e6e5223c | Fix two spec text findings | large | medium | 1 | 6 | 12 | 3.736 | 724 | 156.771 | 37.588 | 37.588 | 0 | 15.738 | 28.754 | 0:02:25 |
| spec-checker | 2 | ac50860ffa528cb15 | Recheck the two text repairs | medium | medium | 1 | 6 | 12 | 2.880 | 378 | 147.260 | 34.464 | 34.464 | 0 | 15.134 | 25.775 | 0:00:19 |
| auditor | 1 | a647e8bb5b750532b | Full audit for #2412 | large | high | 2 | 19 | 38 | 39.986 | 17.069 | 2.523.899 | 226.862 | 226.862 | 0 | 15.378 | 217.926 | 0:17:03 |
| spec-author | 5 | a8c56bf77f1054586 | Repair round 1 specs | large | medium | 1 | 16 | 32 | 44.771 | 18.163 | 1.824.245 | 176.663 | 176.663 | 0 | 16.076 | 167.491 | 0:12:44 |
| spec-author | 6 | a26d1b5a0561d1691 | Amend specs for batch 4 | large | medium | 2 | 19 | 40 | 38.501 | 16.999 | 1.651.220 | 124.074 | 124.074 | 0 | 16.055 | 114.923 | 0:12:34 |
| spec-author | 7 | af1bcf6bc2c32e9e9 | Amend FMT-STRUCT-003 for batch 5 | large | medium | 1 | 11 | 22 | 9.736 | 1.558 | 636.170 | 79.655 | 79.655 | 0 | 16.234 | 70.325 | 0:03:53 |
| test-implementer | 3 | aa7988e06f237ba3a | Repair round 1 tests | large | medium | 1 | 23 | 46 | 46.186 | 11.974 | 3.296.776 | 208.306 | 208.306 | 0 | 16.233 | 198.979 | 0:10:28 |
| implementer | 2 | a9354d147f01ef8ee | Repair round 1 implementer | large | medium | 2 | 16 | 32 | 27.189 | 11.003 | 1.718.711 | 152.935 | 152.935 | 0 | 16.234 | 142.545 | 0:15:53 |
| spec-author | 8 | afb4d793a6fc9fda2 | Correct FMT-STRUCT-026 sentence | large | medium | 1 | 7 | 14 | 5.546 | 1.004 | 283.675 | 62.283 | 62.283 | 0 | 16.049 | 52.078 | 0:00:47 |
| test-implementer | 4 | a44ae14ddc470ef1c | Two RH5403 boundary tests | large | medium | 2 | 11 | 22 | 8.171 | 1.258 | 638.502 | 81.791 | 81.791 | 0 | 16.100 | 71.535 | 0:05:10 |
| spec-author | 9 | aa8aa62ea1cb8ffea | Add the fact to FMT-PIPE-024 | large | medium | 1 | 7 | 14 | 7.164 | 2.244 | 310.537 | 74.065 | 74.065 | 0 | 16.036 | 63.873 | 0:00:56 |
| cleaner | 2 | adfbe88bb596f9bd4 | Cleaner, repair round 1 | medium | low | 1 | 6 | 12 | 1.778 | 115 | 144.514 | 34.134 | 34.134 | 0 | 15.995 | 18.141 | 0:01:53 |
| spec-checker | 3 | a712f25d724ef8c5a | Spec checker, repair round 1 | medium | medium | 1 | 11 | 22 | 11.225 | 5.209 | 682.500 | 97.024 | 97.024 | 0 | 15.701 | 87.768 | 0:04:32 |
| auditor | 2 | a84d79795392e16f5 | Audit of repair round 1 | large | high | 2 | 19 | 38 | 36.531 | 16.723 | 1.852.276 | 283.079 | 283.079 | 0 | 15.862 | 152.883 | 0:21:18 |
| spec-author | 10 | a483c4276aa4554ab | Rewrite FMT-STRUCT-003 to one rule | large | medium | 1 | 24 | 48 | 52.135 | 19.267 | 3.653.190 | 213.027 | 213.027 | 0 | 16.652 | 196.377 | 0:26:07 |
| spec-author | 11 | a3ffe2214fd1438fc | Amend specs for the header condition | large | medium | 1 | 13 | 26 | 29.679 | 15.308 | 1.283.578 | 151.954 | 151.954 | 0 | 16.585 | 142.273 | 0:07:10 |
| test-implementer | 5 | a3af21dd92bf2fae2 | Tests for the final rule | large | medium | 2 | 30 | 60 | 57.180 | 19.228 | 4.610.598 | 381.986 | 381.986 | 0 | 16.628 | 240.959 | 0:20:15 |
| test-implementer | 6 | ae8f49780b1577fcf | Remove tests of the dropped fact | large | medium | 1 | 8 | 16 | 6.194 | 906 | 322.373 | 60.930 | 60.930 | 0 | 16.619 | 51.217 | 0:01:01 |
| implementer | 3 | a319ddae8d332140f | Implement the final rule | large | medium | 3 | 10 | 20 | 18.379 | 7.860 | 631.140 | 93.405 | 93.405 | 0 | 16.885 | 82.364 | 0:06:18 |
| spec-author | 12 | ae226fb08d2390d53 | Drop the unreachable fact | large | medium | 2 | 9 | 18 | 7.353 | 1.484 | 361.963 | 61.095 | 61.095 | 0 | 16.599 | 51.400 | 0:01:09 |
| cleaner | 3 | a35949900eb030ccb | Cleaner after final rule | medium | low | 1 | 7 | 14 | 2.061 | 31 | 164.360 | 33.506 | 33.506 | 0 | 17.292 | 16.216 | 0:02:07 |
| spec-checker | 4 | a09f4d8f0888f434b | Spec checker, final rule | medium | medium | 1 | 14 | 28 | 12.463 | 4.387 | 1.127.491 | 131.403 | 131.403 | 0 | 17.031 | 114.374 | 0:04:00 |
| auditor | 3 | a1438c561c5944eb3 | Audit of the final rule | large | high | 5 | 30 | 62 | 48.095 | 18.140 | 4.697.557 | 420.725 | 420.725 | 0 | 17.235 | 201.388 | 0:32:10 |
| spec-author | 13 | ae1c7cb8d57cb0ae9 | Fix three spec text findings | large | medium | 1 | 7 | 14 | 6.693 | 2.905 | 300.571 | 58.981 | 58.981 | 0 | 17.402 | 48.483 | 0:04:35 |
| spec-checker | 5 | a0d77fcfc77e914f5 | Recheck the three text repairs | medium | medium | 1 | 6 | 12 | 4.978 | 2.795 | 224.229 | 57.720 | 57.720 | 0 | 16.788 | 47.377 | 0:00:31 |
| validator | 1 | a943591a6fb227da2 | Validate the final tree | small | low | 3 | 13 | 26 | 4.770 | 295 | 231.225 | 113.804 | 113.804 | 0 | 16.004 | 16.958 | 0:21:12 |
| issue-manager | 1 | a4017e0b72bee6784 | File two follow-up bugs | medium | medium | 2 | 13 | 28 | 11.349 | 4.445 | 629.110 | 161.396 | 161.396 | 0 | 16.003 | 68.052 | 0:01:24 |
| test-implementer | 7 | a4f1301fa54833700 | Update one stale test | large | medium | 1 | 6 | 12 | 4.305 | 746 | 187.206 | 43.892 | 43.892 | 0 | 16.516 | 33.220 | 0:04:26 |
| cleaner | 4 | abe14c26cfa522f9d | Cleaner for the test repair | medium | low | 1 | 4 | 8 | 1.232 | 49 | 62.336 | 26.147 | 26.147 | 0 | 16.483 | 9.666 | 0:01:38 |
| validator | 2 | a61d3cfeb3ee42e13 | Validate the repaired tree | small | low | 3 | 11 | 22 | 3.764 | 166 | 223.296 | 95.834 | 95.834 | 0 | 16.030 | 18.589 | 0:16:08 |
| spec-checker | 6 | ac670211546f62bc9 | Spec check of the test repair | medium | medium | 1 | 8 | 16 | 5.924 | 2.365 | 313.082 | 67.094 | 67.094 | 0 | 15.978 | 51.118 | 0:00:39 |
| auditor | 4 | a24a4386812f1f7a6 | Audit the test repair | large | high | 2 | 9 | 18 | 8.034 | 1.621 | 564.307 | 97.548 | 97.548 | 0 | 16.204 | 86.727 | 0:00:57 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 528 | 1.057 | 809.716 | 263.734 | 75.361.752 | 4.931.998 | 4.459.141 | 472.857 |
| medium | 90 | 182 | 67.658 | 26.480 | 4.262.233 | 798.192 | 798.192 | 0 |
| small | 24 | 48 | 8.534 | 461 | 454.521 | 209.638 | 209.638 | 0 |
| **Total** | 642 | 1.287 | 885.908 | 290.675 | 80.078.506 | 5.939.828 | 5.466.971 | 472.857 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 11 full (1488 s).
- test-implementer: test runs Analyzer.Test 9 focused, Formatter.Test 9 focused, ArchitectureTests 6 full (1090 s).
- implementer: builds 1 (54 s); test runs Formatter.Test 11 focused, Analyzer.Test 5 focused, ArchitectureTests 4 full, Cli.Test 2 focused, Tooling.Test 1 focused (1426 s).
- cleaner: builds 4 (270 s); test runs Formatter.Test 4 focused, Analyzer.Test 3 focused, Cli.Test 1 focused, Tooling.Test 1 focused (106 s).
- spec-checker: test runs ArchitectureTests 3 full (466 s).
- lead: builds 2 (134 s).
- auditor: builds 2 (123 s).
- validator: builds 2 (175 s); test runs Analyzer.Test 2 full, Formatter.Test 2 full, Core.Test 2 full, Cli.Test 2 full, ArchitectureTests 2 full, Tooling.Test 2 full, Playground.Test 2 full, SelfHosting.Test 2 focused (3162 s).

Prototype and random-input runs of the spec author, the skeptic, and the auditor ran in scratch copies and are not in the log.

## Decisions taken

19. One was withdrawn: number 7 narrowed the reading of uncompiled code by a rule on the token behind it, and the spec author's prototype showed unsafe shapes it let through. The visible ones that follow from an answer are listed in the pull request.

## Suggestions

- When a first question touches `#if`, offer the broad refusal, a conditional directive anywhere near the construct leaves it as written, as an option before any narrower condition. Here it was the sixth question, and it made the code smaller than the conditions it replaced.
- Ask for a principle after the second question of one class, instead of a third set of shapes. The maintainer's answer to the seventh question decided every shape at once.
- After a merge of `origin/main` into a run that changes formatter output, run the test classes the merged commits changed before the audit. It would have saved the second validator run and a repair round.
- A merge can also leave a `Uses` row of a spec stale without a conflict. The architecture tests after the merge show it.
