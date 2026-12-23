# test-sdk-warning

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issue #2356 |
| Pull request | #2369 |

## Questions to the maintainer

_None._ The run asked no output question and raised no escalation.

## Cost

No stops, no repair rounds; every role was spawned once. Tooling lane: spec author and skeptic skipped by the lane, cleaner skipped because the diff changed no C# and no build file. The most expensive parts were the auditor (large tier, high effort) and the implementer, which decompiled the SDK to find the cause; the validator's default run dominated the wall-clock time.

## Usage

Session `48d0ec64-7ba7-5bc1-9f5e-a25bd27b9238`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 3 | 33 | 69 | 12.265 | 1.886 | 3.761.625 | 111.886 | 0 | 111.886 | 66.420 | 79.844 | 0:12:07 |
| test-implementer | 1 | ae7b56fdf4504c0a8 | Test implementer for #2356 | large | medium | 1 | 16 | 32 | 9.283 | 2.789 | 500.129 | 39.664 | 39.664 | 0 | 15.513 | 29.996 | 0:01:35 |
| implementer | 1 | aff209b320e5b192b | Implementer for #2356 | large | medium | 1 | 30 | 60 | 16.312 | 3.688 | 1.279.445 | 59.890 | 59.890 | 0 | 15.503 | 51.291 | 0:04:33 |
| spec-checker | 1 | a3984febb0c1e0d18 | Spec checker for #2356 | medium | medium | 1 | 5 | 10 | 1.927 | 101 | 101.467 | 22.624 | 22.624 | 0 | 14.987 | 14.083 | 0:00:26 |
| auditor | 1 | aa1b106252aad4dc6 | Auditor for #2356 | large | high | 1 | 16 | 32 | 13.188 | 6.448 | 877.018 | 82.091 | 82.091 | 0 | 15.022 | 72.453 | 0:02:01 |
| validator | 1 | a70e6566b39beb0c3 | Validator for #2356 | small | low | 1 | 6 | 12 | 3.804 | 929 | 95.734 | 46.026 | 46.026 | 0 | 15.008 | 12.252 | 0:10:18 |
| issue-manager | 1 | a39020390d6276db4 | Issue manager for #2356 | medium | medium | 1 | 6 | 12 | 2.530 | 26 | 129.377 | 33.083 | 33.083 | 0 | 14.890 | 18.195 | 0:00:19 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 95 | 193 | 51.048 | 14.811 | 6.418.217 | 293.531 | 181.645 | 111.886 |
| medium | 11 | 22 | 4.457 | 127 | 230.844 | 55.707 | 55.707 | 0 |
| small | 6 | 12 | 3.804 | 929 | 95.734 | 46.026 | 46.026 | 0 |
| **Total** | 112 | 227 | 59.309 | 15.867 | 6.744.795 | 395.264 | 283.378 | 111.886 |

## Time

Spawn durations (from `Duration` above): test implementer 0:01:35, implementer 0:04:33, spec checker 0:00:26, auditor 0:02:01, validator 0:10:18, issue manager 0:00:19.

From the timing log:

| Role | Full test runs | Focused test runs | Builds | Test time | Build time |
|---|---|---|---|---|---|
| lead | 1 (Core, intake check) | 0 | 1 | 25 s | 46 s |
| test implementer | 0 | 1 (Core) | 0 | 11 s | – |
| implementer | 1 (Architecture) | 3 (Core ×2, Tooling) | 0 | 115 s | – |
| auditor | 0 | 1 (Core) | 0 | 2 s | – |
| validator | 7 (default run: Analyzer, Formatter, Core, Cli, Architecture, Tooling, Playground) | 0 | 1 | 559 s | 44 s |

## Decisions taken

Three: no new test (a nested `dotnet test` would only repeat the default run); the issue's proposed package bump dropped because 18.13.0 still printed the warning and the SDK, not the package, decides it; cleaner skipped. The second is the one a reviewer might want to see; the PR states it.

## Suggestions

_None._
