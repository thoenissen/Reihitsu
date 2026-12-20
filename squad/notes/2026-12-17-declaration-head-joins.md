# declaration-head-joins

| | |
|---|---|
| Date | 2026-12-17 |
| Run | issues #2117, #2118 |
| Pull request | #2319 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | 10 | Declare a comment or directive between a type declaration's (or namespace's) keyword and its name unsupported? | A (declare) | No (lead recommended B: the declaration deletes no special case) |
| 2 | 10 | Declare a comment or directive between a recursive or list pattern and its designation unsupported? | A (declare) | No (lead recommended B, same reason) |
| 3 | 10 | Declare a directive between a using declaration's `using` and its type unsupported? | A (declare) | Yes |
| 4 | 10 | Declare a comment or directive inside a `ref` type outside a declaration unsupported (widen FMT-UNSUP-024)? | A (declare) | No (lead recommended B: only non-compiling code holds it) |

The issues' own join questions, their neighbours, and four later cases were rare shapes (no corpus hit) and were decided by the lead.

## Cost

- Stops: 4 (one per escalation 10; questions 1–2 were one batch).
- Repair rounds: 3. Round 1: one stale change-doc sentence (spec checker). Round 2: auditor finding — the `ref`-type join swallowed code into a comment outside declarations; the lead had removed the guard (decision 18) on the skeptic's reachability claim, which was wrong because whole-document formatting reaches non-compiling `ref` types. The escalation-10 answer then turned the repair from "keep as written" into a refusal, so tests and spec were written twice in that round. Round 3: a doc-text fix after the audit broke an architecture doc test (backticked keywords in the phase ownership map); `verify-text-only.sh` cannot see that coupling.
- Two merges of `main` (the first with six conflicts, all additive).
- Expensive spawns: the first test implementer (~300k context growth), the skeptic and both audits (~150–210k each), the implementer (44 minutes, mostly full test runs hitting the background time limit).

## Usage

Session `bda5ebf4-42ac-5805-bc06-1833e8d6e426`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 29 | 108 | 218 | 53.160 | 7.845 | 18.793.576 | 255.175 | 0 | 255.175 | 63.507 | 197.429 | 0:39:09 |
| spec-author | 1 | a3b93a98e477c35e6 | Spec author: declaration-head joins | large | medium | 1 | 31 | 62 | 27.365 | 11.785 | 2.323.968 | 108.615 | 108.615 | 0 | 14.322 | 101.198 | 0:04:57 |
| spec-author | 2 | a3d1cdbfc8a651caa | Spec author: full draft | large | medium | 1 | 70 | 140 | 84.984 | 40.785 | 9.290.509 | 206.761 | 206.761 | 0 | 14.667 | 198.999 | 0:16:34 |
| skeptic | 1 | ae74130c71a96ba23 | Skeptic: declaration-head joins | large | high | 1 | 62 | 124 | 75.845 | 46.221 | 8.769.706 | 227.579 | 227.579 | 0 | 13.992 | 213.589 | 0:12:39 |
| spec-author | 3 | a7d641e8541296057 | Spec author: amendments | large | medium | 1 | 40 | 80 | 30.291 | 9.875 | 3.292.238 | 119.536 | 119.536 | 0 | 14.768 | 110.613 | 0:07:10 |
| test-implementer | 1 | a17b2ac6a71feadea | Test implementer: head joins | large | medium | 1 | 96 | 192 | 99.285 | 25.837 | 17.243.967 | 305.147 | 305.147 | 0 | 14.598 | 296.394 | 0:18:32 |
| implementer | 1 | ad926674966911f9b | Implementer: head joins | large | medium | 1 | 50 | 100 | 32.767 | 10.127 | 4.918.321 | 759.878 | 759.878 | 0 | 14.569 | 150.573 | 0:44:20 |
| test-implementer | 2 | afa9206f87524b643 | Test implementer: fix two tests | large | medium | 1 | 17 | 34 | 9.796 | 1.281 | 654.151 | 47.839 | 47.839 | 0 | 14.674 | 40.072 | 0:03:44 |
| implementer | 2 | afd30b03cb942843e | Implementer: remove ref guard | large | medium | 2 | 21 | 42 | 8.338 | 1.047 | 587.969 | 177.301 | 177.301 | 0 | 14.658 | 33.674 | 0:27:30 |
| spec-author | 4 | af152a30f7facaf2a | Spec author: RH5110 bullet | large | medium | 1 | 7 | 14 | 4.419 | 1.051 | 222.589 | 43.847 | 43.847 | 0 | 14.680 | 36.072 | 0:00:37 |
| cleaner | 1 | aebd3496ae40e3933 | Cleaner: head joins | medium | low | 1 | 19 | 38 | 8.323 | 466 | 549.183 | 44.081 | 44.081 | 0 | 14.522 | 29.561 | 0:05:00 |
| spec-checker | 1 | a1172cb32c603c5d8 | Spec checker: head joins | medium | medium | 1 | 13 | 26 | 6.871 | 1.985 | 502.572 | 74.046 | 74.046 | 0 | 14.027 | 60.021 | 0:02:49 |
| spec-author | 5 | acc6a0bc0b0b06663 | Spec author: repair round 1 | large | medium | 1 | 14 | 28 | 5.951 | 1.234 | 496.772 | 42.154 | 42.154 | 0 | 14.587 | 33.412 | 0:03:47 |
| spec-checker | 2 | a5c18c7a77bb9f955 | Spec checker: repair round 1 | medium | medium | 1 | 4 | 8 | 2.181 | 158 | 72.556 | 21.293 | 21.293 | 0 | 14.085 | 13.654 | 0:00:33 |
| spec-author | 6 | a75aab0ad2080a96f | Spec author: merge conflicts | large | medium | 1 | 9 | 18 | 5.020 | 946 | 284.295 | 41.667 | 41.667 | 0 | 14.717 | 33.855 | 0:01:17 |
| test-implementer | 3 | ab854e8e8cbc9f035 | Test implementer: merge conflicts | large | medium | 1 | 15 | 30 | 8.742 | 1.717 | 462.234 | 39.627 | 39.627 | 0 | 14.798 | 30.674 | 0:04:01 |
| auditor | 1 | a28ed111c02e82fce | Auditor: head joins | large | high | 1 | 47 | 94 | 51.656 | 31.086 | 6.107.184 | 214.730 | 214.730 | 0 | 14.110 | 207.063 | 0:08:33 |
| test-implementer | 4 | a6ad467b78a5f70a6 | Test implementer: repair round 2 | large | medium | 5 | 90 | 182 | 76.943 | 25.526 | 11.039.995 | 219.311 | 219.311 | 0 | 14.698 | 204.615 | 0:20:06 |
| spec-author | 7 | ab0c94caca06fea22 | Spec author: repair round 2 | large | medium | 1 | 29 | 58 | 17.440 | 5.767 | 1.874.166 | 88.355 | 88.355 | 0 | 14.771 | 73.586 | 0:04:38 |
| spec-author | 8 | a15dbd9304dfd985b | Spec author: widen FMT-UNSUP-024 | large | medium | 3 | 31 | 62 | 25.951 | 9.629 | 2.250.098 | 102.133 | 102.133 | 0 | 14.969 | 93.009 | 0:08:32 |
| implementer | 3 | a885128d7fc4f1996 | Implementer: repair round 2 | large | medium | 1 | 23 | 46 | 10.635 | 1.477 | 1.057.263 | 211.840 | 211.840 | 0 | 14.738 | 60.671 | 0:20:04 |
| cleaner | 2 | a529000a7cbd90976 | Cleaner: repair round 2 | medium | low | 1 | 5 | 10 | 1.580 | 0 | 99.266 | 29.463 | 29.463 | 0 | 14.641 | 14.824 | 0:02:01 |
| spec-checker | 3 | a288e880e692e62c8 | Spec checker: repair round 2 | medium | medium | 1 | 15 | 30 | 7.358 | 1.865 | 617.744 | 69.924 | 69.924 | 0 | 14.289 | 55.637 | 0:02:53 |
| auditor | 2 | a4efb42777563cb15 | Auditor: repair round 2 | large | high | 1 | 43 | 86 | 41.198 | 23.020 | 4.586.759 | 172.395 | 172.395 | 0 | 14.321 | 158.076 | 0:08:02 |
| spec-author | 9 | a060012d031b8571e | Spec author: audit doc finding | large | medium | 2 | 10 | 20 | 4.454 | 648 | 343.139 | 51.525 | 51.525 | 0 | 14.706 | 36.821 | 0:00:21 |
| cleaner | 3 | ae17f0532161ac48e | Cleaner: audit comment findings | medium | low | 1 | 5 | 10 | 2.243 | 0 | 94.403 | 28.830 | 28.830 | 0 | 14.867 | 13.965 | 0:00:22 |
| validator | 1 | a5c4d1ebb4a6e6979 | Validator: final tree | small | low | 1 | 12 | 24 | 4.327 | 356 | 239.651 | 88.197 | 88.197 | 0 | 14.139 | 18.234 | 0:26:26 |
| spec-author | 10 | a74802a7da4a8b121 | Spec author: repair round 3 | large | medium | 1 | 6 | 12 | 2.566 | 137 | 121.125 | 32.560 | 32.560 | 0 | 14.772 | 17.790 | 0:02:33 |
| issue-manager | 1 | a930815d55068c6f0 | Issue manager: follow-ups | medium | medium | 1 | 4 | 8 | 1.939 | 167 | 60.630 | 26.933 | 26.933 | 0 | 14.246 | 12.689 | 0:00:18 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 819 | 1.642 | 676.806 | 257.041 | 94.720.024 | 3.467.975 | 3.212.800 | 255.175 |
| medium | 65 | 130 | 30.495 | 4.641 | 1.996.354 | 294.570 | 294.570 | 0 |
| small | 12 | 24 | 4.327 | 356 | 239.651 | 88.197 | 88.197 | 0 |
| **Total** | 896 | 1.796 | 711.628 | 262.038 | 96.956.029 | 3.850.742 | 3.595.567 | 255.175 |

## Time

Spawn durations are in the `Duration` column above (the lead's 0:39:09 counts only its own prompt spans). No timing log exists for this run: the timing log arrived with a merge of `main` mid-run, after the roles had started, and no role wrote one; build and test-run counts are therefore not available.

## Decisions taken

29 rows. The ones worth the maintainer's eye: row 18 (remove the `ref`-type guard on an unreachability claim — reversed by the audit), row 25 (the widened FMT-UNSUP-024 keeps the reason text "inside a declaration's type" also for a `typeof` or alias), and row 26 (accepting quadratic precheck cost for absurdly nested `ref` types).

## Suggestions

- A reachability claim that rests on "no caller passes such a node" should also state whether whole-document formatting can produce the node inside non-compiling code; CS errors that are not parse errors still reach the formatter. Here the skeptic's claim held for node-level roots but not for the same syntax inside a document.
- `verify-text-only.sh` proves compiled code unchanged but a `sdd/` doc edit can still break the architecture doc tests; a post-audit doc fix should run `scripts/test.sh --project architecture` before it counts as proven.
- Lead prompts for repair rounds slipped into naming the fix (the guard); the roles caught it, but the lead's repair prompt template could point only at the finding.
