# Lead — line-breaks-clarifications

- Issues: thoenissen/Reihitsu#1291 (`agent-filed`), thoenissen/Reihitsu#2099 (`agent-filed`) — both goals are proposals.
- Slug: `line-breaks-clarifications`
- Branch: `claude/eloquent-hamilton-a31fu4` (session-designated); draft PR thoenissen/Reihitsu#2126.
- Lane: **tests**.
  - #2099: its "Done when" asks for the covering test to carry the requirement's tag. The tag is the compiled `[Requirement("...")]` attribute, so the change touches a test path; the run is claimed as tests from the start (`lead.md`, section 3).
  - #1291: spec text only on its own (docs), which the tests lane admits; it shares the lane and the spec file (`sdd/specs/formatter/line-breaks.md`) with #2099.
- Roles run: spec author → skeptic → test implementer → cleaner → spec checker → validator. Skipped by the lane: implementer, auditor (no production change in the tests lane).

## Maintainer clarifications

- Triage 2026-12-05 (maintainer decision recorded on both issues): milestone 1.7.0, both issues in one run, same spec file. The comment calls it a "docs run"; the lane is set by the diff (see above).
- #1291: the issue text and its later comments carry the agent footer, so they are proposals. They report that the struct-equality part is already stated in `sdd/specs/shared/struct-equality.md` and that only FMT-BREAK-018 (still says RH5308 reports the same shapes) and FMT-BREAK-021 (no P11 statement for what the formatter does beyond RH5304) remain. The run verifies this.
- #2099: proposes that the closing sentence of FMT-BREAK-041 about a joined gap ("the construct around it is then laid out by the requirements that lay it out when it is written on one line") names what it applies to, and that a surrounding collection written over several lines keeps its lines (FMT-BREAK-022); the issue asks that the before/after be confirmed with `scripts/format.sh` on `main`.

## Maintainer answers

- Batch 2 (skeptic 02, all shape): Q1 formatter-inserted line break inside an element (collection / complex element initializer; with neighbour Q4 conditional), Q2 FMT-BREAK-056 type/name join inside a collection or list pattern, Q3 confirm batch-1 answer for thoenissen/Reihitsu#2061 inputs (option labels as the skeptic drafted; #2061's own labels are inverted): answered "as recommended" = **1A, 2A, 3A, 4A**.
  - 1A: a line break the formatter itself writes inside an element (e.g. `[new D { X = 1 }]`, `[() => { return 1; }]`) counts like an authored one; the collection (and a complex element initializer) goes one element per line — today's output.
  - 2A: the FMT-BREAK-056 join (declaration type/name, `[Ov(out int⏎z), 2]`, `q is [var⏎y, 2]`) follows the same rule as every other join: one element per line. Today's output is one line, so this needs a production fix outside the tests lane → follow-up bug.
  - 3A: batch-1 answer confirmed for thoenissen/Reihitsu#2061's inputs (`[x⏎+= 1, y]`, `[Ov(out⏎var z), y]`, `[e.⏎B, y]`): one element per line, today's output; #2061's recommendation is not taken.
  - 4A (neighbour asked by the lead): `i > 0 ? new D { X = 1 } : null` — a line break the formatter writes inside a branch counts; the conditional goes one branch per line — today's output.
- Batch 1 (shape question from 01-spec-author, #2099 Q1: collection expressions and patterns judged on lines as written vs after this phase's joins): answered **A** — a collection expression or pattern is judged on the lines as written; today's output stays (`[` on the `=` line, one element per line); the spec states it once for every FMT-BREAK-022 construct and every gap this phase joins inside one (`=>`, `not`, `or`, cast, `new`).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane for a run the triage comment calls "docs" | tests | The requirement tag #2099 asks for is a compiled attribute in a test file | Lane is internal | claim |
| 2 | Skeptic | #1291: FMT-BREAK-018 `Why:` overclaims ("contains a nested conditional") | Narrow to the normative sentence's "a nested conditional in a branch" | Skeptic showed four one-line shapes that stay on one line | Spec wording only; output unchanged | pending |
| 3 | Skeptic | #1291 goals: update `requirement-ids.txt`; struct-equality wording | Dropped (no ID added; struct-equality already stated) | Already met / not needed | Nothing visible changes | n/a |
| 4 | Skeptic | #2099 internal choices: limit FMT-BREAK-022 sentence to line breaks a join removes and name the joins; drop the "other side" sentence (FMT-BREAK-012/018/039/046 own it); drop FMT-BREAK-017 from the joins; FMT-BREAK-041 refers to FMT-BREAK-022; correct FMT-BREAK-022 `Why:` "RH5305 and RH5306 report the same shapes" | Take all, subject to batch-2 answers | Skeptic's evidence; one statement per rule | Spec wording only | pending |
| 5 | Skeptic | Architecture finding (spec only): which line breaks count stated in FMT-BREAK-039, -040, -053, -022, -041 | Change structure in this run: FMT-BREAK-022 owns the statement for collection expressions and patterns; the others refer to it instead of restating | Within the spec the run changes; the maintainer asked for one statement | Spec wording only | pending |
| 6 | Skeptic | #2099 covering-test goal already met by the FMT-BREAK-041 tag | Test implementer writes a test tagged FMT-BREAK-022 from the new example | It is the meaningful covering test of the stated principle | Pins today's output | 0d899c17 |
| 7 | Spec author 03 | Change doc for 1A/3A/4A and the wording changes | None | Today's output is kept; 2A is a bug against `main`'s FMT-BREAK-022 (already required one element per line for a construct written over several lines) | No visible output changes in this run | 43438fdd |
| 8 | Spec author 03 | Skeptic re-run on the amended spec | Not run; spec checker verifies the final spec | Amendment carries out the skeptic's own findings and the maintainer's answers | Spec wording only | n/a |
| 9 | Spec author 03 | Tests for the FMT-BREAK-056 collection case (2A) and the nested-conditional idempotency case | Not tested in this run; both are follow-up bugs whose reproductions tag FMT-BREAK-022 | Both fail on today's code; no production change in the tests lane | Follow-ups carry them | n/a |

## Follow-up candidates

- RH5308-001 does not state that a one-line conditional containing a nested conditional is not reported (analyzer does not report it); spec wording only, `sdd/specs/analyzer/RH5308.md` — 01-spec-author.
- (Now asked in batch 2 Q1, no longer a follow-up) FMT-BREAK-022 vs `[() => { return 1; }]` becomes one element per line because the lambda block's braces and statement get their own lines (FMT-BREAK-002, FMT-BREAK-006); the two requirements conflict for this input. Readings and C# in 01-spec-author (#2099 section); spec author recommends A (today's output) — 01-spec-author.

## Worklist / next step

- Done: spec author 01 (addc0d57): #1291 spec written; #2099 shape question.
- Lane check after 01: confirmed (claimed tests, diff needs docs).
- Batch 1 answered (A). Spec author continued: #2099 spec written (117a5dff).
- Lane check after 01 amendment: confirmed.
- Done: skeptic 02 (07062155): #1291 proceed narrower; #2099 output questions (batch 2).
- Batch 2 answered (1A 2A 3A 4A).
- Done: spec author 03 (43438fdd): both spec written; lane check confirmed.
- No output question open before the test implementer.
- Done: test implementer 04 (0d899c17): 7 tests in `LineBreakRequirementTests.cs`, all green; no new follow-ups.
- Done: cleaner 05 (e0fcf22c): clean, Release build 0 warnings.
- Done: spec checker 06 (0ddf0366): consistent, no findings.
- Next: validator (07) and issue manager (08) in parallel; then publish.

## Follow-up candidates (from 02-skeptic)

- **bug, safety rail on `main`**: second pass changes output (FMT-PIPE-004) for a one-line nested conditional inside an argument list, parameter list, attribute argument list, collection expression, complex element initializer, e.g. `N(b ? 1 : c ? 2 : 3, 4)`; not in array/collection initializers, tuples, bracketed argument lists. Needs a production fix — 02-skeptic.
- **bug** (from batch-2 answer 2A): a collection expression or list pattern whose only line break is the FMT-BREAK-056 gap (`[Ov(out int⏎z), 2]`, `q is [var⏎y, 2]`) ends on one line; the maintainer chose one element per line — lead, batch 2.
- thoenissen/Reihitsu#2061: the maintainer answered its question with today's output kept (batch-1 answer A, confirmed in batch 2 as 3A); extend #2061 with that answer so it can be closed — lead, batch 2.
- Unchecked `Why:` lines claiming a rule "reports the same shape(s)": `line-breaks.md` lines 567, 778, 1315, 1872, 2794, 2898, 3079, 3184, `structural-transforms.md` line 31 — 02-skeptic.

## Issue manager (08)

- thoenissen/Reihitsu#2127 (bug: FMT-PIPE-004 nested conditional second pass), thoenissen/Reihitsu#2128 (bug: FMT-BREAK-056 gap in collection / list pattern, answer 2A), thoenissen/Reihitsu#2129 (RH5308-001 wording), thoenissen/Reihitsu#2130 (unchecked "reports the same shape" `Why:` lines); thoenissen/Reihitsu#2061 extended with the maintainer's answer, left open.
