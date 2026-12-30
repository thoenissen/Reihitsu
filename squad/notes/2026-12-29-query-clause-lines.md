# query-clause-lines

| | |
|---|---|
| Date | 2026-12-29 |
| Run | issue #2449 |
| Pull request | #2535 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Whether a query on one line that fits gets one clause per line | A: always one clause per line | yes |
| 2 | output question | Whether a query over several lines whose clauses share a line gets one clause per line | A: yes | yes |
| 3 | output question | Whether the clauses break before a clause is wrapped inside | A: yes | yes |
| 4 | output question | Where the `into` of a query continuation stands | A: on the line on which the clause in front of it ends | yes |
| 5 | output question | Whether a query inside an interpolated string is broken | A: no, it stays as written | yes |
| 6 | output question | Whether a query in a tuple or a `for` header gets one clause per line | B: yes | yes |
| 7 | output question | The `into` of a continuation inside an interpolated string | A: stays as written | taken by the recommendation |
| 8 | output question | A blank line between two clauses in a tuple or a `for` header | A: removed | taken by the recommendation |
| 9 | output question | The `into` in an argument that a code fix keeps as written | A: only the `into` joins | taken by the recommendation |
| 10 | output question | A query in a tuple or a `for` header that stands inside an interpolated string | A: joined, as before | taken by the recommendation |
| 11 | escalation 10 | Whether to declare a comment or directive in front of a continuation's `into` unsupported | A: no | taken by the recommendation |

With the first answers, the maintainer decided that follow-up questions of the run take their recommendation. Questions 7 to 11 were therefore not asked; the pull request lists them.

## Cost

One stop, the first batch of output questions. One repair round, from the auditor's low finding (two test summaries that claimed a case their fixtures did not hold); its other finding, a private copy of a `Reihitsu.Core` helper, was an architecture finding and repaired in the same pass. No round came from a validator failure.

Spawned more than once: the spec author, three times (shape questions, full draft, amendments after the skeptic); the test implementer, three times (tests, a test that called the helper for one fix on a source with two diagnostics, the repair); the implementer, twice; the cleaner and the spec checker, twice each; the auditor, three times, once ending in a state mismatch after under a minute because `main` had moved between the merge and the spawn. Every follow-up went to a fresh agent, because the earlier one was large or its cache cold.

The most expensive spawns by context growth were the skeptic (278 thousand tokens), the implementer (238), and the spec checker (197). The longest were the validator (32 minutes), the first test implementer (23), and the full spec draft (23).

## Usage

Session `48bd9e67-930d-5031-a6a7-1ee9dab3eaeb`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 19 | 53 | 97 | 43.936 | 3.349 | 10.544.300 | 266.947 | 0 | 266.947 | 70.688 | 202.273 | 0:17:02 |
| spec-author | 1 | a9e9e757fbc458c0a | Spec author for issue 2449 | large | medium | 1 | 14 | 28 | 27.080 | 11.104 | 1.270.494 | 152.777 | 152.777 | 0 | 15.766 | 143.915 | 0:05:02 |
| spec-author | 2 | aa62341e3c138865f | Full spec draft for 2449 | large | medium | 1 | 48 | 96 | 73.630 | 22.401 | 10.924.265 | 432.144 | 432.144 | 0 | 15.790 | 66.280 | 0:22:34 |
| skeptic | 1 | a6fccaed52e9ee353 | Skeptic for issue 2449 | large | high | 1 | 22 | 44 | 48.450 | 21.510 | 4.308.057 | 286.563 | 286.563 | 0 | 15.322 | 277.685 | 0:12:25 |
| spec-author | 3 | a9eeb63cd0507cb59 | Amend spec after skeptic | large | medium | 1 | 11 | 22 | 24.570 | 7.940 | 1.058.725 | 152.485 | 152.485 | 0 | 15.856 | 143.533 | 0:07:16 |
| test-implementer | 1 | a312b82a9a5bef09e | Tests for issue 2449 | large | medium | 1 | 40 | 80 | 83.296 | 16.203 | 6.768.465 | 511.814 | 511.814 | 0 | 15.810 | 142.501 | 0:23:21 |
| implementer | 1 | aa30bf7fe897c18b9 | Implement issue 2449 | large | medium | 1 | 19 | 38 | 28.706 | 8.528 | 3.282.133 | 247.000 | 247.000 | 0 | 15.765 | 238.138 | 0:19:24 |
| test-implementer | 2 | acc7213791cef9a50 | Correct disputed RH5101 test | large | medium | 1 | 7 | 14 | 4.196 | 482 | 245.587 | 57.511 | 57.511 | 0 | 15.763 | 47.592 | 0:03:16 |
| cleaner | 1 | ada4b65f91f600f34 | Clean up issue 2449 diff | medium | low | 1 | 10 | 20 | 3.488 | 796 | 340.255 | 47.328 | 47.328 | 0 | 15.655 | 31.675 | 0:05:51 |
| spec-checker | 1 | aad21d537757c8a95 | Spec check for issue 2449 | medium | medium | 1 | 15 | 30 | 19.182 | 10.484 | 1.960.516 | 211.777 | 211.777 | 0 | 15.166 | 196.613 | 0:05:12 |
| auditor | 1 | a42bd160d41fce8db | Full audit of issue 2449 | large | high | 1 | 36 | 72 | 52.461 | 16.743 | 7.227.543 | 444.223 | 444.223 | 0 | 15.341 | 77.109 | 0:18:35 |
| implementer | 2 | a4fcc821bbc3f6817 | Repair audit finding 1 | large | medium | 1 | 8 | 16 | 6.463 | 1.015 | 390.956 | 88.366 | 88.366 | 0 | 15.752 | 72.616 | 0:04:11 |
| test-implementer | 3 | aab85aeddeaf8d6fc | Repair audit finding 2 | large | medium | 1 | 9 | 18 | 13.101 | 4.078 | 689.774 | 136.074 | 136.074 | 0 | 15.703 | 126.215 | 0:04:34 |
| cleaner | 2 | a10b2f8d1138dc327 | Clean the audit repairs | medium | low | 1 | 6 | 12 | 2.132 | 101 | 130.353 | 32.211 | 32.211 | 0 | 15.661 | 16.552 | 0:02:45 |
| spec-checker | 2 | af9069017a82a2c76 | Spec check of repairs | medium | medium | 1 | 12 | 24 | 8.433 | 2.832 | 574.843 | 84.565 | 84.565 | 0 | 15.245 | 69.322 | 0:03:12 |
| auditor | 2 | acde7a70c5570dac1 | Audit the repairs | large | high | 1 | 7 | 14 | 5.141 | 905 | 250.846 | 48.001 | 48.001 | 0 | 15.460 | 38.983 | 0:00:42 |
| auditor | 3 | a62e723cfd1c85861 | Audit the repairs again | large | high | 1 | 11 | 22 | 12.878 | 3.278 | 1.087.033 | 166.672 | 166.672 | 0 | 15.540 | 157.574 | 0:02:48 |
| validator | 1 | a47d1b55334aae380 | Full validation run | small | low | 1 | 17 | 34 | 5.437 | 713 | 447.752 | 96.831 | 96.831 | 0 | 15.234 | 24.527 | 0:32:12 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 285 | 561 | 423.908 | 117.536 | 48.048.178 | 2.990.577 | 2.723.630 | 266.947 |
| medium | 43 | 86 | 33.235 | 14.213 | 3.005.967 | 375.881 | 375.881 | 0 |
| small | 17 | 34 | 5.437 | 713 | 447.752 | 96.831 | 96.831 | 0 |
| **Total** | 345 | 681 | 462.580 | 132.462 | 51.501.897 | 3.463.289 | 3.196.342 | 266.947 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 5 full (470 s).
- test-implementer: test runs Formatter.Test and Analyzer.Test 5 focused each, ArchitectureTests 3 full (747 s).
- implementer: 3 builds (201 s); test runs Formatter.Test and Analyzer.Test 6 focused each, ArchitectureTests 3 full (1201 s).
- cleaner: 2 builds (146 s); test runs Formatter.Test and Analyzer.Test 3 focused each, ArchitectureTests 1 full (393 s).
- spec-checker: 2 builds (142 s); test runs ArchitectureTests 2 full (154 s).
- auditor: test runs Formatter.Test 1 focused (11 s).
- lead: 3 builds (233 s); one run of the cost tests of `LongExpressionCostTests` (137 s).
- validator: 1 build (76 s); test runs Analyzer.Test, Formatter.Test, Core.Test, Cli.Test, ArchitectureTests, Tooling.Test, and Playground.Test 1 full each, SelfHosting.Test 1 focused (1292 s).

The sums add up runs that partly ran at the same time. The skeptic logged no run.

## Decisions taken

12, none of which put a visible output in question. One the maintainer may want to see: RH5401 and RH5419 no longer offer their fix when the expression is a query, which their unchanged specs demand because the formatted declaration spans several lines.

## Suggestions

- The spec checker's check for a test per named requirement raised a finding for requirements whose existing tagged tests were updated, which `squad/coverage-first.md` calls a valid outcome. Its role file could say that an updated tagged test counts.
- The default test run leaves out the cost tests, and no role reruns them after a repair of production code. The lead ran the affected class once before publishing; the playbook could name who does.
