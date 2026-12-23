# wrap-remaining-constructs

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issues #2229, #2230 |
| Pull request | #2431 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1.1 | output question | A comparison with `null`, `true`, `false`, or a number | B, no break point | Yes |
| 1.2 | output question | Operators of the same rank | A, all break together | Yes |
| 1.3 | output question | An array initializer over the limit | A, one element per line | Yes |
| 1.4 | output question | A collection, array, or property pattern with one element | A, does not break by itself | Yes |
| 1.5 | output question | List and positional patterns | A, one element per line | Yes |
| 1.6 | output question | Tuple types | A, never break | Yes |
| 2.1 | output question | A construct the author broke in part | B, one line or stacked | No |
| 2.2 | output question | A comparison in a `for` header | A rule of the maintainer's own, confirmed and later replaced: `for` headers are never wrapped | Changed |
| 2.3 | output question | A `case` pattern in front of its `when` guard | B, the pattern breaks first | Yes |
| 2.4 | output question | A deconstruction with declared types | A rule of the maintainer's own, confirmed in 4.1 to 4.4: tuples stay on one line everywhere | Changed |
| 5 | output question | The right side of a deconstruction | A, laid out as in any other assignment | Yes |
| 6 | output question | A tuple that cannot stand on one line | C, one element per line | Yes |
| 7 | output question | Code between braces in a `for` header or a tuple | A, plus a rule of the maintainer's own, confirmed with six examples: a header is on one line or has one part per line | Changed |
| 8 | output question | A long line between braces inside an operator chain | B, the chain is stacked too | No |
| 9 | output question | The whole rule for `for` headers; a header the author wrapped | Examples fit; A, joined where it fits | Yes |
| 10 | output question | A `for` header with an empty part | C, every part gets its line | No |
| 11 | output question | A method chain around a line that is too long | A, stacked too | Yes |
| 12 | output question | An operator directly in an index | A, never breaks | Yes |
| 13 | output question | One operator with a number on its right | B, breaks like any other | No |
| 14 | output question | An operator directly in an array size | A, never breaks | Yes |
| 15 | output question | A chain or an array in a `for` header that cannot stand on one line | A, always stacked | Yes |

## Cost

- Stops: ten messages with output questions (batches 1 to 8; batch 2 needed two more to confirm rules of the maintainer's own).
- Repair rounds: two, both after the auditor. Round 1: a second run changed some `for` headers (26 of about 24,000 generated files). Round 2: two code fixes wrote a layout the formatter changes again, a defect the first full audit had missed. No validator failure.
- Roles spawned more than once: the spec author, the test implementer, and the implementer for the answers of batches 6 to 8, for the cost of nested code, and for the repairs; every other role once per audited tree.
- Four questions came late: 12 to 14 after the repository's own files were rewritten and showed `tokens[tokens.Count⏎- 1]`, 15 after the audit.
- Most expensive: the implementers. The first version made nested code slow (21 s instead of 0.6 s at a nesting of 400), which hung one tooling test; the implementer reported that project as run although the test had not finished.

## Usage

## Usage

Session `a539359f-4880-52b9-bee2-690aa8435122`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 57 | 155 | 309 | 140.901 | 20.866 | 27.368.559 | 947.652 | 0 | 947.652 | 70.308 | 167.906 | 0:23:29 |
| spec-author | 1 | a218217b741981d4a | Spec author for #2229 and #2230 | large | medium | 2 | 37 | 78 | 75.864 | 24.743 | 7.206.406 | 318.592 | 318.592 | 0 | 15.912 | 308.524 | 0:22:35 |
| skeptic | 1 | acb27a5c40a83589a | Skeptic on the wrap spec | large | high | 1 | 42 | 84 | 71.162 | 28.408 | 8.241.926 | 294.261 | 294.261 | 0 | 15.499 | 284.145 | 0:22:05 |
| spec-author | 2 | a1f08900f5fe01dfc | Amend the wrap spec to the answers | large | medium | 2 | 46 | 92 | 96.975 | 39.859 | 9.238.699 | 839.362 | 839.362 | 0 | 16.866 | 116.148 | 0:35:16 |
| spec-author | 3 | a07eda34f9d7081cb | Write the final answers into the spec | large | medium | 2 | 34 | 70 | 79.185 | 28.277 | 8.146.686 | 350.279 | 350.279 | 0 | 17.696 | 332.587 | 0:26:50 |
| spec-author | 4 | a6c633e2f93ca3e06 | Finish and accept the wrap spec | large | medium | 1 | 21 | 42 | 29.422 | 10.830 | 3.238.247 | 222.825 | 222.825 | 0 | 17.392 | 205.435 | 0:12:12 |
| test-implementer | 1 | a76d38b1ddfd12cb6 | Tests for the remaining wrap constructs | large | medium | 2 | 49 | 98 | 134.040 | 44.674 | 9.526.026 | 1.241.173 | 1.241.173 | 0 | 17.444 | 299.689 | 0:33:16 |
| implementer | 1 | acb106ff109053b96 | Implement the remaining wrap constructs | large | medium | 1 | 39 | 78 | 93.600 | 40.145 | 9.006.443 | 1.671.503 | 1.671.503 | 0 | 17.440 | 347.968 | 1:00:58 |
| test-implementer | 2 | a4137a35a09bbf0b5 | Correct disputed tests | large | medium | 2 | 21 | 44 | 29.952 | 8.914 | 2.087.462 | 916.979 | 916.979 | 0 | 15.676 | 186.310 | 0:34:20 |
| spec-author | 5 | a32641d4df5828cf2 | Correct two spec sentences | large | medium | 1 | 11 | 22 | 11.157 | 1.976 | 546.220 | 183.323 | 183.323 | 0 | 15.686 | 84.115 | 0:13:49 |
| implementer | 2 | a5ebbc76da9533129 | Fix wrap slowdown on nesting | large | medium | 2 | 70 | 140 | 128.065 | 57.868 | 13.621.368 | 5.387.777 | 5.387.777 | 0 | 15.887 | 390.102 | 3:13:56 |
| test-implementer | 3 | a0c51c651041e4778 | Cost tests for nested code | large | medium | 3 | 26 | 52 | 34.335 | 11.261 | 3.284.317 | 391.898 | 391.898 | 0 | 15.773 | 193.341 | 0:35:45 |
| spec-author | 6 | ac4b74f54214c8b58 | Clarify FMT-PIPE-042 measuring clause | large | medium | 1 | 8 | 16 | 12.548 | 5.131 | 447.107 | 89.502 | 89.502 | 0 | 15.685 | 79.661 | 0:01:48 |
| implementer | 3 | aaa4af5728dcb1ae2 | Rewrite repository files at 150 | large | medium | 1 | 34 | 68 | 44.807 | 10.786 | 5.097.311 | 850.920 | 850.920 | 0 | 16.100 | 275.941 | 0:32:57 |
| test-implementer | 4 | afa62ef254e82778f | Split overlong test type | large | medium | 1 | 13 | 26 | 12.985 | 3.014 | 783.501 | 304.715 | 304.715 | 0 | 15.789 | 92.349 | 0:23:57 |
| spec-author | 7 | af4d14c509fbd803d | Specify operators in an index | large | medium | 1 | 12 | 24 | 25.105 | 8.890 | 1.136.143 | 167.454 | 167.454 | 0 | 15.897 | 151.559 | 0:08:13 |
| test-implementer | 5 | a6b1e43e494f874fd | Tests for operators in an index | large | medium | 2 | 20 | 42 | 31.932 | 9.292 | 1.937.959 | 281.821 | 281.821 | 0 | 15.768 | 139.718 | 0:11:24 |
| implementer | 4 | a1047664e1cfc8da7 | Implement the index rule | large | medium | 4 | 19 | 40 | 18.108 | 3.928 | 1.516.913 | 235.710 | 235.710 | 0 | 15.922 | 114.028 | 0:07:42 |
| spec-author | 8 | aad5e6312f7130248 | Extend index rule to sizes | large | medium | 2 | 11 | 22 | 15.096 | 2.881 | 659.346 | 98.008 | 98.008 | 0 | 16.012 | 88.900 | 0:03:34 |
| cleaner | 1 | a42f54bf674568ef9 | Format and clean the build | medium | low | 1 | 10 | 20 | 4.215 | 999 | 303.214 | 44.397 | 44.397 | 0 | 15.745 | 28.654 | 0:08:09 |
| spec-checker | 1 | a6122e515e533da87 | Check specs against the diff | medium | medium | 1 | 28 | 56 | 26.550 | 9.653 | 4.186.919 | 202.290 | 202.290 | 0 | 15.371 | 193.364 | 0:04:50 |
| spec-author | 9 | a3545e02c71104493 | Correct two README sentences | large | medium | 1 | 6 | 12 | 4.280 | 400 | 134.386 | 28.837 | 28.837 | 0 | 15.642 | 20.099 | 0:00:28 |
| auditor | 1 | a8b5f25b52ab04a9e | Audit the finished tree | large | high | 1 | 40 | 80 | 61.878 | 14.976 | 7.642.178 | 702.071 | 702.071 | 0 | 15.401 | 216.186 | 0:30:14 |
| test-implementer | 6 | a4d83959bb0e761fe | Second-pass tests for headers | large | medium | 2 | 28 | 58 | 66.362 | 22.612 | 4.864.126 | 254.966 | 254.966 | 0 | 15.833 | 246.039 | 0:17:51 |
| spec-author | 10 | ac379a30ec5f52eb8 | Specify stacked header constructs | large | medium | 1 | 20 | 40 | 47.442 | 21.475 | 3.007.470 | 213.326 | 213.326 | 0 | 15.930 | 204.300 | 0:13:59 |
| implementer | 5 | a43143734ef962197 | Repair unstable for headers | large | medium | 2 | 33 | 66 | 73.618 | 25.890 | 5.198.296 | 1.798.490 | 1.798.490 | 0 | 16.032 | 276.268 | 1:22:25 |
| test-implementer | 7 | a61ca44b6af7246d2 | Add two header tests | large | medium | 2 | 11 | 22 | 13.723 | 4.314 | 798.530 | 111.080 | 111.080 | 0 | 15.696 | 101.228 | 0:02:55 |
| spec-author | 11 | ac51ff47f288f2133 | Clarify header requirement wording | large | medium | 4 | 22 | 50 | 19.437 | 3.544 | 1.320.129 | 179.423 | 179.423 | 0 | 15.593 | 84.822 | 0:06:56 |
| cleaner | 2 | ae55611abfa367a52 | Clean the header repair | medium | low | 1 | 7 | 14 | 2.792 | 414 | 191.853 | 41.770 | 41.770 | 0 | 15.441 | 26.331 | 0:04:52 |
| spec-checker | 2 | ae6f147a282b29d18 | Check specs of the repair | medium | medium | 1 | 10 | 20 | 10.644 | 5.341 | 520.827 | 93.789 | 93.789 | 0 | 14.989 | 78.802 | 0:02:31 |
| auditor | 2 | a56e403cf516df27b | Audit the header repair | large | high | 1 | 27 | 54 | 51.880 | 17.484 | 5.240.946 | 297.049 | 297.049 | 0 | 15.239 | 288.252 | 0:14:55 |
| spec-author | 12 | a8aecceae7d0cdceb | Specify second repair round | large | medium | 5 | 26 | 58 | 34.030 | 8.749 | 3.258.488 | 765.548 | 765.548 | 0 | 15.632 | 188.027 | 0:11:09 |
| test-implementer | 8 | a76cb7dbf6fe04f71 | Test the two code-fix repairs | large | medium | 1 | 25 | 50 | 55.735 | 15.093 | 3.936.093 | 234.740 | 234.740 | 0 | 15.496 | 225.088 | 0:12:29 |
| implementer | 6 | a984fb663aeb34c98 | Implement the code-fix repairs | large | medium | 3 | 15 | 30 | 13.416 | 2.193 | 1.175.804 | 119.040 | 119.040 | 0 | 15.572 | 109.312 | 0:08:13 |
| cleaner | 3 | a7e63c18416f85643 | Clean the second repair | medium | low | 2 | 7 | 14 | 2.620 | 115 | 190.406 | 39.746 | 39.746 | 0 | 15.464 | 24.284 | 0:00:49 |
| spec-checker | 3 | ab531597445508ef4 | Check specs of second repair | medium | medium | 1 | 11 | 22 | 11.644 | 5.807 | 645.898 | 103.812 | 103.812 | 0 | 15.018 | 88.796 | 0:01:14 |
| auditor | 3 | ab83b426fd6537dd8 | Audit the second repair | large | high | 1 | 15 | 30 | 35.466 | 11.848 | 1.997.866 | 223.841 | 223.841 | 0 | 15.161 | 208.682 | 0:10:14 |
| validator | 1 | aa5611cdac7ea727d | Run the final validation | small | low | 1 | 20 | 40 | 8.439 | 1.888 | 807.846 | 52.786 | 52.786 | 0 | 15.092 | 37.696 | 0:28:22 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 936 | 1.897 | 1.562.506 | 510.321 | 151.664.951 | 19.722.165 | 18.774.513 | 947.652 |
| medium | 73 | 146 | 58.465 | 22.329 | 6.039.117 | 525.804 | 525.804 | 0 |
| small | 20 | 40 | 8.439 | 1.888 | 807.846 | 52.786 | 52.786 | 0 |
| **Total** | 1.029 | 2.083 | 1.629.410 | 534.538 | 158.511.914 | 20.300.755 | 19.353.103 | 947.652 |

## Time

Durations per spawn, from the table above: lead (main session) 0:23:29; spec-author 0:22:35 + 0:35:16 + 0:26:50 + 0:12:12 + 0:13:49 + 0:01:48 + 0:08:13 + 0:03:34 + 0:00:28 + 0:13:59 + 0:06:56 + 0:11:09; skeptic 0:22:05; test-implementer 0:33:16 + 0:34:20 + 0:35:45 + 0:23:57 + 0:11:24 + 0:17:51 + 0:02:55 + 0:12:29; implementer 1:00:58 + 3:13:56 + 0:32:57 + 0:07:42 + 1:22:25 + 0:08:13; cleaner 0:08:09 + 0:04:52 + 0:00:49; spec-checker 0:04:50 + 0:02:31 + 0:01:14; auditor 0:30:14 + 0:14:55 + 0:10:14; validator 0:28:22.

From the timing log. It does not hold every run of the later roles (the cleaner built three times, the log names one):

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| auditor | 1 (40) | – | – | 0 |
| cleaner | 1 (52) | Architecture 1, Core 1, Formatter 1, SelfHosting 1 | – | 515 |
| implementer | 28 (1227) | Analyzer 7, Architecture 10, Cli 2, Core 2, Formatter 15, Playground 4, SelfHosting 1, Tooling 3 | Analyzer 8, Cli 8, Formatter 6, SelfHosting 5, Tooling 2 | 9448 |
| lead | 1 (56) | – | – | 0 |
| spec-author | – | Architecture 15 | – | 1545 |
| spec-checker | – | Architecture 1 | – | 67 |
| test-implementer | 22 (892) | Analyzer 2, Architecture 14, Cli 1, Core 1, Formatter 3, Playground 1, SelfHosting 1, Tooling 2 | Analyzer 21, Cli 1, Formatter 50, Playground 1, SelfHosting 1, Tooling 3 | 7321 |
| validator | 1 (37) | Analyzer 2, Architecture 1, Cli 1, Core 1, Formatter 2, Playground 1, Tooling 1 | SelfHosting 1 | 1393 |

## Decisions taken

26 decisions. Worth the maintainer's eye: 13 (about 1,000 more lines in `src` for the cost of nested code), 16 (generated code nested about 5,000 deep is now refused, about 6,500 before), 17, 18, and 20 (how far answers 12 and 15 reach), 22 (a plain and an interpolated string over several lines at the end of a comparison in a `for` header are laid out differently), and 25 (the RH5308 fix is withheld for a rare shape).

## Suggestions

- Show the maintainer the diff of the repository's own files as soon as a prototype formats them. The questions on indexes and array sizes would have come before the tests were written, not after the rewrite.
- A rule for a construct that is joined and wrapped, such as the `for` header, needs a generated second-pass check from the implementer, not only from the auditor. The repair used one and found a second cause that the tests did not.
- When a change adds a rule for a surrounding construct, the first audit should run every code fix that formats a fragment inside it. The first audit missed two fixes.
- Running a spec author next to a test implementer or an implementer, on disjoint paths, caused no conflict and saved a wait.
