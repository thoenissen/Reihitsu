Role: test implementer
Commit: (this commit)
Verdict: tests written

Behavior change, written on head bdba855 from RH7103-002, -006, -008, -010 of `sdd/specs/analyzer/RH7103.md`, the maintainer's answers 1B/2B1 and decision 1 in `00-lead.md`, and the candidates of `02-skeptic.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

New files and changes:
- `tests/Reihitsu.Analyzer.Test/Ordering/RH7103StaticElementsMustAppearBeforeInstanceElementsOperatorTests.cs` (new, `BatchCodeFixTestsBase`, its Fix All scenario is the `checked` example of RH7103-008).
- `tests/Reihitsu.Core.Test/OrderingDeclarationUtilitiesTests.cs`: one data-driven test of `OrderingDeclarationUtilities.IsStatic` (decision 4 of `00-lead.md`). It is the one owner of the decision for the analyzer and the fix, so a direct test catches a private copy drifting (FC-015).

## Tests

All in `RH7103StaticElementsMustAppearBeforeInstanceElementsOperatorTests` unless noted. "Fails now" means it fails today only because RH7103 reports nothing on an operator ("expected N actual 0", or "expected 2 actual 1" where the one actual is the expected CS0558).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| StaticOperatorsAfterAnInstanceCompoundAssignmentOperatorAreReported | RH7103-002 | `Verify(source)` | fails now |
| StaticOperatorsAfterAnInstanceCompoundAssignmentOperatorAreMovedInTheirWrittenOrder | RH7103-006, RH7103-008; FC-007, FC-008 | `Verify(source, fixed)` | fails now |
| StaticOperatorAfterAnInstanceIncrementOperatorOfAStructIsReported | RH7103-002 | `Verify(source)` | fails now |
| StaticAbstractOperatorAfterAnInstanceOperatorOfAnInterfaceIsReported | RH7103-002; FC-024 | `Verify(source)` | fails now |
| StaticExplicitOperatorImplementationAfterAnInstanceOneIsReported | RH7103-002, RH7103-003; FC-024 | `Verify(source)` | fails now |
| PublicStaticOperatorAfterAnInstanceExplicitOperatorImplementationIsNotReported | RH7103-003; FC-003 | `Verify(source)` | passes (stable side) |
| StaticExplicitDecrementImplementationAfterAnInstanceExplicitIncrementImplementationIsReported | RH7103-002, RH7103-003; FC-024 | `Verify(source)` | fails now |
| StaticOperatorAfterABinaryOperatorWithoutStaticIsReported | RH7103-002 (CS0558 example) | `Verify(source)`, CS0558 in markup | fails now |
| StaticOperatorIsMovedInFrontOfABinaryOperatorWithoutStatic | RH7103-006; FC-007 | `Verify(source, fixed, FixedState.MarkupHandling = Allow)`, CS0558 kept in the fixed state | fails now |
| StaticConversionOperatorAfterAConversionOperatorWithoutStaticIsReported | RH7103-002, RH7103-005; FC-016 | `Verify(source)`, CS0558 in markup | fails now |
| StaticConversionOperatorIsMovedInFrontOfAConversionOperatorWithoutStatic | RH7103-006; FC-016 | `Verify(source, fixed, …Allow)` | fails now |
| StaticOperatorInFrontOfTheInstanceOperatorAndOtherKindsAfterItAreNotReported | RH7103-002 (negative example); FC-003 | `Verify(source)` | passes (stable side) |
| StaticOperatorAfterAnInstanceMethodIsNotReported | RH7103-002; FC-003 (kind boundary, other direction) | `Verify(source)` | passes (stable side) |
| StaticOperatorsAfterInstanceOperatorsOfARecordAreReported | RH7103-001, RH7103-002 | `Verify(source)` | fails now |
| StaticOperatorAfterAnInstanceOperatorOfARecordStructIsReported | RH7103-001, RH7103-002 | `Verify(source)` | fails now |
| StaticOperatorAfterAnInstanceOperatorOfAUnionIsReported | RH7103-001, RH7103-002 | `Verify(source)` | fails now |
| StaticIncrementOperatorAfterAnInstanceIncrementOperatorIsReported | RH7103-002; FC-026 (same token on both sides) | `Verify(source)` | fails now |
| StaticOperatorAfterAbstractVirtualAndOverrideInstanceOperatorsIsReported | RH7103-002 | `Verify(source)` | fails now |
| StaticOperatorAfterAReadonlyInstanceOperatorOfAStructIsReported | RH7103-002 | `Verify(source)` | fails now |
| StaticExternOperatorAfterAnExternInstanceOperatorIsReported | RH7103-002 | `Verify(source)` | fails now |
| StaticOperatorAfterAnInterfaceInstanceOperatorWithADefaultBodyIsReported | RH7103-002, RH7103-003 | `Verify(source)` | fails now |
| StaticOperatorWhoseStaticModifierAnIfSplitsIsReportedWithoutFix (LF, CRLF) | RH7103-001, RH7103-002; FC-020 | `VerifyNoCodeFixIsOffered` without `DEBUG`; `VerifyWithPreprocessorSymbols(…, "DEBUG")` with CS0558 in markup | fails now on the first half; the `DEBUG` half was run on its own and passes (nothing reported, CS0558 on `+`) |
| StaticOperatorIsMovedInFrontOfTheFirstInstanceOperator (LF, CRLF) | RH7103-006; FC-007 | `VerifyCodeFixWithEndOfLine` | fails now |
| StaticOperatorOfAnExtensionBlockIsMovedInFrontOfTheInstanceOperator (LF, CRLF) | RH7103-010 | `VerifyCodeFixWithEndOfLine` | fails now |
| StaticOperatorAfterAnInstanceIncrementOperatorOfAnExtensionBlockIsReported | RH7103-010 | `Verify(source)` | fails now |
| FixAllCorrectsEveryDiagnostic (override, scenario = `checked` example) | RH7103-008; FC-008 | `BatchCodeFixTestsBase`, `NumberOfFixAllIterations = 1` | fails now |
| `OrderingDeclarationUtilitiesTests.IsStaticOfAnOperatorFollowsTheStaticModifier` (6 rows: instance `+=`, instance `++`, `-` without static, static `+`, conversion without static, static conversion) | RH7103-002; FC-015 | direct call | 4 rows without `static` fail now, 2 static rows pass |

Every expected value comes from the spec examples (RH7103-002/-006/-008/-010) or, for the skeptic's candidates, from the answered pattern "static exactly when it carries `static`" (decision 1); fixed outputs follow RH7103-006 (in front of the first matching instance member) and RH7103-008 (written order).

## Scenarios (bug fix)

_N/A_ (behavior change).

## Not covered, and why

- *A directive in the span an ordering fix moves* (directive/place/partner cells): the change does not touch the moved or crossed span or `OrderingMoveSafety`. `rg -n "OperatorDeclarationSyntax|IsStatic\(" src/Reihitsu.Core src/Reihitsu.Analyzer src/Reihitsu.Analyzer.CodeFixes` shows the only kind-dependent reads in the move path are `HasInitializer`/`IsLayoutField` (false for operators, `OrderingDeclarationUtilities.cs` lines 439-440, 504) and the explicit-interface check (line 490); the directive guards read no member kind. The cells stay pinned by the existing RH7103 tests (`RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzerTests`, `…WarningPairTests`). The one new path — a directive inside an operator's modifier list, read now for the first time — is covered by `StaticOperatorWhoseStaticModifierAnIfSplitsIsReportedWithoutFix`.
- Skeptic candidate 10 (optional `#if` group between instance and static operator): left out for the same reason.
- CRLF on the report-only tests: line endings do not reach the static/instance classification; the fix tests carry LF and CRLF (`VerifyCodeFixWithEndOfLine`).
- A non-public instance operator (CS9308): the skeptic's "not a member" case; RH7103-003 unchanged, nothing new to pin.
- FC-013/FC-014: RH7103 is an order rule the formatter does not judge (SHARED-DIAG-010); `OrderRuleReportsAShapeTheFormatterKeeps` already pins that.
- FC-018/FC-036 (naming), FC-022/FC-023, FC-029, FC-038–FC-043 (no unsupported shape), FC-045, FC-046 (no new walk): no path from the change.
- FC-031 (stale comments): the implementer's and auditor's check; no test.
- Picking-the-element matrix: the target pick is unchanged; the Fix All scenario and the move test with two instance operators (`checked +=`, `+=`) have the target as the first of three-plus group members, so a wrong pick shows.
- Existing tests asserting a changed output: `rg -n operator tests/Reihitsu.Analyzer.Test/Ordering/RH7103*.cs` finds only `FixLeavesTheOtherMembersOfTheTypeAsWritten`, whose single operator is static and is not reported before or after the change; left unchanged. No other test project runs RH7103.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Ordering.RH7103StaticElementsMustAppearBeforeInstanceElementsOperatorTests"
scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.OrderingDeclarationUtilitiesTests.IsStaticOfAnOperatorFollowsTheStaticModifier"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7103"
```

On bdba855: analyzer class 26 failed, 4 passed (the 3 stable-side tests and `CodeFixProvidesFixAllProvider`); Core 4 failed, 2 passed; architecture 282 passed.

## Follow-up candidates

_None._
