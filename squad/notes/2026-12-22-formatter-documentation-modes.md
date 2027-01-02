# formatter-documentation-modes

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issue #2436 |
| Pull request | #2438 |

## Questions to the maintainer

None. No output changes, and no role raised an output question or escalation.

## Cost

No stops, no repair rounds. Tooling lane, with the spec author added after the implementer, because the issue also changes formatter spec clauses. Skipped: the skeptic, as the lane says; the test implementer, because the text has no tests; the issue manager, because there was no follow-up candidate. The cleaner ran only after the audit.

The audit passed with two low text findings: an overstated sentence in the retired FC-040 row, and six C# comments that cited spec text the change had removed. The implementer ran a second time for the first, the cleaner once for the second, and a text-only proof against the audited commit replaced a second audit. The comment edits touched `src/` and `tests/`, so the validator's run was the full default run instead of the build-free case: 18 minutes, most of the run's wall-clock time.

## Usage

Session `f130ac02-433f-5f66-a50d-005b9c743c69`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 8 | 22 | 43 | 15.162 | 2.886 | 3.511.150 | 167.949 | 0 | 167.949 | 70.294 | 134.726 | 0:06:04 |
| implementer | 1 | afa1540931da3d2cd | Write process text for modes | large | medium | 1 | 10 | 20 | 11.261 | 3.228 | 449.988 | 70.440 | 70.440 | 0 | 15.922 | 61.421 | 0:05:04 |
| spec-author | 1 | af147fbb54af4a31d | Correct formatter spec clauses | large | medium | 1 | 10 | 20 | 14.440 | 3.469 | 692.319 | 116.358 | 116.358 | 0 | 16.098 | 107.164 | 0:04:07 |
| spec-checker | 1 | ab6a7d6653c274dbe | Check specs against the diff | medium | medium | 1 | 10 | 20 | 10.744 | 6.679 | 611.137 | 116.725 | 116.725 | 0 | 15.298 | 107.872 | 0:03:00 |
| auditor | 1 | a843a65e3b5993640 | Audit the finished tree | large | high | 1 | 12 | 24 | 19.565 | 8.072 | 1.106.412 | 166.901 | 166.901 | 0 | 15.338 | 158.005 | 0:02:59 |
| cleaner | 1 | aa862eb9f6b62e6c9 | Correct six stale comments | medium | low | 2 | 8 | 16 | 6.413 | 993 | 232.615 | 47.725 | 47.725 | 0 | 16.025 | 31.702 | 0:01:25 |
| implementer | 2 | acbb346dfaaafa0a5 | Reword the FC-040 row | large | medium | 1 | 4 | 8 | 1.734 | 132 | 79.892 | 23.755 | 23.755 | 0 | 15.727 | 14.931 | 0:00:12 |
| validator | 1 | a71b16d2383322d83 | Validate the final tree | small | low | 1 | 12 | 24 | 3.456 | 265 | 221.997 | 54.938 | 54.938 | 0 | 15.294 | 11.645 | 0:17:52 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 58 | 115 | 62.162 | 17.787 | 5.839.761 | 545.403 | 377.454 | 167.949 |
| medium | 18 | 36 | 17.157 | 7.672 | 843.752 | 164.450 | 164.450 | 0 |
| small | 12 | 24 | 3.456 | 265 | 221.997 | 54.938 | 54.938 | 0 |
| **Total** | 88 | 175 | 82.775 | 25.724 | 6.905.510 | 764.791 | 596.842 | 167.949 |

## Time

Spawn durations are in the `Duration` column above. From the timing log:

| Role | Builds (count, s) | Test runs (count, s) | Full runs | Focused runs |
|---|---|---|---|---|
| lead | 1, 58 | 0, 0 | – | – |
| implementer | 0, 0 | 1, 207 | ArchitectureTests 1 | – |
| spec author | 0, 0 | 1, 105 | ArchitectureTests 1 | – |
| spec checker | 0, 0 | 1, 105 | ArchitectureTests 1 | – |
| cleaner | 2, 96 | 1, 6 | – | Formatter.Test 1 |
| validator | 1, 54 | 8, 981 | Analyzer, Formatter, Core, Cli, ArchitectureTests, Tooling, Playground (1 each) | SelfHosting.Test 1 |

The auditor has no line in the log.

## Decisions taken

Nine. The ones worth seeing: the statement of the modes stands in `sdd/policy.md`, not in a formatter spec; no change doc, because no output changes for an input a caller passes; the run did not wait for #2431, which edits other parts of three of the same spec files; and clauses in the analyzer and shared specs on what a code fix does in the mode `None` stay, as the issue asks.

## Suggestions

- A spec author who removes a spec example or sentence could search `src/` and `tests/` for comments that cite it and list them in the handover. Here only the audit found the six comments.
- The lane table gives the tooling lane no spec author, though its diff may hold spec text. It could say who writes that text.
