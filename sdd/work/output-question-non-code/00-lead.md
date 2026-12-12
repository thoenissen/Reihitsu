# Lead — output-question-non-code

- Issue: thoenissen/Reihitsu#2264 — "squad: the output-question form has a shape for a visible surface that is not code". Labels `maintenance`, `agent-filed`: its goals, "Done when", and the prescribed shape are proposals. Milestone 1.8.0.
- Maintainer clarifications: one triage comment carries the agent footer, so it is agent text, not a clarification (milestone 1.8.0, own run). None.
- Branch: `claude/serene-albattani-7jt7d7` (designated by the session). Draft PR: thoenissen/Reihitsu#2298.
- Slug: `output-question-non-code`.

## Intake check

Text goal, read on `main` (851157a): `sdd/asking-the-maintainer.md`, *Output questions*, items 2–4 require a `csharp` block for input, before, and after, with no shape for a surface that is not code; `squad/roles/spec-author.md` (step 1 and *Output questions* bullet, handover template) and `squad/roles/skeptic.md` (handover template, `Output questions`) ask for "as C#"/"in C#"; `sdd/templates/change.md` `Visible output changes` holds `csharp` blocks. The goal does not hold yet — the run goes on.

## Lane

**Tooling.** The issue changes only agent-instruction files: `sdd/asking-the-maintainer.md` and `squad/roles/*.md` are tooling by the lane-check table; `sdd/templates/change.md` is text, admitted by every lane. No production, wording, or test path; no change doc needed (process text, nothing on a visible surface changes).

Roles: implementer (writes the Markdown changes) → spec checker → auditor → validator.
Skipped: spec author and skeptic (not in the tooling lane); test implementer (no tool with tests is changed — Markdown only); cleaner (no C# file and no file the build reads changes).

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None._

## State

- Last step: claim, lane claimed.
- Next: implementer.
