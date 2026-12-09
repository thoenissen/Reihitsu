Role: test implementer
Commit: 0a60a9c
Verdict: #2077: tests written (A cells removed per decision 12; C cells added, red on `origin/main`, green on head); #2092: unchanged, green; #2093: unchanged, green

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It carried two worklist items from the lead's decisions 11 and 12, and this pass carries them out. Expected counts (0 for every new cell) come from the skeptic's measurements on `main` (`02-skeptic.md`, cause C: "No fixture in this table reports a diagnostic"), not from patched code (FC-035).

All changes are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.cs`. The measuring helper is unchanged: 8× growth, `min(processor ratio, wall-clock ratio) <= 20`, LF then CRLF, input parsed before measuring, exact RH3002 count, and no AD0001. The class summary now lists only the axes that remain.

## thoenissen/Reihitsu#2077

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `KeptPairsBeginningManyFieldInitializerElementsAreAnalyzedInLinearTime` (skeptic `table`: `static readonly int[] Table = {` N × `(i << 3) \| 4` `};`, 1000 → 8000, 0) | FC-046 | ratio cost helper | pass on head (ratio 4.1–5.9); fail on `origin/main` (51.2) |
| `KeptPairsEndingManyFieldInitializerElementsAreAnalyzedInLinearTime` (skeptic `tablerev`: elements `4 \| (i << 3)`, 1000 → 8000, 0) | FC-046 | ratio cost helper | pass on head (7.0–7.3); fail on `origin/main` (56.3) |
| `KeptOperandPairsAlongOneLessThanChainAreAnalyzedInLinearTime`, `KeptOperandPairsAlongALessThanChainBehindAJoiningGreaterThanAreAnalyzedInLinearTime`, `KeptLessThanOperandPairsInManyInitializerElementsAreAnalyzedInLinearTime`, `KeptPairsStartingTheRightOperandOfLessThanInManyInitializerElementsAreAnalyzedInLinearTime` (B, unchanged) | FC-046 | ratio cost helper | pass |

Both C cells are kept because they reach different call sites. In `table`, the pair's `(` begins an element, so the lookup is the previous token: a `,` or the `{`. In `tablerev`, the pair's `)` ends an element, so the lookup is the next token: a `,` or the `}`. The skeptic lists these sites as separate calls under C: the previous-token calls in `OpensDeclarationPosition` and `WouldJoinTypeArgumentListAcrossOperands`, and the next-token calls in `IsFollowedByCastOperand`, `WouldDetachTypeArgumentList`, and `IsFollowedByAssignmentOperator`. They do not share one call site, so one test does not cover both.

**Sizing (FC-046).** The base is 1000 elements and the large input 8000. Measured on `origin/main` with this test file copied into a worktree, the large input takes about 1.2 s per analysis, and the ratios are 51.2 (`table`) and 56.3 / 56.9 (`tablerev`, processor / wall-clock). Both fail at LF, on the ratio assertion; the count assertions passed first. On head, measured twice in a scratch copy with the bound set to 0 so the times print, the ratios are 4.1–5.9 (`table`) and 7.0–9.4 (`tablerev`, the smaller ratio of each run is 7.0 and 7.3). So the regression exceeds the bound of 20 by a factor of about 2.5, and head stays below it by the same factor. Parsing is excluded from the measurement, and the parser is linear on this shape: the skeptic's `tablenp` and `tablemid` controls stay flat at 16000.

**Removed (decision 12): the five A cells.** `ReportedPairsInManyStatementsOfOneBlockAreAnalyzedInLinearTime`, `…ManyMembersOfOneTypeAreAnalyzedInLinearTime`, `…ManyTypesOfOneCompilationUnitAreAnalyzedInLinearTime`, `…ManyArgumentsOfOneListAreAnalyzedInLinearTime`, and `ReportedOperandPairsAlongOneAdditionChainAreAnalyzedInLinearTime`. Their source stays retrievable from b2a08cd for the A follow-up.

**Linear controls: removed as well.** These are `OneReportedPairInAMemberWithALongLessThanChainIsAnalyzedInLinearTime` and `OneReportedPairInAMemberWithManyStatementsIsAnalyzedInLinearTime`. Neither serves a mechanism in the run:
- Both were written as the A cell "one reported pair in a large member" (decision 3, the `ltparsepair` axis), and both already passed on `main`.
- The only pair in each, `return (s);`, sits in its own statement. Statements are span holders (`IsSpanHolder` in `RH3002OperatorSpanUtilities`), and `GetRelationalOperatorsOfSpan` skips nested span holders. So the run's single owner of operator positions (B and #2092) never scans the `<` chain or the N statements on that pair's behalf, apart from one pass over the block's children.
- The pair's neighbour tokens are `return` and `;`, not list boundaries, so C does not apply. It stands in no deep expression, so D does not apply.
- What grows with the member is the parse check, which is A.

Removing them keeps the class to the change (*Size the matrix to the production change*). The A follow-up should restore them, from b2a08cd, next to the five A cells.

### Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| C, `table` (pair begins each element of a long field initializer) | LF (CRLF once LF passes) | analyzer, syntax diagnostics | reproduced on `origin/main`; passes on head | ratio 51.2 on main, expected ≤ 20; 4.1–5.9 on head |
| C, `tablerev` (pair ends each element) | LF (CRLF once LF passes) | analyzer | reproduced on `origin/main`; passes on head | ratio 56.3 on main; 7.0–7.3 on head |

### Not covered, and why
- **`tablemid`, `tablenp`, `tablemidnp`:** both of the pair's neighbour tokens lie inside the element, or there is no pair. The skeptic measured these flat on `main`. They reach no changed lookup at a size-dependent cost, so they do not discriminate, and no control was added.
- **D (`pluskept`):** decision 11 asks for a cell for C only. The existing #2092 cell `KeptPairsInNestedInitializersAreAnalyzedInLinearTime` already fails without D's fix (`04-implementer.md`), and so pins it.
- **Mechanism A:** out of the run (decision 12). Its seven cells, the five removed above and the two controls, go to the follow-up.
- **Failure classes:** unchanged from `03-test-implementer.md`. The C swap changes only how a neighbour token is found, not which token is found. The full RH3002 suite, code-fix tests included, pins the values.

## thoenissen/Reihitsu#2092

### Tests
No change. The eight cost cells of `03-test-implementer.md` stay, and they pass on head.

### Scenarios (bug fix)
_N/A in this pass._

### Not covered, and why
As in `03-test-implementer.md`.

## thoenissen/Reihitsu#2093

### Tests
No change. The six new tests and three tag additions of `03-test-implementer.md` stay, and they pass on head. Decision 14's backward-scan merge must keep them green.

### Scenarios (bug fix)
_N/A_

### Not covered, and why
As in `03-test-implementer.md`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~FieldInitializerElements"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3002"
```

Result on head plus this change: `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3002"` ran 469 tests and all 469 passed. That is 474 − 5 A cells − 2 controls + 2 C cells. `scripts/format.sh` ran over the test file and changed nothing. No production code was touched.

## Follow-up candidates

- For the A follow-up recorded in `00-lead.md`, the removed cells live in b2a08cd, in the same test class. There are five failing cells (`stmts`, `members`, `types`, `args`, `pluspairs`) and two passing controls (one reported pair behind a long literal `<` chain, and behind many plain statements).
