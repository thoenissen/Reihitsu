# core-dead-code-removal

| | |
|---|---|
| Date | 2026-12-10 |
| Run | issues #1475, #1740 |
| Pull request | #2212 |

## Questions to the maintainer

_None._ No visible output changes; both issues delete uncalled `Reihitsu.Core` members.

## Cost

No stops, no repair rounds, every role spawned once. Lane bug-fix (production without a change doc) although the issues proposed tooling and tests. The test implementer ran with no reproduction to write, only to delete and retarget tests ahead of the implementer so each commit builds. The skeptic was the largest spawn (whole-repository caller search plus an extra scan of Core's public statics that produced the follow-up). The validator's full default test set dominated wall-clock time (about 16 minutes).

## Usage

Session `4d4ca1e3-f6c6-5db9-8e3a-8d7fceac9f14`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 3 | 36 | 84 | 12.054 | 1.403 | 3.456.576 | 89.888 | 0 | 89.888 | 52.335 | 67.551 |
| skeptic | 1 | ab8745171d045507e | Skeptic: Core dead code | large | high | 1 | 27 | 54 | 21.481 | 8.721 | 1.532.360 | 86.785 | 86.785 | 0 | 12.981 | 79.744 |
| test-implementer | 1 | adbceec4513eec337 | Test implementer: Core dead code | large | medium | 1 | 9 | 18 | 6.285 | 525 | 253.391 | 33.868 | 33.868 | 0 | 13.529 | 26.096 |
| implementer | 1 | a2086e5c889e9bd0f | Implementer: Core dead code | large | medium | 1 | 13 | 26 | 5.551 | 375 | 354.185 | 30.584 | 30.584 | 0 | 13.439 | 23.544 |
| cleaner | 1 | aeb4118138c855467 | Cleaner: Core dead code | medium | low | 1 | 5 | 10 | 1.520 | 0 | 73.435 | 20.861 | 20.861 | 0 | 13.426 | 7.437 |
| spec-checker | 1 | a89c9ed1678acd628 | Spec checker: Core dead code | medium | medium | 1 | 5 | 10 | 1.946 | 86 | 100.263 | 31.441 | 31.441 | 0 | 12.975 | 18.468 |
| auditor | 1 | a898ad7502daf85b9 | Auditor: Core dead code | large | high | 1 | 19 | 38 | 13.119 | 3.128 | 939.779 | 69.267 | 69.267 | 0 | 13.031 | 61.532 |
| validator | 1 | a6cab25bc982a086f | Validator: Core dead code | small | low | 1 | 22 | 44 | 6.107 | 802 | 481.250 | 29.990 | 29.990 | 0 | 13.020 | 16.972 |
| issue-manager | 1 | a53131a602a687f0f | Issue manager: follow-ups | medium | medium | 1 | 6 | 12 | 2.859 | 63 | 118.543 | 30.933 | 30.933 | 0 | 12.951 | 17.984 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 104 | 220 | 58.490 | 14.152 | 6.536.291 | 310.392 | 220.504 | 89.888 |
| medium | 16 | 32 | 6.325 | 149 | 292.241 | 83.235 | 83.235 | 0 |
| small | 22 | 44 | 6.107 | 802 | 481.250 | 29.990 | 29.990 | 0 |
| **Total** | 142 | 296 | 70.922 | 15.103 | 7.309.782 | 423.617 | 333.729 | 89.888 |

## Decisions taken

Six: the lane (bug-fix rather than the issues' tooling/tests), no change doc, retargeting the one `OrderUsings` test that was the only Core-level coverage of `GetUsings` on a namespace and of `WithUsings`, filing the six further uncalled Core statics as one follow-up (#2220) instead of taking them in, running the test implementer without a reproduction, and the issues' wrong test-project path.

## Suggestions

- Dead-code removal issues are routinely filed with `Lane: tooling` or `Lane: tests`, but deleting a production member is bug-fix by the lane-check table. The issue template or the issue manager could derive the `Lane:` line from the paths named under *Files or areas*.
- The bug-fix lane's test-implementer stage is framed as "reproduction"; for pure removals it still pays off as the stage that updates tests before production changes. A one-line note in `lanes.md` for removals would save the lead the decision.
