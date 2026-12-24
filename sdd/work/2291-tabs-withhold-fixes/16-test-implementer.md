Role: test implementer
Commit: the commit that adds this file, on top of e11e506
Verdict: tests written

My prompt carried no suspected cause or fix. It asked for both sides of decision 22; the expected values come from SHARED-CASING-010 and SHARED-FIX-012.

## Tests

The two names stand in two clean documents, and a third document with a hiding carrier uses one of them. Each test has two rows: the first name used there, or the second, because the candidates are compared in document order.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH4107….FixAllSkipsAGroupWhoseMemberIsUsedInADocumentWithAHidingCarrier` | SHARED-CASING-010, SHARED-FIX-012 | `Verify` | green, both rows |
| `RH4103….FixAllRenamesAMethodWhoseOverloadIsUsedInADocumentWithAHidingCarrier` | SHARED-CASING-010, SHARED-FIX-012 | `Verify` | green, both rows |

- Names that conflict (`Total`, `total`): both keep their diagnostics, and `Limit`, outside the group, becomes `_limit`. The single fixes rename only the name the third document does not use.
- Names that do not conflict (`compute()`, `compute(int)`): the overload the third document does not use is renamed, the other keeps its diagnostic.
- **Seen red.** Run in a temporary worktree on e5b6d2f, the code before efc4e98, one row of each test fails in "Fix all in project" on the behavior of decision 22: with `Total` used, `total` became `_total`; with `compute(int)` used, `compute()` was not renamed. The other two rows pass there too; they pin the reverse order.

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- A tab in the third document: a rename may change it there (SHARED-FIX-015); pinned by `RH4103….FixAllLeavesTheDiagnosticsOfADocumentWithATabAndRenamesUsesThere`.
- A group member declared in the document with the carrier: pinned by the tests of `14-test-implementer.md`.
- The other casing rules: the group is decided in `CasingCodeFixProviderBase<T>` alone, as `14-test-implementer.md` shows.
- A Fix All in one document: skipped for the conflicting names only, because it does not see the member in the other document, as in `14-test-implementer.md`.
- The adjacent-fix candidate under *Disputed tests or scope* in `15-implementer.md`, a second rename that is unsafe for another reason: outside decision 22, left to the lead.
- Line endings: a rename changes no layout.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH4107ProtectedFieldCasingAnalyzerTests|FullyQualifiedName~RH4103MethodNameCasingAnalyzerTests"` — 75 passed
- `scripts/test.sh --project architecture` — 367 passed

## Follow-up candidates

_None._
