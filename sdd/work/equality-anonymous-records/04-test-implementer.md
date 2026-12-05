Role: test implementer
Commit: dc12926 (tests written and run on this head; `src/` unchanged)
Verdict: tests written

The prompt carried no intended fix or hoped-for verdict. The issue's option A and its "Done when" goals were read as proposals; expected values come from SHARED-EQUAL-006 (and the unchanged SHARED-EQUAL-001/003), not from the code. Tests lane: every test passes on the unchanged code.

## Tests

RH1001 = `tests/Reihitsu.Analyzer.Test/Performance/RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzerTests.cs`, RH1002 = `tests/Reihitsu.Analyzer.Test/Performance/RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzerTests.cs`. All use `Verify(source[, diagnostics])` on `AnalyzerTestsBase<TAnalyzer>`; neither rule has a code fix.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH1001 `VerifyRecordStructKeysHoldingSuchStructAreNotReported` — `HashSet<KeyStruct>`, `Dictionary<KeyStruct, int>`, `readonly record struct`, record struct with own `Equals`/`GetHashCode` not reported; `HashSet<S>` reported (FC-003, FC-016) | SHARED-EQUAL-006 | `Verify` | pass |
| RH1001 `VerifyRecordClassKeysHoldingSuchStructAreNotReported` — `KeyClass` as set element and dictionary key, generic `GenericClassKey<S>` | SHARED-EQUAL-006 | `Verify` | pass |
| RH1001 `VerifyGenericRecordStructConstructedWithSuchStructIsNotReported` — `GenericKey<S>`, `GenericKey<(int, S)>` not reported; `ValueTuple<S>` reported (FC-003) | SHARED-EQUAL-006 | `Verify` | pass |
| RH1001 `VerifyRecordsInsideNullableAndTupleKeysAreNotLookedThrough` — `KeyStruct?`, `(int, KeyClass)`, `(int, KeyStruct)`, `GenericKey<S>?`, `(int, (string, GenericKey<S>))` not reported; `(KeyStruct, S)` and `(int, S)` reported (FC-002 "other than through", FC-003) | SHARED-EQUAL-006 | `Verify` | pass |
| RH1001 `VerifySystemTupleKeyHoldingSuchStructIsNotReported` — `Tuple<int, S>`, `Tuple<S>` | SHARED-EQUAL-006 | `Verify` | pass |
| RH1001 `VerifyRecordKeysHoldingSuchStructAreNotReportedOnCreationsAliasesAndCollectionExpressions` — `new HashSet<KeyStruct>()`, `new Dictionary<KeyClass, int>()`, alias + `new()`, collection expression | SHARED-EQUAL-006 | `Verify` | pass |
| RH1002 `VerifyAnonymousTypesAndRecordsHoldingSuchStructAreNotReported` (existing; retagged, see below) | SHARED-EQUAL-001, SHARED-EQUAL-006 | `Verify` | pass |
| RH1002 `VerifyOperationsOverAnonymousTypesHoldingSuchStructAreNotReported` — `Select(x => new { x }).Distinct()`, `.ToHashSet()`, `ToDictionary(x => new { x })`, query `group … by new { a.Value, a }` not reported; `items.Distinct()` reported | SHARED-EQUAL-006 | `Verify` | pass |
| RH1002 `VerifyAnonymousTypeInsideTupleKeyIsNotLookedThrough` — `(x.Value, new { x })`, `(x.Value, ("a", new { x }))` not reported; `(new { x }, x)` and `(x.Value, x)` reported (FC-002, FC-003) | SHARED-EQUAL-006 | `Verify` | pass |
| RH1002 `VerifyRecordKeysInsideTupleOrNullableAreNotLookedThrough` — record struct / record class inside a tuple key, `(KeyStruct?)` key, `new GenericKey<S>(x)` not reported; `(new KeyStruct(…), x)` reported | SHARED-EQUAL-006 | `Verify` | pass |
| RH1002 `VerifySystemTupleKeyHoldingSuchStructIsNotReported` — `GroupBy(x => Tuple.Create(x.Value, x))`, `Select(x => Tuple.Create(x)).Distinct()` | SHARED-EQUAL-006 | `Verify` | pass |

Changed existing test: RH1002 `VerifyAnonymousTypesAndRecordsHoldingSuchStructAreNotReported` (found by `rg "record|new \{" tests/Reihitsu.Analyzer.Test/Performance/RH100*`; the skeptic's table missed it). It already pins the RH1002 example's `GroupBy(x => new { x.Value, x })`, `new KeyStruct(…)`, `new KeyClass(…)` (as `record Entry`), the anonymous-type `join`, and `Distinct` over record structs — exactly SHARED-EQUAL-006's decision. Its tags changed from SHARED-EQUAL-001 + SHARED-EQUAL-003 to SHARED-EQUAL-001 + SHARED-EQUAL-006: its source holds no nullable value type or tuple, so SHARED-EQUAL-003 was incidental. Assertions unchanged. SHARED-EQUAL-003 stays covered by its other tests in both files.

`scripts/test.sh --project architecture`: 282 passed (the missing SHARED-EQUAL-006 coverage that 01/03-spec-author reported is closed).

## Scenarios (bug fix)

_N/A_ (tests lane).

## Not covered, and why

- RH1001 anonymous-type key: unreachable (00-lead decision 6; 02-skeptic *Premise*) — no test.
- Contrast lines `HashSet<(int, S)>` (RH1001) and `GroupBy(x => (x.Value, x))` (RH1002): pinned by the SHARED-EQUAL-003 tests (`VerifyNullableAndTupleKeysAreJudgedByTheTypesInside`, `VerifyNullableAndTupleComparedTypesAreJudgedByTheTypesInside`); repeated in new tests only as the reported side next to the unreported one.
- Collection surfaces per type kind: one call site. `rg -n "ShouldReportDiagnostic\(|LacksEqualityMembers" src/Reihitsu.Analyzer/Rules/Performance/RH100[12]*.cs` — every RH1001 registration (lines 395, 452, 472, 495, 515) calls `ShouldReportDiagnostic`, which calls `StructEqualityPerformanceAnalyzerBase.LacksEqualityMembers` on type argument 0 (line 96); RH1002 has the single call at line 159 on `GetEqualityComparisonType`. The type-kind decision is that one method's switch, so each type kind needs no test per surface; one creation/alias/collection-expression test was still added for RH1001 and several operations for RH1002.
- Line endings, formatter parity, code fix, Fix All, comments/directives in gaps (FC-004/005/007–014/019–021/038–043): no layout, no code fix, no formatter surface; the change is a type-kind decision.
- FC-006/022–029/036: no rewrite. FC-015: one owner (`LacksEqualityMembers`). FC-031/037: no production change. FC-033/034/035: no reproduction; expected values from the spec examples. *Matrices for every change*: none applies (no token removed, no node handling or position-picking).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Performance.RH100"
scripts/test.sh --project architecture
```

Result on this head: analyzer filter 172 passed, 0 failed; architecture 282 passed, 0 failed.

## Follow-up candidates

_None._
