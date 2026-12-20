Role: test implementer
Commit: faeb9d5 (tests and this handover; this line amended in the follow-up commit)
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the change asked for (bring the two disputed code-fix tests in line with the corrected change docs, plus the built-code side), which decisions 9 and 10 of `00-lead.md` and `07-spec-author.md` already state; I worked from those files and the change docs. No production code was touched.

## thoenissen/Reihitsu#1559

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests.VerifyFixKeepsTheGapBehindALabelsColonInTheBodyAsWritten` (LF, CRLF) — rewritten and renamed from `VerifyFixWritesTheSpaceBehindALabelsColonInTheBody`; tag changed from FMT-SPACE-042 to SHARED-FIX-013 | SHARED-FIX-013 | `Verify(source, fixedSource, diagnostics)` with `ConvertEndOfLine` | Green: `void M(int x) { goto L; L:M(x); }` gives the laid-out body with `L:M(x);` (the change doc's RH5417 example, *Before and after*) |
| `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixWritesTheSpaceBehindALabelsColonInTheBuiltBody` (LF, CRLF) — new, the built-code side | SHARED-FIX-007, FMT-SPACE-042 | `Verify(source, fixedSource, diagnostics)` with `ConvertEndOfLine` | Green: `void M() => Run(() => { goto L; L:M(); });` gives the change doc's *After*, with `L: M();` in the lambda's block |

### Not covered, and why
- RH5403's kept side (the change doc names it next to RH5417): no separate test. Both fixes keep a statement part through the same call, `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(..., keepsLinesAboveParts: true, ...)` with parts from `ConstructPartsCodeFixUtilities.GetStatementParts` (`rg -n "FormatAroundPartsAsync|GetStatementParts" src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5403*.cs src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5417*.cs`); the gap inside a part is decided in that shared layout-only call, not in either provider.
- Coverage-first: `rg` for `goto` and label colons in the analyzer test project found no existing test of a label's colon gap in a part a fix keeps or in a body a fix builds (RH3208's label fixtures all have a space or a line break behind the colon already), so neither value was pinned.

## thoenissen/Reihitsu#1550

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixKeepsTheRefReturnTypeGapAsWrittenAndWritesTheSpaceBehindTheRefOfATupleTypeInTheBuiltBody` (LF, CRLF) — rewritten and renamed from `VerifyFixWritesTheSpaceBehindTheRefOfARefReturnTypeInFrontOfATupleType`; tags SHARED-BODY-003 and SHARED-FIX-007 added to FMT-SPACE-024 | SHARED-BODY-003, SHARED-FIX-007, FMT-SPACE-024 | `Verify(source, fixedSource, diagnostics)` with `ConvertEndOfLine` | Green: the change doc's RH3202 example; the signature stays `ref(int, int) M()` and the lambda's local becomes `ref (int, int) r = ref s_t;` — both sides in one fixture |

### Not covered, and why
- The plain `ref(int, int) M() => ref s_t;` (signature kept, no built tuple) is not a separate test: the rewritten test's signature is the same kept gap in the same fix path, and 07 checked the plain shape with `scripts/apply-fix.sh`.

## Whole run

### Discrimination check
The three tests pass on the head (6d9dfa4 code). To see that the built-code expectations are not vacuous, I temporarily reverted `L: M();` to `L:M();` and `ref (int, int) r` to `ref(int, int) r` in the RH3202 expected outputs: all four runs (two tests, LF and CRLF) failed on exactly that line (`-L:M();` / `+L: M();`, `-ref(int, int) r` / `+ref (int, int) r`), then I restored the file. The RH5417 rewrite asserts the output the implementer reported the fix already gives.

### Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/fmt-space-empty-ref-tuple/timing.log scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/fmt-space-empty-ref-tuple/timing.log scripts/test.sh --configuration Debug --project architecture
```
Results: analyzer filter `Passed: 278, Failed: 0`; architecture `Passed: 331, Failed: 0`. `scripts/format.sh` over both test files changed nothing.

### Follow-up candidates
_None._
