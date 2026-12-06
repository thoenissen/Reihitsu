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

- Batch 1 (shape question from 01-spec-author, #2099 Q1: collection expressions and patterns judged on lines as written vs after this phase's joins): answered **A** — a collection expression or pattern is judged on the lines as written; today's output stays (`[` on the `=` line, one element per line); the spec states it once for every FMT-BREAK-022 construct and every gap this phase joins inside one (`=>`, `not`, `or`, cast, `new`).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane for a run the triage comment calls "docs" | tests | The requirement tag #2099 asks for is a compiled attribute in a test file | Lane is internal | claim |

## Follow-up candidates

- RH5308-001 does not state that a one-line conditional containing a nested conditional is not reported (analyzer does not report it); spec wording only, `sdd/specs/analyzer/RH5308.md` — 01-spec-author.
- Output question outside the run: FMT-BREAK-022 says a collection written on one line stays on one line, but `[() => { return 1; }]` becomes one element per line because the lambda block's braces and statement get their own lines (FMT-BREAK-002, FMT-BREAK-006); the two requirements conflict for this input. Readings and C# in 01-spec-author (#2099 section); spec author recommends A (today's output) — 01-spec-author.

## Worklist / next step

- Done: spec author 01 (addc0d57): #1291 spec written; #2099 shape question.
- Lane check after 01: confirmed (claimed tests, diff needs docs).
- Batch 1 answered (A). Spec author continued: #2099 spec written (117a5dff).
- Lane check after 01 amendment: confirmed.
- Next: skeptic (02).
