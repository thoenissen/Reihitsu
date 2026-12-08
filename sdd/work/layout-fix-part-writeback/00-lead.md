# Lead — layout-fix-part-writeback

- Issue: thoenissen/Reihitsu#1774 — `agent-filed` (goals, "Done when", target behavior, and the prescribed shared write-back step are proposals). Milestone 1.8.0.
- Slug: `layout-fix-part-writeback`
- Branch: `claude/dazzling-curie-b6hxr9` (designated by the session)
- Draft PR: thoenissen/Reihitsu#2169
- Lane: behavior-change — requested changed code-fix results (the parts inside a reported construct keep their own code) for RH5101, RH5102, RH5303–RH5308, RH5403, RH5404, RH5417; production paths plus a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Intake check (main f487f27d)

Ran `scripts/apply-fix.sh` on RH5101 and RH5403 fixtures (LF and CRLF). The goal does not hold yet: RH5101 turns the argument `1+2` into `1 + 2` and re-formats a lambda block argument (`int  y = x;` → `int y = x;`, blank line inserted between its two statements); RH5403 on `if (a > 0) { int  y = a; a++; }` writes `int y = a;` and inserts a blank line before `a++;`. The run goes on.

## Clarifications

- The only issue comment is agent text (footer): it folds in the remainder of the closed thoenissen/Reihitsu#1605 — a layout-only mode for the node-level entry point — as the same partial write-back design this issue decides, together with the remainders of thoenissen/Reihitsu#1140 and thoenissen/Reihitsu#1684. No maintainer clarification exists.
- The issue text itself states that a shared write-back step is likely a new type of more than about 100 production lines, i.e. escalation 9 before it is built, and carries an open design question (A/B/C) about multi-line parts, which is an output question.

## Maintainer answers

- Batch 1, Q1 (shape question, multi-line part in RH5101/RH5102/RH5303–RH5308/RH5404 fixes): **A** — the part keeps its code, and its later lines move by as many columns as its first line. Consequences recorded with the question: a raw string moves with its first line; a line inside a verbatim string, multi-line comment, or disabled text keeps its column; a later line that cannot move far enough left withholds the fix (rare class).
- Batch 1, Q2 (escalation 9, the shared write-back step in the code-fix layer, likely a new type > ~100 lines): **A** — build it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author 01 | Nested constructs of the same rule (inner block / type body / argument list inside the reported one): ask, or follow the answered pattern? | Answered pattern of `fix-layout-scope.md` *Decisions* ("statements of a reported block and members of a reported type body keep their own shape"): after one outer fix the inner construct keeps its code and stays reported; Fix All corrects both in one application (SHARED-FIX-002 unchanged) | The answer's reason gives one output for the inner construct | Covered by a recorded maintainer answer; listed in the PR as a pattern-decided case | (spec draft) |
| 2 | spec author 01 | Escalation 10 for multi-line verbatim strings / comments / disabled text inside a part | Not raised: no shape to declare | Declaring it would refuse common files and delete no special case; the line keeps its column as on `main` | Nothing changes for those inputs | — |

## Follow-up candidates

- A part's own leading comments are still laid out by the formatter (e.g. `/// <summary>x</summary>` above a member in a body RH5404 reports spreads over three lines); keeping them is an output question for a change of its own — 02-spec-author.

## Worklist / next step

- 01-spec-author: verdict `shape question` (commit 5e4ff052). Batch 1 asked: Q1 multi-line part (A/B/C) + Q2 escalation 9 (shared write-back step).
- 02-spec-author: verdict `change doc written` (3af67046). Change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md`; new SHARED-FIX-013.
- Open output question for batch 2 (before test implementer): 02 Q1 — line break inside an argument that formatting would join (RH5102/RH5101), A keep break → one argument per line, B join as `main`. Not recorded as answered pattern: the answer's reason does not decide the list's re-layout.
- Next: skeptic (03).
