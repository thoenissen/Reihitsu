# nested-doc-elements

| | |
|---|---|
| Date | 2026-12-27 |
| Run | issue #1712 |
| Pull request | #2523 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Nested elements: a new rule RH8310, or RH8307 extended | New rule | yes |
| 2 | output question | Every nested element the formatter lays out, or a fixed list of block elements | Every one the formatter lays out | yes |
| 3 | output question | A reported element inside another reported one: both, or only the outermost | Both | yes |
| 4 | output question | Report the two neighbouring shapes RH8307 leaves alone | No | yes |
| 5 | output question | The code fix title, message, and rule page of RH8310 | A fix title of its own, the rest as drafted | yes |

## Cost

Two stops, both output-question batches: questions 1 to 4 as shape questions before the full draft, question 5 after the skeptic. One repair round, for a spec checker finding: a case decided by an answered pattern stood only in `00-lead.md`, not in the change doc. No validator failure. Lane: behavior change; the issue manager was skipped, because no candidate passed the follow-up filter.

Spawned more than once: the spec author four times (shape questions, full draft, amendment after batch 2, repair), each fresh because the previous agent was large and its cache cold; the test implementer twice, because a cost test's committed input did not match its description, which the implementer noticed; the spec checker twice, for the repair. The cleaner did not run again after `origin/main` was merged: no path overlapped and the Release build was green.

The most expensive spawns were the first test implementer (context growth 236 thousand tokens, 29 minutes) and the auditor (229 thousand tokens).

## Usage

Session `ce51f714-332b-54df-a5c2-311a6b5066e0`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 16 | 42 | 82 | 29.680 | 2.533 | 7.412.779 | 197.423 | 0 | 197.423 | 64.751 | 174.118 | 0:08:31 |
| spec-author | 1 | a30923bfbd00d647b | Spec author for #1712 | large | medium | 1 | 14 | 28 | 20.049 | 5.919 | 1.246.546 | 285.245 | 285.245 | 0 | 15.592 | 142.140 | 0:14:39 |
| spec-author | 2 | aa5e253f7713bb41d | Spec author full draft #1712 | large | medium | 1 | 13 | 26 | 36.361 | 9.194 | 1.608.151 | 204.071 | 204.071 | 0 | 15.663 | 188.410 | 0:09:53 |
| skeptic | 1 | a3169b950c35f7664 | Skeptic for #1712 | large | high | 1 | 16 | 32 | 34.506 | 13.324 | 1.988.212 | 190.988 | 190.988 | 0 | 15.097 | 182.335 | 0:09:32 |
| spec-author | 3 | a8f1f1ecf0de6038d | Spec amendment for #1712 | large | medium | 1 | 6 | 12 | 5.238 | 939 | 248.232 | 61.049 | 61.049 | 0 | 15.843 | 52.110 | 0:04:07 |
| test-implementer | 1 | a7ae183312942ca98 | Tests for RH8310 (#1712) | large | medium | 1 | 20 | 40 | 47.094 | 10.313 | 2.822.529 | 678.876 | 678.876 | 0 | 15.729 | 235.915 | 0:28:42 |
| implementer | 1 | aec8b19977afa9ead | Implement RH8310 (#1712) | large | medium | 1 | 10 | 20 | 17.409 | 2.844 | 903.595 | 142.991 | 142.991 | 0 | 15.782 | 134.112 | 0:07:36 |
| test-implementer | 2 | aa93015958314294d | Test corrections for RH8310 | large | medium | 1 | 12 | 24 | 13.019 | 2.067 | 668.209 | 170.185 | 170.185 | 0 | 15.873 | 82.242 | 0:21:02 |
| cleaner | 1 | aca67639c7fb34ddb | Clean up RH8310 changes | medium | low | 1 | 7 | 14 | 2.625 | 422 | 174.874 | 35.698 | 35.698 | 0 | 15.600 | 20.100 | 0:03:32 |
| spec-checker | 1 | ae7a8c137c505e3c9 | Spec check for #1712 | medium | medium | 1 | 10 | 20 | 12.196 | 6.679 | 748.120 | 128.776 | 128.776 | 0 | 15.182 | 113.596 | 0:04:04 |
| spec-author | 4 | a5638cbf4a1b9d4fb | Record decision 5 in change doc | large | medium | 1 | 7 | 14 | 6.192 | 1.435 | 289.513 | 65.476 | 65.476 | 0 | 15.717 | 55.603 | 0:03:31 |
| spec-checker | 2 | a35a501056c8fe577 | Re-check after repair round 1 | medium | medium | 1 | 5 | 10 | 3.250 | 667 | 111.643 | 30.900 | 30.900 | 0 | 15.230 | 22.115 | 0:02:51 |
| auditor | 1 | ae9895fc30d53906c | Full audit of RH8310 (#1712) | large | high | 1 | 13 | 26 | 26.262 | 9.997 | 1.981.941 | 237.571 | 237.571 | 0 | 15.298 | 228.715 | 0:07:17 |
| validator | 1 | ab6c7087482595a2f | Validate final tree #1712 | small | low | 1 | 10 | 20 | 3.833 | 507 | 148.235 | 100.646 | 100.646 | 0 | 15.172 | 13.747 | 0:30:18 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 153 | 304 | 235.810 | 58.565 | 19.169.707 | 2.233.875 | 2.036.452 | 197.423 |
| medium | 22 | 44 | 18.071 | 7.768 | 1.034.637 | 195.374 | 195.374 | 0 |
| small | 10 | 20 | 3.833 | 507 | 148.235 | 100.646 | 100.646 | 0 |
| **Total** | 185 | 368 | 257.714 | 66.840 | 20.352.579 | 2.529.895 | 2.332.472 | 197.423 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, per role:

- spec-author: test runs ArchitectureTests 3 full (405 s).
- test-implementer: 1 build (10 s); test runs Analyzer.Test 40 focused, Formatter.Test 32 focused, ArchitectureTests 4 full (2356 s).
- implementer: test runs Analyzer.Test 5 focused, Formatter.Test 3 focused, Core.Test 1 focused, ArchitectureTests 1 full (318 s).
- cleaner: 1 build (59 s); test runs Analyzer.Test 2 focused, Formatter.Test 2 focused, Core.Test 1 focused, ArchitectureTests 1 full (124 s).
- lead: 2 builds (116 s).
- spec-checker: test runs ArchitectureTests 2 full, Analyzer.Test 1 focused (258 s).
- validator: 1 build (58 s); test runs Analyzer.Test 1 full, Formatter.Test 1 full, Core.Test 1 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (1207 s).

The log of the test implementer also holds the runs of its copies outside the repository, among them cost tests that fail on purpose and take minutes. The skeptic and the auditor logged no run.

## Decisions taken

7. The one with weight: the decision which nested elements the formatter lays out moved to `Reihitsu.Core`, so the rule and the formatter share one owner. Two register entries were written, and one was updated.

## Suggestions

- The lead recorded a case an answered pattern decides only in `00-lead.md`; the spec checker caught it at the price of a repair round. `lead.md`, section 4, could name the change doc as the place in the row for such a case.
- The validator took 30 minutes, about as long as the longest other spawn; its test projects run one after the other.
