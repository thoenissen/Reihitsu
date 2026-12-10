Role: test implementer
Commit: 050724b (tests written on it; this handover is committed with them)
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from RH5109-003, FMT-PIPE-035, FMT-PIPE-017, SHARED-FIX-002/010/011/013, and the change doc's cases. Where the change doc says the "after" equals the formatter's output (1, 2, 4, 7 without `TwoAttr`, 8, 9), I checked it with `scripts/format.sh` on the unchanged formatter. The part-keeping cases (shift, hang, boundary) are derived from the requirement text, not from any build of the fix.

## Tests

All analyzer tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzerTests.cs` unless the row names another file. "LF+CRLF" means `DataRow` over both line endings. `VerifyEach…`/`VerifyCodeFix…WithEndOfLine` also run the verifier's iterative and Fix All checks, so they cover one-pass convergence and Fix All.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixPutsListsWrappedOnlyInsideAParameterOnOneLine` (rewrites `VerifyListWrappedOnlyInsideAParameterKeepsTheWrapAndGetsOneParameterPerLine`) — spec example P, Q, R, S, T; also asserts fix result == `Format(input)` and formatting the result changes nothing | RH5109-003, FMT-PIPE-035 | `VerifyEachCodeFixWithEndOfLine`, `Format`, `AssertFormattingChangesNothing`, LF+CRLF | fails (wrap kept, one per line) |
| `FixJoinsAWrappedTypeArgumentListAndAnAttributeListAndPutsTheListOnOneLine` — spec example M, N | RH5109-003 | `VerifyEachCodeFixWithEndOfLine`, LF+CRLF | fails |
| `FixMakesFurtherJoinsInsideAParameterAndKeepsBothAttributeLists` — spec example Ref, Arr, Nul, Qual, NameofOpen, Neg, TwoAttr (`[A] [B]`) | RH5109-003 | `VerifyEachCodeFixWithEndOfLine`, LF+CRLF | fails |
| `FixJoinsALineBreakBehindAModifierAnAliasQualifierOrACastAndPutsTheListOnOneLine` — change doc 7: This, Params, Scoped, Glob, Cast; fix result == `Format(input)` | RH5109-003 | `VerifyEachCodeFixWithEndOfLine`, `Format`, LF+CRLF | fails |
| `FixLaysOutTheCaseTypeListOfAUnion` — change doc 8 (`union U(System⏎.String, …)`) next to the RH5109-001 union `V`; result == `Format(input)` | RH5109-003 | `VerifyEachCodeFixWithEndOfLine`, `Format`, LF+CRLF | fails (U) |
| `FixKeepsABlankLineBehindTheCommaOfAParameter` — spec example; result == `Format(input)` | RH5109-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine`, `Format`, LF+CRLF | fails (blank line removed) |
| `FixRemovesABlankLineInAGapItJoinsInsideAParameter` — `int a⏎⏎= 1` joined with its blank line | RH5109-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fails |
| `FixKeepsTheCodeOfEachParameterAndMovesAParameterThatSpansLinesAsOnePiece` — spec example M (`1+2`), N (shift −7), O (lands exactly in the column of `void`) | RH5109-003, SHARED-FIX-013, FMT-PIPE-035; FC-003 | `VerifyEachCodeFixWithEndOfLine`, LF+CRLF | fails (N, O lines not moved) |
| `FixLaysOutAParameterWhoseLaterLineWouldStartLeftOfTheListsLine` — spec boundary example, `2` in column 4 | RH5109-003, FMT-PIPE-035; FC-003 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fails |
| `FixLaysOutAParameterWhoseLaterLineWouldStartOneColumnLeftOfTheListsLine` — `2` in column 10, one column past the boundary next to O | RH5109-003, FMT-PIPE-035; FC-003 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fails |
| `FixLaysOutARawStringLiteralDefaultValueWhoseLinesWouldMoveLeftOfTheListsLine` — change doc 5 | RH5109-003, FMT-PIPE-035; FC-022 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fails |
| `FixMovesTheLinesOfARawStringLiteralDefaultValueWithItsParameter` — skeptic cell 5, raw string moves −7 and stays right of the boundary | RH5109-003, FMT-PIPE-035; FC-022 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fails |
| `FixKeepsTheColumnOfTheLaterLineOfAVerbatimStringDefaultValue` — skeptic cell 4 (the content line stands in column 8, because a raw-string test literal cannot hold column 0) | FMT-PIPE-035; FC-022 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | passes |
| `FixKeepsTheOffsetOfALineThatHangsFromAJoinedToken` — skeptic cell 2: `+ 2` keeps offset −2 to `1` | RH5109-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fails |
| `FixMovesAParameterThatSpansLinesToTheRightAsOnePiece` — skeptic cell 3, shift +7 | RH5109-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fails |
| `NoFixIsOfferedInAFileWithASyntaxError` — change doc 10 | SHARED-FIX-011 | `VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded` | fails (offered) |
| `FixIsWithheldForATabInFrontOfALaterLineOfAParameter` — change doc 6 | SHARED-FIX-013 | `VerifyNoCodeFixIsOffered`, LF+CRLF | fails (offered) |
| `FixAlignsAParameterOnOneLineWithATabInFrontOfIt` — other side: a one-line parameter starting a line after a tab | SHARED-FIX-013; FC-003 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | passes |
| `FixKeepsATabBetweenTwoTokensOfAParameter` | SHARED-FIX-013; FC-003 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | passes |
| `FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses` — `int /* c */ x = 1;` in the body; the fix is offered and the body stays | SHARED-FIX-010; FC-041, FC-043, FC-030 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | passes |
| `VerifyCommentOrDirectiveInAGapTheFixWouldJoinInsideAParameterWithholdsTheFix` — DataRows: `/* */` on the joined line, `/* */` on its own line, `/** */`, end-of-line `//`, `#pragma`, `#if false` with disabled text | RH5109-004; FC-019, FC-020, FC-021 | `VerifyNoCodeFixIsOffered` | passes |
| `FixLaysOutTheParameterListOfEveryKindOfDeclaration` — record, delegate, class primary constructor, constructor with `: base(a)`, expression-bodied method, generic method with `where`, operator (whose `C⏎b` is joined to one line); tokens behind `)` stay | RH5109-003; FC-016, FC-025, FC-027 | `VerifyEachCodeFixWithEndOfLine`, LF+CRLF | fails (operator only) |
| `FixLaysOutTheParameterListOfALocalFunctionALambdaAndAnAnonymousMethod` — local function, lambda as initializer and as argument, anonymous method | RH5109-003; FC-016, FC-027 | `VerifyEachCodeFixWithEndOfLine`, LF+CRLF | passes |
| `FixKeepsAnOpeningParenthesisThatStartsALineOnItsLine` — method and lambda whose `(` starts a line | FMT-PIPE-017 | `VerifyEachCodeFixWithEndOfLine`, LF+CRLF | passes |
| `FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves` — decision 7 / skeptic cell 11 | SHARED-FIX-002, RH5109-003; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine`, LF+CRLF | fails in "Fix all in document": `int y`/`int z` stay in column 30, expected 23 — the skeptic's claim holds on `main` (`BatchFixer`) |
| `ApplyingTheFixGrowsLinearlyWithTheNumberOfParameters` in new `tests/Reihitsu.Analyzer.Test/Formatting/RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixCostTests.cs` — 400 vs 3200 parameters, ratio bound, LF+CRLF, also asserts the exact one-per-line result | FC-046 (no requirement) | ratio harness copied from `RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests` | passes |
| `ParameterListWrappedOnlyInsideAParameterGoesOntoOneLine` in `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterLayoutOnlyModeTests.cs` — `ParameterListSyntax` target, parameters as parts | FMT-PIPE-035 | `FormatNodeInDocumentAsync` layout-only, first and second pass, LF+CRLF | passes |
| `ParameterListWithAParameterThatStillSpansLinesGetsOneParameterPerLine` (same file) — `1+2 +⏎3` kept, line moves −7 | FMT-PIPE-035 | same | passes |

Existing tests changed:
- `VerifyListWrappedOnlyInsideAParameterKeepsTheWrapAndGetsOneParameterPerLine`: removed. `FixPutsListsWrappedOnlyInsideAParameterOnOneLine` replaces it, with the new RH5109-003 example.
- FC-031, test comments that described the text rebuild: the summaries of `VerifyFixDoesNotReformatMemberBody`, `VerifyDocumentationCommentedParameterListIsNotOfferedACodeFix`, `VerifyDocumentedMemberStillGetsTheCodeFixAndKeepsItsComment`, and `VerifyCommentBeforeTheOpeningParenthesisWithholdsTheCodeFix`, and the comment in `GetFixAllScenario` ("a parameter list can never nest"). Only the text changed; the assertions are the same.

I searched for every changed output (`rg RH5109` over `tests/`, and the shapes of change-doc cases 1 to 10). No other test asserts an output that changes:
- `RH5109…FormatterTests` covers the formatter only and must stay.
- `SyntaxNodeUtilitiesTests` covers the analyzer predicate.
- Every other existing fix test of RH5109 (`VerifyIssueIsDetectedAndFixed`, `VerifyContinuationLinesAlignUnderRelocatedFirstParameter`, `VerifyFixDoesNotReformatMemberBody`, `VerifyOneDiagnosticIsReportedForSeveralSharedLines`, `VerifyIssueIsFixedWithCrLf`, `VerifyTrailingCommentAfterClosingParenthesisIsFixed`, `VerifyListWithParametersOnTwoLinesBelowOpeningParenthesisIsFixed`, `VerifyFixAllLaysOutOnlyTheParameterListsWithoutAConditionalDirective`, `GetFixAllScenario`) asserts the one-per-line result for lists none of whose parameters spans lines. The change doc says that result stays, so they are unchanged and pass.

Current run: 35 failing results (17 tests, each LF+CRLF, plus the single syntax-error test), all in the rows marked "fails" above. I read each failure. Every one is the fix's output differing from the expected output, or an action being offered where none is expected. None is a compile error or a fixture defect.

## Not covered, and why

- **Scenarios**: this is not a bug-fix reproduction pass, so there is no Scenarios table.
- **Tab in front of a later line that keeps its column (verbatim/raw content, column-0 comment)**: whether a tab withholds the fix is decided only inside `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` (→ `SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLine`). That helper is shared with RH5101/RH5102/RH53xx. RH5109's only input to it is `GetParts` (the parameter spans), which the withheld/offered pair above exercises. The kept-column arms reach that one shared call site.
- **Deep nesting cost (FC-046, a default value nested in deep parentheses)**: the recursion over a part's nested tokens is the layout-only mode's, shared with every argument part. Nothing parameter-list-specific runs once per nesting level: `LineBreakListRewriter.VisitParameterList` runs once per list. The length dimension, which is parameter-list-specific, is covered by the cost test.
- **Nested parameter list inside a parameter**: only in code that does not compile (CS1736), as the skeptic notes. Verifier tests require compiling fixtures.
- **Documentation-comment ownership matrix**: the fix does not move or rewrite a declaration, its first token, its modifiers, or its attribute lists as a declaration. A `///` inside the list is withheld (pinned by `VerifyDocumentationCommentedParameterListIsNotOfferedACodeFix`), and a `///` on the member is kept (pinned by `VerifyDocumentedMemberStillGetsTheCodeFixAndKeepsItsComment`).
- **Trivia in a gap between parameters, in front of `(`, behind `)`**: already pinned (`VerifyFixIsNotOfferedWhenParameterListContainsComment`, `VerifyEveryShapeOfConditionalDirectiveBetweenParametersKeepsTheReportAndWithholdsTheFix`, `VerifyConditionalDirectiveInAGapOrInsideAParameterWithholdsOnlyTheFix`, `VerifyCommentBeforeTheOpeningParenthesisWithholdsTheCodeFix`, `VerifyTrailingCommentAfterClosingParenthesisIsFixed`, `VerifyCommentBehindTokenBeforeOpeningParenthesisIsOfferedACodeFix`). The new DataRow test adds the gaps inside a parameter that the fix now joins.
- **FC-018 naming / Renamer, FC-036, FC-045, FC-029, the ordering matrices**: the change renames nothing and reorders nothing, and it reads no types.
- **FC-038 to FC-040, FC-042 (declaring a shape unsupported)**: the run declares no shape unsupported. FC-041/FC-043 are covered by `FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses`. Any refused shape inside the list involves a comment or directive and is already withheld by RH5109-004.
- **Formatter phase idempotency / combined pipeline**: no formatter phase changes are asserted beyond the two layout-only tests, which check a second pass. `FormatterSelfHostingTests` covers whole-repository stability.
- **`FixJoinsAWrappedTypeArgumentListAndAnAttributeListAndPutsTheListOnOneLine` vs the formatter**: no equality assertion. The spec example keeps `class AAttribute : Attribute⏎{⏎}`, which whole-document formatting turns into `class AAttribute : Attribute;`. The lists themselves equal the formatter's output (checked with `format.sh`).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5109"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixCostTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterLayoutOnlyModeTests"
scripts/test.sh --project architecture
```

On this head:
- analyzer RH5109: 35 failed, 73 passed;
- formatter layout-only: 4 passed;
- architecture: 282 passed.

## Follow-up candidates

_None new._ The Fix All failure is decision 7's adjacent fix in this run, not a follow-up: it is the same provider, `BatchFixer`. `DocumentOrderFixAllProvider` is what RH5102 uses.
