# Lead — playground-visible-surface

- Issue: thoenissen/Reihitsu#2217 — `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/dreamy-carson-xtu336` (designated by the session). Draft PR: thoenissen/Reihitsu#2260.
- Slug: `playground-visible-surface`.
- Maintainer clarifications: the only comment is a triage comment carrying the agent footer (milestone 1.8.0, own run); it is agent text, not a clarification.

## Intake check

Text goal, read on `main` (c20d397): `squad/maintainer.md` lists the visible surfaces (formatter output, diagnostics, code-fix results, rule pages, CLI behavior) and does not name the Playground page, although `sdd/specs/playground/playground.md` specifies the page's user-visible behavior. The goal does not hold yet; the run goes on.

## Lane

`tooling`. The issue changes agent-process files under `squad/` (and possibly the agent instructions under `sdd/` the lane-check table classifies as tooling, and text under `sdd/`); the lane-check table classifies `squad/**` as tooling.

Roles: implementer (writes the files) → spec checker → auditor → validator.
Skipped: spec author and skeptic (the tooling lane runs neither); test implementer (the changed files are process Markdown, no tool with tests changes); cleaner (no C# file and no file the build reads changes).

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | The issue says the list's wording is the maintainer's to confirm. Ask before implementing? | No stop; the lead decides the wording and the PR's `Review notes` state the new list so the maintainer can overrule it in review. | Process wording is internal (`squad/maintainer.md`: everything but the listed end-user surfaces is internal); the issue is `agent-filed`, so this goal is a proposal. | The change edits agent-process text; no formatter, diagnostic, code-fix, rule-page, CLI, or Playground output changes. | — |
| 2 | Implementer | The implementer also named the Playground page in three `sdd/` files outside `squad/` (`sdd/asking-the-maintainer.md`, `sdd/README.md`, `sdd/templates/change.md`). Keep them? | Keep. | The issue's "Done when" asks for the page wherever the list appears; these three repeat it, and leaving them would let the statements drift. The lane check still confirms tooling. | Agent-process and template text only. | 4fdb1af |

## Follow-up candidates

None yet.

## Worklist / next step

- Implementer done (01-implementer.md, verdict tests pass). LANE CHECK: confirmed — claimed tooling, diff needs tooling.
- Spec checker: findings (1) — 02-spec-checker.md. Repair round 1: finding 1 (same requirement) to the implementer, fresh agent.
- Next: implementer repair, then spec checker and auditor.
