# Lead — rh3005-swapped-operand-layout

- Issue: thoenissen/Reihitsu#2253 — RH3005 swapped operand keeps its multi-line layout as the formatter lays it out. Labels: `bug`, `analyzer`, `agent-filed` (goals are proposals). Milestone triage comment is agent text, no maintainer clarification.
- Slug: `rh3005-swapped-operand-layout`
- Branch: `claude/bold-ramanujan-0ir6zd` (session-designated). Draft PR: #2282.
- Lane: **bug fix** — reported observed-versus-expected difference against the unchanged requirement SHARED-FIX-007 (`sdd/specs/shared/code-fixes.md`).
- Roles: skeptic → test implementer (reproduction + matrix) → implementer → cleaner → spec checker → auditor → validator. Spec author only if a clarification is needed.

## Intake check

`scripts/apply-fix.sh RH3005` on main (dc12bb4), fixture `var b7 = 1 < Get(x,\n _a);` with `_a` aligned under `x`: under LF and CRLF the fix yields `var b7 = Get(x,` / `_a) > 1;` with `_a` left at its old column (4 columns right of the new anchor). Goal does not hold yet — run goes on.

## Maintainer answers

- OQ1 (RH3005, code inside swapped operands): **A** — each operand keeps its own code and moves as one piece; only its later lines' columns follow its first token (e.g. `0 < Get( x,_a )` → `Get( x,_a ) > 0`, `0 < Run(() => { return 1; })` → `Run(() => { return 1; }) > 0` unchanged inside; multi-line `1 < Get(x,⏎ _a)` → `Get(x,⏎ _a) > 1` with `_a` aligned under `x`).

- OQ2 (RH3005, F03: line break inside an operand that formatting joins, `0 < Get(⏎x,⏎_a)`): **A** — join as SHARED-FIX-013 / layout-only mode does: `Get(x,⏎_a) > 0` with `_a` under `x`. RH3005-009 as committed (bdbbce3) stands.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Issue goals (agent-filed): "Required output" names only the right operand's continuation line; "Done when" checks only RH5203 | Widen to every later line of either operand; done-when = formatting the result changes nothing in the swapped comparison, LF/CRLF, single fix and Fix All; drop the "007 may not cover swapped operands" reading | Skeptic 01: SHARED-FIX-007 covers the replaced node; RH5203 covers only argument lists | Unchanged SHARED-FIX-007 demands the wider output | — |
| 2 | skeptic | Fix shifts later lines by its own computed amount vs. reading the formatter's result | Read the formatter's result (`FormatNodeInDocumentAsync`), no column prediction | FC-044; avoids rebuilding the moved-line classification | Internal mechanism | — |
| 3 | skeptic | Formatting through the formatter makes SHARED-FIX-011 withhold every RH3005 fix in a document with a syntax error | Accept; name it in PR review notes | Unchanged SHARED-FIX-011 demands it | Demanded by an unchanged requirement | — |
| 4 | skeptic | Withhold the fix for multi-line operands instead | No | Code people commonly write; refusing would be a maintainer question and the fix is cheap | Not taken | — |
| 6 | spec author | Change doc for RH3005-009? | None: single-line output unchanged, multi-line output demanded by SHARED-FIX-007, construct/parts as answer OQ1 chose | 02-spec-author.md | Covered by OQ1 and SHARED-FIX-007 | bdbbce3 |
| 5 | skeptic | Line break between operand and operator joined today (C01-C03) | Keep the join, pin with C02/C03 | Formatting keeps the joined line, so 007 holds there | Unchanged output | — |

## Follow-up candidates

- Same SHARED-FIX-007 class in other fixes that call no formatter: RH3105 (removing `this.`), RH3001 (`!(…)` → `(…) == false`), RH3002 (removing parentheses) observed on main; RH3101, RH3104, RH3106, RH3204, RH3006 likely. One agent-filed bug issue. (01-skeptic.md)

## State

- Last step: skeptic (01-skeptic.md, verdict output question).
- Answered: output question 1 = A. Was: output question 1 (A: operands keep their own code, layout-only mode + SHARED-FIX-013 in RH3005 spec; B: format the whole swapped comparison) asked to maintainer. Lane stays bug fix under B; A needs an RH3005 spec change (spec author clarification — lane-check decides).
- Spec author done (02, RH3005-009, bdbbce3). OQ2 answered A.
- Test implementer done (03, d49a652): reproduced; 61 failing runs for intended reasons.
- Next: implementer.
