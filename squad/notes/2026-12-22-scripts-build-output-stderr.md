# scripts-build-output-stderr

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issue #2417 |
| Pull request | #2427 |

## Questions to the maintainer

None. The tooling lane touched no visible surface, and no escalation arose.

## Cost

No stops, two repair rounds. Lane: tooling; spec author and skeptic skipped by the lane, issue manager because there was no follow-up candidate.

- Round 1, from the spec checker: `scripts/README.md` overstated what `lane-check.sh` does when the build of its inner proof fails. Implementer and spec checker ran again; the cleaner was skipped, because only Markdown changed.
- Round 2, from the auditor: the test of a failed `format.sh` build accepted any exit code, although the lead had decided on `2` after the test was written, and one parameter documentation was outdated by the implementation. Test implementer, cleaner, spec checker, and auditor ran again.

The run got expensive in round 2. The test implementer spent about 20 minutes on two test runs that hung in an experiment without `MSBUILDDISABLENODEREUSE`; the second auditor spent 38 minutes, most of it comparing the branch with `main` to show that no other test class hangs for that reason.

## Usage

Session `4a07f13d-d19b-54f0-aa6b-a9905ece3117`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 34 | 65 | 17.524 | 1.782 | 5.057.457 | 159.402 | 0 | 159.402 | 64.136 | 126.169 | 0:04:57 |
| test-implementer | 1 | a01cf31c3f3ae846a | Tests for issue 2417 | large | medium | 1 | 15 | 30 | 34.424 | 9.552 | 1.411.058 | 141.982 | 141.982 | 0 | 15.557 | 132.269 | 0:14:41 |
| implementer | 1 | a0f89d80b2995ac23 | Implement issue 2417 | large | medium | 1 | 12 | 24 | 17.846 | 6.277 | 778.443 | 211.302 | 211.302 | 0 | 15.560 | 103.998 | 0:17:21 |
| cleaner | 1 | a3eb06c03d83e2a99 | Clean the 2417 change | medium | low | 1 | 6 | 12 | 1.748 | 116 | 122.606 | 29.447 | 29.447 | 0 | 15.448 | 14.001 | 0:02:30 |
| spec-checker | 1 | a408f09a931f274a0 | Spec check for 2417 | medium | medium | 1 | 7 | 14 | 7.340 | 3.669 | 295.546 | 90.356 | 90.356 | 0 | 15.033 | 75.325 | 0:01:14 |
| implementer | 2 | ad7aa420a289b2884 | Repair README finding | large | medium | 1 | 6 | 12 | 3.411 | 553 | 168.217 | 35.212 | 35.212 | 0 | 15.507 | 25.549 | 0:02:41 |
| spec-checker | 2 | a78a9c2209fe90754 | Re-check after README repair | medium | medium | 1 | 5 | 10 | 3.529 | 1.538 | 111.438 | 30.004 | 30.004 | 0 | 15.042 | 21.407 | 0:00:37 |
| auditor | 1 | abaf1a33fef53b232 | Audit the 2417 change | large | high | 1 | 11 | 22 | 16.448 | 7.798 | 963.481 | 144.144 | 144.144 | 0 | 15.052 | 134.475 | 0:03:19 |
| test-implementer | 2 | a4e901eda84eb317b | Repair two test findings | large | medium | 1 | 14 | 28 | 11.864 | 2.632 | 603.541 | 303.920 | 303.920 | 0 | 15.523 | 69.731 | 0:33:47 |
| cleaner | 2 | a04654d83a0b4e6b2 | Clean repair round 2 | medium | low | 1 | 5 | 10 | 1.384 | 130 | 83.306 | 24.942 | 24.942 | 0 | 15.459 | 9.485 | 0:03:08 |
| spec-checker | 3 | ab15ce7b2138b979f | Spec re-check round 2 | medium | medium | 1 | 5 | 10 | 2.682 | 993 | 113.152 | 45.862 | 45.862 | 0 | 14.984 | 30.880 | 0:00:17 |
| auditor | 2 | ae31189fc80796a90 | Audit repair round 2 | large | high | 2 | 17 | 34 | 21.362 | 7.111 | 1.035.350 | 401.980 | 401.980 | 0 | 15.340 | 101.864 | 0:38:27 |
| validator | 1 | a29a728a33b07350b | Validate the final tree | small | low | 1 | 12 | 24 | 3.908 | 383 | 216.879 | 107.822 | 107.822 | 0 | 14.985 | 17.523 | 0:28:43 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 109 | 215 | 122.879 | 35.705 | 10.017.547 | 1.397.942 | 1.238.540 | 159.402 |
| medium | 28 | 56 | 16.683 | 6.446 | 726.048 | 220.611 | 220.611 | 0 |
| small | 12 | 24 | 3.908 | 383 | 216.879 | 107.822 | 107.822 | 0 |
| **Total** | 149 | 295 | 143.470 | 42.534 | 10.960.474 | 1.726.375 | 1.566.973 | 159.402 |

## Time

Spawn durations are in the `Duration` column above.

From the timing log:

| Role | Builds | Build time | Full test runs | Focused test runs | Test time |
|---|---|---|---|---|---|
| test-implementer | 0 | 0 s | 1 (Architecture) | 9 (Tooling) | 1727 s |
| implementer | 0 | 0 s | 2 (Architecture) | 2 (Tooling) | 313 s |
| cleaner | 2 | 157 s | 0 | 2 (Tooling) | 114 s |
| spec-checker | 0 | 0 s | 0 | 1 (Tooling) | 27 s |
| lead | 1 | 54 s | 0 | 0 | 0 s |
| auditor | 2 | 135 s | 0 | 9 (7 Tooling, 2 Architecture) | 1097 s |
| validator | 1 | 147 s | 7 (Analyzer, Formatter, Core, Cli, Architecture, Tooling, Playground) | 1 (SelfHosting line-count rows) | 1030 s |

The test implementer's time holds the two hung runs (612 s and 594 s). Missing from the log: four of its runs in round 2, for which it did not set the variables, and three auditor runs stopped by a time limit. The auditor's runs include runs on `main` and in modified worktrees.

## Decisions taken

Seven. The ones the maintainer may want to see:

- `verify-text-only.sh` and `format.sh` exit with `2` instead of `1` when their own build fails.
- Two `verify-text-only.sh` runs at the same time can collide on the file `dotnet build` writes (2 of 24 in a trial); this is documented instead of locked.

## Suggestions

- When the lead's decision settles an exit code or output that a test left open, hand the tightening to the test implementer before the implementer starts. Here the open assertion stayed until the audit and cost a repair round.
- `squad/README.md` could name a time limit for experiments that run scripts or tests; two hung runs took about 20 minutes.
