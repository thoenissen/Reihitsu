# literal-line-tests

| | |
|---|---|
| Date | 2026-12-21 |
| Run | issue #1330 |
| Pull request | #2396 |

## Questions to the maintainer

_None._ No output question and no escalation; the lane is tests.

## Cost

No stops, no repair rounds, every role spawned once. The intake check (`apply-fix.sh` over RH8301, RH5023, RH8302, RH8303 with a positive control) showed the behavior already holds. The skeptic narrowed the issue to the two untested shapes (multi-line `@"..."u8` and `"""..."""u8`), so the diff is one test file. The expensive part was the validator's full default run (26:44 wall clock), which it repeated in full once after the harness killed the first attempt at its background time limit before the architecture tests reported.

## Usage

Session `0261a65f-9984-553a-a4c5-e716613eba1e`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 6 | 30 | 57 | 11.261 | 1.184 | 3.311.538 | 99.618 | 0 | 99.618 | 69.024 | 67.061 | 0:06:06 |
| skeptic | 1 | a00448016a91e13c0 | Skeptic for issue 1330 | large | high | 1 | 23 | 46 | 20.280 | 8.298 | 1.433.387 | 88.403 | 88.403 | 0 | 14.947 | 79.901 | 0:03:37 |
| test-implementer | 1 | ae32947acb65a35c4 | Tests for issue 1330 | large | medium | 1 | 12 | 24 | 9.103 | 1.352 | 445.851 | 47.065 | 47.065 | 0 | 15.417 | 38.555 | 0:03:40 |
| cleaner | 1 | a8617292582f4d84c | Cleaner for issue 1330 | medium | low | 1 | 4 | 8 | 1.405 | 45 | 66.790 | 16.745 | 16.745 | 0 | 15.393 | 8.257 | 0:01:18 |
| spec-checker | 1 | adb1072a9a21ba7ff | Spec check for issue 1330 | medium | medium | 1 | 5 | 10 | 3.905 | 1.734 | 117.522 | 33.465 | 33.465 | 0 | 14.953 | 24.957 | 0:02:24 |
| validator | 1 | aa68a463a8a66c81f | Validator for issue 1330 | small | low | 1 | 19 | 38 | 7.945 | 2.251 | 457.178 | 72.378 | 72.378 | 0 | 14.952 | 20.578 | 0:26:44 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 65 | 127 | 40.644 | 10.834 | 5.190.776 | 235.086 | 135.468 | 99.618 |
| medium | 9 | 18 | 5.310 | 1.779 | 184.312 | 50.210 | 50.210 | 0 |
| small | 19 | 38 | 7.945 | 2.251 | 457.178 | 72.378 | 72.378 | 0 |
| **Total** | 93 | 183 | 53.899 | 14.864 | 5.832.266 | 357.674 | 258.056 | 99.618 |

## Time

Spawn durations (from `Duration`): lead 0:05:45, skeptic 0:03:37, test implementer 0:03:40, cleaner 0:01:18, spec checker 0:02:24, validator 0:26:44.

From the timing log:

- Test implementer: 3 focused runs of `Reihitsu.Core.Test` (17 s; one failed to start, one was a deliberate negative check that failed 4 of 4 as intended), 1 full run of `Reihitsu.ArchitectureTests` (115 s). No build.
- Cleaner: 1 build (57 s), 1 focused run of `Reihitsu.Core.Test` (3 s).
- Spec checker: 1 full run of `Reihitsu.ArchitectureTests` (120 s).
- Validator: 1 build (52 s); the default set twice, partly — first attempt: Analyzer, Formatter, Core, Cli full (567 s), killed before ArchitectureTests; second attempt: Analyzer, Formatter, Core, Cli, ArchitectureTests, Tooling, Playground full (814 s); 1 focused self-hosting run (77 s). Test runs total 1458 s.

## Decisions taken

Two: take the skeptic's narrowing of the `agent-filed` issue's goals (helper-level line content and a rule-level test dropped, since the helper never reads content and the rules' skipping is already pinned), and keep `Closes #1330` with a small test instead of refusing.

## Suggestions

- The validator's default run exceeded the harness's background time limit once and was repeated from the start; a full default run near the limit could resume from the projects already reported instead of re-running Analyzer.Test (about 6 minutes).
