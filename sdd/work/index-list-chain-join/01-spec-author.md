Role: spec author
Commit: 21c1f49
Verdict: spec written

## Premise note for the skeptic and the lead

At 21c1f49 the issue's input is already formatted to the required output in one pass: `m[1,⏎int⏎.MaxValue]` becomes `m[1, int.MaxValue]` with `scripts/format.sh`, and a second run changes nothing. `0bbb05c` (#2147, FMT-BREAK-061) gave `LineBreakListRewriter.CanSafelyCollapseBracketedArguments` the chain-aware judgment `IsMultiLineAfterLaterJoins`, which runs both `AttributeTargetFormattingRewriter` and `ChainLineBreakRewriter` over each element. The issue's "Affected" paragraph, which says the index-list join uses only the attribute prediction, describes the code before that commit. What the "Done when" still asks for is the wording of FMT-BREAK-014 and a one-pass test. This handover covers the wording.

## Changed requirements

FMT-BREAK-014 — Indexer arguments and angle-bracket lists are joined — clarified. The list of joins that do not count is replaced by the general rule, worded as FMT-BREAK-058 states it for an indexer's parameter list. An element of an index list is judged as the phase leaves it. Every line break that a requirement of the phase joins does not count, and every line break the phase keeps or writes does count, whichever rewriter makes the join and whether it runs before or after the list is decided. So the list is decided in the first pass (FMT-PIPE-004). FMT-BREAK-047, FMT-BREAK-061, FMT-BREAK-041 (cast), and FMT-BREAK-059 are now examples of joins that do not count. A binary operator wrap kept under FMT-BREAK-017 is the example of a line break that counts. A new example block shows both sides of the qualifier. No change doc, because this is a clarification of behavior that already exists (`sdd/README.md`, *When a change doc is required*).

## Examples for the tests

FMT-BREAK-014: the new example block (the `x` chain case is the issue's input; also `z` cast joined and `w` binary wrap kept). The one-pass test the issue asks for comes from the `x` line.

## Examples checked

- FMT-BREAK-014, new example: I extracted the input and output to /tmp/sa2142/ex3 and ran `scripts/compile-fixture.sh`, which showed both compile. `scripts/format.sh` on the input matches the output, and a second run is stable.
- Probe of the rule at 21c1f49. I ran `scripts/format.sh` twice over 17 fixtures in /tmp/sa2142/p and /tmp/sa2142/q, each an index-list element with a gap that the phase joins. The gaps were a chain link, a cast, an assignment, `F⏎(1)`, `arr⏎[0]`, `F(1⏎)`, a prefix and a postfix operator, a qualified name, a relational pattern, `is⏎string`, `new⏎int[1]`, `new int⏎[1]`, a chain inside a conditional branch, a lambda body, and a parameter attribute inside a lambda. All 17 compile, every one is joined in the first pass, and every second pass is stable. Two elements keep a line break and stay wrapped, also stable: a query with its `select` clause on its own line, and a lambda attribute list `[A]⏎(int z) => z`. I did not name these two in the spec, because I did not find a requirement that states that those line breaks stay.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._

## Internal choices

- The clarification states the principle (judged as the phase leaves it) instead of adding the chain join to the enumeration. Alternative: keep the enumeration and add more members. I rejected it because a list misses members (role file, job 6), and the issue asks for the one-pass judgment.
- The examples of line breaks that count name only the binary operator wrap (FMT-BREAK-017). I left out the query clause and the lambda attribute list, because no requirement I found states that they are kept.

## Follow-up candidates

_None._ Out-of-scope observation, with no visible output in question: RH5307 does not report an index list with an argument that spans lines (RH5307-001, "every argument is on one line"), while the formatter joins `m[1,⏎int⏎.MaxValue]`. Another rule reports the split chain link, and RH5307-001 as written covers this case. The mismatch is a deliberate scope difference, like the RH5419 note in FMT-BREAK-058, not a defect.
