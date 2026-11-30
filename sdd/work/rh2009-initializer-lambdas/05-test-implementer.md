Role: test implementer
Commit: b216deb
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the examples of RH2009-005 and RH2009-007, from maintainer answers 1A, 2A, and A (`00-lead.md`), and, for the skeptic's candidates, from RH2009-003 applied by hand. Each candidate's value was also checked against the equivalence that RH2009-007 states ("as it judges the expression of a property's expression body"). No value comes from patched code.

Files:
- `tests/Reihitsu.Analyzer.Test/Design/RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests.cs`: the RH2009-005 region. Three tests flip, and four tests are new.
- `tests/Reihitsu.Analyzer.Test/Design/RH2009MethodsShouldNotExceedTheComplexityLimitInitializerTests.cs`: new class, holding the RH2009-007 tests. It is a separate class because the existing class would grow to 3350 lines with them, and RH2111 (limit 3000) fails the test build at that size. RH2001 splits its tests by concern in the same way. The new class repeats the six private helpers of the existing class (`Complexity`, `Limit`, both `VerifyComplexity`, `DefineSymbols`, `Unmarked`) word for word.

## Tests

"Fails now" means: on b216deb, the analyzer reports none of the initializer diagnostics, and the verifier fails with `Mismatch between number of diagnostics returned`. "Passes now" means: the test pins output that the change must keep.

Main class (`…AnalyzerTests`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LocalFunctionInsideFieldInitializerLambdaIsJudged` (changed: adds `Compute` 5 next to `Local` 3) | RH2009-005, RH2009-007 | `VerifyComplexity` | fails now (expected 2, actual 1) |
| `LambdaInFieldInitializerCountsTowardTheField` (was `LambdaInFieldInitializerIsNotJudged`; `Compute` 5 at limit 1) | RH2009-005, RH2009-007 | `VerifyComplexity` | fails now (1 vs 0) |
| `InitializerLambdasCountTowardTheirMemberAndConstructorInitializerLambdaDoesNot` (was `LambdaOutsideEveryJudgedBodyIsNotJudged`; `Factory`, `_other` (anonymous method), and `Changed` 5 each, `C()` not reported) | RH2009-005, RH2009-007 | `VerifyComplexity` | fails now (3 vs 0) |
| `ConstructorInitializerAndBaseTypeArgumentLambdasAreNotJudged` (new RH2009-005 example, limit 1) | RH2009-005 | `VerifyComplexity` | passes now, must stay |
| `LambdaInLocalDeclarationCountsTowardTheMethodOnly` (`M` 5, nothing on the local) | RH2009-005; FC-016/FC-027 parent cell | `VerifyComplexity` | passes now, must stay |
| `LambdaInTopLevelLocalDeclarationIsNotJudged` | RH2009-005 (2A); FC-027 parent cell | `VerifyComplexity`, ConsoleApplication | passes now, must stay |

`LocalFunctionInTopLevelStatementsIsJudged` was re-emitted unchanged.

New class (`…InitializerTests`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FieldInitializerLambdaIsReportedOnTheFieldAgainstTheDefaultLimit` (`Score` 21/15) | RH2009-007, RH2009-006 | `VerifyComplexity`, no config | fails now |
| `ConstFieldPropertyAndEventAreJudgedByTheirInitializers` (`Mode` 3, `Next` 5, `Changed` 5 at limit 2; `_start`, `_count`, `Total` not reported) | RH2009-007, RH2009-006, RH2009-004 | `VerifyComplexity` | fails now (3 vs 0) |
| `EveryLambdaOfOneInitializerCountsTowardItsMember` (`Handlers` 18/15) | RH2009-007 | `VerifyComplexity` | fails now |
| `VariablesOfOneDeclarationAreNotSummed` (`Up`/`Down`, default limit, nothing reported) | RH2009-007 | `VerifyComplexity` + `Unmarked` | passes now, must stay |
| `VariablesOfOneDeclarationAreReportedEachWithItsOwnComplexity` (same source at limit 8: `Up` 9 and `Down` 9, each on its own name) | RH2009-007, RH2009-006; FC-003, FC-026 | `VerifyComplexity` | fails now (2 vs 0) |
| `SeparateDeclarationsAreNotSummed` | RH2009-007 | `VerifyComplexity` | passes now, must stay |
| `VariablesOfOneDeclarationAreJudgedOneByOne` (`Clamp` 5, `Sign` not reported, limit 1) | RH2009-007, RH2009-004 | `VerifyComplexity` | fails now |
| `OnlyTheMiddleVariableAboveTheLimitIsReported` (`First` with no initializer, `Second` 5, `Third` flat) | RH2009-007, RH2009-006; FC-026, picking-element three-element cell | `VerifyComplexity` | fails now |
| `EventFieldWithSeveralVariablesIsJudgedPerVariable` (`Added` 5, `Removed` empty) | RH2009-007, RH2009-006 | `VerifyComplexity` | fails now |
| `PropertyWithInitializerAndAccessorBodiesIsJudgedByEach` (`Level` 3 and `get` 3, limit 2) | RH2009-007, RH2009-002 | `VerifyComplexity` | fails now (2 vs 1, only `get`) |
| `LocalFunctionInInitializerLambdaDoesNotCountTowardTheField` (`Digits` 3, `Count` not reported) | RH2009-007, RH2009-005 | `VerifyComplexity` | passes now, must stay |
| `InvokingTheDelegateTheFieldHoldsIsNotRecursion` (`Factorial` at limit 5, not reported) | RH2009-007 | `VerifyComplexity` + `Unmarked` | passes now, must stay |
| `FieldWithoutRecursionIsReportedBelowItsComplexity` (`Factorial` 5 at limit 4) | RH2009-007 | `VerifyComplexity` | fails now |
| `NestedInitializerLambdaIsScoredLikeAnExpressionBody`: 6 rows, lambda in an argument (5), in a `?:` true branch (4), and inside a lambda (7), each as field `=` and as expression-bodied property `=>` | RH2009-007, RH2009-005; parents-matrix nesting axis | `VerifyComplexity` | the 3 `=` rows fail now; the 3 `=>` rows pass and confirm the expected values |
| `ExplicitInterfacePropertyInitializerIsReportedOnItsIdentifier` (`int I.P { get; } = …`, 3 on `P`) | RH2009-007, RH2009-006; FC-024 | `VerifyComplexity` | fails now |
| `PartialPropertyIsJudgedByTheInitializerOfItsImplementingPart` (3, once, on the implementing part's `P`) | RH2009-007; FC-024 | `VerifyComplexity` | fails now |
| `StaticInterfaceMemberInitializersAreJudged` (`F` 5, `P` 3, `E` not reported) | RH2009-007; FC-024 | `VerifyComplexity` | fails now |
| `StructFieldAndRecordPropertyInitializersAreJudged` (`_compute` 5, record `X` 3) | RH2009-007; FC-016 | `VerifyComplexity` | fails now |
| `FieldInitializerIsJudgedNextToUnjudgedBaseTypeArguments` (`_first` 3; the base-type lambda is not judged) | RH2009-007, RH2009-005; FC-003 (2A boundary) | `VerifyComplexity` | fails now |
| `VerbatimFieldIdentifierIsReportedOnTheWholeToken` (`@event` 5) | RH2009-006; FC-023 | `VerifyComplexity` | fails now |
| `IncludedCodeInAnInitializerCounts` (`FEATURE` defined: 5) | RH2009-006, RH2009-007 | `VerifyComplexity`, `DefineSymbols` | fails now |
| `ExcludedCodeInAnInitializerCountsAsAbsent` (no `FEATURE`: 2, nesting from the lambda only, not reported) | RH2009-006, RH2009-007 | `VerifyComplexity` + `Unmarked` | passes now, must stay |
| `EnumMemberValueIsNotJudged` | none (non-goal; characterizes unchanged output) | `VerifyComplexity` | passes now, must stay |

Run on b216deb, filter `RH2009MethodsShouldNotExceedTheComplexityLimit`: 210 tests in total, 188 passed and 22 failed. The 22 failures are exactly the tests and rows marked "fails now" above. Each fails because the initializer diagnostic is missing. None fails on a compile error: actual counts are 0, or 1 where an accessor or local function is already reported. `scripts/test.sh --project architecture`: 281 passed, so `RequirementCoverageTests` is now satisfied for RH2009-007.

## Not covered, and why

- **Existing tests whose outputs flip.** I searched the test projects with `rg` for field, property, and event initializers in RH2009 sources, and for RH2009 in every test project. Only three tests assert a changed output: `LocalFunctionInsideFieldInitializerLambdaIsJudged`, `LambdaInFieldInitializerIsNotJudged`, and `LambdaOutsideEveryJudgedBodyIsNotJudged`. All three are updated. The other initializers in the RH2009 sources are `new object()`, which scores 0. Neither the RH0001 tests nor the SelfHosting tests assert RH2009 output on initializers.
- **RH2008 stays unchanged.** `RH2008…Tests.LambdaInFieldInitializerIsNotJudged` already pins it, so no new test.
- **Parameter default values and attribute arguments.** `ConstructorInitializerParameterDefaultsAndAttributeArgumentsAreNotPartOfTheBody` already pins them, unchanged.
- **`for`, `using`, and `fixed` declarators.** They are part of a judged body and covered by the body tests. No field or property node can hold them.
- **Form axis (one line or several lines).** Both are covered. One-line: `Mode`, `_start`, `F`/`P` in the interface, `@event`… Multi-line: `Score`, `Handlers`, `Clamp`/`Sign`. The analyzer reads no layout.
- **Line endings, code fix, Fix All, formatter, trivia in a gap, and documentation-comment ownership.** RH2009 has no code fix and no formatter counterpart, and it is not a layout rule. So FC-004 to FC-014, FC-018 to FC-021, FC-028 to FC-030, FC-038 to FC-043, and SHARED-DIAG-010 cannot reach the change. A CRLF variant would test nothing that the analyzer reads.
- **FC-006, FC-022, FC-036, and FC-044.** No rewrite, literal handling, rename, or semantic model guard is involved.
- **Exact limit boundary for an initializer.** Covered by `Factorial` at limit 5 (not reported) and limit 4 (reported). The general limit comparison is pinned by the RH2009-001 tests.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH2009MethodsShouldNotExceedTheComplexityLimitInitializerTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
