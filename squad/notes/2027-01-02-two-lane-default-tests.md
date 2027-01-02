# two-lane-default-tests

| | |
|---|---|
| Date | 2027-01-02 |
| Run | issue #2593 |
| Pull request | #2600 |

## Questions to the maintainer

_None._ The run changed a repository script, process documents, and tests, so no visible output was in question.

Standing offer: `not accepted` (no batch was sent)

## Cost

No stops. Tooling lane: test implementer, implementer, cleaner, spec checker, auditor, validator.

Two repair rounds, both from the auditor, none from the validator. Round 1: the default run hung forever when its standard output was closed early, because a lane's shell died while it held the print turn; `SIGHUP` and the exit codes had no test; one assertion was loosened without need. Round 2: the exit code 141, which round 1 introduced, was asserted only as "not 0".

Spawned more than once: test implementer 4 (the second for the interrupt and timing tests the lead decided on after the first handover, one per repair round), implementer 2, cleaner 3, spec checker 3, auditor 3. The run got expensive in the first test implementer, whose context grew past the limit for a continuation, and in the implementer's default run for the measurements.

The default run took 843 s in the implementer's measurement and 838 s in the validator's run, both with `--no-build`. The validator took 17:10 min in total: build 66 s, default run 838 s, analyzer rows 100 s. That is below the issue's baseline of 27 min and about 1 min above its expected 16 min. No serial run was made for comparison.

## Usage

Session `727af15c-e877-5691-a086-4703924e76e5`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 17 | 45 | 88 | 31.531 | 4.442 | 7.538.235 | 185.244 | 0 | 185.244 | 58.564 | 167.706 | 0:08:45 |
| test-implementer | 1 | a76e699e8466d737e | Write tests for #2593 | large | medium | 1 | 11 | 22 | 39.071 | 11.836 | 935.207 | 328.687 | 328.687 | 0 | 14.819 | 160.736 | 0:16:49 |
| test-implementer | 2 | ae29189e59a80e192 | Add interrupt and timing tests | large | medium | 1 | 8 | 16 | 23.151 | 7.754 | 501.559 | 113.289 | 113.289 | 0 | 14.857 | 104.921 | 0:09:25 |
| implementer | 1 | a4b51c6e7d087d151 | Implement #2593 | large | medium | 1 | 21 | 42 | 32.983 | 13.305 | 1.893.799 | 494.522 | 494.522 | 0 | 14.974 | 137.751 | 0:39:49 |
| cleaner | 1 | aadbf3b9a609913f6 | Clean the #2593 diff | medium | low | 1 | 6 | 12 | 1.939 | 123 | 144.414 | 36.077 | 36.077 | 0 | 14.653 | 21.426 | 0:02:11 |
| spec-checker | 1 | a698716302351a470 | Spec check #2593 | medium | medium | 1 | 8 | 16 | 11.012 | 6.831 | 398.631 | 102.159 | 102.159 | 0 | 14.229 | 87.932 | 0:03:55 |
| auditor | 1 | ac8d8ecc0ce32ab52 | Audit #2593 | large | high | 1 | 13 | 26 | 30.460 | 15.217 | 1.496.925 | 187.659 | 187.659 | 0 | 14.368 | 173.293 | 0:08:41 |
| test-implementer | 3 | aab02246a72715ce5 | Repair round 1 tests | large | medium | 1 | 10 | 20 | 30.257 | 9.146 | 701.896 | 111.019 | 111.019 | 0 | 14.917 | 101.946 | 0:09:29 |
| implementer | 2 | ad8959c72a10c71e6 | Repair round 1 script fix | large | medium | 1 | 8 | 16 | 16.221 | 7.497 | 407.001 | 81.824 | 81.824 | 0 | 14.856 | 72.812 | 0:07:06 |
| cleaner | 2 | aacd0b93c6480d5e2 | Clean repair round 1 | medium | low | 1 | 6 | 12 | 2.662 | 476 | 131.572 | 34.288 | 34.288 | 0 | 14.750 | 19.540 | 0:03:50 |
| spec-checker | 2 | ab0e21b0153ea96fb | Spec check repair round 1 | medium | medium | 1 | 6 | 12 | 7.580 | 4.211 | 263.384 | 89.776 | 89.776 | 0 | 14.294 | 75.484 | 0:03:09 |
| auditor | 2 | a2ce7fdb57b495069 | Audit repair round 1 | large | high | 1 | 9 | 18 | 16.416 | 7.863 | 505.472 | 92.073 | 92.073 | 0 | 14.442 | 77.633 | 0:03:49 |
| test-implementer | 4 | ab884ba904ad87d1e | Repair round 2 assertion | large | medium | 1 | 6 | 12 | 3.826 | 188 | 178.733 | 45.981 | 45.981 | 0 | 14.808 | 37.017 | 0:04:03 |
| cleaner | 3 | a31893bd6bee7cbec | Clean repair round 2 | medium | low | 1 | 6 | 12 | 2.398 | 116 | 129.622 | 32.896 | 32.896 | 0 | 14.763 | 18.135 | 0:03:41 |
| spec-checker | 3 | a3b948bc453e00b2b | Spec check repair round 2 | medium | medium | 1 | 5 | 10 | 2.485 | 672 | 97.747 | 31.522 | 31.522 | 0 | 14.353 | 17.171 | 0:00:14 |
| auditor | 3 | a30af1b3cc8360998 | Audit repair round 2 | large | high | 2 | 5 | 10 | 5.202 | 1.067 | 152.638 | 70.479 | 70.479 | 0 | 14.419 | 56.062 | 0:00:28 |
| validator | 1 | a3bb0dfb4e18caf60 | Validate #2593 | small | low | 1 | 11 | 22 | 5.001 | 798 | 282.238 | 77.240 | 77.240 | 0 | 14.208 | 28.587 | 0:17:10 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 136 | 270 | 229.118 | 78.315 | 14.311.465 | 1.710.777 | 1.525.533 | 185.244 |
| medium | 37 | 74 | 28.076 | 12.429 | 1.165.370 | 326.718 | 326.718 | 0 |
| small | 11 | 22 | 5.001 | 798 | 282.238 | 77.240 | 77.240 | 0 |
| **Total** | 184 | 366 | 262.195 | 91.542 | 15.759.073 | 2.114.735 | 1.929.491 | 185.244 |

## Time

Spawn durations: test implementer 1 0:16:49, 2 0:09:25, 3 0:09:29, 4 0:04:03; implementer 1 0:39:49, 2 0:07:06; cleaner 1 0:02:11, 2 0:03:50, 3 0:03:41; spec checker 1 0:03:55, 2 0:03:09, 3 0:00:14; auditor 1 0:08:41, 2 0:03:49, 3 0:00:28; validator 0:17:10.

From the timing log; a default run counts as one full run of each of its projects, whose seconds overlap because of the two lanes:

| Role | Project | Full runs (or builds) | Focused runs | Seconds |
|---|---|---|---|---|
| test-implementer | `Reihitsu.Tooling.Test` | 0 | 13 | 880 |
| test-implementer | `Reihitsu.ArchitectureTests` | 4 | 0 | 558 |
| implementer | `Reihitsu.Tooling.Test` | 1 | 6 | 974 |
| implementer | `Reihitsu.sln` | 1 | 0 | 71 |
| implementer | `Reihitsu.Formatter.Test` | 1 | 1 | 167 |
| implementer | `Reihitsu.Analyzer.Test` | 1 | 1 | 690 |
| implementer | `Reihitsu.Core.Test` | 1 | 1 | 15 |
| implementer | `Reihitsu.Cli.Test` | 1 | 1 | 77 |
| implementer | `Reihitsu.ArchitectureTests` | 3 | 1 | 392 |
| implementer | `Reihitsu.Playground.Test` | 1 | 1 | 18 |
| implementer | `Reihitsu.SelfHosting.Test` | 0 | 4 | 311 |
| cleaner | `Reihitsu.sln` | 3 | 0 | 218 |
| cleaner | `Reihitsu.Tooling.Test` | 0 | 3 | 162 |
| cleaner | `Reihitsu.ArchitectureTests` | 2 | 1 | 134 |
| spec-checker | `Reihitsu.ArchitectureTests` | 2 | 0 | 283 |
| lead | `Reihitsu.sln` | 1 | 0 | 77 |
| auditor | `Reihitsu.SelfHosting.Test` | 0 | 1 | 103 |
| auditor | `Reihitsu.Tooling.Test` | 0 | 2 | 75 |
| validator | `Reihitsu.sln` | 1 | 0 | 66 |
| validator | `Reihitsu.Tooling.Test` | 1 | 0 | 488 |
| validator | `Reihitsu.Formatter.Test` | 1 | 0 | 161 |
| validator | `Reihitsu.Analyzer.Test` | 1 | 0 | 665 |
| validator | `Reihitsu.Core.Test` | 1 | 0 | 17 |
| validator | `Reihitsu.Cli.Test` | 1 | 0 | 91 |
| validator | `Reihitsu.ArchitectureTests` | 1 | 0 | 66 |
| validator | `Reihitsu.Playground.Test` | 1 | 0 | 15 |
| validator | `Reihitsu.SelfHosting.Test` | 0 | 1 | 100 |

## Decisions taken

18. The maintainer may want to see: a closed standard output ends the default run with exit code 141, as the serial script did; the analyzer rows include `BuildConfigurationTests` and `RuleSeverityTests`; the spec checker and the auditor ran at the same time in the second repair round.

## Suggestions

- A change to a script's process handling has no failure class: closed output, a stopped terminal job, signals, and exit codes were found one by one, by the test implementer, the implementer, and the auditor. An entry in `squad/failure-classes.md` with these members would let the first test matrix cover them.
- A repair that adds a stated value, such as an exit code, needs a test of exactly that value in the same round; "not 0" cost this run a second round.
