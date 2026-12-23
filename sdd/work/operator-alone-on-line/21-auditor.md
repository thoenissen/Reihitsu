Role: auditor
Commit: e0f2d92515d70f6440b05e381cc8c28871d30558
Verdict: pass, text cleanup

No prompt or handover text was used as an intended fix or a hoped-for verdict; handover 18 names that its repair coincides with a form handover 16 suggested, and the repair was judged on its own.

## Scope

Repair delta against `6be0283bd065e3b47c55864dd783c03ebd5e18e5`: `6f98f40` (tests) and `4f8c62e` (production). Head `e0f2d92515d70f6440b05e381cc8c28871d30558`, base `origin/main` `6ff114358ee6886998a980a7f893d32d713e874c`; `git ls-remote` agrees for both the base and the branch, and the base is the merge base. Clean checkout.

The merge `b18dde1` leaves the run's part as audited: outside `sdd/work/`, `git diff dedcf31 6be0283` and `git diff 6ff1143 e0f2d92` differ only by the hunks of the two repair commits. The merge changes no file under `src/Reihitsu.Formatter`, `src/Reihitsu.Core`, or `src/Reihitsu.Analyzer/Core`. `scripts/lane-check.sh behavior-change`: confirmed. The scope did not grow: no spec, change doc, or rule page changed.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | `GetMisalignment` reads the line of `branch.SpanStart`; no walk to the end of a branch is left. Measurement below |

Time of `FindFirstMisalignment` of the Release assembly at the head, correct layout, nothing reported, best of 400 runs:

| Nesting | 200 | 400 | 800 | 1,600 |
|---|---|---|---|---|
| in the false branch (the input of finding 1) | 0.076 ms | 0.152 ms | 0.339 ms | 0.708 ms |
| in the true branch | 0.107 ms | 0.216 ms | 0.422 ms | 0.885 ms |
| alternating true and false | 0.096 ms | 0.195 ms | 0.400 ms | 0.903 ms |
| in the false branch, each condition a member chain of 21 links | 0.101 ms | 0.213 ms | 0.373 ms | 0.822 ms |

Finding 1 measured 28 times the cost for eight times the depth; it is now 9.3 times. By tracing, the remaining members hold: the first token of a branch lies in its own condition, so no two levels walk the same tokens; `WhenTrue.GetLastToken()` and `IsSingleLine` are as on `main`; a lambda body or an assignment whose value is a conditional is an outermost conditional of its own, whose growth comes from `IsSingleLine` and is as on `main`.

The report is unchanged: old and new expression give the same position on seven constructed inputs with branches present, missing, behind a comment, and behind an `#if` (14 branches, 7 of them missing).

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | low | `tests/Reihitsu.Analyzer.Test/Formatting/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalysisCostTests.cs`, summary of `RecordAsync` | FC-031 | – | PR-introduced | The summary says the method asserts that nothing is reported, "such as the AD0001 that reports an analyzer exception". `GetAnalyzerSemanticDiagnosticsAsync` never returns that diagnostic. Observed with an analyzer that always throws on a conditional: it returns nothing, while `GetAnalyzerDiagnosticsAsync` returns AD0001 | Remove the clause, or say what does catch an exception: the replay makes the same calls without the driver, so it throws in the test |

Why finding 2 is text only: it is one clause of a documentation comment in a test class. The guarantee holds without it. `SyntaxNodeActionRecorder` records a call before it makes it, and `Replay` calls the action directly, so an exception of the rule fails the test. No compiled behavior, diagnostic, or rule metadata is involved.

Members of finding 2's class in the diff: the only one. The other new comments hold, including the claim that every other kind of action is refused: the abstract registrations throw in the new class, and the virtual ones it does not override (symbol start, operation, operation block, additional file) throw in the base class.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5308: the branch is not on the operator's line | start line of the operator against the line of the branch's `SpanStart` | as in handover 16: a line break in the operator's trailing trivia (`TernaryLineBreakRewriter`) | Same position as before the repair, so the agreement is unchanged | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A `?` or `:` has its branch on its line | unchanged from handover 16: `RH5308…Analyzer.GetMisalignment` for the report, `TernaryLineBreakRewriter` for the layout | one per surface, ok |
| Line of a position | `GetLineSpan(new TextSpan(<position>, 0))` also in `CommentPositionUtilities.GetStartPosition` (a comment) and the private `SyntaxTokenPositionUtilities.GetLineOfPosition` | one API call, no policy that can drift, ok |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ConditionalsNestedInTheFalseBranchAreCheckedInLinearTime` | the check grows in proportion to the depth | ratio above 20; 59 or more on the code before the repair, 1.9 to 9.5 after it | `LinearCostVerifier.AssertGrowsLinearlyAsync` over the replayed calls, after asserting no report and one call per conditional | adequate |
| `ConditionalsNestedInTheTrueBranchAreCheckedInLinearTime`, `ConditionalsNestedInParenthesesAreCheckedInLinearTime` | the same for the sibling members | the same | the same | adequate; green before and after, as handover 17 says |
| `CostTestCategoryTests` | the listed cost classes equal the serial tests | the new class missing from the list | unchanged | adequate |

The `extern` method, the parser's stack, and the replay change nothing about what the rule reads: it reads the syntax tree only. The parse and the driver are outside the measured time. No visible expected value changed since handover 16.

## Failure classes dismissed

- FC-046: matrix *Cost on the analyzer path*, all members above. The recursion depth is unchanged.
- FC-001, FC-002, FC-003, FC-013, FC-015, FC-016: the position read is the same as before; tables above.
- FC-004 to FC-009, FC-018 to FC-030, FC-036, FC-045: the repair touches no fix, rewrite, trivia, or binding.
- FC-010 to FC-012, FC-014, FC-038 to FC-043: no formatter file differs from the first audit, the merge included.
- FC-017: table above.
- FC-031: the summary and the new inline comment of `GetMisalignment` describe the code; the one miss is finding 2.
- FC-032: the cleaner built and ran the focused tests on `deed8a8`, after the merge and the repair; only Markdown changed since.
- FC-033, FC-034: the input of finding 1 is measured literally above; the test uses the same nesting with a longer end.
- FC-035: the bound of 20 is the one of `AnalysisCostVerifier`, not derived from the repaired code.
- FC-037: no comment-only claim is made.
- FC-044: the check reads the position from the tree.

Checks 5, 7, 9, and 11: no copy of a policy, no edit outside the scope, no special case added.

## Architecture findings

_None._

## Hints

- Pre-existing, no part of the run: four cost test classes state that AD0001 is among the diagnostics they check, but read `GetAnalyzerSyntaxDiagnosticsAsync`, which leaves it out as well (observed with an analyzer that throws in a syntax tree action): `SpacingAnalysisCostTests`, and those of RH3002, RH5022, and RH5104. Each asserts the exact list or count of diagnostics, so an exception that loses an expected one still fails; one behind the last expected report, or on an input with none, would pass unnoticed.
- The hint of handover 16 about `Left.Span` in RH5302 stands unchanged.

## Follow-up candidates

- Cleanup for the deferred register, no defect: the new RH5308 cost test repeats the block that parses on a thread with a large stack. The block is textually equal in the cost tests of RH3002 and RH5022 and nearly equal in RH5104. The entry `squad/deferred/analyzer-cost-test-setup-copies.md` covers the same files for two other members and could take this in. Damages no user code; test code only, no corpus hit.

## How the measurement was made

A console program in a temporary directory, since removed, loaded the Release assembly the cleaner built and called `FindFirstMisalignment` by reflection. No repository test was rerun; no finding turned on one.
