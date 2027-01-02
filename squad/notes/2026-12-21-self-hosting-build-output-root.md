# self-hosting-build-output-root

| | |
|---|---|
| Date | 2026-12-21 |
| Run | issue #2399 |
| Pull request | #2400 |

## Questions to the maintainer

None. The run stayed in the tests lane and touched no visible surface.

## Cost

No stops, no repair rounds, and every role spawned once. Skipped: the spec author, because the run added no spec; the implementer and the auditor, because the tests lane has neither. The defect was in a shared test helper, so the test implementer made that change besides the tests, and no auditor reviewed it.

The longest spawns by wall clock were the validator (about 27 minutes) and the skeptic (about 26). The validator's first default run was stopped at a background time limit during the Tooling project and had to be repeated in full, which cost about 11 minutes. The skeptic ran the default set once from a checkout below `bin` to show that the other test projects are not affected.

## Usage

Session `c1fe7280-531d-5831-a688-fdfe86b64ac5`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 6 | 17 | 32 | 8.320 | 547 | 2.131.058 | 127.312 | 0 | 127.312 | 69.226 | 94.552 | 0:01:44 |
| skeptic | 1 | a8ad5a01ed7c77ae1 | Skeptic premise check | large | high | 1 | 17 | 34 | 21.342 | 6.268 | 1.232.587 | 348.680 | 348.680 | 0 | 15.059 | 124.905 | 0:25:41 |
| test-implementer | 1 | a151812f1af4af9a6 | Tests and test-helper change | large | medium | 1 | 12 | 24 | 16.800 | 3.091 | 708.743 | 181.649 | 181.649 | 0 | 15.669 | 85.816 | 0:16:08 |
| cleaner | 1 | ae1467625031920f8 | Format and warning-free build | medium | low | 1 | 5 | 10 | 1.746 | 122 | 84.485 | 25.007 | 25.007 | 0 | 15.377 | 9.632 | 0:02:28 |
| spec-checker | 1 | af9ced4ee003df9d7 | Spec and documentation check | medium | medium | 1 | 5 | 10 | 3.087 | 991 | 131.801 | 54.078 | 54.078 | 0 | 14.986 | 39.094 | 0:00:35 |
| validator | 1 | a778563d9b090aa47 | Build and default test run | small | low | 1 | 14 | 28 | 5.305 | 922 | 256.876 | 97.876 | 97.876 | 0 | 14.924 | 19.237 | 0:27:25 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 46 | 90 | 46.462 | 9.906 | 4.072.388 | 657.641 | 530.329 | 127.312 |
| medium | 10 | 20 | 4.833 | 1.113 | 216.286 | 79.085 | 79.085 | 0 |
| small | 14 | 28 | 5.305 | 922 | 256.876 | 97.876 | 97.876 | 0 |
| **Total** | 70 | 138 | 56.600 | 11.941 | 4.545.550 | 834.602 | 707.290 | 127.312 |

## Time

Spawn durations are in the `Duration` column above. From the timing log:

| Role | Builds (count, seconds) | Full test runs (project: count) | Focused test runs (project: count) | Test seconds |
|---|---|---|---|---|
| skeptic | 2, 46 | SelfHosting: 1, Analyzer: 1, Formatter: 1, Core: 1, Cli: 1, ArchitectureTests: 1, Tooling: 1, Playground: 1 | SelfHosting: 12 | 1363 |
| test-implementer | 4, 205 | SelfHosting: 3, ArchitectureTests: 1 | SelfHosting: 14 | 613 |
| cleaner | 1, 49 | — | SelfHosting: 2 | 80 |
| validator | 1, 46 | Analyzer: 2, Formatter: 2, Core: 2, Cli: 2, ArchitectureTests: 2, Tooling: 1, Playground: 1 | SelfHosting: 1 | 1549 |

The validator's full runs include the default run that was stopped: its five finished projects count twice. The three full SelfHosting runs of the test implementer without results are test listings, as are two of the skeptic's focused ones.

## Decisions taken

Five, none of which the maintainer needs to see beyond the pull request: the issue's "excludes nothing" was narrowed to directories above the repository root; the check stays in `RepositoryRoot` instead of an owner shared across test projects; it takes the root and the file; the `.git` check with the same defect was taken in; the other copies the deferred register names stay there.

## Suggestions

- The validator should start the default run in the background with a time limit of at least 30 minutes: the run takes about 15 minutes here, and a limit below that discards every finished project. Evidence: this run's repeated default run.
