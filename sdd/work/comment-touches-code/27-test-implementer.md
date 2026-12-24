Role: test implementer
Commit: 1adf252 (the tests are in the commit that adds this file)
Verdict: tests written

The prompt carried no intended fix or hoped-for verdict. All tests are in the new class `RH5111AssignmentsMustHaveProperLineBreaksTabFixGuardTests`; 59 cases, 34 red and 25 green on the unchanged code.

## Tests
Every test covers LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleTabInsideALineInFrontOfTheAssignmentWithholdsTheFix` | RH5111-007 | `VerifyNoCodeFixIsOffered` | red (2): a fix is offered |
| `TabInsideALineOfTheChainInFrontOfTheAssignmentWithholdsTheFix` (28 rows) | RH5111-007 | `VerifyNoCodeFixIsOffered` | red (28): a fix is offered |
| `FixAllLeavesAnAssignmentBehindATabAsWritten` | RH5111-007, SHARED-FIX-002 | `Verify`, then `VerifyNoCodeFixIsOffered` on the result | red (2): the withheld members are rewritten, `.C` in the wrong column |
| `InnerFixIsOfferedWhileATabWithholdsTheOuterFix` | RH5111-007 | the same | red (2): the outer assignment is rewritten |
| `SpecExampleIndentingTabsAndATabWithoutAWrappedLinkKeepTheFix` | RH5111-007 | `VerifyFixAllInOneIterationWithEndOfLine` | green (2) |
| `WrappedReceiverIndentedWithTabsKeepsTheFix` | RH5111-007 | `VerifyCodeFixWithEndOfLine` | green (2) |
| `TabElsewhereKeepsTheFixOfAnAssignmentWithAWrappedLink` (12 rows) | RH5111-007 | `VerifyCodeFixWithEndOfLine` | green (12) |
| `TabInFrontOfAnAssignmentWithoutAWrappedLinkKeepsTheFix` (3 rows) | RH5111-007 | `VerifyCodeFixWithEndOfLine` | green (3) |
| `TabInsideAnAssignmentThatIsNotBehindAConditionalAccessKeepsTheFix` | RH5111-007 | `VerifyCodeFixWithEndOfLine` | green (1) |
| `SpacesInFrontOfTheAssignmentKeepTheFix` (3 rows, twins of the spec example) | RH5111-007 | `VerifyCodeFixWithEndOfLine` | green (3) |

The Fix All scenario the base class requires (2 tabs-indented assignments) passes as well.

Proof that the red tests can pass: with a throwaway guard in a worktree outside the repository, since removed, all 543 cases of `FullyQualifiedName~RH5111` passed. No expected value was taken from it.

## Existing tests
None changed. No RH5111 test expected a fix that RH5111-007 withholds: a search for tabs finds only two declarator tests in `…LaterLineTests`, and the run with the throwaway guard left every existing RH5111 test green.

## Not covered, and why
- A receiver whose own wrapped line the layout joins or moves, such as `a[0,⏎1]?.B`: the link is off with spaces too. `26-spec-author.md` places it outside the class, in the register candidate. The rows with a tab at the start or end of a line therefore use an argument line that already stands where the layout puts it.
- The formatter and RH5201: the requirement changes neither.
- A tab in a multi-line literal or in excluded code in front of the assignment: the same kept text as the literal, comment, and directive rows.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksTabFixGuardTests"`
- `scripts/test.sh --project architecture`: 367 passed

## Follow-up candidates
_None._
