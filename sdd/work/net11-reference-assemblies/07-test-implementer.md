Role: test implementer
Commit: 9fc43dc
Verdict: tests written

Repair round 2, Finding 1 of `06-auditor.md`, scoped by decision 5 of `00-lead.md`. The prompt carried no intended fix beyond that scope. I worked out the changes myself instead of copying the auditor's suggestion. No test's expected diagnostics or code-fix output changed: every edit removes a workaround configuration or corrects documentation text.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH7101DoNotCombineFieldsAnalyzerTests.VerifyCombinedStaticFieldInAUnionIsSplit` | RH7101-004 (tag unchanged); FC-031, FC-017 | `Verify(source, fixedSource, …)`, compiler diagnostics now verified | pass (unchanged source, fix, and diagnostics) |
| `RH7101DoNotCombineFieldsAnalyzerTests.VerifyCombinedStaticFieldInAUnionIsSplitWithCarriageReturnLineFeed` | RH7101-004 (tag unchanged); FC-031, FC-017 | `Verify(source, fixedSource)` + `ApplyCodeFixAsync`, compiler diagnostics now verified | pass |
| `RH7101DoNotCombineFieldsAnalyzerTests.VerifyCombinedFieldsInAUnionAreSplitTogether` | RH7101-004 (tag unchanged); FC-031, FC-017 | `Verify(source, fixedSource, …)`, compiler diagnostics now verified | pass |
| `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyFixLaysOutAUnionInsideTheFixedType` | RH5404-001, RH5404-003 (tags unchanged); FC-031, FC-017 | `Verify(source, fixedSource, …)`, compiler diagnostics now verified | pass |
| `RH7105DeclarationKeywordsMustFollowOrderAnalyzerTests`: the 11 `closed` tests that used `ClosedTypes` / `ClosedTypesInFix` | tags unchanged; FC-031 | `Verify`, now without the in-source `IsClosedTypeAttribute` | pass |

Changes:
- (a) `tests/Reihitsu.Analyzer.Test/Formatting/RH7101DoNotCombineFieldsAnalyzerTests.cs` (3 sites) and `Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs` (1 site): removed each `// The .NET 9 reference assemblies lack the union runtime types …` comment together with the `CompilerDiagnostics.None` it justified. The two other `CompilerDiagnostics.None` sites in RH7101 (lines ~1184, ~1244) are for syntax-error fixtures. Their reason is not a framework gap, so I left them unchanged.
- (c) `tests/Reihitsu.Analyzer.Test/Ordering/RH7105DeclarationKeywordsMustFollowOrderAnalyzerTests.cs`: removed the `IsClosedTypeAttributeSource` constant (its `Constants` region held only this one), the `ClosedTypes` and `ClosedTypesInFix` helpers, and every use of them (11 call sites). Each lambda that now has a single statement is reduced to the method group or a one-line lambda. The `.NET 11` set declares `System.Runtime.CompilerServices.IsClosedTypeAttribute` (`06-auditor.md`). All RH7105 tests pass without the source copy.
- (b) `tests/Reihitsu.Analyzer.Test/Base/UnionSupport.cs`: the class summary no longer says the tests compile against .NET 9 or that the reference set lacks the union types. It now says that the class declares `IUnion` and `UnionAttribute` in an assembly a test can reference, and that the .NET 11 reference assemblies declare both, so a union also compiles without this reference. The RH7101 and RH5404 tests above show that last claim: they reference no `UnionSupport`, and they now pass with compiler diagnostics verified. The class and its 62 users are unchanged (decision 5).

Class search (the analyzer test project, for comments or settings justified by a type missing from the .NET 9 set): `rg -n -i "\.NET 9|net9|reference assembl|lack|not declare|runtime support|IsClosedType|UnionAttribute|IUnion\b"`, `rg -n "namespace System"`, and the comments in front of every `CompilerDiagnostics.None` (`rg -B3`). Members found: the four comments of (a), the RH7105 workaround of (c), and the `UnionSupport` summary of (b). Nothing else belongs to the class:
- RH8501 `VerifySourceDeclaredUnconditionalSuppressionWithoutJustificationIsReported` declares `UnconditionalSuppressMessageAttribute` in source on purpose, to model a library that targets an older framework (its summary says so).
- RH4109 `"Lib(net9.0)"` is a project label in a TPA-based ad-hoc solution, not a reference set.
- RH6020 line 197 justifies `CompilerDiagnostics.None` with a non-compiling example.
- The RH7203, RH3002, and RH8108 `CompilerDiagnostics.None` sites carry no framework reason.
- `RH7207…FormatterTests` `namespace Systematic` and `namespace System.collections` are test inputs.

## Scenarios (bug fix)
_N/A: repair round, not a bug fix._

## Not covered, and why
- No new test. Every change removes a workaround or corrects text. The existing tests keep their assertions, and four of them now assert more, because compiler diagnostics are verified.
- FC matrices for formatter, code-fix, and trivia changes: no production code, expected output, or code fix changed.
- Removing `UnionSupport` and its 62 users: out of scope by decision 5. It is the follow-up of decision 3.

## Commands
- `scripts/format.sh` over the 4 changed files: formatted 0 of 4.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7101DoNotCombineFieldsAnalyzerTests|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnalyzerTests|FullyQualifiedName~RH7105DeclarationKeywordsMustFollowOrderAnalyzerTests"`: 189 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project analyzer`: 12760 passed, 0 failed, 0 skipped.

## Follow-up candidates
- The decision-3 follow-up (remove `Base/UnionSupport.cs` and its 62 users) no longer needs to cover the RH7105 `IsClosedTypeAttribute` workaround or the four `CompilerDiagnostics.None` sites: this round removed them.
