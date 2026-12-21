# core-dead-public-members

| | |
|---|---|
| Date | 2026-12-21 |
| Run | issue #2220 |
| Pull request | #2393 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None: the change removes unused internal Core API, so no visible output was in question.

## Cost

No stops, no repair rounds; every role was spawned once. Lane bug fix; the spec author was skipped (no spec names the removed members). The validator was the run's most expensive spawn by wall clock (22:30): its first default run hit its own 10-minute background limit during `Reihitsu.Tooling.Test` after five projects had already passed, and it ran the whole default set a second time. The skeptic was the largest by tokens, because it scanned every public Core name for further dead members.

## Usage

Session `287735cb-2fb7-5518-9edd-ee72789f06cd`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 9 | 41 | 81 | 16.865 | 2.297 | 4.976.844 | 117.494 | 0 | 117.494 | 69.021 | 84.942 | 0:03:49 |
| skeptic | 1 | aabaa37088089492e | Skeptic for issue 2220 | large | high | 1 | 49 | 98 | 31.287 | 12.690 | 3.763.629 | 124.731 | 124.731 | 0 | 15.066 | 115.049 | 0:04:57 |
| test-implementer | 1 | a5c1ea3ddda19dcfd | Test implementer for 2220 | large | medium | 1 | 23 | 46 | 13.653 | 2.527 | 1.084.825 | 62.939 | 62.939 | 0 | 15.543 | 54.303 | 0:04:22 |
| implementer | 1 | a2f2905a69f25258a | Implementer for 2220 | large | medium | 1 | 10 | 20 | 6.582 | 445 | 311.570 | 37.541 | 37.541 | 0 | 15.509 | 28.936 | 0:02:33 |
| cleaner | 1 | ad2268f9ad30b3311 | Cleaner for 2220 | medium | low | 1 | 5 | 10 | 1.767 | 107 | 103.441 | 23.770 | 23.770 | 0 | 15.394 | 15.281 | 0:01:06 |
| spec-checker | 1 | a5865aef98bc53025 | Spec checker for 2220 | medium | medium | 1 | 6 | 12 | 4.861 | 2.076 | 231.622 | 73.181 | 73.181 | 0 | 14.962 | 64.664 | 0:00:44 |
| auditor | 1 | a017df511c4ed55d9 | Auditor for 2220 | large | high | 1 | 19 | 38 | 13.777 | 4.812 | 1.081.450 | 82.470 | 82.470 | 0 | 15.016 | 73.897 | 0:02:17 |
| validator | 1 | a9dfbb782486f3f88 | Validator for 2220 | small | low | 2 | 14 | 28 | 4.909 | 666 | 271.198 | 57.902 | 57.902 | 0 | 14.973 | 14.049 | 0:22:30 |
| issue-manager | 1 | ac8013e28d2152719 | Issue manager for 2220 | medium | medium | 1 | 8 | 16 | 4.413 | 740 | 257.021 | 47.944 | 47.944 | 0 | 14.885 | 38.442 | 0:00:31 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 142 | 283 | 82.164 | 22.771 | 11.218.318 | 425.175 | 307.681 | 117.494 |
| medium | 19 | 38 | 11.041 | 2.923 | 592.084 | 144.895 | 144.895 | 0 |
| small | 14 | 28 | 4.909 | 666 | 271.198 | 57.902 | 57.902 | 0 |
| **Total** | 175 | 349 | 98.114 | 26.360 | 12.081.600 | 627.972 | 510.478 | 117.494 |

## Time

Spawn durations (from `Duration` above): skeptic 4:57, test implementer 4:22, implementer 2:33, cleaner 1:06, spec checker 0:44, auditor 2:17, validator 22:30, issue manager 0:31, lead 3:49.

From the timing log:

- Test implementer: 2 focused Core runs (11 s), 1 full ArchitectureTests run (109 s); no build.
- Implementer: 1 build (47 s); 1 focused Core run (3 s), 1 full ArchitectureTests run (51 s).
- Cleaner: 1 build (45 s); 1 focused Core run (2 s).
- Lead: 1 build (43 s).
- Validator: 1 build (44 s); the default set twice — the first pass covered Analyzer, Formatter, Core, Cli, ArchitectureTests (504 s) before its background limit stopped it, the second pass all seven projects (646 s); 1 focused SelfHosting line-count run (62 s).

## Decisions taken

Seven. The ones worth the maintainer's eye: `FluentChain.HasPrefix`, also dead and found by the skeptic, was removed as an adjacent fix; the issue's optional architecture test was left out and filed as #2397; the unread `FluentChain.AttachedParts` model went to the deferred register as a cleanup instead of an issue.

## Suggestions

- The validator's prompt or role file could tell it to run the default set with a background timeout above the set's runtime (about 11 minutes here), so a time limit does not repeat a passing run. Evidence: one full default run (504 s of passing projects) was thrown away.
