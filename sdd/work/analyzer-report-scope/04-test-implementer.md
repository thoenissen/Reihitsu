Role: test implementer
Commit: aa670a8
Verdict: #973: tests written; #1298: tests written; #1300: tests written; #1350: tests written; #1452: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the accepted specs (RH1003, SHARED-DEBUG, RH2002, RH8501, RH2109 on this branch), the maintainer's answer 2 and decisions 3 and 7 in `00-lead.md`, and the skeptic's candidate cells. None comes from code.

Tests commit: aa670a8. All six rules are analyzer-only and have no code fix and no formatter counterpart. So code-fix convergence, Fix All, formatter idempotency, and analyzer-to-formatter parity do not apply.

"Fails now" means the test fails on e9d08dc only on the expected-versus-actual diagnostic count. I checked every failure message, and none is a compile error (no `CS####` in the actual diagnostics). "Passes now" means the test pins the side of a condition that stays unchanged.

## thoenissen/Reihitsu#973

### Tests

File: `tests/Reihitsu.Analyzer.Test/Performance/RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzerTests.cs`. Helper for every test: `Verify` on `AnalyzerTestsBase<RH1003…Analyzer>`.

| Test | Requirement / failure class | Expected now |
|---|---|---|
| `VerifySpecExampleOfNonConstantChainsIsReported` | RH1003-001, RH1003-004 | passes (spec example 1, 3 reported) |
| `VerifySpecExampleOfChainConvertedToObjectIsReported` | RH1003-001, RH1003-004 | fails: expected 3, actual 1 |
| `VerifyChainConvertedToOtherTypeIsReportedInEveryParent` | RH1003-001 | fails: expected 9, actual 0 |
| `VerifyTwoPartConcatenationConvertedToObjectIsIgnored` | RH1003-001 | passes (FC-003, the other side of the 3-part boundary under conversion) |
| `VerifySpecExampleOfThreePartChainsWithNonStringAdditionIsReported` | RH1003-005, RH1003-001 | passes (4 reported) |
| `VerifySpecExampleOfTwoPartChainsWithNonStringAdditionIsIgnored` | RH1003-005 | fails: expected 0, actual 3 |
| `VerifyIntegerAdditionAtHeadOfTwoPartChainIsIgnored` | RH1003-005 | fails: expected 0, actual 1 |
| `VerifyParenthesizedIntegerAdditionInTwoPartChainIsIgnored` | RH1003-005 | fails: expected 0, actual 1 |
| `VerifyCharacterAdditionInTwoPartChainIsIgnored` | RH1003-005 | fails: expected 0, actual 1 |
| `VerifyNestedStringAdditionWithCharacterIsFlattened` | RH1003-005, RH1003-001 | passes (FC-003, `string` side of the nested-type condition) |
| `VerifyAdditionsOfOtherNonStringTypesInTwoPartChainsAreIgnored` | RH1003-005 | fails: expected 0, actual 6 |
| `VerifyChainWithTwoNonStringAdditionsIsReported` | RH1003-005, RH1003-001 | passes |
| `VerifyDoublyParenthesizedIntegerAdditionIsOnePart` | RH1003-005 | fails: expected 1, actual 2 |
| `VerifyMultiLineIntegerAdditionInTwoPartChainIsIgnored` | RH1003-005 (FC-027 multi-line form) | fails: expected 0, actual 1 |

`VerifyChainConvertedToOtherTypeIsReportedInEveryParent` covers the parents that convert the chain:
- `return` and an expression body in an `object` method;
- `yield return` in `IEnumerable<object>`;
- a `Func<object>` lambda body;
- an `object[]` initializer;
- a `params object[]` argument;
- a parenthesized chain assigned to `object`;
- a conversion to `IComparable` and to `ReadOnlySpan<char>`.

`VerifyAdditionsOfOtherNonStringTypesInTwoPartChainsAreIgnored` uses the skeptic's `int?`, `decimal`, `char + int`, enum, delegate, and `long` cells, a to h.

### Existing tests whose output the change touches

- `VerifyStringConcatenationChainWithConstantSubExpressionIsReported` (`"Hello " + (1 + 2) + name`): left. It stays reported under RH1003-005, with three parts.
- `VerifyNonStringAdditionExpressionIsIgnored` and `VerifyTwoPartStringConcatenationIsIgnored`: left, still valid.
- `GeneratedCodeTests` (RH1003 chain `"User: " + name + ", Id: " + id`): left, no nested non-`string` addition.

### Not covered, and why

- User-defined `+` that returns `string` (F1): dropped by decision 4, so no test.
- Constant non-`string` addition at the head, for example `1 + 2 + "a"`: the whole chain is constant, and RH1003-002 already pins that.
- `dynamic` operands: unspecified, and neither the skeptic nor the spec names them.
- FC-004/005/019–021 (trivia): the analyzer rewrites nothing.
- FC-013/014: no formatter counterpart (skeptic, *Whole run*).
- Every code-fix class: no code fix. `VerifyNoCodeFixIsOffered` stays.

### Commands

`scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH1003"`

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1298

### Tests

Files:
- `tests/Reihitsu.Analyzer.Test/Design/RH2006DebugAssertMustProvideMessageTextAnalyzerTests.cs` (R6)
- `tests/Reihitsu.Analyzer.Test/Design/RH2007DebugFailMustProvideMessageTextAnalyzerTests.cs` (R7)

Helper for every test: `Verify`.

| Test | Requirement / failure class | Expected now |
|---|---|---|
| R6 `VerifySpecExampleOfStringEmptyMessageIsReported` | SHARED-DEBUG-002, RH2006-001 | fails: expected 3, actual 0 |
| R6 `VerifyStringEmptyMessageIsReportedHoweverWritten` | SHARED-DEBUG-002, RH2006-001 | fails: expected 6, actual 0 |
| R6 `VerifyStringEmptyIsJudgedOnlyAsTheMessageArgument` | SHARED-DEBUG-002, RH2006-001, RH2006-002 | fails: expected 4, actual 0 |
| R6 `VerifyOtherFieldsAndValuesDerivedFromStringEmptyAreNotReported` | SHARED-DEBUG-002, SHARED-DEBUG-001 | passes |
| R6 `VerifySpecExampleOfConditionalsWithoutTextIsReported` | SHARED-DEBUG-003, RH2006-001 | fails: expected 6, actual 0 |
| R6 `VerifyConditionalWithoutTextIsReportedInEveryForm` | SHARED-DEBUG-003, RH2006-001 | fails: expected 8, actual 0 |
| R6 `VerifySwitchExpressionWithoutTextIsReportedInEveryForm` | SHARED-DEBUG-003, RH2006-001 | fails: expected 5, actual 0 |
| R6 `VerifyConditionalWithOnePathWithTextIsNotReported` | SHARED-DEBUG-003 | passes |
| R6 `VerifyConditionalWithoutValueOnAnyPathIsNotReported` | SHARED-DEBUG-003 | passes (decisions 3 and 7) |
| R7 `VerifyStringEmptyMessageIsReportedHoweverWritten` | SHARED-DEBUG-002, RH2007-001 | fails: expected 7, actual 0 |
| R7 `VerifyOtherFieldsAndValuesDerivedFromStringEmptyAreNotReported` | SHARED-DEBUG-002 | passes |
| R7 `VerifyConditionalsWithoutTextAreReported` | SHARED-DEBUG-003, RH2007-001 | fails: expected 6, actual 0 |

What the RH2006 tests cover:
- `VerifyStringEmptyMessageIsReportedHoweverWritten`: `System.String.Empty`, `global::System.String.Empty`, `using static System.String` `Empty`, `string.Empty!`, `(string.Empty)!`, and double parentheses.
- `VerifyStringEmptyIsJudgedOnlyAsTheMessageArgument`: a named `message:` argument, reordered named arguments, the overloads with a detail message, and `string.Empty` as the detail message (not reported).
- `VerifyOtherFieldsAndValuesDerivedFromStringEmptyAreNotReported`: a user field `Strings.Empty`, `string.Empty.Trim()`, and `nameof(string.Empty)`.
- `VerifyConditionalWithoutTextIsReportedInEveryForm`: branches of `default`, `(string)null`, and `$""` with a `const`; a conditional in parentheses and behind `!`; a branch `(string.Empty)!`; a named argument; and the overload with a detail message.
- `VerifySwitchExpressionWithoutTextIsReportedInEveryForm`: a `when` guard with a `throw` arm, a conditional inside an arm, a `switch` inside a conditional, nested `switch`, and `(switch)!`.
- `VerifyConditionalWithOnePathWithTextIsNotReported`: a method-call branch, a nested branch with text, `throw` plus a non-constant branch, a `switch` with one non-constant arm, a nested conditional arm with a non-constant branch, `message ?? ""` as a branch, and an interpolation with a hole.
- `VerifyConditionalWithoutValueOnAnyPathIsNotReported`: an all-`throw` `switch` with one arm and with two arms, an all-`throw` conditional, and one in parentheses.

The RH2007 tests mirror these: the `string.Empty` spellings, `!`, named arguments, the detail overload, and the SHARED-DEBUG-003 spec lines for `Debug.Fail` with the `switch`, `throw`, and nested cells.

### Existing tests changed

The characterization `VerifyStringEmptyAndConditionalsWithoutTextAreNotReported` is removed from both classes. Its inputs reappear on the reported side:
- `string.Empty` in the spec-example tests;
- `flag ? "" : null` and `flag ? " " : ""` in the conditional tests;
- `mode switch { 0 => "", _ => " " }`, as the equivalent `value switch { … }` cells.

No other RH2006 or RH2007 test asserts a changed output: `grep "string.Empty\|switch\| ? "` over both files at e9d08dc found only the removed characterizations (apart from the `const string Empty` fields, which SHARED-DEBUG-001 judges).

### Not covered, and why

- `??` messages, a concatenation with `string.Empty`, and an interpolation with a `string.Empty` hole: the coverage sentence leaves them unspecified (F2), so no test. The only `??` cell is a branch that may have text (`message ?? ""`), which SHARED-DEBUG-003 decides.
- Constant condition (`true ? string.Empty : "x"`): the skeptic recommends leaving it unspecified, and the spec does not decide it.
- `const string E = ""`: already pinned by `VerifyEveryFormOfConstantWithoutTextIsReported` in both classes (`coverage-first.md`).
- FC-015 (third copy of the SHARED-DIAG-005 walk): structural. It is follow-up F3, and no test can pin it.
- Trivia, formatter, and code-fix classes: no rewrite and no code fix.

### Commands

`scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2006|FullyQualifiedName~RH2007"`

### Follow-up candidates

_None new._ F2 and F3 stand in `00-lead.md`.

## thoenissen/Reihitsu#1300

### Tests

File: `tests/Reihitsu.Analyzer.Test/Design/RH2002AsyncVoidShouldNotBeUsedAnalyzerTests.cs`. Helper for every test: `Verify`.

| Test | Requirement / failure class | Expected now |
|---|---|---|
| `VerifyAsyncVoidExplicitInterfaceImplementationsAreReported` | RH2002-006, RH2002-005 | fails: expected 3, actual 1 |
| `VerifyTaskReturningAndSynchronousExplicitInterfaceImplementationsAreNotReported` | RH2002-006, RH2002-004 | passes |
| `VerifyAsyncVoidExplicitImplementationOfStaticVirtualMemberIsReported` | RH2002-006, RH2002-005 | fails: expected 1, actual 0 |
| `VerifyAsyncVoidExplicitInterfaceImplementationsInEveryContainingTypeAreReported` | RH2002-006, RH2002-005 | fails: expected 4, actual 0 |
| `VerifyAsyncVoidExplicitImplementationOfQualifiedInterfaceIsReportedOnIdentifier` | RH2002-006, RH2002-005 | fails: expected 1, actual 0 |

- `VerifyAsyncVoidExplicitInterfaceImplementationsAreReported` is the spec example: `I.M`, `N`, and the `static abstract` `I.S`.
- `VerifyAsyncVoidExplicitInterfaceImplementationsInEveryContainingTypeAreReported` covers FC-024: an interface DIM, a struct, a record with generic `IG<int>.G`, and an expression-bodied `IG<string>.G`.
- `VerifyAsyncVoidExplicitImplementationOfQualifiedInterfaceIsReportedOnIdentifier`: `Contracts.I.M`, with the location on `M`.

### Existing tests changed

The characterization `VerifyAsyncVoidExplicitInterfaceImplementationIsNotReported` is replaced by the spec-example test above, which covers the same input plus `S`. No other RH2002 test held an explicit implementation at e9d08dc (`grep "void I\."`).

### Not covered, and why

- Accessors, operators, constructors, and finalizers: they cannot be `async`. The skeptic shows CS0106.
- Local functions and lambdas: unchanged and pinned by the existing RH2002-002 and RH2002-003 tests.
- The "withhold the fix" goal: dropped by decision 2, because there is no fix.

### Commands

`scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2002"`

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1350

### Tests

File: `tests/Reihitsu.Analyzer.Test/Design/RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzerTests.cs`. Helper for every test: `Verify`.

| Test | Requirement / failure class | Expected now |
|---|---|---|
| `VerifySuppressionsWithoutJustificationAreReportedHoweverWritten` (extended) | RH8501-001, RH8501-003 | fails: expected 6, actual 4 |
| `VerifyUnconditionalSuppressionsWithoutJustificationAreReportedHoweverWritten` | RH8501-001, RH8501-003 | fails: expected 5, actual 0 |
| `VerifySourceDeclaredUnconditionalSuppressionWithoutJustificationIsReported` | RH8501-001 | fails: expected 1, actual 0 |
| `VerifySpecExampleOfPlaceholderJustificationIsReported` | RH8501-004, RH8501-003 | fails: expected 4, actual 0 |
| `VerifyEveryPlaceholderTranslationIsReported` | RH8501-004 | fails: expected 14, actual 0 |
| `VerifyOnlyTheExactPlaceholderIsReported` | RH8501-004, RH8501-002 | fails: expected 1, actual 0 |
| `VerifyPlaceholderOnAttributeOfAnotherTypeIsNotReported` | RH8501-004, RH8501-001 | passes |

- `VerifySuppressionsWithoutJustificationAreReportedHoweverWritten` is now the full RH8501-001 spec example, with `Q`, `R`, and `S` added.
- `VerifyUnconditionalSuppressionsWithoutJustificationAreReportedHoweverWritten` covers:
  - the assembly and module targets;
  - the `…Attribute` suffix, the qualified name, and a using alias;
  - `"   "` and `null` justifications;
  - `Other.UnconditionalSuppressMessage`, not reported.
- `VerifySourceDeclaredUnconditionalSuppressionWithoutJustificationIsReported`: a source polyfill in `System.Diagnostics.CodeAnalysis`, the skeptic's cell. One attribute without a justification is reported, and one with text is not.
- `VerifyEveryPlaceholderTranslationIsReported`: `<Pending>` and all 13 translations, written byte-exact as UTF-8 literals. I checked them with `rg` against the spec list.
- `VerifyOnlyTheExactPlaceholderIsReported` (FC-002 "exactly" and "ordinal", FC-003): `"<Pend" + "ing>"` is reported. Not reported are:
  - `<PENDING>`, and `<Pendiente>` (a translation in another case);
  - `Pending`, without the angle brackets;
  - `"<Pending>\n"` and `< Pending >`;
  - a placeholder after other text, on `UnconditionalSuppressMessage`.

### Existing tests changed

Only the extension above. No RH8501 test held `Unconditional` or `Pending` at e9d08dc (`grep`).

### Not covered, and why

- Documentation modes for `UnconditionalSuppressMessage`: SHARED-DOC-008 is pinned for the rule by the two existing mode tests. The attribute type does not enter the documentation-mode path, because the rule reads no comment.
- Trivia, formatter, and code-fix classes: no rewrite and no code fix.

### Commands

`scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8501"`

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1452

### Tests

File: `tests/Reihitsu.Analyzer.Test/Design/RH2109RazorCodeBlocksShouldNotBeUsedAnalyzerTests.cs`. Every test uses `Verify` with a `.razor` additional file. New helper: `RazorFunctionsBlockSpan(path, line, column)`, which spans 10 characters (RH2109-003).

| Test | Requirement / failure class | Expected now |
|---|---|---|
| `VerifySpecExampleOfFunctionsBlocksIsReported` | RH2109-001, RH2109-003 | fails: expected 2, actual 0 |
| `VerifySpecExampleOfFunctionsBlocksWithCarriageReturnLineFeedIsReported` | RH2109-001, RH2109-003 | fails: expected 2, actual 0 |
| `VerifyFunctionsBlockWithoutWhiteSpaceBeforeBraceIsReported` | RH2109-001, RH2109-003 | fails: expected 1, actual 0 |
| `VerifyIndentedFunctionsBlocksAreReportedOnDirective` | RH2109-001, RH2109-003 | fails: expected 2, actual 0 |
| `VerifyFunctionsTextThatIsNoDirectiveIsNotReported` | RH2109-001, SHARED-DIAG-003 | passes |
| `VerifyFunctionsBlockInsideMultiLineCommentsIsNotReported` | RH2109-001, SHARED-DIAG-003 | fails: expected 1, actual 0 |
| `VerifyCodeAndFunctionsBlocksInOneFileAreAllReported` | RH2109-001, RH2109-003 | fails: expected 3, actual 1 |
| `VerifyFunctionsBlockInUpperCaseRazorExtensionIsReported` | RH2109-001 | fails: expected 1, actual 0 |
| `VerifyFunctionsBlockInOtherFilesIsNotReported` | RH2109-002 | passes |
| `VerifyFunctionsBlockLineInsideCSharpBlockCommentIsReported` | RH2109-004, RH2109-003 | fails: expected 2, actual 1 |
| `VerifyRazorCommentOpenerLineInsideCSharpCommentHidesFunctionsBlockUpToItsCloser` | RH2109-004 | fails: expected 2, actual 0 |
| `VerifyCodeBlockLineInsideBlockCommentOfFunctionsBlockIsReported` (changed) | RH2109-004 (existing tag) | fails: expected 3, actual 2 |
| `VerifyOpeningBraceInTemplateMarkupOfFunctionsBlockDoesNotHideLaterDirective` (changed) | RH2109-001 (existing tag) | fails: expected 2, actual 1 |
| `VerifyBlockCommentOpenerInTemplateMarkupOfFunctionsBlockDoesNotHideLaterDirective` (changed) | RH2109-001 (existing tag) | fails: expected 2, actual 1 |
| `VerifyOpeningBraceInMarkupOfBuilderMethodInFunctionsBlockDoesNotHideLaterDirective` (changed) | RH2109-001 (existing tag) | fails: expected 2, actual 1 |
| `VerifyBlockCommentOpenerInMarkupOfBuilderMethodInFunctionsBlockDoesNotHideLaterDirective` (changed) | RH2109-001 (existing tag) | fails: expected 2, actual 1 |

What some of the new tests hold:
- `VerifyIndentedFunctionsBlocksAreReportedOnDirective`: a directive indented by four spaces is reported at column 5, one indented by a tab at column 2, and one behind `<div>` is not reported.
- `VerifyFunctionsTextThatIsNoDirectiveIsNotReported` (FC-002): `@functions` without a brace, `@functionsX {`, `@function {`, `@@functions {`, `user@functions{`, and `a@functions {`.
- `VerifyFunctionsBlockInsideMultiLineCommentsIsNotReported`: multi-line `@* *@` and `<!-- -->`.
- `VerifyCodeAndFunctionsBlocksInOneFileAreAllReported`: spans of 5 and 10 characters in one file.
- `VerifyFunctionsBlockInOtherFilesIsNotReported`: a `.cshtml` file and a `.razor.cs` file.
- `VerifyFunctionsBlockLineInsideCSharpBlockCommentIsReported`: line 3, column 5 is reported; a `//` line is not.

### Existing tests changed

The five tests marked "changed" hold a line-starting `@functions {` on line 1. Each now also expects the `@functions` diagnostic at (1,1), 10 characters wide, and its summary says so. The skeptic's list named these five.

The characterization `VerifyFunctionsBlockIsNotReported` is removed. Its input is the first block of the spec example and is now asserted as reported.

The new resource title and message need no test change: the RH2109 tests read `MessageFormat` from the resource. `AnalyzerPackageMetadataTests` pins the title against the page heading and the README row. That test is green on this head, and it is the existing pin (`coverage-first.md`).

### Not covered, and why

- `@Functions` and other casing of the directive name: RH2109-001 names only `@functions`, and no requirement decides casing. The `@code` tests have no casing cell either.
- `@{ }`, control-flow blocks, and other directives: a new non-goal. Existing `@{ }` and `@if` tests (`VerifyCodeBlockLineInsideBlockCommentOfStatementBlockIsReported`, `…ControlFlowBlock…`) keep the host blocks unreported.

### Commands

`scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2109"`

### Follow-up candidates

_None._

## Whole run

- `scripts/format.sh` over the six test files reformatted one of them (RH2109). The formatted files are committed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH1003|FullyQualifiedName~RH2002|FullyQualifiedName~RH2006|FullyQualifiedName~RH2007|FullyQualifiedName~RH2109|FullyQualifiedName~RH8501"` on e9d08dc plus the tests: 158 total, 117 passed, 41 failed. Every failure is the expected-versus-actual count listed above.
- `scripts/test.sh --project architecture`: 281 of 281 passed. `EveryRequirementOfAnEnforcedSpecIsCovered` now passes for RH1003-005, RH2002-006, RH8501-004, SHARED-DEBUG-002, and SHARED-DEBUG-003.
- `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~SelfHosting"`: 16 of 16 passed. That includes `AnalyzerPackageMetadataTests` and `RuleDocumentationExampleTests`. The Correction examples of the six rule pages hold none of the newly reported shapes (`rg` for `string.Empty`, `<Pending>`, `Unconditional`, explicit `async void`).
- Failure classes walked:
  - Applied: FC-002, FC-003, FC-016, FC-024, and FC-027 (the parent and multi-line cells above).
  - Each FC-017 assertion pins exact spans (markup or `WithSpan`).
  - Not applicable, because there is no code fix and no formatter phase: FC-004 to FC-014, FC-018 to FC-023, FC-025, FC-026, and FC-028 to FC-030. FC-038 to FC-043 also do not apply, because no shape is declared unsupported.
  - FC-031 (stale summaries): the implementer's and the auditor's, not a test.
- Matrices: *Parents of the handled node* is covered for RH1003, including the converted-chain parents, and for the SHARED-DEBUG message expression (parentheses, `!`, named argument, overloads). The trivia, removed-token, documentation-ownership, elastic-trivia, and last-element matrices do not apply: nothing is rewritten or picked by position.
