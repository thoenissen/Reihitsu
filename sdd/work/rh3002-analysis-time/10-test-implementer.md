Role: test implementer
Commit: c208497 (tests amended on top of it; see the commit that amends this handover)
Verdict: #2077: tests written (finding-1 cell red on head, two D cells green on head and red on `origin/main`); #2092: unchanged, green; #2093: unchanged, green

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the expectation that the finding-1 cell fails on the current head until the implementer repairs it; that is the auditor's measurement, not a value I used; this pass confirmed it by measurement (below).

## Restore blocker (resolved)

The first pass of this handover stopped at a NU1903 restore error on `System.Text.Json` 11.0.0. The lead reports the bump (thoenissen/Reihitsu#2196) merged into `main` and `main` merged into the branch (579914f). This amended pass ran on that head; the restore works.

## thoenissen/Reihitsu#2077

### Tests
All in `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.cs`, on the existing ratio helper (8x growth, `min(processor, wall-clock ratio) <= 20`, LF then CRLF, parse excluded, exact RH3002 count, no AD0001). No requirement tag: no requirement states time (as in 03-).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `KeptPairsNestedInEachOtherAndFollowedByAnElementAccessAreAnalyzedInLinearTime` (finding 1: `var s = ` N x `(` `a` N x ` + 1)[0]`, `dynamic a`, 200 -> 1600, 0 diagnostics) | FC-046 (expression nesting depth), finding 1 | ratio cost helper | **fail on head** (LF ratio 77.1-109.3 over three runs) until the implementer repairs the `[` case of `IsFollowedByCastOperand`; on `origin/main` it did not finish within 590 s (worse than quadratic, as the auditor read it) |
| `KeptPairsNestedInEachOtherAndFollowedByAMemberAccessAreAnalyzedInLinearTime` (same nesting with ` + 1).b`, 400 -> 3200, 0) | FC-046, FC-003 (the non-`[` side of `IsFollowedByCastOperand`), finding 2 (D along nesting depth) | ratio cost helper | pass on head (5.8-6.4); fail on `origin/main` (47.0 / 53.7 processor / wall clock) |
| `KeptOperandPairsAlongOneAdditionChainAreAnalyzedInLinearTime` (skeptic `pluskept`: `var s = a + ` N x `(a * 2)` joined by ` + `, 8000 -> 64000, 0) | FC-046, finding 2 (D along a left-nested chain) | ratio cost helper | pass on head (11.3-13.2 over four runs); fail on `origin/main` (66.2 / 72.2) |

**Sizing (FC-046).** Measured with the bound set to 0 in the working copy so every ratio prints (LF; the helper stops at the first failing ending), on head and on `origin/main` with this test file copied into a worktree; the bound is back at 20 in the commit.
- `pluskept`: 2000 -> 16000 gave 13.4 on head, too close to 20. 4000 -> 32000 gave 8.3-9.9 on head and 34.3 / 40.6 on main (regression only 1.7x above the bound). 8000 -> 64000 gives 11.3-13.2 on head and 66.2 / 72.2 on main: the regression exceeds the bound by 3.3x, head stays 1.5-1.8x below. Chosen: 8000. Head's ratio at that size is above 8 but stable over four runs; the extra growth is not D (the run removed D's walk) and stays far from quadratic.
- `.b`: 200 -> 1600 measured only 0.4 ms per base analysis on head, too small against noise; raised to 400 -> 3200 (parses in the test host): head 5.8-6.4, main 47.0 / 53.7.
- `[0]`: kept at 200 -> 1600; head fails clearly (77-109), so it discriminates the repair; 1600 parses in the test host.

### Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Nested kept pairs followed by `[0]` (finding 1) | LF (CRLF once LF passes) | analyzer | reproduced on head and on `origin/main` | head ratio 77-109, main > 590 s; expected <= 20 |
| Nested kept pairs followed by `.b` | LF, CRLF | analyzer | passes on head; reproduced on main | main 47.0, head 5.8-6.4 |
| `pluskept` | LF, CRLF | analyzer | passes on head; reproduced on main | main 66.2, head 11.3-13.2 |

### Not covered, and why
- Other followers of the nested pair (`(`, `!`, `with`): the auditor measured them flat on head, and they take the same non-`[` path of `IsFollowedByCastOperand` as `.b`; the `.b` cell is that side of the condition. A single pair followed by `[` does not grow with depth.
- Nested **reported** receivers `((a)[0])[0]…` (auditor hint): mechanism A, the parse check, which is a follow-up (decision 12); a test there would fail in A, not in D.
- Failure classes: unchanged from 03- and 05-; the change under repair keeps every diagnostic, which the count assertions and the RH3002 suite pin.

## thoenissen/Reihitsu#2092

### Tests
No change.

### Scenarios (bug fix)
_N/A_

### Not covered, and why
As in 03-.

## thoenissen/Reihitsu#2093

### Tests
No change.

### Scenarios (bug fix)
_N/A_

### Not covered, and why
As in 03-.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~NestedInEachOther|FullyQualifiedName~KeptOperandPairsAlongOneAdditionChain"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3002"
```

`scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3002"` on c208497 plus this change: 472 tests, 471 passed, 1 failed — `KeptPairsNestedInEachOtherAndFollowedByAnElementAccessAreAnalyzedInLinearTime` (LF ratio 109.3 / 83.0), the expected finding-1 failure. `scripts/format.sh` changed nothing. No production code touched.

## Follow-up candidates

_None._ (The `System.Text.Json` advisory is resolved by #2196.)
