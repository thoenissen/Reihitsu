# excluded-string-region-lines

| | |
|---|---|
| Date | 2026-12-28 |
| Run | issue #2521 |
| Pull request | #2528 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Do region lines in uncompiled code stay as written in a file whose uncompiled code opens a string that can span lines? | Yes | Yes |
| 2 | output question | Does the same hold for every other directive line there, also when a code fix formats around it? | Yes | Yes |
| 3 | output question | What do RH5601, RH5602, RH5604, and RH7301 report on such lines? | The first three nothing, RH7301 without a fix | Yes |
| 4 | output question, confirming a rule the answer stated | Does the rule stop at files with such an opening? | Yes | Yes |
| 5 | output question | Do the kept lines count for the file's line ending? | No | Yes |

## Cost

Three stops: the first batch (questions 1 to 3), the confirmation (4), and the skeptic's question (5). Two repair rounds, both from the audit, none from a validator failure. The first repaired three findings: renaming fixes and the layout-only mode still rewrote kept lines, and registering the RH5601 fix had become quadratic. The second added a missing test and corrected the change doc.

Spawned more than once: the spec author, seven times (shape question, full draft, amendment after the skeptic, one table row, and one correction for each audit), each fresh because the earlier agent was large or its cache cold; the test implementer, three times; the implementer, twice; the cleaner, the spec checker, and the auditor, once per round. The most expensive spawns were the first two auditors, which swept generated samples, and the first two test implementers.

## Usage

## Usage

Session `480a9992-652f-53d5-a200-31ee8c520c34`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 28 | 76 | 153 | 61.246 | 7.515 | 15.645.876 | 251.664 | 0 | 251.664 | 70.690 | 230.156 | 0:16:00 |
| spec-author | 1 | a77b561cd6e5f3c7b | Spec author for #2521 | large | medium | 1 | 13 | 26 | 18.280 | 6.670 | 1.244.350 | 152.972 | 152.972 | 0 | 15.593 | 144.283 | 0:04:56 |
| spec-author | 2 | ab6ff4f68b804edca | Full spec draft for #2521 | large | medium | 1 | 27 | 54 | 54.291 | 16.933 | 5.427.505 | 295.579 | 295.579 | 0 | 16.108 | 279.473 | 0:12:52 |
| skeptic | 1 | ad25f2d659f31f076 | Skeptic for #2521 | large | high | 1 | 21 | 42 | 40.434 | 19.655 | 3.669.860 | 271.367 | 271.367 | 0 | 15.603 | 255.766 | 0:09:27 |
| spec-author | 3 | a456c16e07e98b530 | Spec amendment for #2521 | large | medium | 1 | 17 | 34 | 29.881 | 10.435 | 1.886.491 | 169.169 | 169.169 | 0 | 16.334 | 152.837 | 0:11:00 |
| test-implementer | 1 | a4fbbc46feb32624e | Tests for #2521 | large | medium | 1 | 24 | 48 | 69.175 | 14.505 | 4.841.862 | 312.386 | 312.386 | 0 | 16.079 | 302.151 | 0:14:00 |
| implementer | 1 | a569af641a4e4e0ad | Implement #2521 | large | medium | 2 | 19 | 38 | 50.330 | 13.666 | 3.400.885 | 282.851 | 282.851 | 0 | 16.098 | 272.597 | 0:16:03 |
| spec-author | 4 | a69c177f770a3e451 | FMT-PIPE-024 table row | large | medium | 1 | 9 | 18 | 7.021 | 1.480 | 417.566 | 71.110 | 71.110 | 0 | 16.136 | 60.818 | 0:00:53 |
| cleaner | 1 | a6f1ca926e08e2741 | Clean up #2521 | medium | low | 2 | 10 | 20 | 4.338 | 1.163 | 322.770 | 44.166 | 44.166 | 0 | 16.161 | 28.007 | 0:03:04 |
| spec-checker | 1 | a542fd4533680e07a | Spec check for #2521 | medium | medium | 1 | 14 | 28 | 16.969 | 9.682 | 1.793.713 | 212.429 | 212.429 | 0 | 15.731 | 196.700 | 0:03:28 |
| auditor | 1 | ae9890bbf50a5a6b9 | Full audit of #2521 | large | high | 1 | 35 | 70 | 62.163 | 21.838 | 6.328.994 | 545.938 | 545.938 | 0 | 15.791 | 179.035 | 0:20:05 |
| test-implementer | 2 | a8756f01f91a24ab1 | Repair 1: tests | large | medium | 2 | 34 | 70 | 64.428 | 17.359 | 7.575.088 | 328.302 | 328.302 | 0 | 16.423 | 311.881 | 0:21:17 |
| spec-author | 5 | acf6e322064be4acb | Repair 1: spec for renames | large | medium | 1 | 10 | 20 | 16.211 | 7.010 | 692.751 | 114.142 | 114.142 | 0 | 16.285 | 97.859 | 0:02:11 |
| implementer | 2 | a4fb9c5b401fb29f2 | Repair 1: implementation | large | medium | 1 | 16 | 32 | 44.140 | 20.246 | 2.237.980 | 228.935 | 228.935 | 0 | 16.356 | 218.423 | 0:14:49 |
| cleaner | 2 | ac215288902be7106 | Repair 1: cleanup | medium | low | 1 | 9 | 18 | 3.743 | 523 | 270.433 | 44.887 | 44.887 | 0 | 16.165 | 28.724 | 0:03:26 |
| spec-checker | 2 | a0ae17d701b992ba7 | Repair 1: spec check | medium | medium | 1 | 13 | 26 | 11.232 | 5.522 | 932.111 | 113.509 | 113.509 | 0 | 15.762 | 97.749 | 0:02:47 |
| auditor | 2 | a94cb104aace3f126 | Audit of repair 1 | large | high | 1 | 39 | 78 | 60.881 | 22.724 | 7.585.201 | 278.885 | 278.885 | 0 | 16.003 | 268.265 | 0:36:39 |
| test-implementer | 3 | a87ebf6c9c48a5e51 | Repair 2: missing test | large | medium | 2 | 9 | 18 | 9.274 | 2.137 | 404.301 | 72.053 | 72.053 | 0 | 16.301 | 61.596 | 0:03:57 |
| spec-author | 6 | a42846e02e7a6fa87 | Repair 2: change doc wording | large | medium | 1 | 6 | 12 | 7.347 | 2.839 | 245.697 | 70.525 | 70.525 | 0 | 16.176 | 61.253 | 0:01:03 |
| cleaner | 3 | a26ddd060d58a77a0 | Repair 2: cleanup | medium | low | 1 | 6 | 12 | 1.972 | 116 | 126.254 | 31.502 | 31.502 | 0 | 16.111 | 15.393 | 0:01:18 |
| spec-checker | 3 | a573fdc39b1f9bd28 | Repair 2: spec check | medium | medium | 1 | 9 | 18 | 7.375 | 3.778 | 416.540 | 67.754 | 67.754 | 0 | 15.742 | 58.457 | 0:01:45 |
| auditor | 3 | aeda7cc0bbc61f304 | Audit of repair 2 | large | high | 2 | 11 | 22 | 14.074 | 4.394 | 898.396 | 132.281 | 132.281 | 0 | 15.997 | 122.726 | 0:02:51 |
| spec-author | 7 | aaf84c3315f316525 | Fix one change-doc sentence | large | medium | 1 | 8 | 16 | 3.887 | 1.016 | 236.251 | 48.144 | 48.144 | 0 | 16.079 | 32.067 | 0:00:38 |
| validator | 1 | a6de27cfda00a5615 | Full validation of #2521 | small | low | 1 | 16 | 32 | 5.698 | 999 | 431.028 | 65.169 | 65.169 | 0 | 15.746 | 22.812 | 0:12:52 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 374 | 751 | 613.063 | 190.422 | 62.739.054 | 3.626.303 | 3.374.639 | 251.664 |
| medium | 61 | 122 | 45.629 | 20.784 | 3.861.821 | 514.247 | 514.247 | 0 |
| small | 16 | 32 | 5.698 | 999 | 431.028 | 65.169 | 65.169 | 0 |
| **Total** | 451 | 905 | 664.390 | 212.205 | 67.031.903 | 4.205.719 | 3.954.055 | 251.664 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 1 focused, ArchitectureTests 2 full (229 s).
- test-implementer: test runs Analyzer.Test 10 focused, ArchitectureTests 1 focused, ArchitectureTests 2 full, Formatter.Test 8 focused (535 s).
- implementer: 10 builds (413 s); test runs Analyzer.Test 11 focused, ArchitectureTests 4 full, Cli.Test 2 focused, Core.Test 1 focused, Core.Test 2 full, Formatter.Test 9 focused (1300 s).
- cleaner: 5 builds (162 s); test runs Analyzer.Test 4 focused, ArchitectureTests 2 full, Core.Test 2 full, Formatter.Test 5 focused (404 s).
- spec-checker: test runs ArchitectureTests 3 full (248 s).
- auditor: test runs Analyzer.Test 1 focused, Formatter.Test 2 focused, Formatter.Test 1 full (267 s).
- lead: 1 build (46 s).
- validator: 1 build (68 s); test runs Analyzer.Test 1 full, ArchitectureTests 1 full, Cli.Test 1 full, Core.Test 1 full, Formatter.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused, Tooling.Test 1 full (1494 s).
- (no role set): test runs Analyzer.Test 1 focused, ArchitectureTests 1 full, Formatter.Test 1 focused (99 s).

The validator ran three test projects at a time, so its sum is longer than the time it took. The auditors' runs in throwaway clones are only partly in the log.

## Decisions taken

16. The ones the maintainer may want to see are in the pull request: a kept region line keeps its column in code that RH7004, RH7107, and RH7108 move, and the `#endregion` correction in files without an opening.

The register entry on the cost of many regions holds two measurements that disagree.

## Suggestions

- The skeptic found the fixes that rewrite a kept line by running every fixable rule over three fixtures, and missed the renaming fixes and the layout-only mode, which need a hidden name or a blank line to change. The audit found both with a random sweep. A sweep of that kind kept as a repository tool would let the skeptic run it before the tests are written, and would have saved most of the first repair round.
- The test implementer's cases for the layout-only mode missed the nested `#if` lines because nothing required a mutation check per branch of a new switch. The implementer could name each new branch and the test that pins it in its handover.
- Spec checker and auditor ran side by side in the second round, which worked, since neither changes the tree. For a round that changes only tests and text, this could be the rule.
