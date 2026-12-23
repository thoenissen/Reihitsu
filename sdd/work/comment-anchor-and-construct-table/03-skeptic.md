Role: skeptic
Commit: 6ec6315
Verdict: #1097: output question (one; otherwise proceed); #1098: output question (one; otherwise proceed after the spec amendments under *Internal choices*)

"The prototype" is the spec author's throwaway clone, which this role ran and did not change. Its results show where the draft's text leaves an output open or a pass is not final; no test may take an expected value from it (FC-035). "Main" is this branch, whose `src/` equals `dedcf31`. `origin/main` has moved on to `cfbcf32`; none of its changes touches a file of this run apart from `sdd/specs/formatter/pipeline.md` and `sdd/specs/requirement-ids.txt`.

Commands: `scripts/apply-fix.sh --diagnostics-only`, `scripts/apply-fix.sh RH5206`, `scripts/format.sh --force` (two passes on main, three on the prototype), `scripts/compile-fixture.sh`. Unless a line says otherwise, every fixture compiled, and LF and CRLF agree. `/*c*/` marks the comment; `⏎` a line break. `Use` takes `params object[]`; `P` has `Next`, `B()`, an indexer; `Get<T>(T)` returns its argument.

## thoenissen/Reihitsu#1097

### Premise

Real. A `dotnet build` runs the region rules on every file, so every input is reached. RH5038 on main reports `a.B() /*c*/ .Next` and `a.B() /*c*/ !?.Next`, and does not report `a.B()! /*c*/ ?[0]` or `o /*c*/ as D`. Main gives like positions different verdicts: `a?[0] /*c*/ .B()` is not reported, `a?[0] /*c*/ .Next` is. The difference comes from `FluentChainAnalysisHelper.IsLaterChainLink`, which counts invoked links, every conditional access, and every null-forgiving operator, and from `CommentPositionUtilities.IsBinaryOperator`, which accepts every `BinaryExpressionSyntax`, `is` and `as` included.

### Mechanism and candidates

_N/A_ (behavior change). The dispatch is `CommentRegionAnalyzerBase.IsMisplaced` → `CommentPositionUtilities.IsValidInsideRegion`, and `RH5049…Analyzer.IsMisplaced` → `IsBinaryOperator`. Candidates come from `token.Parent`: `MemberAccessExpressionSyntax` (`.`, `->`), `ConditionalAccessExpressionSyntax`, `MemberBindingExpressionSyntax`, `ElementBindingExpressionSyntax`, `PostfixUnaryExpressionSyntax` (`!`, `++`, `--`), `QualifiedNameSyntax`, `AliasQualifiedNameSyntax`, `BinaryExpressionSyntax`, `IsPatternExpressionSyntax`.

### Breaking inputs

Failure classes that reach the change: FC-002 (the qualifier "directly before a link"), FC-003, FC-015 (three chain models: SHARED-CHAIN-001, `IsLaterChainLink`, the new one), FC-016, FC-031 (summaries of `IsValidInsideRegion`, `IsBinaryOperator`, `IsLaterChainLink`), FC-046. FC-013 does not apply: the region rules report comments, which the formatter keeps.

Chain, RH5038, each `Use(…)`. The new verdict is the one SHARED-COMMENT-009 gives; "changes" compares with main.

| Input | Verdict | Changes | Existing test |
|---|---|---|---|
| `a?[0] /*c*/ .B()` | reported | yes, **not in the change doc** | none found |
| `a?[0] /*c*/ .Next` | reported | no | none found |
| `a?[0]?.B() /*c*/ .Next`, `a?.B() /*c*/ .Next` | valid | yes | none found |
| `a?.Next /*c*/ .B()`, `a.Next?[0] /*c*/ .B()`, `a?.Next?[0] /*c*/ ?.Next` | valid | no | none found |
| `a.Next[0] /*c*/ .B()`, `a.B().Next![0] /*c*/ .Next` | valid | yes | none found |
| `a[0] /*c*/ .B()`, `arr[a.B().Q] /*c*/ .Next` (link only in the index) | reported | no | none found |
| `(a.B()) /*c*/ .Next`, `(a?.B()) /*c*/ .Next` | reported | no | none found |
| `(a.B()).Next /*c*/ .B()` | valid | yes | none found |
| `a /*c*/ !.B()`, `a /*c*/ !?.B()`, `a? /*c*/ .B()` | reported | no | none found |
| `a?.Next /*c*/ !?.B()` | valid | yes | none found |
| `a.B()! /*c*/ ?[0]` | reported | yes | none found |
| `a.B() /*c*/ ![0]`, `a.B() /*c*/ !?[0]`, `a.B() /*c*/ !`, `a.B().G /*c*/ <int>()`, `a.B().B /*c*/ ()`, `a.B(). /*c*/ Next` | reported | no | none found |
| `a.Next /*c*/ ++` with no link behind it | reported | no | none found |
| `this /*c*/ .B()`, `base /*c*/ .B()`, `int /*c*/ .Parse("1")`, `new P() /*c*/ .B()`, `global::N /*c*/ .P.Make()` | reported | no | none found |
| `N.P /*c*/ .Make()`, `N.P.Inst /*c*/ .B()`, `N.Color /*c*/ .Red`, `nameof(System.Text /*c*/ .StringBuilder)` (a namespace or type prefix counts as a link: "any link", syntax only) | valid | yes, **not in the change doc** | none found |
| `new N /*c*/ .P()`, `typeof(System.Text /*c*/ .StringBuilder)`, `o is N.Color /*c*/ .Red` (`QualifiedNameSyntax`) | reported | no | none found |
| `o is not N.Color /*c*/ .Red`, `o is null or N.Color /*c*/ .Red` | **output question 1** | | none found |
| `f ? a.B() /*c*/ .Next : a /*c*/ .B()`, `items.Select(x => a.B() /*c*/ .Next)` | valid; reported; valid | yes; no; yes | none found |

`is` and `as`, RH5049: behind `is` in front of `string`, `string s`, `null`, `Color.Red`, `{ }`, `Point { }`, `[1]`, `(int or long)`, `> 1`, `not null`; behind `as`; not behind the `not` of `is not`, nor behind `or`. Existing: `VerifyCommentAfterTypeTestIsKeywordIsReported`, `VerifyCommentAfterAsOperatorIsReported`; the rest none found. Before them, a region rule (RH5039 as well): `o /*c*/ is string`, `is not null`, `is Point { }`, `as D`.

Existing tests that assert the old verdict, found by running the test classes of RH5035, RH5038, RH5039, RH5043, RH5044, RH5046 to RH5049, RH5206, RH5401, and RH5419 on the prototype (Debug; 16 of 574 fail, all of them named in this handover): `VerifyCommentBeforeMemberAccessThatIsNotCalledIsReported`, `VerifyCommentBeforeNullForgivingConditionalLinkInArgumentIsReported`, `VerifyCommentBeforePropertyAfterCallInArgumentIsReported`, `VerifyCommentBeforeSecondPrefixLinkInArgumentIsReported`, `VerifyNoDiagnosticForCommentBeforeConditionalElementAccessInArgument`, `VerifyNoDiagnosticForCommentBeforeTypeTest`, `VerifyNoDiagnosticForCommentBeforeTypeTestInHeader`, `VerifyNoDiagnosticForCommentBeforeAsOperator`, and RH5049's `VerifyNoDiagnosticForCommentAfterPatternIsKeyword`. The issue names two of these nine.

Matrix *Cost on the analyzer path* (FC-046): the search for an anchor runs once per comment. Cells: a long chain with a comment before every link; a deeply nested right-hand side of conditional accesses (`a?.B?.C?.…`) with a comment in front of each `?.`; the small input. None found.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Region rules (RH5035, RH5038, RH5039, RH5043, RH5044, RH5046, RH5047) | must change; checked on RH5035, RH5039, RH5043, RH5044 and RH5047 as well: same verdicts |
| RH5049 | must change |
| RH5048 | must stay (SHARED-CHAIN-001; `IsLaterChainLink` keeps or loses its callers accordingly) |
| Formatter, precheck | must stay; FMT-UNSUP-011 is reworded only |
| Code fixes, Fix All | not involved: none of these rules has a fix |
| `Reihitsu.Core` | not involved |
| Rule pages | RH5049 only (question of `02-spec-author.md`) |

### Refuse option

Refusing means specifying main's behavior, which costs no production line; the maintainer rejected it for these cases. The requested change is analyzer code, outside *Special cases do not grow the source*. The shape is rare (a comment there already violates RH5038 or its siblings), and declaring it unsupported is no option, because the formatter needs no special case for it. Simpler option for `is`/`as`: exclude the two kinds in `IsBinaryOperator` and let RH5049 ask for them itself. No helper in `Reihitsu.Core` makes the anchor decision.

### Output questions

**1 · RH5038 · Comments must not be placed inside an argument list — a comment inside a dotted name behind `is`**

The same answer applies to RH5035, RH5039, RH5043, RH5044, RH5046, and RH5047; the list is complete.

Input, with `enum Color { Red, Blue }` in the namespace `Shapes`:

```csharp
Use(o is Shapes.Color
    // after is
    .Red);
Use(o is not Shapes.Color
    // after not
    .Red);
Use(o is null or Shapes.Color
    // after or
    .Red);
```

Before (`main`): all three are reported.

After, A (recommended): all three are reported, as today. A dotted name anywhere in a pattern is a name, not a chain.

After, B: only `// after is` is reported; `// after not` and `// after or` are not, because the parser reads the name there as a chain with the link `.Color` in front of the comment.

In both options, the same comment in `Use(Shapes.Color` / comment / `.Red)` is no longer reported, because `.Color` is a link in front of it, and the comment in `typeof(System.Text` / comment / `.StringBuilder)` and in `new System.Text` / comment / `.StringBuilder()` stays reported, because a type's name is no chain.

Why A: whether the name behind `is`, `not`, or `or` is a type or a constant cannot be seen there, so every form gets one verdict, as was decided for `is` itself.

(The draft's text, "a link is a member access", gives B. The run showed B on the prototype and three reports on main.)

### Internal choices

- **State which dots are links (question 12).** SHARED-COMMENT-009 defines a link as "a member access or a member binding" but not the other side: the `.` or `::` of a type's or namespace's name in `new`, `typeof`, a cast, a type argument, or behind `is` is none, while the dots of a namespace in front of a static call or an enum member are links. Without the sentence a reader cannot derive `N.P /*c*/ .Make()` (valid) or `new N /*c*/ .P()` (reported). Recommendation: state it by the cause — a name in a type position is no chain — together with the answer to question 1.
- **Rows for the change doc.** Section 1 lists neither `a?[0] /*c*/ .B()` (new report) nor a namespace or type prefix (`System.Math /*c*/ .Abs(1)`, no longer reported). Both follow the issue's "any link" and "an element access is no link". Recommendation: add both, so no changed test value is undecided.
- RH5048 and the region rules both report `Use(a⏎/*c*/⏎.B())`; decision 1 in `00-lead.md` is right (SHARED-COMMENT-003).

### Issue goals

- "RH5048 keeps reporting …, so the two rules do not report the same comment": drop the conclusion (decision 1). No visible output changes.
- "The pinned tests … flip": incomplete; nine tests change, listed above. No visible output changes.
- "Every example above gets the decided verdict": keep.

### Architecture findings

_None._ That the comment rules hold a chain model of their own is the maintainer's decision; the spec states why it differs from SHARED-CHAIN-001.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1098

### Premise

Real for the analyzer (a build reports) and the formatter (whole-document formatting, the CLI, and code fixes reach the joins). On main, RH5038 does not report `new /*c*/ { A = 1 }` in `Use(…)`, and `Use(new[]⏎{ 1 })` keeps its line break. The cause is `SyntaxIndentationUtilities.IsOwningConstruct`, which returns true for every token of an initializer's, a switch expression's, or a pattern's node, whether or not the token stands between the delimiters. No file of this repository's `src/` or of `thoenissen/Scruffy` holds one of the four joined shapes (searched with `rg`), so the formatter part changes nothing in the corpus.

### Mechanism and candidates

_N/A_ (behavior change). Dispatch: the switch in `IsOwningConstruct` with `GetIndentingScopeRange`; its three consumers `CommentPositionUtilities.IsOwnedByNestedConstruct`, `ListElementInteriorUtilities.FindOwningConstruct`/`LiesInListElement`, and `LineStartOwners`; and the rewriter order in `LineBreakPhase`.

### Breaking inputs

Failure classes that reach the change: FC-010, FC-015, FC-016, FC-027, FC-028, FC-003, FC-004/005/019/020/021 (joins across trivia), FC-031 (summaries of `IsOwningConstruct`, `ListElementInteriorUtilities`, `ListElementInteriorJoinRewriter`), FC-046. FC-013 was checked: on the settled output of 172 fixtures, RH5101, RH5102, RH5106, RH5111, RH5112, RH5201, RH5203 to RH5206, and RH5301 to RH5308 report nothing.

**Defect 1 — an array initializer's brace and the line breaks a later rewriter removes (FC-010, FC-015).** `ListElementInteriorJoinRewriter` runs before `LineBreakListRewriter`, `ChainLineBreakRewriter`, and `ArrayInitializerBraceLineBreakRewriter`. Judged on the lines the initializer has at that point, the brace is not joined in the first pass and is joined in the second. The prototype does that; the draft does not. FMT-BREAK-046 and FMT-BREAK-063 (first bullet) judge the initializer, and the list around it, on the lines the joins leave, so one pass has to give the last column:

| Input | Prototype, pass 1 → pass 2 | Demanded in one pass |
|---|---|---|
| `Use(new object[]⏎{ Get(⏎a) });` | brace kept → joined, **fails** | `Use(new object[] { Get(a) });` |
| `Use(new object[]⏎{ Get(value:⏎a) });` | **fails** | `Use(new object[] { Get(value: a) });` |
| `Use(new object[]⏎{ Get(Get(⏎a)) });` | **fails** | `Use(new object[] { Get(Get(a)) });` |
| `Use(new[]⏎{ items⏎.Length });` | **fails** | `Use(new[] { items.Length });` |
| `Use(new object[]⏎{ items[⏎0] });` | **fails** | `Use(new object[] { items[0] });` |
| `Use(new object[]⏎{ Get<⏎int>(a) });` | **fails** | `Use(new object[] { Get<int>(a) });` |
| `Use(new object[]⏎{ Get(⏎a) }, b);` | **fails**, and pass 2 still leaves `b` on its own line | `Use(new object[] { Get(a) }, b);` |
| `(long)⏎a`, `items⏎[0]`, `Get(a⏎)` inside the braces | holds | joined |
| `{ 1,⏎2 }`, `{ 1⏎, 2 }`, `{ a⏎+ b }`, `{ f⏎? 1 : 2 }`, `{ (⏎a) }`, `{ [⏎1] }`, `{ $"{⏎a}" }`, `{⏎1 }`, `{ 1⏎}`, a string or comment over several lines, `{ new D { A = 1 } }`, `{ () => { } }`, two rows on two lines | holds: the brace keeps its own line | unchanged from main |

Main already gives the demanded results when the brace is written on the line: `Use(new object[] { Get(⏎a) }, b);` becomes `Use(new object[] { Get(a) }, b);`, for all six kinds of inner break. A property pattern does not have this defect: FMT-BREAK-022 and FMT-BREAK-063 (second bullet) count the removed line break, so `{ Length:⏎1 }` keeps its own lines (checked, stable).

**Defect 2 — a node-level root whose construct stands inside a list element (FC-028).** The RH5206 fix formats the switch expression itself. FMT-PIPE-024, row *List element*, denies the fact when a switch expression stands "between the root and that element", and `LiesInListElement` asks the table about the root without a token. So the fix keeps the line break that the document loses:

```csharp
Use(o
    switch {
        _ => 1 });
```

`apply-fix.sh RH5206` on the prototype gives `Use(o⏎switch⏎{ …`, and formatting the same file gives `Use(o switch⏎{ …`. RH5206-003, unchanged, demands the formatter's layout in place. Members that fail alike: the root is the switch expression (RH5206), with a break in front of `switch`, in `checked⏎(a) switch {`, in `new[]⏎{ a } switch {`, and in `new D { … }⏎switch {`; a switch expression that is the governing expression of another. A root that stands in front of a construct's delimiter is denied the fact as well: `Use((a == 1 &&⏎(checked⏎(b) == 2)) switch { … })` through the RH5302 fix and `Use((f ? checked⏎(a)⏎: 2) switch { … })` through the RH5308 fix keep the break behind `checked`, and formatting the file joins it. Holds: a root that is an array creation, whose node is not in the table; a root between the delimiters, which must stay denied.

Existing tests: the 13360 formatter tests all pass on the prototype, so **no existing test pins the four shapes, defect 1, or defect 2**.

Formatter candidates beyond the draft's examples (none found for any of them):

- In front of `switch`: `Get(a)⏎switch`, `(a, b)⏎switch`, `Value(a,⏎b)⏎switch`, `new D⏎{ … }⏎switch` and `new[]⏎{⏎1⏎}⏎switch` (become `} switch`), `o switch { … }⏎switch { … }`, `(⏎a) switch`, `checked(⏎a) switch`, `default⏎(int) switch`, `sizeof⏎(int) switch`; in an index (`items[o⏎switch …]`), a cast in parentheses, a branch of a conditional, a lambda's expression body, a nested argument, an argument inside a query clause, and `with(capacity: a⏎switch …)` of a collection expression.
- In front of a one-line pattern: behind a qualified, generic, or array type, `not string⏎{ … }`, `Point(1, 2)⏎{ … }`, on both sides of `or`, in front of a designation, and in a `when` clause's argument.
- In front of a one-line array initializer: `new int[0]⏎{ }`, `{ 1, }`, `new int⏎[]⏎{ 1 }`, `stackalloc int[]⏎{ 1 }`, `new int[,]⏎{ { 1 }, { 2 } }`, `items ?? new[]⏎{ 1 }`, both branches of a conditional, the source of a query, a member chain behind `}`, an attribute argument (`[A(new[]⏎{ 1 })]`, `[A(X = new[]⏎{ 1 })]`), and an argument inside an anonymous object's member.
- The other side, which must stay: `_ => o⏎switch { … }` in an arm, `A = o⏎switch { … }` and `A = new[]⏎{ 1 }` in an initializer, `select i⏎switch { … }`, `return x⏎switch { … }` in a lambda's block, `if (o is string⏎{ Length: 1 })`.
- A joined line over the maximum length: `Use(o is string⏎{ Length: 1000000000 or … })`, whose line with the pattern is 148 characters long, becomes one element per line (stable), because the joins look at no length and the wrap by width follows.

Matrix *Trivia in a gap*, for the gap in front of `switch`, of a one-line property pattern, and of a one-line array initializer, each cell with the line break kept: a trailing `//`, a trailing `/* */`, a `/* */` that starts the token's line, a `//` and a `/** */` on a line of their own, `#pragma`, `#if`/`#endif`, and `#if false` with disabled text. Checked on the prototype: all keep the line and the column of main, except the cell "`/* */` behind the joined token" (`o⏎switch /* c */⏎{`), where only the gap in front of `switch` is joined, as FMT-BREAK-015 states. A blank line in the gap goes with the join (`o⏎⏎switch`). None found, apart from the generic `InteriorWrapHeldBy…` tests of `ListElementInteriorJoinTests`.

Matrix *Cost on the analyzer path*: `IsOwningConstruct` runs per comment and per token; a check of whether a brace's construct stands on one line must not re-read the text of every enclosing construct. Cells: many array rows, deeply nested one-line patterns, deeply nested array creations.

Analyzer candidates, RH5038, reported now and not on main: `q with /*c*/ { X = 1 }`, `new List<int> /*c*/ { 1 }`, `new List<int>() /*c*/ { 1 }`, `delegate /*c*/ { }`, `delegate () /*c*/ { }`, `(a + /*c*/ b) switch { … }`, `o switch /*c*/ { … } switch /*c*/ { … }`, `o is /*c*/ { }`, `is not /*c*/ { }`, `and /*c*/ { }`, `or /*c*/ Point { }`, `[1] /*c*/ name`, `o is N /*c*/ .Point { }`, `o is List< /*c*/ int> { }`, `from i in new[] /*c*/ { 1 } select i`, `(1, /*c*/ new { … })`, `x => /*c*/ { … }`.
Not reported, before and after: `{ /*c*/ }` of a block and of an empty initializer or switch, `o.ToString() /*c*/ .Length switch { … }` (an anchored link, SHARED-COMMENT-009), `(a /*c*/ + b) switch { … }` (SHARED-COMMENT-008), `new Dictionary<int, int> { { 1, /*c*/ 2 } }`, `L = /*c*/ { 1 }` in an initializer, `items is [1, .. /*c*/ [2]]`, `Point { X /*c*/ : 1 }`, `$"{ /*c*/ a /*c*/ }"`, `select new /*c*/ { … }`, `join j in items /*c*/ on …`.
Reported before and after: `new /*c*/ int[] { 1 }`, `() => { } /*c*/` in front of `)`, `() /*c*/ => { }`, `Math.Max(1, /*c*/ 2) switch { … }`, `new D { A = 1 } /*c*/ .A`.
The same verdicts were run for RH5035 (an attribute argument inside a parameter list), RH5039 (`if`, `while`, `foreach`, `lock`, `for`), RH5043, RH5044, and RH5047.

Existing tests that assert the old verdict: `VerifyNoDiagnosticForCommentBeforeLambdaBlock`, `VerifyNoDiagnosticForCommentBeforeLambdaBlockInHeader`, `VerifyNoDiagnosticForCommentBeforeSwitchKeyword`, `VerifyNoDiagnosticForCommentBetweenNewAndAnonymousObjectBraces`, `VerifyNoDiagnosticForCommentBeforeCollectionInitializer`, `VerifyNoDiagnosticForCommentBeforeRecursivePatternBraces`, `VerifyNoDiagnosticForCommentBeforeParenthesizedPattern`.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Seven region rules | must change |
| `LineBreakPhase`, list-element join | must change |
| Node-level fact *List element* (FMT-PIPE-024) | must change; missing in the draft |
| `IndentationPhase` (FMT-INDENT-013) | must stay (decision 2) |
| Code fixes that format | their code stays; their results change through the formatter, RH5206 included |
| `Reihitsu.Core` table | must change or gain a second question, since FMT-INDENT-013 keeps the wide one |
| `sdd/formatter-architecture.md` | must be checked: the `LineBreakPhase` row names the join of wraps inside list elements |
| Rule pages of the region rules | must stay: RH5038's "a comment inside the block body of a lambda argument is not reported" remains true |

### Refuse option

- **Leave the formatter as it is**: no production line, against the join plus defects 1 and 2. The shapes have no corpus hit. The maintainer rejected it (4B), so it is not open.
- **Leave only the array initializer's brace as written**: removes defect 1. It is narrower than answer 4A, which shows `new[]⏎{ 1 }` joined, so it would need a new answer. It is not needed: main already judges an array whose brace stands on the line correctly, list around it included, and puts the brace of a multi-line one back on its own line.
- **Withhold the join only for an initializer with a line break inside as written**: no option; the next pass joins it (FMT-PIPE-004).
- Declaring a shape unsupported: no option; it would delete no special case and refuse ordinary code.

### Output questions

**2 · Formatter output — a line break between a string over several lines and `switch`, inside an argument**

Input:

```csharp
Use("""
    a
    """
    switch
    {
        _ => 1
    });
Use(@"a
b"
    switch
    {
        _ => 1
    });
```

Before (`main`): unchanged.

After, A (recommended):

```csharp
Use("""
    a
    """ switch
    {
        _ => 1
    });
Use(@"a
b" switch
    {
        _ => 1
    });
```

After, B: unchanged, as on `main`.

The same answer applies to every string over several lines — verbatim, raw, and interpolated ones; the list is complete. In both options, a line break behind a closing brace is joined (`}` / `switch` becomes `} switch`), a line break in front of such a string, as in `value:` / `"""`, stays, and the string's own lines do not change.

Why A: the line break in front of `switch` structures nothing here either, and a string that ends on that line does not differ from a `}` that does.

(Answer 4A names no such exception, while FMT-BREAK-015 lists "multi-line literals" among the gaps it does not join without saying whether that covers the gap behind one. On the prototype, `$@"a{a}⏎b"⏎switch` is joined, and `@"a⏎b"⏎switch`, `"""…"""⏎switch`, and `$"""…"""⏎switch` are not.)

### Internal choices

- **FMT-PIPE-024 has to follow.** Its row *List element* still states the wide table; FMT-BREAK-015 and RH5206-003 demand the join there, for the RH5302 and RH5308 fixes too. Recommendation: state the fact with the boundary of SHARED-COMMENT-006 — no construct between the root and the element holds the root between its delimiters, and the root's own construct does not count, since the tokens inside the root decide for themselves. Add an RH5206 example to section 6 of the change doc. Alternative: leave the fix's result different from the document's, against RH5206-003.
- **FMT-BREAK-015 has to say on which lines a brace is judged.** "Stands on one line (FMT-BREAK-046)" is right for an array initializer only when read with FMT-BREAK-063. Recommendation: say that an array initializer is judged on the lines the other requirements leave and a property pattern on the lines it is written on, with `new object[]⏎{ Get(⏎a) }` as an example. No output changes by it: both follow from unchanged requirements.
- **Who decides the array brace (question 10).** A judgment in the join would predict `LineBreakListRewriter`, `ChainLineBreakRewriter`, and `ArrayInitializerBraceLineBreakRewriter`. Recommendation: the shape that reads the later rewriter's result instead — FMT-BREAK-046's owner already places the brace of a multi-line initializer. The property pattern needs no prediction: `LineBreakInitializerRewriter` runs before the join.
- **Two boundaries, one table.** Decision 2 leaves two answers to "which construct owns this line" (FC-015). Recommendation: one list of the constructs and their delimiters, with the wide question for FMT-INDENT-013 derived from it, not a second list. FMT-INDENT-013's text, "a line inside a construct that lays out its own lines", now reads like SHARED-COMMENT-006's narrow boundary; it needs a clause saying it counts the construct's tokens from `switch`, or from the first token of the type or of the governing expression, on.
- **Boundaries stated as lists (question 12).** SHARED-COMMENT-006 states its cause, and its list matches the dispatch code. FMT-BREAK-015 states the brace exception by its cause too; the `(` of a parenthesized pattern over several lines is missing in its owners, but no gap in front of it reaches this rule (behind `is`, `not`, `and`, and `or` it is FMT-BREAK-017's, FMT-BREAK-022's, or FMT-BREAK-041's). No output changes.
- **Rows for the change doc:** `} switch`, two switch expressions behind each other, a joined line that the wrap by width then breaks, and the results of the RH5206, RH5302, and RH5308 fixes on such code. Each follows answer 4A or an unchanged requirement; the lead records them next to the answer.
- Decisions 4, 5, and 6 of `00-lead.md` were checked and hold.

### Issue goals

- "Analyzer and formatter use the same, narrowed table": keep for the two surfaces named; FMT-INDENT-013 keeps the wide boundary (decision 2). No visible output changes against main.
- "In front of one of its elements": replaced by answer 1A.
- "Every example has a regression test": keep.

### Architecture findings

- **The list-element join and `ArrayInitializerBraceLineBreakRewriter` would both own the brace of an array initializer** (defect 1). Input: `Use(new object[]⏎{ Get(⏎a) }, b);`. The deferred entry `squad/deferred/list-line-judgment-replays-later-rewriters.md` names the same kind of prediction in `LineBreakListRewriter`, which this change would extend. The class is rare (no corpus hit), but refusing it changes answer 4A.
- **The list-element fact and the join decide the same boundary in two places** (defect 2): `ListElementInteriorUtilities.LiesInListElement` without a token, `FindOwningConstruct` with one.

### Follow-up candidates

- **RH5206, two switch expressions behind each other on one line.** The fix is offered and lays out only the inner one; the diagnostic on the outer one stays, and applying the fix again changes nothing (FC-009). `return o switch { _ => 1 } switch { _ => 2 };` → `apply-fix.sh RH5206` on main: `no-progress (2 iteration(s))`, LF and CRLF. Reached by the RH5206 fix; formatting the document lays out both. It damages no user code; no corpus hit in `src/` or Scruffy. RH5206-003, unchanged, decides the output, so it carries no question.

## Whole run

- #1097 and #1098 meet in one input each way: `o.ToString() /*c*/ .Length switch { … }` stays valid through the anchor, and `items /*c*/ .Length switch { … }` is reported. Both need a test, since narrowing the construct without the new anchor would report the first or the reverse.
- The two open questions change no example the draft already gives. Both block the tests of their own case only.
- The prompt carried no intended fix or verdict. `02-spec-author.md` describes a prototype; its results were used as observations of the draft, not as expected values.
