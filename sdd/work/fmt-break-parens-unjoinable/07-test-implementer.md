Role: test implementer
Commit: 984c398
Verdict: tests written

Correction round (lead decision 10). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the decision recorded in `00-lead.md`; I worked from FMT-BREAK-022 and the change doc.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| PatternAnchorBehindWrapperTests.PropertyPatternsWithoutAWrapperKeepTheirAnchors | FMT-INDENT-026, FMT-BREAK-022 | AssertRuleResult (no-change form) | passes |

What changed: in `05-test-implementer.md` I gave this test an expected value that joined `case⏎(` to `case (`. That was wrong. FMT-BREAK-022 leaves the parenthesis of a parenthesized pattern a `case` label introduces on the line it is written on, and no requirement joins the gap behind `case`. The change doc says the same, and `CaseLabelParenthesizedPatternLayoutTests.SpecExampleOpeningParenthesisOfAPatternTheCaseLabelIntroducesStaysOnItsLine` asserts it. I kept the input and restored the test's original no-change assertion `AssertRuleResult(input)`. The test still has its purpose: the anchors of property patterns without a wrapper stay as they are, including the content of the parenthesized pattern at `(` + 4 with `)` under `(`. Now it also pins that the parenthesis written below `case` keeps its line. I reworded the summary to match and kept the FMT-BREAK-022 tag, because the test asserts that requirement's case-label exception. The test that covers the joined `case (` output of a parenthesized pattern behind a combinator or a `not` is unchanged.

## Scenarios (bug fix)
_Not applicable (behavior change)._

## Not covered, and why
No new cells. `AssertRuleResult` already covers LF, CRLF, the second pass, and each phase run alone for this test.

## Commands
scripts/test.sh --project formatter --filter "FullyQualifiedName~PatternAnchorBehindWrapperTests|FullyQualifiedName~CaseLabel"   (66 passed)
scripts/test.sh --project formatter   (8834 passed)

## Follow-up candidates
_None._
