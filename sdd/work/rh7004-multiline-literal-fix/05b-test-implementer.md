Role: test implementer
Commit: 16e4472
Verdict: tests written

Pass 05b: one guard test for the RH5102 must-stay cell (decision 11; `03-skeptic.md`, *Must-stay cells of the shared helpers*, the SHARED-FIX-013 row). No other test touched.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.FixIsWithheldForATabInFrontOfALaterLineOfAVerbatimStringArgument` (LF, CRLF) | SHARED-FIX-013 | `VerifyNoCodeFixIsOffered` with `ExpandWhitespaceMarkers` and `ConvertEndOfLine` | passes: RH5102 reported, no fix offered |

Input is the skeptic's fixture `M(1, @"x` / `→y",` / `            3);` (tab in column 0 of the verbatim string's later line). Expected value from the SHARED-FIX-013 *Withholding* bullet: a line that keeps its column is only a column-0 comment line or a directive line, so the verbatim later line counts as moving and its tab withholds the fix. This matches today's output, which the skeptic observed with `scripts/apply-fix.sh` (`no-fix-offered`).

Sensitivity: I replaced the tab with four spaces for one run only (the skeptic's control twin), and both rows failed with `No code fix may be offered for the diagnostic at [86..116)`, so a helper change that offers the fix here turns this test red. After that I put the tab back; the committed test holds it.

## Scenarios (bug fix)
_Not applicable (guard for existing behavior)._

## Not covered, and why
- Coverage first: `rg` over every test file tagged SHARED-FIX-013 (RH5101, RH5102, RH5109, RH5303–RH5308, RH5403, RH5404, RH5417) found tab tests only for code lines (`FixIsWithheldForATabInFrontOfALaterLineOfAnArgument` in RH5102, `FixIsWithheldForATabInFrontOfALaterLineOfAParameter` in RH5109, `FixIsWithheldForATabInFrontOfTheFirstLineOfAnArgumentThatSpansLines` in RH5101) and a directive line (RH5403). None has a tab in front of a verbatim-string or `/* */` later line, so nothing already pinned this cell.
- The `/* */` comment twin and the other SHARED-FIX-013 rules: not added. Decision 11 asks for one test. All SHARED-FIX-013 fixes reach the tab check through `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` → `SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLine` (`03-skeptic.md`), so a change at that shared call site turns this test red.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.FixIsWithheldForATabInFrontOfALaterLineOfAVerbatimStringArgument"
```

## Follow-up candidates
_None_ beyond the SHARED-FIX-013 output question already recorded in `00-lead.md`. If that follow-up answers A, this test's expectation flips.
