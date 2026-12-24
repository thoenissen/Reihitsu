# doc-comments-behind-code

| | |
|---|---|
| Date | 2026-12-24 |
| Run | issues #962, #1533, #2111 |
| Pull request | #2452 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Where a documentation comment behind code that documents nothing goes | A: it stays, laid out like an ordinary comment | yes |
| 2 | output question | The same where the code behind it must start a line | A: only the code moves | yes |
| 3 | output question | The same in a switch section | A: yes, against a recorded decision | yes |
| 4 | output question | `/** */` that ends the line of a type's brace | A: gets its own line | yes |
| 5 | output question | A declaration behind its `/** */` on one line | A: unchanged | yes |
| 6 | output question | `/** */` behind an earlier comment on its line | A: gets its own line | yes |
| 7 | output question | Whether to declare a comment between query clauses unsupported | A: no | yes |
| 8 | output question | A comment behind a using directive that sorting puts in front of a type | C: above its own directive | yes |
| 9 | output question | RH8302 below such a comment | A: not reported | yes |
| 10 | output question | `/* c */ /// d` in front of a statement | A: stays | yes |
| 11 | output question | Conversion of a property with the comment in front of its closing brace | A: not converted | yes |
| 12 | output question | Later `///` lines of a comment that stays | A: keep their column | yes |
| 13 | output question | Several spaces in front of such a comment | B: one space | yes |
| 14 | output question | Blank line below `{ /** a */ // b` of a type | A: removed | yes |
| 15 | output question | Spaces behind a using directive whose comment moved above it | B: one space | no |
| 16 | output question | Several spaces in front of the comment that moves | A: go with it | yes |
| 17 | output question | Blank line below several comments behind a type's brace | A: removed | yes |
| 18 | output question | `using X;    /** a */// b` | A: one space | yes |

## Cost

- Stops: five batches of output questions, no escalation. One answer named no option and was asked back.
- Repair rounds: three of three. The first repaired five findings of the full audit; the second and third only added tests. Between the first and the second, two steps answered findings that repeated an earlier class, by `findings.md`, *A repeated class*, without using a round.
- Audits: seven. The first found two outputs that a second run changed, a tree that did not parse back, and quadratic time. The second and third found the join of two `///` comments, which the first repair had added in a shared place. The fourth to sixth found only missing tests, and the seventh nothing.
- Merges of `main`: seven that brought commits, two of them large. Main gained a rule and an owner for the same decision the run had built, which changed two answered outputs. Two merges cost a spec author, an implementer, and a test implementer each.
- `main` did not build in Release for part of the run; the cleaner took the fix from another open pull request unchanged.
- Spawned more than once: every role but the skeptic and the issue manager. No repair came from a validator failure; all three full runs were green.

## Usage

Session `3a1e2705-2b0f-5023-ad07-ea352b05b1f9`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 67 | 181 | 354 | 163.608 | 19.602 | 44.542.107 | 1.350.206 | 0 | 1.350.206 | 70.772 | 294.847 | 0:41:00 |
| spec-author | 1 | aa251ca7b6432e33e | Spec author for doc comments | large | medium | 1 | 15 | 30 | 29.511 | 10.935 | 2.177.462 | 243.802 | 243.802 | 0 | 15.787 | 234.919 | 0:08:05 |
| spec-author | 2 | a1a5272020a5256a3 | Full spec draft for doc comments | large | medium | 1 | 37 | 74 | 88.261 | 34.381 | 6.890.160 | 481.979 | 481.979 | 0 | 15.839 | 118.240 | 0:28:13 |
| skeptic | 1 | a9a8f68465c25bf90 | Skeptic on the spec draft | large | high | 1 | 32 | 64 | 66.786 | 30.794 | 6.890.929 | 327.037 | 327.037 | 0 | 15.342 | 318.139 | 0:18:43 |
| spec-author | 3 | a4a43b55ac15735ed | Amend spec draft with answers | large | medium | 1 | 17 | 34 | 56.406 | 21.820 | 3.202.558 | 275.531 | 275.531 | 0 | 16.149 | 266.286 | 0:13:41 |
| test-implementer | 1 | a28d5e09fd575a3ef | Write tests for doc comments | large | medium | 2 | 61 | 122 | 107.134 | 24.938 | 11.812.903 | 730.691 | 730.691 | 0 | 15.942 | 276.555 | 0:31:35 |
| implementer | 1 | a7c731273ae874cb5 | Implement doc comment placement | large | medium | 1 | 44 | 88 | 104.320 | 43.608 | 6.450.182 | 569.192 | 569.192 | 0 | 16.119 | 205.314 | 0:34:38 |
| spec-author | 4 | a2546ea1bceefc3f6 | State the directive exception | large | medium | 3 | 21 | 44 | 37.544 | 10.734 | 2.261.893 | 179.416 | 179.416 | 0 | 16.267 | 168.993 | 0:15:20 |
| test-implementer | 2 | a643514dcd7853e66 | Update three stale tests | large | medium | 1 | 14 | 28 | 16.852 | 4.655 | 936.612 | 112.832 | 112.832 | 0 | 16.134 | 102.542 | 0:07:15 |
| test-implementer | 3 | a6a5430ca7454e2ed | Regression tests for the repairs | large | medium | 1 | 14 | 28 | 31.371 | 6.327 | 1.806.322 | 202.095 | 202.095 | 0 | 16.285 | 191.654 | 0:08:41 |
| implementer | 2 | ad7e7422279ab282b | Repair F1, F2, batch 3 answers | large | medium | 1 | 25 | 50 | 37.345 | 11.206 | 3.052.716 | 886.194 | 886.194 | 0 | 16.387 | 188.764 | 0:50:50 |
| spec-author | 5 | aafbee9748d619aee | State batch 4 answers | large | medium | 1 | 15 | 30 | 30.937 | 11.727 | 2.803.309 | 285.036 | 285.036 | 0 | 16.439 | 268.599 | 0:08:40 |
| test-implementer | 4 | aa285c43d1bd1056f | Pin batch 4 and 5 answers | large | medium | 1 | 14 | 28 | 18.628 | 3.575 | 1.239.188 | 144.589 | 144.589 | 0 | 16.658 | 127.933 | 0:09:01 |
| spec-author | 6 | a0149bdab3c7010c6 | State batch 5 and decision 14 | large | medium | 2 | 12 | 24 | 18.693 | 5.771 | 1.030.315 | 137.081 | 137.081 | 0 | 16.749 | 120.334 | 0:09:03 |
| implementer | 3 | a58eeb7f00835266d | Build the batch 5 answer | large | medium | 1 | 11 | 24 | 10.648 | 1.728 | 459.378 | 61.420 | 61.420 | 0 | 16.541 | 51.782 | 0:04:25 |
| test-implementer | 5 | abb0f51268780238c | Add four spacing test rows | large | medium | 1 | 4 | 8 | 2.326 | 214 | 84.559 | 26.671 | 26.671 | 0 | 16.453 | 17.124 | 0:00:43 |
| spec-author | 7 | aeaf4c2e3dce08563 | Merge main: specs | large | medium | 1 | 26 | 52 | 42.479 | 14.884 | 4.686.499 | 452.166 | 452.166 | 0 | 16.655 | 97.525 | 0:08:26 |
| implementer | 4 | a2a461b6907276989 | Merge main: production code | large | medium | 1 | 23 | 46 | 26.866 | 6.248 | 3.601.872 | 668.863 | 668.863 | 0 | 16.771 | 225.683 | 0:31:01 |
| test-implementer | 6 | aa5355bc5d1bf513e | Merge main: tests and commit | large | medium | 1 | 13 | 26 | 20.328 | 4.351 | 1.683.103 | 190.228 | 190.228 | 0 | 16.726 | 180.408 | 0:05:33 |
| cleaner | 1 | a593073af359da17e | Format and Release build | medium | low | 1 | 8 | 16 | 2.907 | 388 | 226.849 | 41.142 | 41.142 | 0 | 16.302 | 24.842 | 0:02:21 |
| spec-checker | 1 | a3a7b8edb03af0990 | Check specs, docs, test tags | medium | medium | 1 | 45 | 90 | 41.468 | 20.279 | 8.324.172 | 300.890 | 300.890 | 0 | 16.005 | 284.887 | 0:06:56 |
| test-implementer | 7 | a2d08e096f708253c | Cover nine untested statements | large | medium | 1 | 9 | 18 | 13.785 | 1.979 | 632.348 | 119.022 | 119.022 | 0 | 16.553 | 109.375 | 0:04:27 |
| cleaner | 2 | a12e9b3bee91fbc83 | Fix build, format, Release build | medium | low | 1 | 9 | 18 | 3.799 | 513 | 226.772 | 70.055 | 70.055 | 0 | 16.639 | 22.562 | 0:09:29 |
| spec-checker | 2 | a74d8bc10739bbf3c | Check the nine new tests | medium | medium | 1 | 7 | 14 | 5.970 | 2.722 | 307.533 | 68.435 | 68.435 | 0 | 14.904 | 59.976 | 0:00:37 |
| auditor | 1 | aebea4d4d62a55bbd | Full audit of the run | large | high | 2 | 62 | 124 | 82.162 | 24.375 | 14.433.173 | 483.704 | 483.704 | 0 | 15.383 | 108.986 | 0:34:38 |
| test-implementer | 8 | a837651b81d4ec7f2 | Reproduce the audit findings | large | medium | 1 | 18 | 36 | 25.672 | 6.581 | 2.229.380 | 381.080 | 381.080 | 0 | 15.905 | 180.670 | 0:22:41 |
| implementer | 5 | a5faced26d402fd62 | Repair the five findings | large | medium | 2 | 32 | 64 | 56.051 | 23.776 | 5.146.548 | 953.263 | 953.263 | 0 | 16.108 | 243.439 | 1:01:14 |
| spec-author | 8 | a51db17df717c39d5 | Merge main: specs, blank-line exception | large | medium | 1 | 25 | 50 | 30.480 | 7.536 | 4.912.743 | 580.071 | 580.071 | 0 | 15.960 | 283.014 | 0:22:02 |
| implementer | 6 | aaf853a2c55f3a4f3 | Merge main: check production code | large | medium | 2 | 27 | 54 | 24.963 | 6.653 | 3.271.898 | 848.270 | 848.270 | 0 | 16.077 | 189.179 | 0:57:55 |
| test-implementer | 9 | a89334a2fddad4c89 | Merge main: tests and commit | large | medium | 1 | 18 | 36 | 25.753 | 4.228 | 1.861.252 | 144.944 | 144.944 | 0 | 16.110 | 134.678 | 0:08:03 |
| spec-author | 9 | ae7b0a3e0cb78ba9f | Resolve one spec header conflict | large | medium | 1 | 6 | 12 | 4.469 | 675 | 233.735 | 61.508 | 61.508 | 0 | 15.669 | 51.683 | 0:00:37 |
| cleaner | 3 | a0ad0b176a11708b8 | Format, build with stricter rules | medium | low | 1 | 9 | 18 | 4.746 | 956 | 236.760 | 38.209 | 38.209 | 0 | 15.874 | 22.337 | 0:06:58 |
| spec-checker | 3 | a92fba4673ad0a91d | Check the repair's spec delta | medium | medium | 1 | 21 | 42 | 20.042 | 10.673 | 1.854.383 | 131.378 | 131.378 | 0 | 15.232 | 116.148 | 0:02:18 |
| auditor | 2 | ad44cf3f2a504ddce | Audit the repair round | large | high | 2 | 27 | 54 | 56.842 | 22.259 | 4.843.452 | 287.706 | 287.706 | 0 | 15.612 | 272.096 | 0:19:24 |
| spec-author | 10 | a00e36156f1982971 | Specify the refused comment class | large | medium | 1 | 15 | 30 | 28.819 | 11.082 | 1.677.435 | 174.246 | 174.246 | 0 | 16.013 | 164.077 | 0:09:43 |
| test-implementer | 10 | a2ae946b5a44efbc3 | Tests for the refused class | large | medium | 1 | 15 | 30 | 41.657 | 10.773 | 1.932.825 | 209.281 | 209.281 | 0 | 16.138 | 198.987 | 0:13:53 |
| implementer | 7 | ac903e94f3d2c2626 | One owner for adjacent comments | large | medium | 1 | 19 | 38 | 31.956 | 8.272 | 2.198.040 | 357.341 | 357.341 | 0 | 16.197 | 181.495 | 0:21:59 |
| spec-author | 11 | aca96e37835fbc2a1 | State the exception by its cause | large | medium | 1 | 5 | 10 | 4.137 | 1.053 | 114.212 | 36.794 | 36.794 | 0 | 15.691 | 28.007 | 0:00:31 |
| test-implementer | 11 | a3847452483503ca6 | Align helper, add header test | large | medium | 2 | 9 | 18 | 17.652 | 4.929 | 507.983 | 91.901 | 91.901 | 0 | 15.965 | 82.842 | 0:05:31 |
| spec-author | 12 | aa48c39e0c449d23b | Resolve one spec merge conflict | large | medium | 1 | 7 | 14 | 4.255 | 395 | 305.661 | 81.737 | 81.737 | 0 | 15.610 | 73.031 | 0:00:32 |
| cleaner | 4 | a427b39f8269f135f | Format and Release build | medium | low | 1 | 5 | 10 | 2.370 | 320 | 122.107 | 38.024 | 38.024 | 0 | 15.762 | 22.264 | 0:03:18 |
| spec-checker | 4 | a4d4051e3547346ba | Check the second repair's delta | medium | medium | 1 | 11 | 22 | 13.152 | 6.603 | 775.183 | 113.396 | 113.396 | 0 | 15.121 | 98.277 | 0:01:25 |
| auditor | 3 | add339779d4163082 | Audit the second repair | large | high | 3 | 30 | 60 | 48.066 | 17.134 | 5.172.239 | 249.481 | 249.481 | 0 | 15.580 | 239.284 | 0:15:03 |
| spec-author | 13 | a38cedf306533383d | Narrow the comment join | large | medium | 1 | 9 | 18 | 10.456 | 3.919 | 459.097 | 79.477 | 79.477 | 0 | 15.865 | 69.456 | 0:01:27 |
| test-implementer | 12 | a69d7d78626a102eb | Tests for the narrowed join | large | medium | 1 | 13 | 26 | 32.101 | 14.351 | 1.015.293 | 117.353 | 117.353 | 0 | 16.112 | 108.147 | 0:12:10 |
| implementer | 8 | aaea93ab2d95c21cb | Narrow the join in code | large | medium | 1 | 15 | 30 | 15.382 | 2.742 | 989.564 | 90.832 | 90.832 | 0 | 16.083 | 81.652 | 0:09:42 |
| cleaner | 5 | afb98c6c32d8566bd | Format and Release build | medium | low | 1 | 5 | 10 | 2.050 | 214 | 119.003 | 27.230 | 27.230 | 0 | 15.842 | 18.293 | 0:03:20 |
| spec-checker | 5 | ae2314b0f3502611a | Check the narrowed-join delta | medium | medium | 1 | 9 | 18 | 7.990 | 4.225 | 374.855 | 70.426 | 70.426 | 0 | 15.239 | 61.632 | 0:01:02 |
| auditor | 4 | a25d70f5e64416f26 | Audit the narrowed join | large | high | 2 | 30 | 60 | 35.029 | 14.381 | 4.285.483 | 189.976 | 189.976 | 0 | 15.628 | 179.731 | 0:25:42 |
| test-implementer | 13 | a8090e27b93ea490f | Pin the join's middle case | large | medium | 1 | 9 | 18 | 6.729 | 701 | 564.181 | 98.827 | 98.827 | 0 | 15.934 | 89.799 | 0:04:42 |
| issue-manager | 1 | a52f7d2fb6d2fd86b | File the two follow-up issues | medium | medium | 2 | 18 | 36 | 15.664 | 5.785 | 1.165.687 | 97.490 | 97.490 | 0 | 15.395 | 87.478 | 0:11:17 |
| validator | 1 | a95c7062e26deee10 | Full build and test run | small | low | 3 | 12 | 24 | 4.545 | 515 | 196.513 | 155.353 | 155.353 | 0 | 15.293 | 19.912 | 0:18:20 |
| auditor | 5 | a13c8ba8f7bfe19a4 | Audit the added tests | large | high | 2 | 18 | 36 | 18.342 | 5.097 | 1.460.134 | 213.535 | 213.535 | 0 | 15.310 | 104.769 | 0:14:50 |
| test-implementer | 14 | a76702ed6c033bc94 | Pin every condition by mutation | large | medium | 3 | 26 | 52 | 45.705 | 15.027 | 3.697.429 | 214.573 | 214.573 | 0 | 16.293 | 205.186 | 0:30:22 |
| validator | 2 | a56f536833cc3e571 | Final build and test run | small | low | 1 | 14 | 28 | 6.252 | 1.333 | 374.575 | 130.473 | 130.473 | 0 | 15.111 | 33.039 | 0:24:55 |
| auditor | 6 | a38e823bdfe7e00b3 | Audit the mutation tests | large | high | 2 | 16 | 32 | 22.503 | 6.483 | 1.127.049 | 330.502 | 330.502 | 0 | 15.125 | 113.834 | 0:21:20 |
| test-implementer | 15 | a76aa01c7bc185182 | Pin the three last members | large | medium | 1 | 9 | 18 | 6.082 | 401 | 384.671 | 53.978 | 53.978 | 0 | 15.693 | 45.191 | 0:06:13 |
| validator | 3 | a70224971734cd81b | Validate the final tree | small | low | 2 | 16 | 32 | 9.205 | 3.032 | 517.871 | 118.651 | 118.651 | 0 | 15.100 | 35.622 | 0:18:34 |
| auditor | 7 | ae9d57308bc076b5d | Audit the three last tests | large | high | 1 | 9 | 18 | 9.604 | 2.379 | 464.720 | 83.373 | 83.373 | 0 | 15.039 | 74.776 | 0:03:31 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 1.057 | 2.110 | 1.608.695 | 484.679 | 169.532.612 | 13.857.804 | 12.507.598 | 1.350.206 |
| medium | 147 | 294 | 120.158 | 52.678 | 13.733.304 | 996.675 | 996.675 | 0 |
| small | 42 | 84 | 20.002 | 4.880 | 1.088.959 | 404.477 | 404.477 | 0 |
| **Total** | 1.246 | 2.488 | 1.748.855 | 542.237 | 184.354.875 | 15.258.956 | 13.908.750 | 1.350.206 |

## Time

The duration of each spawn is in the `Duration` column above. From the timing log; "full" is a whole test project:

| Role | Builds | Test runs | Test time |
|---|---|---|---|
| spec-author | 1 (0:01:18) | 8 full ArchitectureTests | 0:14:56 |
| test-implementer | 40 (0:36:18) | 1 focused Core.Test, 36 focused Formatter.Test, 23 focused Analyzer.Test, 22 full ArchitectureTests | 1:07:42 |
| implementer | 30 (0:27:17) | 20 focused Analyzer.Test, 26 focused Formatter.Test, 3 full Core.Test, 13 full ArchitectureTests, 1 focused Core.Test, 1 focused Cli.Test, 1 focused SelfHosting.Test | 1:21:29 |
| cleaner | 7 (0:06:26) | 8 focused Analyzer.Test, 6 focused Formatter.Test, 4 full ArchitectureTests, 1 full Analyzer.Test, 1 full Formatter.Test | 0:22:47 |
| lead | 2 (0:01:20) | – | 0:00:00 |
| spec-checker | 0 (0:00:00) | 2 full ArchitectureTests | 0:01:51 |
| validator | 3 (0:05:43) | 3 full Analyzer.Test, 3 full Formatter.Test, 3 full Core.Test, 3 full Cli.Test, 3 full ArchitectureTests, 3 full Tooling.Test, 3 full Playground.Test, 3 focused SelfHosting.Test | 1:48:21 |

Runs of one role that overlapped are summed, so their wall-clock time is shorter. The auditors ran their fixtures and test copies without a log line. One pair of cost tests took eight minutes while it was red. The failed runs are new tests before the change, and one run against a deliberately changed copy.

## Decisions taken

39. The pull request names those a maintainer may want to overrule. Two outputs follow `main`'s rule on comments that touch code instead of the wording of an earlier answer; the maintainer was told in the chat and the pull request shows both.

Register entries whose defect is gone and that only the maintainer can drop: `doc-comment-in-front-of-embedded-statement-moved`, `doc-comment-behind-goto-label-colon-moved`, `doc-comment-before-interpolation-alignment-comma`, `blank-line-below-comment-behind-doc-comment-before-closing-brace`.

## Suggestions

- When an audit finds a condition without a test, the repair could break every condition of that method once, instead of adding the case the audit names. Three audits each found the next missing member; one pass over 49 mutants found thirteen more, and missed only the method it was not told about.
- A repair that adds a general step to a shared helper could be compared with the output before it on shapes the finding does not name. The join of two comments was added that way and cost two more audits.
- A long run on a busy component meets `main` often. Checking open pull requests for the same files at the claim would have shown the parallel rule on comment spacing earlier.
