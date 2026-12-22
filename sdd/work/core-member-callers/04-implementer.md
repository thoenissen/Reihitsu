Role: implementer
Commit: 57d03357cbe452dd47048b832cda11d277a903ee
Verdict: tests pass

The launch prompt carried no intended fix beyond the lead's decision 8. `EveryCoreMemberHasAProductionCaller` failed first with the seven members the test handover lists, and passes now.

## Changes

No row changes a requirement; the last column names the requirement whose behavior must stay.

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/FluentChainAttachedPart.cs`, `Enumerations/FluentChainAttachedPartKind.cs` | Deleted | SHARED-CHAIN-001 |
| `src/Reihitsu.Core/FluentChain.cs` | `AttachedParts` removed, with its constructor parameter, its list, and the `ElementBindingExpressionSyntax` case of `Collect`, which only filled that list. Two receivers were unwrapped from a null-forgiving operator only so that no attached part was recorded for it; `Collect` now walks the expression itself, whose null-forgiving case continues with the operand. `CollectMemberAccess` then was two statements and is inlined. Documentation of `Collect` and `GetConditionalTokens` updated | SHARED-CHAIN-001 |
| `src/Reihitsu.Core/FluentChainLink.cs` | `Node` and its constructor parameter removed | SHARED-CHAIN-001 |
| `src/Reihitsu.Core/OrderingDeclarationUtilities.cs` | `TryGetMemberDeclaration` and `ChangesInitializerExecutionOrder` removed. The two private `ChangesMemberOrder` overloads with the `fieldOrderSetsLayout` flag existed so that `ChangesInitializerExecutionOrder` could pass `false`; their bodies moved unchanged into the two public overloads. The type symbol's layout check is now evaluated only when a layout field changes its order, instead of always; it has no side effect | SHARED-ORDER-007, SHARED-ORDER-008 |

Kept on purpose:

- `Collect`'s `pendingConditional` parameter: it is now only compared with `null`, and still decides whether a binding or an assignment without its conditional access forms links.
- The class documentation of `FluentChain` about attached parts: SHARED-CHAIN-001 keeps the term, and it says why such a part is no link.

For the auditor: `Collect` recurses once more per `!.` or `!?.` link than before, for the null-forgiving operator, while the extra `CollectMemberAccess` frame per member access is gone. The stack check on every level is unchanged. The stack use of a very deep chain was not measured.

## Policy owners

- Links of a chain: `rg "new FluentChainLink\(" src` finds only `FluentChain.Collect`.
- Member order as behavior: `rg "ChangesMemberOrder" src` finds only `OrderingDeclarationUtilities`, called by `RegionBlockLayout` and `TypeMemberOrderingCodeFixProviderBase`.

## Production diff size

5 files changed, 33 insertions(+), 248 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

All in Debug, all with 0 failed and 0 skipped:

| Project | Filter (`FullyQualifiedName~`, joined by "or") | Passed |
|---|---|---|
| architecture | none | 363 |
| core | `FluentChain`, `OrderingDeclarationUtilities`, `AttachedPart` | 91 |
| formatter | `Chain`, `AttachedPart`, `Depth`, `Stack`, `Deep` | 661 |
| analyzer | `RH5201`, `RH5112`, `RH5111`, `RH5048`, `RH5115`, `RH5116`, `RH7103`, `RH7109`, `RegionBlock` | 1166 |
| analyzer | `RH7102`, `RH7309`, `RH3002StatementMustNotUseUnnecessaryParenthesesDeep` | 255 |
| cli | `DeepNesting` | 14 |

`reihitsu-format` changed none of the three edited files.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
