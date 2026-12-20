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

## Follow-up candidates

None.

## State

- Audited SHA: —
- Open worklist: —
- Last step: implementer done (78ac648, handover 1ef1d7d); lane check confirmed tooling; cleaner skipped (no C# or build file changed).
- Next: spec checker.
