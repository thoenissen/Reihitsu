# fixture-runner-robustness

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issues #2293, #2315 |
| Pull request | #2368 |

## Questions to the maintainer

None. No output question and no escalation arose: the run changes only repository tooling.

## Cost

No stops and no repair rounds. The auditor passed with one comment-only finding, fixed by a second cleaner spawn and proven text-only, so no second audit ran. The expensive spawns were the test implementer (about 16 minutes), which had to find the stack limit under which #2315 reproduces — the lead's intake check at the default `ulimit -s` 8192 did not reproduce it — and the auditor, which re-ran the deep-nesting tests on a cold cache in a fresh worktree. The new deep-nesting tests run the script in child processes and add about 1.5 to 2 minutes to the tooling test project.

## Usage

Session `797c956d-f342-536c-aa6c-41a4e2f89529`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 9 | 37 | 72 | 17.209 | 3.801 | 4.453.627 | 113.184 | 0 | 113.184 | 66.434 | 82.037 | 0:08:03 |
| test-implementer | 1 | ae5c161404761d617 | Test implementer: tooling run | large | medium | 1 | 39 | 78 | 45.089 | 16.387 | 3.303.015 | 190.375 | 190.375 | 0 | 15.695 | 120.373 | 0:16:27 |
| implementer | 1 | a33444332dcbf671d | Implementer: tooling run | large | medium | 1 | 21 | 42 | 20.133 | 8.302 | 1.348.413 | 84.968 | 84.968 | 0 | 15.559 | 75.254 | 0:08:33 |
| cleaner | 1 | a05d7296f11952a5f | Cleaner: tooling run | medium | low | 1 | 7 | 14 | 1.794 | 49 | 124.314 | 24.095 | 24.095 | 0 | 15.479 | 8.618 | 0:02:44 |
| spec-checker | 1 | abaa0c7d0b31d17f7 | Spec checker: tooling run | medium | medium | 1 | 5 | 10 | 2.038 | 95 | 96.842 | 34.471 | 34.471 | 0 | 15.006 | 19.467 | 0:00:27 |
| auditor | 1 | a5d003e52ac0042b9 | Auditor: tooling run | large | high | 1 | 36 | 72 | 32.222 | 18.832 | 3.198.019 | 139.182 | 139.182 | 0 | 15.091 | 124.093 | 0:08:30 |
| cleaner | 2 | ab96ba63efea1b975 | Cleaner: audit comment fix | medium | low | 1 | 6 | 12 | 1.720 | 0 | 93.293 | 21.051 | 21.051 | 0 | 15.627 | 5.426 | 0:00:11 |
| validator | 1 | ae8664ff2bfcc286c | Validator: tooling run | small | low | 2 | 11 | 22 | 4.008 | 247 | 269.885 | 67.959 | 67.959 | 0 | 15.036 | 20.866 | 0:11:59 |
| issue-manager | 1 | a46e8c85fa408fb23 | Issue manager: follow-ups | medium | medium | 1 | 6 | 12 | 2.896 | 236 | 126.807 | 33.732 | 33.732 | 0 | 14.903 | 18.831 | 0:00:19 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 133 | 264 | 114.653 | 47.322 | 12.303.074 | 527.709 | 414.525 | 113.184 |
| medium | 24 | 48 | 8.448 | 380 | 441.256 | 113.349 | 113.349 | 0 |
| small | 11 | 22 | 4.008 | 247 | 269.885 | 67.959 | 67.959 | 0 |
| **Total** | 168 | 334 | 127.109 | 47.949 | 13.014.215 | 709.017 | 595.833 | 113.184 |

## Time

Spawn durations (from `scripts/usage.sh`): test implementer 0:16:27, implementer 0:08:33, cleaner 0:02:44 and 0:00:11, spec checker 0:00:27, auditor 0:08:30, validator 0:11:59, issue manager 0:00:19; lead 0:08:03.

From the timing log:

- Test implementer: 3 focused runs of `Reihitsu.Tooling.Test` (77 s), 1 full run of `Reihitsu.ArchitectureTests` (92 s); no build.
- Implementer: 2 focused runs (115 s) and 1 full run (120 s) of `Reihitsu.Tooling.Test` in Debug, 1 full run of `Reihitsu.ArchitectureTests` (83 s).
- Cleaner: 1 build (47 s), 1 focused run of `Reihitsu.Tooling.Test` (97 s).
- Lead: 1 build (44 s).
- Auditor: 1 focused run of `Reihitsu.Tooling.Test` (109 s), in a cold worktree.
- Validator: 1 build (46 s); full runs of Analyzer (338 s), Formatter (68 s), Core (7 s), Cli (65 s), ArchitectureTests (49 s), Tooling (105 s), Playground (8 s); 1 focused SelfHosting line-count run (61 s). Test runs 701 s in total.

## Decisions taken

Seven. The two a reviewer may want to see: #2293's per-diagnostic status line was dropped (the runner applies the first offered fix in source order, which meets the issue's purpose), and #2315 was accepted as reproduced although it shows only under a reduced process stack.

## Suggestions

- The intake check for a stack-overflow report ran only at the default `ulimit -s`; a crash that depends on the stack limit then looks "not reproduced". Evidence: #2315 reproduced at `ulimit -s` 1024 and 2048, not at 8192. An intake hint to retry such a report under a smaller `ulimit -s` would have saved the test implementer the search.
