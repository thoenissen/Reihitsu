Role: auditor
Commit: 234aa2df35dd9c20f3dd67e26abd949b16f3a59a
Verdict: #2149: findings; #2146: pass

My prompt named the issues, the slug, the base SHA, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict.

State: the checkout is 234aa2d, the head of `claude/lucid-mayer-593msp`, and the tree is clean. `origin/main` is 962b685, as the prompt states, and it is an ancestor of the head (`git merge-base --is-ancestor`). Outside `sdd/work/`, the diff is the change doc, `line-breaks.md`, `requirement-ids.txt`, `LineBreakListRewriter.cs`, `LongExpressionCostTests.cs`, and the three new test files. That matches handovers 01–10, and the removed `CollectionExpressionAttributedLambdaTests.cs` is absent. `scripts/lane-check.sh behavior-change` reports `confirmed`.

How I checked: I built `main` (worktree at 962b685) and the head in Release. I ran both CLIs twice on each fixture under `/tmp/audfx/`, under LF and CRLF, and compared the first passes with `diff`. `scripts/compile-fixture.sh` compiled every fixture I cite, except where noted. `LongExpressionCostTests` on the head: 17 passed.

## thoenissen/Reihitsu#2149

### Scope

Head 234aa2d, base 962b685. This is a full audit, the run's first.

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `LineBreakListRewriter.SpansLinesAfterThisPass` (`countsLambdaAttributeLineBreaks: false`) and the separator annotation in `EnsureSeparatorsHaveEndOfLine`; `sdd/specs/formatter/line-breaks.md` FMT-BREAK-014; change doc `index-list-lambda-attribute-line-break.md` | FC-016, FC-027 | – | undecided output | See *Finding 1* below. In an index list, the code judges the element as if every lambda's attribute list stayed on its line. That also discounts line breaks a later rewriter writes in **another construct** only because the lambda spans two lines: a conditional expression laid out one branch per line (FMT-BREAK-018, `TernaryLineBreakRewriter(false)`), and an array initializer whose braces move onto lines of their own (FMT-BREAK-046, `ArrayInitializerBraceLineBreakRewriter`). FMT-BREAK-014 exempts only the line break behind the list and the FMT-BREAK-013 splits of FMT-BREAK-012 lists, and states that "every other line break inside the element counts" and that "a construct around the lambda that lays out its own lines … is decided by its requirement, and the line breaks it writes count". Answer 1A names only "the splits it causes in a nested call". Two inputs change from `main`'s wrapped output (which matches those sentences) to joined, and the change doc does not list them. FMT-BREAK-014's own sentence "the element is judged as it would be with the lambda on one line" gives the head's output. So the spec gives two readings with different outputs | Lead: ask it as an output question, or decide it by an answered pattern if one gives exactly one output. If the answer is "counts": refuse the class with a cheap check on its cause (a lambda attribute list whose ancestor inside the element is a `ConditionalExpressionSyntax` or an array `InitializerExpressionSyntax` is not marked and its splits are not annotated), and pin both. If "does not count": the spec and change doc state the rule once, by its cause ("as if the lambda's attribute list stayed on its line"), drop the conflicting sentences, and list these outputs |
| 2 | medium | `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/IndexListLambdaAttributeLineBreakTests.cs` | FC-017, FC-027 | – | same requirement | FMT-BREAK-014 bullet 2 says "at every depth". No test puts two FMT-BREAK-012 lists between the index and the lambda. The transitive path is therefore unpinned: `EnsureSeparatorsHaveEndOfLine` annotates the outer call's separators because `HasElementSplitSignal(list, false)` strips the inner call's annotated separators. A change that annotates only lists holding the lambda directly would pass every test. The one-level cell (`m[N(⏎[A] …, 1),⏎2]`) and the nested-index cell do not reach this path | Add the cell `m[P(N(⏎[A] (int x) => x, 1), 2),⏎3]` → `m[P(N([A]⏎(int x) => x,⏎1),⏎2), 3]` (head output, stable under LF and CRLF; `main` keeps `2),⏎3]`). Add its boundary `m[P(N([A] (int x) => x, 1),⏎2),⏎3]`, where the author wrapped P, so the index stays wrapped. Both are decided by FMT-BREAK-014 bullet 2 and the author-written-line-break sentence |

#### Finding 1

**Members and results.** Fixtures `/tmp/audfx/t2.cs` and `/tmp/audfx/t6.cs`, both compiled. `C` declares `int this[object f, int j]`, `int N(int x)`, and `class A : Attribute;`. Every output is stable on a second pass under LF and CRLF, on `main` and on the head.

| Input (index list wrapped behind the first element) | `main` | head | Per FMT-BREAK-014's bullets and "construct … lays out its own lines" |
|---|---|---|---|
| `m[c ? [A] (int y) => N(⏎y) : null,⏎1]` | `: null,⏎1]` (wrapped) | `: null, 1]` (joined) | wrapped. **Changed by the run** |
| `m[new Func<int, int>[] { null, [A] (int y) => N(⏎y) },⏎1]` | `},⏎1]` | `}, 1]` | wrapped. **Changed by the run** |
| `new C { [new Func<int, int>[] { null, [A] (int y) => N(⏎y) },⏎1] = 2 }` (implicit element access) | `},⏎1] = 2` | `}, 1] = 2` | wrapped. **Changed by the run** |
| `m[c ? [A] (int y) => y : null,⏎1]` (element written on one line) | joined | joined | wrapped. Pre-existing on `main` (the dropped "multi-line as written" precondition); the run's new judgment now owns it |
| `m[new Func<int, int>[] { null, [A] (int y) => y },⏎1]` | joined | joined | wrapped. Pre-existing, as above |

Head output for the first row (the lambda's line breaks come from FMT-BREAK-027; the branch line breaks come from FMT-BREAK-018 because the branch now spans two lines):

```csharp
        _ = m[c
                  ? [A]
              (int y) => N(y)
                  : null, 1];
```

The conditional-element-access parent cannot hold a bare conditional (`m?[c ? [A] …` does not parse as one), so it reaches this class only through parentheses. The judgment does not depend on the parent (`CanSafelyCollapseBracketedArguments`), as the implicit-element-access row shows.

Members that hold (same output on `main` and head, consistent with both readings):
- Constructs laid out before `LineBreakListRewriter`, which are already multi-line on entry: object initializer `new D { F = [A] … }`, anonymous object, `with` initializer, switch expression.
- Constructs that write no line break of their own: tuple `((Func<int, int>)([A] …), 1)`, cast parentheses, coalesce `f ?? ([A] …)`, lambda body `(int z) => [A] (int y) => y`, an unwrapped chain `x.Select([A] …).Where(…)`.
- Two levels of nested calls `m[P(N(…))…]` (Finding 2).
- The collection expression is decided by decision 9 and stays with the follow-up (decision 12). It is unchanged from `main`.

Why the outputs are not decided:
- Answer 1A names the attribute-list line break and the splits of a nested call.
- Decision 9 applied the counting sentence to the collection expression ("a construct that lays out its own lines … count").
- Decision 16 recorded the answered pattern as "the index is judged as if the lambda were on one line", which gives the opposite output here.
- Neither the change doc's `Visible output changes` nor any test covers these inputs.

Under `maintainer.md` ("two readings of a spec that give different output for the same input"), this is an output question. The input class is rare: an attributed lambda inside a conditional or an array initializer, inside a wrapped index.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Mark the line break behind a lambda's attribute list as not counting (`tokensOnLambdaListLine`) | Every `AttributeListSyntax` whose parent is a `LambdaExpressionSyntax`, at any depth in the element; the gap from its `]` to the next token (`TokenGapUtilities.HasLineBreakBetween`) | `AttributeTargetFormattingRewriter` (FMT-BREAK-027) writes the line break into the next token's leading trivia; the prediction removes only that (`RemoveLeadingEndOfLineAndWhitespace` on marked tokens) | Agree. An author-written line break is not marked and counts. `[A][B]`, `[return: A]`, `static`, and an explicit return type were checked (`/tmp/audfx/t1.cs`): joined and stable | ok |
| Annotate separators of a list split only by the lambda (`isSplitByLambdaAttributeLineBreak`) | No separator line break, and `HasElementSplitSignal(list, false)` false, so every element is single-line with lambdas on their line and annotated nested separators stripped | Index judgment strips annotated separators (`SpansLinesAfterThisPass`, `false`) | The spans agree. Both model "lambda on one line", which is wider than FMT-BREAK-014's bullets (Finding 1) | finding #1 |
| Index, indexer-parameter, and angle list may be joined (`CanSafelyCollapseInteriorList`) | `InteriorContainsCommentOrDirective` over the list's whole span, plus every element as the pass leaves it | RH5307 `CanSafelyCollapseToSingleLine`: same interior guard, elements single-line as written | The interior guard is identical. RH5307 reports only lists whose elements are single-line as written. The formatter leaves a list wrapped only when an element spans lines, so RH5307 never reports formatter output (FC-013 holds) | ok |
| The "multi-line as written" precondition removed for index, indexer-parameter, and angle lists | Before: element multi-line on entry **and** after the predictions. Now: after the predictions only | FMT-BREAK-014, FMT-BREAK-058 ("judged as this phase leaves it") | Sweep of elements written on one line that the pass lays out (`/tmp/audfx/t3.cs`): block lambda, object and array initializers, nested conditional, switch expression, interpolation, query, chain, property pattern, collection expression, nested index, nested call, generic type, indexer parameter with attribute, wrapped type argument and function-pointer lists. `main` and head give identical output. The remaining difference is the lambda class of Finding 1 | ok, apart from #1 |
| D1: angle lists predict the chain join | `SpansLinesAfterThisPass(element, true)` (attribute formatter, then chain) | Argument and index lists (same method) | One judgment for every list kind | ok |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Does a list element span lines after the line-break pass | `rg "new AttributeTargetFormattingRewriter\(\|new ChainLineBreakRewriter\(\|IsMultiLineAfter\|SpansLinesAfter" src`: the phase's own instances in `LineBreakPhase.cs:55,57`, and the predictors in `LineBreakListRewriter.cs:65–66`, used only by `SpansLinesAfterThisPass` (`LineBreakListRewriter.cs:396`). `IsMultiLineAfterAttributeFormatting` and `IsMultiLineAfterLaterJoins` are gone | one owner |
| Which line breaks a lambda's attribute list causes (index lists) | `_lambdaAttributeLineBreakAnnotation`, written in `EnsureSeparatorsHaveEndOfLine` and read in `SpansLinesAfterThisPass`, the same class | one owner, two sites sharing one annotation; its scope is Finding 1 |
| Join a delimited list onto one line | `JoinDelimitedListOntoOneLine` only. The bracketed-argument copy in `CollapseBracketedArgumentsToSingleLine` was removed | one owner |
| Wrapped index list may be joined (analyzer side) | `RH5307IndexerBracketedArgumentsShouldBeSingleLinedAnalyzer.CanSafelyCollapseToSingleLine`, a different decision (it reports only as-written single-line elements); not in the diff | consistent, see *Guard scope* |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TypeParameterAttributeArgumentChainJoinTests` (7) | D1: an angle list whose element holds a chain join is joined in the first pass; comment, pragma, and no-line-break boundaries | First pass leaves `T,⏎U`, or the second pass changes the output | `AssertRuleResult` (first pass, second pass, per-phase stability, LF and CRLF) | ok |
| `IndexListLambdaAttributeLineBreakTests` (9) | Answer 1A cells for the three parents, one-level nested call, nested index, `N(x⏎)` boundary, `//` and `#pragma` keep the list | An index stays `,⏎1]`, or a comment cell is joined | `AssertRuleResult` | ok for the cells present; the depth-2 call cell is missing (#2); the conditional and array-initializer members are undecided (#1) |
| `RemovedLineBreakCountsByConstructTests` (3) | FMT-BREAK-063 examples verbatim | A construct keeps a line break a join removed, or the collection expression or list pattern stops counting it | `AssertRuleResult` | ok |
| `LongExpressionCostTests`, 4 new | FC-046: the judgment's cost tracks a control with the same output lines | Ratio > 4 | `AssertCostComparableToControl` | ok. The index-nesting cell was 14 on `main` per 04; it passes on the head (run here). The 2× of the second `HasElementSplitSignal` (Hint 1) is within the bound and of the same order |

### Failure classes dismissed

- FC-001 and FC-002: covered under *Guard scope*. The one span mismatch is Finding 1.
- FC-003: both sides are pinned for D1 (with and without a line break between elements) and for D2 (`N(x⏎)` joined by an earlier rewriter, author-written `[A]⏎`).
- FC-004, FC-005, FC-019, FC-020, FC-021: the new code only edits copies used for prediction. The output gains only an annotation, never trivia. The comment and directive guard (`InteriorContainsCommentOrDirective`) is unchanged and covers `/** */` and `#if` with disabled text in the whole bracketed interior.
- FC-006, FC-022–FC-026, FC-029, FC-036, FC-045: no token rewrite, rename, or type reading.
- FC-007–FC-009, FC-018, FC-030, FC-043: no code fix changed. RH3202 and RH5111 inherit the formatter's output (decision 16).
- FC-010 and FC-011: every fixture above was stable on a second pass under LF and CRLF. No loop-until-stable was added.
- FC-012: no phase order changed. Index lists are only ever joined, never split, so a later pass cannot undo a join.
- FC-013: see *Guard scope* (RH5307).
- FC-014: no new rule.
- FC-015 and FC-016: see *Policy ownership*. The sibling list kinds use one judgment. The sibling constructs around the lambda are Finding 1.
- FC-017: see *Assertion adequacy* and Finding 2.
- FC-027: parents and nesting were enumerated under Finding 1. Depth 2 holds in the code but is unpinned (#2).
- FC-028 and FC-041: the judgment does not read the entry point. A detached index root still goes through `IsElementAccessArgumentList` with `RootConstruct`, unchanged.
- FC-031: the summaries of `SpansLinesAfterThisPass`, `CanSafelyCollapseInteriorList`, `HasElementSplitSignal`, `EnsureSeparatorsHaveEndOfLine`, `IsMultiLineAfterChainLayout`, `CollapseDelimitedListToSingleLine`, and the new field describe the new code. The removed method took its stale remark with it.
- FC-032: results were gathered on the head build.
- FC-033, FC-034, FC-035: the expected values come from the spec examples and the decisions (04), not from a patched copy. The reproductions failed on b5ebdf2 per 04.
- FC-037: not a text-only change.
- FC-038–FC-042: no shape declared (answer 2A).
- FC-044: the prediction runs the real later rewriters instead of modelling them. The lambda exemption models "lambda on one line" by editing the predicted copy, which is the source of Finding 1's scope question, not a model of a compiler result.
- FC-046: see *Assertion adequacy*.

Check 11 (cost of special cases): the annotation and marking (about 25 lines) serve a rare class, an attributed lambda inside an index. But they produce outputs the maintainer decided (answer 1A), and they keep outputs that existing tests already pinned (`m[[A] (int x) => x,⏎1]` and `this[N([A] x => x, 1),⏎2]` joined). Leaving the construct as written would change those pinned outputs, so the code is not a medium finding.

### Architecture findings

FMT-BREAK-014 (and the change doc's `What`) state the 1A exemption twice:
- as an enumeration: the line break behind the attribute list, plus the FMT-BREAK-013 splits, with "every other line break inside the element counts";
- as a principle: "the element is judged as it would be with the lambda on one line".

The code (`SpansLinesAfterThisPass` with `false`, and the separator annotation) implements the principle. The two statements give different outputs for the inputs of Finding 1. That makes one rule stated in two places that have already drifted apart (`findings.md`, *Architecture findings*, third bullet). The class is rare, so *Refuse the class first* applies.

### Hints

1. **Performance.** `EnsureSeparatorsHaveEndOfLine` calls `HasElementSplitSignal(list, false)` on every list it splits without a separator line break. That is a second full prediction over the subtree, even when no element holds a lambda attribute list (then the result equals the `true` variant, apart from stripping annotations nested lists wrote, which also requires a lambda attribute list). A cheap `DescendantNodes().OfType<AttributeListSyntax>().Any(l => l.Parent is LambdaExpressionSyntax)` short-circuit would avoid it. This is not a finding: the cost order and the cost tests are unchanged.
2. **Pre-existing indentation; not checked against a requirement.** Inside an index element, the line behind a lambda's attribute list in a conditional branch gets the index element's column, to the left of its branch:

   ```csharp
   _ = m[c
             ? [A]
         (int y) => y
             : null, 1];
   ```

   The same lambda outside an index gets a continuation under the branch (`? [A]` / `    (int y) => y`). `main` gives the same output (`/tmp/audfx/t2.cs`, `/tmp/audfx/t7.cs`).
3. **Annotation on output tokens.** The separator annotation stays on tokens in the formatter's output trees, also through the node-level entry points. It is harmless: each `LineBreakListRewriter` instance creates its own `SyntaxAnnotation` per phase run (`LineBreakPhase.CreateRewriters`), and nothing else reads it.

### Follow-up candidates

_None_ beyond those in `00-lead.md`. Hint 2 could become one if the lead finds a requirement it breaks.

## thoenissen/Reihitsu#2146

### Scope

Head 234aa2d, base 962b685. Full audit of the spec clarification (FMT-BREAK-063 and the pointer edits).

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._ FMT-BREAK-063 is one requirement, and the requirements that restated the count point to it. Its three examples are pinned verbatim by `RemovedLineBreakCountsByConstructTests` and match `main`'s output. The FMT-BREAK-014 sentence Finding 1 concerns belongs to #2149's change (answer 1A), not to FMT-BREAK-063.

### Guard scope

_N/A — no production code belongs to this issue._

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| How a line break a join removes counts (spec) | `rg -n "as FMT-BREAK-039 states" sdd/specs` finds no restatement left; FMT-BREAK-012, 014, 018, 022, 037, 039–041, 046, 047, 053, 056, 058, 059, 061, 062 point to FMT-BREAK-063 | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RemovedLineBreakCountsByConstructTests` (3) | See #2149 | See #2149 | `AssertRuleResult` | ok |

### Failure classes dismissed

As under #2149. This issue changes only spec text and adds tests of unchanged output.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

- Lane: `scripts/lane-check.sh behavior-change` reports `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- Build: `scripts/build.sh` (Release) succeeded on the head and on `main` 962b685 (separate worktree, used only for before/after comparisons).
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~LongExpressionCostTests"`: Passed 17, Failed 0.
- `rg "TODO|#[0-9]{3,}"` over the changed production and test files finds nothing.
- Scope: no edit outside the run's files.
- Fixtures: `/tmp/audfx/t1.cs` through `t7.cs`. The runner script is `/tmp/audscripts/run.sh`, and outputs are under `/tmp/audwork/`. All are outside the repository.
