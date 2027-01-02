# documentation-as-bound-and-rendered

| | |
|---|---|
| Date | 2026-12-28 |
| Run | issue #1449 |
| Pull request | #2524 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH8032, RH8033, RH8101, RH8108: does `<PARAM>` or a namespaced `<param>` describe a parameter? | No | Yes |
| 2 | output question | The same rules: is a `name` that is not exactly the parameter's name reported? | Yes, as before | Yes |
| 3 | output question | The rules about text: which content counts as text? | What the reader sees; CDATA with text counts | Yes |
| 4 | output question | RH8030, RH8031: which of several summaries is reported? | Every empty one | Yes |
| 5 | output question | RH8306: which markup disappears from the judged text? | XML comments and processing instructions | Yes |
| 6 | output question | RH8030: an empty summary on an explicit interface implementation | Reported | Yes |
| 7 | output question | RH8101: `__arglist` | Not reported | Yes |
| 8 | output question | RH8031: where is an included empty summary reported? | On the `<include>` element | Yes |
| 9 | output question | Does `<a>` with an address count as text? | Yes | Yes |
| 10 | output question | Do reference tags and `<Include>` in another casing count as text? | No | Yes |
| 11 | output question | `<paramref>` and `<typeparamref>` with a `cref` that names nothing | Reported | Yes |
| 12 | output question | Does a part nested in a part marked `[GeneratedCode]` count as generated? | Yes | Yes |
| 13 | output question | Does 12 hold for RH8035 and RH8036? | Yes | Yes |
| 14 | output question | Does 12 hold for RH8030 next to malformed XML? | Yes | Yes |

With 13 and 14 the maintainer asked for no further question in this run and took the recommended option for all to come.

## Cost

Five stops, all output-question batches, and two repair rounds, both from the auditor. No validator failure.

- The first audit found that RH8030 read an included file again for every declaration, a `cref` form reported wrongly, and a gap in a spec. The second found two missing tests and two text points. The third passed.
- The first repair round grew far beyond its findings. A guard that no test pinned led to parts marked `[GeneratedCode]`, where the run had added reports that SHARED-DIAG-001 forbids. The lead decided it for five rules, then for the members in such parts, then for the other five rules, and the maintainer decided the nested parts in two batches. Each step had its own spec author, test implementer, and mostly its own implementer. Of the 46 spawns, about 14 went into this one subject.
- The cleaner and the spec checker repeated after each step, and `main` moved once, with a conflict in one file.
- An intermittent failure of a cost test before the first audit was a real quadratic cost, found by repeating the run, and repaired in production code.

## Usage

Session `e9c19d49-e991-542e-938c-9ffd32dab57b`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 51 | 133 | 260 | 116.602 | 12.297 | 29.338.730 | 1.174.434 | 0 | 1.174.434 | 68.035 | 163.838 | 0:29:46 |
| spec-author | 1 | aafcf77d2fa633582 | Spec author for issue 1449 | large | medium | 1 | 12 | 24 | 33.681 | 13.924 | 1.731.071 | 266.309 | 266.309 | 0 | 15.693 | 257.520 | 0:05:57 |
| spec-author | 2 | a1fc55d27b4c8013b | Full spec draft for issue 1449 | large | medium | 1 | 16 | 32 | 52.347 | 18.785 | 2.397.510 | 517.139 | 517.139 | 0 | 15.797 | 258.691 | 0:16:25 |
| skeptic | 1 | a0791b68201f4a7d6 | Skeptic for issue 1449 | large | high | 1 | 19 | 38 | 44.974 | 20.695 | 3.258.156 | 250.777 | 250.777 | 0 | 15.232 | 241.989 | 0:07:04 |
| spec-author | 3 | ad58b0c5f0a7c3233 | Spec amendment for issue 1449 | large | medium | 1 | 13 | 26 | 26.095 | 8.732 | 1.289.498 | 152.801 | 152.801 | 0 | 16.006 | 136.797 | 0:07:19 |
| test-implementer | 1 | a6fa37affd7c414bd | Tests for issue 1449 | large | medium | 1 | 20 | 40 | 59.256 | 17.479 | 3.612.977 | 300.891 | 300.891 | 0 | 15.803 | 291.994 | 0:17:24 |
| implementer | 1 | aa116e3694b771418 | Implement issue 1449 | large | medium | 1 | 15 | 30 | 36.480 | 12.784 | 2.159.551 | 225.097 | 225.097 | 0 | 15.918 | 215.023 | 0:10:53 |
| cleaner | 1 | a6a889f1487f62019 | Clean up issue 1449 | medium | low | 1 | 9 | 18 | 4.762 | 906 | 281.197 | 48.414 | 48.414 | 0 | 15.709 | 32.707 | 0:05:13 |
| implementer | 2 | a7869a98c00e2f938 | Investigate failing cost test | large | medium | 1 | 16 | 32 | 28.671 | 9.199 | 1.223.767 | 245.530 | 245.530 | 0 | 16.187 | 118.056 | 0:18:04 |
| test-implementer | 2 | a3fc33adb8bb1401b | Correct extension cost test depth | large | medium | 1 | 12 | 24 | 11.789 | 2.749 | 870.801 | 108.600 | 108.600 | 0 | 15.944 | 99.562 | 0:12:05 |
| spec-checker | 1 | aabdf522e6b54dbba | Spec check for issue 1449 | medium | medium | 1 | 12 | 24 | 15.941 | 8.724 | 1.263.893 | 158.696 | 158.696 | 0 | 15.368 | 149.773 | 0:04:55 |
| spec-author | 4 | a511f9a6a817dd51e | Specify three decided corner cases | large | medium | 1 | 12 | 24 | 18.822 | 4.850 | 683.457 | 84.932 | 84.932 | 0 | 15.909 | 69.025 | 0:05:33 |
| test-implementer | 3 | ab058fe607b689963 | Tests for the corner cases | large | medium | 1 | 11 | 22 | 13.907 | 3.614 | 738.773 | 109.065 | 109.065 | 0 | 15.817 | 99.092 | 0:05:14 |
| implementer | 3 | a37214196b2130027 | Implement the cref prefix case | large | medium | 1 | 11 | 22 | 11.242 | 3.879 | 557.612 | 66.870 | 66.870 | 0 | 15.848 | 56.866 | 0:09:36 |
| cleaner | 2 | af76c3ffda3e32a93 | Second cleanup for issue 1449 | medium | low | 1 | 7 | 14 | 2.417 | 232 | 164.900 | 33.734 | 33.734 | 0 | 15.738 | 17.998 | 0:04:23 |
| spec-checker | 2 | a6db3d0fae65880c9 | Second spec check for issue 1449 | medium | medium | 1 | 9 | 18 | 14.432 | 9.773 | 499.816 | 101.428 | 101.428 | 0 | 15.396 | 86.034 | 0:04:11 |
| spec-author | 5 | a20b8fb357a5dddca | State the paramref cref answer | large | medium | 1 | 6 | 12 | 5.647 | 1.190 | 188.056 | 53.291 | 53.291 | 0 | 16.107 | 37.186 | 0:07:49 |
| auditor | 1 | a83f170bb0559c704 | Audit issue 1449 | large | high | 1 | 23 | 46 | 47.857 | 22.203 | 4.653.203 | 308.042 | 308.042 | 0 | 15.615 | 292.429 | 0:15:39 |
| spec-author | 6 | a56e5976adff71995 | Repair round 1: spec text | large | medium | 1 | 6 | 12 | 7.576 | 3.533 | 245.172 | 76.215 | 76.215 | 0 | 15.873 | 60.344 | 0:01:02 |
| test-implementer | 4 | a74437621547220ff | Repair round 1: tests | large | medium | 2 | 14 | 28 | 30.711 | 9.794 | 1.174.869 | 306.327 | 306.327 | 0 | 16.128 | 141.228 | 0:26:08 |
| implementer | 4 | a3b01c5a1633a2e49 | Repair round 1: code | large | medium | 1 | 17 | 34 | 37.836 | 13.201 | 1.621.749 | 136.080 | 136.080 | 0 | 16.067 | 125.857 | 0:24:04 |
| test-implementer | 5 | a460274c6e77a7299 | Tests for three guards | large | medium | 2 | 19 | 40 | 27.678 | 7.754 | 2.057.338 | 169.734 | 169.734 | 0 | 16.006 | 159.572 | 0:14:06 |
| implementer | 5 | a6d50718b65b0292b | No reports on generated parts | large | medium | 1 | 11 | 22 | 18.215 | 5.318 | 844.373 | 121.691 | 121.691 | 0 | 16.060 | 111.475 | 0:07:39 |
| test-implementer | 6 | a4ef44c34a86a1c21 | Tests inside generated parts | large | medium | 2 | 11 | 24 | 21.445 | 4.390 | 638.891 | 91.740 | 91.740 | 0 | 16.096 | 81.488 | 0:08:55 |
| spec-author | 7 | a6ff3ea89ee8b045f | Change doc entry, generated parts | large | medium | 1 | 6 | 12 | 6.062 | 1.656 | 197.583 | 54.859 | 54.859 | 0 | 16.038 | 44.665 | 0:00:51 |
| cleaner | 3 | af536e843d86f335e | Cleanup of the repair round | medium | low | 1 | 7 | 14 | 2.585 | 430 | 171.496 | 33.546 | 33.546 | 0 | 15.854 | 17.694 | 0:04:42 |
| spec-checker | 3 | a006fed6fd63099e0 | Spec check of the repair round | medium | medium | 1 | 12 | 24 | 18.730 | 10.466 | 850.317 | 117.747 | 117.747 | 0 | 15.483 | 102.266 | 0:04:17 |
| spec-author | 8 | a090f4a7a42c2a5e2 | Change doc for all ten rules | large | medium | 1 | 8 | 16 | 9.436 | 3.565 | 363.502 | 77.551 | 77.551 | 0 | 15.978 | 61.575 | 0:01:20 |
| test-implementer | 7 | a7a33ad49622945c7 | Tests for five more rules | large | medium | 2 | 13 | 28 | 31.905 | 7.036 | 1.079.547 | 153.909 | 153.909 | 0 | 16.145 | 137.766 | 0:09:30 |
| spec-author | 9 | a19424e77fb354874 | Spec for nested generated parts | large | medium | 1 | 8 | 16 | 15.585 | 6.472 | 533.682 | 120.293 | 120.293 | 0 | 16.067 | 104.228 | 0:02:10 |
| test-implementer | 8 | a2e33bfcd4dbb3e1d | Tests for nested generated parts | large | medium | 2 | 12 | 24 | 27.346 | 6.273 | 920.358 | 129.933 | 129.933 | 0 | 16.264 | 113.671 | 0:08:38 |
| spec-author | 10 | a3f24e2b007438be9 | Spec for unions and RH8030 | large | medium | 1 | 8 | 16 | 8.975 | 2.411 | 402.172 | 83.943 | 83.943 | 0 | 16.197 | 67.748 | 0:01:16 |
| test-implementer | 9 | ad38e60445e8db794 | Tests for unions and RH8030 | large | medium | 2 | 12 | 26 | 24.904 | 5.141 | 848.930 | 134.419 | 134.419 | 0 | 16.306 | 118.115 | 0:09:20 |
| implementer | 6 | a8072bd645371849d | Generated-part code for all rules | large | medium | 1 | 13 | 26 | 24.460 | 9.545 | 1.015.107 | 241.063 | 241.063 | 0 | 15.974 | 116.560 | 0:17:12 |
| test-implementer | 10 | a39895087e142b774 | Split test class, cost test | large | medium | 1 | 17 | 34 | 19.780 | 4.370 | 1.234.177 | 311.039 | 311.039 | 0 | 16.145 | 101.013 | 0:33:39 |
| cleaner | 4 | a8d9a79e214cdba5f | Clean the repair since ca0ac26 | medium | low | 1 | 5 | 10 | 2.170 | 249 | 107.519 | 34.380 | 34.380 | 0 | 15.772 | 18.610 | 0:04:52 |
| spec-checker | 4 | aab419293cc1a1b27 | Spec check since 0b84865 | medium | medium | 1 | 14 | 28 | 23.250 | 10.559 | 1.082.778 | 126.231 | 126.231 | 0 | 15.479 | 110.754 | 0:05:35 |
| spec-author | 11 | a9650c96df0912c99 | List the merged-block output | large | medium | 1 | 4 | 8 | 3.234 | 374 | 74.582 | 36.422 | 36.422 | 0 | 15.712 | 20.712 | 0:00:21 |
| implementer | 7 | a44dc8aadbe38c224 | Merge main, resolve the conflict | large | medium | 1 | 11 | 22 | 11.049 | 2.098 | 834.648 | 124.278 | 124.278 | 0 | 16.022 | 114.100 | 0:07:05 |
| cleaner | 5 | adc03de2af55c009e | Clean after the merge | medium | low | 1 | 6 | 12 | 2.681 | 347 | 84.610 | 49.687 | 49.687 | 0 | 15.759 | 10.220 | 0:07:07 |
| auditor | 2 | a6c6f8dbae16ad839 | Repair audit since 3a54937 | large | high | 1 | 35 | 70 | 50.844 | 15.872 | 6.756.082 | 769.089 | 769.089 | 0 | 15.687 | 281.283 | 0:29:15 |
| test-implementer | 11 | ac45bf8945ee62c5c | Tests for audit finding 4 | large | medium | 2 | 15 | 30 | 25.103 | 6.082 | 1.173.051 | 247.232 | 247.232 | 0 | 15.931 | 111.867 | 0:20:55 |
| spec-author | 12 | a569bf41ae0be5d32 | Change doc sentence, finding 5 | large | medium | 1 | 6 | 12 | 3.984 | 1.105 | 182.361 | 57.199 | 57.199 | 0 | 15.748 | 41.453 | 0:00:33 |
| cleaner | 6 | a1b399866d44837a6 | Clean the second repair | medium | low | 1 | 5 | 10 | 1.796 | 35 | 82.804 | 23.880 | 23.880 | 0 | 15.752 | 8.130 | 0:02:59 |
| spec-checker | 5 | ac77fc43921f27bb4 | Spec check of repair round 2 | medium | medium | 1 | 13 | 26 | 10.516 | 3.938 | 697.660 | 87.738 | 87.738 | 0 | 15.466 | 72.274 | 0:04:31 |
| auditor | 3 | a1db256809c370cb3 | Audit of repair round 2 | large | high | 1 | 9 | 18 | 11.160 | 3.220 | 653.039 | 123.118 | 123.118 | 0 | 15.490 | 107.630 | 0:07:23 |
| validator | 1 | a69a233b0bdd2b561 | Validate the final tree | small | low | 1 | 15 | 30 | 4.837 | 589 | 348.897 | 137.922 | 137.922 | 0 | 15.295 | 23.214 | 0:39:45 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 574 | 1.150 | 924.658 | 271.590 | 75.554.375 | 7.429.912 | 6.255.478 | 1.174.434 |
| medium | 99 | 198 | 99.280 | 45.659 | 5.286.990 | 815.481 | 815.481 | 0 |
| small | 15 | 30 | 4.837 | 589 | 348.897 | 137.922 | 137.922 | 0 |
| **Total** | 688 | 1.378 | 1.028.775 | 317.838 | 81.190.262 | 8.383.315 | 7.208.881 | 1.174.434 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 5 full (868 s).
- test-implementer: 3 builds (178 s); test runs Analyzer.Test 50 focused, Formatter.Test 14 focused, ArchitectureTests 12 full (2984 s).
- implementer: 6 builds (339 s); test runs Analyzer.Test 42 focused, Formatter.Test 22 focused, ArchitectureTests 7 full (2874 s).
- cleaner: 6 builds (408 s); test runs Analyzer.Test 15 focused, Formatter.Test 10 focused, Core.Test 1 full, ArchitectureTests 6 full (1191 s).
- spec-checker: test runs Analyzer.Test 2 focused, ArchitectureTests 5 full (789 s).
- lead: 1 build (78 s); test runs Analyzer.Test 5 focused, Formatter.Test 5 focused (128 s).
- validator: 1 build (83 s); test runs Analyzer.Test 1 full, Formatter.Test 1 full, Core.Test 1 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (1713 s).

The counts are the raw log. They include about ten runs that measured nothing of the run's tree: scratch tests, builds with a compile error, and runs in temporary clones, some failing on purpose. The auditors and the later spec checkers ran in clones, which the log does not hold.

## Decisions taken

24. The ones the maintainer may want to see are in the pull request, each with its input and output. The one with a cost: an extension block merged with a generated one whose included summary is empty is no longer reported, so nobody is told about that summary.

## Suggestions

- When a rule's output in generated code first comes up, ask at once for which rules and for which nesting it holds. Here the answer was extended five times, and the lead called a rule list complete in a question although three more rules used the same code. A list of rules in an output question should come from the callers of the shared code.
- The `[GeneratedCode]` deviation affects every rule. One repair in the analyzer base class would replace a check per rule and settle the register entry.
- Two roles went beyond their own files or processes: one ran `dotnet build-server shutdown`, one removed `/tmp/*.log`. The rules for every role could say that a role removes and stops only what it created, by name.
- Handover numbers planned ahead in the lead's file were wrong after nearly every step. The next free number is enough.
