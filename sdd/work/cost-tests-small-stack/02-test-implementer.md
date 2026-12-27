Role: test implementer
Commit: 13e1b590377aa9f82acac007c191a4ba26c9f0dd
Verdict: tests written

Both classes pass as a whole in one run at `ulimit -s 1536` and at the default stack (8192 KB). No test was added; the existing tests of the two classes are the cover. Input sizes and cost bounds are unchanged.

## What changed

- `tests/Reihitsu.Formatter.Test/Helpers/LargeStackThread.cs` (new): runs work on a thread with a 64 MB stack and rethrows its exception to the caller. `DeepSourceParser` uses it instead of its own thread block (decision 2).
- `LongExpressionCostTests`: `Measure` runs as a whole on that thread — preparation, work, and the reading of allocated bytes and times. Every test of the class that measures goes through it (decision 1).
- `RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests`:
  - The document's first parse runs on that thread.
  - `GetChangedTextAsync` reads the action's changed solution through an `UnsafeAccessor` on Roslyn's protected `CodeAction.GetChangedSolutionAsync`, no longer through `GetOperationsAsync`.
  - One fix is applied 20 times per sample to the large input (`FixRepetitions`), no longer once.
  - The summary of `FixBaseDepth` states what holds.

## A claim of 01-skeptic.md that does not hold

"Only the first parse needs the stack" is wrong for RH8205. With only that parse moved, the class still ended with `Stack overflow.` at 1536 KB. The trace: `GetOperationsAsync` runs `CodeAction.CleanupSyntaxAsync`, which parses the changed document again (`DocumentState.IncrementallyParseTreeAsync`) on a thread pool thread (`Parallel.ForEachAsync`). A test cannot choose that thread's stack.

Consequence: the test no longer measures Roslyn's cleanup, only the registration and the fix. One fix now takes about 0.1 ms on the nested large input, hence `FixRepetitions`.

Smaller nested inputs were measured as the alternative and rejected. Mutations of the RH8205 fix in a scratch worktree (removed), each adding work per visited element, nested case of one fix:

| Mutation | Old test, base depth 100 / 200 / 250 / 500 | New approach, base depth 500, 1 and 25 and 50 repetitions |
|---|---|---|
| look up each element from the root | passes / passes / passes / passes | fails / fails / fails |
| walk the ancestors of each element | passes / passes / passes / fails | fails / fails / fails |
| walk the descendants of each element | fails / fails / fails / fails | fails / stopped at 100 s, no result / not run |

`FixRepetitions` = 20 itself was not run against the mutations; it lies between the measured 1 and 25. Each run was made once.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests` (4) | FC-046 | `LinearCostVerifier`, `LargeStackThread` | pass at 1536 KB and at the default stack |
| `LongExpressionCostTests` (39) | FC-046; existing requirement tags unchanged | `LargeStackThread` | pass at 1536 KB and at the default stack |

## Done-when checks

On the committed code, no other build or test beside them:

| Check | Result |
|---|---|
| Both classes in one run, `ulimit -s 1536` | RH8205 4 of 4, `LongExpressionCostTests` 39 of 39 |
| RH8205 class, two more runs at `ulimit -s 1536` | 4 of 4 each |
| Both classes in one run, default stack (8192 KB) | 4 of 4, 39 of 39 |
| Summary of `FixBaseDepth` | rewritten |

Further checks:

- **Allocation bound still measures.** All 70 formatting measurements allocate at least 1.1 MB, at both stack sizes. The four tests that feed known costs to the assertions go through `Measure` too and pass.
- **A failure on the other thread reaches the test.** With the assertion inside the work inverted in the scratch worktree, `ArgumentListGrowsLinearly` failed as a normal test failure with the original stack trace, and the host kept running.
- **Release build:** 0 warnings, 0 errors. **Architecture tests:** 368 passed.
- **Users of `DeepSourceParser`:** `DocumentationElementNestingCostTests` 4 passed, `RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalysisCostTests` 2 passed.

## Not covered, and why

- In `LongExpressionCostTests`, the output checks in front of the measurement still format on the test thread, at the base size only (at most 125 calls or 250 operands). They passed at 1536 KB; `01-skeptic.md` saw 500 calls pass there 60 times and 1000 fail.
- The other cost classes that parse through `AnalysisCostVerifier` were not run again; the parse behind it is the same call on a thread of the same size.
- macOS and Windows were not run.
- No test for `LargeStackThread` itself: its result and its exception path are used or shown as above.

## Commands

```shell
(ulimit -s 1536; scripts/test.sh --project cost --filter "FullyQualifiedName~RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests|FullyQualifiedName~LongExpressionCostTests")
scripts/test.sh --project cost --filter "FullyQualifiedName~RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests|FullyQualifiedName~LongExpressionCostTests"
```

## Follow-up candidates

_None._ The four private `Parse` copies stay in the register (decision 3); `squad/deferred/analyzer-cost-test-setup-copies.md` still says that `DeepSourceParser` offers the thread, which holds.
