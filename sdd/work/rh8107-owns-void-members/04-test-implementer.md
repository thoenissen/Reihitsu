Role: test implementer
Commit: f59e9f5c9e8f1b8cc0675e3dbb5c4d5713d73e32
Verdict: tests written

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH8106ElementReturnValueDocumentationMustHaveTextAnalyzerTests.VerifySpecificationExampleVoidMembersAreNotReported` (new) | RH8106-003; FC-003, both sides of the return-type boundary (`void` next to `Task` and `void*`) | `AnalyzerTestsBase<TAnalyzer>.Verify` with `ApplyAllowUnsafeToTestProject` | Red: 6 RH8106 diagnostics instead of 2. The four extra ones are the empty elements of `Handler`, `Run`, `Stop`, and `operator +=` |
| `RH8107VoidReturnValueMustNotBeDocumentedAnalyzerTests.VerifyOnlyTheFirstOfSeveralReturnsElementsIsReported` (new) | RH8107-001, RH8107-005, RH8107-006 | `Verify(source, fixedSource, onConfigure)` | Green: existing behavior that maintainer answer 1A keeps |

The RH8106-003 fixture is the spec example verbatim. The RH8107 fixture is the members `F` and `G` of the change doc (two elements each) plus `H` with three. It expects one diagnostic per member, then 7 single fix iterations or 3 Fix All iterations until every element is gone.

No existing test asserts an output the change doc changes: `rg "RH8106|RH8107" tests` and `rg "<returns ?/>|<returns></returns>" tests -l` were read, and no RH8106 test holds a `void` member. No test was changed.

## Scenarios (bug fix)

_N/A_, the lane is behavior change.

## Not covered, and why

- Both rules in one test: the helpers run one analyzer. The change doc's "after" is pinned per rule. For one element, the RH8107 side is pinned by `VerifyCodeFixRemovesEmptyReturnsElement` and the RH8106 side by the new test.
- The skeptic's other `void` shapes (interface member, explicit implementation, `partial`, `async`, `operator ++`, `/** */`, extension block, `<Returns/>`): not tested. The skeptic's run found that the container changes nothing in either analyzer, and RH8106-003 depends only on the return type. The method, delegate, and operator kinds are in the new test; the `void` conversion operator does not compile (skeptic: CS1547, CS0590).
- `<returns/>` nested in `<remarks>` on a `void` member: RH8106 never reports a nested element, pinned by `VerifyNoDiagnosticForEmptyReturnsNestedInRemarks`; RH8107 is pinned by `VerifyDiagnosticForReturnsTagNestedInRemarks`.
- Members that return a value (RH8106-001, RH8106-002), several elements included: pinned by the existing RH8106 tests.
- Rule page sentence: no test pins the description text; the spec checker reads it.
- FC-015, FC-016, FC-031: about the code, not the output, so left to the auditor. FC-046: no walk is required by the changed requirement.
- Formatter, trivia-gap, rewrite, naming, and unsupported-shape classes, and CRLF variants: the change touches no fix, no formatter phase, and no layout. The skeptic ran both rules under LF and CRLF alike.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8106ElementReturn|FullyQualifiedName~RH8107VoidReturn"`: 39 passed, 1 failed (the red test above).
- `scripts/test.sh --project architecture`: 367 passed, 0 failed; `EveryRequirementOfAnEnforcedSpecIsCovered` is green now.

## Follow-up candidates

_None._
