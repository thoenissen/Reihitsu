Role: auditor
Commit: 53ef3f99e4e872b1c028f41c963db11f389d0db9
Verdict: #2149: pass; #2146: pass

My prompt named the issues, the slug, the base SHA, the previously audited SHA, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict.

State: the checkout is 53ef3f9, the head of `claude/lucid-mayer-593msp`, and the tree is clean. `origin/main` is 962b685, as the prompt states, and it is an ancestor of the head (`git merge-base --is-ancestor`). The repair diff (234aa2d..53ef3f9) changes `sdd/specs/formatter/line-breaks.md` (FMT-BREAK-014, FMT-BREAK-062), the change doc `sdd/changes/2026-12/index-list-lambda-attribute-line-break.md`, `IndexListLambdaAttributeLineBreakTests.cs` (4 tests and a `NestedCallsPrefix`), the new `IndexListLambdaAttributeSurroundingConstructTests.cs` (5 tests), and `sdd/work/`. `git diff 234aa2d HEAD -- src` is empty. That matches handovers 12–15. `scripts/lane-check.sh behavior-change` reports `confirmed`.

Scope grew: the repair changed the spec, so I audited the changed FMT-BREAK-014 statement in full against the unchanged production code, not only the delta. Evidence on the production code from `11-auditor.md` is reused, because the code is byte-identical.

How I checked: I built the head and `main` (worktree at 962b685) in Release. I ran both CLIs twice on each fixture, under LF and CRLF, and compared the first passes with `diff`. Fixtures are `/tmp/aud16f/k1.cs` (compiles), `k1c.cs` (k1 without the lambda attribute lists, as a control), and `k2.cs`. The runner is `/tmp/aud16s/run.sh`, and outputs are under `/tmp/aud16w/`. I also ran `scripts/apply-fix.sh RH3202` on the change doc's new conditional cell (`/tmp/aud16fx/rh3202`).

## thoenissen/Reihitsu#2149

### Scope

Head 53ef3f9, base 962b685. Repair delta against 234aa2d. Scope grew to a full audit of FMT-BREAK-014 as restated, because the repair changed the spec. Production code is unchanged.

Previous findings:

| # | Status | Why |
|---|---|---|
| 1 | closed | Answer 3A decides the outputs. FMT-BREAK-014 states the rule once, by its cause: "judged as this phase would leave it if every attribute list of a lambda inside it … that is written on the lambda's line stayed on that line". The constructs are named only as explanation. The change doc lists the three changed cells under *Visible output changes*, plus an RH3202 cell; I reproduced that cell with `apply-fix.sh`, and it is fixed under LF and CRLF with `: null, 1];`. Tests pin the three cells and both boundaries. The two members that were already joined on `main` (auditor rows 4 and 5) are pinned too |
| 2 | closed | `AttributedLambdaSplittingTwoNestedCallsLeavesTheIndexListJoined` pins the depth-2 cell verbatim (`m[P(N(⏎[A] …, 1), 2),⏎3]` → `2), 3]`). The outer and inner author-wrapped boundaries are pinned, and the conditional and implicit parents are pinned at depth 2 |
| Architecture finding (rule stated twice) | closed | FMT-BREAK-014, FMT-BREAK-062's pointer, and the change doc's `What` now state the cause, not an enumeration. `rg "splits of a nested\|lambda on one line\|construct around the lambda"` finds no conflicting sentence left. FMT-BREAK-013 only points to FMT-BREAK-014 |

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

How the restated rule was checked against the code. Each row is an index list wrapped behind an element that holds a lambda written as `[A] (int y) => y`. The k1c control removes the attribute list, which approximates the attribute list staying on the lambda's line. The head joins or keeps the index exactly where the control does, in every row:

| Construct between index and lambda | Head (k1/k2) | Control (k1c) | `main` |
|---|---|---|---|
| chain `xs.Select([A] …).Where(…).First()` | joined | joined | same |
| chain the author wrapped before `.Where` | wrapped | wrapped | same |
| object initializer, anonymous object, `with`, switch expression (laid out before the list rewriter in any case) | wrapped | wrapped | same |
| object-creation arguments `new E([A] …, 2)`, named arguments, nested index `m2[[A] …, 2]` | joined | joined | same |
| interpolation hole, query `select`, cast, tuple, binary operand, conditional condition | joined | joined | same |
| conditional, lambda in the `true` branch / in the `false` branch with `N(⏎y)` | joined | joined | the `false`-branch row was `,⏎1]` on `main`. It is changed by the run and covered by answer 3A's pattern (a conditional around the lambda); the change doc lists the `true`-branch row |
| `Q(c ? [A] …, 1)`, `Q2(c ? Q([A] …, 1) : 0, 2)`, `Q3(new …[] { [A] … }, 1)` (lists and constructs mixed, depth 2–3) | joined | joined | same |
| author-written `c⏎? [A] …`; array initializer the author wrapped between elements; a second lambda with author-written `[A]⏎` (in a call and in a conditional) | wrapped | wrapped | same |
| `[A][B]`, `[return: A]`, two lambdas both on their line | joined | — | same |
| `[A(⏎1)] (int y) => y` (a removed line break inside the lambda's own attribute argument list) | joined | — | `,⏎1]` on `main`. It changed in round 1 (production unchanged since) and is decided by FMT-BREAK-014's "whichever other line break inside the element a join removes (FMT-BREAK-063)" |

Every fixture was stable on a second pass and identical under LF and CRLF, on both builds.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Spec: "an `AttributeListSyntax` whose parent is a `LambdaExpressionSyntax`" | `SpansLinesAfterThisPass`: `attributeList.Parent is LambdaExpressionSyntax` over `element.DescendantNodes()` | FMT-BREAK-014 as restated | Same node test, every depth | ok |
| Spec: "written on the lambda's line" | `TokenGapUtilities.HasLineBreakBetween(closeBracket, next) == false` | The first boundary bullet (author-written line break counts) | Same gap. An author-written `[A]⏎` is not marked and counts (spec example row 4, `AuthorWrittenLineBreakBehindTheAttributeList…`, and k2's two-lambda rows) | ok |
| Spec: "every line break the phase writes in a construct of the element only because the lambda then spans two lines … whatever construct" | (a) the FMT-BREAK-013 splits are stripped through `_lambdaAttributeLineBreakAnnotation`; (b) the attribute formatter and chain layout are predicted on a copy that keeps the lambda's list on its line; (c) the later rewriters `TernaryLineBreakRewriter(false)`, `ArrayInitializerBraceLineBreakRewriter`, and `BinaryOperatorLineBreakRewriter` are not predicted, so the line breaks they write never enter the judgment | The second boundary bullet (line breaks written in any case count): `TernaryLineBreakRewriter(true)` and `LineBreakInitializerRewriter` run before the list rewriter, so their line breaks are in the element on entry | Agree on every construct in the table above | ok |
| Unchanged guards (`CanSafelyCollapseInteriorList`, the separator annotation, D1) | as in `11-auditor.md` | as in `11-auditor.md` | byte-identical code | ok (reused) |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which line breaks a lambda's attribute list causes, in an index (spec) | FMT-BREAK-014 (rule, stated by its cause); FMT-BREAK-013 and FMT-BREAK-062 point to it (`rg -n "holds an index" sdd/specs \| rg -i lambda`); the change doc restates it as a record of the change, not as a spec | one owner |
| The same, in code | `_lambdaAttributeLineBreakAnnotation`, written in `EnsureSeparatorsHaveEndOfLine` and read in `SpansLinesAfterThisPass`. Unchanged | one owner (reused) |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `AttributedLambdaSplittingTwoNestedCallsLeavesTheIndexListJoined` | the depth-2 splits do not count | `2),⏎3]`, which is `main`'s output and would also come from an implementation that annotates only lists that hold the lambda directly | `AssertRuleResult` (two passes, per-phase stability, LF and CRLF) | ok |
| `AttributedLambdaSplittingTwoNestedCallsLeavesConditionalAndImplicitIndexListsJoined` | parent independence at depth 2 | `m?[…` or the implicit index stays wrapped | `AssertRuleResult` | ok |
| `AuthorWrittenLineBreakInTheOuter…`, `…InTheInner…` | an author-written separator line break counts, at either depth | the index joined | `AssertRuleResult` | ok; the other side of the depth-2 boundary (FC-003) |
| `SpecExampleConditionalAndArrayInitializerAroundAnAttributedLambdaLeaveTheIndexListJoined` | FMT-BREAK-014's new example, all five lists (three joined, two boundaries) | any of the five changes its line breaks | `AssertRuleResult` | ok; the input and expected output equal the spec's two code blocks (compared after dedent) |
| `ConditionalWrittenOnOneLine…`, `ArrayInitializerWrittenOnOneLine…` | the already-joined members stay joined under the new judgment | `,⏎1]` | `AssertRuleResult` | ok |
| `ArrayInitializerAndConditionalAroundAnAttributedLambdaLeaveAConditionalIndexListJoined` | the 3A members for the conditional-element-access parent (the conditional through parentheses) | `,⏎1]` | `AssertRuleResult` | ok |
| `AuthorWrittenLineBreakBehindTheAttributeListInsideAnArrayInitializerKeepsTheIndexListWrapped` | the first boundary bullet inside an array initializer | the index joined | `AssertRuleResult` | ok |

The collection-expression cell has no test by decision 12 (it is not idempotent on `main` or on the branch). Its index output `], 1]` follows decision 19 and matches both builds. FMT-BREAK-014 names that cell only as explanation.

Check 10 (visible output is decided): the line breaks of every new expected value are decided by FMT-BREAK-014 together with answer 1A (depth-2 cells and their author-wrapped boundaries) and answer 3A (conditional and array-initializer cells). Three cells are unchanged from `main`: the two one-line members and the author-break boundary. The columns are the indentation phase's, unchanged from `main`. The `(int y)` line inside a conditional branch takes the index element's column, which FMT-INDENT-013 states as written (see *Hints*).

### Failure classes dismissed

- FC-001 and FC-002: see *Guard scope*. The spec's qualifiers ("whose parent is a `LambdaExpressionSyntax`", "written on the lambda's line", "at every depth") are explicit conditions of the code.
- FC-003: both sides are pinned for depth 2 (joined; outer and inner author breaks), for the conditional (joined; author break; nested conditional), and for the array initializer (joined; author break).
- FC-004, FC-005, FC-019, FC-020, FC-021: no code change. The comment and directive guard and its tests (`EndOfLineComment…`, `PragmaDirective…`) are unchanged.
- FC-006, FC-022–FC-026, FC-029, FC-036, FC-045: no rewrite, rename, or type reading changed.
- FC-007–FC-009, FC-018, FC-030, FC-043: no code fix changed. RH3202 on the new conditional cell gives the change doc's output under LF and CRLF, in 1 iteration.
- FC-010 and FC-011: every fixture was stable on a second pass under LF and CRLF, on both builds.
- FC-012, FC-013, FC-014, FC-028, FC-041: no code change. The evidence of `11-auditor.md` holds.
- FC-015 and FC-016: see *Policy ownership*. The sibling constructs are enumerated under *Findings*.
- FC-017: see *Assertion adequacy*.
- FC-027: parents (the three index parents), branch side (condition, `true`, `false`), nesting (depth 1–3, lists and constructs mixed), and form (one line, wrapped by the author) were enumerated above.
- FC-031: the repair changed no production method. The new test summaries describe their tests. The summary of `IndexListLambdaAttributeLineBreakTests` still names only "the splits it causes in a nested list", which is accurate for the tests in that file. The `countsLambdaAttributeLineBreaks` doc of `SpansLinesAfterThisPass` states the cause ("read with every lambda's attribute list on the line it is written on"). The conditional and array-initializer line breaks it does not name are written by later rewriters that the judgment never predicts.
- FC-032: all results were gathered on the head build, after the last change.
- FC-033, FC-034, FC-035: the tests use the auditor's cells and the spec example verbatim. The line breaks come from answers 1A and 3A, which the maintainer chose with these outputs shown. The changed cells fail on `main` (13).
- FC-037: not a text-only change.
- FC-038–FC-042: no shape declared (answer 2A).
- FC-044: the judgment runs the real attribute formatter and chain layout. It does not model them.
- FC-046: no code change. The cost tests are unchanged.

Check 11 (cost of special cases): no production code was added. The spec's restatement deletes the named exception (decision 9) instead of adding one.

### Architecture findings

_None._ The previous architecture finding (rule stated twice) is closed; see *Scope*.

### Hints

1. **Columns pinned by the repair (was `11-auditor.md` Hint 2).** Inside an index element, the line behind a lambda's attribute list in a conditional branch takes the element's first-token column, left of its branch:

   ```csharp
   _ = m[c
             ? [A]
         (int y) => N(y)
             : null, 1];
   ```

   `main` gives the same output. FMT-INDENT-013 decides it as written: a line inside a list element that starts at a token other than the element's first token takes that token's column, and FMT-INDENT-020 places only the `?` and `:` lines. FMT-INDENT-013's `Why` covers only lines that a comment, a directive, or disabled text keeps, not a line that FMT-BREAK-027 writes. The same line outside a list is a continuation of its branch (FMT-INDENT-034). The repair's spec example and five of its tests now pin this column, so a later change to it updates them. This is not a finding: it is unchanged from `main`, decided by the letter of an unchanged requirement, and outside the run's line-break judgment.
2. `11-auditor.md` Hints 1 (the second `HasElementSplitSignal` prediction) and 3 (the annotation left on output tokens) still apply unchanged. The code is byte-identical.

### Follow-up candidates

- Indentation (pre-existing, `agent-filed` question): should the line behind a lambda's attribute list inside a conditional branch inside a list element continue its branch (FMT-INDENT-034, as outside a list) instead of taking the element's column (FMT-INDENT-013)? Input: `_ = m[c ? [A] (int y) => y : null,⏎1];` (also `Q(c ? [A] (int y) => y : null, 1)` inside an index). Today's output is shown in Hint 1. The question is whether FMT-INDENT-013 is meant to reach lines that a line-break requirement writes. If it changes, `IndexListLambdaAttributeSurroundingConstructTests` and FMT-BREAK-014's example change their columns.

## thoenissen/Reihitsu#2146

### Scope

Head 53ef3f9, base 962b685. Repair delta against 234aa2d. Nothing in this round belongs to this issue.

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._ FMT-BREAK-063 and its tests are unchanged since 234aa2d. The FMT-BREAK-014 and FMT-BREAK-062 edits keep their pointers to FMT-BREAK-063.

### Guard scope

_N/A — no production code belongs to this issue._

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| How a line break a join removes counts (spec) | FMT-BREAK-063. The restated FMT-BREAK-014 points to it ("whichever other line break inside the element a join removes (FMT-BREAK-063)") and restates no count of its own | one owner |

### Assertion adequacy

_N/A — no test of this issue changed._

### Failure classes dismissed

As under #2149. This issue has no change in this round.

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

- Lane: `scripts/lane-check.sh behavior-change` reports `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- Build: `scripts/build.sh` (Release) on the head gave 0 warnings and 0 errors. `main` 962b685 was built in a separate worktree, used only for before/after comparisons and removed afterwards.
- `rg "TODO|#[0-9]{3,}"` over the two changed test files finds nothing.
- Scope: no edit outside the run's files. No production file changed in this round.
