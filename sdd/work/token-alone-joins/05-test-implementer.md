# Test implementer — token-alone-joins

Role: test implementer
Commit: see the commit that adds this file (subject "Tests for token-alone joins and their refusals [skip ci]")
Verdict: thoenissen/Reihitsu#2103 tests written; thoenissen/Reihitsu#2104 tests written; thoenissen/Reihitsu#2108 tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The tests come from the specs (diff against `a3b5b255`), the change doc, and the skeptic's matrices.

Where a test's expected output holds layout beyond the join itself (blank lines between using groups, switch-section braces, a collection expression's columns, a label's column), that layout was taken from today's formatter run on the already-joined input (`scripts/format.sh` on a copy), so the only difference a test checks is the join the spec asks for. The value of each join comes from the spec. One expected output could not be checked that way: the spec example of FMT-BREAK-072 with a slice's wrapped `{`/`(` (`SpecExampleSlicesWrappedPropertyAndParenthesizedPatternJoinTheRangeOperator`), whose columns are taken from the spec as written.

All new and changed tests were run against the unchanged production code. The tests marked "fails now" fail for the expected reason: an output mismatch, a missing refusal, or a fix still offered. The tests marked "passes now" pass.

## thoenissen/Reihitsu#2103

Head keywords of `yield`/`goto` and of directives, and their refusals (FMT-BREAK-070, FMT-UNSUP-017 rows 2–5).

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Formatter.Test/Regression/LineBreaks/HeadKeywordJoinTests.SpecExampleYieldAndGotoKeywordsJoin` | FMT-BREAK-070 spec example | AssertRuleResult | fails now |
| `…HeadKeywordJoinTests.SpecExampleGotoLabelAndValueJoin` | FMT-BREAK-070 | AssertRuleResult | fails now |
| `…HeadKeywordJoinTests.SpecExampleDirectiveHeadKeywordsAndNamesJoin` | FMT-BREAK-070 | AssertRuleResult | fails now |
| `…HeadKeywordJoinTests.SpecExampleIfBehindElseKeepsItsLineBreak` | FMT-BREAK-070 other side | AssertRuleResult | passes now |
| `…HeadKeywordJoinTests.StatementHeadJoinsWhereverTheStatementStands` | FMT-BREAK-070, places (accessor, operator, local function, nested switch) | AssertRuleResult | fails now |
| `…HeadKeywordJoinTests.DirectiveHeadJoinsInsideABlockScopedNamespace` | FMT-BREAK-070 | AssertRuleResult | fails now |
| `…HeadKeywordJoinTests.UnsafeAliasGlobalUsingAndAliasQualifiedNameJoin` | FMT-BREAK-070 (`global using static`, `global using unsafe`, `using unsafe`) | AssertRuleResult | fails now |
| `…HeadKeywordJoinTests.SectionWithAnotherMultiLineStatementKeepsItsBracesWhileTheGotoJoins` | FMT-BREAK-070 with FMT-SWITCH bracing | AssertRuleResult | fails now |
| `Formatter.Test/Unit/Precheck/UnsupportedTokenAloneGapCommentTests.SpecExampleCommentInAStatementsHeadIsUnsupported` | FMT-UNSUP-017 spec example, location (10,22) | AssertUnsupportedFor + location | fails now |
| `…SpecExampleCommentInADirectivesHeadIsUnsupported` | FMT-UNSUP-017 spec example, location (1,8) | AssertUnsupportedFor + location | fails now |
| `…EveryCommentAndDirectiveInEachGapIsUnsupported` (statement-head, goto-target, directive-head, directive-name rows) | FMT-UNSUP-017 gap × 6 comments × 3 directives (pragma, `#if false` disabled text, nullable) | AssertUnsupportedFor | fails now |
| `…DocumentationCommentInEachGapIsUnsupportedInEveryDocumentationMode` (same rows) | `/** */`, `///` behind code, `///` on its own line × None/Parse/Diagnose | AssertUnsupportedFor | fails now |
| `…ConditionalGroupInEachGapIsUnsupportedInEveryBuild` (same rows) | empty `#if X` group, X defined and not | AssertUnsupportedFor | fails now |
| `…TableExamplesAreUnsupported` (yield, goto default, goto label, global, unsafe alias, using name, global using name rows) | FMT-UNSUP-017 table examples | AssertUnsupportedFor | fails now |
| `…NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape` (directive name, goto label) | FMT-UNSUP-003 | FindUnsupportedSyntax | fails now |
| `…OutputOfTheNewJoinsIsNotUnsupported` (yield/goto and directive rows) | FMT-UNSUP-005 closure | format twice | passes now (the closure holds before and after) |
| `Cli.Test/EndToEnd/CliTokenAloneGapEndToEndTests.CommentInANewGapIsReportedAsUnsupported` (yield (7,15), extern alias name, using name, using static name, goto label, goto case value, unsafe alias name) | change doc questions 3, 9, 10: message and exit code 2 | Program.Main | fails now |

### Not covered and why

- `#region` is not used as the directive in the head and directive gaps: a `#region` there would meet FMT-UNSUP's region rules and blur which reason is reported. The pragma, nullable, `#if false`, and `#if X` directives cover the directive class.
- RH7207 (the result does not change, per the change doc): no test, because the output does not change.

## thoenissen/Reihitsu#2104

Range operands, spread/slice joins, and their refusals (FMT-BREAK-071, FMT-BREAK-072, FMT-BREAK-022 one element per line, FMT-UNSUP-017 range and spread rows, FMT-UNSUP-011 boundary).

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Formatter.Test/Regression/LineBreaks/RangeOperandJoinTests.SpecExampleRangeOperatorJoinsItsOperands` | FMT-BREAK-071 spec example | AssertRuleResult | fails now |
| `…RangeOperandJoinTests.RangeJoinsWhereverItStands` | FMT-BREAK-071 + FMT-BREAK-022 (field, property, assignment, tuple, lambda, switch arm, interpolation, nested range, `i++..`, `1.. ..2`, `1.. .5`, argument, element access, collection expression, return) | AssertRuleResult | fails now |
| `…RangeOperandJoinTests.LineBreakInsideAnOperandIsNotJoined` | FMT-BREAK-071 other side | AssertLineBreakIsKept | passes now |
| `…RangeOperandJoinTests.RangeOnOneLineIsKept` | FMT-BREAK-071 other side | AssertRuleResult | passes now |
| `Formatter.Test/Regression/LineBreaks/ListElementInteriorJoinTests.RangeWrappedBehindAPostfixOperatorIsJoined` (replaces `…KeepsItsLineBreak`) | FMT-BREAK-015 + FMT-BREAK-071: `start++`, `start--`, `index!` | AssertRuleResult | fails now (3 rows) |
| `Formatter.Test/Regression/LineBreaks/SpreadAndSliceJoinTests.SpecExampleSpreadAndSliceJoinWhatFollows` | FMT-BREAK-072 spec example | AssertRuleResult | fails now |
| `…SpreadAndSliceJoinTests.SpecExampleSlicesWrappedPropertyAndParenthesizedPatternJoinTheRangeOperator` | FMT-BREAK-072 + FMT-BREAK-022 (answer 12B; columns from the spec, not from a run) | AssertRuleResult | fails now |
| `…SpreadAndSliceJoinTests.SpreadAndSliceJoinWhateverFollows` | FMT-BREAK-072 (blank line, nested `..[`, `..(`, wrapped list pattern, `.. ..5`, case label) | AssertRuleResult | fails now |
| `…SpreadAndSliceJoinTests.SpreadAndSliceOnOneLineAreKept` | other side | AssertRuleResult | passes now |
| `UnsupportedTokenAloneGapCommentTests.SpecExampleCommentNextToADotDotIsUnsupported` | FMT-UNSUP-017 spec example, location (5,19) | AssertUnsupportedFor + location | fails now |
| `…EveryCommentAndDirectiveInEachGapIsUnsupported`, `…DocumentationComment…`, `…ConditionalGroup…` (range left, right, only right, only left, element access; spread; slice rows) | FMT-UNSUP-017 matrix | AssertUnsupportedFor | fails now |
| `…TableExamplesAreUnsupported` (`.. /* c */ ^1`, conditional group behind `..`, slice line comment) | FMT-UNSUP-017 | AssertUnsupportedFor | fails now |
| `…CommentInFrontOfTheDotDotOfARangeGivesTheRangesReason` | FMT-UNSUP-011/017 boundary | AssertUnsupportedFor | fails now |
| `…SpecExampleCommentsOutsideTheDotDotAndGotoGapsAreSupported` | FMT-UNSUP-017 other-side spec example (exact output) | AssertRuleResult | passes now |
| `…CommentsOutsideTheNewGapsAreSupported` (comma before spread or slice, inside an operand, in front of yield, and others) | FMT-UNSUP-017 other side | AssertSupported | passes now |
| `…FormatDocumentAsyncRefusesTheShape`, `…NodeLevelEntryPointsRefuseATargetThatHoldsTheShape` | FMT-UNSUP-017 at every entry point (range comment) | FormatDocumentAsync / FormatNode / FormatNodeInDocumentAsync / WithContext | fails now |
| `…NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape` (range right operand vs range) | FMT-UNSUP-003 | FindUnsupportedSyntax | fails now |
| `…OutputOfTheNewJoinsIsNotUnsupported` (range, spread, slice row) | FMT-UNSUP-005 | format twice | passes now |
| `Analyzer.Test/Formatting/RH5305…AnalyzerTests.VerifyFixJoinsTheOperatorOfASpreadElementAndItsExpression` (LF, CRLF) | RH5305-004 + FMT-BREAK-072, the change doc's `g` result | VerifyCodeFixWithEndOfLine | fails now |
| `…RH5305…VerifyNoFixIsOfferedForACommentBehindTheOperatorOfASpreadElement` | FMT-UNSUP-017 → fix withheld | VerifyNoCodeFixIsOffered | fails now |
| `CliTokenAloneGapEndToEndTests.CommentInANewGapIsReportedAsUnsupported` (range (5,19), spread) | change doc question 6 | Program.Main | fails now |
| `CliTokenAloneGapEndToEndTests.CommentsNextToTheNewGapsAreNotReported` | `--check` on the other side | Program.Main | passes now |

### Not covered and why

- RH5306 and RH5307 do not report the probed inputs (02-spec-author), so they have no result to pin.
- `RangeOperatorJoinTests` (FMT-BREAK-031, existing): its outputs do not change. It was run and passes, and it was not edited.

## thoenissen/Reihitsu#2108

A declaration's or a directive's `;` (FMT-BREAK-009 widened, FMT-BREAK-024 one owner, FMT-BREAK-051 local function without a body, FMT-UNSUP-017 declaration `;` row, FMT-UNSUP-004 for fields and event fields).

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Formatter.Test/Regression/LineBreaks/DeclarationSemicolonJoinTests.SpecExampleDeclarationAndDirectiveSemicolonsJoin` | FMT-BREAK-009 spec example | AssertRuleResult | fails now |
| `…DeclarationSemicolonJoinTests.SpecExampleDirectiveInFrontOfTheSemicolonKeepsItBelow` | FMT-BREAK-009 other side, FMT-BREAK-001, FMT-STRUCT-031 | AssertRuleResult | passes now |
| `…DeclarationSemicolonJoinTests.SemicolonJoinsWhateverStandsInFrontOfIt` | FMT-BREAK-009 + FMT-BREAK-024 (`int S { [Obsolete] get⏎; set; }` → one line) + FMT-BREAK-051 (local function without a body) | AssertRuleResult | fails now |
| `Formatter.Test/Regression/LineBreaks/LineBreakRequirementTests.DeclarationSemicolonAfterCommentIsRefused` (was `…IsNotJoined`) | FMT-BREAK-009, FMT-UNSUP-017 | AssertUnsupportedFor | fails now |
| `UnsupportedTokenAloneGapCommentTests.SpecExampleCommentInFrontOfTheSemicolonOfADeclarationIsUnsupported` | FMT-UNSUP-017 spec example, location (1,14) | AssertUnsupportedFor + location | fails now |
| `…EachCommentOfTheSpecExampleAloneIsUnsupported` (8 rows) | FMT-UNSUP-017 | AssertUnsupportedFor | fails now |
| `…CommentInFrontOfTheSemicolonOfEveryDeclarationIsUnsupported` | 30 declaration kinds × 6 comments; field and event field give FMT-UNSUP-004's reason | AssertUnsupportedFor | fails now (field and event-field rows pass now) |
| `…DocumentationCommentInFrontOfTheSemicolonOfEveryDeclarationIsUnsupported` | × `/** */`, `///` × 3 modes | AssertUnsupportedFor | fails now (field and event-field rows pass now) |
| `…DirectiveInFrontOfTheSemicolonOfEveryDeclarationIsSupported` | pragma, `#if false` text, `#if X` in both builds: supported, `;` stays below the directive | AssertSupported + line check | passes now |
| `…CommentInFrontOfTheSemicolonOfALocalFunctionWithoutABodyGivesTheStatementsReason` | FMT-UNSUP-017 + FMT-BREAK-051 | AssertUnsupportedFor | fails now |
| `…TableExamplesAreUnsupported` (file-scoped namespace, record rows) | FMT-UNSUP-017 | AssertUnsupportedFor | fails now |
| `…GapInsideDisabledTextIsNotChecked` | FMT-UNSUP-017 | AssertSupported | passes now |
| `…FindUnsupportedSyntaxAnswersForABuiltNode`, `…NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape` (arrow clause vs property) | FMT-UNSUP-003 | FindUnsupportedSyntax | fails now |
| `…OutputOfTheNewJoinsIsNotUnsupported` (declaration `;` rows and the FC-038 conversions: `int P => _v; /* c */`, `int Q => _v; // d`, `get => _v; /* s */`, `class D /* d */ { }`, `record E(int X) /* e */ { }`, `record F(int X) { } /* f */`) | FMT-UNSUP-005 | format twice | passes now |
| `Formatter.Test/Unit/Precheck/UnsupportedUnownedGapCommentTests.SpecExampleADirectiveInFrontOfTheSemicolonIsSupported` (was `SpecExampleKeptBodiesAndADirective…`) | FMT-UNSUP-017 new other-side example, FMT-STRUCT-007, FMT-BREAK-009 | AssertRuleResult | passes now |
| `UnsupportedExpressionBodyArrowCommentTests.SpecExampleCommentsOutsideTheGapAreSupported`, `…CommentOutsideTheGapIsSupported` | `int D => 1 /* c3 */;` and the "In front of the semicolon of a property" row removed (FMT-UNSUP-012 example) | AssertSupported | passes now |
| `UnsupportedExpressionBodyArrowLeadingCommentTests.SpecExampleCommentsOutsideBothGapsAreSupported`, `…CommentOutsideTheGapIsSupported` | the same rows removed | AssertSupported | passes now |
| `UnsupportedNameEqualsCommentTests.CommentOutsideTheGapIsSupported` | row "Behind the alias's target" (`using Text = System.Text /* c */;`) removed: now refused (covered by the declaration matrix) | AssertSupported | passes now |
| `Regression/Structural/GetOnlyMemberExpressionBodyTests.BlockCommentTrailingExpressionIsRefused`, `…LineCommentTrailingExpressionIsRefused`, `…CommentBeforeGetterSemicolonIsRefused` | FMT-STRUCT-015, FMT-UNSUP-017 (FC-042) | AssertUnsupportedFor | fails now |
| `Unit/DocumentationComments/DocumentationCommentRequirementTests.StrandedDocumentationBeforeSemicolonIsRefused` | FMT-DOC-003 new example | AssertUnsupportedFor | fails now |
| `Regression/Spacing/StrandedDocumentationTokenSpacingTests` — 10 member-terminator tests renamed to `…IsRefused`/`…AreRefused` | FMT-UNSUP-017 | AssertUnsupportedFor | fail now |
| `…StrandedDocumentationTokenSpacingTests.KeepsWhitespaceInFrontOfAndBehindStrayDocumentationComment` | FMT-SPACE-001 new example (`return o    /// stray⏎.ToString();`) | AssertRuleResult | passes now |
| `Regression/Indentation/StrandedDocumentationLineStartTests.MemberTerminatorBehindStrayDocumentationCommentIsRefused`, `…OwnLineCommentAndMemberTerminator…AreRefused` | FMT-UNSUP-017 | AssertUnsupportedFor | fail now |
| `Regression/FullPipeline/TrailingDocumentationCommentPreservationTests.BlockCommentBeforeMemberSemicolonIsRefused` | FMT-UNSUP-017 | AssertUnsupportedFor | fails now |
| `Regression/LineBreaks/AccessorListAccessorLineBreakTests.CommentInsideFollowingAccessorIsPreserved` | FMT-BREAK-025: comment moved to `Clamp(value, /* c */ 0)`, a supported place; output checked with `format.sh` | AssertRuleResult | passes now |
| `Analyzer.Test/Formatting/RH3209…DelimitedCommentInFrontOfTheGettersSemicolonOnTheExpressionsLineWithholdsFix` (was `DelimitedCommentTrailingTheExpressionStaysBehindIt`) | SHARED-GETONLY-003/006 | VerifyNoCodeFixIsOffered | fails now |
| `RH3210…DelimitedCommentInFrontOfTheGettersSemicolonOnTheExpressionsLineWithholdsFix` (new) | SHARED-GETONLY-003/006 | VerifyNoCodeFixIsOffered | fails now |
| `RH5110…CodeAroundTheClausesTests.VerifyNoFixIsOfferedForASemicolonBehindACommentOnTheClausesLine` (was `VerifyFixKeepsASemicolonBehindACommentOnTheClausesLine`) | RH5110-003, FMT-UNSUP-017 | VerifyNoCodeFixIsOffered (LF, CRLF) | fails now |
| `RH5110…VerifySpecificationExampleOfASemicolonOnALineOfItsOwnBehindTheLastClause` | RH5110-003 new example, FMT-BREAK-009 | VerifyEachCodeFixWithEndOfLine | fails now |
| `RH5401…VerifySpecificationExampleSemicolonOnALineOfItsOwnJoinsTheExpressionsLine` | RH5401-003 new example | VerifyCodeFixWithEndOfLine | fails now |
| `RH5401…VerifyFixIsWithheldWhenPropertyStaysOnSeveralLines` (+ `int Tail⏎=> 1 /* note */;`) | RH5401-004 spec example | VerifyNoCodeFixIsOffered | fails now |
| `RH5419…VerifySpecificationExampleSemicolonOnALineOfItsOwnJoinsTheExpressionsLine` | RH5419-003 new example | VerifyCodeFixWithEndOfLine | fails now |
| `RH5419…VerifySpecificationExampleOfWithheldFixes` (+ `int this[decimal d]⏎=> 1 /* note */;`) | RH5419-004 spec example | VerifyNoCodeFixIsOffered | fails now |
| `RH5408…VerifyGenericInitializerWithACommentInFrontOfTheSemicolonIsReportedWithoutAFix` (was `…WithTrailingCommentIsDetectedAndFixed`) | RH5408-003/005, FMT-UNSUP-017: the fix asks `FindUnsupportedSyntax`, so it is withheld | VerifyNoCodeFixIsOffered | fails now |
| `Analyzer.Test/Formatter/Formatting/RH5113…FormatterTests.VerifyFormatterJoinsExpressionBodiedPropertySemicolon` (was `…KeepsExpressionBodiedPropertySemicolon`) | FMT-BREAK-009 (RH5113's new Why: an expression body's `;` is not its shape) | VerifyFormatter(input, expected) | fails now |
| `RH5113…VerifySemicolonBehindACommentOnTheLineAboveIsNotReportedAndRefusedByTheFormatter` | analyzer clean, formatter refuses | Verify + FormatSyntaxTree | fails now |
| `CliTokenAloneGapEndToEndTests.CommentInANewGapIsReportedAsUnsupported` (using `;` (1,14), accessor `;` (3,17), local function `;`) | change doc questions 8, 10, 11 | Program.Main | fails now |

### Not covered and why

- A `union` declared with a `;` (FMT-BREAK-009 list): it is not in the declaration matrix, because the union needs C# 15 parse options that the shared wrappers do not set. Every other kind in the list is covered.
- `HorizontalSpacingRequirementTests.CommentOfTheRightTokenKeepsItsPlace` (FMT-SPACE-014, `int P => 1 /** x */;`, `int Q => 1 /** y */ ;`) is left unchanged. Its spec example is now a refused shape, so the spec contradicts itself (see Whole run). The test will fail once the refusal ships.
- `HorizontalSpacingRewriterTests` near line 669 and near line 756 (phase-only, stray doc comment in front of a member `;`): these run the spacing phase alone, not the precheck, so they are not affected.
- RH5408 analyzer-only tests with a comment in front of a `;` on its own line (`VerifyBlockCommentBeforeSemicolonOnItsOwnLineIsNotReported` and its siblings): no diagnostic and no formatter involved, so nothing changes.

## Whole run

### Spec findings (for the lead and the spec author)

1. **FMT-SPACE-014 example contradicts FMT-UNSUP-017.** `sdd/specs/formatter/horizontal-spacing.md` (FMT-SPACE-014 example, `int P => 1 /** x */;` and `int Q => 1 /** y */ ;`) shows a comment in front of a property's `;` being formatted, and FMT-UNSUP-017 now refuses that comment. Its test `HorizontalSpacingRequirementTests.CommentOfTheRightTokenKeepsItsPlace` is left unchanged and will fail after the implementation. The example needs another right token for the comment.
2. **FMT-STRUCT-015 still says the accessor list is kept for a comment "before the getter's semicolon"** (`structural-transforms.md` line 746). That clause is dead, because the shape is refused (FC-042). The three get-only tests were converted to refusals.
3. **RH5408 is not named in the change doc.** Its fix asks `ReihitsuFormatter.FindUnsupportedSyntax` and so is withheld on `… = new Dictionary<int, string>() /* note */;` (a property initializer's `;` behind a comment). The existing fix test was converted to "reported without a fix". The change doc's list of code fixes that are no longer offered (question 8) names RH5401, RH5419, RH3209, RH3210, and RH5110, but not RH5408. RH5408-005 does not say that the fix is withheld when the formatter refuses the property.
4. **`yield return /* c */ 1;` is already refused today** under `a comment or directive between return, throw, await, or new and what follows it`. This was found when a planned "other side" row failed. It is not a gap of this run, so the row was dropped. It is recorded here in case the spec means the `return` of `yield return` to be outside KeywordOperand.

### Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=… scripts/test.sh --project formatter --filter "FullyQualifiedName~.HeadKeywordJoinTests.|…~.RangeOperandJoinTests.|…~.SpreadAndSliceJoinTests.|…~.DeclarationSemicolonJoinTests.|…~.ListElementInteriorJoinTests.|…~.LineBreakRequirementTests.|…~.UnsupportedTokenAloneGapCommentTests.|…~.GetOnlyMemberExpressionBodyTests.|…~.UnsupportedExpressionBodyArrowCommentTests.|…~.UnsupportedExpressionBodyArrowLeadingCommentTests.|…~.UnsupportedNameEqualsCommentTests.|…~.UnsupportedUnownedGapCommentTests.|…~.StrandedDocumentationTokenSpacingTests.|…~.StrandedDocumentationLineStartTests.|…~.TrailingDocumentationCommentPreservationTests.|…~.AccessorListAccessorLineBreakTests.|…~.DocumentationCommentRequirementTests."
#   Failed 862, Passed 995, Total 1857 — every failure is a new or changed test listed above
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=… scripts/test.sh --project analyzer --filter "<RH3209|RH3210|RH5110 CodeAround|RH5401|RH5419|RH5408|RH5113 formatter|RH5305 classes>"
#   Failed 19, Passed 719 — the 19 are the new or changed tests listed above
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=… scripts/test.sh --project cli --filter "FullyQualifiedName~CliTokenAloneGapEndToEndTests"
#   Failed 12 (each refusal row), Passed 1 (neighbours --check)
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=… scripts/test.sh --project architecture
#   Passed 331
scripts/format.sh <every changed test file>
```

The implementer's green bar: every test above passes, except `HorizontalSpacingRequirementTests.CommentOfTheRightTokenKeepsItsPlace`, which waits on spec finding 1.

### Follow-up candidates

None. The spec findings above belong to this run's spec, not to a later issue.
