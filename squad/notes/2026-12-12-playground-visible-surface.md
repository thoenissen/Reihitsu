# playground-visible-surface

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #2217 |
| Pull request | #2260 |

## Questions to the maintainer

_None._ The issue asked the maintainer to confirm the list's wording; the lead decided it as process text of an `agent-filed` issue and the PR names the new entry for review.

## Cost

No stops. Two repair rounds:

- Round 1 (spec checker): one copy of the visible-surface list (`squad/roles/spec-author.md`) was missed by the first implementer pass.
- Round 2 (audit 1): the new Playground entry in `squad/maintainer.md` carried a qualifier list that read as complete and left out the page's text, controls, and layout — the issue's own example. The auditor also reported the list's six statements as an architecture finding; the lead took the structural change (five copies now refer to `squad/maintainer.md`) in the same round.

The audits were the expensive part (auditor at high effort, about 1.3M cache read for audit 1), for a nine-line Markdown diff. `origin/main` moved once before the repair audit; merged without overlap. The validator ran the full default test set (about 15 minutes) although only Markdown changed.

## Usage

Session `d5c74ffc-fb4c-5f5d-9c77-23a6ff941837`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 5 | 39 | 95 | 15.844 | 2.306 | 4.103.634 | 100.324 | 0 | 100.324 | 52.972 | 77.590 |
| implementer | 1 | a6520a1b24215b989 | Implement issue #2217 | large | medium | 1 | 10 | 20 | 4.727 | 605 | 241.516 | 29.208 | 29.208 | 0 | 13.600 | 22.065 |
| spec-checker | 1 | a2886c3a82798426e | Spec-check issue #2217 | medium | medium | 1 | 6 | 12 | 1.800 | 83 | 95.582 | 24.717 | 24.717 | 0 | 13.075 | 11.644 |
| implementer | 2 | ae07615895c15dac2 | Repair round 1 for #2217 | large | medium | 1 | 7 | 14 | 2.752 | 58 | 130.342 | 19.698 | 19.698 | 0 | 13.601 | 12.554 |
| spec-checker | 2 | a679e112588dc00ef | Re-check repair for #2217 | medium | medium | 1 | 5 | 10 | 1.626 | 0 | 83.306 | 21.326 | 21.326 | 0 | 13.104 | 14.221 |
| auditor | 1 | ae71d692c6902cead | Audit issue #2217 | large | high | 1 | 25 | 50 | 16.255 | 8.302 | 1.319.203 | 80.202 | 80.202 | 0 | 13.155 | 72.401 |
| implementer | 3 | ae66e0906e4c70489 | Repair round 2 for #2217 | large | medium | 1 | 11 | 22 | 7.244 | 1.640 | 325.465 | 37.597 | 37.597 | 0 | 13.674 | 30.380 |
| spec-checker | 3 | a800e5a354fe74d1d | Re-check repair round 2 for #2217 | medium | medium | 1 | 6 | 12 | 2.281 | 147 | 120.328 | 25.109 | 25.109 | 0 | 13.104 | 18.004 |
| auditor | 2 | acb73ca9222a8ea00 | Audit repair round 2 for #2217 | large | high | 1 | 13 | 26 | 8.859 | 2.806 | 541.740 | 61.556 | 61.556 | 0 | 13.179 | 54.373 |
| validator | 1 | a6a2f3d89e07d3d86 | Validate #2217 final tree | small | low | 2 | 11 | 22 | 3.616 | 680 | 201.579 | 42.485 | 42.485 | 0 | 13.069 | 13.066 |
| issue-manager | 1 | abcfcc088c0c5780f | File follow-ups for #2217 | medium | medium | 1 | 6 | 12 | 2.822 | 188 | 118.874 | 25.055 | 25.055 | 0 | 13.060 | 17.349 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 105 | 227 | 55.681 | 15.717 | 6.661.900 | 328.585 | 228.261 | 100.324 |
| medium | 23 | 46 | 8.529 | 418 | 418.090 | 96.207 | 96.207 | 0 |
| small | 11 | 22 | 3.616 | 680 | 201.579 | 42.485 | 42.485 | 0 |
| **Total** | 139 | 295 | 67.826 | 16.815 | 7.281.569 | 467.277 | 366.953 | 100.324 |

## Decisions taken

Three: no stop for the wording the issue wanted confirmed; keeping the three `sdd/` files that repeated the list in scope; and the structural change that leaves `squad/maintainer.md` as the one statement of the visible surfaces. The maintainer may want to see the second-order effect of naming the whole Playground page: styling and the framework's loading and error screens, which the Playground spec lists as non-goals, now count as visible too.

## Suggestions

- A list repeated across process files drifted twice in one run (a missed copy, then a narrower owner than its copies). The *Architecture findings* rule on one statement per rule caught it only at the audit; an implementer in the tooling lane could search for repetitions of the text it changes before its first pass.
- In the tooling lane a diff of only Markdown still runs the full default test set (about 15 minutes); the architecture tests that read Markdown (link and note-reference checks) would cover it.
