# static-constructor-private-group

| | |
|---|---|
| Date | 2026-12-24 |
| Run | issue #1448 |
| Pull request | #2472 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Which rule reports an undocumented static constructor? | RH8018, wherever it is declared | yes |
| 2 | output question | Do the pages of RH8017 and RH8018 say "every static constructor"? | Yes | yes |

## Cost

One stop, a batch of two output questions before the tests. No repair round. Lane: behavior change, no role skipped; the issue manager had no candidate. The spec author ran twice, the second time for the answers and two internal corrections, as a fresh agent because the first was large and its cache cold. The most expensive spawn was the skeptic, and the longest was the validator, for a production change of one condition.

## Usage

Session `6d4cf440-4385-5b8e-9910-be5c3641610a`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 11 | 34 | 65 | 21.988 | 1.998 | 5.224.237 | 160.421 | 0 | 160.421 | 70.753 | 132.617 | 0:14:54 |
| spec-author | 1 | a908596c055f94266 | Spec author for #1448 | large | medium | 1 | 9 | 18 | 12.864 | 2.880 | 578.940 | 101.627 | 101.627 | 0 | 15.582 | 92.949 | 0:06:59 |
| skeptic | 1 | a364bb09fd1f687fe | Skeptic for #1448 | large | high | 1 | 13 | 26 | 15.815 | 4.103 | 1.072.080 | 127.866 | 127.866 | 0 | 15.147 | 119.163 | 0:03:43 |
| spec-author | 2 | a4bf2acd65831adcf | Carry answers into the spec | large | medium | 1 | 8 | 16 | 6.549 | 922 | 393.702 | 77.439 | 77.439 | 0 | 15.778 | 68.565 | 0:05:13 |
| test-implementer | 1 | a504c480c46276615 | Tests for #1448 | large | medium | 1 | 9 | 18 | 9.374 | 1.575 | 469.906 | 84.296 | 84.296 | 0 | 15.602 | 75.600 | 0:04:52 |
| implementer | 1 | adfaa4c18b3fed10d | Implement #1448 | large | medium | 1 | 7 | 14 | 4.932 | 258 | 230.726 | 43.513 | 43.513 | 0 | 15.639 | 34.777 | 0:05:19 |
| cleaner | 1 | af6dcad45b0a190a8 | Clean the #1448 changes | medium | low | 1 | 6 | 12 | 1.454 | 37 | 135.604 | 33.731 | 33.731 | 0 | 15.573 | 18.160 | 0:02:04 |
| spec-checker | 1 | ade838b7355ac29eb | Spec check for #1448 | medium | medium | 1 | 7 | 14 | 6.616 | 3.325 | 259.913 | 88.942 | 88.942 | 0 | 15.141 | 73.803 | 0:04:03 |
| auditor | 1 | af367c15ba9b7a6b3 | Audit #1448 | large | high | 1 | 8 | 16 | 8.841 | 1.557 | 448.981 | 99.096 | 99.096 | 0 | 15.184 | 89.295 | 0:03:01 |
| validator | 1 | a14cf8b1b2b47c9fd | Validate #1448 | small | low | 1 | 15 | 30 | 5.489 | 785 | 362.104 | 55.798 | 55.798 | 0 | 15.249 | 18.731 | 0:26:09 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 88 | 173 | 80.363 | 13.293 | 8.418.572 | 694.258 | 533.837 | 160.421 |
| medium | 13 | 26 | 8.070 | 3.362 | 395.517 | 122.673 | 122.673 | 0 |
| small | 15 | 30 | 5.489 | 785 | 362.104 | 55.798 | 55.798 | 0 |
| **Total** | 116 | 229 | 93.922 | 17.440 | 9.176.193 | 872.729 | 712.308 | 160.421 |

## Time

Spawns: spec author 0:06:59 and 0:05:13, skeptic 0:03:43, test implementer 0:04:52, implementer 0:05:19, cleaner 0:02:04, spec checker 0:04:03, auditor 0:03:01, validator 0:26:09.

| Role | Builds | Focused runs | Full runs | Build time | Test time |
|---|---|---|---|---|---|
| Spec author | 0 | Analyzer 1 | Architecture 2 | 0 s | 426 s |
| Test implementer | 0 | Analyzer 1 | Architecture 1 | 0 s | 213 s |
| Implementer | 0 | Analyzer 3 | Architecture 1 | 0 s | 273 s |
| Cleaner | 1 | Analyzer 1 | 0 | 101 s | 10 s |
| Spec checker | 0 | 0 | Architecture 1 | 0 s | 190 s |
| Validator | 1 | Self-hosting 1 | Analyzer, Formatter, Core, CLI, Architecture, Tooling, Playground 1 each | 96 s | 2253 s |
| Lead | 2 | Analyzer 1 | Architecture 1 | 209 s | 122 s |

The validator ran the seven projects two at a time, so the 2120 s of the default set took 1319 s of wall-clock time.

## Decisions taken

Seven: write down that union constructors are checked, later replaced by "a constructor declared in the body of a type" in both rule specs; leave the ordering rules' spec alone; let the change doc cover every rejected modifier on a static constructor; update two code comments with the code; run the default set as separate runs, two at a time, against the validator's "never split it"; merge `main` after the audit without a second audit or full run, because it touched no file of the run and left its diff unchanged, with a Release build, the RH8017 and RH8018 tests, and the architecture tests on the merged tree.

## Suggestions

- The spec author left the rule pages unchanged although the pull request that wrote their sentence had named this issue as the reason for its wording. Reading the pull requests that link the issue, before the draft, would have found that without the skeptic.
- Running the default set's projects two at a time cut its time by about a third. The Tooling and Analyzer projects, the two longest, belong in different chains and first in them.
