# cost-tests-small-stack

| | |
|---|---|
| Date | 2026-12-27 |
| Run | issue #2514 |
| Pull request | #2518 |

## Questions to the maintainer

_None._

## Cost

No stops. One repair round, for one spec-checker finding: a sentence in a summary that could be read two ways. Lane tests; the spec author was skipped because the run adds no spec, and the implementer and the auditor are not in the lane.

Spawned more than once:

- The cleaner, for the comment repair.
- The spec checker, for that repair.
- The validator: the lead started it next to the spec checker, then stopped it within seconds, because the finding changed a path under `tests/`.

The test implementer was the most expensive spawn. The premise check had said that only the first parse of the RH8205 cost test needs a large stack. A second parse runs in Roslyn's cleanup on a thread pool thread, and finding a way around it took mutation runs in a scratch worktree.

## Usage

Session `099edd91-99af-568f-8c82-cd50d7eb907d`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 7 | 21 | 40 | 14.049 | 1.985 | 2.863.930 | 179.037 | 0 | 179.037 | 68.035 | 111.174 | 0:10:07 |
| skeptic | 1 | a5da6bc46b872845a | Skeptic premise check #2514 | large | high | 1 | 12 | 24 | 19.891 | 7.295 | 961.944 | 288.333 | 288.333 | 0 | 15.259 | 133.228 | 0:08:55 |
| test-implementer | 1 | a61025ba8be915775 | Test implementer #2514 | large | medium | 1 | 16 | 32 | 25.714 | 9.737 | 1.198.368 | 391.861 | 391.861 | 0 | 15.732 | 132.169 | 0:27:37 |
| cleaner | 1 | a4d663b45979c815e | Cleaner #2514 | medium | low | 1 | 9 | 18 | 2.866 | 522 | 233.827 | 28.846 | 28.846 | 0 | 15.546 | 20.205 | 0:03:46 |
| validator | 1 | a96675935c91efa11 | Validator #2514 | small | low | 1 | 5 | 10 | 1.076 | 84 | 82.378 | 23.904 | 23.904 | 0 | 15.162 | 8.744 | 0:00:06 |
| spec-checker | 1 | ac01f29e1e43f0f0b | Spec checker #2514 | medium | medium | 1 | 6 | 12 | 5.409 | 2.696 | 187.706 | 51.359 | 51.359 | 0 | 15.090 | 42.714 | 0:00:36 |
| cleaner | 2 | ab2ea2538c3e0be29 | Repair comment wording #2514 | medium | low | 1 | 5 | 10 | 2.248 | 330 | 106.792 | 26.385 | 26.385 | 0 | 15.613 | 17.677 | 0:01:00 |
| validator | 2 | a99614d6a2b744fbe | Validator #2514 final tree | small | low | 2 | 12 | 24 | 4.151 | 420 | 230.889 | 64.321 | 64.321 | 0 | 15.156 | 13.838 | 0:13:38 |
| spec-checker | 2 | a7f722432d6c31877 | Spec check of the repair | medium | medium | 1 | 5 | 10 | 2.143 | 326 | 101.883 | 32.660 | 32.660 | 0 | 15.095 | 24.010 | 0:00:14 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 49 | 96 | 59.654 | 19.017 | 5.024.242 | 859.231 | 680.194 | 179.037 |
| medium | 25 | 50 | 12.666 | 3.874 | 630.208 | 139.250 | 139.250 | 0 |
| small | 17 | 34 | 5.227 | 504 | 313.267 | 88.225 | 88.225 | 0 |
| **Total** | 91 | 180 | 77.547 | 23.395 | 5.967.717 | 1.086.706 | 907.669 | 179.037 |

## Time

Spawn durations are in the `Duration` column above. From the timing log:

| Role | Builds | Full test runs | Focused test runs |
|---|---|---|---|
| skeptic | none | none | Analyzer 1 (316 s), Formatter 1 (2 s) |
| test implementer | 3 (166 s) | Architecture 1 (59 s) | Analyzer 9 (56 s), Formatter 10 (389 s) |
| cleaner | 1 (58 s) | none | Analyzer 1 (13 s), Formatter 2 (131 s) |
| validator | 1 (73 s) | one per project of the default run (1129 s; Analyzer 417 s, Tooling 373 s) | SelfHosting 1 (79 s) |

The log does not hold the lead's intake run or the runs in the scratch worktree.

## Decisions taken

Seven, none with a visible output in question. The one worth a look: the RH8205 cost test calls a protected Roslyn member through an `UnsafeAccessor`, so it no longer measures Roslyn's own cleanup.

## Suggestions

- The intake run showed 8 failures where the issue named 4, because the depth that fits a small stack varies between runs. An issue about a stack limit is better stated as "the class fails" than as a list of tests.
- The spec checker needs under a minute in a run without spec changes, and the validator about 14. Starting both at once saves less than it risks, since any finding under `tests/` discards the validator's run.
