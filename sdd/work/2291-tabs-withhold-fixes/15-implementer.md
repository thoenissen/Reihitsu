Role: implementer
Commit: the commit that adds this file, on top of e5b6d2f
Verdict: tests pass

My prompt carried no intended fix or suspected cause; decision 21 gives the same output as the unchanged requirement's text.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Base/CasingCodeFixProviderBase{T}.cs` | A name whose document lets no fix be offered is a candidate again, marked `IsWithheld`: it is never renamed, but takes part in the comparison of same-new-name candidates. Two withheld candidates are not compared, and a Fix All with only withheld candidates returns the solution as it is, so files full of tabs cost no trial renames | SHARED-CASING-010, SHARED-FIX-015 |
| same | `RenameWithoutConflictAsync` no longer refuses a rename because a changed document holds a hiding carrier, which is no conflict. `RenameOutsideHiddenCodeAsync` adds that refusal for every rename that is offered or applied (single fix and Fix All) | SHARED-CASING-010, SHARED-FIX-012 |
| same | `ResolveFixAllCandidateAsync` deleted: a copy of `ResolveRenameDeclarationAsync`, which the Fix All now calls. Without it the class would exceed RH2111's 500 lines | none (cleanup) |
| `src/Reihitsu.Analyzer.CodeFixes/Base/CasingRenameSafetyUtilities.cs` | The carrier check moved, unchanged, from `ChangesProjectsUnsafelyAsync` into `ChangesDocumentWithHidingCarrierAsync` | SHARED-FIX-012 |

## Policy owners
- Whether a document lets a fix be offered: `rg MayOfferFixesAsync src` — `ReihitsuCodeFixProviderBase` alone; asked once per candidate here.
- Hiding carrier in a changed document: `rg HoldsHidingCarrierAsync src` — owner `ReihitsuCodeFixProviderBase`; callers `CasingRenameSafetyUtilities` and the RH2001 fix, which is unchanged.
- Same-new-name group: `rg GetDuplicateTargetCandidatesAsync src` — `CasingCodeFixProviderBase<T>` alone.

## Production diff size
`git diff --shortstat origin/main -- src`: 39 files changed, 337 insertions(+), 525 deletions(-). This round: 2 files changed, 102 insertions(+), 65 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH4107ProtectedFieldCasingAnalyzerTests|FullyQualifiedName~RH4103MethodNameCasingAnalyzerTests"`: Failed: 4, Passed: 67, Total: 71, red as handed over
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Naming|FullyQualifiedName~RH2001"` (every casing rule and RH2001): Failed: 0, Passed: 1491, Total: 1491, no warnings
- `scripts/test.sh --configuration Debug --project architecture`: Failed: 0, Passed: 367, Total: 367

## Disputed tests or scope
- **Carrier in a third document.** Moving the carrier check also changes groups whose members both stand in clean documents while a third document that uses one of them holds a carrier. The comparison no longer takes the carrier for a conflict, or for the absence of one: overloads that do not conflict are no longer skipped for it, and conflicting names are both skipped in either order. That is SHARED-CASING-010's text. Read from the code; no test covers it.
- **Adjacent-fix candidate, existed before the run.** `CandidatesConflictAsync` also reports a conflict when the second rename is unsafe on its own, for example because excluded code holds its name, so a non-conflicting first member (an overload) is skipped although its rename is safe. Such a second member in a withheld document now has this effect again, as on `origin/main`. Repair: also require that the second rename succeeds alone, about 6 lines and one more trial rename per conflict. The reverse, a conflicting first member that is unsafe on its own, is not seen as a conflict and would need a decision. Read from the code, not run.

## Architecture findings
_None._

## Follow-up candidates
_None._
