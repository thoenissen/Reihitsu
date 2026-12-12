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
| 7 | implementer | Architecture finding (04): two classifiers of which lines of moved code move — Core `TryShiftWrappedLines` (the fix's pre-shift) and the formatter's layout-only `KeptPartLayout` walk | Fix narrowly (keep the pre-shift), no structural change in this run; file the structural change (layout-only mode accepts a part's original first-token column so fixes need not pre-shift) as a follow-up. Settle the one untested candidate cell (non-raw hole line nested inside a raw string in a multi-line operand) with a test; if the two disagree there, withhold the fix for that rare class | No disagreement shown (string cells A09–A11, J01, B02, B03 pass); structural fix needs a new formatter public member outside the run's components; the candidate class is rare | Internal structure; a rare-class withholding puts nothing in question | — |
| 8 | implementer | Fallback for an operand whose later line would start left of column 0 has no test | Route to test implementer (fresh) together with decision 7's cell | Coverage gap of shipped behavior | Behavior follows FMT-PIPE-035 | — |
| 9 | test implementer 05 | Two failing classes: (a) left operand behind a right operand that takes the cannot-keep-its-lines fallback lands where whole-document formatting would put it (formatter layout-only mode); (b) whitespace-only raw-string content line that would start left of column 0 is emptied by the pre-shift, so the fallback is not detected (the two classifiers disagree) | Refuse by the cause: withhold the RH3005 fix when a swapped operand moves left by more columns than the whitespace in front of one of its later lines (any line after its first, whitespace-only lines counted by their whitespace, empty lines not counted) — i.e. whenever an operand cannot keep its lines. The fallback path is deleted. A line landing exactly in column 0 stays offered | Rare input class: a later line of an operand within a few columns of column 0 inside a statement is code other layout rules report; refusing deletes the fallback and the classifier disagreement instead of modelling them (findings.md, Architecture findings; policy, Code-fix coverage). Declaring a shape unsupported: not an option — deletes nothing in the formatter | Withholding for a rare class puts nothing in question; named in PR review notes | — |
| 10 | test implementer 05 | Formatter layout-only mode places a part behind a part that cannot keep its lines at the whole-document column (05 proposes a formatter follow-up) | Drop: after decision 9 no known caller reaches it | Policy, Supported inputs | — | — |
| 11 | spec author 06 | Column-0 boundary leaves the left-operand-behind-unkept-right-operand case offered (other mode still reached, formatter writes col 26 not 14) | Option (b): withhold whenever an operand cannot keep its lines — a moving later line would start left of the indentation of the line the comparison starts on (FMT-PIPE-035's own condition). RH3005 never reaches the other mode; decision 10 holds. Confirm 06's choices: only lines that move (FMT-PIPE-035 classification) count; measured by the operand's first-token shift | Refuse by cause, not cells; the class is rare (later lines of an operand at or within a shift of the statement's indentation, a layout Reihitsu's formatter does not write, inside a Yoda condition) | Withholding for a rare class | — |
| 12 | spec author 06 | Test file exceeds RH2111 3000-line limit (3189) | Test implementer splits the RH3005 test class | Build must be green | Tests only | — |
| 13 | test implementer 07 | Test for a block comment that starts the comparison's line (measure from first token or comment) | No test | Rare input class (code behind a comment on its line); the measure is FMT-PIPE-035's own | Tests only | — |
| 14 | auditor 11 (#1, architecture finding) | The RH3005-010 guard re-decides the formatter's "cannot keep its lines" on the code before the joins; a left operand behind a right operand that spans lines still reaches the other mode (g1, f4, f6), repeating decision 9's class (a) | Refuse the class by its cause, with a cheap node check: withhold the fix when both operands span lines (the left operand's place depends on where the right operand ends after joins the fix cannot see; FC-044, do not model joins). This also withholds f7 (both canonical), accepted as over-refusal of a rare class. Keep RH3005-010's indentation condition. f1/f3 (right operand laid out by the formatter itself; SHARED-FIX-007 holds) stay offered; the spec text (RH3005-009 "keeps its offset", RH3005-010 *Why* "never in another way") is corrected to match | Both operands spanning lines in a Yoda comparison is rare (a constant-like left operand rarely spans lines); refusing ends the loop instead of modelling joins. Declaring a shape unsupported: not an option, it would delete nothing | Withholding for a rare class | — |
| 15 | auditor 11 (#2) | `MovesWithWrappedCode` summary lists only RH7004 and RH3004 as callers | Cleaner adds RH3005 | Comment accuracy | Comment only | — |
| 16 | auditor 11 | Formatter follow-up (layout-only mode places target tokens behind a kept part inside an other-mode part at the whole-document column) | Drop again: after decision 14 RH3005 no longer reaches it, and no other caller is known to | Policy, Supported inputs | — | — |
| 17 | auditor 17 | Findings #3 (missing exact test: left operand keeps code when right operand is laid out by the formatter) and #4 (RH3005-011 refers to `b3` of RH3005-009 ambiguously) | Repair round 2: #3 → test implementer, #4 → spec author, in parallel; then cleaner, spec checker, auditor (repair only) | Same requirement / PR-introduced; neither repeats a class | Behavior already holds; text only | — |
| 18 | publish | RH3004's private one-line `GetColumn` candidate | Drop: cosmetic, no defect, not worth an issue | — | — | — |
| 5 | skeptic | Line break between operand and operator joined today (C01-C03) | Keep the join, pin with C02/C03 | Formatting keeps the joined line, so 007 holds there | Unchanged output | — |

## Follow-up candidates

- Tooling: `src/Reihitsu.Tooling/FixtureRunner.cs` requests fix actions only for the first diagnostic of a fixture, so `scripts/apply-fix.sh` reports `no-fix-offered` when the first diagnostic's fix is withheld though a later one is fixable. (17-auditor.md)
- Structural: the layout-only mode (FMT-PIPE-035) measures a part's shift from where its first token stands in the document it receives, so RH3005 pre-shifts operand lines with Core `TryShiftWrappedLines`, a second classifier of moving lines beside `KeptPartLayout`. Candidate: let the layout-only mode take a part's original first-token column. (04-implementer.md)
- ~~RH3004 keeps a private one-line `GetColumn`~~ dropped (decision 18).
- Same SHARED-FIX-007 class in other fixes that call no formatter: RH3105 (removing `this.`), RH3001 (`!(…)` → `(…) == false`), RH3002 (removing parentheses) observed on main; RH3101, RH3104, RH3106, RH3204, RH3006 likely. One agent-filed bug issue. (01-skeptic.md)

## State

- Last step: skeptic (01-skeptic.md, verdict output question).
- Answered: output question 1 = A. Was: output question 1 (A: operands keep their own code, layout-only mode + SHARED-FIX-013 in RH3005 spec; B: format the whole swapped comparison) asked to maintainer. Lane stays bug fix under B; A needs an RH3005 spec change (spec author clarification — lane-check decides).
- Spec author done (02, RH3005-009, bdbbce3). OQ2 answered A.
- Test implementer done (03, d49a652): reproduced; 61 failing runs for intended reasons.
- Implementer done (04, 84496e4): all tests pass.
- Test implementer 05 done (99d387b): decision 7 cell passes; failures per decision 9.
- Spec author 06 done (be93edd, 2bdd907: RH3005-010 per decision 11).
- Test implementer 07 done (296d624): class split; 22 runs fail only because withholding is not built.
- Implementer 08 done (45ba98e): all RH3005 tests pass; fallback deleted.
- Cleaner 09 done (clean, no changes).
- Spec checker 10: consistent. main up to date (dc12bb4), build green.
- Auditor 11 (9af9980, audited 6468f71): findings #1 (decision 14), #2 (decision 15).
- Follow-ups filed: #2293 (tooling FixtureRunner), #2294 (layout-only mode original column), #2295 (SHARED-FIX-007 in RH3105/RH3001/RH3002).
- Audit 22 (528260e): PASS. Audited SHA: dc15f694c857cb17b2f36aab64645685d98375d6. Next: validator + issue manager → note → publish.
- Audit 17 (ff591f0, audited 34132a7): #1, #2 closed; #3, #4 open → repair round 2: spec author 19 (b3cd989), test implementer 18 (40fcd82) done → cleaner → spec checker → auditor (repair only) → validator.
- Repair round 1: spec author 12 done (f7c69f6, RH3005-011; f3 also withheld since both operands span lines) → test implementer 13 done (20ea932; 10 tests fail only for RH3005-011) → implementer 14 done (3ea20cb; 199/199) → cleaner 15 done (426acdc, clean, #2 fixed) → spec checker 16 consistent → auditor (repair only) → validator.
