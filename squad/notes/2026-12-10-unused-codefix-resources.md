# unused-codefix-resources

| | |
|---|---|
| Date | 2026-12-10 |
| Run | issue #1032 |
| Pull request | #2211 |

## Questions to the maintainer

None. The run had no output question and no escalation.

## Cost

No stops and no repair rounds. The validator ran twice: the first full test run failed on an unrelated formatter timing assertion (`LongExpressionCostTests`, CRLF wall-clock ratio 17.0 against bound 16) and stopped before five test projects; a fresh validator on the unchanged compiled tree passed everything. The second validator run was the largest single cost after the skeptic and the auditor, for a 16-line deletion. The skeptic's premise check, with a trial removal and Release build, was the most expensive role.

## Usage

Session `3e656260-8dac-5966-a3bc-74cd393623f7`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 10 | 37 | 88 | 13.182 | 1.707 | 3.711.458 | 95.591 | 0 | 95.591 | 52.313 | 74.724 |
| skeptic | 1 | a6f64b78c8caab407 | Skeptic for issue 1032 | large | high | 1 | 36 | 72 | 19.207 | 5.684 | 1.812.926 | 79.449 | 79.449 | 0 | 12.913 | 66.538 |
| test-implementer | 1 | ab43272fbd3e7b82f | Test implementer for issue 1032 | large | medium | 1 | 10 | 20 | 6.101 | 724 | 304.404 | 38.436 | 38.436 | 0 | 13.410 | 31.428 |
| implementer | 1 | ac10602a2ab98a1f4 | Implementer for issue 1032 | large | medium | 1 | 10 | 20 | 3.937 | 283 | 217.396 | 48.629 | 48.629 | 0 | 13.376 | 18.275 |
| cleaner | 1 | a4e83950665291789 | Cleaner for issue 1032 | medium | low | 1 | 4 | 8 | 1.138 | 0 | 47.386 | 17.896 | 17.896 | 0 | 13.372 | 4.526 |
| spec-checker | 1 | a860a655713797b84 | Spec checker for issue 1032 | medium | medium | 1 | 4 | 8 | 1.522 | 0 | 67.015 | 19.180 | 19.180 | 0 | 12.928 | 12.193 |
| auditor | 1 | a320d047ece404514 | Auditor for issue 1032 | large | high | 1 | 16 | 32 | 11.346 | 4.203 | 768.911 | 69.915 | 69.915 | 0 | 12.983 | 62.870 |
| validator | 1 | abaae66f4923b536d | Validator for issue 1032 | small | low | 1 | 16 | 32 | 4.955 | 516 | 355.416 | 47.196 | 47.196 | 0 | 12.914 | 19.727 |
| validator | 2 | af43a28db10274624 | Validator rerun for issue 1032 | small | low | 1 | 30 | 60 | 7.028 | 900 | 717.992 | 49.620 | 49.620 | 0 | 12.973 | 20.846 |
| issue-manager | 1 | a59a8b3325b944a28 | Issue manager for issue 1032 | medium | medium | 1 | 6 | 12 | 2.812 | 112 | 106.598 | 27.322 | 27.322 | 0 | 12.928 | 14.396 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 109 | 232 | 53.773 | 12.601 | 6.815.095 | 332.020 | 236.429 | 95.591 |
| medium | 14 | 28 | 5.472 | 112 | 220.999 | 64.398 | 64.398 | 0 |
| small | 46 | 92 | 11.983 | 1.416 | 1.073.408 | 96.816 | 96.816 | 0 |
| **Total** | 169 | 352 | 71.228 | 14.129 | 8.109.502 | 493.234 | 397.643 | 95.591 |

## Decisions taken

Three: add a guard test that every code-fix title belongs to a shipped code-fix provider (reproduction for a dead-code issue); keep the `bug-fix` lane for a cleanup of production code without a change doc; treat the formatter timing failure as unrelated, file it as a follow-up (#2221), and re-run the validator instead of routing a repair.

## Suggestions

- A validator run that stops at the first failing test project leaves the later projects unreached, so an unrelated flaky failure costs a whole second run. Letting `scripts/test.sh` continue across projects and report every failing project would make one validator pass enough. Evidence: `07-validator.md` reached two of seven projects.
