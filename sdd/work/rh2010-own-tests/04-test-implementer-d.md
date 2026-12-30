Role: test implementer (slice D)
Commit: c8e297e3
Verdict: tests written

## Counts

| Measure | Before (490d4691) | After |
|---|---|---|
| Executed tests in the 28 changed classes | 2986 passed | 2986 passed |
| Methods with more than 10 data rows in the slice, counted in the source text and in the compiled attributes | 59 | 0 |
| Cases of every test class outside `Formatting/`, read by reflection | 10332 | 10332 |

Throwaway scripts outside the repository compared the two compiled test assemblies. The sets of cases are equal in class, original method, argument types and values, display name, `[Requirement]` tags, and other attributes. Each of the 141 resulting methods has the body of its original, either itself or in the private helper it calls with its own parameters; only line breaks in a parameter list were ignored.

## Tests

The file column gives the rows of each method that was above the limit and what became of them: split by behavior, or supplied by `[DynamicData]` where the list covers one behavior. No other method changed.

| Test (under `tests/Reihitsu.Analyzer.Test/`) | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Analyzer/RH0001ConfigurationFileMustBeValidAnalyzerTests.cs`: 11 into 6 + 5; 17 into 5 + 7 + 5; 13 into 3 + 6 + 4 | RH0001-006, RH0001-007, RH0001-011 | unchanged | green |
| `Clarity/RH3004UseLambdaSyntaxOperandTests.cs`: 11 into 7 + 4 | RH3004-013 | unchanged | green |
| `Clarity/RH3103UseShorthandForNullableTypesTriviaTests.cs`: 16 into 4 + 4 + 8; 18 into 8 + 10 | RH3103-005, SHARED-FIX-006, SHARED-FIX-008 | unchanged | green |
| `Clarity/RH3201DetachedDocumentationCommentTests.cs`: 12 into 9 + 3 | RH3201-009, SHARED-FIX-003 | unchanged | green |
| `Clarity/RH3201DirectiveBehindCommentTests.cs`: 11 into 4 + 5 + 2; 11 into 7 + 4; 12 into 6 + 6 | RH3201-010, SHARED-FIX-003 | unchanged | green |
| `Clarity/RH3201EmptyLineBetweenCommentsTests.cs`: 12 by `[DynamicData]`; 12 by `[DynamicData]`; 11 into 7 + 4; 18 into 4 + 6 + 8; 13 into 6 + 7; 12 into 8 + 4; 17 into 6 + 9 + 2; 12 into 9 + 3; 24 into 8 + 3 + 2 + 4 + 7 | RH3201-002, RH3201-001, SHARED-FIX-002 | unchanged | green |
| `Core/CommentPositionUtilitiesTests.cs`: 22 into 8 + 10 + 4 | SHARED-COMMENT-006 | unchanged | green |
| `Design/RH2001PrivateAutoPropertiesShouldNotBeUsedTriviaTests.cs`: 20 into 10 + 4 + 6 | SHARED-FIX-006, SHARED-FIX-008 | unchanged | green |
| `Design/RH2008MethodsShouldNotExceedTheLineLimitAnalyzerTests.cs`: 13 into 9 + 4; 11 into 7 + 4; 13 into 7 + 6 | SHARED-LINES-002, RH2008-001, SHARED-LIMIT-001, SHARED-LINES-003 | unchanged | green |
| `Design/RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests.cs`: 16 into 9 + 3 + 4; 33 into 8 + 10 + 9 + 6; 11 into 5 + 6; 12 into 6 + 6 | RH2009-001, SHARED-LIMIT-001, RH2009-003 | unchanged | green |
| `Design/RH2009MethodsShouldNotExceedTheComplexityLimitRecursionTests.cs`: 20 into 5 + 5 + 4 + 6; 39 into 9 + 4 + 5 + 10 + 6 + 5; 14 into 10 + 4 | RH2009-003 | unchanged | green |
| `Documentation/DocumentationTagNameTests.cs`: 22 by `[DynamicData]` | SHARED-DOC-024 | unchanged | green |
| `Documentation/DocumentingCommentRulesTests.cs`: 11 by `[DynamicData]` | SHARED-DOC-004 | unchanged | green |
| `Documentation/LaterDocumentationCommentTests.cs`: 11 by `[DynamicData]` | SHARED-DOC-027 | unchanged | green |
| `Documentation/MalformedDocumentationTests.cs`: 13 by `[DynamicData]`; 11 into 5 + 6 | SHARED-DOC-025 | unchanged | green |
| `Documentation/MarkedPartDocumentationTests.cs`: 14 by `[DynamicData]`; 12 into 6 + 6 | SHARED-DIAG-001, SHARED-DOC-026, SHARED-DOC-002, RH8030-001, RH8101-001, RH8030-003 | unchanged | green |
| `Documentation/PartialMemberInheritdocTests.cs`: 12 into 5 + 4 + 3 | RH8203-004 | unchanged | green |
| `Documentation/PartialMemberOpenDocumentationTests.cs`: 28 by `[DynamicData]` | SHARED-DOC-022 | unchanged | green |
| `Documentation/PartialTypeDocumentationTests.cs`: 12 by `[DynamicData]` | SHARED-DOC-026, SHARED-DOC-002 | unchanged | green |
| `Documentation/RH8107VoidReturnValueMustNotBeDocumentedAnalyzerTests.cs`: 12 into 9 + 3; 14 into 5 + 3 + 6; 25 into 7 + 6 + 7 + 5 | SHARED-DOC-018, SHARED-FIX-002, SHARED-DOC-028, RH8107-006 | unchanged | green |
| `Documentation/RH8202ValueTagMustNotBeUsedAnalyzerTests.cs`: 13 into 10 + 3; 15 into 5 + 3 + 7; 25 into 7 + 6 + 7 + 5 | SHARED-DOC-018, SHARED-FIX-002, SHARED-DOC-028, RH8202-003 | unchanged | green |
| `Documentation/RH8203InheritdocMustBeUsedWithInheritingClassBaseConstructorTests.cs`: 25 by `[DynamicData]`; 28 into 8 + 10 + 10; 38 into 7 + 4 + 10 + 10 + 7; 12 into 9 + 3 | RH8203-003 | unchanged | green |
| `Documentation/RH8204DoNotUsePlaceholderElementsAnalyzerTests.cs`: 13 into 5 + 4 + 4; 13 into 10 + 3 | RH8204-004, SHARED-DOC-029, RH8204-003 | unchanged | green |
| `Documentation/RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzerTests.cs`: 11 into 8 + 3 | RH8205-004 | unchanged | green |
| `Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderUnclosedValueTests.cs`: 19 into 9 + 2 + 8 | RH8309-010 | unchanged | green |
| `Naming/RH4005InterfaceNameCasingAnalyzerTests.cs`: 12 into 7 + 5 | RH4005-002, SHARED-CASING-008 | unchanged | green |
| `Naming/RH4103MethodNameCasingNameBindingTests.cs`: 23 by `[DynamicData]` | SHARED-CASING-011, RH4103-003 | unchanged | green |
| `Shared/SpacingNextToCommentsTests.cs`: 20 into 9 + 4 + 7; 20 into 10 + 10 | SHARED-SPACING-001 | unchanged | green |

## Not covered, and why

No new cases: the slice only regroups existing ones, so there is no reproduction and no matrix.

The Release build passes with 0 warnings, but it cannot show an RH2010 diagnostic, whatever `.editorconfig` says: it loads the analyzers from `binaries/` (`Directory.Build.props`), whose version 1.11.0 does not contain RH2010. A build with the severity set to `warning` for a trial reported no RH2010 for any project, methods above the limit in other slices included; the trial edit was reverted. The self-hosting scan is what shows RH2010 on this repository.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~.<class>."` over the 28 classes, joined with `|`: 2986 passed
- `scripts/test.sh --project architecture`: 368 passed
- `scripts/build.sh`: succeeded, 0 warnings

## Follow-up candidates

_None._
