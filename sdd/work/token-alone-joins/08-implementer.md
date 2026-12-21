Role: implementer
Commit: e3f62e1
Verdict: #2103: test disputed; #2104: test disputed; #2108: test disputed

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond pointing at the lead's decision 3, which is a recorded decision of `00-lead.md`. Every handed-over test of `05-test-implementer.md` passes, except `TwoLineStrayDocumentationCommentInFrontOfAMemberTerminatorIsRefused` (disputed below) and `HorizontalSpacingRequirementTests.CommentOfTheRightTokenKeepsItsPlace` (waits on the test implementer, as the prompt says). The verdict is `test disputed` for each issue because existing tests that the test implementer did not convert assert shapes the spec now refuses or joins; they are listed per issue. No test was changed.

## thoenissen/Reihitsu#2103

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/Enumerations/JoinedGap.cs` | New gaps `StatementHeadKeyword`, `GotoTarget`, `DirectiveHeadKeyword`, `DirectiveName` | FMT-BREAK-070, FMT-UNSUP-017 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs` | `GetKeywordGapBehind` states the gaps behind `yield`, `goto`, a `goto case`'s `case`, `extern`, `alias`; new `GetUsingDirectiveHeadGap` for `global`, `using`, `static`, `unsafe` (keyword pair or alias name → `DirectiveHeadKeyword`, imported name → `DirectiveName`) | FMT-BREAK-070 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | `IsJoinedGap` joins the four gaps | FMT-BREAK-070 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs`, `PrecheckPhase.JoinedGap.cs` | Four reason constants (texts of answers 3, 10, 16) and their rows in `GetJoinedGapReason` | FMT-UNSUP-017 |

### Disputed tests or scope

- `Formatter.Test/Regression/UsingDirectives/UsingDirectiveCommentTextTests.HashLineInCommentBetweenTokensOfDirectiveDoesNotPreventReordering` (SHARED-USING-009) asserts that `using /*⏎# Note⏎*/ System;` is formatted and reordered. FMT-UNSUP-017's row "A directive's name" refuses a comment between a using directive's `using` and its name (`a comment or directive in front of the name of an extern alias or a using directive`), so the input is now refused. The test needs another place for the comment, or a conversion to a refusal.

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2104

### Changes

| File | What changed | Requirement |
|---|---|---|
| `JoinedGap.cs` | New gaps `RangeOperator`, `SpreadOrSlice` | FMT-BREAK-071, FMT-BREAK-072 |
| `JoinedGapUtilities.cs` | `GetPunctuationGapBehind`: the gap behind a range's `..` with a right operand, behind a spread's `..`, and behind a slice's `..` with a pattern; `GetGapInFrontOf`: the gap in front of a range's `..` with a left operand | FMT-BREAK-071, FMT-BREAK-072 |
| `ContinuationJoinRewriter.cs` | `IsJoinedGap` joins both gaps (also inside an element access behind `++`, `--`, `!`, since this rewriter runs before `ListElementInteriorJoinRewriter`) | FMT-BREAK-071, FMT-BREAK-015 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/PatternLineStartUtilities.cs` | New `KeepsOpeningDelimiterOnItsLine` (case-label pattern, or the pattern of a slice pattern); `StartsOwnLine` reads it | FMT-BREAK-022, FMT-BREAK-072 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs` | `VisitRecursivePattern` and `VisitParenthesizedPattern` read `KeepsOpeningDelimiterOnItsLine` instead of `IsIntroducedByCaseLabel`, so a slice's wrapped `{`/`(` is not moved to its own line | FMT-BREAK-022, FMT-BREAK-072 |
| `PrecheckPhase.cs`, `PrecheckPhase.JoinedGap.cs` | Two reason constants and their rows | FMT-UNSUP-017 |

### Disputed tests or scope

Each test below asserts a supported output for a comment, a directive, or a line break that FMT-UNSUP-017's rows "A range's `..`" and "A spread's or a slice's `..`" now refuse, or that FMT-BREAK-072 now joins:

- `Formatter.Test/Regression/LineBreaks/RangeOperatorJoinTests.BlockCommentBetweenTwoRangeOperatorsKeepsTheLineBreak` (`a[1 .. /* c */⏎..2]`), `…EndOfLineCommentBetweenTwoRangeOperatorsKeepsTheLineBreak` (`a[1 .. // c⏎..2]`), `…DirectiveBetweenTwoRangeOperatorsKeepsTheLineBreaks` (`#if DEBUG⏎#endif` between the `..` and `..2`): the trivia stands behind the outer range's `..`, in front of its right operand `..2` → refused (`a comment or directive next to the .. of a range`). The 05 handover says this class was run and not edited; it was green on the unchanged code only.
- `Formatter.Test/Unit/Precheck/UnsupportedBinaryOperatorCommentTests.CommentOutsideTheShapeIsSupported`, row "Behind a range operator" (`xs[1.. /* c */ 2]`) → refused.
- `Formatter.Test/Unit/Precheck/UnsupportedLinkDotNameCommentTests.CommentBehindADotThatIsNoLinkIsSupported`, row "Behind a range" (`Use(1.. /* c */ 2)`) → refused.
- `Formatter.Test/Unit/Precheck/UnsupportedLinkOperatorCommentTests.CommentNextToATokenThatIsNoLinkOperatorIsSupported`, rows "In front of a range" (`Use(1 /* c */ ..2)`) and "Behind a range" (`Use(1.. /* c */ 2)`) → refused.
- `Formatter.Test/Regression/Spacing/RangeOperatorSpacingTests`:
  - `CommentNextToTheRangeOperatorKeepsItsPlace` (`arr[1 /* c */ .. 2]`, `arr[1.. /* d */ 2]`) → refused.
  - `CommentBetweenASpreadAndARangeKeepsItsGap` (`[.. /* c */ ..n]`) → refused (spread row).
  - `LineBreakBetweenASpreadAndARangeIsKept`: row `a` (`[..⏎..n]`) now joins to `.. ..n` (FMT-BREAK-072, whose spec text gives `..⏎..5` → `.. ..5`); row `d` (`#if DEBUG⏎#endif` behind the spread's `..`) → refused.
  - `CommentBetweenARangeAndADotKeepsItsPlace` (`arr[i .. /* c */ .5]`) → refused.
  - `LineBreakBetweenARangeAndADotDoesNotGlueTheDots`: row `b` (`#if DEBUG⏎#endif` between `..` and `.5`) → refused; row `a` is unchanged.

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2108

### Changes

| File | What changed | Requirement |
|---|---|---|
| `JoinedGap.cs` | New gap `DeclarationSemicolon`; `ExpressionBodySemicolon` documented as joined where the body is kept | FMT-BREAK-009, FMT-UNSUP-017 |
| `JoinedGapUtilities.cs` | `GetSemicolonGap` is the one statement of which `;` is a joined gap: a local function without a body joins `StatementSemicolon` (`{ Body: null }` covers both bodiless and expression-bodied); using directive, extern alias, file-scoped namespace, field, event field, delegate, property, indexer, method-like without a body, accessor, and a `TypeDeclarationSyntax` without an opening brace → `DeclarationSemicolon`; the `;` behind a type's, an enum's, or a namespace's `}` stays `None` | FMT-BREAK-009, FMT-BREAK-051, FMT-STRUCT-031 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/DeclarationSemicolonLineBreakRewriter.cs` | Rewritten: its four `Visit…` overrides (field, event field, delegate, property with initializer) are gone; it walks the root's tokens once and joins every `;` whose `GetGap` is `DeclarationSemicolon` or `ExpressionBodySemicolon`, refusing the join across a directive or disabled text, through `LineBreakTriviaUtilities.JoinGaps` (the pattern of `ContinuationJoinRewriter`) | FMT-BREAK-009, FMT-BREAK-001 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AccessorListLayout.cs` | `CollapseAccessorTokensToSingleLine` no longer joins the accessor's `;`; the declaration-semicolon join, which runs before every caller of the layout (`LineBreakPhase` order: rewriter 46, layout callers 51, 53, 61), is its one owner | FMT-BREAK-009, FMT-BREAK-024 |
| `PrecheckPhase.cs`, `PrecheckPhase.JoinedGap.cs` | Reason `a comment in front of the ; of a declaration or a directive`; `DeclarationSemicolon` counts a comment only, like the statement and expression-body `;` | FMT-UNSUP-017 |

Decision 3 is carried out: which `;` that ends a statement, a declaration, or a directive is a joined gap is stated once, in `JoinedGapUtilities.GetSemicolonGap`, and the precheck, `ContinuationJoinRewriter` (statement `;`), and `DeclarationSemicolonLineBreakRewriter` (declaration and directive `;`) read it. The structural part stays well inside the bound: no new type, and the rewriter plus the layout shrink (see *Production diff size*).

### Disputed tests or scope

- **Scope — `sdd/formatter-architecture.md`, precheck row, no longer matches the code in one clause.** The row says "the accessor-list layout's join of an accessor's `;` (`AccessorListLayout`) find[s] the `;` [it joins] through `GetGap`". The layout no longer joins the accessor's `;` at all. FMT-BREAK-009 makes itself the one owner of that gap, and the rewriter that joins it runs before every caller of the layout. Keeping a second join gated on `GetGap` would always be true and would be a second owner. The clause should name `DeclarationSemicolonLineBreakRewriter` as the only join. That is the spec author's text.
- `Formatter.Test/Regression/Spacing/StrandedDocumentationTokenSpacingTests.TwoLineStrayDocumentationCommentInFrontOfAMemberTerminatorIsRefused` (handed over, FMT-UNSUP-017) asserts the location text `/// a`. With the default parse options, `public int M => 1 /// a⏎    /// b⏎        ;` holds `/// a⏎    /// b` as **one** documentation-comment trivia. The precheck reports a trivia's full span, as for every shape (`CreateFirstUnsupportedSyntax`), so the reported text is `/// a\n    /// b`. The reason and the start are correct; only the asserted shape text is shorter than the trivia.
- `Formatter.Test/Regression/Indentation/StrandedDocumentationLineStartTests.MemberTerminatorBehindStrayDocumentationCommentAndDirectiveTakesContinuationColumn` and `…AndDisabledTextTakesContinuationColumn` (FMT-INDENT-002) assert a formatted output for `int M => 1 /// x⏎#if …⏎#endif⏎;`. The `/// x` stands in front of a property expression body's `;` → refused by FMT-UNSUP-017's declaration-`;` row (the directive does not matter: the comment refuses on its own).
- `Formatter.Test/Regression/FullPipeline/TrailingDocumentationCommentPreservationTests.PreservesDelimitedDocumentationBeforeMemberSemicolon` asserts that `private int Only => 1 /** note */;` stays as written. It is now refused (answer 15A).
- `Formatter.Test/Regression/Structural/DeclarationClosingBraceSemicolonRemovalTests.SemicolonOfDeclarationWithoutBodyStaysBehindACommentOrDirective`, row "comment" (FMT-STRUCT-031), asserts that `class C<T>⏎    where T : class⏎⏎    // c⏎    ;` stays as written. A comment in front of the `;` of a type declared with `;` is now refused. The "directive" and "disabled text" rows pass.
- `Formatter.Test/Regression/Spacing/HorizontalSpacingRequirementTests.CommentOfTheRightTokenKeepsItsPlace`: as announced, it fails (the input is refused with the declaration-`;` reason). The spec author changed the example in 9e9cdc6, and the test implementer still has to update the test.
- `Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.VerifyFixIsOfferedForAClassWithoutBracesWithACommentInFrontOfItsSemicolon` and `…ForANestedClassWithoutBracesWithACommentInFrontOfItsSemicolon` (RH5110-003, LF and CRLF) assert a fix for `class C<T> where T : class⏎// c⏎;`. The formatter now refuses the class, so the fix is not applied. The change doc (question 8, RH5110 bullet) says the fix is no longer offered.
- `Analyzer.Test/Formatting/RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzerTests.VerifyCommentBetweenInitializerValueAndSemicolonIsDetectedAndFixed`, `…VerifyInitPropertyWithTrailingInitializerCommentIsDetectedAndFixed`, `…VerifyDocumentedPropertyWithTrailingInitializerCommentIsDetectedAndFixed`, and `…VerifyAccessorModifierWithTrailingInitializerCommentIsDetectedAndFixed`, plus `Analyzer.Test/Formatter/Formatting/RH5408SimpleAutoPropertiesShouldBeSingleLinedFormatterTests.VerifyFormatterFixesAutoPropertyWithTrailingInitializerComment`, all assert a fix or a formatted result for `… } = 1 /* note */;`. That is answer 11A's refused shape, so the fix is withheld (lead's decision 10, which converted only `VerifyGenericInitializer…`).
- `Analyzer.Test/Formatter/Formatting/RH6003SemicolonsMustBeSpacedCorrectlyFormatterTests.VerifyDocumentationCommentBeforeSemicolonStaysAnalyzerClean` asserts that `private int Second => 2 /** Trailing note. */;` is formatted. It is now refused (answer 15A).

### Deleted special cases

_N/A._ The change doc lists none under *Deleted*. The rewriter's four `Visit…` overrides, with their "property only with an initializer" condition, are the private list that decision 3 replaces. They are not special cases of `sdd/policy.md`.

### Architecture findings

_None._ (Decision 3's finding is carried out, see above.)

### Follow-up candidates

_None._

## Whole run

### Policy owners

- `rg -n "SemicolonToken" src/Reihitsu.Formatter/Pipeline/LineBreaks src/Reihitsu.Formatter/Pipeline/Precheck src/Reihitsu.Formatter/Pipeline/Core`: `JoinedGapUtilities.GetSemicolonGap` (the one statement), `DeclarationSemicolonLineBreakRewriter.SelectJoinableGaps` (reads it), `MemberLineStartRewriter` line 83 (line *start* behind a header `;`, FMT-BREAK-064; a different decision), `PrecheckPhase.GetSpanTokens` (the `for` header terminator of FMT-UNSUP-004; a different decision). No other private list of declaration `;`s remains in the line-break phase.
- `rg -n "DotDotToken|SlicePattern|SpreadElement|YieldKeyword|GotoKeyword|ExternAlias|UsingDirectiveSyntax" src/Reihitsu.Formatter/Pipeline/LineBreaks src/Reihitsu.Formatter/Pipeline/Precheck`: `PatternLineStartUtilities.KeepsOpeningDelimiterOnItsLine` (slice), `LineBreakAssignmentRewriter.NormalizeUsingAlias`/`VisitUsingDirective` (the alias's `=`, FMT-BREAK-016; a different gap), `MemberLineStartRewriter` (directive line starts, FMT-BREAK-064), `PrecheckPhase` line 832 (FMT-UNSUP-022, behind the alias's `=`), and `PrecheckPhase.RegionInsideMember` (FMT-UNSUP-023). None of them states one of the new gaps.
- FMT-BREAK-022's exception list: `PatternLineStartUtilities` is its one statement. `LineBreakInitializerRewriter` and `StartsOwnLine` read it. `BinaryOperatorLineBreakRewriter` line 265 keeps reading `IsIntroducedByCaseLabel` for the chain construct of a case label, which is a different decision.

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 9 files changed, 301 insertions(+), 146 deletions(-). Most of that is XML documentation. Counted without comment and blank lines: about 110 code lines added and 61 removed, including 7 reason constants and 7 enum members. The decision-3 part (`DeclarationSemicolonLineBreakRewriter`, `AccessorListLayout`, `GetSemicolonGap`) is smaller after the change than before. No new type. One new private method (`JoinedGapUtilities.GetUsingDirectiveHeadGap`) and one new internal method (`PatternLineStartUtilities.KeepsOpeningDelimiterOnItsLine`), each with a single consumer set inside the line-break phase and the precheck.

### Tests run

All runs Debug, with `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=…/sdd/work/token-alone-joins/timing.log`:

- `scripts/test.sh --configuration Debug --project formatter --filter "<the 17 classes of 05's command>|FullyQualifiedName~.RangeOperatorJoinTests."`: Failed 7, Passed 1858. The failures are `TwoLineStray…`, the three `RangeOperatorJoinTests`, the two `StrandedDocumentationLineStartTests`, and `PreservesDelimitedDocumentationBeforeMemberSemicolon`, all disputed above.
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.Precheck.|…Regression.Precheck.|…Regression.LineBreaks.|…Unit.LineBreaks."`: Failed 7, Passed 6640. These are the four range rows of the three precheck classes and the three `RangeOperatorJoinTests`, all disputed.
- `scripts/test.sh --configuration Debug --project formatter --filter "<RangeOperatorSpacingTests, KeptDeclarationSemicolonColumnTests, UsingDirectiveCommentTextTests, HorizontalSpacingRequirementTests, HorizontalSpacingRewriterTests, DeclarationClosingBraceSemicolonRemovalTests, EmptyTypeDeclarationTrailingSemicolonTests, StructuralTransformRequirementTests, ExpressionBodiedAccessorTests, LabelColonSpacingTests>"` (classes picked by `rg` for the newly refused shapes): Failed 8, Passed 310. All 8 are listed above.
- `scripts/test.sh --configuration Debug --project formatter --filter "<ExpressionBodiedTransformTests, ThrowOperandPrecedenceExpressionBodyTests, DeclarationClosingBraceSemicolonDirectiveInsideTests, ExpressionBodiedMethodTests>"`: Passed 96.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~.RH3209|~.RH3210|~.RH5110|~.RH5113|~.RH5305|~.RH5306|~.RH5401|~.RH5408|~.RH5419"`: Failed 9, Passed 1093. These are the 4 RH5110 data rows and the 5 RH5408 tests, all disputed.
- `scripts/test.sh --configuration Debug --project analyzer --filter "~.RH5412|~.RH3206|~.RH3207|~.RH3204|~.RH6003|~.RH7207"`: Failed 1 (`VerifyDocumentationCommentBeforeSemicolonStaysAnalyzerClean`, disputed), Passed 491.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~.RH3203"`: Passed 43.
- `scripts/test.sh --configuration Debug --project cli --filter "FullyQualifiedName~CliTokenAloneGapEndToEndTests"`: Passed 13.
- `scripts/test.sh --configuration Debug --project architecture`: Failed 1, Passed 330. `SpecConsistencyTests…UsesListsExactlyTheReferencedRequirements`: "formatter/horizontal-spacing.md: FMT-UNSUP-009 is referenced but missing from Uses". The reference comes from the spec author's parallel commit 9e9cdc6 (its new FMT-SPACE-014 text names FMT-UNSUP-009). It is not caused by this change, and the fix belongs to that spec author.

The rest of the Formatter and Analyzer projects was not run (role rule). Further existing tests holding one of the newly refused shapes may show up in the validator's full run. I looked for them with `rg` on `*/ ;`, a comment line above a lone `;`, comments next to `..`, and comments behind `using`/`goto`/`yield`/`extern`, and ran every class it found.

### Follow-up candidates

_None._
