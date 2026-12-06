Role: skeptic
Commit: a8c62be
Verdict: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue's *Affected* section does carry a suspected cause (the head-join run of `ContinuationJoinRewriter` comes before `LineBreakInitializerRewriter`). I treated it as a claim, checked it against the code (see *Mechanism*), and do not pass it on as a fix.

## Premise

**The bug is real and a caller reaches it.** Callers: the CLI (`reihitsu-format`) and whole-document formatting, through `scripts/format.sh`. The RH5305 code fix also reaches it, through `FormatNodeInDocumentAsync` with the collection expression as its target.

**The spec demands the change, and no spec change is needed.** FMT-BREAK-022 has a bullet that says a line break the author wrote inside the construct counts "whichever requirement of this phase removes" it, and it names FMT-BREAK-056 among those joins. FMT-BREAK-056 says: "A construct FMT-BREAK-022 decides around the declaration still counts the removed line break". Both were merged in thoenissen/Reihitsu#2126. The run note `squad/notes/2026-12-06-line-breaks-clarifications.md` records the maintainer's answer to its question 2.2: yes, with the code not meeting it yet.

**The issue input reproduces.** Fixture `/tmp/skep1/A.cs`:

```csharp
class C
{
    static int Ov(out int v)
    {
        v = 1;
        return v;
    }

    void M(object q)
    {
        int[] a = [Ov(out int
            z), 2];
        bool r = q is [var
            y, 2];
    }
}
```

`scripts/format.sh A.cs` gives `int[] a = [Ov(out int z), 2];` and `bool r = q is [var y, 2];`. A second pass gives the same output, so the result is stable but wrong.

**The code-fix surface fails too.** `scripts/apply-fix.sh RH5305 /tmp/skep4`, run on the same file, reports `fixed (1 action(s), 1 iteration(s))` under LF and under CRLF. The fix writes `int[] a = [Ov(out int z), 2];`, one line. RH5305's fix requirement says the fix "MUST lay out the reported collection expression as the formatter lays it out: every element starts its own line" (`sdd/specs/analyzer/RH5305.md`). `scripts/apply-fix.sh RH5306` gives `no-diagnostic` for the list pattern. That is correct: RH5306 reports only when every inner pattern is on one line, and `var⏎y` is not.

**The suspected cause matches the code.** In `LineBreakPhase.CreateRewriters`, `ContinuationJoinRewriter(context, true, …)` (declaration heads only) runs first, before `LineBreakInitializerRewriter`. The second run, with `false`, comes after the initializer rewriter. The class remarks of `ContinuationJoinRewriter` say the second run is placed there "so a collection expression or an initializer that was written over several lines is decided as written". The head run came in with a13a845 (thoenissen/Reihitsu#2116), before #2126 decided that FMT-BREAK-022 counts the FMT-BREAK-056 join.

**No other rewriter removes line breaks before the initializer rewriter.** `LineBreakBlockRewriter` and the first `TernaryLineBreakRewriter` run (which only spreads nested conditionals) only insert line breaks. The defect is limited to the declaration-head join: FMT-BREAK-056, and FMT-BREAK-057, which no FMT-BREAK-022 construct can hold.

**Severity is low and the class is rare.** The output is valid, compiles, and is stable. Only the one-element-per-line layout is missing. Few people write a line break between a declaration's type and its name inside a collection expression or a pattern.

## Mechanism and candidates

**Mechanism:** a FMT-BREAK-022 construct whose only line breaks lie in FMT-BREAK-056 gaps inside it is judged to be on one line. The head-join run removes those line breaks before the code that applies FMT-BREAK-022 checks whether the construct spans several lines.

**Where FMT-BREAK-022 is decided:**
- `LineBreakInitializerRewriter`: `VisitCollectionExpression`, `VisitListPattern`, `VisitRecursivePattern` (property pattern clause and positional pattern clause), `VisitParenthesizedPattern`, and `VisitInitializerExpression` (complex element initializer). All of them use `LineBreakTriviaUtilities.SpansMultipleLines`.
- `PatternLineStartUtilities.StartsOwnLine`: decides whether the `{` of a property pattern or the `(` of a parenthesized pattern keeps its own line below `is` or a combinator.

**Candidate axes:**
- **Construct (FMT-BREAK-022):** collection expression (`CollectionExpressionSyntax`); list pattern (`ListPatternSyntax`); property pattern clause (`PropertyPatternClauseSyntax`, with and without a type, behind `is` or behind a `case` label); positional pattern clause (`PositionalPatternClauseSyntax`); parenthesized pattern (`ParenthesizedPatternSyntax`); complex element initializer (`InitializerExpressionSyntax`, kind `ComplexElementInitializerExpression`).
- **Declaration kind (FMT-BREAK-056) that can stand inside one without a block in between:**
  - declaration expression (`DeclarationExpressionSyntax`, `out int x`, `out var x`)
  - declaration pattern (`DeclarationPatternSyntax`), in a pattern or inside an `is` expression in an element
  - `var` pattern (`VarPatternSyntax`), single designation or parenthesized designation
  - typed range variable (`FromClauseSyntax`, `JoinClauseSyntax`), in a query that is an element.

  Excluded:
  - A deconstruction declaration in a collection element does not compile (CS8185, checked with `scripts/compile-fixture.sh /tmp/skep7`).
  - Statement-level declarations and FMT-BREAK-057 heads can only stand inside a block, and a lambda's block already makes the construct multi-line.
- **Parent of the construct:** equals-value clause, argument (alone and with a second argument), nested collection, conditional branch, lambda body, arrow expression clause, `return`, interpolation hole, `is` expression, `case` label, switch-expression arm, pattern chain operand.

## Breaking inputs

Failure classes: FC-016 and FC-027 (sibling constructs and parents of the reported shape), FC-028 (node-level entry point against the document: the RH5305 fix), FC-017 (LF and CRLF, second pass), and FC-019 (trivia in the gap; every member holds, see below).

**How each cell's expected output was found:** I formatted the same parent and construct with a different join of this phase in place of the FMT-BREAK-056 gap: FMT-BREAK-050 `N(-⏎z)` for expressions and FMT-BREAK-049 `>⏎1` for patterns. The phase already counts those joins. Fixtures: `/tmp/skep3/Sib.cs`, `/tmp/skep6/S.cs`, `/tmp/skep8/S.cs`. Each reference output was stable on the second pass. The expected output of a FMT-BREAK-056 cell is that layout with `out int z` (or `var y`, `int n`, …) in place of the operand.

All cells below were run with `scripts/format.sh` on fixtures that compile (`scripts/compile-fixture.sh`). Fixtures: `/tmp/skep2/Coll.cs`, `/tmp/skep2/Pat.cs`, `/tmp/skep5/T.cs`, `/tmp/skep9/S.cs`. Today's output is quoted; the cell fails when today's output is the one line shown.

### Failing members (today's output is all on one line; spec: one element per line)

| # | Input (`⏎` = the author's line break) | Today | Reference layout | Existing test |
|---|---|---|---|---|
| 1 | `int[] a = [Ov(out int⏎z), 2];` | `[Ov(out int z), 2]` | `[⏎N(-z),⏎2⏎]` | none found |
| 2 | `[Ov(out var⏎z), 2]` | one line | as 1 | none found |
| 3 | `bool r = q is [var⏎y, 2];` | `q is [var y, 2]` | `xs is [⏎> 1,⏎2⏎]` (case form in `/tmp/skep3`) | none found |
| 4 | `xs is [int⏎f, ..]` | one line | as 3 | `DeclarationTypeNameJoinTests.DeclarationPatternsInsideOtherPatternsJoinTheirDesignation` (`var d`) asserts the **wrong** one-line output |
| 5 | `[o is int⏎i, true]`, `[o is var⏎v, true]` | one line | as 1 | none found |
| 6 | `[.. from int⏎y in xs select y, 2]` (typed range variable) | one line | as 1 | none found |
| 7 | `[N([Ov(out int⏎z), 2]), 3]` (nested; the outer one counts the inner layout the phase writes) | one line | `[⏎N([⏎N(-z),⏎2⏎]),⏎3⏎]` | none found |
| 8 | `N([Ov(out int⏎z), 2])` (only argument) | one line | `N([⏎N(-z),⏎2⏎])` | none found |
| 9 | `N2([Ov(out int⏎z), 2], 3)` (two arguments) | one line | one argument per line, `3` on its own line (`/tmp/skep8`) | none found |
| 10 | `b ? [Ov(out int⏎z), 2] : []` (conditional around it) | one line | `b⏎? [⏎…⏎]⏎: []` (FMT-BREAK-018 counts the phase-written break) | none found |
| 11 | `[b ? Ov(out int⏎z) : 2, 3]` | one line | `[⏎b ? N(-z) : 2,⏎3⏎]` (the conditional stays on one line) | none found |
| 12 | `int[] P => [Ov(out int⏎z), 2];`, `() => [Ov(out int⏎z), 2]`, `return [Ov(out int⏎z), 2];` | one line | one element per line (`/tmp/skep6`) | none found |
| 13 | `$"{(int[])[Ov(out int⏎z), 2]}"` (C# 11 and later) | one line | one element per line inside the hole (`/tmp/skep6`) | none found |
| 14 | `new Dictionary<int, int> { { Ov(out int⏎z), 2 } }` (complex element initializer) | `{ Ov(out int z), 2 }` | `{⏎N(-z),⏎2⏎}` | none found |
| 15 | `s is { Length: int⏎n }` | one line | `s is⏎{⏎Length: > 1⏎}` | `DeclarationPatternsInsideOtherPatternsJoinTheirDesignation` (`var a`) asserts the **wrong** output |
| 16 | `s is⏎{ Length: int⏎n }` (brace written below `is`) | `s is { Length: int n }` | brace stays below `is` (`/tmp/skep9`, cell `g`) | none found |
| 17 | `o is P { A: var⏎a, B: 2 }` | one line | `o is P⏎{⏎A: > 1,⏎B: 2⏎}` | none found |
| 18 | `t is (int⏎x, int w)` (positional pattern clause) | one line | `t is (⏎> 1,⏎int w4⏎)` | `DeclarationPatternsInsideOtherPatternsJoinTheirDesignation` (`var b`) asserts the **wrong** output |
| 19 | `u is (1, var⏎(c, d))` (var pattern, parenthesized designation; the designation itself is no FMT-BREAK-022 construct and stays on one line) | one line | outer clause one subpattern per line | none found |
| 20 | `o is (int⏎i)` (parenthesized pattern) | one line | `o is⏎(⏎> 1⏎)` | none found |
| 21 | `xs is [var⏎_] or null` (chain operand; FMT-BREAK-017 then wraps the chain) | one line | `[⏎> 1⏎]⏎or null` | none found |
| 22 | `case P { A: int⏎a }:` (`case` exception: the brace stays on the label's line) | one line | `case P {⏎A: > 1⏎}:`, and the section gets braces (FMT-SWITCH-004) | none found |
| 23 | `case [var⏎e, 2]:` | one line | `case [⏎> 1,⏎2⏎]:` plus section braces | none found |
| 24 | switch-expression arm `P { A: int⏎a } => a` | one line | `P⏎{⏎A: > 1⏎} => 1` | none found |
| 25 | RH5305 code fix on row 1 (`FormatNodeInDocumentAsync`, the collection expression as target), LF and CRLF | writes one line | one element per line, first token keeps its column (RH5305 fix requirement, FMT-PIPE-017) | none found |

### Members that hold and must stay

| Input | Output today | Pinned by |
|---|---|---|
| `N(Ov(out int⏎z), 2)`, `b ? Ov(out int⏎w) : 0` (a list or conditional judged as the line it becomes) | one line | `LineBreakRequirementTests.ListAndConditionalAroundJoinedDeclarationExpressionAreJudgedAsTheLineTheyBecome` |
| `o is int⏎i and > 0` (no FMT-BREAK-022 construct; chain not wrapped) | `o is int i and > 0` | `DeclarationPatternsInsideOtherPatternsJoinTheirDesignation` (`var c`) |
| `o is { } and int⏎i` | one line | none found |
| `int[]⏎a = [1, 2];`, `int[]⏎F2 = [1, 2];` (the head's line break is not inside the collection) | `int[] a = [1, 2];` | none found for the collection; the join itself is pinned by `SpecExampleEveryDeclarationKindJoinsItsTypeAndName` |
| `int⏎P { get; set; }` and the split fields (reasons the head join runs before the other rewriters) | `int P { get; set; }` | `SpecExampleAutoPropertyAndSplitFieldsFollowTheJoinedHead`, `AutoPropertyWithAccessorsOnTheirOwnLinesIsLaidOutOnOneLineInOnePass` |
| `var⏎d = new D { X = 1 };` | joined, initializer spread | none found |
| `o is var⏎v`, `t is var⏎(p, q)` (outside any FMT-BREAK-022 construct) | one line | `VarPatternsJoinTheirDesignation` |

### Trivia in the gap (the *Trivia in a gap* matrix)

Every member holds today: the comment or directive keeps its line break (FMT-BREAK-001, FMT-BREAK-056), so the construct spans several lines as written and gets one element per line. Members checked:
- `/* c */` on the type's line: `/tmp/skep2/Coll.cs`, `a12`
- `// c` at the end of the line: `/tmp/skep5/T.cs`, `a1`
- `#if DEBUG … #else … #endif`: `a2`
- `#pragma warning disable`: `a3`
- `/** d */` on the type's line: `a4`

Covering these cells needs no new test unless the change touches the guard; only `a12`'s shape is close to an existing comment test (`BlockCommentOnTheLineOfTheTypeKeepsTheLineBreak`, which has no collection).

The **Done when** of the issue (idempotent, both line endings) applies to every failing row: a second pass, and LF and CRLF (FC-017).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter line-break phase | Must change: the FMT-BREAK-022 judgment for the six constructs, and the `StartsOwnLine` decision for row 16 |
| Other formatter phases | Must stay. Indentation and the switch-case brace phase lay out the result as they already do for the reference joins |
| `DeclarationTypeNameJoinTests.DeclarationPatternsInsideOtherPatternsJoinTheirDesignation` | Must change: its expected values for `var a`, `var b`, and `var d` contradict FMT-BREAK-022 and FMT-BREAK-056 as merged by #2126; `var c` stays |
| RH5305 code fix | Its code is not involved, but its result changes (row 25), as its own fix requirement demands; it needs a test |
| RH5305 and RH5306 analyzers | Not involved. Formatter output after the change is one element per line and bracket-aligned, so RH5305 does not report it; RH5306 does not report a list pattern with a multi-line inner pattern (P11) |
| `Reihitsu.Core` | Not involved |
| Specs, rule pages | Not involved: FMT-BREAK-022 and FMT-BREAK-056 already state the output |
| CLI | Not involved beyond the formatter |

## Refuse option

**Refuse: keep today's output.** This contradicts FMT-BREAK-022 and FMT-BREAK-056 and the maintainer's answer 2.2 recorded in #2126's run note. The lead could not take it alone: it is an output question that reverses an answer. It costs no production lines. The class is rare, but the spec already decides it, so being rare does not license leaving it as written.

**Leave the construct as written.** That would keep the type and the name on separate lines inside such a construct. This contradicts FMT-BREAK-056 ("the one owner of these gaps wherever they stand") and is not cheaper.

**Declare the shape unsupported** (span: from the last token of the declaration's type through the first token of what it declares, when the gap holds a line break and stands inside one of the six FMT-BREAK-022 constructs). It would delete no special case, because the head join stays needed everywhere else. Under *Special cases do not grow the source*, "a shape that deletes nothing is not declared". It would also refuse whole files for a shape that is legal and readable. Not recommended, and not worth escalation 10.

**Requested change.** Its cost depends on the implementation, which is not mine to propose. Constraint from the evidence: the rows under *must stay* (accessor list, split fields, `var⏎d = new D {…}`, list and conditional judged as the line they become) are why the head join runs early. They are pinned, and a change must keep them.

**Simpler option:** none found. `rg` found no `Reihitsu.Core` helper that decides FMT-BREAK-022's "spans several lines as written". The decision lives in the formatter's `LineBreakTriviaUtilities.SpansMultipleLines`, `LineBreakInitializerRewriter`, and `PatternLineStartUtilities`.

## Output questions

_None._ Every cell's output is demanded by unchanged requirements: FMT-BREAK-022 (both bullets, the `case` exception, the property-pattern brace), FMT-BREAK-056, FMT-BREAK-017 (row 21), FMT-BREAK-018 (rows 10 and 11), FMT-BREAK-013 (rows 8 and 9), and FMT-SWITCH-004 (section braces in rows 22 and 23).

The lead may still want to note that answer 2.2 named only "a collection or list pattern". The class also covers the property pattern clause, positional pattern clause, parenthesized pattern, and complex element initializer. That is not an open reading: FMT-BREAK-056 says "A construct FMT-BREAK-022 decides around the declaration", and FMT-BREAK-022's bullet applies to all six constructs. Rows 15–24 bring visible changes the issue does not show, such as a property pattern's brace moving below `is` and a `case` section gaining braces. Each one is demanded by those unchanged requirements.

## Internal choices

- **Tests to cover.** The test implementer should cover the class by construct (collection, list, property clause with and without a type, positional clause, parenthesized pattern, complex element initializer). For parents, at least one row each for argument (one and two arguments), conditional (around it and inside it), nested collection, `case` label, switch arm, pattern chain, and the RH5305 fix. This is better than one test per row of the table. Recommended: group by construct, and take expected values from the reference layouts, not from the issue's illustrative indentation.

## Issue goals

The issue is `agent-filed`.
- **"Done when: Both inputs end one element per line …"** Widen it to the class: all six FMT-BREAK-022 constructs and the parents above. Also update the existing test `DeclarationPatternsInsideOtherPatternsJoinTheirDesignation`. This changes visible output beyond the two inputs, but every change is demanded by unchanged requirements, so nothing is in question.
- **"Required output"**: the indentation is illustrative, as the issue says. The real layout hangs from the bracket (FMT-INDENT-025): `int[] a = [` with the elements four columns right of the `[`. Expected values must come from the formatter's layout for a sibling join, not from the issue text.
- **"Affected"** names a suspected cause. The order it describes matches the code, but it prescribes nothing that binds, and the cause covers patterns and the complex element initializer as well, not only the two named constructs.

## Architecture findings

_None._ No two components own the decision, and no component predicts another's: one rewriter decides FMT-BREAK-022 (with `PatternLineStartUtilities` reading the same condition after it). What breaks is that the "as written" judgment is upheld only by the order of rewriters, and the one join ordered before it is the declaration-head join. This is a defect of the run's own issue, recorded here so the auditor can check that the change adds no copy of the FMT-BREAK-022 condition and no prediction of a join.

## Follow-up candidates

- **Out of scope; for the lead to decide.** A `/** */` comment at the end of the type's line inside a declaration expression (`Ov(out int /** d */⏎z)`) is moved onto its own line and gets a blank line in front of it (`/tmp/skep5/T.cs`, `a4`). This happens with or without the collection around it: `int a = Ov(out int /** d */⏎z);` gives the same (`/tmp/skep10/S.cs`). The earlier run's note (`squad/notes/2026-12-06-decl-type-name-join.md`) records a similar quirk, "blank line before an own-line comment in a declaration head", as consciously dropped rather than filed. A documentation comment inside an expression is a rare shape, so I would not file it unless the lead sees a difference from that decision.
