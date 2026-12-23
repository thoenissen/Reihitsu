Role: test implementer
Commit: the commit that adds this file, on top of 82a2de8
Verdict: tests written

My prompt carried no intended fix or suspected cause. It asked for tests of SHARED-CASING-010, and decision 21 gives the same output as the requirement's own text.

## Tests

Each test runs with the withheld document sorted in front of and behind the clean one (two rows), because the candidates are compared in document order.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH4107….FixAllSkipsAGroupWhoseMemberStandsInADocumentWithATab` | SHARED-CASING-010, SHARED-FIX-015 | `Verify` | red, both rows |
| `RH4107….FixAllSkipsAGroupWhoseMemberStandsInADocumentWithAHidingCarrier` | SHARED-CASING-010, SHARED-FIX-012 | `Verify` | red, both rows |
| `RH4103….FixAllRenamesAMethodWhoseOverloadStandsInADocumentWithATab` | SHARED-CASING-010, SHARED-FIX-015 | `Verify` | green, both rows |
| `RH4103….FixAllRenamesAMethodWhoseOverloadStandsInADocumentWithAHidingCarrier` | SHARED-CASING-010, SHARED-FIX-012 | `Verify` | green, both rows |

- The red rows all fail in the check "Fix all in project" on one difference: expected `Total` kept, observed `_total`. `Limit`, outside the group, becomes `_limit` as expected, and the single-fix check before it passes.
- The green tests are the other side of the condition "whose renames conflict when both are applied": `compute()` and `compute(int)` of one partial class receive the same name and do not conflict, so the clean one is renamed. They must stay green. `RenameWithoutConflictAsync` gives `null` for a rename that changes a document with a hiding carrier, which is not a conflict between the two names.

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- A group in clean documents: pinned by `RH4107….FixAllSkipsFieldsThatWouldReceiveTheSameNameAndRenamesTheOthers` and `RH4106….FixAllCorrectsEveryDiagnostic`.
- A withheld name without a group: pinned by `RH4103….FixAllLeavesTheDiagnosticsOfADocumentWithATabAndRenamesUsesThere` and `RH4103….FixAllLeavesADocumentWithAHidingCarrierUnchanged`.
- The other casing rules: the group is decided in `CasingCodeFixProviderBase<T>` alone (`rg GetDuplicateTargetCandidatesAsync src`), private and without an override.
- A Fix All in one document: the two group tests skip this check. `GetFixAllDiagnosticsAsync` reads only that document's diagnostics, so it does not see a group member in another document, whether or not a tab or carrier is there. SHARED-CASING-010 does not name this scope. Read from the code, not run.
- Line endings: a rename changes no layout.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH4107ProtectedFieldCasingAnalyzerTests|FullyQualifiedName~RH4103MethodNameCasingAnalyzerTests"` — 71 rows: 4 red as above, 67 green
- `scripts/test.sh --project architecture` — 367 passed

## Follow-up candidates

_None._
