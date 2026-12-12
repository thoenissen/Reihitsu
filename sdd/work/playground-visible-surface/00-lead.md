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
| 3 | Audit 1 | Architecture finding (05-auditor.md): the visible-surface list is stated in `squad/maintainer.md` and repeated in five files, which already drifted twice in this run. Narrow fix, structural change, or follow-up? | Change the structure in this run: `squad/maintainer.md` stays the one statement of the list, and the five copies (`squad/roles/auditor.md`, `squad/roles/spec-author.md`, `sdd/asking-the-maintainer.md`, `sdd/README.md`, `sdd/templates/change.md`) refer to it instead of repeating it. Routed with finding #1 to a fresh implementer; does not use up a repair round. | A narrow fix would keep six statements of one rule (`findings.md`, *Architecture findings*); the change stays within files the run already changes, a few sentences, no type. | Agent-process text only. | 529b70d |

## Follow-up candidates

- Output-question form (`sdd/asking-the-maintainer.md`, *Output questions*; `spec-author.md:39`, `skeptic.md:86`) asks for C# blocks and has no shape for a surface that is not code — a Playground control or display state, a CLI exit code. Named by 05-auditor.md as a hint.

## Worklist / next step

- Implementer done (01-implementer.md, verdict tests pass). LANE CHECK: confirmed — claimed tooling, diff needs tooling.
- Spec checker: findings (1) — 02-spec-checker.md. Repair round 1: finding 1 (same requirement) to the implementer, fresh agent.
- Implementer repair done (03-implementer.md); spec checker consistent (04-spec-checker.md). Build green at 2e6db02; origin/main c20d397.
- Audit 1 (05-auditor.md, at 2e6db02): findings — #1 high, same requirement: `squad/maintainer.md:10` qualifies the Playground entry with a list that reads as complete and leaves out page text, controls, layout (the issue's own example). Plus architecture finding (decision 3).
- Repair round 2: finding #1 and decision 3 to a fresh implementer.
- Repair round 2 done (06-implementer.md, 529b70d). The Playground entry includes styling and the loading and error screens (the spec's non-goals); kept, and named in Review notes so the maintainer can narrow it.
- Spec checker consistent (07-spec-checker.md). Merged origin/main dbf08c7 (no overlap); build green.
- Audit 2 (08-auditor.md) PASS. Audited SHA: b4bcdb61e101ac5383a2cfdf23746d2574494bc9.
- Issue manager: follow-up filed as thoenissen/Reihitsu#2264 (10-issue-manager.md).
- Next: validator result, then publish.
