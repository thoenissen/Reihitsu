Role: test implementer
Commit: b8d51ae
Verdict: #955: tests written; #1639: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Lane: behavior change, so the tests derive from the spec examples (FMT-BREAK-055, FMT-BREAK-037 as changed in 5097396/20dd389), the change doc's examples, and the skeptic's cells; each issue's exact input also gets a test (FC-034). "Expected now" is the result on b8d51ae, whose `src/` equals base 1251eb0. The "pass" tests are cells where the requirement keeps today's output; each was checked to be formatted and not refused (`FormatterPass` fails on refusal), and their expected values are today's output, observed with `scripts/format.sh` and `scripts/apply-fix.sh` on unchanged code. Every "fail" test was run and fails only on the issue's difference: the lone `:` or `where` line plus the line break and indent in front of `this`/`base` or the type parameter. No failure is a compile error or an unrelated layout difference.

Every formatter test uses `AssertRuleResult`. That helper checks LF and CRLF, a second pass, per-phase stability, and no refusal. Code-fix tests run under LF and CRLF through `DataRow`.

## thoenissen/Reihitsu#955

### Tests
File A = `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ConstructorInitializerColonJoinTests.cs` (new).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `ReportedWrappedInitializerColonAndWrappedConstraintColonAreJoined` (issue's exact input, both parts) | FMT-BREAK-055, FMT-BREAK-037; FC-034 | `AssertRuleResult` | fail (ctor part only; the `where T :⏎class` part already gives `where T : class`) |
| A `SpecExampleKeywordJoinsTheColonsLine` | FMT-BREAK-055 | `AssertRuleResult` | fail |
| A `SpecExampleJoinMovesTheArgumentListWithIt` | FMT-BREAK-055 | `AssertRuleResult` | fail |
| A `SpecExampleCommentBehindTheColonBlocksTheJoinAndCommentInFrontOfItDoesNot` | FMT-BREAK-055; FC-019, FC-021 | `AssertRuleResult` | pass |
| A `KeywordBehindTheClosingLineOfAMultiLineCommentStaysThere` (SHARED-BLANK-008 paragraph) | FMT-BREAK-055; FC-003 | `AssertRuleResult` | pass |
| A `SeveralBlankLinesBehindAColonOnItsOwnLineGoWithTheJoin` | FMT-BREAK-055 | `AssertRuleResult` | fail |
| A `TightColonAtTheEndOfTheParameterListsLineIsJoined` | FMT-BREAK-055 | `AssertRuleResult` | fail |
| A `KeywordWithAWrappedArgumentListJoinsTheColonsLine` (FMT-BREAK-039 next to it) | FMT-BREAK-055; FC-012 | `AssertRuleResult` | fail |
| A `InitializerOfAnExpressionBodiedConstructorJoinsTheColonsLine` (FMT-STRUCT next to it) | FMT-BREAK-055; FC-012, FC-025 | `AssertRuleResult` | fail |
| A `ColonBehindAWrappedParameterListIsJoined` | FMT-BREAK-055; FC-027 | `AssertRuleResult` | fail |
| A `BlockCommentInFrontOfTheColonDoesNotBlockTheJoin` (skeptic cell 19) | FMT-BREAK-055; FC-001, FC-003 | `AssertRuleResult` | fail |
| A `BlockCommentBehindTheParameterListStaysAndTheKeywordJoinsTheColon` (cell 21) | FMT-BREAK-055; FC-003 | `AssertRuleResult` | fail |
| A `LineCommentOnItsOwnLineBehindTheColonBlocksTheJoin` (cell 10) | FMT-BREAK-055; FC-004, FC-012 | `AssertRuleResult` | pass |
| A `BlockCommentOnTheColonsLineBlocksTheJoin` (cell 11) | FMT-BREAK-055; FC-019 | `AssertRuleResult` | pass |
| A `BlockCommentOnTheKeywordsLineBlocksTheJoin` (cell 12) | FMT-BREAK-055; FC-021 | `AssertRuleResult` | pass |
| A `DelimitedDocumentationCommentOnTheColonsLineBlocksTheJoin` (cell 14) | FMT-BREAK-055; FC-040 | `AssertRuleResult` | pass |
| A `ConditionalGroupBehindTheColonBlocksTheJoin` (cell 16) | FMT-BREAK-055; FC-005, FC-020 | `AssertRuleResult` | pass |
| A `PragmaDirectiveBehindTheColonBlocksTheJoin` (cell 17) | FMT-BREAK-055; FC-020 | `AssertRuleResult` | pass |
| A `JoinAppliesInANodeLevelRoot` (`FormatNode` of the constructor, LF and CRLF) | FMT-BREAK-055; FC-028 | direct `ReihitsuFormatter.FormatNode` | fail |
| `RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests.VerifyFixJoinsAWrappedInitializerColonAndAWrappedWhere` (change doc RH5417 example, two diagnostics: each fix applied in turn, plus Fix All via `Verify`) | FMT-BREAK-055, FMT-BREAK-037; FC-007, FC-008, FC-028 | `VerifyEachCodeFixWithEndOfLine` | fail |
| `RH5417…AnalyzerTests.VerifyFixJoinsTheInitializerBehindAColonOnItsOwnLine` (colon on its own line plus a blank line; one pass) | FMT-BREAK-055; FC-007 | `VerifyCodeFixWithEndOfLine` | fail |
| `RH5417…AnalyzerTests.VerifyFixKeepsTheInitializerBelowAColonWithACommentBehindIt` | FMT-BREAK-055; FC-004 | `VerifyCodeFixWithEndOfLine` | pass |
| `RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzerTests.VerifyFixLeavesAnInitializerWrappedBehindItsColonAsWritten` (change doc: these fixes leave the header as written) | SHARED-FIX-006; FC-030 | `VerifyCodeFixWithEndOfLine` | pass |

### Scenarios (bug fix)
_N/A_: behavior-change lane. For the record, the issue's exact input (test A `Reported…`) fails today only on the constructor part, which gives `:` on its own line and `this(1)` at +4. The issue's *Actual* block, with `this(1)` at the member column, is stale. Its part 2 already passes as the issue expects.

### Not covered, and why
- Skeptic cell 15 (stray `///` behind the colon): already pinned by `RH6021ColonsMustBeSpacedCorrectlyFormatterTests.VerifyFormatterOutputWithStrayDocumentationCommentBehindColonIsNotReported`.
- Cell 18 (`#region` in the gap): refused by FMT-UNSUP-023 in the precheck, which runs before the line-break phase. It is covered by the existing FMT-UNSUP-023 tests under `tests/Reihitsu.Formatter.Test/Unit/Precheck/`. The change does not touch the precheck.
- Cell 13 (multi-line comment behind the colon, no other line break): the same shape as `KeywordBehindTheClosingLineOfAMultiLineCommentStaysThere`, so no second test.
- Cell 20 (`//` behind the parameter list): part of the spec-example test `SpecExampleCommentBehind…` (`C(string s) // d`).
- *Parents of the handled node*: `ConstructorInitializerSyntax` has one parent kind, `ConstructorDeclarationSyntax`. The type that holds the constructor (class, struct, record) does not reach the gap, so the run has no per-owner rows. Nesting a constructor initializer inside another is not possible.
- *Both sides of a removed token*: no token is removed.
- FC-006/FC-022/FC-023/FC-024/FC-026/FC-029/FC-036: no rewrite of tokens, literals, or names. FC-018: no naming fix. FC-009/FC-043: the code fixes' offering is unchanged. RH5417 is already offered here, and SHARED-FIX-010 tests pin it as withheld for refused shapes. FC-038/FC-041/FC-042: nothing is declared unsupported. FC-013/FC-014: no layout rule reports the gap (skeptic, *Conflicts*). FC-031/FC-032/FC-035/FC-037: about the implementation and evidence, not tests.
- Change-doc claim for the fixes of RH3208, RH5412, RH5511, RH5513: not tested. RH3203 (constructor) and RH3202 (method) stand for the class: they are the two fixes that rewrite a member whose header holds the gap. The other four rewrite a local function, an empty type body, or attribute placement.

## thoenissen/Reihitsu#1639

### Tests
File B = `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ConstraintClauseWhereJoinTests.cs` (new).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| B `ReportedTypeParameterBelowWhereJoinsTheKeywordsLine` (issue's exact input) | FMT-BREAK-037; FC-034 | `AssertRuleResult` | fail |
| B `SpecExampleTypeParameterWrappedBelowWhereJoinsTheKeywordsLine` | FMT-BREAK-037 | `AssertRuleResult` | fail |
| B `SpecExampleCommentBehindWhereKeepsTheTypeParameterOnItsOwnLine` | FMT-BREAK-037; FC-019, FC-021 | `AssertRuleResult` | pass |
| B `TypeParameterJoinsTheWhereLineForEveryOwner` (DataRows: interface, struct, record, record struct, extension block, local function in a method, override method with `default`) | FMT-BREAK-037; FC-016, FC-027 | `AssertRuleResult` | fail (all 7) |
| B `TypeParameterOfAUnionsClauseJoinsTheWhereLine` (C# 15) | FMT-BREAK-037; FC-016 (lead decision 4) | `AssertRuleResult` | fail |
| B `SecondClauseOfADeclarationJoinsItsTypeParameter` | FMT-BREAK-037; FC-026 | `AssertRuleResult` | fail |
| B `VerbatimTypeParameterAndAllowsRefStructConstraintJoinTheWhereLine` | FMT-BREAK-037; FC-023 | `AssertRuleResult` | fail |
| B `SeveralBlankLinesBehindWhereGoWithTheJoin` | FMT-BREAK-037 | `AssertRuleResult` | fail |
| B `WrapsInFrontOfAndBehindTheTypeParameterAreBothJoined` | FMT-BREAK-037 | `AssertRuleResult` | fail |
| B `TypeParameterJoinsTheWhereLineInAWrappedClause` | FMT-BREAK-037; FC-027 | `AssertRuleResult` | fail |
| B `TypeParameterJoinsTheWhereLineWhereACommentBehindTheColonWrapsTheClause` | FMT-BREAK-037; FC-021 | `AssertRuleResult` | fail |
| B `TypeParameterKeptBelowWhereByACommentInAClauseWrappedBetweenItsConstraints` (the other side of "does not wrap the clause") | FMT-BREAK-037; FC-003 | `AssertRuleResult` | pass |
| B `TypeParameterBehindAMultiLineCommentInAClauseWrappedBetweenItsConstraints` | FMT-BREAK-037; FC-003 | `AssertRuleResult` | pass |
| B `LineCommentOnItsOwnLineBehindWhereBlocksTheJoin` (cell 12) | FMT-BREAK-037; FC-004, FC-012 | `AssertRuleResult` | pass |
| B `BlockCommentOnTheWhereLineBlocksTheJoin` (cell 13) | FMT-BREAK-037; FC-019 | `AssertRuleResult` | pass |
| B `BlockCommentOnTheTypeParametersLineBlocksTheJoin` (cell 14) | FMT-BREAK-037; FC-021 | `AssertRuleResult` | pass |
| B `StrayDocumentationCommentBehindWhereBlocksTheJoin` (cell 16) | FMT-BREAK-037; FC-040 | `AssertRuleResult` | pass |
| B `ConditionalGroupBehindWhereBlocksTheJoin` (cell 17) | FMT-BREAK-037; FC-005, FC-020 | `AssertRuleResult` | pass |
| B `PragmaDirectiveBehindWhereBlocksTheJoin` (cell 18) | FMT-BREAK-037; FC-020 | `AssertRuleResult` | pass |
| B `JoinAppliesInANodeLevelRoot` (`FormatNode` of the method, LF and CRLF) | FMT-BREAK-037; FC-028 | direct `ReihitsuFormatter.FormatNode` | fail |
| `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.VerifyFixJoinsTheTypeParameterWrappedBelowWhere` (change doc RH5110 example; one pass) | FMT-BREAK-037; FC-007 | `VerifyCodeFixWithEndOfLine` | fail |
| `RH5110…AnalyzerTests.VerifyFixJoinsTheTypeParameterOfATypesClauseWrappedBelowWhere` | FMT-BREAK-037; FC-007, FC-016 | `VerifyCodeFixWithEndOfLine` | fail |
| `RH5110…AnalyzerTests.VerifyEachFixJoinsTheTypeParametersWrappedBelowWhereOfTwoMethods` (two diagnostics plus an already-clean third method; each fix applied in turn, plus Fix All via `Verify`) | FMT-BREAK-037; FC-008 | `VerifyEachCodeFixWithEndOfLine` | fail |
| `RH5110…AnalyzerTests.VerifyFixKeepsTheTypeParameterBelowWhereWithACommentBehindIt` | FMT-BREAK-037; FC-004 | `VerifyCodeFixWithEndOfLine` | pass |
| `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineFormatterTests.VerifyFormatterJoinsTypeParameterWrappedBelowWhere` (formatter output analyzer-clean, LF/CRLF, second pass) | FMT-BREAK-037; FC-013 | `FormatterTestsBase<TAnalyzer>.VerifyFormatter` | fail |
| `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixLeavesATypeParameterWrappedBelowWhereAsWritten` (change doc: these fixes leave the header as written) | SHARED-FIX-006; FC-030 | `VerifyCodeFixWithEndOfLine` | pass |
| `RH5417…AnalyzerTests.VerifyFixJoinsAWrappedInitializerColonAndAWrappedWhere` | see #955 (covers the `where` member of the change doc's RH5417 example) | | fail |

### Scenarios (bug fix)
_N/A_: behavior-change lane. The issue's exact input (B `Reported…`) gives today `where` alone and `T` at +4: option B, as the comment on the issue says. Its *Before* block is stale.

### Not covered, and why
- Skeptic cell 19 (query `where`, the boundary on the other side): pinned by `QueryClauseKeywordJoinTests` (join) and `UnsupportedUnownedGapCommentTests` ("Behind the keyword of a where clause", "Line comment behind where"). The construct is different, and FMT-UNSUP-017 still refuses a comment there.
- Cell 2 "class" and "delegate" owners: in the spec-example test (`class D<T>`, `delegate void E<T>()`). Method owner: in several tests.
- Cell 15 (multi-line comment, spec example): in `SpecExampleCommentBehindWhere…`.
- Matrices: *Trivia in a gap* covers none, `/* */` on each side of the line break, `/** */`, `#if/#else/#endif` with disabled text, `#pragma`, an own-line `//`, and an end-of-line `//`, for both gaps. *Parents of the handled node*: the owner axis comes from `GenericConstraintLineBreakRewriter.GetConstraintClauseAdapter`. Nesting is covered by a local function inside a method. Form is covered by a clause on one line and one wrapped. *Both sides of a removed token*: no token is removed. *Documentation-comment ownership*: no declaration's first token or modifiers move.
- FC-006/FC-022/FC-024/FC-029/FC-036/FC-018/FC-009/FC-043/FC-038/FC-041/FC-042: as under #955.

## Whole run

### Existing tests that assert a changed output
I searched the test projects (bin/obj excluded) for each changed output separately with `rg -U`:
- `^\s*:\s*\r?\n\s*(this|base)\b`, a colon alone in front of the keyword: no hit.
- `\)\s*:\s*\r?\n\s*(this|base)\s*\(`, a colon ending the parameter line: no hit.
- `\bwhere\s*\r?\n(\s*\r?\n)*\s*@?\w+\s*:`, a type parameter below `where`: no hit.
- The same patterns with a comment or a directive in the gap. The only hits are the RH6021 tests with `:/// x` and `:// x` behind an initializer colon, which keep today's output (comment-blocked).

No existing test is changed, so none is left asserting a now-wrong output.

### Results on b8d51ae
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~ConstructorInitializerColonJoinTests|FullyQualifiedName~ConstraintClauseWhereJoinTests"`: 45 total, 28 failed (every join test), 17 passed (every comment- or directive-blocked cell). Each failure differs at one location: expected `: this(1)` or `where T`, actual a line break plus the continuation indent.
- Analyzer filter (below): 19 total, 11 failed (each join on the fix path and the RH5110 formatter-parity test; diffs show `:`/`where` alone with the keyword or type parameter below), 8 passed (comment-blocked fixes, RH3202/RH3203 header kept).
- `scripts/test.sh --project architecture`: 282 passed, `EveryRequirementOfAnEnforcedSpecIsCovered` included, now that FMT-BREAK-055 is tagged.

### Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ConstructorInitializerColonJoinTests|FullyQualifiedName~ConstraintClauseWhereJoinTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~VerifyFixJoinsAWrappedInitializerColonAndAWrappedWhere|FullyQualifiedName~VerifyFixJoinsTheInitializerBehindAColonOnItsOwnLine|FullyQualifiedName~VerifyFixKeepsTheInitializerBelowAColonWithACommentBehindIt|FullyQualifiedName~VerifyFixJoinsTheTypeParameterWrappedBelowWhere|FullyQualifiedName~VerifyFixJoinsTheTypeParameterOfATypesClauseWrappedBelowWhere|FullyQualifiedName~VerifyEachFixJoinsTheTypeParametersWrappedBelowWhereOfTwoMethods|FullyQualifiedName~VerifyFixKeepsTheTypeParameterBelowWhereWithACommentBehindIt|FullyQualifiedName~VerifyFormatterJoinsTypeParameterWrappedBelowWhere|FullyQualifiedName~VerifyFixLeavesATypeParameterWrappedBelowWhereAsWritten|FullyQualifiedName~VerifyFixLeavesAnInitializerWrappedBehindItsColonAsWritten"
scripts/test.sh --project architecture
```

### Follow-up candidates
_None._
