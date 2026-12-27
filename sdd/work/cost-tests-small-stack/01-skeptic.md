Role: skeptic
Commit: 12c395ae0c306eca41c7c194767adcd5c1947a0e
Verdict: proceed

## Premise

Real, and low in severity: test code only, no shipped behavior.

- Both classes fail at `ulimit -s 1536` (`/tmp/lead/intake.log`, read, not repeated).
- `RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests`: `Stack overflow.` in Roslyn's `DocumentationCommentParser` (`ParseXmlElement` → `ParseXmlNode` → `ParseXmlNodes`, "Repeated 2826 times"), reached from `DocumentState.FullyParseTreeAsync`. The crash ends the host after 1 passed test, so in an unfiltered cost run the remaining tests of `Reihitsu.Analyzer.Test` are lost with it.
- `LongExpressionCostTests`: 8 of 39 fail, not 4. All 8 throw `InsufficientExecutionStackException` from Roslyn's stack check in `CSharpSyntaxRewriter.Visit`, called by the formatter's rewriters (`KeptPartSkippingRewriter`; `TokenRewriter` in the one-branch-per-line test). The issue left the origin open.
- CI does not see this: `CostTests.yml` runs on `ubuntu-latest` only. This sandbox has a stack limit of 8192 KB. macOS and Windows were not run here either. `CodeFixRegistrationProcess` already states 1.5 MB for a thread pool thread on Windows.
- `sdd/policy.md`, *Supported inputs*, does not dismiss the issue: it is about test hosts, not about an input of a component.

**The issue's sentence about other cost classes is settled.** `LongExpressionCostTests` is the only class of `Reihitsu.Formatter.Test` in the `Cost` category. Every other cost class of `Reihitsu.Analyzer.Test` passes at 1536 KB:

```shell
(ulimit -s 1536; scripts/test.sh --no-install --no-build --project cost --filter "FullyQualifiedName!~LongExpressionCostTests&FullyQualifiedName!~RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests")
```

Result: 120 passed, 0 failed, 5 m 12 s. The two named classes are the whole failing set.

## Mechanism and candidates

A cost test fails when it runs a Roslyn recursion — the documentation-comment parser, or a `CSharpSyntaxRewriter` — on the test thread, over an input whose nesting needs more stack than that thread has.

**The depth that fits is not a constant; it depends on how the JIT has compiled the code.** Observed with a throwaway console probe (outside the repository, deleted) against the built `Reihitsu.Formatter.dll`, formatting on a 1536 KB thread:

| Input | One format in a new process | Repeated in one process |
|---|---|---|
| 1000 chained `.M()` calls | ok | `InsufficientExecutionStackException` within 40 runs |
| 2000 `+` operands | ok | `InsufficientExecutionStackException` within 25 runs |
| 500 chained `.M()` calls | ok | ok, 60 runs |
| 800 conditionals in the false branch | ok | ok, 60 runs (the same depth failed in the test host) |

This fits the issue's 4 failures against the intake's 8. A single green run, or a run of only the 8 tests, therefore does not show that a test fits.

Probe results for RH8205, nested `<Para>` elements:

- Parsing on 1536 KB: 2000, 2500, and 2800 levels ok; 3200 and 4000 `Stack overflow.`
- Parsing 4000 levels on a 64 MB thread, then everything else of the test's path on a small thread (`GetSemanticModelAsync`, `DescendantNodes`, registering and applying one fix, reading the changed text): ok at 1536 KB and at 512 KB. Only the first parse needs the stack; the rule's fix does not recurse.
- `document.GetSyntaxRootAsync` was already complete when it returned to the thread that started it, so the workspace parses on the calling thread, and later calls did not parse again. The issue is right that `DeepSourceParser.Parse` does not fit as it stands; starting the document's own parse on a large-stack thread does.

## Breaking inputs

Class FC-046, its test half. No new test is needed: the existing tests of the two classes are the cover, run at `ulimit -s 1536`.

| Member | At 1536 KB |
|---|---|
| RH8205 one fix, nested (4000 levels), LF and CRLF | fails: parser overflow |
| RH8205 one fix, next to each other; Fix All, next to each other | not nested, not affected |
| RH8205 Fix All, nested (800 levels) | far below the parser's limit |
| Four conditional chains and the parenthesized chain (800 levels) | fail |
| Call chain (1000) and operator chain (2000) wrapped by width | fail |
| Nested `orderby` queries (200; the trace holds 173) | fail |
| The other nested inputs of `LongExpressionCostTests` (queries in other clauses, index lists, argument lists, and arrays at 100 to 200 levels; switch chain at 200) | passed in the intake run; margin unknown, and it shifts with the JIT state |

Two ways a change can pass for the wrong reason, which the implementing and checking roles must exclude:

1. **An allocation bound that measures nothing.** `LongExpressionCostTests.Measure` reads `GC.GetAllocatedBytesForCurrentThread()`. If only the formatting moves to another thread and `Measure` stays behind, both sizes read about 0 bytes, the ratio is about 0, and every allocation assertion passes. The tests that feed known work to the assertions do not notice, because they do not go through `PrepareFormatting`. `Measure` and the work must share one thread. Check: the `allocated … MB` lines are not near zero.
2. **A failure lost on the other thread.** An assertion failure on a new thread must reach the test thread (as `DeepSourceParser` does with `ExceptionDispatchInfo`), or it ends the host.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests` | must change: where the document is parsed, and the summary of `FixBaseDepth` |
| `LongExpressionCostTests` | must change: the thread the measured work runs on; the input sizes and bounds must stay |
| Test helper `DeepSourceParser` | may change (see *Internal choices*) |
| Analyzer, code fix, formatter, `Reihitsu.Core`, CLI | must stay |
| Rule pages, specs, `scripts/`, workflows | not involved |

## Refuse option

- **Do nothing.** Costs nothing, and CI stays green. A cost run on a platform with a 1.5 MB stack still loses the whole analyzer host. Not recommended: the change is a few test lines.
- **Smaller inputs.** The smallest diff. For RH8205, `FixBaseDepth` = 250 gives 2000 levels, which passed at 1536 KB against an overflow near 2826: a margin of about 1.4, for one platform's frame sizes. For `LongExpressionCostTests`, sizes would have to fall by half or more, and the margin shifts with the JIT state. The control tests state that their depth is chosen so a quadratic cost shows, so each reduced size would need new proof that it still catches the regression. Not recommended.
- **Catching the exception, or skipping at a small stack.** Hides the test, and the parser's overflow cannot be caught.

No production code changes, so there is no input class to refuse and no shape to declare unsupported.

## Output questions

_None._

## Internal choices

1. **How much of `LongExpressionCostTests` runs on a large stack: the 8 failing tests, or every test that formats.** Recommendation: every test that formats, at one place in the class. The failing set varies between runs, so a list of 8 names misses members.
2. **A private thread block in each class, or one shared helper.** The deferred register (`squad/deferred/analyzer-cost-test-setup-copies.md`) already records four private copies of the block next to `DeepSourceParser`. Recommendation: both classes use one shared helper in `tests/Reihitsu.Formatter.Test/Helpers`, which the analyzer tests already reference, and no fifth copy. Replacing the four old copies is optional; it is a cleanup the lead may take as an adjacent fix or leave in the register.

## Issue goals

- "Both classes pass under `ulimit -s 1536`": keep. Read it as the whole class in one run, because of the JIT effect, and add that the default stack still passes with unchanged sizes and bounds.
- "The summary of `FixBaseDepth` states what holds": keep. Today's sentence is false at 1536 KB.
- "4 of 39 tests fail": stale, 8 in the intake run. No visible output changes.
- "The other cost classes of `Reihitsu.Formatter.Test` were not checked": there is no other one; the analyzer's were checked above. Nothing to add to the scope.

## Architecture findings

_None._ The repeated thread block is a cleanup the deferred register already holds.

## Follow-up candidates

- **The formatter throws `InsufficientExecutionStackException` on a deeply nested expression, not only on a `+` chain, and at a smaller size on a 1.5 MB stack.** It is the mechanism of `squad/deferred/formatter-insufficient-stack-very-long-binary-chain.md`, which records the limit near 2,800 operands and says that the phase was not traced. New facts for that entry: call chains (1000), conditional chains (800), and nested `orderby` queries (200) fail too, inside Roslyn's `CSharpSyntaxRewriter.Visit` under the formatter's rewriters. No damage to user code: per that entry, the CLI reports the error and leaves the file unchanged. `no corpus hit`: the corpus was not searched for these shapes; the entry gives 17 operators as its longest binary chain. A further sighting for the register, not an issue. Once these tests run on a large stack, no test shows this limit any more.
