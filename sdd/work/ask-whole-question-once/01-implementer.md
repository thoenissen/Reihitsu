Role: implementer
Commit: df83eb5 (the base of this change; the change is the commit that holds this handover)
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| sdd/asking-the-maintainer.md | New section *A batch asks the whole question at once* (principle, table, code blocks, example); its rule on waiting names the standing offer as the one exception | points 1, 2, 7 |
| squad/maintainer.md | *Ask unless an example decides it* gains two ways a question is resolved (standing offer, sister rule); batching paragraph gains the table check and the wording of a new rule; new section *The standing offer*; escalation 3 and two bullets no longer depend on the label | points 4 to 7 |
| sdd/policy.md | *Issue intake*: everything in an issue is agent text; the label carries no weight; no binding goals | point 5 |
| squad/roles/skeptic.md | *Table check* run, questions 13 and 14, handover section *Question tables*; question 8 for every issue | points 3, 5 |
| squad/roles/spec-author.md | Shape questions as principle and table; texts and sister rule of a new rule; decisions that only an issue reports settle nothing | points 1, 2, 4 to 6 |
| squad/lead.md | Sections 1, 3, 4, 5, 8, *Follow-ups* apply the rules above | all |
| squad/README.md, squad/lanes.md, squad/roles/issue-manager.md | Same rules where they are repeated or relied on | points 3, 5, 7 |
| sdd/README.md, sdd/templates/follow-up-issue.md, .claude/commands/coordinator.md, .claude/commands/triage.md | Places that gave issue text or the label more weight | point 5 |
| sdd/changes/2027-01/squad-asks-the-whole-question-once.md | New process change doc, `Accepted` because it lists no visible output change | decision 1 |

## Policy owners
`rg "agent-filed|binding|clarification|sister|standing offer" squad sdd .claude AGENTS.md CLAUDE.md`, without notes and change docs:
- weight of issue text and the label: sdd/policy.md, *Issue intake*; pointers in squad/README.md, squad/lead.md, squad/roles/*, sdd/templates/follow-up-issue.md, .claude/commands/coordinator.md
- when a question is resolved, sister rule, standing offer: squad/maintainer.md
- form of a batch: sdd/asking-the-maintainer.md
- table check: squad/roles/skeptic.md

## Production diff size
None; no path under src changes.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project architecture`: Passed! Failed: 0, Passed: 375, Skipped: 0.
- `scripts/lane-check.sh tooling --head worktree`: LANE CHECK: confirmed — claimed tooling, diff needs tooling

## Disputed tests or scope
Points of the issue that met another rule, and how the text settles each:
1. Point 3 against the first batch: a shape question is asked before the skeptic's place in the lane, so its table would go out unchecked. The skeptic now runs a short table check first, which adds one spawn to runs with a shape question; the issue also expects fewer re-spawns.
2. Point 2 against the C# form of output questions: a table cell holds no multi-line code. Cells name the output, and code blocks follow per row number.
3. Point 7 as written covers escalations 4, 6, 9, and 11 once the maintainer accepts the offer, so the lead could then add a suppression (6) or build a structure of more than about 100 lines (9) on its own recommendation. Decided by the lead: the scope stays, and the offer's text names in plain words what it covers beyond output questions, next to what is still asked. squad/maintainer.md (text and *What it covers*) and the change doc say so.
4. Point 7 does not say what happens to unclear answers and rules the maintainer states. They are still asked back.
5. Point 5 reaches further than the label: decisions the coordinator posts as issue comments, and an answer to escalation 10 carried by a follow-up issue, are proposals to the next run, which asks again when a visible output is in question. This can add questions.

## Architecture findings
_None._

## Follow-up candidates
_None._
