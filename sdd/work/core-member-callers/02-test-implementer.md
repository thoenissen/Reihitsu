Role: test implementer
Commit: 148dac86998d0892b1e23f967ac996f56d3588b4
Verdict: reproduced

The new check fails on the present code and names exactly the seven dead members of decision 8's removals. Everything else passes. The launch prompt carried no intended fix beyond the lead's recorded decisions.

## Tests

New: `tests/Reihitsu.ArchitectureTests/General/UnusedCoreMembersTests.cs`, with the detection in `tests/Reihitsu.ArchitectureTests/Helpers/UnusedMemberScan.cs`. No test here verifies a requirement, so none is tagged.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EveryCoreMemberHasAProductionCaller` | reproduction | `UnusedMemberScan` over `Assemblies.Implementation` | **red**, green after the removal |
| `CoreMembersAreReportedWithoutTheirCallers` | FC-017: the scan sees Core, and the callers are what keeps a member alive | `UnusedMemberScan` over Core alone | green |
| `MemberWithoutLiveCallerIsReported` (17 rows, exact list of names) | FC-002, FC-003, FC-017: method, internal method, overload, chain, mutual calls, chain through a private method, generic overload, property, unread setter, callee of an unused getter, constructor-set property, iterator with its callee, static field (readonly and writable), constructor-set field, constructor, override | two assemblies compiled into a `FixtureDirectory` | green |
| `UsedMemberIsNotReported` (13 rows) | FC-003, the live side: chain, method group, lambda, generic method direct and as method group and with two type parameters, callee of a used getter, static field with its initializer's callee, object initializer, iterator, private method, constants, enum members | same | green |

Adapted in `tests/Reihitsu.Core.Test`; green now and after the removal:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FluentChainTests.CreateCollectsInvokedAndNonInvokedLinks`, `CreateKeepsOnlyTheLastNullForgivingInTheOperator`, `RightSideOfNullConditionalAssignmentIsNoPartOfTheChain`: `AttachedParts` assertion dropped, link assertions kept | none | `CreateChain` | green |
| `FluentChainTests.CreateCollectsNoLinkForElementAccessAndTrailingNullForgiving` (was `CreateTreatsElementAccessAndTrailingNullForgivingAsAttachedParts`): same | none | `CreateChain` | green |
| `OrderingDeclarationUtilitiesTests.DiagnosticLookupFindsContainingTypeAndMember` (was `DiagnosticLookupHelpersFindContainingDeclarations`): `TryGetMemberDeclaration` part dropped | none | `CoreSyntaxTestHelper` | green |
| `OrderingDeclarationUtilitiesTests.ChangesMemberOrderReturns…` (4 tests, were `ChangesInitializerExecutionOrderReturns…`): same inputs and results, asked through the live `ChangesMemberOrder` with the type's symbol | SHARED-ORDER-007 | `GetTypeSymbol` | green |

No test method was deleted. What pins the dropped assertions and the moved cases:

- `AttachedParts` (kinds and tokens): nobody reads the data, so no live behavior loses cover. That these parts are no links stays asserted in the same tests. The behavior of attached parts in layout is pinned by `AttachedPartLineStartTests` (formatter).
- `TryGetMemberDeclaration`: the live lookup of that test, `TryGetContainingTypeAndMember`, stays asserted. `ModifierOrderingUtilities.TryGetCheckedDeclaration` is a separate method that was never covered by this test.
- The four initializer cases: only a static member moved past a static event field initializer has a code-fix-level test (`NoCodeFixWhenMoveChangesInitializerExecutionOrderAcrossEventField` of RH7103 and RH7109). For the instance event field, the moved event field, and the event field without an initializer I found none, so all four moved instead of being deleted.

### Exclusions of the check, as stated in `UnusedMemberScan`

- Constants and enum members: the compiler writes the value into the using code. Constants are recognized by reflection, because the ArchUnitNET data does not tell one from a writable static field; a writable static field is therefore judged.
- Types: only members are reported.
- Private members and `PropertyMember` (judged through the accessors).
- No exclusion by name. Overrides, interface implementations, and members of generic types would be reported although a caller may exist; Core has none, and the summary says so.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Core members without a production caller | n/a | architecture test | reproduced | expected none; observed `FluentChain.get_AttachedParts`, `FluentChainAttachedPart.get_Kind`, `get_Tokens`, `get_FirstToken`, `FluentChainLink.get_Node`, `OrderingDeclarationUtilities.TryGetMemberDeclaration`, `OrderingDeclarationUtilities.ChangesInitializerExecutionOrder` |

Checked in a throwaway worktree, since deleted; nothing of it is committed:

- With the members and types of decision 8 removed, all 32 tests of the new class and all 1071 Core tests pass.
- Each rule of the scan was switched off in turn, and at least one fixture row failed each time: generic matching, property as origin, own initialization, fixed point, enum members, private members, static constructor. The constants rule was switched off in the working tree and restored.

## Not covered, and why

- The check does not report `FluentChainAttachedPart` and `FluentChainAttachedPartKind` as types. It turns green once the members are gone, so the two types have to be removed deliberately (01-skeptic.md, *Dead types*).
- An unused type, constant, or enum member: decision 7.
- Interface implementation and constructed generic type: same limit as the override row, which characterizes it; Core declares none.
- Line endings, trivia, directives, code-fix, formatter, and documentation-mode classes: the check reads compiled assemblies, and no analyzer or formatter behavior changes.

Observation for the removal (FC-031): the `FluentChain.GetConditionalTokens` documentation names "dot or opening bracket"; only the attached parts pass a bracket.

## Commands

```shell
scripts/test.sh --project architecture --filter "FullyQualifiedName~UnusedCoreMembers"
scripts/test.sh --project core --filter "FullyQualifiedName~FluentChainTests|FullyQualifiedName~OrderingDeclarationUtilitiesTests"
scripts/test.sh --project architecture
```

The full architecture project ran with 362 passed and the reproduction as its one failure.

## Follow-up candidates

_None._
