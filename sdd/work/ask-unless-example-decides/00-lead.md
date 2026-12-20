# Lead — ask-unless-example-decides

- Issue: thoenissen/Reihitsu#2346 — `agent-filed` (labels `maintenance`, `agent-filed`); goals are proposals. Filed by the process review of 2026-12-19, which files only proposals the maintainer accepted; item 1 is stated in the issue as the maintainer's rule.
- Branch: `claude/gallant-curie-3o5myr` (session-designated). Draft PR: thoenissen/Reihitsu#2349.
- Slug: `ask-unless-example-decides`.
- Intake check: text goal (tooling files). Read on `main` at 1b07ee5: `squad/maintainer.md` still has *Rare shapes are the lead's* (lead decides when no corpus file holds the shape); `squad/lead.md` section 3 has no rule to claim the behavior-change lane at intake for an issue that names an output question or a removal of something visible; `sdd/policy.md` *Special cases do not grow the source* still recommends withholding/leaving as written for a single construct rather than declaring unsupported. The goal does not hold yet — the run goes on.
- Lane: **tooling**. Reason: the issue changes only process files (`squad/**`, `sdd/policy.md`, `sdd/asking-the-maintainer.md`, `.claude/**`, `AGENTS.md`/`CLAUDE.md` if they point to the rule), which the lane-check table classifies as tooling.
- Roles run: implementer → spec checker → auditor → validator; issue manager only if follow-up candidates are marked `issue`.
- Roles skipped: spec author and skeptic (the tooling lane runs neither); test implementer (Markdown process files have no tests); cleaner (no C# or build file changes expected — re-check after the implementer).
- Maintainer clarifications: none (no issue comments).

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Implementer | Does "an unchanged requirement's example" mean an example only, or also a requirement statement that gives exactly one output? | Take the implementer's reading: an example, or a statement that gives exactly that one output for the case | Keeps the rule that a bug fix restoring an unchanged requirement puts nothing in question; the stricter reading would turn such bug fixes into output questions, which the issue does not ask for | Process text only; no surface of `squad/maintainer.md`, *What reaches the maintainer*, changes | 78ac648 |
| 2 | Audit 1 | Finding 1 (architecture finding, FC-015): the new paragraph and the *resolved* paragraph of `squad/maintainer.md` state when a question may go unasked differently | Change the structure in this run: one statement, in the *resolved* paragraph. Follow the issue's text: an unchanged requirement's example, a recorded maintainer answer, or an answered pattern whose reason gives exactly one output still resolves a question; what the three kinds (kept output contradicting an unchanged requirement's main statement, a case an issue names as an output question, a decision covering a whole class) rule out is the lead deciding them by its own judgment. The whole-class clause concerns output questions only; withholding a fix or leaving a construct as written for a rare input class stays as `sdd/policy.md`, *Code-fix coverage*, decides it | The issue's text lets examples decide; one rule, one statement | Process text only | e794e58 |
| 3 | Audit 1 | Finding 2: the intake rule widens docs- and wording-lane issues too | Limit it to issues the lead would otherwise claim as tests, bug fix, or tooling; docs and wording issues keep their lane. Also avoid the word "narrow" for the later lane correction, since `squad/repairs.md` uses narrowing for another thing | The issue's evidence comes only from those lanes; docs and wording lanes already run the spec author over every path | Process text only | e794e58 |
| 4 | Audit 1 | Finding 3: broken anchor in the new paragraph | Repair | — | Process text only | e794e58 |
| 5 | Audit 1 | Hint: a several-issue bug-fix batch with one issue naming an output question would now need a split (escalation 8) | Accept as the consequence of the rule; no change | Such a batch claims behavior change as a whole when the lead widens it; the split question is cheap | Process text only | — |

## Follow-up candidates

None.

## State

- Audited SHA: 1eeaf34 (audit 1: findings)
- Open worklist: repair round 1 done by implementer (e794e58, handover 1b2cddf); spec checker and auditor on the repair next.
- Last step: spec checker consistent (e8dd4ba); main up to date; Release build green.
- Next: spec checker, then auditor on the repair, then validator.
