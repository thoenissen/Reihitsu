# rule-pages-private-group

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issue #1053 |
| Pull request | #2415 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Where do the rule pages RH8001 to RH8018 say which declarations count as private: a paragraph on each page, a shared section in the general notes, or nowhere? | A paragraph on each page | yes |

## Cost

- One stop, no repair round, no role spawned twice.
- Docs lane: spec author, spec checker, validator (rule pages touched), issue manager. Skipped, because the lane does not run them: skeptic, test implementer, implementer, cleaner, auditor.
- Most expensive: the spec author, which ran all 18 rules on fixtures to check the text against the analyzers.

## Usage

Session `5e8902a4-8e6c-5100-9f8c-7644829fcd5c`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 6 | 16 | 30 | 10.697 | 746 | 1.833.918 | 224.753 | 0 | 224.753 | 67.606 | 84.720 | 0:04:07 |
| spec-author | 1 | aac3774eaf0d6cbf0 | Write rule page text #1053 | large | medium | 1 | 7 | 14 | 11.246 | 3.387 | 369.696 | 90.113 | 90.113 | 0 | 15.743 | 81.274 | 0:07:38 |
| spec-checker | 1 | aeef2abef35e9d7bc | Spec check for #1053 | medium | medium | 1 | 6 | 12 | 5.645 | 2.643 | 199.398 | 67.729 | 67.729 | 0 | 15.014 | 52.717 | 0:01:55 |
| validator | 1 | ab910e1d9e1e7a3ad | Validate #1053 | small | low | 2 | 5 | 10 | 2.412 | 271 | 90.901 | 27.704 | 27.704 | 0 | 15.042 | 12.664 | 0:00:07 |
| issue-manager | 1 | a68067fef216ff39c | File follow-ups for #1053 | medium | medium | 1 | 6 | 12 | 4.858 | 1.514 | 148.255 | 39.008 | 39.008 | 0 | 14.995 | 29.396 | 0:00:36 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 23 | 44 | 21.943 | 4.133 | 2.203.614 | 314.866 | 90.113 | 224.753 |
| medium | 12 | 24 | 10.503 | 4.157 | 347.653 | 106.737 | 106.737 | 0 |
| small | 5 | 10 | 2.412 | 271 | 90.901 | 27.704 | 27.704 | 0 |
| **Total** | 40 | 78 | 34.858 | 8.561 | 2.642.168 | 449.307 | 224.554 | 224.753 |

## Time

- Spawns: spec author 0:07:38, spec checker 0:01:55, issue manager 0:00:36, validator 0:00:07 by the script. The validator's test runs alone took 243 s by the timing log, so the script's figure misses the wait for them.
- Full runs: validator 1 (architecture, 161 s). Focused runs: spec author 1 (analyzer, 109 s), validator 1 (analyzer self-hosting, 82 s). No builds logged.
- Test runs summed per role: spec author 109 s, validator 243 s.

## Decisions taken

One: write the pages now and leave out the two cases whose decided behavior change is not implemented yet (a partial type in several parts, the static constructor of an interface), instead of waiting for those changes in a later milestone.

## Suggestions

- `scripts/usage.sh` showed 0:00:07 for a validator whose test runs took 243 s; a spawn that waits for background commands seems to be cut short in the `Duration` column.
