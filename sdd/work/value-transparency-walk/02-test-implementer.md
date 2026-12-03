Role: test implementer
Commit: 16217d8
Verdict: reproduced

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from SHARED-DEBUG-003, RH1001-003, and output question 1, which the maintainer answered **B** (`00-lead.md`). Under B, a nested conditional or `switch` that never produces a value counts as a value the rule cannot judge: RH2006/RH2007 stop reporting it, and RH1001/RH1002 keep today's result.

## Tests

All tests are new. Each test class gets them at the end of its `Tests` or `Methods` region.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH2006…Tests.VerifyConditionalWithBranchThatNeverProducesAValueIsNotReported` (M1: outer conditional, inner all-throw `switch` in parentheses) | SHARED-DEBUG-003; FC-027 | `Verify(source)` | **fails** (reproduction): 1 unexpected RH2006 at (8,9) |
| `RH2006…Tests.VerifySwitchWithArmThatIsSwitchWithoutValueIsNotReported` (M2) | SHARED-DEBUG-003; FC-027 | `Verify(source)` | **fails**: 1 unexpected RH2006 |
| `RH2006…Tests.VerifySwitchWithArmThatIsConditionalWithoutValueIsNotReported` (M3, inner unwrapped both-throw conditional) | SHARED-DEBUG-003; FC-027 | `Verify(source)` | **fails**: 1 unexpected RH2006 |
| `RH2006…Tests.VerifyBranchThatNeverProducesAValueBehindNullForgivingOperatorIsNotReported` (`!` cell, inner `switch` and inner conditional) | SHARED-DEBUG-003; FC-027 | `Verify(source)` | **fails**: 2 unexpected RH2006 |
| `RH2006…Tests.VerifyBranchThatNeverProducesAValueTwoLevelsDeepIsNotReported` (`flag ? (other ? (all-throw switch) : null) : ""`) | SHARED-DEBUG-003; FC-027 | `Verify(source)` | **fails**: 1 unexpected RH2006 |
| `RH2006…Tests.VerifyBranchThatNeverProducesAValueIsNotReportedInEveryArgumentForm` (named `message:`, with detail message) | SHARED-DEBUG-003; parents matrix | `Verify(source)` | **fails**: 2 unexpected RH2006 |
| `RH2006…Tests.VerifyNestedConditionalWithThrowBranchAndBranchWithoutTextIsReported` (other side of the boundary: nested conditional or `switch` with one `throw` and one no-text branch, also behind `!`) | SHARED-DEBUG-003, SHARED-DIAG-005; FC-003 | `Verify(source, 3 diagnostics)` | passes |
| `RH2006…Tests.VerifyConditionalWithConstantConditionAndOneBranchWithTextIsNotReported` (M6: `true ? "" : message`, `false ? message : ""`) | SHARED-DEBUG-003; FC-016 (the constant condition must not enter the Debug path) | `Verify(source)` | passes |
| `RH2006…Tests.VerifyCastOfStringEmptyIsNotReported` (M7: `(string)string.Empty`) | none (characterization of unspecified behavior that lead decision 2 keeps) | `Verify(source)` | passes |
| `RH2007…Tests.VerifyConditionalWithBranchThatNeverProducesAValueIsNotReported` (M4) | SHARED-DEBUG-003; FC-027 | `Verify(source)` | **fails** (reproduction): 1 unexpected RH2007 at (8,9) |
| `RH2007…Tests.VerifyNestedConditionalWithThrowBranchAndBranchWithoutTextIsReported` | SHARED-DEBUG-003, SHARED-DIAG-005; FC-003 | `Verify(source, 1 diagnostic)` | passes |
| `RH1002…Tests.VerifyBranchOrArmThatNeverProducesAValueIsNotReported` (N1, N2, N3) | none (SHARED-EQUAL-002 leaves the form unspecified; maintainer answer B keeps it) | `Verify(source)` | passes |
| `RH1002…Tests.VerifyBranchThatNeverProducesAValueBehindNullForgivingOperatorOrTwoLevelsDeepIsNotReported` | none; FC-027 | `Verify(source)` | passes |
| `RH1002…Tests.VerifyArgumentThatNeverProducesAValueIsNotReported` (N5 top level; constant condition choosing the all-throw branch) | none (unspecified per SHARED-EQUAL-002) | `Verify(source)` | passes |
| `RH1001…Tests.VerifyDeclarationWithBranchThatNeverProducesAValueIsReported` (G1, G2, `!` cell, two levels deep) | RH1001-003 | `Verify(source, 4 diagnostics)` | passes |
| `RH1001…Tests.VerifyDeclarationWhoseInitialValueNeverProducesAValueIsReported` (G3 top level; constant condition choosing the all-throw branch) | RH1001-003 | `Verify(source, 2 diagnostics)` | passes |
| `RH1001…Tests.VerifyCreationWithComparerBranchThatNeverProducesAValueIsNotReported` (RH1001 comparer-argument walk: `new HashSet<S>(flag ? (all-throw switch) : EqualityComparer<S>.Default)`) | none (unspecified per SHARED-EQUAL-002) | `Verify(source)` | passes |

`…` abbreviates the full class names:

- `RH2006DebugAssertMustProvideMessageTextAnalyzerTests`
- `RH2007DebugFailMustProvideMessageTextAnalyzerTests`
- `RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzerTests`
- `RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzerTests`

The 7 failing tests fail only on the issue's own difference: an unexpected RH2006/RH2007 diagnostic, with expected 0 and actual 1 or 2. Every one of the other 150 tests of the four classes passes on this head (16217d8).

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| M1 `Debug.Assert(c, flag ? (x switch { _ => throw … }) : "")` | LF | analyzer RH2006 | reproduced | RH2006 reported vs not reported (SHARED-DEBUG-003 + answer B) |
| M2, M3, `!` cells, two levels deep, named / with-detail argument | LF | analyzer RH2006 | reproduced | same |
| M4 `Debug.Fail(flag ? (x switch { _ => throw … }) : null)` | LF | analyzer RH2007 | reproduced | RH2007 reported vs not reported |
| N1–N3, `!`, deeper, N5, constant condition | LF | analyzer RH1002 | as expected | not reported, as today |
| G1–G3, `!`, deeper, constant condition; creation comparer argument | LF | analyzer RH1001 | as expected | initial-value cells reported; comparer-argument cell not reported, as today |

There is no CRLF variant: the four walks judge expression values and read no trivia or layout, so line endings cannot reach them. The skeptic found the same: the *Form* axis does not apply. Code fix and Fix All are not involved, since none of the four rules has a code-fix provider. The formatter is not a counterpart surface for these rules.

## Not covered, and why

- Already pinned, so no new test (coverage-first):
  - top-level all-throw for the Debug rules (M5): `RH2006…VerifyConditionalWithoutValueOnAnyPathIsNotReported`, `VerifySpecExampleOfConditionalsWithoutTextIsReported`; `RH2007…VerifyConditionalsWithoutTextAreReported`;
  - a `throw` branch next to a value branch (M8, N4, G4): the tests the skeptic lists in `01-skeptic.md`;
  - parentheses and `!` around values (M9 and siblings);
  - RH1001/RH1002 following a constant condition: `RH1002…VerifyConstantConditionCountsOnlyChosenBranch`, `RH1001…VerifyConstantConditionChoosingCreationWithoutComparerLeavesDeclaredTypeReported`;
  - the cast on the comparer side: the wrapped-cast tests of RH1001/RH1002.
- RH2007 parent forms (named argument, detail overload), the `!` cell, and the deeper cells have one RH2007 test only. Static proof that they share one call site: `rg -n "IsMessageWithoutText" src/Reihitsu.Analyzer` shows that RH2006 and RH2007 both call `DebugMessageTextAnalysisUtilities.IsMessageWithoutText` on the message argument, and the RH2006 tests cover those cells.
- RH1001 parents beyond a local declaration: the field, property, cast operand, and `with(…)` parents of the nested no-value cell are not added. The tests the skeptic names already cover the `throw` cell through each of those parents. The nested no-value cell changes no outcome under answer B, which keeps RH1001 as it is today.
- Failure classes:
  - FC-015 and FC-016 (private copy) are structural; the auditor checks them, not a test.
  - FC-031 (stale XML summaries) is for the cleaner and auditor.
  - The trivia, directive, rewrite, code-fix, formatter-stability, and unsupported-shape classes cannot reach the change: it is analyzer-only value judging, with no rewrite and no layout.
  - Of the matrices, only *Parents of the handled node* applies, and it is covered as described above.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2006DebugAssert|FullyQualifiedName~RH2007DebugFail|FullyQualifiedName~RH1001TypesUsedAsKeys|FullyQualifiedName~RH1002TypesUsedForEquality"
```

## Follow-up candidates

_None._
