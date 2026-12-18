# test-unused-usings

| | |
|---|---|
| Date | 2026-12-18 |
| Run | issue #2039 |
| Pull request | #2326 |

## Questions to the maintainer

None.

## Cost

No stops, no repair rounds; every role spawned once (implementer, cleaner, spec checker, auditor, validator, issue manager). The implementer and the validator dominate wall-clock time, both through the full analyzer test project (about 10.5 minutes each). The issue estimated about 180 unused directives; the base held 44, so the change was smaller than the issue expected.

## Usage

Session `31b059c3-17c5-516c-9ea8-f116bad2ac97`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 7 | 33 | 64 | 10.408 | 1.544 | 3.775.534 | 104.739 | 0 | 104.739 | 67.846 | 73.778 | 0:03:14 |
| implementer | 1 | a00bbf00bbe8d04c4 | Implement issue 2039 | large | medium | 1 | 35 | 70 | 14.903 | 3.203 | 1.286.268 | 145.536 | 145.536 | 0 | 14.662 | 41.314 | 0:27:12 |
| cleaner | 1 | aa4427ed4c4fb85e8 | Clean issue 2039 diff | medium | low | 1 | 4 | 8 | 1.113 | 0 | 55.047 | 20.960 | 20.960 | 0 | 14.468 | 6.494 | 0:01:16 |
| spec-checker | 1 | a0dfcd45ab1c2c941 | Spec check issue 2039 | medium | medium | 1 | 4 | 8 | 1.291 | 51 | 56.889 | 22.765 | 22.765 | 0 | 13.966 | 8.801 | 0:00:09 |
| auditor | 1 | a39d3acec6a96a0de | Audit issue 2039 | large | high | 1 | 24 | 48 | 19.348 | 9.541 | 1.529.293 | 93.235 | 93.235 | 0 | 14.092 | 84.527 | 0:03:15 |
| validator | 1 | af1e5fad592c8ba1e | Validate issue 2039 | small | low | 2 | 10 | 20 | 3.618 | 432 | 172.388 | 82.725 | 82.725 | 0 | 14.021 | 15.446 | 0:16:43 |
| issue-manager | 1 | a0dfdc5896739ee80 | File follow-up for 2039 | medium | medium | 1 | 7 | 14 | 2.300 | 71 | 141.793 | 21.847 | 21.847 | 0 | 13.977 | 13.254 | 0:00:22 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 92 | 182 | 44.659 | 14.288 | 6.591.095 | 343.510 | 238.771 | 104.739 |
| medium | 15 | 30 | 4.704 | 122 | 253.729 | 65.572 | 65.572 | 0 |
| small | 10 | 20 | 3.618 | 432 | 172.388 | 82.725 | 82.725 | 0 |
| **Total** | 117 | 232 | 52.981 | 14.842 | 7.017.212 | 491.807 | 387.068 | 104.739 |

## Time

Spawn durations (from `scripts/usage.sh`): lead 0:03:14, implementer 0:27:12, cleaner 0:01:16, spec checker 0:00:09, auditor 0:03:15, validator 0:16:43, issue manager 0:00:22.

From the timing log:

- Implementer: 7 builds (5 Debug, 2 Release; 4 failed as the build reported further unused directives and IDE0053 sites), 263 s; 2 full test runs (analyzer, architecture), 684 s.
- Cleaner: 1 Release build, 49 s (logged without a role: `SQUAD_ROLE` was not set).
- Validator: 1 Release build, 47 s; 7 full test runs (analyzer, formatter, core, cli, architecture, tooling, playground) and 1 focused self-hosting run, 987 s.

## Decisions taken

One: the test implementer was skipped in the tooling lane, because the changed tool is a build setting without a test project and the build itself is the check.

## Suggestions

- The cleaner's role prompt or role file could remind it to set `SQUAD_ROLE` on its build; its one build was logged without a role.
