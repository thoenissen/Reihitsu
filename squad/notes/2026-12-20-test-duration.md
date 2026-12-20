# test-duration

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issue #2342 |
| Pull request | #2351 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None: the run is tooling and puts no visible output in question.

## Cost

- No stops for the maintainer. Two repair rounds: round 1 for the first audit's two test findings (the `Cost` guard covered only two of the projects the exclusion covers; a dead regex alternative), round 2 for a validator failure that round 1 caused (the architecture project's new reference to `Reihitsu.Playground.Test` broke the self-hosting scan's project discovery, so every analyzer row of the scan failed).
- One merge of `origin/main` before the audit (five commits, among them a change to `scripts/test.sh`): conflicts in `scripts/test.sh` and the tooling test fixture, resolved by an extra test-implementer and implementer pass and a cleaner pass.
- The most expensive spawn was the implementer's measurement pass (1 h 17 min, ~190k context growth): full baseline runs, a TRX profile, a sampled trace, micro-benchmarks, and a prototype run in a scratch copy. The lead ran it before the test implementer (decision 1), because the profile decided the run's goals.
- The first validator run, not an audit, caught the round-1 failure: the repair audit reused earlier results and no role ran the self-hosting scan after round 1. The cleaner and the spec checker of round 2 ran concurrently by the lead's mistake; harmless, since the cleaner changed nothing.

## Usage


Session `a7f4d6d9-6333-529f-a083-08ab2e01fb51`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 14 | 83 | 165 | 42.326 | 6.254 | 13.012.499 | 310.088 | 0 | 310.088 | 68.763 | 152.354 | 0:19:43 |
| implementer | 1 | a3303a7592ad649a3 | Profile test duration (measurement pass) | large | medium | 1 | 78 | 156 | 70.221 | 28.192 | 7.734.491 | 927.040 | 927.040 | 0 | 16.157 | 186.545 | 1:16:43 |
| test-implementer | 1 | ab3011991fb8899a0 | Tests for test-duration run | large | medium | 1 | 40 | 80 | 45.403 | 15.872 | 3.429.816 | 133.325 | 133.325 | 0 | 15.602 | 123.568 | 0:10:34 |
| implementer | 2 | ad9e7d31c7ecd54d9 | Implement test-duration changes | large | medium | 1 | 30 | 60 | 17.448 | 2.660 | 1.843.609 | 166.013 | 166.013 | 0 | 15.665 | 73.723 | 0:17:39 |
| cleaner | 1 | accfb585d4c60b39c | Clean test-duration changes | medium | low | 1 | 6 | 12 | 1.696 | 0 | 105.587 | 24.183 | 24.183 | 0 | 15.377 | 8.808 | 0:05:59 |
| spec-checker | 1 | a2a6bc1e90bb6a489 | Spec check test-duration run | medium | medium | 1 | 6 | 12 | 2.308 | 289 | 116.279 | 30.041 | 30.041 | 0 | 14.859 | 15.184 | 0:00:30 |
| test-implementer | 2 | a760e91d63bf77f9e | Resolve fixture merge conflict | large | medium | 1 | 8 | 16 | 4.695 | 530 | 213.255 | 37.881 | 37.881 | 0 | 15.487 | 22.396 | 0:01:30 |
| implementer | 3 | ad9563276b9a2c055 | Resolve test.sh merge conflict | large | medium | 1 | 12 | 24 | 4.652 | 320 | 401.409 | 38.958 | 38.958 | 0 | 15.652 | 29.151 | 0:01:57 |
| cleaner | 2 | af9aefd41556963f1 | Clean after merge | medium | low | 1 | 5 | 10 | 1.751 | 0 | 95.960 | 18.460 | 18.460 | 0 | 15.458 | 9.908 | 0:01:34 |
| auditor | 1 | a65b245d46975b23b | Audit test-duration run | large | high | 1 | 28 | 56 | 31.076 | 18.178 | 2.538.595 | 148.694 | 148.694 | 0 | 14.978 | 133.718 | 0:05:05 |
| test-implementer | 3 | a5acc9d6481cd1d15 | Repair round 1 test guards | large | medium | 1 | 30 | 60 | 24.657 | 8.799 | 1.558.732 | 76.689 | 76.689 | 0 | 15.474 | 61.217 | 0:06:11 |
| cleaner | 3 | ae2049a6e2c1ff300 | Clean repair round 1 | medium | low | 1 | 5 | 10 | 1.531 | 0 | 77.550 | 22.386 | 22.386 | 0 | 15.406 | 6.982 | 0:01:09 |
| spec-checker | 2 | aa1970314ed6eb747 | Spec check repair round 1 | medium | medium | 1 | 6 | 12 | 1.856 | 42 | 113.019 | 32.199 | 32.199 | 0 | 14.891 | 17.310 | 0:01:59 |
| auditor | 2 | ae748911ac55b8f4b | Audit repair round 1 | large | high | 1 | 22 | 44 | 20.753 | 10.591 | 1.466.296 | 108.722 | 108.722 | 0 | 15.050 | 93.674 | 0:03:20 |
| cleaner | 4 | a2072ea98c5c1a12d | Comment fix after audit | medium | low | 1 | 5 | 10 | 1.572 | 0 | 76.565 | 21.491 | 21.491 | 0 | 15.524 | 5.969 | 0:00:16 |
| validator | 1 | a91cd4d9686eb572e | Validate final tree | small | low | 2 | 15 | 30 | 8.209 | 1.122 | 407.239 | 75.749 | 75.749 | 0 | 14.959 | 29.016 | 0:15:53 |
| issue-manager | 1 | a23b9019af94c3c52 | File follow-up issues | medium | medium | 1 | 6 | 12 | 2.922 | 83 | 145.099 | 30.593 | 30.593 | 0 | 14.789 | 21.188 | 0:00:24 |
| test-implementer | 4 | a7d56fd98a03314a4 | Repair round 2 self-hosting failure | large | medium | 1 | 28 | 56 | 18.174 | 6.727 | 1.562.290 | 77.962 | 77.962 | 0 | 15.620 | 62.344 | 0:09:57 |
| spec-checker | 3 | a6133f936a19b4cc7 | Spec check repair round 2 | medium | medium | 1 | 6 | 12 | 2.265 | 242 | 132.039 | 33.974 | 33.974 | 0 | 14.903 | 19.073 | 0:00:41 |
| cleaner | 5 | ab9d764eca58900c3 | Clean repair round 2 | medium | low | 1 | 5 | 10 | 1.691 | 129 | 96.812 | 28.212 | 28.212 | 0 | 15.427 | 12.787 | 0:01:17 |
| auditor | 3 | a5c3d29d08f368aa1 | Audit repair round 2 | large | high | 1 | 29 | 58 | 22.604 | 11.601 | 2.252.818 | 119.232 | 119.232 | 0 | 15.124 | 104.110 | 0:03:39 |
| validator | 2 | a4cbf80a4a4deefa8 | Validate final tree again | small | low | 1 | 10 | 20 | 4.981 | 469 | 200.973 | 98.722 | 98.722 | 0 | 14.986 | 20.980 | 0:18:42 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 388 | 775 | 302.009 | 109.724 | 36.013.810 | 2.144.604 | 1.834.516 | 310.088 |
| medium | 50 | 100 | 17.592 | 785 | 958.910 | 241.539 | 241.539 | 0 |
| small | 25 | 50 | 13.190 | 1.591 | 608.212 | 174.471 | 174.471 | 0 |
| **Total** | 463 | 925 | 332.791 | 112.100 | 37.580.932 | 2.560.614 | 2.250.526 | 310.088 |

## Time

Spawn durations are in the `Duration` column above. From the timing log (`sdd/work/test-duration/timing.log`; four implementer lines of the measurement pass ran in a scratch copy outside the repository):

| Role | Builds | Build time | Test runs (lines) | Test time |
|---|---|---|---|---|
| implementer | 6 | 368 s | 24 | 3,788 s |
| test-implementer | 7 | 190 s | 20 | 624 s |
| cleaner | 4 | 187 s | 9 | 342 s |
| validator | 2 | 101 s | 20 | 1,965 s |
| auditor | 0 | 0 s | 2 | 7 s |

Full / focused test-project runs: Analyzer 9 / 5, Formatter 10 / 10, ArchitectureTests 7 / 14, Tooling 7 / 3, SelfHosting 1 / 3, Core 2 / 0, Cli 2 / 0, Playground 2 / 0.

Result on the final tree (validator, 4-core sandbox): `Reihitsu.Analyzer.Test` 739 s → 416 s (16,920 → 16,887 tests); `Reihitsu.Formatter.Test` 118–129 s → 78 s; `--project cost` 59 tests in about 4 min, outside the default run.

## Decisions taken

Eight. Those the maintainer may want to see: the implementer ran first for a measurement pass (1); the run widened the issue's three cost classes to all eleven serial ones and added the shared host references (2); a test category instead of a new project, because a new project would need an `InternalsVisibleTo` in production code (3); the first audit's "new mechanism" finding was repaired in the run as PR-introduced (7).

## Suggestions

- A repair that adds a project reference changes what the self-hosting scan discovers; the auditor's repair check could run the self-hosting line-count rows (or the scan's discovery) when a repair touches a `*.csproj`, instead of reusing results taken before the repair. Evidence: round 1 passed its audit and failed the validator.
- `squad/lead.md` has no step for an issue whose first goal is a measurement; the run used the implementer before the test implementer. A sentence on measurement passes in the tooling lane would make that a rule rather than a decision.
