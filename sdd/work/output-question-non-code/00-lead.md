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
| 1 | implementer | `sdd/README.md` *Open questions* repeats the C#-only rule; the issue does not name it | Take in (adjacent fix) | Same rule in another place; leaving it would keep two statements that drift (one rule, several places) | Process text only; no visible surface | 01bddd2 |
| 2 | implementer | Follow-up candidate: `sdd/templates/follow-up-issue.md` *Spec bug* / *Clarification* forms hold only `csharp` blocks | Take in (adjacent fix), routed to the implementer | Same rule, a few lines of text in the run's component (the output-question form) and cheaper here than in its own run | Process text only; no visible surface | f5364e4 |
| 4 | auditor | Audit 05 passes with one Markdown-only finding (#1: C# input/output of a non-code case) and a wording hint (example 2's Before) | Route both to a fresh implementer as text cleanup; prove with verify-text-only against the audited SHA, no second audit | lead.md section 7: comment or documentation findings only | Process text only | 46cabdd |
| 3 | implementer | The CLI example's option A departs from the current CLI spec | Keep | An option of an example question proposes a change by nature, like the RH3202 example | Example text only | 01bddd2 |

## Follow-up candidates

- The rule for spec `Example:` blocks still says C# only (`sdd/README.md:55`, `squad/roles/spec-author.md:42`, `sdd/templates/spec.md:24`), while the CLI and Playground specs already use `shell` and `text` blocks — 05-auditor.md.
- (The implementer's candidate, the follow-up-issue template, was taken in as decision 2.)

## State

- Audited SHA: 7d5d4558e018da41177e4d93aba8f94fcb420556 (audit 05: pass with text finding).
- Text cleanup 06 (46cabdd): `TEXT-ONLY PROOF: PASS — base=7d5d455 head=worktree`; no second audit.
- Next: validator (07) and issue manager (08) in parallel, then note, delete sdd/work, publish.
