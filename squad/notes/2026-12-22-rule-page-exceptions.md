# rule-page-exceptions

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issue #2370 |
| Pull request | #2428 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Where does a rule's normal scope end and a corner case begin: ten kinds of "not reported" text on 98 rule pages, each with its texts and page list | A for all ten: one sentence without its reason where everyday code would otherwise look like a violation, the rest goes | Yes |
| 2 | output question | Corrected wording for seven of the answered sentences that contradicted a spec or were imprecise | A: the corrected wording for all seven | Yes |

## Cost

- Two stops. The second was avoidable: the texts of the first batch had not been checked against the specs or run before they were asked.
- One repair round, after the first spec check: RH5030 and RH5020 still misdescribed their rule, and RH8201 held a passage the inventory had missed.
- Spec author four times: the inventory with the questions, the pages, the seven corrected sentences, the repair. Each was a fresh agent, because the earlier one was large or its cache cold. Spec checker twice, because of the repair.
- Most expensive: the first spec author, which read all 354 pages and the specs behind the affected ones.
- Docs lane. Skipped, because the lane does not run them: skeptic, test implementer, implementer, cleaner, auditor. No validator failure.

## Usage

Session `4914911b-1f54-54d5-b732-a0a015409488`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 9 | 27 | 54 | 24.097 | 2.568 | 4.545.996 | 216.168 | 0 | 216.168 | 67.473 | 155.235 | 0:09:04 |
| spec-author | 1 | aa17252a20ce6db95 | Spec author for #2370 | large | medium | 1 | 18 | 36 | 61.216 | 21.535 | 3.718.183 | 342.441 | 342.441 | 0 | 16.048 | 333.297 | 0:08:47 |
| spec-author | 2 | a892ffb9b883822fc | Write rule pages for #2370 | large | medium | 1 | 10 | 20 | 22.066 | 6.729 | 1.001.447 | 159.001 | 159.001 | 0 | 15.968 | 143.035 | 0:05:25 |
| spec-author | 3 | adca0d2de022342c1 | Correct seven rule-page sentences | large | medium | 1 | 6 | 12 | 4.850 | 1.117 | 202.837 | 51.909 | 51.909 | 0 | 15.786 | 43.027 | 0:01:42 |
| spec-checker | 1 | ae1509adc82e49c07 | Spec check for #2370 | medium | medium | 1 | 13 | 26 | 19.956 | 11.744 | 1.139.753 | 161.708 | 161.708 | 0 | 15.272 | 146.438 | 0:03:18 |
| spec-author | 4 | a7b7f826aa81f68f7 | Repair three rule-page sentences | large | medium | 1 | 9 | 18 | 11.804 | 3.198 | 722.778 | 143.643 | 143.643 | 0 | 15.838 | 134.709 | 0:02:40 |
| issue-manager | 1 | a2b2a6761551d2fb8 | File the follow-up for #2370 | medium | medium | 1 | 7 | 14 | 2.658 | 317 | 186.645 | 36.167 | 36.167 | 0 | 15.083 | 26.467 | 0:00:20 |
| validator | 1 | ab1a41ac3ecc589bb | Validate the rule-page change | small | low | 2 | 9 | 18 | 3.796 | 779 | 200.626 | 23.132 | 23.132 | 0 | 15.079 | 14.517 | 0:00:18 |
| spec-checker | 2 | a113c814b1cfaabc7 | Second spec check for #2370 | medium | medium | 1 | 11 | 22 | 14.543 | 8.770 | 741.419 | 113.620 | 113.620 | 0 | 15.188 | 104.877 | 0:01:56 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 70 | 140 | 124.033 | 35.147 | 10.191.241 | 913.162 | 696.994 | 216.168 |
| medium | 31 | 62 | 37.157 | 20.831 | 2.067.817 | 311.495 | 311.495 | 0 |
| small | 9 | 18 | 3.796 | 779 | 200.626 | 23.132 | 23.132 | 0 |
| **Total** | 110 | 220 | 164.986 | 56.757 | 12.459.684 | 1.247.789 | 1.031.621 | 216.168 |

## Time

- Spawns: spec author 0:08:47, 0:05:25, 0:01:42, and 0:02:40; spec checker 0:03:18 and 0:01:56; issue manager 0:00:20; validator 0:00:18 by the script. The validator's test runs alone took 170 s by the timing log, so the script's figure misses the wait for them.
- Full runs: validator 1 (architecture, 118 s). Focused runs, all of the analyzer project: spec author 4 (178 s), spec checker 1 (53 s), validator 1 (52 s). No builds logged.
- Test runs summed per role: spec author 178 s, spec checker 53 s, validator 170 s.

## Decisions taken

5. Three carried out corrections on RH5030, RH5020, and RH8201 as the maintainer's answers give them; the pull request lists them. The other two kept text: the general-notes sentence, whose two exceptions outside the documentation rules are corner cases, and the accepted forms a second read of the pages found without an inventory row.

## Suggestions

- The replacement sentences of the first batch were drafts nobody had checked, and three of them were wrong. `squad/lead.md`, *Reachable "after" outputs*, asks for real outputs only where code is laid out; it could ask the same of a rule-page sentence: check it against its requirement, or run it, before it is asked.
