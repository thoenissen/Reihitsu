# verifier-warning-wave-reuse

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issue #2355 |
| Pull request | #2373 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None: the run changed only the analyzer test harness, and no visible output was in question.

## Cost

No stops, no repair rounds, every role spawned once. The lane was claimed as tooling rather than tests (the diff is test paths only) so the harness change had an implementer and an audit. The run's wall clock went mostly into full analyzer test runs: the issue's "Done when" asked for the analyzer run's duration before and after, so the implementer ran the full analyzer project four times (interleaved base/change, about 25 minutes), on top of the validator's run. The implementer also lost six Release builds to IDE0061 after `scripts/format.sh` rewrote an expression-bodied local function, which the repository's `.editorconfig` rejects (filed as #2379).

## Usage


Session `2c1866b2-2754-558e-8e89-020c3390b669`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 8 | 30 | 58 | 11.838 | 1.922 | 3.515.583 | 107.504 | 0 | 107.504 | 66.423 | 76.444 | 0:05:17 |
| test-implementer | 1 | a5ede48588f05a541 | Test implementer for #2355 | large | medium | 1 | 25 | 50 | 20.543 | 6.750 | 1.530.679 | 90.841 | 90.841 | 0 | 15.630 | 75.213 | 0:12:07 |
| implementer | 1 | aa690daf12f1a0c4c | Implementer for #2355 | large | medium | 1 | 34 | 68 | 23.128 | 4.818 | 1.482.656 | 276.595 | 276.595 | 0 | 15.611 | 56.647 | 0:35:52 |
| cleaner | 1 | a5965e92dd88d4939 | Cleaner for #2355 | medium | low | 1 | 5 | 10 | 1.342 | 0 | 90.824 | 25.956 | 25.956 | 0 | 15.431 | 10.527 | 0:01:08 |
| spec-checker | 1 | aa7b945fa89b2a642 | Spec checker for #2355 | medium | medium | 1 | 5 | 10 | 2.042 | 92 | 95.071 | 28.684 | 28.684 | 0 | 14.941 | 13.745 | 0:00:28 |
| auditor | 1 | af25775d1d10c3b25 | Auditor for #2355 | large | high | 1 | 20 | 40 | 15.012 | 6.012 | 1.189.836 | 89.632 | 89.632 | 0 | 15.035 | 79.981 | 0:02:31 |
| validator | 1 | aa4dd74631c04438a | Validator for #2355 | small | low | 2 | 11 | 22 | 3.902 | 259 | 252.666 | 54.853 | 54.853 | 0 | 15.009 | 17.683 | 0:15:18 |
| issue-manager | 1 | aaaaf798228b80272 | Issue manager for #2355 | medium | medium | 1 | 6 | 12 | 2.720 | 20 | 125.852 | 24.773 | 24.773 | 0 | 14.872 | 15.285 | 0:00:19 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 109 | 216 | 70.521 | 19.502 | 7.718.754 | 564.572 | 457.068 | 107.504 |
| medium | 16 | 32 | 6.104 | 112 | 311.747 | 79.413 | 79.413 | 0 |
| small | 11 | 22 | 3.902 | 259 | 252.666 | 54.853 | 54.853 | 0 |
| **Total** | 136 | 270 | 80.527 | 19.873 | 8.283.167 | 698.838 | 591.334 | 107.504 |

## Time

Spawn durations (from `scripts/usage.sh`): test implementer 0:12:07, implementer 0:35:52, cleaner 0:01:08, spec checker 0:00:28, auditor 0:02:31, validator 0:15:18, issue manager 0:00:19; lead 0:05:17.

From the timing log:

| Role | Builds (count, sum) | Full test runs (project: count, sum) | Focused test runs (project: count, sum) |
|---|---|---|---|
| test implementer | 0 | ArchitectureTests: 1, 63 s | Analyzer: 14, 333 s (six of them failed before tests ran) |
| implementer | 11, 348 s (six failed on IDE0061) | Analyzer: 4, 1507 s (the before/after measurement); ArchitectureTests: 1, 53 s | Analyzer: 2, 48 s |
| cleaner | 1, 46 s | 0 | Analyzer: 1, 9 s |
| validator | 1, 43 s | Analyzer 372 s, Formatter 68 s, Core 6 s, Cli 65 s, ArchitectureTests 54 s, Tooling 123 s, Playground 8 s (1 each) | SelfHosting line-count rows: 1, 62 s |

## Decisions taken

Three: the tooling lane instead of tests; adjusting the `agent-filed` goal (no reuse across verifications, since each test runs its own verifier and a cross-verification cache would need a key over every compilation input; instead the source state is compiled only when a fixed state holds a warning-wave diagnostic, once for both fixed states); and filing the `.editorconfig` IDE0061 conflict as a tooling issue after the auditor showed the formatter side is specified.

## Suggestions

- An issue whose "Done when" asks for a measured duration of a full test project makes the implementer pay several full runs; the lane table could let the validator's single full run on the final tree serve as the "after" and require only one base run.
