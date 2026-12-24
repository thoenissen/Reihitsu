Role: test implementer
Commit: bc0e8e3077acc4a266cfb7eae19fd713c9e74da3, merging e810b121406b019bae5ad17090dd7c40951142d6 (merge in progress, not committed)
Verdict: blocked (both test conflicts resolved and staged; 21 test cases that `main` added are red under the merged code, and no test was changed for them)

## Conflicts resolved

In both files each side had added one test at the same place; both tests stay, the branch's first. The files are staged, and `scripts/format.sh --check` reports nothing to format.

| File | Added by the branch | Added by `main` | Test methods base / branch / `main` / merge |
|---|---|---|---|
| `RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzerTests.cs` | `ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` | `VerifyFixJoinsATupleTypeInAParameter` | 63 / 62 / 64 / 63 |
| `ReihitsuFormatterLayoutOnlyModeTests.cs` | `RawStringThatWouldStartLeftOfColumnZeroIsLaidOutAndKeepsItsValue` | `TypesInsideAPartAreJoined` | 6 / 7 / 7 / 8 |

No test is lost. The names in the merge are exactly the three-way result of the names in the merge base and both parents, without a duplicate, and every line either parent added is in the merge.

Two names of the RH5109 file are in `main`'s parent and not in the merge: `FixAlignsAParameterOnOneLineWithATabInFrontOfIt` and `FixKeepsATabBetweenTwoTokensOfAParameter`. Both are in the merge base, `main` did not touch them, and the branch deleted them on purpose (a4b6330), because they expect a fix with a tab in the code. Git merged the deletion without a conflict.

The same name comparison over the other four test files both sides changed (RH3202, RH5108, RH4115, `CostTestCategoryTests`) finds only deletions the branch made: two in RH3202 (`VerifyFixKeepsTheTabsInFrontOfTheSignatureOfAMethodIndentedWithTabs`, `VerifyFixMovesRawStringOfMethodIndentedWithTabsUnderTheOpeningQuotes`) and one in RH5108 (`FixAlignsAParameterOnOneLineWithATabInFrontOfIt`).

## Results

| Run (Debug) | Result |
|---|---|
| `scripts/build.sh` | 0 warnings, 0 errors |
| Analyzer: every test class either side added or changed | 7513 passed, **21 failed** |
| Formatter: the same | 1463 passed |
| Core: the same | 119 passed |
| Architecture, whole project | 367 passed |

The runs are wider than the prompt asks: they hold the classes of the files both sides changed (all green), `main`'s tests with a tab, and every other changed class of these projects. Not run: `RuleSeverityTests` (self-hosting) and `TriviaFreeCommandAcceptedGapTests` (tooling), which `main` changed and which hold no tab.

## What the merge makes untrue

Every red test expects a fix although the document holds a tab RH5601 reports. The observed result is always the unchanged code: no fix is offered (SHARED-FIX-015).

`RH5111AssignmentsMustHaveProperLineBreaksTabFixGuardTests`, 19 red cases:

| Test | Red cases | The tab |
|---|---|---|
| `SpecExampleIndentingTabsAndATabInTheAssignmentKeepTheFix` | LF, CRLF | Indents lines; in the assignment |
| `WrappedReceiverIndentedWithTabsKeepsTheFix` | LF, CRLF | Indents lines |
| `TabElsewhereKeepsTheFix` | 9 of 12 rows: *In front of the chain*, *Behind a comment in front of the chain*, *At the start of a line*, *At the start of a line in front of a comment*, *At the end of a line*, *In a directive*, *In the assignment itself*, *In front of the wrapped link*, *In front of the chain, inside the chain around it* | In the code, or on a directive's line |
| `TabInsideAnAssignmentThatIsNotBehindAConditionalAccessKeepsTheFix` | 1 | In the assignment |
| `FixAllLeavesAnAssignmentBehindATabAsWritten` | LF, CRLF | In two receivers; the test expects the other assignments of the file to be fixed |
| `InnerFixIsOfferedWhileATabWithholdsTheOuterFix` | LF, CRLF | In the outer receiver; the test expects the inner fix |
| `FixAllCorrectsEveryDiagnostic` (scenario in `GetFixAllScenario`) | 1 | The scenario's document is indented with tabs |

`RH5308ConditionalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests`, 2 red cases, not in the spec author's list:

| Test | Red cases | The tab |
|---|---|---|
| `TabInFrontOfABranchOnOneLineDoesNotWithholdTheFix` | LF, CRLF | In front of the branch, in the code |

Green, but what they are tagged with or say no longer holds:

- `RH5111...TabFixGuardTests`: every test is tagged RH5111-007, which decision 28 retires. The green ones are `SpecExampleTabInsideALineInFrontOfTheAssignmentWithholdsTheFix`, `TabInsideALineOfTheChainInFrontOfTheAssignmentWithholdsTheFix`, `SpacesInFrontOfTheAssignmentKeepTheFix`, and the rows *In a line comment*, *In a block comment*, and *In a literal* of `TabElsewhereKeepsTheFix`. The withholding tests cannot tell the provider's own check from the shared one, so they stay green when the provider's check is removed.
- `RH5308...LoneOperatorTests.TabInFrontOfABranchThatSpansLinesWithholdsTheFix` is tagged SHARED-FIX-013; the tab now withholds the fix under SHARED-FIX-015, and SHARED-FIX-013 no longer refuses a tab.

`main`'s other tests with a tab stay true: `RH6025CommentsMustNotTouchCodeCommentKindTests.EveryKindOfWhitespaceSeparatesTheComment` checks diagnostics only, and the formatter tests check no code fix.

## Not covered, and why

- The red tests, by the prompt: this step changes no test beyond the conflicts.
- `main`'s new RH6025 fix has no test with a tab in the code. It derives from `ReihitsuCodeFixProviderBase`, which holds the shared check; the lead decides in the next step whether it gets a test.

## Commands

```shell
scripts/build.sh --configuration Debug
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~.RH5111AssignmentsMustHaveProperLineBreaksTabFixGuardTests.|FullyQualifiedName~.RH5308ConditionalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests.|FullyQualifiedName~.RH6025CommentsMustNotTouchCodeCommentKindTests."
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~.RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.|FullyQualifiedName~.RH5108ParameterListMustFollowDeclarationAnalyzerTests.|FullyQualifiedName~.RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzerTests.|FullyQualifiedName~.RH4115LocalVariableCasingAnalyzerTests."
scripts/test.sh --project formatter --configuration Debug --filter "FullyQualifiedName~.ReihitsuFormatterLayoutOnlyModeTests."
scripts/test.sh --project architecture --configuration Debug
```

## Follow-up candidates

_None._
