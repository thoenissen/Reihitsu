Role: auditor
Commit: cc0b07e8a39ef76e73af7cd175f34da8d6b3590b
Verdict: findings

## Scope

Head cc0b07e, base `origin/main` d50842a (confirmed with `git ls-remote`, merged: it is the merge base). Repair delta against e04d4f0, after repair round 3. The branch gained 3d4ec8e and 89ab365 during the audit, which change files under `sdd/work/` only. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The scope did not grow: RH5309-006 and RH5309-008 changed as decisions 13 and 15 ask.

Executed in a worktree outside the repository, now deleted:

- `scripts/apply-fix.sh RH5309` on 2736 generated files, LF and CRLF: 57 tested expressions, in 34 surroundings (argument, tuple, `for` header, interpolation of each kind, lambda, conditional, `when`, query, initializer, and others), with a combinator that ends its line, one in a wrong column, and one behind a brace. 3478 fixed, 1992 no-fix-offered, 2 no-diagnostic; no run failed to converge, and none gave an invalid result or line-ending drift.
- The same files through `scripts/format.sh`, and the place of the `is` in its output compared with the offer: in all 948 files in which the formatter moves the `is`, no fix is offered. 48 further files get no fix although the formatter leaves the `is` on its line: 36 hold a comment on the changed line (SHARED-FIX-017), 12 are finding 4.
- The same 12 files, and three fixtures with a tab or a comment, on the code of e04d4f0.
- A changed analyzer and a temporary test for finding 5.

Earlier findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | No member of the enumeration converges wrongly any more; every *Fail* member is withheld, every *Hold* member is offered and fixed in one application |
| 2 | closed | The analyzer is linear along the axis, also on trees no run has read (temporary test at 300 and 2400 and at 600 and 4800 chains, green). Its test is finding 5 |
| 3 | closed | Example in RH5309-006, pair and decision in the change doc, tests for both delimiters on the line of the `is` and on their own line |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | medium | `RH5309…CodeFixProvider.KeepsColumnOfIs`; RH5309-008 | FC-028, FC-002 | #1 | PR-introduced | Inside an interpolated string, the fix is withheld behind a tested expression with a query, although the formatter leaves the query on its line there (FMT-BREAK-106), so the `is` keeps its column and RH5309-008 says the fix is not withheld. See below | Keep the refusal and state it: RH5309-008 and the change doc say that the layout is that of the `is` expression taken by itself, without the code around it, so the fix is also withheld for such a query in an interpolated string. One test row. No exception in the guard: the class is rare |
| 5 | medium | `RH5309…AnalysisCostTests.ChainsNextToMultiLinePatternsInOneConditionInATupleAreCheckedInLinearTime` | FC-017, FC-046 | – | PR-introduced | The test replays the recorded calls on one and the same tree, so the analyzer's weak table already holds every answer when the time is measured. It stays green for an analyzer that is quadratic in every real analysis. See below | Measure this scenario with `AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync`, which gives every run a new tree for exactly this reason, at a base size of 600 or more |
| 6 | low | RH5309-008, *Why*; change doc, *The fix is withheld when the `is` would not keep its column* | – | – | PR-introduced | Both say that the combinators "would be reported again" ("the result would still be reported"). In a tuple and a `for` header that does not hold: the fix writes the chain on one line and converges, as `21-spec-author.md` states. So neither text gives the reason for the sentence "This holds in a joined chain as well" (decision 17) | One clause in both: a joined chain is withheld too, so that one condition decides without an exception |

### Finding 4 — counterexample and members

```csharp
var a = $"{(from v in new[] { 1, 2 } select v).Count() is 1 or
    2}";
```

`scripts/format.sh` writes:

```csharp
var a = $"{(from v in new[] { 1, 2 } select v).Count() is 1
                                                       or 2}";
```

The diagnostic is reported and no fix is offered. The code of e04d4f0 offers the fix for it and for the 11 other members, and it converges in one application under LF and CRLF. The guard calls `FormatNode`, which detaches the `is` expression and captures no fact about the construct around it; the fix formats it with `RootConstructs.InterpolatedString`, which keeps the clauses of a query where they are.

- Axis: the fact the detached node lacks (`CaptureRootConstruct`, for an `is` expression). Fails: interpolated string. Holds: `for` header, tuple, and list element (they only remove authored line breaks, and the tested expression has none), index and size (they only stop a break by width, and no maximum length applies).
- Axis: the kind of the interpolated string. Fail alike: regular, verbatim, raw.
- Axis: the tested expression. Fail: a query in a call chain and a query inside a lambda. Hold: every other one that the formatter spreads (`switch`, initializers, block lambdas, nested conditionals), which it spreads in an interpolation too.
- Axis: the misplacement. Fail alike: at the end of the line, in a wrong column, behind a brace.
- The other direction, a fix offered although the formatter moves the `is` in its surroundings, has no member: no fact adds a line break.

No user code is damaged, and a diagnostic without a fix is a supported end state. The finding is that the spec and the guard disagree, so I rate it as a divergence and not as high.

### Finding 5 — measurement

Changed analyzer: `IsInJoinedConstruct` stores the answer of the chain only, not of every node it has passed, so each chain of a new tree walks to the tuple again. That is the quadratic cost of finding 2.

- The run's test on this analyzer: passed, 1 of 1.
- `AssertNodeAnalysisGrowsLinearlyAsync` on the same source and analyzer, 600 and 4800 chains: failed, ratio 30.2 (wall clock) and 47.2 (processor time), bound 20. At 300 and 2400 chains it passes, because the driver's own cost covers it.
- The same temporary test on the analyzer of cc0b07e: passed at both sizes.

`23-implementer.md` states the limit and measured the first search with a test it deleted, so nothing in the tree guards it. `WrappedChainsInOneConditionAreCheckedInLinearTime` is not affected: with a line break next to a combinator the search does not run.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The `is` keeps its column (`KeepsColumnOfIs`) | the `is` expression as written, and its layout as a detached node | the layout of the same node in `FormatContext`, with the facts about its surroundings | same but for a query in an interpolated string | finding 4 |
| The formatter refuses the chain (`FindUnsupportedSyntax`), now asked first | chain and context | the pair the fix passes | equal; asked before the layout, so a refused node is not read as laid out | ok |
| The joined-construct fact is asked only with no line break next to a combinator and a multi-line pattern next to one | the chain | the former eager question | the answer decides nothing in the other cases | ok |
| One step of the search (`DecideFromParent`) | the node and its parent | the loop of e04d4f0 | same conditions in the same order, root, statement, and member included | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Joined construct | `JoinedConstructScopeUtilities`; the analyzer's private `IsInJoinedConstruct` keeps its answers and states no condition | ok |
| Which expressions the formatter spreads | the formatter; the guard reads its output and lists no shape | ok |
| Answers kept per node | the weak table of the analyzer; a fact depends on the ancestors only, which never change, and two threads compute the same value | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `…WithheldFixTests`, spec example, 24 rows, joined rows | the diagnostic is reported and gets no action | an action | `VerifyNoCodeFixIsOffered` | ok |
| `…WithheldFixTests.FixAllLeavesAChainWhoseFixIsWithheld` | Fix All changes the chains around a withheld one only | a changed or unreported middle chain | `Verify` with markup in the fixed state | ok |
| `…WithheldFixTests.TestedExpressionTheFormatterLeavesOnItsLineDoesNotWithholdTheFix` | the other side of the boundary, exact output | no action, other text, a second iteration | `VerifyFixAllInOneIterationWithEndOfLine` | ok; no row stands in an interpolated string (finding 4) |
| `…CodeFixTests`, the three spec examples and `FixKeepsAnOpeningDelimiterOnItsOwnLine` | exact output in one application | other text | `VerifyFixAllInOneIterationWithEndOfLine` | ok |
| `…AnalysisCostTests.WrappedChainsInOneCondition…` | linear in the number of wrapped chains | ratio over 20 | `LinearCostVerifier` | ok |
| `…AnalysisCostTests.ChainsNextToMultiLinePatternsInOneConditionInATuple…` | the search for the joined construct is linear in the number of chains | ratio over 20 | `LinearCostVerifier` on calls that read a filled table | finding 5 |

Visible output: the expected values of decision 15 follow from unchanged requirements and are recorded in the change doc; the withheld fixes are decided as decisions 13 and 17. No expected value is undecided.

## Failure classes dismissed

- FC-001, FC-003, FC-016, FC-027: the sweep covers both sides of the boundary for every member and surrounding; finding 4 is the one divergence.
- FC-004, FC-005, FC-006, FC-019 to FC-022, FC-026, FC-030: the repair changes when the fix is offered, not what it writes.
- FC-007, FC-008, FC-009, FC-043: no run of the sweep failed to converge or changed nothing; Fix All leaves the withheld chain.
- FC-010 to FC-014, FC-032, FC-041: no formatter behavior changes; the Core search gives the same answers.
- FC-015, FC-044: the guard reads a computed result and models none.
- FC-018, FC-023, FC-024, FC-025, FC-029, FC-036, FC-045: no name, member, key/value pair, or type is read or changed.
- FC-031: the changed summaries and comments describe the new code; no `TODO`, commented-out code, or tracker number.
- FC-033, FC-034, FC-035: the withheld rows were red before the repair; the expected texts come from RH5309-002.
- FC-037: not claimed. FC-038, FC-039, FC-040, FC-042: no shape is declared, and no guard serves one only.
- FC-046 in the code fix: one more formatting of the `is` expression per diagnostic, in proportion to what the precheck walked before.

Scope: no edit outside the run. Special cases: the repair adds a refusal and no machinery.

## Architecture findings

Finding 4 repeats the class of finding 1: whether the `is` keeps its column is decided twice, by the guard (a detached layout) and by the fix (the layout with the facts of the document), and the two can differ where a fact matters. Since the repair, they differ on the safe side only, and for one rare member. Refusing it, stated by its cause as above, is enough and changes no code; reading the layout of the document instead would need a new formatter entry point for a rare class.

## Hints

- The spec checker's finding 1 (`25-spec-checker.md`: a positional pattern starts with an opening parenthesis too, but its `)` stands under its `(`) agrees with what the earlier audit saw for positional patterns. It is not counted here again.

## Follow-up candidates

_None._
