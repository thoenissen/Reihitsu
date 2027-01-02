# compile-fixture-stack

| | |
|---|---|
| Date | 2026-12-21 |
| Run | issue #2372 |
| Pull request | #2388 |

## Questions to the maintainer

None. The tooling lane touched no visible surface, and no escalation arose.

## Cost

No stops, no repair rounds, every role spawned once. Lane: tooling; spec author and skeptic skipped by the lane. The validator's default run was the bulk of the wall-clock time (about 12 minutes, the Analyzer tests alone 341 s); the auditor was the most expensive spawn in tokens.

## Usage

Session `a47a488c-7c8f-5215-8248-9a33b0d175e6`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 6 | 33 | 68 | 12.400 | 1.276 | 3.687.151 | 109.820 | 0 | 109.820 | 63.136 | 78.512 | 0:11:53 |
| test-implementer | 1 | a24fb9a00ddc19e4a | Test implementer for #2372 | large | medium | 1 | 18 | 36 | 10.298 | 1.449 | 664.213 | 46.778 | 46.778 | 0 | 15.496 | 38.189 | 0:04:21 |
| implementer | 1 | a82b54b8fbdc4d3a8 | Implementer for #2372 | large | medium | 1 | 11 | 22 | 5.254 | 261 | 268.428 | 25.157 | 25.157 | 0 | 15.534 | 16.527 | 0:02:55 |
| cleaner | 1 | a96bd730a19de7b8b | Cleaner for #2372 | medium | low | 1 | 4 | 8 | 1.206 | 0 | 59.429 | 22.831 | 22.831 | 0 | 15.453 | 7.380 | 0:01:37 |
| spec-checker | 1 | ad53165aef2ec0a3d | Spec checker for #2372 | medium | medium | 1 | 5 | 10 | 1.791 | 133 | 91.565 | 28.026 | 28.026 | 0 | 14.987 | 13.041 | 0:01:00 |
| auditor | 1 | a11e35afd099d2042 | Auditor for #2372 | large | high | 1 | 21 | 42 | 15.183 | 6.133 | 1.309.835 | 84.971 | 84.971 | 0 | 15.064 | 75.291 | 0:02:38 |
| validator | 1 | a7a7dc7cb707ddb35 | Validator for #2372 | small | low | 2 | 12 | 24 | 4.642 | 517 | 232.488 | 43.983 | 43.983 | 0 | 14.958 | 12.500 | 0:11:59 |
| issue-manager | 1 | af21c8f1da67e43fb | Issue manager for #2372 | medium | medium | 1 | 6 | 12 | 2.544 | 0 | 129.605 | 25.726 | 25.726 | 0 | 14.885 | 16.225 | 0:00:22 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 83 | 168 | 43.135 | 9.119 | 5.929.627 | 266.726 | 156.906 | 109.820 |
| medium | 15 | 30 | 5.541 | 133 | 280.599 | 76.583 | 76.583 | 0 |
| small | 12 | 24 | 4.642 | 517 | 232.488 | 43.983 | 43.983 | 0 |
| **Total** | 110 | 222 | 53.318 | 9.769 | 6.442.714 | 387.292 | 277.472 | 109.820 |

## Time

Spawn durations (from `scripts/usage.sh`): test implementer 0:04:21, implementer 0:02:55, cleaner 0:01:37, spec checker 0:01:00, auditor 0:02:38, validator 0:11:59, issue manager 0:00:22; lead 0:11:39.

From the timing log:

| Role | Builds | Build time | Full test runs | Focused test runs | Test time |
|---|---|---|---|---|---|
| test-implementer | 0 | 0 s | 1 (Architecture) | 1 (Tooling) | 107 s |
| implementer | 0 | 0 s | 1 (Architecture) | 2 (Tooling) | 130 s |
| cleaner | 1 | 43 s | 0 | 1 (Tooling) | 29 s |
| spec-checker | 0 | 0 s | 0 | 1 (Architecture) | 47 s |
| lead | 1 | 40 s | 0 | 0 | 0 s |
| validator | 1 | 39 s | 7 (Analyzer, Formatter, Core, Cli, Architecture, Tooling, Playground) | 1 (SelfHosting line-count rows) | 701 s |

The auditor ran no build or test through the scripts.

## Decisions taken

Two: the implementer writes the `scripts/README.md` sentence in a lane without a spec author, and the 64 MB stack setting stays one copy per shim rather than a shared props file. The second the maintainer may want to see: the follow-up #2389 (the same hazard in `scripts/trace.sh`) would add a third copy and raises the shared-props question again.

## Suggestions

- The implementer used `git stash` in the shared tree to watch the tests fail before its change, which `squad/README.md` forbids; nothing was lost because no other role ran. Its role file's step 1 ("see them fail") could name the allowed way — run the tests before editing, or a worktree.
