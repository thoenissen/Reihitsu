Role: test implementer
Commit: <see git log: "Test implementer repair round 1 for value-transparency-walk">
Verdict: tests written

Repair round 1, auditor finding 1 (`06-auditor.md`). My prompt carried no intended fix, suspected cause, or hoped-for verdict; it named the auditor's suggested change only as a suggestion, and I re-derived the repair from the specs.

## Derivation

- RH1001-003 decides the outcome only for the forms its two lists name and says: "Among the forms it leaves out is a `switch` expression without arms, or whose arms are all `throw` expressions."
- `VerifyDeclarationWithBranchThatNeverProducesAValueIsReported`: every cell is a conditional or `switch` that has an all-throw `switch` or a both-throw conditional as a branch or arm (also behind `!`, and two levels deep). Neither list names such a branch, so neither the exempt list ("whose two branches have one of these forms", "whose arms all have one of these forms") nor the reported list ("one of whose branches has one of these forms") applies. SHARED-DIAG-005, which the lists defer to for `throw` branches, lets "the other branches or arms alone decide"; a branch with no value branch at all leaves nothing to decide.
- `VerifyDeclarationWhoseInitialValueNeverProducesAValueIsReported`: cell `a` is the all-throw `switch` the requirement names as unspecified; cell `b` is a constant condition whose chosen branch is that form, again in neither list.
- The expected values come from maintainer answer B (`00-lead.md`), not from a requirement, so both tests verify no requirement and carry no tag — matching their RH1002 counterparts. RH1001-003 keeps 9 other tagged tests.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzerTests.VerifyDeclarationWithBranchThatNeverProducesAValueIsReported` | none (characterization under answer B); tag `RH1001-003` removed | `Verify(source, 4 diagnostics)` | passes (assertion unchanged) |
| `RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzerTests.VerifyDeclarationWhoseInitialValueNeverProducesAValueIsReported` | none (characterization under answer B); tag `RH1001-003` removed | `Verify(source, 2 diagnostics)` | passes (assertion unchanged) |

Only the two attributes changed; no assertion, source, or other test. `scripts/format.sh` changed nothing. All 46 RH1001 tests pass.

## Scenarios (bug fix)
Not applicable in this repair round; see `02-test-implementer.md`.

## Not covered, and why
- The auditor's hint that `RH2006…VerifyCastOfStringEmptyIsNotReported` could carry `SHARED-DEBUG-001` is not a finding and not on the worklist; left untagged as in 02.
- The untested nested zero-arm `switch` (auditor hint) is not on the worklist; it takes the same code path as the tested all-throw cells.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH1001TypesUsedAsKeys"
```

## Follow-up candidates
_None._
