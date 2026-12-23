# rh8107-owns-void-members

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issue #1293 |
| Pull request | #2460 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Several `<returns>` on a `void` member, once RH8106 skips it | A: RH8107 stays unchanged and reports only the first | yes |
| 2 | output question | The scope sentence of the RH8106 rule page | A: "... that return a value" | yes |

## Cost

- Stops: one batch of output questions, after the skeptic. The run was also paused once at the maintainer's request and continued in a fresh session, because the first session had started without the repository and its role agents were not registered.
- Repair rounds: one, after the spec check: a sentence of RH8106-002 still demanded diagnostics on `void` members, against the new RH8106-003. No code, test, or output changed, and no validator failure caused it. The cleaner was not run again, because the repair changed only Markdown.
- Spec author three times in this session: checking and completing the first session's draft, recording the answers, repair round 1. The first follow-up went to a fresh agent because the cache was cold, the second because it was a repair round. Spec checker twice because of the repair round.
- Most expensive: the skeptic and the auditor, then the first spec author, for a production change of one condition.

## Usage

Session `25008773-6891-5c12-834c-9fc72e0837b2`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 14 | 33 | 67 | 20.722 | 1.382 | 4.806.753 | 153.119 | 0 | 153.119 | 71.901 | 124.957 | 0:04:52 |
| spec-author | 1 | a7a0777bd810d4c51 | Spec author for #1293 | large | medium | 1 | 10 | 20 | 11.597 | 3.314 | 691.786 | 100.618 | 100.618 | 0 | 16.102 | 91.420 | 0:05:19 |
| skeptic | 1 | a314cf0cda0c0d69b | Skeptic for #1293 | large | high | 1 | 10 | 20 | 19.520 | 7.958 | 738.245 | 123.450 | 123.450 | 0 | 15.477 | 114.417 | 0:03:25 |
| spec-author | 2 | a1ada48b5841ca186 | Amend change doc for #1293 | large | medium | 1 | 5 | 10 | 3.238 | 280 | 145.806 | 40.222 | 40.222 | 0 | 15.777 | 31.349 | 0:02:36 |
| test-implementer | 1 | a83543c7a75b9468b | Tests for #1293 | large | medium | 1 | 9 | 18 | 7.611 | 1.313 | 523.489 | 95.580 | 95.580 | 0 | 15.514 | 85.910 | 0:03:21 |
| implementer | 1 | a592f73fd4bdab66d | Implement #1293 | large | medium | 1 | 6 | 12 | 3.578 | 122 | 150.835 | 39.414 | 39.414 | 0 | 15.494 | 29.764 | 0:03:01 |
| cleaner | 1 | af5e57b04a0281c63 | Clean #1293 | medium | low | 1 | 5 | 10 | 1.369 | 33 | 90.424 | 27.592 | 27.592 | 0 | 15.482 | 12.112 | 0:01:10 |
| spec-checker | 1 | a2a9ab8d32810bd66 | Spec check #1293 | medium | medium | 1 | 6 | 12 | 5.562 | 2.541 | 203.442 | 69.547 | 69.547 | 0 | 15.053 | 54.496 | 0:02:32 |
| spec-author | 3 | a5562320374534b7f | Spec repair #1293 | large | medium | 1 | 5 | 10 | 3.041 | 479 | 124.939 | 38.664 | 38.664 | 0 | 15.535 | 30.033 | 0:02:26 |
| spec-checker | 2 | a05b29318e0b61f79 | Recheck spec #1293 | medium | medium | 1 | 6 | 12 | 4.162 | 1.478 | 205.227 | 64.578 | 64.578 | 0 | 15.087 | 55.936 | 0:02:40 |
| auditor | 1 | af55b2bcec42a2d5c | Audit #1293 | large | high | 1 | 8 | 16 | 9.915 | 2.897 | 506.623 | 123.347 | 123.347 | 0 | 15.129 | 113.601 | 0:01:47 |
| validator | 1 | a94df51087ddc09fb | Validate #1293 | small | low | 2 | 10 | 20 | 4.130 | 691 | 172.193 | 72.835 | 72.835 | 0 | 15.015 | 14.281 | 0:20:43 |
| issue-manager | 1 | acc94fae9943e3b24 | Follow-up for #1293 | medium | medium | 1 | 6 | 12 | 2.261 | 341 | 157.477 | 34.077 | 34.077 | 0 | 15.038 | 24.422 | 0:00:17 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 86 | 173 | 79.222 | 17.745 | 7.688.476 | 714.414 | 561.295 | 153.119 |
| medium | 23 | 46 | 13.354 | 4.393 | 656.570 | 195.794 | 195.794 | 0 |
| small | 10 | 20 | 4.130 | 691 | 172.193 | 72.835 | 72.835 | 0 |
| **Total** | 119 | 239 | 96.706 | 22.829 | 8.517.239 | 983.043 | 829.924 | 153.119 |

The table covers the second session only; the usage of the first one, which made the claim, the intake check, and the partial draft, is not available here.

## Time

Durations per spawn, from the table above: lead (main session) 0:04:28 up to the validator's result; spec-author 0:05:19 + 0:02:36 + 0:02:26; skeptic 0:03:25; test-implementer 0:03:21; implementer 0:03:01; cleaner 0:01:10; spec-checker 0:02:32 + 0:02:40; auditor 0:01:47; validator 0:20:43; issue-manager 0:00:17.

From the timing log, which holds only the second session's lines:

| Role | Builds | Full test runs | Focused test runs |
|---|---|---|---|
| lead | 1 (60 s) | - | - |
| spec-author | - | 3 ArchitectureTests (382 s) | - |
| test-implementer | - | 1 ArchitectureTests (75 s) | 1 Analyzer (57 s) |
| implementer | - | 1 ArchitectureTests (63 s) | 2 Analyzer (93 s) |
| cleaner | 1 (52 s) | - | 1 Analyzer (7 s) |
| spec-checker | - | 2 ArchitectureTests (242 s) | - |
| validator | 1 (56 s) | 1 each of Analyzer, Formatter, Core, Cli, ArchitectureTests, Tooling, Playground (1134 s) | 1 SelfHosting (83 s) |

## Decisions taken

Six, none about visible output: two on how roles were spawned in the two sessions, keeping the `void` exclusion as a requirement of its own, dropping a remark of the issue about a rule without a fix, opening the repair round, and skipping the cleaner in it.

## Suggestions

- When a run adds a condition to one requirement, the spec author rereads every other requirement of the same spec for a sentence the condition contradicts. Here the first session's draft, two spec-author passes, and the skeptic all missed RH8106-002, and finding it at the spec check cost two further spawns. The existing duty covers stale examples only.
