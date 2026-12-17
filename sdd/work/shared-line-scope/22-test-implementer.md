Role: test implementer
Commit: c8700405 (tests written on c8700405; production code unchanged since 92f82694)
Verdict: #1773: no tests in this pass; #1443: tests written

My prompt named row 13 of `00-lead.md`, which is the lead's recorded decision. It carried no intended fix, suspected cause, or hoped-for verdict.

## Sources of the expected values

I took expected values from two sources:

- **Row 13.** A closing brace moves only where its owner's chain (`TryGetMemberColumn` with the owner as the member, SHARED-FIX-007 *The line begins with a member*) starts on a line that begins with a member. It takes that line's whitespace. Otherwise it stays, and the braces outward from it stay too.
- **`scripts/format.sh`** on each input, as a check of the brace's column. Fixtures are in `/tmp/ti22/fmt`, outside the repository. In every changed cell the formatter puts the nested type's brace in column 4 and the outer brace in column 0. Those are the columns of the chain lines (`    int _a`, `    void K(`, `    class B`, `    string _s`, `class C`/`class B`), so row 13 and the formatter agree.

I traced each chain on `TryGetMemberColumn` at `c8700405`. Each cell's chain starts on the line of the sibling that holds the first token starting the owner's line:

| Cell | First token of the owner's line | Sibling it belongs to |
|---|---|---|
| continuation | `2` | `_a` |
| member that does not start its line | `2` | `_a` |
| statement | `System` | `K` |
| sibling `}` | `}` | `K` |
| nested member | `int` of `_b` | `B` |
| verbatim tail | `;` | `_s` |

The comment-tail and one-line-header cells reach no member of the owner's list (`enclosingMember` is the owner itself or `null`), so they keep their expected values.

For the order shape I also used `scripts/apply-fix.sh RH5417` on `c8700405` (`/tmp/ti22/ord`, LF and CRLF, `fixed`, 0 invalid-result). It gives exactly the expected text in document order. The auditor's `r17doc` measured the same.

## thoenissen/Reihitsu#1773

_None._ Row 13 changes only the closing brace.

## thoenissen/Reihitsu#1443

All tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5417FunctionAndAccessorBodyBracesMustNotShareLineClosingBraceTests.cs` and run under LF and CRLF. A changed cell runs through `VerifyCodeFixWithEndOfLine`, which checks:

- the markup diagnostic;
- the iterative and Fix All results;
- one raw application.

"Fail" means I watched it fail on this head for the right reason. The head keeps `        } } }` (or `            } } }`) where the test expects the braces on lines of their own. No other line differs. In the `NK` order the head gives `        } } }` after `    class D`, against the Fix All result.

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixGivesTheClosingBraceOfATypeThatStartsBehindTheContinuationOfASiblingsInitializerTheColumnOfTheSiblingsLine` (was `FixKeeps…ContinuationOfASiblingsInitializer`; expected changed to `}`/`    }`/`}`) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fail |
| `FixGivesTheClosingBraceOfATypeThatStartsBehindAMemberThatDoesNotStartItsLineTheColumnOfTheChainsLine` (was `FixKeeps…AMemberThatDoesNotStartItsLine`) | SHARED-FIX-007 | same | fail |
| `FixGivesTheClosingBraceOfATypeThatStartsBehindAStatementOfASiblingsBodyTheColumnOfTheSiblingsLine` (was `FixKeeps…AStatementOfASiblingsBody`) | SHARED-FIX-007 | same | fail |
| `FixGivesTheClosingBraceOfATypeThatStartsBehindTheClosingBraceOfASiblingsBodyTheColumnOfTheSiblingsLine` (was `FixKeeps…TheClosingBraceOfASiblingsBody`) | SHARED-FIX-007 | same | fail |
| `FixGivesTheClosingBraceOfATypeThatStartsBehindAMemberNestedInASiblingTheColumnOfTheSiblingsLine` (was `FixKeeps…AMemberNestedInASibling`) | SHARED-FIX-007 | same | fail |
| `FixGivesTheClosingBraceOfATypeThatStartsBehindTheLastLineOfAVerbatimStringTheColumnOfTheSiblingsLine` (was `FixKeeps…TheLastLineOfAVerbatimString`) | SHARED-FIX-007 | same | fail |
| `FixGivesEachClosingBraceOutwardFromANestedTypeTheColumnOfTheLineWhereItsOwnersChainStarts` (was `FixMovesTheClosingBraceOfANestedTypeAndKeepsTheBracesOutwardFromABraceWhoseOwnerStartsBehindOtherCode`; `C` starts behind `_a`'s continuation, so its brace now moves to column 4 and `B`'s to column 0) | SHARED-FIX-007 | same | fail |
| `FixAllGivesTheClosingBraceOfATypeThatStartsBehindASiblingsWrappedParameterListALineOfItsOwn` (new; the auditor's RH5417 chain shape, two diagnostics, Fix All in one iteration plus the single fixes in document order) | SHARED-FIX-002, SHARED-FIX-007 | `VerifyFixAllInOneIterationWithEndOfLine` | pass |
| `EveryOrderOfTheSingleFixesGivesTheClosingBraceOfATypeThatStartsBehindASiblingsWrappedParameterListALineOfItsOwn` (new; same shape, orders `KN` and `NK`, each giving the Fix All text, then re-analysis is clean) | SHARED-FIX-002, SHARED-FIX-007 | `ApplyCodeFixesAtInOrderAsync` + `Verify(actual)` | `KN`: pass; `NK`: fail |

These tests keep their expected values from 16 (row 13 keeps the brace), and pass on this head:

- `FixKeepsTheClosingBraceOfATypeThatStartsBehindTheTailOfAMultiLineComment`
- `…TheTailOfAMultiLineCommentInTheMemberColumn`
- `…TheOneLineHeaderOfTheTypeAroundIt`
- `…TheOneLineHeaderOfTheNamespaceAroundIt`
- `FixMovesTheClosingBraceOfANestedTypeAndKeepsTheBracesBehindItWhereTheNextOwnerStartsBehindANamespaceHeader`
- the holding neighbours `FixGivesTheClosingBraceOfATypeBehindAMemberThatStartsItsLineALineOfItsOwn` and `…BehindACommentThatStartsItsLine…`

Class total on this head: 89 cases. 16 fail (7 changed tests × 2 line endings, plus `NK` × 2) and 73 pass.

### Not covered, and why

- **Code in front of a namespace (`using` or an assembly attribute in front of `namespace N`).** Row 13 lists it as holding. A namespace whose `using` shares its line does not start its own line, so the chain test refuses it. That is the same `enclosingMember == null` exit as the one-line-header cells already tested. It is the same call site (`TryGetMemberColumn` → `BeginsWithMemberOf`/`GetLineStartToken`, `rg -n "TryGetMemberColumn" src`), so I added no test.
- **The order test for RH3202 and RH5113** (the auditor's other measured rules). Both reach the brace through the same shared path, `BreakGaps` → `GetClosingBracesToSeparate` in `BlankLineCodeFixUtilities` (`rg -n "GetClosingBracesToSeparate" src`: one caller). My prompt asks for one rule, so RH5417, the issue's rule, stands for them.
- **Existing tests outside this class.** Before row 11, implementer 06 moved every brace behind a separated member, in the owner-line column. Under that, every pre-existing test passed except the row-10 RH5412 test (08). Row 13 moves a subset of those braces. It differs in column from 06 only where the owner's line does not begin with a member, and the only tests with such cells are 16's, updated here. So no other expected value changes. The implementer's full run confirms this.
- **Formatter stability of the new outputs.** Each changed expected output equals the formatter's layout of the brace lines (`/tmp/ti22/fmt`). The member layout around them is the fix's own layout, unchanged by row 13.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5417FunctionAndAccessorBodyBracesMustNotShareLineClosingBraceTests"
```

## Follow-up candidates

_None._
