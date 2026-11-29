Role: auditor
Commit: b8ac9b0e05986b925b47b090d18a366030c28c65
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. My inputs were `00-lead.md` (decisions 1 to 15), the earlier audit 06, the handovers 07 to 10, the specs, and the repair diff.

## Scope

- Head: `b8ac9b0e05986b925b47b090d18a366030c28c65`, which is the checkout. Base: `origin/main` = `git ls-remote origin refs/heads/main` = `9be4ad2b9c65d558c1822536c309e10a1c84c310`, and it is an ancestor of head.
- Repair delta against `8421c9b` (audit 06), for repair round 1. Scope did not grow. `git diff 8421c9b..b8ac9b0` outside `sdd/work/` touches exactly the two files the handovers name: the RH3002 analyzer (`ParsesAsWrittenWithoutParentheses` and one `<param>` comment, +17/-6 per 08) and `RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.cs` (the helper, plus three tests). No spec, rule page, or resource changed.
- The tests (`ea14f26`) come before the production change (`ae7a638`). `git diff ae7a638..HEAD -- src tests` is empty, so the cleaner's Release build (09) and the implementer's focused runs (08) still hold (FC-032).
- Probes: `/tmp/claude-0/-home-user-Reihitsu/39540305-c286-59b6-8ef5-f98fa4af9354/scratchpad/repairprobe/probe.cs` is built against head's analyzer project. `.../scratchpad/repairbase/probe.cs` is the same probe built against the base tree from audit 06. Each runs the RH3002 analyzer through `CompilationWithAnalyzers` in Release, one case per process.

## thoenissen/Reihitsu#1603

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | `ParsesAsWrittenWithoutParentheses` now runs both `root.ReplaceNodes` and `RewriteParseUtilities.ParsesAsWritten` inside `try` and returns `true` on `InsufficientExecutionStackException`. The guards' decision stands, as decision 13 chose. The tree callback cannot see that exception any more, and `OperationCanceledException` is not caught. All three failing members that #1 listed are now tests asserting `["RH3002"]`: the deep end of a binary chain at 20000 and at 100000 terms, and the last branch of a 20000-branch `else if` chain. They failed with `AD0001` before `ae7a638` (07) and pass after it (08: 284 RH3002 tests green). The refusal keys on the cause, the stack guard's exception, and not on any shape. I checked one more shape that #1 had not named, a fluent chain with the pair at its deep end (`this.N((a)).N(1)…`, 20000 links). Head gives `RH3002=1`. Base dies with an unhandled `InsufficientExecutionStackException` in the same probe, so head is not worse there. |
| 2 | closed | `AssertAnalyzedWithinBoundAsync` now returns the ID of every diagnostic. It asserts `Assert.AreSequenceEqual(Enumerable.Repeat("RH3002", expectedCount), ids)`. An `AD0001`, or any other diagnostic, fails it, and the IDs show in the message. This is how 07 saw the three new tests fail. |
| 3 | closed | The `<param name="decisions">` of `GetTokensWithoutParentheses` now says these are the guards' decisions, that the parse check can still overrule one, and that a pair it overrules is neither reported nor removed. That matches `OnSyntaxTree`. |

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — the repair raises no new finding._

### Visible output (check 10)
| Test (`AS` = `…AmbiguousShapeTests`) | Expected value | Covered by |
|---|---|---|
| `AS.ParenthesesAtDeepEndOfBinaryChainAreReported`, `…LongerBinaryChain…`, `AS.ParenthesesInLastBranchOfDeepElseIfChainAreReported` | exactly one RH3002, and no other diagnostic | RH3002-001 (unchanged). It is also `main`'s output for these members (audit 06 base probe: `RH3002=1`), and decision 13 keeps it. Each source holds exactly one `ParenthesizedExpressionSyntax`: the `if` conditions and the argument list are not one. So the ID-only assertion pins the location too. |
| `AS.ParenthesesInMemberWithDeepBinaryChainAreReported` and the three depth-40 users of the helper | unchanged counts, now checked by ID | unchanged requirements (audit 06) |

No rule page changed.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Refuse the parse check when the stack runs out (`catch (InsufficientExecutionStackException)` → `true`) | the whole veto: the lazy `removedExpressions` (evaluated inside `ReplaceNodes`), building the rewritten root, and `ParsesAsWritten` (the incremental re-parse and the iterative comparison) | the guards' decision (`ShouldReport`), which already holds on these shapes. Base reports them, and no guard path recurses per level of the chain | When the veto is refused, the result is exactly the guards' decision, which is `main`'s output. A nested pair reported through the refusal also goes into `reportedExpressions`. Any enclosing pair's veto then rebuilds down to the same depth, trips again, and gets the same answer. This is consistent with Fix All's model. | holds |
| The code fix on a pair reported through the refusal | `ApplyCodeFixAsync`/`ApplyFixAllAsync` call `ReplaceNode(s)` down to the same depth | — | The fix throws the stack-guard exception there, as on base. This is pre-existing, and decision 15 drops it. The repair does not change it. | unchanged |
| A vetoed class beyond the threshold (`for (await (t); ; )` in an async lambda at the deep end of a 20000-term chain) | as above | RH3002-004 / SHARED-DIAG-011 (the veto's purpose) | Head reports it (`RH3002=1`), the same as base (`RH3002=1`). The same shape near the root is vetoed on head (no diagnostic) and reported on base. This is the documented limit of decision 13: base output for a rare input class. | accepted by decision 13 |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Refusing on stack exhaustion | `rg -n "InsufficientExecutionStackException\|EnsureSufficientExecutionStack" src tests`: the only `catch` is in `RH3002…Analyzer.ParsesAsWrittenWithoutParentheses`. `Reihitsu.Core.FluentChain`, `ControlFlowBraceTransform.GetTokenBehindIfStatement`, and `LayoutComputer` throw the exception to their callers and decide nothing about RH3002 | one owner |
| Rewrite parses as written, replacement text, fixable pair | unchanged since audit 06 (byte-identical outside `ParsesAsWrittenWithoutParentheses`) | one owner each |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `AssertAnalyzedWithinBoundAsync` | exactly `expectedCount` RH3002 diagnostics, no other ID, within the bound | an `AD0001`, a missing or extra RH3002, a host crash, or a timeout | — | adequate. Every element has the same ID, so comparing the sequences is order-independent |
| `AS.ParenthesesAtDeepEndOfBinaryChainAreReported` (20000), `…LongerBinaryChain…` (100000) | the deep-end pair is reported without an analyzer exception | `AD0001` (seen before `ae7a638`), or no diagnostic (what you get if the refusal returned `false` and withheld it) | bound helper (by ID) | adequate. It pins decision 13's choice and also the crash |
| `AS.ParenthesesInLastBranchOfDeepElseIfChainAreReported` | the same, for the `else if` spine | as above | bound helper (by ID) | adequate |

The threshold depends on the stack of the thread. On a host whose stack holds more than 100000 levels, the tests pass without reaching the `catch`. They still assert the right output, so they would not mask a defect. CI's thread-pool stacks are smaller than this sandbox's, so there the `catch` is reached earlier.

### Failure classes dismissed
- FC-001, FC-002: the refusal's span is the whole veto (see *Guard scope*). It has no qualifier that it could drop.
- FC-003: both sides of the depth boundary are covered. The shallow side is covered by the pair-after-chain test and the depth-40 tests, and the deep side by the three new tests.
- FC-004–FC-006, FC-019–FC-026: the repair writes no text. `CreateReplacement` and the fix are unchanged.
- FC-007–FC-009, FC-018, FC-030: no code-fix change.
- FC-010–FC-014, FC-028, FC-029: no formatter change.
- FC-015: see *Policy ownership*.
- FC-016: the refusal keys on the exception and not on a shape. The fluent chain, a shape #1 did not list, holds by probe. The conditional chain (`c ? 1 : c ? 1 : … (a)`, 20000) gives no RH3002 on head and on base alike, so the output is the same.
- FC-017: see *Assertion adequacy*.
- FC-027: one shape per spine axis (left-recursive binary chain, `else if` statement spine), plus the fluent chain probe.
- FC-031: see #3 closed. The summary and `<returns>` of `ParsesAsWrittenWithoutParentheses` describe the refusal. On the test summaries, see *Hints*.
- FC-032: no code changed after `ae7a638`.
- FC-033, FC-034: the reported shapes themselves are tested, LF only. Line endings change only trivia, not the depth of the tree (07).
- FC-035: the tests (`ea14f26`) predate the fix (`ae7a638`), and the expected value is base output.
- FC-036, FC-037: no rename, and no claim that a change is text-only.
- FC-038–FC-043: no unsupported shape.
- FC-044: the refusal reads the runtime's result (the stack guard), so it does not model the threshold.
- Check 11: the `catch` serves only a rare input class, but it is that class's refusal itself (the cheapest form). The other option, withholding the diagnostic, would need the same `catch`.

### Architecture findings
_None._

### Hints
- Cost of the veto on many reported pairs in one huge member (round 0, outside this repair's delta). Take one statement `var s = F((a)) + F((a)) + …` with 5000 terms: head takes 87.6 s, base 1.7 s, and both give `RH3002=5000`. At 20000 terms, head did not finish within 10 minutes. The cost is (reported pairs in the member) × (size of the member). That matches the cost model the skeptic measured and decision 6 accepted ("the cost grows with the size of the compared member"; about 1–2 ms per diagnostic on ordinary files). The input is machine-generated in shape, a rare input class, and the repair's `catch` adds only the exception unwinding for the pairs beyond the threshold. Not a finding. The lead may want the figure in the PR's Review notes next to decision 6's measurement.
- The summaries of the three new tests say "deeper than a thread's stack holds frames, so deciding the pair does not need one frame per level between the root and the pair". With the repair, deciding the pair still tries the per-level rebuild, and then lets the guards' decision stand when the stack runs out. It does not avoid the frames. Read as a statement about the outcome, the summary is true, so this is wording only and no finding.
- The fluent chain at 20000 links, with the pair at its deep end, crashes the base probe process with an unhandled `InsufficientExecutionStackException`. Head reports `RH3002=1` in 0.6 s. This is an improvement and needs no action.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#877

Item 2's tree callback was where one throw dropped every RH3002 diagnostic of the file (audit 06). The refusal under #1603 means the callback can no longer throw the stack-guard exception, so that effect is closed with #1. Item 3's helper is finding 2, which is closed above. I found nothing else in the repair for this issue.

### Follow-up candidates
_None._

## Whole run

- `scripts/lane-check.sh bug-fix`: `LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix`.
- The added lines of the repair carry no `TODO` and no tracker number.
- Probe results (head vs base, analyzer only, Release):

| Input | Head | Base |
|---|---|---|
| pair at the deep end of a fluent chain, 20000 links | RH3002=1, 0.6 s | unhandled `InsufficientExecutionStackException` |
| `(a)` as the last operand of a 20000-deep conditional chain | no diagnostic | no diagnostic |
| `for (await (t); ; )` in an async lambda at the deep end of a 20000-term chain | RH3002=1 | RH3002=1 |
| the same lambda as a statement of its own (shallow) | no diagnostic (vetoed) | RH3002=1 |
| `F((a)) + …`, 5000 terms, every term with a pair | RH3002=5000, 87.6 s | RH3002=5000, 1.7 s |
| the same, 20000 terms | did not finish in 10 min | not run |

- I did not run the full suite. I trust the cleaner's build (09) and the focused runs of 07 and 08.
