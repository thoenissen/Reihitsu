# squad-read-cost

| | |
|---|---|
| Date | 2026-11-28 |
| Run | issues #2005, #2007, #2008 |
| Pull request | #2010 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | 8 | The prompt named #2005–#2008; #2006 (`scripts/usage.sh`) shares no mechanism with the three doc issues — split? | B: #2005, #2007, #2008 in this run; #2006 in its own run (started in another session) | Yes |
| 2 | 8 (follow-up) | Which of the two runs to start in this session | The docs run | – |

## Cost

- Stops: one escalation 8 before the claim (two short questions). No output-question batch: the tooling lane changed no visible output.
- Repair rounds: two. Round 1 (spec checker): a stale anchor in `squad/notes/README.md`, missed because the link test skipped the whole notes folder. Round 2 (first audit, 13 findings): three architecture findings of one class (a rule stated in more than one place — duplicated assembly bullets, three private copies of the temporary-folder rule, a restated refuse-at-repeat trigger), the moved instructions falling into the text lane-check category, a missing process change doc, and small text contradictions. The repair audit passed with one text cleanup.
- Repeat spawns: test implementer ×3, implementer ×3, cleaner ×3, spec checker ×3, auditor ×2, spec author ×2. The first implementer and the first auditor were the most expensive spawns (largest context growth, about 160k each): moving ~60k characters of instruction text and auditing it line by line.

## Usage

Session `7656e2db-61ea-5869-9796-b25276ce3261`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 16 | 66 | 164 | 30.412 | 4.906 | 8.198.722 | 172.213 | 109.964 |
| test-implementer | 1 | addd2f4f8bc02fbd8 | Test implementer: squad-read-cost | large | medium | 1 | 39 | 78 | 30.963 | 6.834 | 2.653.974 | 94.388 | 75.936 |
| implementer | 1 | aaa625c20b02a2a5b | Implementer: squad-read-cost | large | medium | 1 | 63 | 126 | 65.932 | 27.671 | 7.864.684 | 184.091 | 165.504 |
| cleaner | 1 | af7d56949b5565ff1 | Cleaner: squad-read-cost | medium | low | 1 | 6 | 12 | 1.659 | 87 | 162.544 | 35.723 | 11.636 |
| spec-checker | 1 | a863f8bcbb513b815 | Spec checker: squad-read-cost | medium | medium | 1 | 8 | 16 | 3.902 | 669 | 267.999 | 46.365 | 22.707 |
| test-implementer | 2 | a0e85086e30c4abbc | Test implementer repair: links | large | medium | 1 | 9 | 18 | 5.578 | 531 | 320.942 | 42.812 | 24.326 |
| implementer | 2 | a89259a79fbdadc95 | Implementer repair: notes link | large | medium | 1 | 7 | 14 | 2.150 | 0 | 194.187 | 28.618 | 10.300 |
| cleaner | 2 | a29cc8e134e68cae4 | Cleaner repair: squad-read-cost | medium | low | 1 | 5 | 10 | 1.386 | 0 | 117.807 | 32.076 | 8.034 |
| spec-checker | 2 | a94961aaed4eea948 | Spec checker repair round | medium | medium | 1 | 5 | 10 | 1.785 | 0 | 119.565 | 34.068 | 10.430 |
| auditor | 1 | a1045365d807aff98 | Auditor: squad-read-cost | large | high | 1 | 63 | 126 | 45.441 | 22.034 | 7.283.803 | 182.290 | 158.060 |
| test-implementer | 3 | a4419025f28044b1b | Test implementer repair 2 | large | medium | 1 | 36 | 72 | 31.371 | 8.597 | 2.797.983 | 109.771 | 84.817 |
| implementer | 3 | ae525612d3e5fa596 | Implementer repair 2 | large | medium | 1 | 31 | 62 | 16.775 | 3.462 | 2.149.992 | 87.847 | 69.365 |
| spec-author | 1 | a3a6444d461967b81 | Spec author: process change doc | large | medium | 2 | 16 | 34 | 9.205 | 1.488 | 1.018.953 | 78.889 | 60.436 |
| cleaner | 3 | ac5fc60d981145577 | Cleaner repair 2 | medium | low | 1 | 6 | 12 | 1.350 | 0 | 145.504 | 31.425 | 7.368 |
| spec-checker | 3 | a597656d50b995067 | Spec checker repair 2 | medium | medium | 1 | 9 | 18 | 4.162 | 567 | 329.286 | 59.376 | 35.712 |
| auditor | 2 | a40d3995e6c75db77 | Auditor repair 2 | large | high | 1 | 35 | 70 | 24.080 | 11.195 | 2.926.642 | 131.921 | 107.659 |
| spec-author | 2 | a3909f7596f4004d6 | Spec author text cleanup #14 | large | medium | 1 | 7 | 14 | 2.304 | 196 | 208.160 | 40.782 | 16.104 |
| validator | 1 | a53deb36e2961e1e5 | Validator: squad-read-cost | small | low | 1 | 12 | 24 | 4.362 | 617 | 331.263 | 71.346 | 14.459 |
| issue-manager | 1 | a2e8130a48233f166 | Issue manager: follow-ups | medium | medium | 1 | 5 | 10 | 3.331 | 344 | 163.201 | 52.283 | 24.773 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write |
|---|---|---|---|---|---|---|
| large | 372 | 778 | 264.211 | 86.914 | 35.618.042 | 1.153.622 |
| medium | 44 | 88 | 17.575 | 1.667 | 1.305.906 | 291.316 |
| small | 12 | 24 | 4.362 | 617 | 331.263 | 71.346 |
| **Total** | 428 | 890 | 286.148 | 89.198 | 37.255.211 | 1.516.284 |

## Decisions taken

17. The one a reviewer may want to see: the three moved agent-instruction files (`sdd/policy.md`, `sdd/asking-the-maintainer.md`, `sdd/formatter-architecture.md`) are classified as tooling in the lane check, so an edit to them keeps the review it had while the text was in `AGENTS.md`.

## Suggestions

- A move of rule text should be checked for duplicates and for its lane-check category before the first audit: both round-2 classes (one rule in several places; text moved from a tooling path to a text path) were mechanical and visible from the diff alone.
