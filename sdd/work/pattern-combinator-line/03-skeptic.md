Role: skeptic
Commit: 3769c00
Verdict: output question

The rule is worth building as the maintainer answered. The open questions 1 to 4 are not ready to be asked as they stand: questions 1 and 3 each miss a neighbouring shape, question 1's shown output depends on the answer to question 3, a fifth question is missing, and one text of question 4 is wrong. The versions to ask are under `Output questions`.

How the results were obtained: whole-document results with `scripts/format.sh` (a second run changed nothing), inputs compiled with `scripts/compile-fixture.sh`. For the two options of question 3, a throwaway file-based program outside the repository called the existing entry points `FormatNodeInDocumentAsync` with parts (A) and `FormatNodeInDocumentWithContextAsync` with the chain as target and the `is` expression as context (B). It is deleted.

## Premise

Real. No rule reports a pattern combinator's layout, the CLI and whole-document formatting lay it out (FMT-BREAK-017, FMT-INDENT-019), and an analyzer reaches every shape. The issue's *Desired Formatted Output* (one level deeper) is not the formatter's; its own *Additional Context* says so, and answer 3 decides it. The formatter owns the layout, so FC-014 does not apply. No trailing combinator exists in `src/`; 59 files there hold 368 lines that start with `or`/`and`, all in the formatter's layout.

Questions 1, 2, and 4: every shown input and output is real; question 2's silence of RH5302 is confirmed for a tuple and also holds in a `for` header. Question 3: A's shown output, which was only derived, is confirmed.

## Mechanism and candidates

_N/A._

## Breaking inputs

Rule-level tests: none exist (new rule). Formatter results are pinned by `LineBreakPhaseIntegrationTests`, `TupleLayoutTests`, `PositionalPatternLayoutTests`, and `WrapByWidthOperatorTests`, among others.

**1. The fix does not silence its diagnostic when the tested expression spans lines (FC-007, FC-044).** RH5309-006 puts the combinator under the `is` where the document has it and keeps the tested expression as written. Neither existing entry point gives that: both measure from the column the `is` would have if the tested expression were formatted. Both options gave:

```csharp
var h = System.Math
   .Max(1,x)
   is 1 or
    2;
var q = System.Math.Max(1,
  x) is 1 or
      2;
```
```csharp
var h = System.Math
   .Max(1,x)
   is 1
        or 2;
var q = System.Math.Max(1,
  x) is 1
                           or 2;
```

`or` is still outside the column of the `is`, so it is reported again, and the next application changes nothing. Members: `is` starts its own line (fails); `is` behind the last line of a multi-line tested expression (fails); each of the two where the formatter would leave the `is` in its column (holds); tested expression on one line, also with spacing the formatter would change, such as `Max(1,2)` (holds, both options); no `is` — a `case` label, an arm, a subpattern, parentheses (holds). The handover's internal choice "passing the `is` expression as the context" and the cost note of question 3 therefore do not meet RH5309-006.

**2. The line break behind `is`.** With `x is⏎1 or⏎2`, RH5309-006 keeps that line break. Option B's call keeps it; option A's call, with `x is 1` as one part, joins it, because a part's joins are made (FMT-PIPE-035); FMT-PIPE-038 describes the mode that does not.

**3. A `for` header the formatter itself wraps by width (FC-013).** From a header over 150 characters, the formatter writes `x is 1000000001⏎or 1000000002…` with one combinator per line, and with a property pattern:

```csharp
for (var index = 0;
     someObjectWithAVeryLongName is P
                                 and
                                 {
                                     A: 1000000001 or 1000000002 or 1000000003 or 1000000004 or 1000000005 or 1000000006,
                                     B: 1000000002 or 1000000003 or 1000000004
                                 };
     index++)
```

(input: the same header on one line). SHARED-DIAG-010 forbids a report on either. Hence question 2A cannot be built as stated for a `for` header, and RH5309-003's report on a lone combinator in a `for` header needs the length of the line the formatter would write — a predicted result (FC-044). A tuple is never wrapped by width, but there too the brace stays below the combinator when something inside the pattern needs a line break, such as a `//` comment (run). See question 5.

**4. Mid-line combinators next to a multi-line pattern that the formatter keeps mid-line**, so RH5309-004 must not report them under question 1A: behind a double `not` (`p is not not⏎(⏎1⏎or 2⏎) or 5`, `o is not not {⏎A: 1⏎} or null`); behind a raw string over several lines (`"""…""" or "b"`); behind a constant expression over several lines (`1⏎+ 2 or 7`); in a tuple or `for` header, where the chain becomes one line. A single `not` in front of a multi-line pattern does wrap the chain (`or not⏎{`, `o is not {…}⏎or null`).

Further candidates; none found as existing rule tests:

- Parents: `is`; `case` label; arm; property, positional, and list subpattern; slice (`[.. [1] or⏎[2]]`, column of the pattern behind `..`); parenthesized pattern; behind `not`; `when` clause of a label, arm, and `catch`; an interpolation (formatter moves and aligns the combinator there as elsewhere).
- Mixed `and`/`or` in both nestings; each combinator of a chain wrong in a different way; two chains on one line; a chain inside a pattern of another chain, single fix and Fix All in document order (FC-008).
- Gap behind the combinator: line break; blank line; `//`, `/* */`, `/** */`, `#if` with and without disabled text, `#pragma`; comment on the same line without a line break. Gap in front of it: the same trivia, on the pattern's line and on its own line; a `/* */` starting the combinator's line in and outside its column.
- `for` header and tuple with braces between (a lambda's block, a switch expression's arms, an object initializer): the ordinary layout holds there.
- A type with a property pattern (`and P {⏎…}`), a positional pattern (`and⏎(1,⏎2)`, which joins), an empty multi-line `{⏎}`, a list pattern.
- LF and CRLF; a missing right pattern while typing (`x is 1 or` and nothing behind it): the fix is withheld (SHARED-FIX-011), the report should equal RH5302's; a tab RH5601 reports (SHARED-FIX-015).
- Cost (FC-046): a chain of several thousand `or`, which nests to the left: "wrapped at another combinator" decided anew per combinator is quadratic.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | Must change (new) |
| Code fix, Fix All | Must change (new) |
| Formatter phases and output | Must stay |
| Formatter node-level entry point | Not covered by the draft, which says nothing changes: finding 1 needs either one more fact about the document (FMT-PIPE-024 allows no fact outside its table) or a withheld fix |
| Rule page, resources, package README, `.editorconfig`, solution | Must change |
| `Reihitsu.Core` | Not involved, unless the FMT-BREAK-022 condition is shared from `PatternLineStartUtilities` |
| RH5302 | Behavior must stay; only its non-goal text changes |

## Refuse option

- The rule itself: answered, it exists.
- Finding 1: withhold the fix when the `is` is not on the line on which the tested expression starts. A cheap check, no formatter change; it also gives away the cases where the `is` already stands in the formatter's column. The failing inputs hold a tested expression whose lines the formatter would re-indent: RH5203 reports the wrapped argument of `q`, no rule I ran (RH5112, RH5203) reports `h`. No line of `src/` holds a wrapped chain whose `is` stands on a later line than its tested expression starts on, so I judge the class rare, and withholding for it is then no output question. Against it: one new column fact in FMT-PIPE-024 with its reader in the indentation phase and a spec amendment.
- Finding 3: do not report a lone combinator in a `for` header or a tuple (question 5, A), which removes the prediction.
- Declaring a shape unsupported: no new candidate.

## Output questions

Questions 2 and 4 of `02-spec-author.md` can be asked as they stand, apart from these changes. Ask 1, 3, and 5 in the versions below, 3 before 1.

- **Question 2:** drop the implication that A is free to choose for a `for` header. Under A, the rule would also report a header that the formatter itself broke because it is longer than 150 characters, and the fix and the formatter would undo each other. Show that, or offer A for the tuple only. B stays recommended.
- **Question 4:** in the *Description*, "aligned with the `is` keyword or, where there is none, with the first pattern" is wrong for mixed combinators: in an arm, `and` in `1⏎or > 2⏎   and < 5` stands under `> 2`. Write "… or, where there is none, with the pattern in front of it". The rest is accurate enough for a page.

**3 · RH5309 · Pattern combinators should be formatted correctly — the code inside the patterns the fix lays out**

Input:
```csharp
var a = x is >  1 or
    2;
var b = o is P and { A: 1,
                     B: 2 };

switch (o)
{
    case P and {
             A: 1,
             B: 2
         } or
         null:
        break;
}
```

Before (`main`): not reported, no fix.

After, A: the code fix keeps the code inside each pattern and moves the pattern as one piece:
```csharp
var a = x is >  1
          or 2;
var b = o is P
          and
          { A: 1,
            B: 2 };

switch (o)
{
    case P
         and {
           A: 1,
           B: 2
       }
         or null:
        break;
}
```

After, B (recommended): the code fix formats the patterns as well:
```csharp
var a = x is > 1
          or 2;
var b = o is P
          and
          {
              A: 1,
              B: 2
          };

switch (o)
{
    case P
         and {
             A: 1,
             B: 2
         }
         or null:
        break;
}
```

Why B: a brace that moves with its combinator otherwise leaves its content out of line, and no rule reports the result; the fixes of RH5101 and RH5303 to RH5308 keep the code of their parts, the one of RH5302 formats it.

For the lead: the draft recommends A and shows only patterns that do not move. A also contradicts results the draft already states: the `case` example in the change doc (the brace alone below `and`) comes out under A with `A: 1` and `B: 2` four columns further right than shown, and question 1's `case` output comes out as in A above. If A is chosen, both change.

**1 · RH5309 · Pattern combinators should be formatted correctly — a combinator in the middle of a line, next to a pattern that spans several lines**

As in `02-spec-author.md`, with these additions. The shown `case` output holds with 3B only.

Neighbouring input, in a tuple (a `for` header behaves alike):
```csharp
var u = (o is P and {
                        A: 1,
                        B: 2
                    }, 1);
```

After, A (recommended) and B: not reported. The formatter writes `(o is P and { A: 1, B: 2 }, 1)`, so it gives this combinator no line of its own.

The complete list of patterns that count reads: a property, list, positional, or parenthesized pattern that spans several lines, also behind one `not`. A combinator behind a string or a constant expression over several lines is not reported with either option.

**5 · RH5309 · Pattern combinators should be formatted correctly — a combinator alone above the brace of a multi-line pattern, in a tuple or a `for` header**

Input:
```csharp
var d = (o is P
           and
           {
               A: 1,
               B: 2
           }, 1);

for (var i = 0; o is P
                  and
                  {
                      A: 1,
                      B: 2
                  }; i++)
{
}
```

Before (`main`): not reported.

After, A (recommended): not reported, as outside a tuple and a `for` header.

After, B: both `and` are reported, and the code fix writes:
```csharp
var d = (o is P and { A: 1, B: 2 }, 1);

for (var i = 0; o is P and { A: 1, B: 2 }; i++)
{
}
```

With both options, `and` alone above a pattern on one line (`and` and `{ A: 1 }` below it) is reported there, and in a `case` label it is reported above a multi-line brace too.

Why A: the formatter itself writes this shape in a `for` header longer than 150 characters and in a tuple whose pattern holds a `//` comment, and it is the same case as question 2, where the combinators already stand where the rule asks for them.

For the lead: the draft takes B from answer 2, whose example stands outside a tuple; answer 2's reason alone does not separate the header the formatter joins from the one it breaks. With A, RH5309-003's exception is FMT-BREAK-022's condition alone, and its tuple example and the change doc's sentences on `for` headers and tuples change.

## Internal choices

- **Finding 1:** withhold by the cheap check, or a new column fact. Recommendation: withhold, stated in RH5309-006 or RH5309-007 by its cause; add the fact only if the lead judges the class common.
- **RH5309-007 is a list of one shape.** Its cause is "the formatter refuses the node the fix passes to it" (SHARED-FIX-010). Members left out: any other unsupported shape in that node, such as a comment behind a `not` or a relational operator inside a pattern, a comment with code behind its closing line, and, when the `is` expression is part of that node, one in the tested expression. All are rare; state the cause and keep the comment behind a combinator as the example.
- **"In a `for` header and in a tuple"** in RH5309-001 to RH5309-003 lacks the braces between, which RH5309-006 names. Use the joined-construct fact's condition (FMT-PIPE-024) once for all.
- **RH5309-004's cause** is "the chain is wrapped" in FMT-BREAK-017's sense. With 1A, refer to it instead of listing the causes a second time, with the tuple and the header excepted for the multi-line-pattern cause.
- **FMT-BREAK-017 omits the `not`** in front of a multi-line pattern, although the code unwraps one. Add it while the requirement is touched; no output changes.

## Issue goals

The issue's only goal is a rule for a combinator that ends its line; answers 1 to 6 widen it. Its desired output differs from the shipped one (combinators under `is`), as the maintainer decided. Nothing to drop.

## Architecture findings

- The column of the `is` in finding 1: the fix would write the column the formatter gives the `is` in its own layout, the analyzer measures the column in the document. Shown by `h` and `q`.
- The FMT-BREAK-022 condition (`PatternLineStartUtilities`, formatter) is needed by the analyzer for RH5309-003. A copy in the analyzer would be a second owner (FC-015).

## Follow-up candidates

- A combinator behind a double `not` stays in the middle of a line (`} or null` in `o is not not {⏎A: 1⏎} or null`), while behind no `not` or one it starts its own line. Damages no user code; `no corpus hit`. Reachable through whole-document formatting.
