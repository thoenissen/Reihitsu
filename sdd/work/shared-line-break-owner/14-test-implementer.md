Role: test implementer
Commit: see the commit that adds this file (subject "Apply raw single fixes in document order in the analyzer test base [skip ci]")
Verdict: tests written

Repair round 1, `00-lead.md` decision 17 (`13-implementer.md`, *Disputed tests or scope*). The prompt carried the change asked for (make the single-fix sequence deterministic and in document order); the implementer's handover carried a suggested route (order by `Location.SourceSpan.Start`). Neither was taken on trust: the change below is re-derived from SHARED-FIX-002 and the helper's code, and confirmed by a negative control. Production code untouched.

## Cause in the test base

`AnalyzerTestsBase<TAnalyzer, TCodeFix>.TryApplyCodeFixAsync` (used by `ApplyCodeFixAsync`, and so by the raw single-fix step of `VerifyEachCodeFixWithEndOfLine` / `VerifyFixAllInOneIterationWithEndOfLine`) picked `diagnostics.FirstOrDefault(fixable)` from `CompilationWithAnalyzers.GetAnalyzerDiagnosticsAsync`. That result has no defined order (the analyzers enable concurrent execution), so on order-dependent inputs the step fixed a later member first. SHARED-FIX-002 defines the reference result as "applying the single fixes one after another in document order". The sibling helper `RegisterActionsForEveryDiagnosticAsync` in the same file already orders by `SourceSpan.Start`.

## Change
| File | What changed |
|---|---|
| `tests/Reihitsu.Analyzer.Test/Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs` | `TryApplyCodeFixAsync` picks the fixable diagnostic with the smallest `SourceSpan.Start`, then the smallest `End`, then `Id` (ordinal), so two diagnostics at one position also resolve the same way every run. The summaries of `ApplyCodeFixAsync` and `TryApplyCodeFixAsync` say "first fixable diagnostic in document order" and why. |

No expected value changed. No test assertion changed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| The 10 arms of filter `FullyQualifiedName~ChainedAcrossLinesBefore` (RH5111, RH5113, RH5401, RH5408, RH5419; LF, CRLF), unchanged from `12-test-implementer.md` | SHARED-FIX-002, SHARED-FIX-007; FC-008, FC-016 | `VerifyFixAllInOneIterationWithEndOfLine` (its raw single-fix step now deterministic) | pass |

## Evidence
- With the change, the filter in six runs in a row: `Passed: 10` every time (before it was 10, 9, 7, 7 over four runs, per `13-implementer.md`).
- Negative control: the order temporarily reversed (`OrderByDescending` on `Start`): `Failed: 10`, every one at `VerifyEachCodeFixWithEndOfLine` line 168 (the raw single-fix comparison). So these inputs depend on the order, and the order the helper now uses decides the result. Reverted before committing.
- Whole analyzer project, Debug, two runs: `Passed: 14526, Failed: 0` both times. No other user of `ApplyCodeFixAsync`/`TryApplyCodeFixAsync` changed result.
- `scripts/format.sh` on the file: formatted 0 of 1.

## Not covered, and why
- The Microsoft verifier's own iterative single-fix check (`Verify`, `NumberOfIncrementalIterations`) chooses its own order; it is library code and was not changed. The raw step is the one the run owns.
- No new test: the change is test infrastructure for existing tests, and the negative control above shows the existing tests pin the order.

## Commands
```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~ChainedAcrossLinesBefore"
scripts/test.sh --configuration Debug --project analyzer
```

## Follow-up candidates
_None._
