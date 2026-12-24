Role: test implementer
Commit: the commit that adds this file
Verdict: tests written

The prompt carried no intended fix or hoped-for verdict. `RH5111AssignmentsMustHaveProperLineBreaksTabFixGuardTests` now has 64 cases: 9 red, 55 green on `ea2936d`'s code. Both spec examples follow the text of RH5111-007 in the working tree (`29-spec-author.md`, not committed yet when this ran).

## Tests
Every test covers LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleTabInsideALineInFrontOfTheAssignmentWithholdsTheFix` (members `.E(2).E(3).C` and `(a +→a)?.B.C` added) | RH5111-007 | `VerifyNoCodeFixIsOffered` | red (2): a fix is offered |
| `TabInsideALineOfTheChainInFrontOfTheAssignmentWithholdsTheFix`, 5 rows: `No wrapped link, wrapped value`; `…, wrapped operator`; `…, nested conditional access`; `Wrapped link in front of the assignment only, several links behind it`; `…, one link behind it` | RH5111-007 | `VerifyNoCodeFixIsOffered` | red (5): a fix is offered |
| the same, row `Null-forgiving operator that ends the line in front of the link` | RH5111-007 | `VerifyNoCodeFixIsOffered` | green: withheld already |
| `FixAllLeavesAnAssignmentBehindATabAsWritten` (`(a +→a)?.B.C` now stays; `a?.B.C` added as a second corrected member) | RH5111-007, SHARED-FIX-002 | `Verify`, then `VerifyNoCodeFixIsOffered` | red (2): `(a +→a)?.B.C = 4` is rewritten |
| `SpecExampleIndentingTabsAndATabInTheAssignmentKeepTheFix` (was `…AndATabWithoutAWrappedLinkKeepTheFix`) | RH5111-007 | `VerifyFixAllInOneIterationWithEndOfLine` | green (2) |
| `SpacesInFrontOfTheAssignmentKeepTheFix`, rows `No wrapped link` and `Wrapped link in front of the assignment only` | RH5111-007 | `VerifyCodeFixWithEndOfLine` | green (2) |
| `TabElsewhereKeepsTheFix` (was `…OfAnAssignmentWithAWrappedLink`, rows unchanged) | RH5111-007 | `VerifyCodeFixWithEndOfLine` | green (12) |

- `TabInFrontOfAnAssignmentWithoutAWrappedLinkKeepsTheFix` is removed; its 3 rows are the `No wrapped link` rows above.
- The Fix All scenario of the base class holds `a?.B.C` instead of `(a +→a)?.B.C`, because it needs two diagnostics whose fix is offered. It is green.
- The two inputs of "For the lead" in `28-implementer.md` are the `Null-forgiving operator…` row and the `…several links behind it` row; the second is in the spec example as well.

## Not covered, and why
- The other RH5111 classes were not run, as the prompt limits the run to this class. `27-test-implementer.md` found tabs only in two declarator tests there, which this requirement does not reach.
- The architecture tests were not run, for the same reason.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksTabFixGuardTests"`

## Follow-up candidates
_None._
