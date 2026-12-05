Role: spec author
Commit: 87d3556
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 8 of `00-lead.md`, which this correction carries out. Nothing was ignored for that reason.

## Changed requirements

- FMT-PIPE-021 — Every phase returns a tree its text parses back to — clarified (example only): the first example's structural-phase output now reads `int Get() {return 42;}`, with the author's space behind `)` kept (FMT-CLEAN-010). The MUST is unchanged.
- FMT-STRUCT-026 — The phase writes only the separators its text needs — clarified (example only): its example that restates the transform's output for the same class made the same statement, `int Get(){return 42;}`. It now reads `int Get() {return 42;}`, with the author's space behind `)` kept for the cleanup phase to remove (FMT-CLEAN-010). The MUST is unchanged: the transform writes no space between `)` and `{`; the space in the output is the author's, carried over.
- Headers: the `Uses` rows of `pipeline.md` and `structural-transforms.md` gain FMT-CLEAN-010.

Search for other phase-output statements contradicting FMT-CLEAN-010: `rg` over `sdd/specs` and `sdd/formatter-architecture.md` for `){` in prose, for "phase's output" / "transform's output" / "phase output", and for statements about removing whitespace at the end of a line. Only the two examples above stated an intermediate output that drops whitespace FMT-CLEAN-010 keeps. Checked and left:
- FMT-STRUCT-026's list "no space where they read as two tokens without it, such as ... `)` before `{`" decides what the transform writes, not what it keeps; the carried-over space does not contradict it.
- FMT-STRUCT-026's example `int A() => a;` gives `return a;` and its siblings state only the gap behind `return`.
- FMT-STRUCT-026's field-split example `private int _x;private int _y;` holds no whitespace in its input in front of a line break.
- `pipeline.md` around line 464 (node-level write-back) is one of FMT-CLEAN-010's stated exceptions.
- `documentation-comments.md` states no phase output with the whitespace behind code removed.

## Examples for the tests

FMT-PIPE-021 example 1 and FMT-STRUCT-026's matching example: `PhaseTreeRoundTripTests.StructuralTransformPhaseOutputReadsTheCreatedReturnAndTheLiteralAsTwoTokens` already asserts `    int Get() {return 42;}` (03-test-implementer.md). No new test is needed.

## Examples checked

- FMT-PIPE-021 example 1 / FMT-STRUCT-026 example: input written to `/tmp/sa04/ex/Ex.cs`; `scripts/compile-fixture.sh /tmp/sa04/ex` — parsed only, errors `CS0103: The name 'Foo' does not exist` (8,13) and `CS0103: The name 'Bar' does not exist` (10,13), as before this change. The stated output is of the change not built yet: `scripts/test.sh --project formatter --filter "...StructuralTransformPhaseOutputReadsTheCreatedReturnAndTheLiteralAsTwoTokens"` fails today on `Assert.Contains("    int Get() {return 42;}" ...)`, as expected until the implementer removes the transform's removal. The final output stated by the FMT-STRUCT-026 example is unchanged.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed.

## Output questions

_None._ Only intermediate phase outputs are stated; final outputs are unchanged (decision 3).

## Internal choices

- FMT-STRUCT-026 says the transform "MAY drop ... the whitespace and line breaks of a token it removes ..., such as the line break behind a removed `=>`". For `void P() =>   ` followed by a line break and `N();`, the whitespace trailing `=>` stands in front of a line break in the same trivia list, and the transform drops it together with that line break and the `=>`. I read this as not contradicting FMT-CLEAN-010: the removed whitespace belongs to the removed token, and its line break is removed too, so it is not whitespace in front of a line break the gap keeps; the whitespace trailing `)` is kept. I left both texts unchanged. Alternative: add a sentence to FMT-CLEAN-010 that the trivia of a token a phase removes is not decided by it. Recommended only if the auditor reads the two as conflicting.

## Follow-up candidates

_None._
