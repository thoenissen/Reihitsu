Role: spec author
Commit: d9d5b4b
Verdict: spec written

Repair round 2 for `16-auditor.md`, findings 1 and 2 and the directive hint (lead decisions 17–19). The prompt named the outcomes to write. Each one is a recorded lead decision, so I wrote it as stated. I did not treat any of them as a hoped-for verdict. Every outcome was checked against `main` (worktree of 962b685, since removed) and against the head.

The change doc `sdd/changes/2026-12/moved-strings-and-comments.md` stays Accepted. Changes to it:
- RH3004-010 is added to *Affected requirements*.
- Both new withheld classes are added to *What stays withheld*.
- One entry is added to *Visible output changes*: on `main`, RH3004 offers a fix that changes nothing (`no-progress`) for a block over several lines in a hole; it is now withheld. The lead should check that decision 17 covers this entry. RH7004 was already `no-fix-offered` on `main`.
- Two decisions are added: *Moved code inside an interpolation withholds both fixes*, and *The first content line of an interpolated raw string literal, and a `#` line in a hole*.

Rule pages are unchanged, because each change is a withheld fix or a corner case.

## Changed requirements

- RH7004-007 — changed. New paragraph: the fix is withheld when the using declaration lies inside an interpolation of an interpolated string, at any depth and in every `$` form (raw included), and a statement follows it, so that code moves.
  - Negative sides: a declaration that is the last statement, where nothing moves, keeps the fix (also on `main`). An interpolated string the moved statements hold keeps the fix (RH7004-008).
  - `Why:` gains the cause.
  - Two examples: withheld, and nothing moves.
- RH7004-008 — clarified, three additions:
  - Only strings and comments the moved statements hold classify their lines.
  - Decision 18: every whitespace-only content line moves, also the first one of an interpolated raw string literal. There is a new example: the auditor's 22-space/20-space shape, where both lines move +4.
  - Decision 19: a line in a raw literal's hole that starts with `#` is no directive line and follows the literal.
- RH3004-008 — changed.
  - New condition 3 (block-body path): the anonymous method lies inside an interpolation, at any depth and in every `$` form, and its block spans lines.
  - The *Path* bullet now states that the expression-body path is not withheld by this.
  - The *Place* bullet's closing sentence is narrowed.
  - New *Around* bullet: only a string that holds the anonymous method counts; a block on one line in a hole keeps the fix.
  - `Why:` gains the cause.
  - Three examples: `$@"` with the first statement on the brace line (withheld), `$"""` with statements on their own lines (withheld), and a return-only block over several lines in `$"` (fixed as an expression body).
- RH3004-006 — clarified. One sentence: only a string or comment the block holds classifies its lines; for the enclosing string, see RH3004-008.
- RH3004-010 — clarified. "Every anonymous method from C# 11 gets the fix" now excepts the RH3004-008 block-body withholding.
- SHARED-FIX-007 — clarified, three changes:
  - The classifying strings are those that start inside the moved code, with a pointer to RH7004-007 and RH3004-008.
  - A whitespace-only content line: any content line, also the first one of an interpolated raw literal.
  - The `#` line in a hole follows the literal (CS1056).
  - The `Uses` row gains RH3004-008, which the architecture test required.

No ID was added or retired. No code owner changed.

## Examples for the tests

- **RH7004-007**
  - The withheld example (`$"` hole). The test implementer adds the `$@"` and `$"""` members from `16-auditor.md`.
  - The nothing-moves example (fixed).
- **RH7004-008**
  - The `$"""` whitespace-only first content line (finding 2). The RH3004 member is the auditor's `delegate (int n) { var t = $"""` / 26 spaces shape.
  - The `#` line in a hole: see *Internal choices*.
- **RH3004-008, condition 3**
  - `$@"` brace-line (withheld).
  - `$"""` own-line (withheld).
  - Return-only over lines in `$"` (fixed). The auditor's `$"` and `$@"` own-line members are withheld today by the first-statement guard; a test pins them under condition 3.
  - The existing `BlockBodyInsideANonVerbatimInterpolationIsFixedFromCSharp11` and `BlockBodyInsideAVerbatimInterpolationIsFixedBeforeCSharp11` (one-line blocks) must keep passing. They are the negative side of the RH3004 qualifier.

## Examples checked

Fixtures are under `/tmp/sa17/`.
- **RH7004-007 withheld** (`ex7/in/withheld.cs`): compiles with C# 11. On the head it is `fixed`, which is wrong: all lines go to the brace column, so the implementer has to build it. `main` gives `no-fix-offered`.
- **RH7004-007 nothing moves** (`ex7/in/nothing.cs`, `ex7/out/nothing.cs`): both compile. On the head and on `main` it is `fixed`, LF and CRLF, and the diff equals the example's output.
- **RH7004-008 `$"""` whitespace-only first line** (`ex8/in`, `ex8/out`): both compile. The input is byte-identical to the auditor's fixture. On the head, the 22-space line is written empty, which is finding 2 and not built yet. Every other line matches the head's +4 move. The example's output (26 and 24 spaces) moves every line by 4, so the value is kept.
- **RH3004-008 condition 3** (`ex3/in/*`, `ex3/out/c_return.cs`): all four compile with C# 11.
  - On the head, `a_verbatim` and `b_raw` are `fixed`; they become withheld when built. On `main` both are `no-progress`.
  - `c_return` is `fixed` on the head and on `main` (`r3main/hole_return_only.cs`), and the diff equals the example's output.
  - The one-line block in `$"` with C# 11 is `fixed` on the head and on `main`.
- **Change-doc RH3004 example**: identical to the auditor's `hole3004/a.cs`. It is `no-progress` on `main` and `no-fix-offered` on the head.
- **`#` line in a hole** (decision 19): `scripts/compile-fixture.sh` on `$"""`, `$$"""`, and `$@"` holes holding `#nullable disable`, `#if true`, and `#endif`, indented and in column 0. Every one fails with CS1056 "Unexpected character '#'" (plus CS1003/CS1073), and `apply-fix.sh` gives `parse-error`. So the compiler never reads a directive inside an interpolation. The line holds no directive trivia, and the spec says so instead of describing a directive. No spec example was added, because there is no compiling input.
- `scripts/test.sh --project architecture`: 282 passed, after `RH3004-008` was added to the `Uses` row of `shared/code-fixes.md`.

## Output questions

_None._ Decisions 17–19 decide each outcome. The decision-17 cell that changes against `main` goes from a `no-progress` fix to no fix (RH3004, block over several lines in a hole), and it is listed in the change doc.

## Internal choices

- **Scope of decision 17.** I narrowed "the code they move lies inside an interpolation" by the moved lines: RH7004 only where a statement follows the declaration, and RH3004 only on the block-body path where the block spans lines. Taken literally, the decision would withhold three cases that `main` fixes correctly: a declaration that is the last statement in a hole, the one-line block in a hole (the existing RH3004-010 tests from C# 11, and `$@"` before), and the expression-body path. The narrowed condition is equivalent to "a line of the moved code starts inside that interpolation", and it stays a cheap check: ancestors, plus whether the braces share a line. Alternative: withhold every block-body or RH7004 fix inside a hole, which regresses those three cells.
- **Decision 18 wording.** The spec already decided the case. The blank-line definition excludes lines inside a string literal, and every content line "starts inside" the raw literal. I still added one clause to SHARED-FIX-007 and RH7004-008 that names the first content line of an interpolated raw literal, plus an example, so the qualifier has an explicit example on each side. Alternative: no wording change, example only.
- **Decision 19 test.** The outcome is stated by its cause: a `#` line in a hole is no directive, because of CS1056. Decision 19 asks for a test, but any such input is a document with syntax errors. RH7004 has no formatter entry point, so SHARED-FIX-011 does not withhold it there, but the test would have to declare the compiler errors. My recommendation is that the lead drops the test, or has the test implementer write one with the expected CS1056 diagnostics; under *Supported inputs* this is at most a document a user is still typing. Alternative: a test with compiler-error markup.

## Follow-up candidates

_None._ The decision-14 follow-up in `00-lead.md` already records the bound difference of the walk.
