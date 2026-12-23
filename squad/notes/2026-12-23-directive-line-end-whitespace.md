# directive-line-end-whitespace

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issues #960, #1579 |
| Pull request | #2444 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Is the whitespace behind a `//` comment on a directive line removed? | Yes | yes |
| 2 | output question | Does a code fix remove the whitespace on directive lines inside the construct it formats? | Yes | yes |
| 3 | output question | Are the blank lines at the end of a file that holds only directives removed, as today, against the old spec text? | Yes | yes |
| 4 | output question | Does the formatter remove whitespace that is part of a directive token's own text? | Yes | yes |

## Cost

Two stops, both batches of output questions: a shape question before the full draft, and one at the first audit. Three repair rounds, none from the validator:

1. Spec checker: one stale non-goal about tabs.
2. First audit, four findings, none in the production code: two undecided outputs (questions 3 and 4), a missing exception in a shared requirement, and two cost tests that a quadratic phase passed or nearly passed.
3. Second audit, two findings: the token shortening added for question 4 threw on an identifier that ends in `U+FEFF`, and the whitespace-character test always put a space in front of the character, so it missed that.

Spec author five times, spec checker four times, test implementer, implementer, cleaner, and auditor three times, all for the amendments of the skeptic and the repair rounds. The most expensive spawn by time was the test implementer of round 2 (28 minutes), which measured linear and quadratic variants of the phase, idle and under load; by context growth it was the skeptic (about 257 thousand tokens).

Question 4 came from an exception the lead accepted at the skeptic's stage as a rare class left as written; the first audit showed that it contradicted RH5602. Asking it with the first batch would have saved a stop and probably both later rounds.

The SDK installer's host was blocked by the session's network. The SDK came from the distribution packages on `packages.microsoft.com` and was unpacked into `$HOME/.dotnet`.

After publishing, the maintainer asked for a merge of `main` (#2431, wrapping by width). It conflicted in two documents to which both sides had added independent entries. The spec author resolved them, the cleaner wrapped four C# files by the new rule, and the validator ran the full set on the merged tree; there was no second audit. These spawns are not in the usage and time below.

## Usage

Session `6deed5b0-623f-5b05-9e52-98c65b414630`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 27 | 68 | 130 | 48.254 | 4.611 | 13.212.613 | 473.394 | 0 | 473.394 | 53.890 | 210.209 | 0:10:47 |
| spec-author | 1 | ac7f445a472abce34 | Spec author: directive line ends | large | medium | 2 | 20 | 42 | 42.372 | 15.540 | 2.589.979 | 389.609 | 389.609 | 0 | 15.766 | 202.669 | 0:10:57 |
| skeptic | 1 | ad60c6aa30e4a7cc9 | Skeptic: challenge premise and spec | large | high | 1 | 16 | 32 | 39.158 | 19.183 | 2.386.259 | 265.709 | 265.709 | 0 | 15.386 | 256.767 | 0:06:32 |
| spec-author | 2 | a5b52262e26a1c863 | Spec author: skeptic's amendments | large | medium | 1 | 7 | 14 | 11.732 | 3.788 | 317.506 | 77.422 | 77.422 | 0 | 15.968 | 68.358 | 0:03:44 |
| test-implementer | 1 | a090a4d1122f109ed | Test implementer: directive line ends | large | medium | 1 | 13 | 26 | 40.494 | 7.527 | 1.689.940 | 228.277 | 228.277 | 0 | 15.856 | 218.265 | 0:07:56 |
| implementer | 1 | af19584786616860f | Implementer: directive line ends | large | medium | 1 | 8 | 16 | 11.655 | 3.935 | 516.025 | 110.800 | 110.800 | 0 | 15.848 | 101.855 | 0:04:19 |
| cleaner | 1 | a24c295cb71c60556 | Cleaner: format and Release build | medium | low | 1 | 7 | 14 | 2.145 | 172 | 168.811 | 33.356 | 33.356 | 0 | 15.755 | 17.603 | 0:01:39 |
| spec-checker | 1 | a122dda3b971a05f7 | Spec checker: specs against diff | medium | medium | 1 | 11 | 22 | 10.391 | 6.040 | 778.267 | 123.936 | 123.936 | 0 | 15.372 | 108.566 | 0:03:14 |
| spec-author | 3 | afd7ff48c231a4f05 | Spec author: repair round 1 | large | medium | 1 | 5 | 10 | 3.527 | 694 | 150.292 | 49.280 | 49.280 | 0 | 15.862 | 39.262 | 0:02:08 |
| spec-checker | 2 | aadf45fc92fd727fa | Spec checker: repair only | medium | medium | 1 | 6 | 12 | 4.610 | 2.247 | 166.907 | 44.761 | 44.761 | 0 | 15.422 | 35.784 | 0:02:08 |
| auditor | 1 | aa72289d90b9f1e05 | Auditor: full audit | large | high | 1 | 16 | 32 | 34.993 | 15.389 | 2.310.140 | 231.372 | 231.372 | 0 | 15.519 | 221.236 | 0:07:56 |
| spec-author | 4 | ab98ad93b9b2c48a7 | Spec author: repair round 2 | large | medium | 1 | 8 | 16 | 15.980 | 3.864 | 551.704 | 122.054 | 122.054 | 0 | 16.212 | 112.746 | 0:07:07 |
| test-implementer | 2 | a81e24c1f35560d64 | Test implementer: repair round 2 | large | medium | 1 | 21 | 42 | 32.397 | 7.255 | 1.719.375 | 357.109 | 357.109 | 0 | 16.152 | 131.342 | 0:28:31 |
| implementer | 2 | a80063103626f7481 | Implementer: repair round 2 | large | medium | 1 | 8 | 16 | 10.380 | 3.177 | 331.897 | 62.207 | 62.207 | 0 | 16.009 | 53.101 | 0:04:54 |
| cleaner | 2 | ad0bd74a8627caede | Cleaner: repair round 2 | medium | low | 1 | 6 | 12 | 1.863 | 86 | 144.668 | 26.909 | 26.909 | 0 | 15.872 | 17.942 | 0:01:58 |
| spec-checker | 3 | a1891ffc235e02935 | Spec checker: repair round 2 | medium | medium | 1 | 9 | 18 | 9.670 | 4.985 | 531.355 | 95.874 | 95.874 | 0 | 15.591 | 86.728 | 0:03:15 |
| auditor | 2 | a3e17db553aad1435 | Auditor: repair round 2 | large | high | 1 | 11 | 22 | 18.944 | 7.623 | 934.217 | 136.799 | 136.799 | 0 | 15.660 | 127.581 | 0:04:19 |
| spec-author | 5 | a18dd8de484dd9979 | Spec author: repair round 3 | large | medium | 1 | 8 | 16 | 9.049 | 2.378 | 400.129 | 77.246 | 77.246 | 0 | 16.024 | 67.066 | 0:03:26 |
| test-implementer | 3 | a5595956d55d78a28 | Test implementer: repair round 3 | large | medium | 1 | 7 | 14 | 12.294 | 2.562 | 361.510 | 86.917 | 86.917 | 0 | 16.053 | 77.770 | 0:05:00 |
| implementer | 3 | accf457539d6fc9fc | Implementer: repair round 3 | large | medium | 1 | 5 | 10 | 6.386 | 1.326 | 142.227 | 42.129 | 42.129 | 0 | 16.021 | 33.011 | 0:03:47 |
| cleaner | 3 | a0a8c25870bbf5695 | Cleaner: repair round 3 | medium | low | 1 | 6 | 12 | 2.203 | 164 | 143.044 | 26.449 | 26.449 | 0 | 15.878 | 17.476 | 0:01:56 |
| spec-checker | 4 | a97ff7d9afee4896c | Spec checker: repair round 3 | medium | medium | 1 | 8 | 16 | 9.863 | 4.365 | 416.217 | 84.776 | 84.776 | 0 | 15.596 | 75.625 | 0:03:16 |
| auditor | 3 | a8ae744e064695db1 | Auditor: repair round 3 | large | high | 1 | 11 | 22 | 15.226 | 5.287 | 905.786 | 130.626 | 130.626 | 0 | 15.681 | 121.387 | 0:02:59 |
| validator | 1 | ac14a2144be6912b2 | Validator: full default run | small | low | 1 | 11 | 22 | 4.365 | 551 | 237.199 | 85.122 | 85.122 | 0 | 15.566 | 19.370 | 0:21:56 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 232 | 460 | 352.841 | 104.139 | 28.519.599 | 2.840.950 | 2.367.556 | 473.394 |
| medium | 53 | 106 | 40.745 | 18.059 | 2.349.269 | 436.061 | 436.061 | 0 |
| small | 11 | 22 | 4.365 | 551 | 237.199 | 85.122 | 85.122 | 0 |
| **Total** | 296 | 588 | 397.951 | 122.749 | 31.106.067 | 3.362.133 | 2.888.739 | 473.394 |

## Time

Duration of every spawn: lead (main session) 1: 0:10:47; spec-author 1: 0:10:57; skeptic 1: 0:06:32; spec-author 2: 0:03:44; test-implementer 1: 0:07:56; implementer 1: 0:04:19; cleaner 1: 0:01:39; spec-checker 1: 0:03:14; spec-author 3: 0:02:08; spec-checker 2: 0:02:08; auditor 1: 0:07:56; spec-author 4: 0:07:07; test-implementer 2: 0:28:31; implementer 2: 0:04:54; cleaner 2: 0:01:58; spec-checker 3: 0:03:15; auditor 2: 0:04:19; spec-author 5: 0:03:26; test-implementer 3: 0:05:00; implementer 3: 0:03:47; cleaner 3: 0:01:56; spec-checker 4: 0:03:16; auditor 3: 0:02:59; validator 1: 0:21:56.

Builds and test runs from the timing log (85 lines), sums in minutes and seconds:

| Role | Builds (sum) | Test runs (sum) | Per project, full + focused |
|---|---|---|---|
| cleaner | 3 (2:35) | 6 (1:58) | Formatter.Test 0 + 3, Analyzer.Test 0 + 3 |
| implementer | 1 (0:40) | 16 (12:25) | Formatter.Test 0 + 7, Analyzer.Test 0 + 6, ArchitectureTests 3 + 0 |
| validator | 1 (1:02) | 8 (20:24) | Analyzer.Test 1 + 0, Formatter.Test 1 + 0, Core.Test 1 + 0, Cli.Test 1 + 0, ArchitectureTests 1 + 0, Tooling.Test 1 + 0, Playground.Test 1 + 0, SelfHosting.Test 0 + 1 |
| spec-author | – | 6 (10:22) | ArchitectureTests 6 + 0 |
| test-implementer | – | 37 (20:21) | Analyzer.Test 0 + 6, Formatter.Test 0 + 27, ArchitectureTests 4 + 0 |
| spec-checker | – | 5 (7:31) | ArchitectureTests 4 + 0, Formatter.Test 0 + 1 |
| auditor | – | 2 (0:53) | Formatter.Test 0 + 2 |

## Decisions taken

Eleven. The one the maintainer may want to see is in the pull request: an identifier that ends in `U+FEFF` stays as written.

## Suggestions

- When the skeptic or the lead leaves a class as written in the formatter, check at that point whether an analyzer rule reports the class. The disagreement between FMT-CLEAN-011 and RH5602 was visible at the skeptic's stage, whose handover named it, and surfaced as a question only at the audit.
- A cost test with an absolute budget was too loose idle and too tight under load. Comparing one large input with many small ones of the same total size separated linear from quadratic by a factor of more than 20 in both states.
- `scripts/lib/dotnet-env.sh` has no fallback when `dotnet-install.sh` cannot be downloaded. A network that blocks `builds.dotnet.microsoft.com` stops every run until someone installs the SDK by hand.
