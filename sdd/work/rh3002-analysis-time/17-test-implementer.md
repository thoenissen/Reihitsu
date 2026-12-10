Role: test implementer
Commit: 1268566f (repair round 2, worklist row 19, finding 5; the test change is in the commit that adds this handover)
Verdict: #2077: tests written (the addition-chain cost cell is reshaped: head passes with a wide margin, `origin/main` fails clearly); #2092: unchanged; #2093: unchanged

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the lead's worklist (finding 5) and the limits of decision 18 (no cells for the `IsTypeShaped` rescan class), which I followed.

## thoenissen/Reihitsu#2077

### Why the old cell sat near the bound
I measured `pluskept` (`var s = a + (a * 2) + … ;`) with a probe outside the repository, which loads the built analyzer of head or `origin/main` and uses the test's own sampling. On head, the ratio for 8× growth is about 6.3–7 for base sizes up to 3000, then rises with size: 10–14 at 8000 → 64000. The control shapes show where this comes from:
- The same 64 000 operands without pairs stay linear (5.6–7.6).
- 640 statements of 100 pairs each, at constant depth, rise just like the chain (8.5–15).
- With tiered compilation off, the 8000 cell settles at 10–11.

So head's extra growth is a size effect of analyzing 64 000 kept pairs, plausibly the working set no longer fitting the cache, with tiering/PGO noise on top. It does not depend on depth and is not quadratic. I did not trace it further.

On `main`, D's per-pair ancestor walk in this shape costs only a type check per binary ancestor. The quadratic term therefore dominates only at large sizes: the ratio is 25–27 at 2000, 34–45 at 3000–4000, and 66–72 at 8000. No base size gives both a clear head margin and a clear `main` margin for this shape.

### Reshape
The chains are now nested in kept pairs, so each level adds parenthesized ancestors as well as binary ones. On `main`, each parenthesized ancestor costs a follower check in the walk, so the quadratic term dominates at small sizes, where head is still linear:

`var s = ` N × `(`, then `a`, then N × ` * 2 + (a * 2) + (a * 2) + (a * 2) + (a * 2))`, then ` * 2;` (`int a`, 0 diagnostics on head and on `main`, base 400 → 3200).
- Every level is one addition chain with four kept operand pairs `(a * 2)`. Its first operand, `(…) * 2`, holds the previous level, so the pair around each chain is kept by precedence, and the trailing ` * 2` keeps the outermost one.
- Each operand pair still sits at a depth of binary expressions that grows with the input, as in the skeptic's `pluskept`, and parenthesized expressions are now among those ancestors too.
- The follower of each nesting pair is `*`. That takes the `default: return false` branch of `IsFollowedByCastOperand`, so the cell does not reach `IsTypeShaped` (decision 18).

The test is renamed from `KeptOperandPairsAlongOneAdditionChainAreAnalyzedInLinearTime` to `KeptOperandPairsAlongAdditionChainsNestedInKeptPairsAreAnalyzedInLinearTime`, and its summary now describes the new shape. The shared helper, bound, growth factor, and round counts are unchanged.

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `KeptOperandPairsAlongAdditionChainsNestedInKeptPairsAreAnalyzedInLinearTime` (replaces `KeptOperandPairsAlongOneAdditionChainAreAnalyzedInLinearTime`) | FC-046 (expression nesting depth, D), FC-017 | ratio cost helper (8×, `min(processor, wall) <= 20`, LF and CRLF, exact count 0) | pass on head; fail on `origin/main` on the ratio |

### Measurements (analyzer test host, `scripts/test.sh`, this sandbox, 4 cores)
To print the ratios, I ran the assertion behind a temporary environment switch. Ratios are processor / wall clock, and the test passes on the lower of the two.
- **Head, new cell, 14 runs × 2 endings:**
  - lower ratio 6.1 to 12.9, typically 7 to 9;
  - highest single value 15.2 (processor, wall 12.9);
  - one batch of 8 runs had a build of the `main` worktree running alongside.
- **Head, same session, old cell as a temporary test, 6 runs × 2 endings:** lower ratio 7.8 to 13.4, processor up to 24.6. The auditor saw up to 17.8 for the old cell.
- **`origin/main` (worktree with this test file), new cell:**
  - 3 runs × 2 endings with the switch: 57.6 to 58.6, both measures;
  - 1 run with the assertion active: fails after all seven rounds with 54.6 / 56.1 under LF.
  - Margin: about 2.9× above the bound. For the old cell at 8000 it was 3.3×, but its head margin was only 1.1×.
- **Head, whole cost class with the assertion active:** 17 / 17 passed in 3 of 3 runs.

The numbers above come from up to three rounds per ending. With the assertion active, a ratio above 20 after three rounds triggers up to seven, and only the minimum is kept, so head's pass rate is higher than the worst three-round value suggests.

### Correction of a coverage claim (auditor note on finding 4)
10-test-implementer.md says the `.b` cell (`KeptPairsNestedInEachOtherAndFollowedByAMemberAccessAreAnalyzedInLinearTime`) covers "the non-`[` side of `IsFollowedByCastOperand`". That is wrong:
- `.` takes the `default: return false` branch.
- The `(`, `!`, and `with` branch, which returns true and reaches `IsTypeShaped`, has no cost cell. Per decision 18, that whole class is a follow-up and outside this run's cost target.
- The `.b` cell covers only the default branch: no per-pair ancestor walk for a follower that is not a cast operand.
- The `[0]` cell covers the `[` branch with identifier-led content only.

The test file itself made no such claim. The class summary and the summaries of the `.b` and `[0]` tests name only the follower and nesting depth, so no source wording needed changing. The new cell's summary claims no branch.

### Not covered, and why
- Cells for the `IsTypeShaped` rescan class, meaning left-nested pairs followed by `(`, `!`, `with`, or by `[` with `(`-led or `>`-last content. Decision 18 makes them a follow-up. A cell would fail on head by design.
- Head's size effect above about 3000 pairs per 8× step (see *Why the old cell sat near the bound*). It is linear in depth and not quadratic, and no FC-046 cell depends on it now.
- Failure classes otherwise: unchanged from 03-, 05-, and 10-. The repair changes one cost input and no diagnostic.

## thoenissen/Reihitsu#2092

### Tests
No change.

### Scenarios (bug fix)
_N/A_

### Not covered, and why
As in 03- and 12-.

## thoenissen/Reihitsu#2093

### Tests
No change.

### Scenarios (bug fix)
_N/A_

### Not covered, and why
As in 03-.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~KeptOperandPairsAlongAdditionChainsNestedInKeptPairs"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~AnalysisCostTests"
```

`scripts/format.sh` changed nothing. No production code touched. The `origin/main` worktree (`/tmp/ti17-main`) and the probe are removed, `git stash` was not used, and the temporary switch and temporary tests are not in the commit.

## Follow-up candidates

_None new._ Head's size effect at tens of thousands of kept pairs is not quadratic, and I did not trace it. It is noted above for the auditor and is not a follow-up on its own.
