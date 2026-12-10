Role: test implementer
Commit: 09cc484
Verdict: #1475: tests written; #1740: tests written

My prompt named no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. Both issues remove code with no production caller; there is no bug to reproduce, so no reproduction and no scenario table exist. This stage removes and retargets the tests that reference the members to be deleted (00-lead, decisions 3 and 5), so the tree builds at every commit once the implementer deletes the production members. No production code is touched.

## thoenissen/Reihitsu#1475

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DocumentationCommentUtilitiesTests.ShiftContinuationExteriorMarkersAppliesColumnOffset` | — | — | Deleted (only test reference to `ShiftContinuationExteriorMarkers`) |

### Scenarios (bug fix)
_N/A._ No bug to reproduce.

### Not covered, and why
- No new test: the removed method has no caller, so no condition is added, removed, or moved on a reachable path. The shared private helpers (`RewriteContinuationExteriorMarkers`, `CreateExteriorTrivia`) stay covered by `AlignContinuationExteriorMarkersUsesRequestedColumn`, which is unchanged.
- Failure classes and matrices: none reach a change that touches no reachable code (01-skeptic, *Breaking inputs*).

## thoenissen/Reihitsu#1740

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `UsingDirectiveOrderingUtilitiesTests.UsingHelpersReorderCompilationUnitAndNamespaceUsings` | — | plain MSTest | Retargeted from `OrderUsings` to `ComputeCanonicalOrder` (decision 3); `WithUsings` now receives `SyntaxFactory.List(...)` of the result. Same expected arrays (`_compilationUnitReorderedOrder`, `_namespaceReorderedOrder`). Passes on the current tree, which confirms the skeptic's reading that both methods produce the same order for this input |
| `UsingDirectiveOrderingUtilitiesTests.OrderUsingsOrdersAliasesByTargetRootNamespace` | — | — | Deleted; pinned by `ComputeCanonicalOrderOrdersAliasesByTargetRootNamespace` and RH7207 `AliasUsingsAreGroupedByRootNamespace` |
| `UsingDirectiveOrderingUtilitiesTests.OrderUsingsKeepsCommentWithItsDirective` | — | — | Deleted; asserted only `OrderSubset`'s guard, which goes with `OrderUsings`. Production path pinned by RH7207 `CodeFixPreservesAttachedCommentWhenReordering` |

The fields `_aliasTargetRootOrder` and `_commentDirectiveOrder`, used only by the two deleted tests, are deleted with them. None of the touched tests carried a `[Requirement]` tag, so no requirement loses a covering test. The `cref` to `OrderUsings` in the deleted test's summary is gone; `rg 'OrderUsings\b|ShiftContinuationExteriorMarkers' tests` now finds nothing.

### Scenarios (bug fix)
_N/A._ No bug to reproduce.

### Not covered, and why
- No new test: the removal moves no token and touches no gap; production reaches the order only through `ComputeCanonicalOrder` and the formatter's using phase, both unchanged and already covered (01-skeptic table).
- Failure classes and matrices: none reach the change (01-skeptic, *Breaking inputs*).

## Whole run

### Commands
```shell
scripts/test.sh --project core
scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.UsingDirectiveOrderingUtilitiesTests.UsingHelpersReorderCompilationUnitAndNamespaceUsings"
```
Both green on the changed tree (core: 1006 passed, 0 failed). `scripts/format.sh` over both test files changed nothing.

### Follow-up candidates
_None_ beyond those already in 00-lead.
