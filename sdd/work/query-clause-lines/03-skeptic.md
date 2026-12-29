Role: skeptic
Commit: 8b2022d1
Verdict: output question

The change itself can proceed as answered. One contradiction in the draft gives two outputs for the same input (output question 10), one escalation 10 was dropped on the way (question 11), one spec the change needs is not in the diff (finding 1), and one bullet states an exception too widely (finding 2). No prompt or handover text carried a hoped-for verdict.

## Premise

**Real, and reached by the CLI and whole-document formatting.** No phase of `LineBreakPhase` writes a line break between two clauses. `JoinedGapUtilities.IsQueryKeywordGap` decides only gaps inside one clause, and `WidthConstruct` knows only the `orderby` clause. `00-lead.md` and `01-spec-author.md` ran the issue's example; I did not repeat it. The issue's reason (FMT-BREAK-048 keeps the keyword on its neighbour's line) is wrong between two clauses, where no requirement decided anything; the change doc says so.

**How much it matters.** RH3007 reports every query, so every input of this run is rare in the sense of `sdd/policy.md`, *Special cases do not grow the source*. `src/` holds no query, and `01-spec-author.md` found none in Scruffy. The change rests on the maintainer's answers 1A to 6B, not on frequency. One consequence: the withheld fixes of RH5401 and RH5419 are withholding for a rare class, demanded by the unchanged RH5401-004 and RH5419-004, so they are not a question.

**What I checked of the draft:**

- 85 positions of a query (the list under *Breaking inputs*), each written with a line break in front of every clause: today's formatter keeps one clause per line in all of them, a second run changes nothing, and every fixture but one compiles (`s_awaitin`, CS1061, a mistake in my fixture). So outside a tuple and a `for` header the new layout is stable under today's phases.
- All 49 rules RH51xx to RH54xx with `scripts/apply-fix.sh --diagnostics-only` on that output, LF and CRLF: 0 diagnostics. FC-013 holds.

## Findings in the spec diff

**1. FMT-BREAK-106 needs a node-level fact that FMT-PIPE-024 forbids.** FMT-BREAK-106 says "a code fix that formats a node inside such a string follows it too". FMT-PIPE-024 is unchanged and lists the facts the entry points give the phases "and no other"; none says that the root stands inside an interpolated string, and `RootConstructs` has no such flag. Without it, a root inside a hole gets one clause per line, against answer 5A. Callers reach it: the fixes of RH3004, RH5201, and RH5302 are offered inside a hole. Run today with `scripts/apply-fix.sh`, both endings:

RH5302, input and today's result, which FMT-BREAK-106 has to keep:
```csharp
var a = $"{(from x in xs where x > 0 select x).Any() && b &&
    xs.Any()} items";
```
```csharp
var a = $"{(from x in xs where x > 0 select x).Any() && b
           && xs.Any()} items";
```
RH3004, input and today's result:
```csharp
var a = $"{F(delegate(int i) { return (from x in xs where x > i select x).Count(); })} items";
```
```csharp
var a = $"{F((int i) => (from x in xs where x > i select x).Count())} items";
```
RH5201, input and today's result:
```csharp
var a = $"{(from x in xs where x > 0 select x).Skip(1)
    .Take(1).Skip(1)
        .Count()} items";
```
```csharp
var a = $"{(from x in xs where x > 0 select x).Skip(1)
                                              .Take(1)
                                              .Skip(1)
                                              .Count()} items";
```
Needed: a row in FMT-PIPE-024's table (target and context, as for the other construct facts; none for `FormatNode`), its reading in the list below the table, and FMT-PIPE-024 in the change doc's *Affected requirements*. Nothing visible is in question: FMT-BREAK-106 and 5A give the output.

**2. "Except in a `for` header and in a tuple" is wider than its cause.** The cause is the set of gaps whose line break FMT-BREAK-099 and FMT-BREAK-100 join. Two kinds of gap inside a header or a tuple are not in it: a gap that holds a comment, a directive, or disabled text (FMT-BREAK-001), and every gap between the braces of a block, an initializer, or a switch expression (*Code between braces*). Affected texts: FMT-BREAK-104, *A gap that holds a line break* ("there the blank lines are removed"); FMT-BREAK-106, *A string inside a tuple or a `for` header* ("at any depth ... so the query of such a string stands on one line"); the sentence in section 8 of the change doc and the second follow-up decision. Unchanged requirements give one output, so this is a restatement. Today, already in the new layout apart from the first two tuples' `select`, which then starts its own line:
```csharp
var a = (from x in xs

         // c
         where x > 0 select x,
         1);
var c = (new
         {
             A = from x in xs

                 where x > 0
                 select x
         },
         1);
var d = (F(() =>
           {
               return from x in xs

                      where x > 0
                      select x;
           }),
         1);
var e = (F(() =>
           {
               return $"{(from x in xs
                          where x > 0 select x).Count()} items";
           }),
         1);
```
The blank lines in `a`, `c`, and `d` and the line break in `e` stay.

**3. The list of constructs around the query leaves out the index list.** FMT-BREAK-104's bullet *The constructs around the query* and section 7 of the change doc name six constructs. FMT-BREAK-014 also reads whether an element spans several lines, and its output changes: an author's line breaks between the elements of an index list were joined, and now stay. Unchanged FMT-BREAK-014 demands it ("a line break the phase writes inside the element counts as well"), and RH5307 has the same guard. Input:
```csharp
var a = c[from x in xs select x,
          1];
var b = c[from x in xs select x, 1];
```
Before: both `c[from x in xs select x, 1]`. After:
```csharp
var a = c[from x in xs
          select x,
          1];
var b = c[from x in xs
          select x, 1];
```
(Today's output for the clauses written on their own lines; RH5307 reports neither.) State the bullet by its cause, with the constructs as examples, and add this case to section 7. Not in the change doc either, and visible: the later declarators of one local declaration stay behind the query's last clause, `select x, q2 = 1;`, as written.

**4. The FMT-BREAK-088 bullet on joining a clause again: keep it.** `00-lead.md` asks for its reachability. In a throwaway copy with a log line where the wrap takes the mark from an `orderby` clause, 10,000 generated statements with every clause on its own line, at maximum line length 80, reached that place 952 times, so the code behind it stays needed. In none of them did such a clause end on one line in the finished document. So the step runs, but no output was found that only this sentence decides; the sentence in front of it ("MUST be one whose line, with its orderings joined, is longer than the maximum") already gives every output. No change is needed, and no test can show the join on its own.

## Mechanism and candidates

_N/A_ — behavior change. The cause is well stated: the gap between two clauses of a query's bodies, `QueryBodySyntax` with its `Clauses`, `SelectOrGroup`, and `Continuation.Body`, not a list of keywords. Clause kinds, from `QueryClauseSyntax` and `SelectOrGroupClauseSyntax`: `from` (later ones), `join`, `let`, `where`, `orderby`; `select`, `group`; and the first clause or the `select`/`group` behind a continuation's name.

## Breaking inputs

**Classes that reach the change:** FC-002, FC-003, FC-004, FC-005, FC-010, FC-012, FC-013, FC-016, FC-019, FC-020, FC-021, FC-027, FC-028, FC-030, FC-032, FC-046. "Both sides of a removed token", "Tokens that touch", "Picking the last element", and the ordering, type, and tab matrices do not apply: no token is removed or built, and no element is picked.

**An expected value without a patched copy (FC-035).** Outside a tuple and a `for` header, the expected output of a query on one line is what today's formatter gives for the same input with a line break in front of every clause. Assert it after one pass on the one-line input: that the phase's own rewriters see the new line breaks in the same pass is what can fail (FC-010), since argument lists, index lists, `orderby` clauses, collection expressions, array braces, conditional expressions, and switch-section braces all read them.

**Parents of the handled node.** `Q` is `from x in xs where x > 0 select x`. Every form below was run as described under *Premise*:

| Group | Statements |
|---|---|
| Values | `var a = Q;` `o = Q;` `o ??= Q;` `k += (Q).Count();` `_ = Q;` `return Q;` `throw new Exception(string.Join(",", Q));` `(IEnumerable<int>)(Q)` `(Q)!` `!(Q).Any()` `checked((Q).Sum())` `(Q) ?? ys` |
| Lists | `c.N(Q, 1)` `c.N(a: Q)` `new B(Q, 1)` `: base(Q, 1)` `class E(int[] xs) : B(Q, 1);` `c[Q, 1]` `c[Q]` `await Task.WhenAll(Q)` `c.N(Q, 1).N(2)` |
| Chains | `(Q).Count()` `(Q).Skip(1).Count()` `xs.Skip(1).Concat(Q).ToList()` `(Q)?.ToList()` `(Q).ToArray()[0]` |
| Operators | `(Q).Count() + (Q).Count()` `b && (Q).Any() && k > 1` `(Q).Any() ? 1 : 2` `b ? null : Q` `b ? k > 1 ? Q : null : null` `(Q) is List<int> { Count: 1 }` |
| Initializers | `new List<object> { (Q), 1 }` `new { A = Q, B = 1 }` `["a"] = Q` `{ "a", Q }` `[1, .. Q, 2]` `new[] { (Q).Count(), 1 }` `{ { (Q).Count(), 2 }, { 3, 4 } }` `new int[(Q).Count()]` `new List<int>(Q) { 1, 2 }` |
| Lambdas | `() => Q` `c.P(() => Q, 1)` `c.P(() => { return Q; }, 1)` |
| Statements | `if`, `else`, `while`, `do … while`, `foreach`, `using`, `lock`, `switch`, `case 1 when (Q).Any():`, a switch arm's value and its `when`, `(Q).Count() switch { … }`, a local function `=> Q` |
| Nested queries | in `from`, `join`, `let`, `where`, `orderby`, `select`, and `group`, with and without parentheses, and in `select new { y, Z = Q }` |
| Members | an expression-bodied property, indexer, getter, and method; `{ get { return Q; } }`; a property initializer; `static IEnumerable<int> P = Q, Q2 = null;` |

In a chain outside a `for` header, the links stay on the query's last line (`select x).Skip(1).Count()`), also in a tuple; only in a `for` header they are stacked (FMT-BREAK-099). Both sides need a test.

**Trivia in a gap**, for the gap between two clauses and for the gap in front of a continuation's `into`:

| Cell | Between two clauses | In front of `into` |
|---|---|---|
| none, on one line and on two | example of FMT-BREAK-104 | example of FMT-BREAK-105 |
| `/* c */` on the line; two comments `/* c */ /* d */` | break behind the last one | stays, joined line |
| `/** c */` on the line | FMT-DOC-014 example | none found |
| `// c` at the line's end | example | example |
| a comment on a line of its own, with a blank line above it | stays | stays |
| `#if` with `#endif`; `#if … #else … #endif` around one clause; `#pragma` | first one in an example; the others none found | `#pragma` in an example |
| the same gaps in a tuple and in a `for` header, with and without a comment | none found | none found |
| a comment behind the continuation's name (`into y /* c */ select y`) | none found | not that gap |

A comment over several lines with a clause behind its `*/` is refused already (FMT-UNSUP-026), and a `#region` between clauses too (FMT-UNSUP-023), so neither is a cell.

**Interpolated strings:** `$"`, `$@"`, `$"""`; C# 10 and 11; a query in a hole, in an expression lambda, and in a lambda's block inside a hole; a hole inside a query, a tuple, a header, and a block inside a tuple; a tuple and a `for` header inside a hole (output question 10); the three fixes of finding 1.

**Kept parts:** a query on one line, and one with only an `into` on its own line, in a part of RH5101, RH5102, RH5303, RH5308, RH5403, and in an index list (RH5307 gives `c[from x in xs select x, 1]` for `a` of finding 3 today and must keep doing so).

**Cost (FC-046).** `LongExpressionCostTests` formats 200 queries nested in `orderby` and in `where`; every one of them now breaks at every clause. It pins the cost and has to stay within its bound; also add nesting in `from … in`, which that test does not reach.

**Existing tests.** None pins a line break written between two clauses. These pin the old outputs or stay as they are:

- Changed by the answers: `QueryClauseKeywordJoinTests`, `QueryClauseAlignmentTests` (`into z` on its own line), `ArgumentContinuationLineAlignmentTests.GroupIntoContinuationClausesOfArgumentAreAlignedWithTheQueryStart`, `QueryKeywordSpacingTests` (98 lines with a query on one line), `OrderByClauseLayoutTests`, `WrapByWidth*Tests`, `MemberAccessInsideListElementTests.MemberAccessSplitInQueryClauseLeavesListOnOneLine`, `ArgumentListLineStartTests.ChainArgumentListInQueryClauseLeavesListOnOneLine`, `DocumentationCommentThatDocumentsNothingTests`, and the analyzer tests of RH3202, RH5111, RH5102, and RH5403 as far as their fix formats a whole node.
- Unchanged: `NonVerbatimInterpolationLineBreakTests.QueryExpressionInInterpolationKeepsItsLineInCSharp10` (C# 10; the C# 11 side is none found) and `UnsupportedUnownedGapCommentTests.CommentOutsideTheNewGapsIsSupported` (rows *Between two query clauses* and *In front of the into of a query continuation*; the second one is what question 11 is about).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `LineBreakPhase` | must change: the gaps between two clauses and in front of a continuation's `into` |
| Node-level entry points, FMT-PIPE-024 facts | must change: one fact (finding 1); no entry point predicts a phase's decision |
| Precheck | must stay with question 11 A |
| Wrap by width | must stay; the clauses are no break point, and nothing between two clauses is written by it |
| Switch-case brace, blank-line, spacing, and indentation phases | must stay; they read the new line breaks |
| Code fixes | must stay in code; their results change with the formatter. RH5401 and RH5419 read the formatter's result, so they withhold without a change |
| Analyzers, rule pages, messages | not involved; 0 diagnostics of RH51xx to RH54xx on the new layout |
| `Reihitsu.Core` | not involved; `ConstructDelimiterUtilities` already treats a query body as a construct with its own lines |
| CLI, Playground | their output changes with the formatter; no option or message |

## Refuse option

- **Leave every query as written:** no production line, but it is 1B, which the maintainer rejected.
- **Leave a query in a tuple and a header on one line:** 6A, rejected.
- **Declare the comment, directive, or disabled text in front of a continuation's `into` unsupported:** question 11. The other gaps between two clauses are no option: the phase only breaks there, so a comment costs nothing.
- **A simpler way to the same output:** none. `Reihitsu.Core` has no helper that enumerates a query's clauses; the formatter has one walk over them (`QueryClauseContributor`), and a second copy of it would be a cleanup finding (FC-015).

## Output questions

The numbers continue those of `02-spec-author.md`.

**10 · Formatter · a query in a tuple or a `for` header that itself stands inside an interpolated string**

FMT-BREAK-106 says that no line break between two clauses is removed inside an interpolated string, and FMT-BREAK-100 and FMT-BREAK-099 say that a tuple and a header join every one. The draft decides a string inside a tuple, not a tuple inside a string.

Input:
```csharp
var a = $"{(from x in xs
            where x > 0
            select x, 1)} items";
var b = $"{F(() =>
             {
                 for (var i = (from x in xs
                               select x).Count(); i < 3; i++)
                 {
                 }

                 return 1;
             })} items";
```

Before (`main`):
```csharp
var a = $"{(from x in xs where x > 0 select x, 1)} items";
var b = $"{F(() =>
             {
                 for (var i = (from x in xs select x).Count(); i < 3; i++)
                 {
                 }

                 return 1;
             })} items";
```

After, A (recommended): as before; the tuple and the header join the query, as they join everything else in them, and inside the string the query can stand on one line.

After, B (composed, not run): the line breaks between the clauses stay, and the tuple and the header get one part per line.
```csharp
var a = $"{(from x in xs
            where x > 0
            select x,
            1)} items";
var b = $"{F(() =>
             {
                 for (var i = (from x in xs
                               select x).Count();
                      i < 3;
                      i++)
                 {
                 }

                 return 1;
             })} items";
```

Neighbours, the same under both: a query in a string outside a tuple and a header keeps its line breaks, and a query written on one line stays there (`$"{(from x in xs where x > 0 select x, 1)} items"`).

Why A: a tuple and a header never keep a line break because an author wrote it there, a string in a tuple is joined as well, and nothing changes in a string. In the draft: FMT-BREAK-106's third bullet covers the gaps FMT-BREAK-099 and FMT-BREAK-100 join, whether the string is around the tuple or in it.

**11 · Formatter · a comment or a directive in front of the `into` of a query continuation (escalation 10)**

The draft keeps the shape supported and calls declaring it no option, because it would delete nothing. The shape costs a refusal, though: the join is refused for it, and the `into` then has a place of its own, both written by this run. `sdd/policy.md` asks for the question wherever a shape costs one.

Input:
```csharp
var a = from x in xs
        group x by x % 2 // parity
        into y
        select y;
```

Before (`main`): unchanged.

After, A (recommended): unchanged; the comment keeps the `into` on its own line.

After, B: the shape is declared unsupported: the input stays unchanged, and so does the rest of its file.
`error: A.cs(2,26): unsupported syntax: a comment or directive next to a keyword of a query clause. The file was left unchanged.`
Every code fix whose formatted node holds the shape is no longer offered, such as those of RH5403, RH5111, and RH3202. It would be declared in this work.

Special case B would delete: only the refusal of this one join, which this work adds; the place of an `into` that starts a line is still needed inside an interpolated string.

The neighbours, the same under both: a comment between two other clauses stays supported (`where x > 0 // c`), and one behind the `into` is refused today already (`into /* c */ y`).

Why A: a comment at the end of a clause is a normal place for one, the other gaps between two clauses keep theirs, and refusing whole files would save one check. A comment behind the comma of an `orderby` clause was kept supported for the same trade.

## Internal choices

- **Where the fact of finding 1 is stated:** a construct fact like the others, or the caller withholding the fix inside a string. Recommended: the fact; withholding would take away fixes that work today.
- **FMT-BREAK-104, 105, 106 as three requirements:** fine.
- **FMT-BREAK-088:** keep as drafted (finding 4).
- **The sentence on kept parts in FMT-BREAK-104** says "a query on one line stays there"; the cause is that no line break is written between any two clauses of a part, also where only some of them share a line, as the RH5101 example shows. Restate with finding 2.

## Issue goals

- "Where each clause starts, when clauses break": met by FMT-BREAK-104 and FMT-BREAK-105.
- "How a width wrap of one clause affects the clauses after it": it no longer does, since every clause has its own line before a width is measured. The PR should say this instead of a rule for it. No visible effect.
- "Tests per clause kind": keep as rows of one data-driven test per gap; the kind decides nothing, the gap does. No visible effect.
- The statement that FMT-BREAK-048 keeps a clause keyword on its neighbour's line is wrong, as under *Premise*.

## Architecture findings

_None._

## Follow-up candidates

_None._
