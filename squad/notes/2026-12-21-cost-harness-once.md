# cost-harness-once

| | |
|---|---|
| Date | 2026-12-21 |
| Run | issue #2206 |
| Pull request | #2394 |

## Questions to the maintainer

None. The run changes only test code; no output question and no escalation arose.

## Cost

No stops and no repair rounds; every role ran once. The skeptic (about 9 minutes) and the test implementer (about 11 minutes) carried the run; each spent three to six minutes on one focused run of the 33 analyzer cost tests, which are slow by design. The validator's full default run took about 16 minutes.

## Usage

Session `1a78c870-943a-5e81-a5a7-bf2f9bdaacbf`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 6 | 32 | 62 | 12.552 | 1.186 | 3.881.565 | 116.567 | 0 | 116.567 | 69.019 | 84.015 | 0:02:51 |
| skeptic | 1 | a398ac7061f68dbda | Skeptic for issue 2206 | large | high | 1 | 29 | 58 | 21.852 | 6.115 | 2.461.775 | 114.641 | 114.641 | 0 | 15.184 | 105.902 | 0:09:02 |
| test-implementer | 1 | af7d3e9c383639f18 | Test implementer for issue 2206 | large | medium | 1 | 28 | 56 | 24.582 | 7.004 | 2.279.892 | 117.251 | 117.251 | 0 | 15.561 | 108.597 | 0:10:37 |
| cleaner | 1 | a8c58393322a0037c | Cleaner for issue 2206 | medium | low | 1 | 5 | 10 | 1.552 | 113 | 98.656 | 29.083 | 29.083 | 0 | 15.446 | 13.639 | 0:04:14 |
| spec-checker | 1 | a69a7ba9422f28de9 | Spec checker for issue 2206 | medium | medium | 1 | 8 | 16 | 4.576 | 834 | 346.540 | 79.188 | 79.188 | 0 | 14.975 | 64.215 | 0:00:46 |
| validator | 1 | abd89204458e2cef8 | Validator for issue 2206 | small | low | 1 | 9 | 18 | 3.672 | 259 | 204.385 | 48.875 | 48.875 | 0 | 14.954 | 18.434 | 0:16:24 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 89 | 176 | 58.986 | 14.305 | 8.623.232 | 348.459 | 231.892 | 116.567 |
| medium | 13 | 26 | 6.128 | 947 | 445.196 | 108.271 | 108.271 | 0 |
| small | 9 | 18 | 3.672 | 259 | 204.385 | 48.875 | 48.875 | 0 |
| **Total** | 111 | 220 | 68.786 | 15.511 | 9.272.813 | 505.605 | 389.038 | 116.567 |

## Time

Spawn durations (from `scripts/usage.sh`): skeptic 0:09:02, test implementer 0:10:37, cleaner 0:04:14, spec checker 0:00:46, validator 0:16:24; lead as listed above.

From the timing log:

- Skeptic: 1 focused run of `Reihitsu.Analyzer.Test` cost tests (335 s), 1 focused run of `Reihitsu.Formatter.Test` (4 s, empty filter match); no build.
- Test implementer: 1 build (67 s); 2 focused runs of `Reihitsu.Analyzer.Test` (207 s and 71 s, the second the deliberate failing check with a lowered bound), 2 focused runs of `Reihitsu.Formatter.Test` (9 s, empty filter match), 1 full run of `Reihitsu.ArchitectureTests` (67 s).
- Cleaner: 1 build (57 s); 1 focused run of `Reihitsu.Analyzer.Test` (181 s), 1 of `Reihitsu.Formatter.Test` (4 s).
- Spec checker: no build or test run.
- Validator: 1 build (53 s); full runs of Analyzer (395 s), Formatter (99 s), Core (11 s), Cli (75 s), ArchitectureTests (84 s), Tooling (157 s), Playground (8 s); 1 focused SelfHosting line-count run (72 s). Test runs 901 s in total.

## Decisions taken

Five, all on the skeptic's recommendation: move all ten analyzer cost-test classes (the issue named six), keep each class's bound and round limit (two classes stay at 16/9, eight at 20/7), use a static helper instead of a base class so the attributes `CostTestCategoryTests` checks stay on each class, keep the per-class timing differences, and read the issue's "Done when" accordingly. The reviewer may want to see the second: the drift the issue reports is kept, not unified.

## Suggestions

- The `--project cost` focused filter in the skeptic's, test implementer's, and cleaner's runs also started `Reihitsu.Formatter.Test` with no matching test (4 s each). Harmless, but the cost-project filter could skip projects without a match.
