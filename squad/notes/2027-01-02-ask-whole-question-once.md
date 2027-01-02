# ask-whole-question-once

| | |
|---|---|
| Date | 2027-01-02 |
| Run | issue #2594 |
| Pull request | #2601 |

## Questions to the maintainer

_None._ The run changed process files only, so no visible output was in question.

Standing offer: `not accepted` (no batch was sent)

## Cost

No stops. Tooling lane: implementer, spec checker, auditor, validator; the cleaner and the test implementer were skipped (no C# or build file, no tool with tests).

Two repair rounds. Round 1 came from the spec checker: 5 findings, most of them places outside the edited files that still required asking. Round 2 came from the full audit: 7 findings, 1 architecture finding, 2 hints. Each round left one small finding for the next spec check, which the same implementer repaired. No round came from the validator.

Spawned more than once: implementer 3 (one per round, each continued once), spec checker 3, auditor 2. The run got expensive because one rule, when the maintainer is asked, is used in about 15 files: every new exception to it contradicted statements elsewhere.

## Usage

Session `42164c15-b282-56b7-92ef-44acb47d074f`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 35 | 69 | 21.589 | 2.835 | 5.238.500 | 152.611 | 0 | 152.611 | 58.570 | 134.713 | 0:05:16 |
| implementer | 1 | ab1414dcd317d6e90 | Implement the question-process change | large | medium | 2 | 10 | 22 | 30.601 | 11.959 | 763.432 | 267.656 | 267.656 | 0 | 14.998 | 133.079 | 0:14:55 |
| spec-checker | 1 | a80e22181e0b2afeb | Check text and change doc | medium | medium | 1 | 7 | 14 | 13.019 | 7.398 | 359.211 | 109.879 | 109.879 | 0 | 14.213 | 95.668 | 0:01:45 |
| implementer | 2 | aaa7aafa4eacc6b7b | Repair the spec checker's findings | large | medium | 2 | 12 | 26 | 16.968 | 5.694 | 976.837 | 114.960 | 114.960 | 0 | 14.938 | 106.508 | 0:08:43 |
| spec-checker | 2 | a8f355e899ea8e307 | Check the repaired process text | medium | medium | 1 | 9 | 18 | 10.500 | 5.927 | 489.934 | 105.563 | 105.563 | 0 | 14.233 | 91.332 | 0:01:33 |
| auditor | 1 | a6f260e2221244556 | Full audit of the finished tree | large | high | 1 | 10 | 20 | 24.245 | 13.434 | 1.031.632 | 199.530 | 199.530 | 0 | 14.318 | 185.214 | 0:03:57 |
| implementer | 3 | a63b74ee9c4844e33 | Repair the audit findings | large | medium | 2 | 14 | 30 | 24.398 | 9.056 | 1.246.623 | 134.380 | 134.380 | 0 | 15.024 | 125.842 | 0:09:34 |
| spec-checker | 3 | a0c4e78c441d2209f | Check text after the second repair | medium | medium | 1 | 8 | 16 | 10.359 | 5.853 | 466.545 | 124.739 | 124.739 | 0 | 14.291 | 110.450 | 0:04:46 |
| auditor | 2 | ac3ba741609dc9f3c | Audit the repair | large | high | 1 | 6 | 12 | 13.825 | 6.905 | 296.849 | 111.652 | 111.652 | 0 | 14.441 | 97.213 | 0:02:22 |
| validator | 1 | a8434a131c9ee916a | Validate the final tree | small | low | 1 | 5 | 10 | 2.631 | 347 | 81.106 | 24.308 | 24.308 | 0 | 14.181 | 10.129 | 0:03:14 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 87 | 179 | 131.626 | 49.883 | 9.553.873 | 980.789 | 828.178 | 152.611 |
| medium | 24 | 48 | 33.878 | 19.178 | 1.315.690 | 340.181 | 340.181 | 0 |
| small | 5 | 10 | 2.631 | 347 | 81.106 | 24.308 | 24.308 | 0 |
| **Total** | 116 | 237 | 168.135 | 69.408 | 10.950.669 | 1.345.278 | 1.192.667 | 152.611 |

## Time

Spawn durations: implementer 1 0:14:55, 2 0:08:43, 3 0:09:34; spec checker 1 0:01:45, 2 0:01:33, 3 0:04:46; auditor 1 0:03:57, 2 0:02:22; validator 0:03:14.

Full runs of `Reihitsu.ArchitectureTests` only, no focused runs and no separate builds:

| Role | Full runs | Test run seconds | Build seconds |
|---|---|---|---|
| implementer | 7 | 1273 | 0 |
| spec checker | 1 | 173 | 0 |
| validator | 1 | 180 | 0 |

## Decisions taken

17. The maintainer may want to see: the wording of a new rule's texts is asked while its forms and severity are not; the standing offer covers escalations 4, 6, 9, and 11 and names them; the offer closes no issue and waits for no evidence; coordinator comments on an issue are proposals to the run.

## Suggestions

- The reduced audit asks for a passing text-only proof, which counts Markdown under `.claude/commands/` as behavior. A process change that touches a command file therefore always gets the full audit, although every changed path is Markdown.
- The tooling lane has no premise check, so a change to the process rules met its first search for contradicting statements in the spec check. A search for every user of a changed term before the first draft would likely have saved a round.
