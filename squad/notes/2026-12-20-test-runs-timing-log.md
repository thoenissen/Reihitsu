# test-runs-timing-log

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issues #2341, #2345 |
| Pull request | #2350 |

## Questions to the maintainer

None. Both issues are `agent-filed` and tooling-only; every open choice was internal.

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

## Cost

- No stops for the maintainer.
- Three repair rounds (auditor findings 1–3; spec-checker finding on the validator's "when you run" condition; auditor findings 6–7) and two architecture-finding changes (auditor findings 4 and 5, both repeating finding 1's class). Every round was Markdown in `squad/` and `scripts/README.md`; the `test.sh` change and its tests passed the first audit unchanged.
- Where it got expensive: the validator's new build-free shortcut (#2341 item 2). Its first form trusted `verify-text-only.sh`; three audits each found a file the proof passes but the build or a test reads (rule pages and the package README read by self-hosting tests; a comment-only `.cs` edit in a project the architecture run does not build; a packed `README.MD` under `src/`). It was settled by deciding by paths alone: build-free only when every changed path is Markdown outside `src/` and `tests/`. Then the check's command was made portable and fail-closed. Five auditor spawns, six implementer spawns, six spec-checker spawns.
- `origin/main` moved three times during the run (#2348, #2352, #2349), all squad Markdown; each merge was clean and the next audit covered it.
- No repair round was caused by a validator failure.
- Lead slips: two spawn prompts carried a short SHA missing its first hex digit, and one auditor prompt named a head SHA before it existed (corrected by message before the audit concluded).

## Usage

Session `ceff12dc-c3c5-5c10-ab93-49ffa158ee95`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 21 | 106 | 207 | 41.523 | 4.535 | 17.231.063 | 220.490 | 0 | 220.490 | 68.220 | 155.529 | 0:13:58 |
| test-implementer | 1 | a33c3c4d76167c6b9 | Test implementer for 2341, 2345 | large | medium | 1 | 21 | 42 | 17.644 | 4.131 | 1.045.784 | 66.321 | 66.321 | 0 | 15.394 | 56.772 | 0:05:25 |
| implementer | 1 | a50522ac62db7f1cb | Implementer for 2341, 2345 | large | medium | 1 | 25 | 50 | 15.112 | 3.091 | 1.193.054 | 62.500 | 62.500 | 0 | 15.363 | 54.041 | 0:04:39 |
| cleaner | 1 | a44d6a04dfb891302 | Cleaner for 2341, 2345 | medium | low | 1 | 5 | 10 | 1.201 | 0 | 70.849 | 19.414 | 19.414 | 0 | 15.330 | 4.086 | 0:01:25 |
| spec-checker | 1 | abc6dbaed1887b33a | Spec checker for 2341, 2345 | medium | medium | 1 | 7 | 14 | 2.566 | 338 | 172.759 | 31.684 | 31.684 | 0 | 14.861 | 23.269 | 0:00:47 |
| auditor | 1 | a7fa94fe45a5a9c3b | Auditor for 2341, 2345 | large | high | 1 | 34 | 68 | 28.708 | 15.773 | 2.812.611 | 117.149 | 117.149 | 0 | 14.849 | 108.743 | 0:04:41 |
| implementer | 2 | a4393fce1ed2326f3 | Repair round 1 implementer | large | medium | 1 | 15 | 30 | 9.999 | 2.387 | 585.957 | 51.540 | 51.540 | 0 | 15.377 | 43.067 | 0:05:12 |
| spec-checker | 2 | a3afd2b0b863fed29 | Spec checker repair round 1 | medium | medium | 1 | 6 | 12 | 2.207 | 71 | 148.321 | 38.491 | 38.491 | 0 | 14.877 | 23.616 | 0:02:15 |
| auditor | 2 | a681e56e2d2a26882 | Auditor on repair round 1 | large | high | 1 | 41 | 82 | 30.393 | 16.601 | 2.840.223 | 111.861 | 111.861 | 0 | 14.942 | 96.921 | 0:04:47 |
| implementer | 3 | a2ab06533fd98f20a | Implementer for architecture decision | large | medium | 1 | 13 | 26 | 8.768 | 2.905 | 520.294 | 52.761 | 52.761 | 0 | 15.388 | 44.277 | 0:03:11 |
| spec-checker | 3 | a1045d46f956242ac | Spec checker after decision 6 | medium | medium | 1 | 6 | 12 | 2.386 | 136 | 136.960 | 28.272 | 28.272 | 0 | 14.920 | 18.736 | 0:00:16 |
| auditor | 3 | a3da36637e8e34ccb | Auditor on decision 6 change | large | high | 1 | 25 | 50 | 23.034 | 11.537 | 1.348.886 | 87.209 | 87.209 | 0 | 15.028 | 72.183 | 0:05:33 |
| implementer | 4 | a06771cb8745bb4a6 | Implementer for decision 7 | large | medium | 1 | 12 | 24 | 12.013 | 3.895 | 460.866 | 50.539 | 50.539 | 0 | 15.386 | 42.057 | 0:03:33 |
| spec-checker | 4 | ac356e1ab5c07fb31 | Spec checker after decision 7 | medium | medium | 1 | 6 | 12 | 3.444 | 678 | 134.699 | 39.907 | 39.907 | 0 | 14.939 | 24.970 | 0:00:25 |
| implementer | 5 | a9b5a21b2b8387602 | Repair round 2 implementer | large | medium | 1 | 10 | 20 | 5.708 | 1.714 | 276.766 | 31.946 | 31.946 | 0 | 15.360 | 23.490 | 0:02:43 |
| spec-checker | 5 | ab7757d955a4bf167 | Spec checker after repair 2 | medium | medium | 1 | 6 | 12 | 2.851 | 468 | 123.334 | 26.607 | 26.607 | 0 | 14.918 | 18.135 | 0:02:12 |
| auditor | 4 | a27a321b38e907b52 | Auditor on decisions 7–9 | large | high | 1 | 30 | 60 | 38.654 | 24.950 | 2.552.808 | 138.054 | 138.054 | 0 | 15.147 | 122.909 | 0:06:16 |
| implementer | 6 | a700fd688ac58add8 | Repair round 3 implementer | large | medium | 1 | 15 | 30 | 11.535 | 3.351 | 588.390 | 46.596 | 46.596 | 0 | 15.429 | 38.071 | 0:03:45 |
| spec-checker | 6 | a0e5151a2ca4d888c | Spec checker after repair 3 | medium | medium | 1 | 7 | 14 | 2.717 | 183 | 139.367 | 28.805 | 28.805 | 0 | 14.971 | 13.836 | 0:02:08 |
| auditor | 5 | aead0329a53680a4d | Auditor on repair round 3 | large | high | 1 | 28 | 58 | 20.222 | 8.060 | 1.686.298 | 99.609 | 99.609 | 0 | 15.117 | 84.494 | 0:03:24 |
| validator | 1 | abed70ea60ece3d02 | Validator on final tree | small | low | 1 | 11 | 22 | 4.214 | 353 | 224.257 | 64.698 | 64.698 | 0 | 14.794 | 16.000 | 0:20:04 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 375 | 747 | 263.313 | 102.930 | 33.143.000 | 1.136.575 | 916.085 | 220.490 |
| medium | 43 | 86 | 17.372 | 1.874 | 926.289 | 213.180 | 213.180 | 0 |
| small | 11 | 22 | 4.214 | 353 | 224.257 | 64.698 | 64.698 | 0 |
| **Total** | 429 | 855 | 284.899 | 105.157 | 34.293.546 | 1.414.453 | 1.193.963 | 220.490 |

## Time

Spawn durations are in the `Duration` column above; the validator's full run (20:04) dominates, then the auditors (3:24–6:16 each).

Timing log (count, summed seconds), per role:

| Role | Script / project | Scope | Runs | Seconds |
|---|---|---|---|---|
| lead | build.sh | - | 5 | 279 |
| test-implementer | Tooling.Test | focused | 2 | 35 |
| test-implementer | ArchitectureTests | full | 1 | 103 |
| implementer | Tooling.Test | focused | 1 | 21 |
| implementer | Tooling.Test | full | 1 | 30 |
| implementer | Analyzer.Test | focused | 1 | 113 |
| implementer | ArchitectureTests | full | 6 | 638 |
| cleaner | build.sh | - | 1 | 65 |
| cleaner | Tooling.Test | focused | 1 | 9 |
| spec-checker | ArchitectureTests | full | 3 | 322 |
| auditor | build.sh | - | 2 | 111 |
| validator | build.sh | - | 1 | 48 |
| validator | default run (7 projects) | full | 7 | 1054 (Analyzer 741) |
| validator | SelfHosting.Test (line-count rows) | focused | 1 | 81 |

Builds: 9 runs, 503 s. Test runs: 2,526 s in total. No role ran a whole Analyzer or Formatter project except the validator. Every role's script runs reached the log; one auditor's hand-written `dotnet build` in a temporary worktree did not.

## Decisions taken

11, recorded in the run's lead notes. Worth the maintainer's eye: decision 6/7 dropped #2341's "or `verify-text-only.sh` proves every changed C# file text-only" — a C# change now always gets the full validator run; decision 9 took the docs-lane validator gap in as an adjacent fix instead of filing it.

## Suggestions

- When an issue proposes a shortcut that skips a check, have the issue (or the first role) state the shortcut as an allow-list of paths no build or test reads, not as "whatever a proof passes"; this run spent three audits enumerating what the proof's pass did not cover.
