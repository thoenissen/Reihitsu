Role: spec author
Commit: 0512b99f
Verdict: spec written

Repair round on decisions 8 and 9 and the stale RH3005 examples (00-lead.md). My prompt carried no intended fix or hoped-for verdict beyond the lead's recorded decisions, which I followed.

## Changed requirements
- RH5404-003 — The fix lays out the declaration — clarified: "No blank line is inserted between two members…" now holds between two members that both keep their code (FMT-PIPE-035, *Blank lines between parts*). The gaps in front of and behind a member that does not keep its code are not between two parts, so they get the blank lines formatting the document gives. The *Why* names those blank lines with the semicolon. There is a new example covering both sides: `H` (nested `I` laid out, so a blank line goes in front of `int  _y;`) and `J` (nested `K` keeps its code, so it keeps its semicolon and gets no blank line). `Uses` gains FMT-BLANK-021.
- SHARED-FIX-007 — the RH7310 example "a removed region between two members" — example only (decision 8). The members are now `const int A = 1;`, `static int s_b;`, and `int _c;` (three groups). The text names `A`, `s_b`, and `_c`. The fix's behavior is unchanged.
- RH7310-004 — example only, same reason as decision 8 (found by the `rg` sweep). `int _a;` becomes `const int A = 1;`, so the blank line the fix keeps is one that formatting the document keeps too.
- RH3005-009, RH3005-011, RH3005-005, RH3005-008 — examples only. A blank line now stands between the last `const` field and the next field group (C1 A). Twelve blocks changed: all of them from line 130 on where a `const` line is directly followed by another field.
- The RH3005-001/002/004 examples (`const` then `static readonly`) are left alone. Those examples are not laid out as formatting lays them out anyway (`if (…) { }` on one line). The run leaves such examples alone, as 01-spec-author.md states.
- Change doc `sdd/changes/2026-12/blank-lines-members-types.md`:
  - *Code fixes that format a whole node*: the RH5404 sentence is narrowed to members that keep their code. The section adds the laid-out nested-type case, with an input and its before and after.
  - *Which cases follow from it*: the S6 bullet notes that the RH5404 fix follows the same answer (decision 9).

## Examples for the tests
- RH5404-003: the new H/J example. The `H` half is the input of `FixRemovesTheSemicolonOfALaidOutNestedTypeInFrontOfAnotherMember`, whose expected output now gets the blank line in front of `int  _y;`.
- SHARED-FIX-007, the RH7310 between-members example: the fixture of `CodeFixKeepsASingleBlankLineAndRemovesADoubledOneBetweenMembers` (LF and CRLF) follows it.
- Optional, internal: other tests could follow the changed examples, but they pass either way because they do not assert formatter stability.
  - `RH7310…CodeFixRemovesTheRegionAndTheBlankLinesAfterIt` and `CodeFixRemovesTheRegionWithCarriageReturnLineFeed` (RH7310-004).
  - The RH3005-005/008 tests in `RH3005UseReadableConditionsAnalyzerTests` (`const int Max = 1; int G;`).

## Examples checked
- SHARED-FIX-007 RH7310 example:
  - `scripts/apply-fix.sh RH7310`: the input's result equals the example's output under LF and CRLF.
  - `scripts/format.sh` on the output: unchanged, apart from the final newline.
  - `scripts/compile-fixture.sh`: input and output compile.
- RH7310-004:
  - `apply-fix.sh RH7310`: the result equals the output under LF and CRLF.
  - `format.sh` on the output: unchanged.
  - Input and output compile.
- RH7310-005 outputs (unchanged, `int _a; // comment, blank, int _b;`): `format.sh` leaves them unchanged, so they are not stale.
- RH3005:
  - All 27 blocks are extracted with the markup stripped, and all 27 compile.
  - `apply-fix.sh RH3005` on the 7 changed inputs: the fixed results equal the example outputs for 009 (×2), 011 b3, and 005. The 011 b1/b2 and 008 examples report no fix offered, as specified. On the Fix All example, the first swap is applied and the second stays reported, as specified.
  - `format.sh` makes no change to the 011, 005, and 008 blocks. On the 009 blocks it changes only the operand code the examples leave unformatted by design, and no longer the field blank line.
- RH5404-003 H/J example:
  - `apply-fix.sh RH5404`: the result equals the example output under LF and CRLF.
  - Input and output compile.
- Change doc RH5404 entry:
  - Input: the `H` part.
  - After: from `apply-fix.sh RH5404`.
  - Before: `main`'s output, which the unchanged test expectation asserted.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 311 / Failed 0. The Release build fails on the known RH7103 in `BlankLineEditor.cs:346`, which belongs to the cleaner.

## Output questions
_None._ Decision 9 records the RH5404 output change as covered by S6's answered pattern. It is listed in the change doc for the PR's Review notes.

## Internal choices
- For the RH7310 examples I used a constant, a static field, and an instance field, in declaration order, so no ordering rule fires. The alternative was methods, which would make the example longer.
- I updated RH7310-004's example too, although its tests do not assert formatter stability. It has the same shape as decision 8's example. The alternative was to leave it, as an example whose kept blank line formatting removes.
- I updated the RH3005-005/008 examples, which are now laid out as formatting lays them out, and left the 001/002/004 examples alone, which are not. The alternative was to change all of them, or only the ones the test implementer listed.
- In the RH5404-003 example I show both sides of the condition (a nested type that keeps its code, and one that does not), as FC-002 asks. The alternative was the `H` half alone.
- Rule pages are left alone: none of them shows these examples, and the RH5404 case is a corner case.

## Follow-up candidates
_None._
