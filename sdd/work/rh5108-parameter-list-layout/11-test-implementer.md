Role: test implementer
Commit: 2905b9e (tests written on top)
Verdict: tests written

Follow-up pass for audit finding #1 (`09-auditor.md`), as lead decision 7 and RH5105-005 (`10-spec-author.md`) state it. The prompt named the change asked (tests for RH5105-005); that is the lead's decision, carried out here. It carried no suspected cause or hoped-for verdict.

All tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzerTests.cs`, inserted after `DocumentationCommentInTheListWithholdsTheFixInEveryDocumentationMode`.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleParameterThatSpansLinesFromTheParenthesisLineWithholdsTheFix` (spec `N` right shift, `O` left shift, `P` one parameter, `Q` later parameter on the `(` line; LF and CRLF) | RH5105-005 | `VerifyNoCodeFixIsOffered` | fails: one action is offered (finding #1) |
| `ParameterThatSpansLinesFromTheParenthesisLineWithholdsTheFix` — 8 rows: raw string first parameter with right shift; raw string first parameter with left shift; raw string in a one-parameter list; raw string as a later parameter on the `(` line; verbatim string as first parameter; parameter name below its type; first parameter ending on the line of the next parameter; middle of three parameters, followed by one on its last line. Each row runs LF and CRLF | RH5105-005; FC-003, FC-022 | `VerifyNoCodeFixIsOffered` | fails, every row: one action is offered |
| `SpecExampleParameterThatSpansLinesFromALaterLineKeepsTheFix` (spec `R`, LF/CRLF) | RH5105-003, RH5105-005 | `VerifyCodeFixWithEndOfLine` | passes (kept side, existing behavior) |
| `ParameterThatSpansLinesFromALaterLineKeepsTheFix` — left shift (`(` at column 24) followed by a multi-line later-line parameter; a raw string that starts a later line and moves as one piece (+3); two single-line parameters on the `(` line, then a multi-line later-line parameter, with a left shift. LF/CRLF | RH5105-003, RH5105-005; FC-003 | `VerifyEachCodeFixWithEndOfLine` | passes |
| `FixAllLeavesAListWhoseFixIsWithheldForAParameterThatSpansLines` — a fixable list next to the withheld `N`. Fix All fixes the first and leaves `N` as written, with its diagnostic. LF/CRLF | RH5105-005 | `Verify` with `FixedState`/`BatchFixedState.MarkupHandling = Allow` | fails: the fix tears `N` |

The failing tests were each watched failing for the reason above: the fix is offered, or for Fix All the withheld list is changed. None failed on compilation or markup.

The expected outputs of the kept side were derived from RH5105-003 and RH5108-003: alignment one column right of `(`, and a multi-line part moving as one piece. `scripts/apply-fix.sh RH5105` on HEAD 2905b9e gives the same outputs under LF and CRLF.

## Scenarios (bug fix)
_Not a bug-fix pass._

## Not covered, and why
- **Spec `R` is formatter-clean: not asserted, and not claimed.** I first added `AssertFormattingChangesNothing` to the `R` test. It failed because the formatter moves the `+` of `1 +⏎2` to the start of the next line, which is operator placement, not parameter layout. The fix keeps each parameter's own code (RH5105-003, SHARED-FIX-013), and RH5105-005 does not claim the result is formatter-clean. So I removed the assertion. The existing `SpecExampleFixLaysOutTheParameterList` still pins formatter parity for single-line parameters.
- **A comment or directive on a multi-line parameter's line.** RH5105-004 already withholds the fix, and the existing rows of `CommentOrDirectiveInTheListWithholdsTheFix` pin this.
- **A tab in front of a later line.** The parameter's later line on the kept side is pinned by `FixIsWithheldForATabInFrontOfALaterLineOfAParameter` (SHARED-FIX-013). On the withheld side, RH5105-005 withholds regardless.
- **RH5106 and RH5108.** RH5105-005 does not change them: they make no text edit before formatting (auditor's *Hold* list). Their multi-line-part tests are unchanged.
- **The verbatim-string row.** It is on the withheld side by RH5105-005's sentence, whatever its token kind. The auditor notes that FMT-PIPE-035 would have kept such a line correct. The spec states no exception, so the test asserts the withholding.
- **Syntax-error documents and analyzer-side reporting.** These are unchanged. The withheld tests still assert every marked diagnostic, so the reporting side of SHARED-FIX-003 is covered.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzerTests"
scripts/test.sh --project architecture
```
The analyzer run gives 71 passed and 10 failed, the RH5105-005 withheld tests listed above. The architecture run gives 295/295: `EveryRequirementOfAnEnforcedSpecIsCovered` now passes for RH5105-005.

## Follow-up candidates
_None._
