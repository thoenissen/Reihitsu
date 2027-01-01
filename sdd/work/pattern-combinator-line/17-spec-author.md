Role: spec author
Commit: cfec752
Verdict: spec written

Repair round 2, both findings of `16-spec-checker.md` repaired. The prompt carried no intended fix, suspected cause, or hoped-for verdict. No visible output changes, and no code or test was touched.

## Changed requirements

- RH5309-007 — The fix is withheld where the formatter refuses the chain — clarified (finding 1): the formatter's refusal also decides a comment in front of a combinator. Code behind the `*/` of a comment that spans several lines is refused (FMT-UNSUP-026), so the fix is withheld there; a combinator on a line below the comment's end keeps its fix. New example on each side; the `Why:` names both comment positions.
- `Uses` lists FMT-UNSUP-026. No requirement ID added.
- RH5309-001 — A combinator at the end of a line is reported — clarified: its `Why:` said without condition that the combinator is "not reported there"; it now says that the combinator does not count as ending its line, and that RH5309-002 and RH5309-004 still judge it.
- Change doc, finding 2: *Visible output changes* (a comment behind the combinator), with the new lines `d` and `e`; *Decisions*; and the first entry of *Alternatives considered*.
- Change doc, the same kind of contradiction elsewhere:
  - *What* gave a pattern that spans several lines as a cause without excepting a `for` header and a tuple.
  - "Every combinator of such a chain is reported" now says "in the middle of a line".
  - "neither is such a chain in a tuple" now holds only without a line break next to a combinator.

The other requirements and the rule page were checked for both kinds: no further change.

## Examples for the tests

The behavior of every new example is pinned. Two existing tests, both in `RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzerTests` and both calling `VerifyNoCodeFixIsOffered`, lack the tag `[Requirement("RH5309-007")]`, which a test implementer should add:

| New example | Pinned by | RH5309-007 tag |
|---|---|---|
| RH5309-007, withheld, `a` | `SpecExampleLineBreakInsideACommentDoesNotWrapTheChain` | missing |
| RH5309-007, withheld, `b` | `SpecExampleCombinatorBehindTheEndOfACommentIsJudgedByThePlaceTheCommentStartsAt` | missing |
| RH5309-007, offered | `FixKeepsTheTriviaInFrontOfTheCombinator`, row "Comment that spans lines above the combinator" | present |
| Change doc `d` | `SpecExampleLineBreakInsideACommentDoesNotWrapTheChain`, its `c` | not needed |
| Change doc `e` | `CombinatorOutsideItsColumnInFrontOfACommentThatSpansLinesIsReported`, row "Block comment" | not needed |

## Examples checked

Every C# block of the spec and the change doc (61) was run with `scripts/compile-fixture.sh`, `scripts/apply-fix.sh --diagnostics-only RH5309`, and `scripts/apply-fix.sh RH5309`, the last two under LF and CRLF.

- All 61 compile, and the reported positions equal the marked ones in each, under both line endings.
- RH5309-007, withheld: both reported, no fix offered.
- RH5309-007, offered: one application gives the block shown, which has no diagnostic.
- Change doc, comment behind the combinator: `c`, `d`, and `e` reported, no fix offered; `a` and `b` not reported.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The two missing tags do not block the next step: coverage of RH5309-007 is already met. Alternative: leave them out, since RH5309-007 refers to SHARED-FIX-010 for the withholding.
- The change doc does not mention the comment in front of the combinator: an unchanged requirement (FMT-UNSUP-026) decides it, as for decision 10. Alternative: a line under *Decisions*.
- The rule page is unchanged: both are corner cases.

## Follow-up candidates

_None._
