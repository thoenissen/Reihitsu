# switch-brace-dead-path

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issue #950 |
| Pull request | #2377 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None: no visible output was in question.

## Cost

No stops, no repair rounds. One lane widening (bug fix → behavior change) after the first lane check: `sdd/formatter-architecture.md` counts as tooling, and production next to tooling without a change doc admits no lane, so a dead-code removal needed a change doc that lists no visible output change. That cost a second spec-author prompt for the change doc and a third for its status. The auditor passed with one comment-only finding, repaired by a second cleaner spawn and proven text-only, without a second audit. The most expensive spawns were the skeptic (reachability probe: it ran the full formatter, analyzer, and CLI suites with the removal path made to throw) and the auditor.

## Usage

Session `b53657a9-7102-569e-9227-8fbe89ad6872`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 11 | 46 | 91 | 19.523 | 3.261 | 5.921.687 | 132.908 | 0 | 132.908 | 66.421 | 101.496 | 0:07:09 |
| skeptic | 1 | a7cced19f86fbd32d | Skeptic for issue 950 | large | high | 1 | 60 | 120 | 32.889 | 15.056 | 6.530.750 | 168.051 | 168.051 | 0 | 14.955 | 153.098 | 0:15:49 |
| spec-author | 1 | a8c98672c8c09fe6e | Spec author clarification 950 | large | medium | 3 | 14 | 32 | 9.028 | 1.294 | 503.663 | 44.836 | 44.836 | 0 | 15.630 | 36.111 | 0:03:27 |
| test-implementer | 1 | a3934bea4ad3c2d01 | Test implementer for 950 | large | medium | 2 | 13 | 26 | 8.883 | 1.948 | 447.195 | 39.030 | 39.030 | 0 | 15.531 | 30.406 | 0:03:02 |
| implementer | 1 | a6093543eebc54cc9 | Implementer for 950 | large | medium | 1 | 15 | 30 | 8.159 | 647 | 447.603 | 35.981 | 35.981 | 0 | 15.460 | 27.425 | 0:03:14 |
| cleaner | 1 | abd8893ff7d055cfc | Cleaner for 950 | medium | low | 2 | 5 | 10 | 1.418 | 0 | 76.903 | 21.203 | 21.203 | 0 | 15.479 | 5.726 | 0:00:07 |
| spec-checker | 1 | a6b96564879b513c6 | Spec checker for 950 | medium | medium | 1 | 5 | 10 | 2.271 | 410 | 97.472 | 34.730 | 34.730 | 0 | 14.979 | 19.753 | 0:01:58 |
| auditor | 1 | a46c3bab5ad92edd5 | Auditor for 950 | large | high | 1 | 36 | 72 | 24.797 | 11.922 | 3.072.478 | 128.879 | 128.879 | 0 | 15.045 | 119.218 | 0:04:00 |
| cleaner | 2 | a9541ab2b257b8c4e | Cleaner comment fix 950 | medium | low | 1 | 5 | 10 | 2.059 | 0 | 93.513 | 18.453 | 18.453 | 0 | 15.559 | 9.800 | 0:00:14 |
| validator | 1 | a62d1641a45404362 | Validator for 950 | small | low | 1 | 11 | 22 | 3.481 | 162 | 220.301 | 45.836 | 45.836 | 0 | 14.966 | 13.541 | 0:12:59 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 184 | 371 | 103.279 | 34.128 | 16.923.376 | 549.685 | 416.777 | 132.908 |
| medium | 15 | 30 | 5.748 | 410 | 267.888 | 74.386 | 74.386 | 0 |
| small | 11 | 22 | 3.481 | 162 | 220.301 | 45.836 | 45.836 | 0 |
| **Total** | 210 | 423 | 112.508 | 34.700 | 17.411.565 | 669.907 | 536.999 | 132.908 |

## Time

Spawn durations (usage `Duration`): lead 6:53 at the time of the report, skeptic 15:49, spec author 3:27 (three prompts), test implementer 3:02, implementer 3:14, cleaner 0:07 and 0:14, spec checker 1:58, auditor 4:00, validator 12:59.

From the timing log:

- Skeptic: full runs — Formatter 2 (122 s and 65 s, both with the probe's three expected failures), Analyzer 1 (352 s), Cli 1 (73 s), plus five near-zero runs of a first invocation; about 620 s of test runs.
- Spec author: Architecture full 1 (129 s).
- Test implementer: Formatter focused 2 (12 s), Architecture full 1 (86 s).
- Implementer: Debug build 1 (29 s); Formatter focused 1 (12 s), Architecture full 1 (81 s).
- Cleaner: Release build 1 (41 s); Formatter focused 1 (4 s).
- Spec checker: Architecture full 1 (86 s).
- Validator: Release build 1 (38 s); default test set, every project full once (about 654 s); SelfHosting focused 1 (64 s).
- Lead: two Release builds before the audit, not logged.

## Decisions taken

Six. The one the maintainer may want to see: decision 5, widening to behavior change only because the architecture doc's guard list is a tooling path (see *Suggestions*). Decision 1 also notes that the issue's cited "maintainer decisions" on #919 and #921 carry the agent footer, so they were treated as agent proposals.

## Suggestions

- A diff that removes a guard must also remove its name from `sdd/formatter-architecture.md` (`EveryGuardNameInOwnershipMapResolves`), but that file is classified as tooling, so any production change that touches a listed guard without a change doc admits no lane. Evidence: this run needed a change doc with no visible output change solely for that. Consider classifying `sdd/formatter-architecture.md` as text for the lane check, or admitting it next to production in the bug-fix lane.
