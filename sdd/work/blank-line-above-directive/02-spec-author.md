Role: spec author
Commit: 14f35ec6
Verdict: change doc written

Written on question 1, option A, for every row of the table in `01-skeptic.md`. Change doc: `sdd/changes/2027-01/blank-line-behind-braced-body.md` (`Status: Draft`).

**New numbers needed: one, prefix FMT-STRUCT.** The draft uses FMT-STRUCT-033, the next free number on `main`. It stands in `sdd/specs/formatter/structural-transforms.md`, `sdd/specs/requirement-ids.txt`, and the change doc.

## Changed requirements

- FMT-STRUCT-033 — A blank line behind a braced body stays behind the closing brace — added
- FMT-STRUCT-026 — The phase writes only the separators its text needs — changed: the separator between an inserted `}` and a blank line directly behind the body, the sentence on when no line break follows, a sentence of the `Why:`, and one example

## Examples for the tests

- FMT-STRUCT-033: eight examples with input and output, plus the code-fix example (RH5205) and the `Not changed` block in the change doc. Together they show rows 1 to 18 of the table; row 6 is only in the change doc (*In front of the end of a conditional group around the body*).
- FMT-STRUCT-026: the new example "a blank line behind the body" states the transform's own output.
- `EmbeddedStatementBraceTests.BlankLineBetweenALoopBodyAndADirectiveMovesBehindTheDirective` asserts the output this change replaces.

## Examples checked

Oracle for an output that is not built yet: the same input with the braces written, formatted with today's `scripts/format.sh --force`; it does not go through the transform. A second pass changed none of the outputs.

- FMT-STRUCT-033, every example, and the change doc's formatter examples: each output is byte for byte the formatted braced twin, each `Before` is today's output for the input; `scripts/compile-fixture.sh` compiles all of them, except the files with top-level statements, which are parsed only: `CS8805: Program using top-level statements must be an executable`, from the fixture project's output kind.
- Change doc, *Not changed*: today's output equals the twin's.
- Change doc, RH5205: `scripts/apply-fix.sh RH5205` on the input gives `Before`, and on the braced twin gives `After`, LF and CRLF; compiles.
- FMT-STRUCT-026, new example: today's final output is the one the text states; compiles. The transform's own output with the new separator is not observable before the change is built.
- Code fixes named in the change doc: `scripts/apply-fix.sh` ran for RH3202, RH3203, RH3208, RH3209, RH3210, RH5111, RH5112, RH5201, RH5205, RH5206, RH5207, RH5301, and RH5302 on a lambda with `while (a) a = false;`, a blank line, a `#pragma`, and a statement; each loses the blank line above the `#pragma` today. RH5305 keeps the lambda's code as written. RH5401, RH5419, RH7101, RH3004, and RH5101 offered no fix on such an input. RH3005 reported nothing on the fixtures tried; its provider lays out through the layout-only mode, as RH5305's does (read, not run). That a part which cannot keep its code is laid out with braces there is FMT-PIPE-035's statement, not run.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered` for FMT-STRUCT-033, which has no covering test yet.

## Output questions

_None._ Question 1 decides every listed change.

## Internal choices

- The final output is a requirement of its own (FMT-STRUCT-033) and FMT-STRUCT-026 only names the separator — alternative: state both in FMT-STRUCT-026; they have different reasons.
- FMT-STRUCT-033 stands in the structural-transform spec, whose phase loses the blank line — alternative: a FMT-BLANK requirement; the blank-line phase changes nothing.
- FMT-STRUCT-026 states the separator by its cause, per decision 2 in `00-lead.md`; it therefore also stands in front of a plain statement, an `else`, or a comment behind a blank line, where the final output is the same as today.
- The December change doc is not edited; the new one names the output it replaces.
- No rule page changes: no diagnostic and no way to correct one changes.

## Follow-up candidates

_None._
