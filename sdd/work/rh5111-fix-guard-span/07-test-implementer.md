Role: test implementer
Commit: (this commit; see `git log -1 -- sdd/work/rh5111-fix-guard-span/07-test-implementer.md`)
Verdict: tests written

This is a repair of two tests under decision 6 in `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The expected outputs are unchanged. Only the inputs moved: each declarator now starts at column 12, which is where the unchanged RH5111-004 and SHARED-FIX-006 keep it (the declarator's first token keeps its column). This follows the sibling tests `VerifyPragmaBetweenTypeAndNameOfALocalDeclarationDoesNotWithholdTheFix` and `VerifyPragmaInFrontOfASecondDeclaratorDoesNotWithholdTheFix`, so the tests now check only the guard and not re-indentation.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests.VerifyPragmaInFrontOfTheDeclaratorOfAForStatementDoesNotWithholdTheFix` (LF, CRLF): input `i` and its `= 0` line moved from column 13 to 12; expected output unchanged | RH5111-005 | `VerifyCodeFixWithEndOfLine` | green on 9511e83; red on the 85ee664 provider at `Iterative code fix application` (fix withheld) |
| `RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests.VerifyPragmaInFrontOfTheDeclaratorOfAUsingStatementDoesNotWithholdTheFix` (LF, CRLF): input `s` and its `= new …` line moved from column 15 to 12; expected output unchanged | RH5111-005 | `VerifyCodeFixWithEndOfLine` | green on 9511e83; red on the 85ee664 provider at `Iterative code fix application` (fix withheld) |

To get the red check, I temporarily restored the provider from 85ee664 and ran the two tests: 4 of 4 failed at `Iterative code fix application`. I then restored the provider to the head. No production code is changed in this commit.

## Scenarios (bug fix)
_Not a bug fix: this is a behavior change._

## Not covered, and why
No new cells. Coverage is otherwise as in `05-test-implementer.md`. The column-keeping of a declarator that starts a later line, where the document layout would move it, is RH5111-004 behavior and this run does not change it. These two tests deliberately do not test it.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests.VerifyPragmaInFrontOfTheDeclaratorOf"
```

Result on the head with this repair: `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111"` gives Failed 0, Passed 254, Total 254. `scripts/format.sh` on the test file changed nothing.

## Follow-up candidates
_None._
