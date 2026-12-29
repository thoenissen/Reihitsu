Role: test implementer
Commit: 13f97dd
Verdict: #2252: tests written; #2251: tests written

A failing test fails on the missing diagnostic, on the missing line break in front of the element, or, in two rows of `CommentOnALineTheFixWouldChangeWithholdsIt`, on a fix that is offered today and must be withheld. No failure is a compile error of a fixture. The prompt carried no intended fix and no hoped-for verdict.

## thoenissen/Reihitsu#2252

### Tests

`tests/Reihitsu.Analyzer.Test/Formatting/RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DirectiveBehindExternAliasDirectiveIsDetectedAndFixed` (2 cases) | RH5114-001, RH5114-002, RH5114-003, SHARED-USING-010 | `VerifyEachCodeFixWithEndOfLine` | fail |
| `ExternAliasDirectivesInFrontOfTheMovedDirectiveStayWhereTheyAre` (1 case) | RH5114-003, SHARED-USING-010 | `VerifyCodeFixWithoutCompilerDiagnostics` | fail |
| `ChainOfDirectivesBehindExternAliasDirectiveIsSplitInOneFixAllIteration` (2 cases) | RH5114-002, RH5114-003, SHARED-USING-010 | `VerifyEachCodeFixWithEndOfLine` | fail |
| `EveryKindOfDirectiveBehindExternAliasDirectiveIsDetectedAndFixed` (3 cases) | RH5114-001, RH5114-003 | `VerifyCodeFixWithoutCompilerDiagnostics` | fail |
| `DirectivesBehindFileScopedNamespaceHeadAreDetectedAndFixed` (2 cases) | RH5114-001, RH5114-002, RH5114-003 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `ZeroGapBehindExternAliasDirectiveAndFileScopedNamespaceHeadIsDetectedAndFixed` (2 cases) | RH5114-001, RH5114-003 | `VerifyEachCodeFixWithEndOfLine` | fail |
| `DirectiveBehindWrappedFileScopedNamespaceHeadTakesTheIndentationOfItsLine` (2 cases) | SHARED-USING-010 | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentBehindFileScopedNamespaceHeadWithholdsTheFix` (2 cases) | RH5114-001, RH5114-003, SHARED-FIX-017 | `VerifyNoCodeFixIsOfferedInEveryDocumentationMode` | fail |
| `CommentBehindExternAliasDirectiveWithholdsTheFix` (2 cases) | RH5114-001, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fail |
| `NoDiagnosticWhenALineBreakSeparatesTheDirectiveFromTheElementInFront` (7 cases) | RH5114-001 | `Verify` | pass |
| `NoDiagnosticForExternAliasDirectiveBehindFileScopedNamespaceHead` (1 case) | RH5114-001 | `Verify` | pass |

Changed existing test: `NoDiagnosticForExternAliasDirectives` pinned the silence for the using directive behind two extern alias directives. The using directive now stands on the next line, so the test keeps the silence for the second extern alias directive; it is tagged RH5114-001 and passes.

`tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5114UsingDirectivesMustBePlacedOnSeparateLinesFormatterTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFormatterSplitsDirectivesBehindExternAliasDirective` (1 case) | FMT-BREAK-064 | `VerifyFormatter` | fail |
| `VerifyFormatterSplitsDirectivesBehindFileScopedNamespaceHead` (1 case) | FMT-BREAK-064 | `VerifyFormatter` | fail |

### Not covered, and why

- `namespace N { using System;` (RH5114-001): pinned by `NoDiagnosticForSingleDirectiveSharingTheLineOfTheNamespaceBrace`.
- The gap between two using directives (every trivia, tab, form feed, no-break space, CRLF): pinned by the existing tests of the class.
- A missing semicolon between two using directives: decision 4 of `00-lead.md`.
- FC-006, FC-018, FC-022 to FC-025, FC-028, FC-029, FC-036, FC-038 to FC-046: the change touches one whitespace gap between two header elements; it renames nothing, builds no node, and formats no node. A walk over the list of directives exists already; the neighbour lookup adds one token per list.
- The formatter with a comment in the gap: pinned by `HeaderElementLineStartTests`.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2251

### Tests

`tests/Reihitsu.Analyzer.Test/Formatting/RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ListBehindUsingDirectiveIsReportedAndFixed` (2 cases) | RH5501-001, RH5501-003, SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyCodeFixWithEndOfLine` | fail |
| `ListBetweenUsingDirectiveAndCodeGetsBothLineBreaksInOneApplication` (4 cases) | RH5501-003, SHARED-ATTR-007, SHARED-ATTR-008, SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyCodeFixWithEndOfLine` | fail |
| `ListWithoutSpaceBehindUsingDirectiveIsReportedAndFixed` (1 case) | SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyExactCodeFix` | fail |
| `ListThatEndsTheFileIsReportedAndFixed` (2 cases) | SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyExactCodeFix` | fail |
| `ListThatEndsTheFileWithoutALineBreakIsReportedAndFixed` (1 case) | SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyExactCodeFix` | fail |
| `LaterLinesOfAListBehindUsingDirectiveStayAsWritten` (2 cases) | SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyCodeFixWithEndOfLine` | fail |
| `ListOverSeveralLinesWithCodeBehindItGetsBothLineBreaks` (2 cases) | SHARED-ATTR-007, SHARED-ATTR-032 | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentBehindTheLastLineOfAListStaysWithTheCodeBehindIt` (2 cases) | SHARED-ATTR-005, SHARED-ATTR-032 | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentOnALaterLineInsideAListBehindUsingDirectiveStaysWhereItIs` (2 cases) | SHARED-ATTR-029, SHARED-ATTR-032 | `VerifyCodeFixWithEndOfLine` | fail |
| `TriviaBelowAListBehindUsingDirectiveStaysAsWritten` (5 cases) | SHARED-ATTR-005, SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentThatDocumentsTheDeclarationBehindTheListDoesNotWithholdTheFix` (2 cases) | SHARED-ATTR-005, SHARED-ATTR-032, SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentOnALineTheFixWouldChangeWithholdsIt` (10 cases) | SHARED-ATTR-005, SHARED-ATTR-031, SHARED-ATTR-032, SHARED-FIX-017 | `VerifyNoCodeFixIsOfferedInEveryDocumentationMode` | 8 of 10 rows fail; the two whose closing-bracket line already withholds the fix pass |
| `NoDiagnosticWhenALineBreakSeparatesTheListFromTheDirectiveInFront` (7 cases) | SHARED-ATTR-031 | `VerifyInEveryDocumentationMode` | pass |
| `FixLeavesTheGapInFrontOfAListOnALaterLineAsWritten` (2 cases) | SHARED-ATTR-008, SHARED-ATTR-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `ListBehindIndentedUsingDirectiveStartsInTheFirstColumn` (2 cases) | SHARED-ATTR-032 | `VerifyCodeFixWithEndOfLine` | fail |
| `ListBehindEveryKindOfUsingDirectiveIsReportedAndFixed` (3 cases) | SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyCodeFixWithEndOfLine` | fail |
| `ListBehindExternAliasDirectiveIsReportedAndFixed` (1 case) | SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyCodeFixWithoutCompilerDiagnostics` | fail |
| `ThreeListsBehindUsingDirectiveAreSplitInOneFixAllIteration` (2 cases) | SHARED-ATTR-007, SHARED-ATTR-008, SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `AssemblyListInFrontOfAModuleListIsFixedOnBothOfItsSides` (2 cases) | SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyCodeFixWithEndOfLine` | fail |
| `NoDiagnosticForAListInFrontOfACommentAndAnotherList` (1 case) | SHARED-ATTR-005, SHARED-ATTR-031 | `Verify` | pass |
| `NoDiagnosticForAListInsideANamespaceBehindUsingDirective` (1 case) | SHARED-ATTR-031 | `Verify` | pass |

`tests/Reihitsu.Analyzer.Test/Formatting/RH5503ModuleAttributesMustFollowPlacementRulesAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ListBehindUsingDirectiveIsReportedAndFixed` (2 cases) | RH5503-001, RH5503-003, SHARED-ATTR-031, SHARED-ATTR-032 | `VerifyCodeFixWithEndOfLine` | fail |
| `ListBetweenUsingDirectiveAndCodeGetsBothLineBreaksInOneApplication` (2 cases) | RH5503-003, SHARED-ATTR-007, SHARED-ATTR-032 | `VerifyCodeFixWithEndOfLine` | fail |
| `ModuleListBehindAnAssemblyListIsFixedOnlyBehindIt` (2 cases) | SHARED-ATTR-031 | `VerifyCodeFixWithEndOfLine` | pass |
| `NoDiagnosticForAListBehindAnotherList` (1 case) | SHARED-ATTR-031 | `Verify` | pass |
| `NoDiagnosticForAListBehindACommentAndAnotherList` (1 case) | SHARED-ATTR-031 | `Verify` | pass |

`tests/Reihitsu.Analyzer.Test/Formatting/RH5505ClassAttributesMustFollowPlacementRulesAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoDiagnosticForAListBehindUsingDirective` (1 case) | SHARED-ATTR-031 | `Verify` | pass |

`tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5501AssemblyAttributesMustFollowPlacementRulesFormatterTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFormatterStartsAListBehindUsingDirectiveOnItsOwnLine` (1 case) | FMT-BREAK-064 | `VerifyFormatter` | fail |

`tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5503ModuleAttributesMustFollowPlacementRulesFormatterTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFormatterStartsAListBehindUsingDirectiveOnItsOwnLine` (1 case) | FMT-BREAK-064 | `VerifyFormatter` | fail |

No existing test of RH5501, RH5503, or another placement rule asserts an output this change alters (`rg` for a directive in front of a list in the analyzer tests: no hit).

An expected value worth knowing: `using System; [assembly: ...] /** c */ class C` and the same with `/// c` at the end of the line. RH5104 does not report the comment, because it documents `C` (checked with `scripts/apply-fix.sh --diagnostics-only RH5104`; RH5104-002), so SHARED-FIX-017 does not count it. The fix is therefore offered and changes only the gap in front of the list (`CommentThatDocumentsTheDeclarationBehindTheListDoesNotWithholdTheFix`).

### Not covered, and why

- The full matrix for RH5503: both rules derive from `TargetAttributePlacementAnalyzerBase` and `TargetAttributePlacementCodeFixProviderBase` and pass only their ID, target, and mode; the analysis and the fix are private or sealed there. RH5503 has the examples of its spec and the two-list cases.
- The `AssemblyMetadata` example of answer 4: the same decision as `LaterLinesOfAListBehindUsingDirectiveStayAsWritten`, whose second line would move as well if the later lines moved.
- A comment behind a list without a directive in front (`[assembly: A] /* c */ class C`): SHARED-ATTR-005 is pinned by the existing tests of the other placement rules, such as `VerifyNoDiagnosticWhenCommentSitsBetweenAttributeListAndMember` of RH5505, in the same base class; the variant with a second list has its own test.
- FC-006, FC-018, FC-022 to FC-025, FC-028, FC-029, FC-036, FC-038 to FC-046: as for #2252; a list of the file is nested in nothing, so no cost axis grows.

### Follow-up candidates

_None._

## Whole run

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5114|FullyQualifiedName~RH5501|FullyQualifiedName~RH5503|FullyQualifiedName~RH5505"
scripts/test.sh --project architecture
```

- Analyzer filter: 206 test cases, 69 fail, 137 pass.
- Architecture: 368 pass, 0 fail; `EveryRequirementOfAnEnforcedSpecIsCovered` passes now. It ran before the last edit, which changed only fixture text in the RH5501 test class.
- `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`
