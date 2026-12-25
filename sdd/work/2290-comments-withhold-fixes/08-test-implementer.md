Role: test implementer
Commit: fd03ae8
Verdict: tests written

Three new tests (five cases) pin decision 10. No existing test was changed.

The prompt and the lead's file state decision 10 as an expected result; SHARED-CASING-010 decides it on its own ("every member of a group of reported names"), so the expected values come from the requirement.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH4107 `FixAllSkipsAGroupWhoseMemberSharesItsLineWithAComment`, comment behind the first member | SHARED-CASING-010, SHARED-FIX-017 | `Verify` with `BatchFixedCode` | fails: the single fix renames `Total` although its line holds a comment |
| the same, comment behind the second member | SHARED-CASING-010, SHARED-FIX-017 | as above | passes |
| RH4107 `FixAllSkipsAGroupWhoseMemberIsUsedOnALineWithAComment`, first member used next to the comment | SHARED-CASING-010, SHARED-FIX-017 | as above | fails: the single fix renames `Total` although a use shares its line with a comment |
| the same, second member used next to the comment | SHARED-CASING-010, SHARED-FIX-017 | as above | passes |
| RH4103 `FixAllRenamesAMethodWhoseOverloadSharesItsLineWithAComment` | SHARED-CASING-010, SHARED-FIX-017 | `Verify` | fails: the overload with the comment is renamed too |

- The two RH4107 tests also expect that `Limit`, outside the group, is renamed. They follow `FixAllSkipsAGroupWhoseMemberStandsInADocumentWithATab`, which pins the same for SHARED-FIX-015.
- Today's Fix All already skips the group, so the two failing RH4107 cases fail on the single fixes, which the same `Verify` checks first. The two passing cases pass because the second member is refused today for its collision (SHARED-CASING-009); they must go on passing.
- The RH4103 test is the other side of the condition: two overloads receive the same name without a conflict, so they are no group and the one without a comment is renamed.

Checked in a throwaway copy of the repository, since deleted, with a rough stand-in for SHARED-FIX-017 in the casing fixes and the repository's analyzers turned off:

- the withheld name stays a member of its group: all 178 tests of the two classes pass;
- the withheld name is dropped before the groups are formed: all four RH4107 cases fail in the Fix All, as do the four cases of the existing tab and hiding-carrier tests. So the new cases catch this mistake, the passing ones included.

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **Both members of the group withheld.** SHARED-FIX-017 alone leaves both; `FixAllLeavesTheFieldWithACommentOnTheLineOfAUse` (RH4109) pins that a Fix All leaves a withheld name.
- **The other casing rules.** The group is formed once, in `CasingCodeFixProviderBase<T>` (`rg GetDuplicateTargetCandidatesAsync src`); the tab tests are on RH4107 and RH4103 for the same reason.
- **CRLF.** The group does not depend on line breaks; the RH4109 tests of SHARED-FIX-017 run on both.

## Commands

```shell
scripts/test.sh --project analyzer --filter "ClassName~RH4107ProtectedFieldCasing|ClassName~RH4103MethodNameCasing"
scripts/test.sh --project architecture
```

On the unchanged production code: 3 of 178 fail, the three cases named above; the architecture tests pass.

## Follow-up candidates

_None._
