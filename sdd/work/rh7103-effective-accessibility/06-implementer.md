Role: implementer
Commit: 5097581
Verdict: tests pass

Inputs: `00-lead.md` (decisions 5, 6, 8), `03-skeptic.md`, `04-spec-author.md`, `05-test-implementer.md`, the change doc `sdd/changes/2026-11/ordering-effective-accessibility.md`, `sdd/specs/shared/ordering-accessibility.md`, and the spec and test diff against `origin/main`. My prompt carried no intended fix, cause, or verdict beyond pointing at the decided structure in `00-lead.md`. The commit above is the test implementer's tip that I started from.

Before the change, the four rules' test classes gave 77 failed and 447 passed, as `05-test-implementer.md` states. After it, 524 of 524 pass.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/OrderingDeclarationUtilities.cs` | New `GetOrderingAccessibilityGroup(MemberDeclarationSyntax)`: the stated group; `ExplicitInterfaceImplementation` for every explicit implementation; `None` for a static constructor, an extension block, and a `partial` type declaration without a stated accessibility; otherwise `Public` when the parent is an `InterfaceDeclarationSyntax` and `Private` in every other case. New `TryGetStaticOrderingAccessibilityGroup`, which is RH7103's group: every constructor gets one shared group, and it returns `false` for a declaration in no group. New private `IsExplicitInterfaceImplementation` (method, property/indexer/event via `BasePropertyDeclarationSyntax`, operator, conversion operator). `GetEffectiveAccessibilityGroupForReadonlyOrdering` removed. `GetAccessibilityGroup` (written accessibility only) kept as the building block; its Core test still uses it | SHARED-ORDACC-001..006, RH7103-009 |
| `src/Reihitsu.Core/Enumerations/OrderingAccessibilityGroup.cs` | New `ExplicitInterfaceImplementation` value after `None`; `None`'s summary now also covers "in no group" | SHARED-ORDACC-003..006 |
| RH7102 analyzer and code fix | `GetAccessibilityGroup` → `GetOrderingAccessibilityGroup` | RH7102-001, SHARED-ORDACC-002 |
| RH7109 analyzer and code fix | `GetEffectiveAccessibilityGroupForReadonlyOrdering` → `GetOrderingAccessibilityGroup` | RH7109-001, SHARED-ORDACC-002 |
| RH7103 analyzer and code fix | Both build the accessibility part of the key from `TryGetStaticOrderingAccessibilityGroup`, and both skip a member it rejects | RH7103-003, RH7103-009, SHARED-ORDACC-004..006 |
| RH7110 analyzer | Uses `GetOrderingAccessibilityGroup` and skips `None` and `ExplicitInterfaceImplementation` | RH7110-001, RH7110-005 |
| `tests/Reihitsu.Core.Test/OrderingDeclarationUtilitiesTests.cs` | Deleted `GetEffectiveAccessibilityGroupForReadonlyOrderingUsesInterfaceDefaults` and `GetEffectiveAccessibilityGroupForReadonlyOrderingKeepsNonInterfaceDefaults`, together with the helper they tested (lead decision 8). No other test changed | — |

Comments: each changed method's summary and inline comment describe the new code (FC-031). The RH7110 skip comment now names RH7110-005 and SHARED-ORDACC-005/006, and the RH7103 loop comment states the constructor group.

## Policy owners
- Accessibility group of the ordering rules: `rg -n "GetAccessibilityGroup|GetEffectiveAccessibilityGroupForReadonlyOrdering|OrderingAccessibilityGroup\b" src`. Before: `OrderingDeclarationUtilities.GetAccessibilityGroup`, plus `GetEffectiveAccessibilityGroupForReadonlyOrdering`, each called separately by the analyzers and fixes. After: one owner, `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup`. RH7103's constructor exception has one statement, `TryGetStaticOrderingAccessibilityGroup`, which the analyzer and the fix both call, so the fix cannot miss a target the analyzer reports (FC-009).
- Default accessibility / explicit implementation: `rg -n "ExplicitInterfaceSpecifier\s*(!=|is not|==) null|IsExplicitInterfaceImplementation|HasImplicitPrivateAccessibility|GetEffectiveAccessibility\b" src`. Other owners outside Core: `DocumentationAnalysisUtilities.IsExplicitInterfaceImplementation` and `HasImplicitPrivateAccessibility`, `NamingAccessibilityClassifier.GetEffectiveAccessibility` (all in `Reihitsu.Analyzer`, which Core cannot reference), and the RH2004 analyzer and fix. They stay unchanged, as decision 6 says; consolidating them is the follow-up `00-lead.md` already lists.

## Production diff size
`git diff --shortstat origin/main -- src` (working tree before the commit): 9 files changed, 96 insertions(+), 24 deletions(-). No new type, but a new enum member `OrderingAccessibilityGroup.ExplicitInterfaceImplementation`. New public Core members: `GetOrderingAccessibilityGroup` and `TryGetStaticOrderingAccessibilityGroup`. Removed public member: `GetEffectiveAccessibilityGroupForReadonlyOrdering`. All three follow from decision 5.

## Deleted special cases
_N/A._ The run declares no shape unsupported.

## Tests run
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Ordering.RH7102|FullyQualifiedName~Ordering.RH7103|FullyQualifiedName~Ordering.RH7109|FullyQualifiedName~Ordering.RH7110"`: Passed 524, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 12680, Failed 0.
- `scripts/test.sh --configuration Debug --project core`: Passed 933, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 281, Failed 0.
- `scripts/format.sh --force <changed files>`: formatted 0 of 10 files.

## Disputed tests or scope
_None._ The only test change is the deletion of the two Core helper tests that decision 8 orders.

## Architecture findings
_None._ The analyzer/fix duplication the skeptic reported (decision 5) is resolved: both sides of every rule now read the group from the same Core helper.

## Follow-up candidates
_None_ beyond those already in `00-lead.md`.
