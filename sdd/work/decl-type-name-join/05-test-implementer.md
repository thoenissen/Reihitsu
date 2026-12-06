Role: test implementer
Commit: 51da213
Verdict: #1829: tests written; #2102: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the spec diff (`git diff origin/main -- sdd/specs`) and the accepted change doc `sdd/changes/2026-12/declaration-head-joins.md`. For fixtures beyond the spec examples, the expected output is the input with only the gap joined, written in the shape the requirements give the same declaration written on one line; I confirmed each with `scripts/format.sh` on the current head, where every expected output stays unchanged (FMT-BREAK-056: "laid out by the requirements that lay it out when it is written on one line"). No expected value was taken from a patched copy of the code (FC-035). All inputs and expected outputs compile with `scripts/compile-fixture.sh`; the only errors are CS0227 (`/unsafe`) in the three fixtures that use `unsafe`.

Both issues share one spec diff and one test set. The section for thoenissen/Reihitsu#2102 lists the tests that cover its own cases.

## thoenissen/Reihitsu#1829

### Tests

"Fails" means the test fails on the head before the production change, as it should. Each failure was checked: the formatter tests fail on `Formatter output mismatch` with the line break still in the gap, and the code-fix tests fail because no fix was offered (`Iterative code fix application` with the source unchanged) or because the fix result still holds the line break. "Passes" means it passes today and has to keep passing (boundary or characterization).

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/DeclarationTypeNameJoinTests.cs` (helper `FormatterTestsBase.AssertRuleResult`, LF and CRLF, second pass, phase stability, unless stated otherwise):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleEveryDeclarationKindJoinsItsTypeAndName | FMT-BREAK-056 | AssertRuleResult | Fails |
| SpecExampleOnlyTheFirstDeclaratorJoinsAndADesignationBehindAPatternStays | FMT-BREAK-056, FMT-SPACE-021 | AssertRuleResult | Fails |
| SpecExampleCommentInTheGapKeepsTheLineBreak | FMT-BREAK-056 | AssertRuleResult (unchanged) | Passes |
| SpecExampleAutoPropertyAndSplitFieldsFollowTheJoinedHead | FMT-BREAK-056, FMT-BREAK-024, FMT-STRUCT-021 | AssertRuleResult | Fails |
| AutoPropertyWithAccessorsOnTheirOwnLinesIsLaidOutOnOneLineInOnePass | FMT-BREAK-056, FMT-BREAK-024; FC-010, FC-012 | AssertRuleResult | Fails |
| ConstFieldAndFixedSizeBufferJoinTheirName | FMT-BREAK-056 | AssertRuleResult | Fails |
| ConstRefAndUsingLocalsJoinTheirName | FMT-BREAK-056 | AssertRuleResult | Fails |
| ForUsingAndFixedStatementDeclarationsJoinTheirName | FMT-BREAK-056 | AssertRuleResult | Fails |
| ExplicitInterfaceMembersAndAnEventWithAccessorsJoinTheirName | FMT-BREAK-056; FC-024 | AssertRuleResult | Fails |
| MethodsOfEveryShapeJoinTheirName | FMT-BREAK-056; FC-024 | AssertRuleResult | Fails |
| LocalFunctionsWithAModifierAndAnAttributeJoinTheirName | FMT-BREAK-056 | AssertRuleResult | Fails |
| DelegateAndOperatorsJoinTheReturnTypeAndTheTokenBehindIt | FMT-BREAK-056; FC-024 | AssertRuleResult | Fails |
| ForEachVariantsJoinTheirLoopVariable | FMT-BREAK-056 | AssertRuleResult | Fails |
| DeclarationExpressionsInAnArgumentAndATupleJoinTheirDesignation | FMT-BREAK-056, FMT-BREAK-015 | AssertRuleResult | Passes (FMT-BREAK-015 joins these inside a list element today; the owner moves, the output does not) |
| DeclarationPatternsInACaseLabelAndASwitchArmJoinTheirDesignation | FMT-BREAK-056 | AssertRuleResult | Fails |
| DeclarationPatternsInsideOtherPatternsJoinTheirDesignation | FMT-BREAK-056; FC-012, FC-027 | AssertRuleResult | Fails |
| VarPatternsJoinTheirDesignation | FMT-BREAK-056, FMT-SPACE-024 | AssertRuleResult | Fails |
| TypedRangeVariableOfAJoinClauseJoinsItsName | FMT-BREAK-056 | AssertRuleResult | Fails |
| TypesThatEndInABracketAnAngleBracketAPointerOrAParenthesisAreSpacedFromTheName | FMT-BREAK-056, FMT-BREAK-031, FMT-SPACE-021 | AssertRuleResult | Fails |
| VerbatimIdentifierIsSpacedFromTheType | FMT-BREAK-056, FMT-BREAK-031, FMT-SPACE-021; FC-023 | AssertRuleResult | Fails |
| BlankLinesBehindAMethodsTypeGoWithTheJoin | FMT-BREAK-056 | AssertRuleResult | Fails |
| DesignationBehindAListPatternKeepsItsLineBreak | FMT-BREAK-056 | AssertLineBreakIsKept | Passes |
| LaterDeclaratorsOfALocalKeepTheirLines | FMT-BREAK-056 | AssertRuleResult | Fails |
| LaterDeclaratorsOfAnEventFieldAForInitializerAndAUsingStatementKeepTheirLines | FMT-BREAK-056 | AssertRuleResult | Fails |
| BareGapIsJoinedNextToAGapWithACommentThatKeepsItsLineBreak | FMT-BREAK-056, FMT-BREAK-001; FC-003 | AssertRuleResult | Fails |
| BlockCommentOnTheLineOfTheTypeKeepsTheLineBreak | FMT-BREAK-056, FMT-BREAK-001; FC-019, FC-021 | AssertRuleResult (unchanged) | Passes |
| BlockCommentOnItsOwnLineKeepsTheLineBreaks | FMT-BREAK-056, FMT-BREAK-001; FC-019 | AssertLineBreakIsKept | Passes |
| DelimitedDocumentationCommentOnItsOwnLineKeepsTheLineBreak | FMT-BREAK-056, FMT-BREAK-001; FC-040 | AssertLineBreakIsKept | Passes |
| SingleLineDocumentationCommentOnItsOwnLineKeepsTheLineBreak | FMT-BREAK-056, FMT-BREAK-001; FC-040 | AssertLineBreakIsKept | Passes |
| ConditionalGroupKeepsTheLineBreaks | FMT-BREAK-056, FMT-BREAK-001; FC-005, FC-020 | AssertRuleResult (unchanged) | Passes |
| ConditionalGroupWithDisabledTextKeepsTheLineBreaks | FMT-BREAK-056, FMT-BREAK-001; FC-020 | AssertRuleResult (unchanged) | Passes |
| PragmaDirectiveKeepsTheLineBreaks | FMT-BREAK-056, FMT-BREAK-001; FC-020 | AssertRuleResult (unchanged) | Passes |
| PragmaDirectiveBehindTheTypeOfALocalKeepsTheLineBreaks | FMT-BREAK-056, FMT-BREAK-001; FC-020 | AssertRuleResult (unchanged) | Passes |
| ConditionalGroupBehindTheTypeOfAFieldWithOneDeclaratorKeepsTheLineBreaks | FMT-BREAK-056, FMT-BREAK-001; FC-020 | AssertRuleResult (unchanged) | Passes |
| CommentOnItsOwnLineBehindTheTypeOfALocalIsRefused | FMT-BREAK-056, FMT-UNSUP-004 | AssertUnsupportedFor | Passes |
| CommentsInTheGapOfEveryOtherDeclarationKindKeepTheLineBreak | FMT-BREAK-056, FMT-BREAK-001; FC-016, FC-019 | AssertRuleResult (unchanged) | Passes |
| FormatNodeJoinsTheTypeAndTheNameOfAProperty | FMT-BREAK-056; FC-028 | `ReihitsuFormatter.FormatNode`, LF and CRLF | Fails |
| FormatNodeInDocumentAsyncJoinsTheTypeAndTheNameOfTheTargetMethodOnly | FMT-BREAK-056; FC-028, FC-030 | `ReihitsuFormatter.FormatNodeInDocumentAsync`, LF and CRLF | Fails |

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/DeclarationHeadKeywordJoinTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleDelegateEventAndOperatorKeywordsJoinTheTokenBehindThem | FMT-BREAK-057 | AssertRuleResult | Fails |
| EventKeywordOfAnEventWithAccessorsJoinsTheType | FMT-BREAK-057 | AssertRuleResult | Fails |
| DelegateKeywordOfANestedDelegateJoinsAGenericReturnType | FMT-BREAK-057 | AssertRuleResult | Fails |
| ExplicitConversionAndBooleanOperatorKeywordsJoinTheTokensBehindThem | FMT-BREAK-057 | AssertRuleResult | Fails |
| CheckedOperatorKeywordsJoinTheTokensBehindThem | FMT-BREAK-057, FMT-BREAK-031 | AssertRuleResult | Fails |
| OperatorKeywordJoinsACompoundAssignmentOperatorToken | FMT-BREAK-057 | AssertRuleResult | Fails |
| ExplicitKeywordJoinsTheExplicitInterfaceSpecifierOfAConversion | FMT-BREAK-057; FC-024 | AssertRuleResult | Fails |
| BlankLineBehindTheDelegateKeywordGoesWithTheJoin | FMT-BREAK-057 | AssertRuleResult | Fails |
| BareKeywordGapIsJoinedNextToAKeywordGapWithACommentThatKeepsItsLineBreak | FMT-BREAK-057, FMT-BREAK-001; FC-003, FC-021 | AssertRuleResult | Fails |
| BlockCommentOnItsOwnLineBehindTheDelegateKeywordKeepsTheLineBreaks | FMT-BREAK-057, FMT-BREAK-001; FC-019 | AssertLineBreakIsKept | Passes |
| ConditionalGroupBehindTheImplicitKeywordKeepsTheLineBreaks | FMT-BREAK-057, FMT-BREAK-001; FC-020 | AssertRuleResult (unchanged) | Passes |
| PragmaDirectiveBehindTheEventKeywordOfAnEventWithAccessorsKeepsTheLineBreaks | FMT-BREAK-057, FMT-BREAK-001; FC-020 | AssertRuleResult (unchanged) | Passes |
| BlockCommentBehindTheEventKeywordOfAnEventFieldIsRefused | FMT-BREAK-057, FMT-UNSUP-004 | AssertUnsupportedFor | Passes |
| ConditionalGroupWithDisabledTextBehindTheOperatorKeywordKeepsTheLineBreaks | FMT-BREAK-057, FMT-BREAK-001; FC-020 | AssertRuleResult (unchanged) | Passes |
| DelimitedDocumentationCommentBehindTheDelegateKeywordKeepsTheLineBreak | FMT-BREAK-057, FMT-BREAK-001; FC-040 | AssertLineBreakIsKept | Passes |

Added to `tests/Reihitsu.Formatter.Test/Regression/Spacing/DeclaredNameSpacingTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleMembersAndALocalFunctionAreSpacedFromWhatTheyDeclare | FMT-SPACE-021 | AssertRuleResult | Fails |
| GenericAndRefReturnTypesAreSpacedFromTheName | FMT-SPACE-021 | AssertRuleResult | Fails |
| JoinedMemberTypeIsSpacedLikeTheSameMemberOnOneLine | FMT-SPACE-021, FMT-BREAK-056, FMT-BREAK-031 | AssertRuleResult | Fails |
| GapInFrontOfTheParameterListOfAConversionToANullableTypeIsNotDecidedByTheRule | FMT-SPACE-021 | AssertRuleResult (unchanged) | Passes |

Code-fix tests added (LF and CRLF through `DataRow`; `Verify` runs the fix, Fix All, and re-analysis):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixJoinsTheReturnTypeAndTheNameAndSpacesANullableReturnType | SHARED-BODY-003, FMT-BREAK-056, FMT-SPACE-021; FC-007, FC-008, FC-032 | Verify (two diagnostics, Fix All) | Fails |
| RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests.VerifyFixJoinsTheReturnTypeAndTheOperatorKeyword | SHARED-BODY-003, FMT-BREAK-056; FC-032 | VerifyCodeFixWithEndOfLine | Fails |
| RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedAnalyzerTests.VerifyFixJoinsALineBreakBetweenTheTypeAndTheName | RH5401-003, RH5401-004, FMT-BREAK-056; FC-028, FC-032 | Verify | Fails |
| RH5419…AnalyzerTests.VerifyFixIsWithheldForALineCommentBetweenTheTypeAndThis | RH5419-004; FC-003 | VerifyNoCodeFixIsOffered | Passes |
| RH5419…AnalyzerTests.VerifyFixIsWithheldForADirectiveBetweenTheTypeAndThis | RH5419-004; FC-003, FC-005 | VerifyNoCodeFixIsOffered | Passes |
| RH5419…AnalyzerTests.VerifySpecificationExampleLineBreakBehindTheTypeDoesNotWithholdTheFix | RH5419-004 | Verify (two diagnostics, Fix All) | Fails |

Existing tests changed, because their expected output held a line break that the change doc or the spec diff now joins:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| ContinuationJoinTests.SpecExampleInOfAForEachStatementAndStackallocJoin (`foreach (var⏎y in xs)` now joined; FMT-BREAK-041 example changed) | FMT-BREAK-041, FMT-BREAK-056 | AssertRuleResult | Fails |
| FieldDeclarationSplitTests.LineBreaksInsideAndBehindTheHeadAreRepeatedAndJoinedInEveryField (renamed from …AreRepeatedInEveryField; FMT-STRUCT-021 example) | FMT-STRUCT-021, FMT-BREAK-056 | AssertRuleResult | Fails |
| FieldDeclarationSplitTests.LineBreakBehindTheTypeIsJoinedInEveryField (renamed from …IsRepeatedInEveryField) | FMT-STRUCT-021, FMT-BREAK-056 | AssertRuleResult | Fails |
| FieldDeclarationSplitTests.LineBreakBehindAGenericTypeIsJoinedInEveryField (renamed) | FMT-STRUCT-021, FMT-BREAK-056 | AssertRuleResult | Fails |
| FieldDeclarationSplitTests.LineBreakBehindTheTypeIsJoinedForDeclaratorsWithInitializers (renamed; three fields) | FMT-STRUCT-021, FMT-BREAK-056 | AssertRuleResult | Fails |
| FieldDeclarationSplitTests.LineBreakBehindTheTypeIsJoinedAndLineBreakBehindACommaStandsInNoField (renamed) | FMT-STRUCT-021, FMT-BREAK-056 | AssertRuleResult | Fails |
| FieldDeclarationSplitTests.SingleDeclaratorWithLineBreakBehindTheTypeIsJoinedAsASplitField (renamed; had no tag) | FMT-BREAK-056 | AssertRuleResult | Fails |
| FieldDeclarationSplitTests.WhitespaceOnlyTriviaBeforeFirstDeclaratorIsUnchanged (expected value only; name and tag kept) | FMT-STRUCT-021 | AssertRuleResult | Fails |
| RH5419…AnalyzerTests.VerifyFixJoinsALineBreakBetweenTheTypeAndThis (was VerifyFixIsWithheldForALineBreakBetweenTheTypeAndThis; now asserts the fix) | RH5419-003, RH5419-004 | Verify | Fails |
| RH5419…AnalyzerTests.VerifyFixJoinsALineBreakBetweenTheTypeAndAnExplicitInterfaceName (was VerifyFixIsWithheldFor…; now asserts the fix) | RH5419-003, RH5419-004 | Verify | Fails |
| RH5419…AnalyzerTests.VerifySpecificationExampleOfWithheldFixes (the entry `int⏎this[decimal …]` became `int // note⏎this[decimal …]`, as in the RH5419-004 example) | RH5419-001, RH5419-004 | VerifyNoCodeFixIsOffered | Passes |
| RH7101DoNotCombineFieldsAnalyzerTests.VerifyFixLaysOutAFirstDeclaratorWithoutACommentAsTheFormatterLaysItOut | RH7101-004, FMT-BREAK-056 | Verify | Fails |
| RH7101DoNotCombineFieldsAnalyzerTests.FixRepeatsLineBreaksInsideAndBehindTheHeadInEveryField | FMT-STRUCT-021, FMT-BREAK-056, RH7101-004 | Verify (Fix All, three diagnostics) | Fails |
| RH7101DoNotCombineFieldsAnalyzerTests.FixJoinsALineBreakBehindTheTypeInEveryField (renamed from FixRepeatsALineBreakBehindTheTypeInEveryField) | FMT-STRUCT-021, FMT-BREAK-056, RH7101-004 | VerifyCodeFixWithEndOfLine | Fails |
| RH7101DoNotCombineFieldsFormatterTests.VerifyFormatterRepeatsLineBreaksInsideAndBehindTheHeadInEveryField | FMT-STRUCT-021, FMT-BREAK-056 | VerifyFormatter | Fails |
| RH2001PrivateAutoPropertiesShouldNotBeUsedTriviaTests.VerifyFixIsOfferedForANameOnItsOwnLineWithoutCommentOrDirective (and its …CarriageReturnLineFeed twin; shared constant `NameOnItsOwnLineFixedSource` now `private int _value;`) | RH2001-004, RH2001-007, SHARED-FIX-007, FMT-BREAK-056 | Verify | Fails |

Existing tests I checked and left unchanged, because they hold the line break for a reason that stays:
- `RH7101DoNotCombineFieldsCommentAndDirectiveTests` (comment at column zero, `/* c */`, `/** c */` in front of the first declarator): the comment keeps the line break, and the fix is still withheld.
- `RH2001PrivateAutoPropertiesShouldNotBeUsedTriviaTests` comment-line, directive-line, and `#if NEVER` sources: kept.
- `RH5111AssignmentsMustHaveProperLineBreaksLaterLineTests` (`int⏎a = Other(1,⏎2);`, lines 798–817): RH5111's target starts behind the gap, so the expected `int⏎    a = …` stays (skeptic's entry-point cell); this test pins that cell. `RH5111…FixGuardTests` hold directives in the gap.
- `ContinuationLineIndentationTests.FirstDeclaratorBehindEndifDirectlyBehindTheTypeIsIndentedOneLevel`, `ListElementInteriorJoinTests` lines 1811–1832 (directives in the gap), `UnsupportedVariableDeclarationTests` (comments, refused), `RH5041…`, `RH6015…` (the gap in front of `?` is inside the type), `SyntaxNodeUtilitiesTests.CanJoinSignatureOntoAccessorListReturnsFalseForSignatureWrappedBehindTypeWithoutModifiers` (the Core helper does not change).
- `DeclaredNameSpacingTests.JoinedRangeVariableIsSpacedLikeTheSameRangeVariableOnOneLine` and `ListElementInteriorJoinTests` `out var⏎value` cases: same output under the new owner.

How I searched for the changed outputs: `rg` over `tests/**/*.cs` (every test file is `.cs`) for a line that holds only modifiers and a type, followed by a line that starts with a name or `this` (multiline pattern), for lines that end with `delegate`, `event`, `implicit`, `explicit`, `operator`, or `checked`, for a line that starts with `operator`, and for a member type written against its name (`int?Get(`, `[]P`, `?operator`, `]this`). Every hit is listed above or is a false positive (statements, `checked` blocks, anonymous methods, `new T` initializers).

### Scenarios (bug fix)

_N/A._ Behavior change.

### Not covered, and why

- **Parameter and tuple-element gaps** (owned by FMT-BREAK-015): pinned by `ListElementInteriorJoinTests.ParameterWrappedBetweenTypeAndNameIsJoined`, `IndexerParameterWrappedBetweenTypeAndNameIsJoined`, `TupleTypeElementWrappedBetweenTypeAndNameIsJoined`.
- **Lambda return type** (FMT-BREAK-045): pinned by `LambdaReturnTypeJoinTests`.
- **Comment in a variable declaration's or event field's type gap, refused** (FMT-UNSUP-004): pinned by `UnsupportedVariableDeclarationTests` (`int /* c1 */ a`, `event Action /* c */ Changed`, the documentation-style comment cell). I added only the own-line `// c` local cell and the comment behind `event`.
- **Directive in a field with several declarators, refused** (FMT-UNSUP-010): pinned by `FieldDeclarationSplitTests.DirectiveBeforeFirstDeclaratorIsUnsupported`.
- **Directive behind a local's type, kept**: `#if` pinned by `ContinuationLineIndentationTests.FirstDeclaratorBehindEndifDirectlyBehindTheTypeIsIndentedOneLevel`; I added `#pragma`.
- **`out var⏎x` inside an argument**: pinned by `ListElementInteriorJoinTests`; `out int⏎x` and `(int⏎c, int d) = t` are in `DeclarationExpressionsInAnArgumentAndATupleJoinTheirDesignation`.
- **RH5111 entry-point cell**: pinned by `RH5111AssignmentsMustHaveProperLineBreaksLaterLineTests` (above). `FormatNodeInDocumentWithContextAsync` is reached through every RH7101 test above (FMT-PIPE-029).
- **Type declaration keyword and name (`class⏎C`)**: FMT-BREAK-056 says it is not this requirement's and no requirement decides it; it is follow-up candidate 1 of `00-lead.md`. No test, so the follow-up is not pinned against.
- **`delegate⏎(int x) { }` (anonymous method) and `delegate*<…>` (function pointer)**: no declaration keyword, not FMT-BREAK-057's; the anonymous method is already joined by another owner, and the function pointer's interior is pinned by `ListElementInteriorJoinTests.FunctionPointerTypeWrappedInsideItsSyntaxIsJoinedWithoutSpaces`.
- **`catch (Exception⏎)`**: no name, so no gap.
- **The same declarator written twice**: does not compile (CS0128).
- **Matrices not applicable**: *Both sides of a removed token* (no token is removed); *Documentation-comment ownership* (no declaration, first token, modifier, or attribute list moves; the `///` and `/** */` cells of the trivia matrix are covered above); *Tokens that touch once elastic trivia is removed* (no fix builds nodes for this).
- **Matrices applied**: *Trivia in a gap* — none, `/* */` on the type's line and on its own line, `/** */`, `///`, end-of-line `//`, `#if`/`#endif`, `#if false` with disabled text, `#pragma`, on the method gap (family b), with a spread over indexer, operator, delegate, pattern, `catch`, and `foreach`; family (a) and (c) cells as listed. *Parents of the handled node* — every parent the skeptic listed has a fixture. *Picking the last element* — one declarator (many fixtures), two (spec example), three (`LaterDeclaratorsOfALocalKeepTheirLines`), and the event-field, `for`, and `using` parents.
- **Failure classes not reachable**: FC-006 and FC-022 (no rewrite of expressions or literals), FC-011 (no loop), FC-014 (no new rule), FC-018 and FC-036 (no rename), FC-026 (no token re-resolution by the tests' concern), FC-029 (no key/value layout), FC-033 and FC-034 (no reproduction), FC-037 (no text-only change), FC-038 to FC-043 (nothing is declared unsupported), FC-044 (no model of a computed result). FC-031 (stale XML remarks in `ContinuationJoinRewriter`, `ListElementInteriorJoinRewriter`, `DeclaredNameSpacingRule`) and FC-015 (guard ownership) are code-review items for the implementer and the auditor; no test can see them. FC-013 (RH5408/RH5401/RH5419 stay silent on the joined heads) is follow-up candidate 5 of `00-lead.md`.
- **One dimension proven by a shared call site**: none claimed. Every declaration kind has its own fixture, because the implementation does not exist yet.

### Notes for the implementer

- `CheckedOperatorKeywordsJoinTheTokensBehindThem` asserts `operator checked-(C a, C b)`: the join writes no whitespace between `checked` and `-` (FMT-BREAK-031), and no FMT-SPACE rule covers that pair, so the gap stays empty, as `checked+` written on one line does today. This is the output follow-up candidate 3 of `00-lead.md` proposes to change; the test follows the specs as they stand.
- `DeclarationPatternsInsideOtherPatternsJoinTheirDesignation` and `AutoPropertyWithAccessorsOnTheirOwnLinesIsLaidOutOnOneLineInOnePass` assert the one-line layout after a single pass. Today the formatter lays out a property pattern, a positional pattern, and a list pattern that span lines with their delimiters on lines of their own; once the gap is joined, the patterns are on one line, and FMT-BREAK-056 says the declaration is then laid out as written on one line. The join therefore has to happen before the pattern and accessor-list layout decide (FC-012).
- The `/* c */`, `/** c */`, and `///` cells on a line of their own use `AssertLineBreakIsKept`, not an exact output: today the blank-line phase writes a blank line between the type and such a comment (see *Follow-up candidates*), and no requirement of this run decides that line.

### Follow-up candidates

1. **Formatter · a blank line is written between a declaration's type and a comment on its own line in front of the name.** Pre-existing on this branch before the production change (5b4f179), outside the run's requirements. Input:
   ```csharp
   class C
   {
       public int
           /* c */
           Get()
       {
           return 1;
       }
   }
   ```
   Today's output inserts an empty line between `public int` and `/* c */`; the same holds for `/** c */`, for a `///` comment (which is also expanded to a multi-line `<summary>`), and behind the `delegate` keyword (`delegate⏎/* c */⏎int D();`). For `delegate /** c */⏎int D();`, the comment is moved off the `delegate` line onto a line of its own behind a blank line. Rare input (a comment inside a declaration head); a candidate for an output question only if the maintainer wants it decided.

## thoenissen/Reihitsu#2102

### Tests

Shared with thoenissen/Reihitsu#1829. The tests that cover this issue's cases (fields, `int` and `var` locals, `foreach` variables, comment or directive in the gap):
- `SpecExampleEveryDeclarationKindJoinsItsTypeAndName` (field, `int` local, `var` local across a blank line, `foreach`);
- `ConstFieldAndFixedSizeBufferJoinTheirName`, `ConstRefAndUsingLocalsJoinTheirName`, `ForUsingAndFixedStatementDeclarationsJoinTheirName`, `ForEachVariantsJoinTheirLoopVariable`, `LaterDeclaratorsOfALocalKeepTheirLines`, `LaterDeclaratorsOfAnEventFieldAForInitializerAndAUsingStatementKeepTheirLines`;
- the field-split tests in `FieldDeclarationSplitTests`, `RH7101…`, and `RH2001…` listed above;
- comment and directive cells: `SpecExampleCommentInTheGapKeepsTheLineBreak` (`foreach (var /* c */⏎z`), `PragmaDirectiveBehindTheTypeOfALocalKeepsTheLineBreaks`, `ConditionalGroupBehindTheTypeOfAFieldWithOneDeclaratorKeepsTheLineBreaks`, `CommentOnItsOwnLineBehindTheTypeOfALocalIsRefused`, plus the pinned tests named under *Not covered, and why*.

### Scenarios (bug fix)

_N/A._

### Not covered, and why

Shared with thoenissen/Reihitsu#1829.

### Follow-up candidates

_None beyond those under thoenissen/Reihitsu#1829._

## Whole run

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationTypeNameJoinTests|FullyQualifiedName~DeclarationHeadKeywordJoinTests|FullyQualifiedName~DeclaredNameSpacingTests|FullyQualifiedName~FieldDeclarationSplitTests|FullyQualifiedName~ContinuationJoinTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzerTests|FullyQualifiedName~RH7101DoNotCombineFields|FullyQualifiedName~RH2001PrivateAutoPropertiesShouldNotBeUsedTriviaTests|FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedAnalyzerTests"
scripts/test.sh --project architecture
```

Results on 51da213, before any production change:
- `--project formatter` (whole project): 44 failed, 8692 passed. The 44 are exactly the "Fails" rows of the formatter tables above (33 in the two new files, 3 in `DeclaredNameSpacingTests`, 7 in `FieldDeclarationSplitTests`, 1 in `ContinuationJoinTests`).
- `--project analyzer` (whole project): 20 failed, 13881 passed. The 20 are exactly the "Fails" code-fix rows above, LF and CRLF counted separately.
- `--project architecture`: 282 passed; `EveryRequirementOfAnEnforcedSpecIsCovered` now passes for FMT-BREAK-056 and FMT-BREAK-057.

Analyzer results flip with the formatter (FC-032): rerun the analyzer project after the production change, not only the formatter project.
