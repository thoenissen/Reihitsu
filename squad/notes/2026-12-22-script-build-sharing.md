# script-build-sharing

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issues #2421, #2164 |
| Pull request | #2433 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None asked.

## Cost

No stops, two repair rounds, both from the auditor and none from the validator. The first audit had four findings: a README limit that named one of two collisions without `flock`, new tests that waited for the checkout's real build lock, a missing test for the argument split of `test.sh`, and doubled entry points in `FixtureRunner`. The second had one low finding, introduced by the first repair: a test fixture that copied the isolated git call of another.

Test implementer three times, implementer twice, and cleaner, spec checker, and auditor three times, all for the repair rounds. In the first round, the test implementer and the implementer repaired at the same time, the former in its own worktree; in both rounds, the spec checker and the auditor ran at the same time.

The most expensive spawn was the first test implementer: 26 minutes and a context growth of about 214 thousand tokens, for a stand-in `dotnet` that detects overlapping builds and trial patches that show the tests catch faulty locks.

`origin/main` moved after the audit, in files the pull request does not touch. It was merged after publishing, because the repository requires an up-to-date branch; the Release build and the architecture tests ran on the merged tree, and CI covers the rest.

## Usage

Session `7ff655d6-61ee-52b3-b370-4a35384cae55`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 17 | 39 | 76 | 25.057 | 2.715 | 6.428.513 | 175.720 | 0 | 175.720 | 70.302 | 143.113 | 0:07:49 |
| test-implementer | 1 | aaa5db7573fbc289b | Tests for issues #2421, #2164 | large | medium | 1 | 23 | 46 | 55.888 | 15.825 | 3.507.177 | 416.422 | 416.422 | 0 | 15.858 | 213.640 | 0:26:07 |
| implementer | 1 | a7b4323a7cbeda455 | Implement issues #2421, #2164 | large | medium | 1 | 17 | 34 | 34.323 | 10.214 | 2.022.192 | 182.879 | 182.879 | 0 | 15.937 | 173.845 | 0:14:03 |
| cleaner | 1 | ae48bbb9a388fd2c7 | Clean up #2421, #2164 changes | medium | low | 1 | 7 | 14 | 1.995 | 456 | 158.949 | 31.369 | 31.369 | 0 | 15.795 | 15.576 | 0:06:04 |
| spec-checker | 1 | a944407a0c4d0c144 | Spec check for #2421, #2164 | medium | medium | 1 | 9 | 18 | 10.481 | 6.461 | 528.977 | 107.454 | 107.454 | 0 | 15.255 | 92.201 | 0:01:08 |
| auditor | 1 | aedfd603731f072aa | Audit #2421, #2164 | large | high | 1 | 14 | 28 | 22.110 | 10.715 | 1.474.923 | 158.074 | 158.074 | 0 | 15.380 | 149.136 | 0:07:37 |
| test-implementer | 2 | a2aeb2343d82404b6 | Repair audit findings 2 and 3 | large | medium | 2 | 10 | 20 | 16.388 | 4.992 | 597.962 | 92.130 | 92.130 | 0 | 15.880 | 82.094 | 0:04:49 |
| implementer | 2 | a5c81068d3fb50042 | Repair audit findings 1 and 4 | large | medium | 1 | 9 | 18 | 5.477 | 304 | 384.752 | 65.256 | 65.256 | 0 | 15.858 | 55.242 | 0:03:18 |
| cleaner | 2 | a4cf1739800ac98a2 | Clean up repair round 1 | medium | low | 1 | 6 | 12 | 1.751 | 86 | 93.614 | 42.960 | 42.960 | 0 | 15.764 | 9.805 | 0:06:43 |
| auditor | 2 | a7f562ce88f29eb08 | Audit of repair round 1 | large | high | 2 | 8 | 16 | 11.935 | 4.912 | 536.411 | 113.573 | 113.573 | 0 | 15.441 | 103.515 | 0:01:43 |
| spec-checker | 2 | ae643119495f246d2 | Spec check of repair round 1 | medium | medium | 1 | 7 | 14 | 4.275 | 1.528 | 266.635 | 62.961 | 62.961 | 0 | 15.278 | 54.128 | 0:00:32 |
| test-implementer | 3 | a4821f7eec7b09019 | Repair audit finding 5 | large | medium | 1 | 7 | 14 | 7.685 | 1.042 | 215.457 | 44.504 | 44.504 | 0 | 15.757 | 34.591 | 0:03:38 |
| cleaner | 3 | ab8e0058621303b8f | Clean up repair round 2 | medium | low | 1 | 5 | 10 | 1.480 | 98 | 96.345 | 30.983 | 30.983 | 0 | 15.749 | 15.236 | 0:01:34 |
| spec-checker | 3 | a5db8c8af484af9d5 | Spec check of repair round 2 | medium | medium | 1 | 5 | 10 | 2.593 | 417 | 115.733 | 39.917 | 39.917 | 0 | 15.267 | 24.652 | 0:00:15 |
| auditor | 3 | aa7a2976be6afa4d1 | Audit of repair round 2 | large | high | 2 | 8 | 16 | 6.907 | 1.724 | 367.068 | 79.273 | 79.273 | 0 | 15.402 | 63.873 | 0:01:28 |
| issue-manager | 1 | a22398b2b9c771583 | File one follow-up issue | medium | medium | 1 | 8 | 16 | 4.572 | 1.273 | 222.650 | 39.702 | 39.702 | 0 | 15.174 | 29.911 | 0:00:34 |
| validator | 1 | a64f1502aeca8780a | Full validation of the run | small | low | 2 | 11 | 22 | 4.893 | 846 | 240.210 | 93.102 | 93.102 | 0 | 15.302 | 21.457 | 0:09:43 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 135 | 268 | 185.770 | 52.443 | 15.534.455 | 1.327.831 | 1.152.111 | 175.720 |
| medium | 47 | 94 | 27.147 | 10.319 | 1.482.903 | 355.346 | 355.346 | 0 |
| small | 11 | 22 | 4.893 | 846 | 240.210 | 93.102 | 93.102 | 0 |
| **Total** | 193 | 384 | 217.810 | 63.608 | 17.257.568 | 1.776.279 | 1.600.559 | 175.720 |

## Time

Spawn durations from the `Duration` column above. Timing log, as runs and seconds:

| Role | Builds | Focused test runs | Full test runs |
|---|---|---|---|
| test implementer | – | 17 Tooling, 543 s (trial runs with broken locks among them) | 5 Architecture, 404 s |
| implementer | 1, 43 s | 5 Tooling, 271 s; 1 SelfHosting, 86 s | 3 Architecture, 170 s |
| cleaner | 3, 149 s | 1 Tooling, 26 s | 2 Tooling, 588 s; 1 Architecture, 49 s |
| auditor | 1, 49 s | 3 Tooling, 119 s; 3 Cli, 77 s; 1 Core, 3 s | 6 Core, 237 s (parallel measurements, with the Cli runs) |
| validator | 1, 51 s | 1 SelfHosting (line-count rows), 80 s | the default set once, 1031 s |
| lead | 1, 51 s | – | – |

The first test implementer removed 34 lines its new tests had written into the log by mistake.

## Decisions taken

6. Ones the maintainer may want to see: #2164 got the `--config` option instead of the README sentence; where `flock` is missing, as on macOS, builds do not take turns; `squad/lead.md` still asks for separate worktrees for parallel roles, because a build can replace outputs another role's tests load.

## Suggestions

- The validator's prompt named the background time limit (2 hours) for the default run; it completed at the first try, in about 17 minutes, where an earlier run lost two attempts to the 30-minute default. The role file could name it.
- Running the spec checker and the auditor at the same time cost nothing in both repair rounds, since both only read and commit one handover. The playbook could allow it for repair rounds.
