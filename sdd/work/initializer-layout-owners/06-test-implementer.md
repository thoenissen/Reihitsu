Role: test implementer
Commit: ea3f814
Verdict: #2023: tests written; #2025: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the spec diff (`git diff origin/main HEAD -- sdd/specs documentation`), the change doc `sdd/changes/2026-11/assigned-initializer-brace-joins.md`, and, for the #2025 cells, which assert existing behavior, from FMT-BREAK-022 and the layouts already pinned for the same constructs; I checked them against today's output, which none of them contradicts. No production code was patched (FC-035).

## thoenissen/Reihitsu#2023

### Tests

New files:
- `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AssignedInitializerBraceJoinTests.cs` (`AssignedInitializerBraceJoinTests`)
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5111AssignmentsMustHaveProperLineBreaksAssignedInitializerTests.cs` (`RH5111…AssignedInitializerTests`)

Every formatter test uses `AssertRuleResult(input, expected)`, which checks the first pass, a second pass, and the phase-level stability, under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AssignedInitializerBraceJoinTests.SpecExampleCollectionInitializerBraceJoinsTheEqualsAlsoAcrossABlankLine` | FMT-BREAK-016, FMT-BREAK-021 | `AssertRuleResult` | pass (the blank-line cell no test pinned before) |
| `…SpecExampleEveryInitializerAssignedInsideAnObjectInitializerJoinsTheEquals` | FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023 | `AssertRuleResult` | fail: `Items =⏎{`, `Inner =⏎{`, `[0] =⏎{`, `Headers =⏎{` |
| `…SpecExampleAssignedInitializerAndArrayInitializerAlignToTheirBrace` (FMT-INDENT-023 example, pinned by no test before) | FMT-INDENT-023 | `AssertRuleResult` | fail: `Child =⏎{` |
| `…ChangeExampleEveryAssignedInitializerKeepsItsBraceOnTheEqualsLine` (change doc formatter input `a`–`h`, with second pass on `e`, `f`) | FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023; FC-010 | `AssertRuleResult` | fail: braces of `a`–`g` below `=`; `h` matches |
| `…EmptyInitializerWrittenBelowTheEqualsJoinsIt` | FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023 | `AssertRuleResult` | fail: brace below `=` |
| `…CollectionInitializerWithOneElementWrittenBelowTheEqualsJoinsIt` | FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023 | `AssertRuleResult` | pass (one-element cell) |
| `…CollectionInitializerOfComplexElementsWrittenBelowTheEqualsJoinsIt` | FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023 | `AssertRuleResult` | pass |
| `…MemberSettingInitializerBehindABlankLineJoinsTheEquals` | FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023 | `AssertRuleResult` | fail: brace below `=` |
| `…CollectionInitializerAssignedToAnIndexJoinsTheEquals` | FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023 | `AssertRuleResult` | pass (index-target cell) |
| `…ThreeNestedMemberSettingInitializersKeepEveryBraceOnItsEqualsLineInOnePass` | FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023; FC-010, FC-017, FC-027 | `AssertRuleResult` | fail: innermost `Inner =⏎{` after one pass |
| `…InitializersAssignedInsideATargetTypedCreationJoinTheEquals` (`new()` parent) | FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023; FC-027 | `AssertRuleResult` | fail: `Inner =⏎{`; `Items = {` already matches |
| `…MemberSettingInitializerInsideAFieldInitializerJoinsTheEquals` (field-initializer parent) | FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023; FC-027 | `AssertRuleResult` | fail: `Inner =⏎{` |
| `…MemberSettingInitializerBraceJoinsTheEqualsWithTheCommentBehindIt` (`Inner =⏎{ // c`) | FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023; FC-021 | `AssertRuleResult` | fail: brace below `=` |
| `…EmptyInitializerBraceKeepsTheCommentBehindIt` (`Items = { // c⏎}`) | FMT-BREAK-016, FMT-BREAK-021, FMT-INDENT-023; FC-021 | `AssertRuleResult` | fail: brace below `=` |
| `…CommentInFrontOfTheClosingBraceOfAMemberSettingInitializerFollowsTheJoinedBrace` (object and collection counterpart) | FMT-BREAK-016, FMT-INDENT-023; FC-021 | `AssertRuleResult` | fail on `Inner` only; the `Items` statement matches |
| `…DirectiveInFrontOfTheBraceOfAMemberSettingInitializerIsUnsupported` (`#if`/`#else`/`#endif` in the gap) | FMT-UNSUP-020; FC-019, FC-020 | `AssertUnsupportedFor` | pass |
| `AttachedPartLineStartTests.ElementAccessJoinsInEveryPosition` (changed: `A =`/`{` block of the expected output is now `A = {`, `[0] = arr[0]` at brace + 4, `}` under the brace) | existing tag FMT-BREAK-040, unchanged | `AssertRuleResult` | fail: `A =⏎{` |
| `RH5111…AnalyzerTests.VerifyMemberSettingInitializerBelowTheEqualsSignIsReportedAndFixed` (replaces `VerifyNoDiagnosticsForNestedInitializerMemberValue`; same input, now reported and fixed) | RH5111-002, RH5111-004 | `Verify(source, fixed, …)` | fail: no diagnostic |
| `RH5111…AnalyzerTests.VerifyCollectionInitializerMemberValueOnNewLineIsReported` (summary only: dropped "unlike a nested object initializer", FC-031) | existing tag RH5111-002 | `Verify` | pass |
| `RH5111…AssignedInitializerTests.VerifySpecExampleValueBelowItsEqualsSignIsReported` | RH5111-002 | `Verify(source)` | fail: 5 of 8 reported (`Inner`, `D`, `[0]` missing) |
| `…VerifySpecExampleBraceOnTheEqualsLineIsNotReported` | RH5111-002 | `Verify(source)` | pass |
| `…VerifyObjectCreationBehindTheEqualsSignWithItsBraceBelowIsNotReported` (`Next = new C⏎{`, boundary) | RH5111-002 | `Verify(source)` | pass |
| `…VerifySpecExampleFixJoinsTheBraceOfAMemberSettingInitializer` (LF, CRLF) | RH5111-004 | `VerifyCodeFixWithEndOfLine` | fail: no diagnostic |
| `…VerifyEmptyInitializerBelowTheEqualsSignIsReportedAndFixed` | RH5111-002, RH5111-004 | `Verify(source, fixed, …)` | fail: no diagnostic |
| `…VerifyDictionaryInitializerBelowTheEqualsSignIsReportedAndFixed` | RH5111-002, RH5111-004 | `Verify(source, fixed, …)` | fail: no diagnostic |
| `…VerifyInitializerAssignedToAnIndexBelowTheEqualsSignIsReportedAndFixed` | RH5111-002, RH5111-004 | `Verify(source, fixed, …)` | fail: no diagnostic |
| `…VerifyFixOfADeclaratorJoinsTheBraceOfTheMemberSettingInitializerInsideIt` (change doc RH5111 result; the declarator and the nested `Inner =⏎{` both marked, overlapping spans) | RH5111-002, RH5111-004; FC-007, FC-008 | `Verify(source, fixed)` | fail: 1 of 2 reported |
| `…VerifyCommentOrPragmaInFrontOfTheBraceOfAMemberSettingInitializerKeepsTheReportWithoutCodeFix` | RH5111-005; FC-019 | `VerifyNoCodeFixIsOffered` | fail: 0 of 2 reported |
| `…FixAllCorrectsEveryDiagnostic` (the `GetFixAllScenario` override: the change doc's four diagnostics and Fix All result) | FC-008 | `BatchCodeFixTestsBase` scenario | fail: 0 of 4 reported |
| `RH5111AssignmentsMustHaveProperLineBreaksFormatterTests.VerifyFormatterJoinsTheBraceOfAMemberSettingInitializerBelowTheEqualsSign` | RH5111-002, FMT-BREAK-016; FC-013 | `FormatterTestsBase<TAnalyzer>.VerifyFormatter` | fail: no diagnostic on the input |
| `RH5301…AnalyzerTests.VerifyFixKeepsTheBraceOfAMemberSettingInitializerOnItsEqualsLine` (change doc RH5301 result) | RH5301-004, FMT-BREAK-016 | `Verify(source, fixed, …)` | fail: fixed output has `Inner =⏎{` |
| `RH5303…AnalyzerTests.VerifyFixKeepsTheBraceOfAMemberSettingInitializerInsideAnElementOnItsEqualsLine` (change doc RH5303 result) | RH5303-005, FMT-BREAK-016 | `Verify(source, fixed, …)` | fail: same |
| `RH5304…AnalyzerTests.VerifyFixKeepsTheBraceOfAMemberSettingInitializerInsideAnElementOnItsEqualsLine` (change doc RH5304 result, node-level root = the assignment) | RH5304-004, FMT-BREAK-016; FC-028 | `Verify(source, fixed, …)` | fail: same |

Each failing test fails on the issue's own difference: either a brace below its `=` where the expected output has `= {`, or a missing RH5111 diagnostic. I compared every failing actual output with the expected output. No other line differs; the brace's own lines and the lines laid out from it are the only differences.

### Existing tests that assert a changed output

`rg -U '(\w|\]) =\r?\n[ \t]*\{'` over `tests/` (`.cs` and non-`.cs`), plus `rg '(\w|\]) =\\n *\{'` for strings with escape sequences. Every hit was checked:
- **Changed:** `AttachedPartLineStartTests.ElementAccessJoinsInEveryPosition` (expected output), and `RH5111…AnalyzerTests.VerifyNoDiagnosticsForNestedInitializerMemberValue`, rewritten and renamed as above.
- **Left unchanged:** every other hit, because each is one of these:
  - an array initializer of a declaration or a field (`IdempotencyTests`, `IndentationTests`, `ArrayInitializerBraceLineTests`, `StructuralTransformPhaseIntegrationTests`, `ObjectInitializerContributorTests`, RH5410, RH5513);
  - an analyzer input of RH5304 or RH5111 (`Values =⏎{`) whose value does not change;
  - a comment or a tab in the gap (RH5035, RH5042, RH5601).
- **Code-fix tests:** no expected fixed source in the RH5301, RH5303, RH5304, or RH5111 tests has an assigned object initializer with its brace below the `=`.
- **Self-hosting:** `src/` has no hit, so the self-hosting rows are not affected.

The full formatter and analyzer runs (below) fail exactly on the tests marked "fail" above and on no others.

### Not covered, and why

- **Trivia in the `=`–`{` gap:**
  - A comment there: refused by FMT-UNSUP-020, which this run does not change. `CommentLedFirstTokenAnchorTests.NestedInitializerBehindCommentThatLeadsTheLineIsUnsupported` and `NestedInitializerBelowCommentOnTheLineAboveIsUnsupported` pin it for a member-setting initializer.
  - A directive there: `BlankLineBehindDirectiveBeforeTokenTests` pins it for a collection initializer, and the generic rows of `UnsupportedAssignmentCommentTests` cover `/** */`. One directive test for the object initializer was added (above).
- **An own-line comment inside an empty initializer** (`Items = {⏎// c⏎}`): not written. The join does not touch that gap. The comment's blank-line placement is FMT-BLANK's and does not change in this run.
- **`Items = { /* c */ }` on one line:** not written, for the same reason.
- **The assignment inside a collection initializer** (`new L { 1, X = { 2 } }`, CS0747 only): decision 11 leaves it out of the spec.
- **`with` initializers and compound assignments of an initializer:** they do not compile (CS1525, skeptics 02/04), so the formatter leaves them alone.
- **Root fact *Assigned collection initializer* (FMT-PIPE-024):** no caller formats an initializer as its root (skeptic 04). Decision 11 keeps it unchanged. *Supported inputs*: no test.
- **FC-028, detached `FormatNode` of the assignment:**
  - No caller passes one.
  - The node-level path is covered through `FormatNodeInDocumentAsync` by the RH5304 fix test (root = the assignment) and the RH5111 fix tests (root = the assignment or the declarator). Each is compared with the whole-document layout of the same shape.
- **Other enclosing parents** (expression body, argument, lambda body, collection-expression element, `return`): the join happens inside the object initializer, whatever the creation stands in (skeptic 04). `new()` and a field initializer are tested; the rest would only repeat them.
- **`ObjectInitializerContributor`'s branch for a brace that starts its line** (decision 11, removal): it is reached by no input after the change, so no output depends on it, and no test of it exists to change. `ObjectInitializerContributorTests.AlignsCollectionInitializerInsideObjectInitializer` feeds a brace already on the `=` line and stays valid.
- **Failure classes that cannot reach the change:**
  - FC-006, FC-022–FC-025, FC-036: no rewrite of syntax kinds, literals, or names.
  - FC-018: not a naming fix.
  - FC-038–FC-043: no shape is declared unsupported, and the precheck is unchanged.
  - FC-044: no modelled compiler result.
  - FC-009: the comment/pragma test asserts that no action is offered.
- **Matrices:**
  - *Picking the last element*: not applicable; no element is picked by position.
  - *Both sides of a removed token*: not applicable; no token is removed, only end-of-line and whitespace trivia in a gap FMT-UNSUP-020 keeps free of comments and directives.
  - *Documentation-comment ownership* and *Tokens that touch*: not applicable; no declaration is moved and no node is built.

## thoenissen/Reihitsu#2025

### Tests

New file: `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/PatternAndComplexElementLayoutTests.cs`. Every test asserts today's output and must stay green through the refactoring.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `PatternAndComplexElementLayoutTests.WrappedPropertyPatternWithOneSubpatternGetsItsOwnLines` | FMT-BREAK-022 | `AssertRuleResult` | pass |
| `…EmptyWrappedPropertyPatternPutsItsBraceOnItsOwnLine` (`o is P {⏎}`, decision 7) | FMT-BREAK-022; FC-012 | `AssertRuleResult` | pass |
| `…EmptyWrappedPropertyPatternBehindACombinatorPutsItsBraceOnItsOwnLine` (`o is { } or P {⏎}`) | FMT-BREAK-022; FC-012 | `AssertRuleResult` | pass |
| `…EmptyWrappedPropertyPatternOfACaseLabelKeepsItsBraceOnTheLabelLine` (`case P {⏎}:`, decision 7) | FMT-BREAK-022; FC-003, FC-012 | `AssertRuleResult` | pass |
| `…NestedWrappedParenthesizedPatternsGetTheirOwnLines` | FMT-BREAK-022; FC-027 | `AssertRuleResult` | pass |
| `…ComplexElementWithItsClosingBraceOnTheNextLineGetsOneElementPerLine` | FMT-BREAK-022 | `AssertRuleResult` | pass |
| `…WrappedComplexElementWithOneElementGetsItsOwnLines` | FMT-BREAK-022 | `AssertRuleResult` | pass |
| `…WrappedComplexElementInsideAnAssignedCollectionInitializerGetsOneElementPerLine` (`Pairs = { { 1,⏎2 } }`) | FMT-BREAK-022; FC-027 | `AssertRuleResult` | pass |
| `…WrappedComplexElementBehindAnInlineCommentGetsOneElementPerLine` (`{ /** d */ { 1,⏎2 } }`) | FMT-BREAK-022; FC-021 | `AssertRuleResult` | pass |

These are the "none found" cells of `02-skeptic.md` (*Parents of the handled node*). The skeptic found the suite alone could not tell experiment C apart from today. These cells close that gap for the property clause, the parenthesized pattern, and the complex element.

### Not covered, and why

The other cells of the skeptic's table are pinned already:
- property clause behind `is` with two subpatterns: `LineBreakRequirementTests`, `ContinuationJoinTests`;
- property clause nested in a subpattern: `RecursivePatternAlignmentTests`;
- `case` label with two subpatterns: `PatternChainLayoutTests`, `InitializerLeadingCommaTests`;
- parenthesized pattern behind `is` and behind `not`: `ContinuationJoinTests`, `PatternChainLayoutTests`, `PatternAnchorBehindWrapperTests`;
- complex element with two elements: `InitializerLeadingCommaTests`;
- complex element on one line: `ComplexElementInitializerLineBreakTests`;
- complex element behind a comment that leads its line: `CommentLedFirstTokenAnchorTests`.

The collection expression, list pattern, and positional clause rows stay in `DelimitedListLayoutParityTests`. Trivia-in-a-gap: the refactoring adds no join; the comment cell above covers the one comment position `PlaceTokenOnOwnLine` treats separately (skeptic 02, `K2`).

## Whole run

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~AssignedInitializerBraceJoinTests|FullyQualifiedName~PatternAndComplexElementLayoutTests|FullyQualifiedName~AttachedPartLineStartTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksAssignedInitializerTests|FullyQualifiedName~VerifyMemberSettingInitializerBelowTheEqualsSignIsReportedAndFixed|FullyQualifiedName~VerifyCollectionInitializerMemberValueOnNewLineIsReported|FullyQualifiedName~VerifyFixKeepsTheBraceOfAMemberSettingInitializer|FullyQualifiedName~VerifyFormatterJoinsTheBraceOfAMemberSettingInitializerBelowTheEqualsSign"
```

Results on ea3f814, with no production change:
- `scripts/test.sh --project formatter`: 12 failed of 7774. These are the 11 `AssignedInitializerBraceJoinTests` marked "fail" and `AttachedPartLineStartTests.ElementAccessJoinsInEveryPosition`.
- `scripts/test.sh --project analyzer`: 14 failed of 12893. These are exactly the RH5111, RH5301, RH5303, and RH5304 tests marked "fail" above; the RH5303 and RH5304 tests share one method name, and the spec-example fix test runs twice, once per line ending.
- `scripts/test.sh --project architecture`: 281 passed, so the requirement tags and names are accepted.

### Follow-up candidates

_None_ beyond the one already recorded in `00-lead.md` (no rule reports a misaligned empty, member-setting, or dictionary initializer whose brace already stands on the `=` line).
