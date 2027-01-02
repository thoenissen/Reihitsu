Role: spec author
Commit: dd12ad3
Verdict: shape question

No spec diff and no change doc yet; both are written once, on the answer.

## Changed requirements

_None yet._ FMT-BREAK-021 and FMT-BREAK-046 change with every answer.

## Examples for the tests

_None yet._

## Examples checked

- Every *Input*, *Before*, and *After* below was its own file outside the repository. `scripts/compile-fixture.sh`: all 33 files compile. `scripts/format.sh`, twice: the second run changes nothing.
- *Before* is the output of `main`'s production code. *After* is not built: it is today's output for the same tokens with the asked line breaks already written by the author, so its indentation is real and the layout is stable today. In question 2, row 4, a trailing comment held these line breaks in place during the run, because a tuple joins them otherwise; the comment is removed below.
- Rows 13 and 14 of question 1 are derived from the specs (FMT-BREAK-095, FMT-BREAK-099, FMT-BREAK-044). Of row 13, the `for` header was also run; row 14 and the array that is too long were not.

## Output questions

Both questions form the run's first batch. Every option gives the issue's expected output for the issue's own input (question 1, row 1).

**1 · Formatter · array initializers — which elements get lines of their own**

Principle: in an array, which elements start a line of their own and send the element behind them to the next line?

- **A (recommended)** — every element that spans several lines, whatever it is.
- **B** — only an element that is itself a creation with an object or collection initializer, an anonymous object, or a `with` expression. The list is complete; an array creation such as `new[] { … }` is not on it. Every other element stays as today.

| Row | Element that spans several lines | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|
| 1 | `new X { A = 1 }`; the same for `new() { A = 1 }`, `new List<int> { 1 }`, `new { A = 1 }`, `r with { P = 1 }` | next element behind the `},` | next element on its own line | as A |
| 2 | one of row 1 inside a larger element: `new X { A = 1 }.Get()`, `(object)new X { A = 1 }`, `F(new X { A = 1 })`, `() => new X { A = 1 }`, `c ? new X { A = 1 } : d`, a tuple, `$"{new X { A = 1 }}"` | next element behind it | next element on its own line | as before |
| 3 | `() => { return 1; }`, `delegate { return 1; }` | next element behind the `},` | next element on its own line | as before |
| 4 | `k switch { 1 => 2, _ => 3 }` | next element behind the `},` | next element on its own line | as before |
| 5 | `from i in l select i` | next element behind it | next element on its own line | as before |
| 6 | an array creation the author wrapped, in an array of arrays | next element behind the `},` | next element on its own line | as before |
| 7 | a collection expression `[1, 2]` the author wrapped | next element behind the `],` | next element on its own line | as before |
| 8 | a call, a method chain, a conditional, or an operator expression the author wrapped | next element behind it | next element on its own line | as before |
| 9 | a verbatim or raw string with a line break, or an element with a `// c` inside | next element behind it | next element on its own line | as before |
| 10 | row 1 with a comment behind the comma | next element behind the comment | comment stays, next element on the line below | as A |
| 11 | a row of a multi-dimensional array: `{ 1,⏎2 }` in `int[,]` | next row on its own line | as before | as before |
| 12 | none: `1, 2,⏎3, 4` | the author's lines kept | as before | as before |
| 13 | any, in the header of a `for`, or in an array that is broken because it is too long | one element per line | as before | as before |
| 14 | any, inside the braces of `$"{…}"` before C# 11 | no line break written | as before | as before |

The rows are complete: an element spans several lines because the formatter always lays out something in it that way (1 to 5), because the author's line break in it is kept (6 to 8), or because a string or a comment in it holds a line break (9). Rows 11 to 14 are the other side of the boundary. `new[]`, `new T[…]`, `stackalloc`, and `int[] a = { … }` behave alike. No diagnostic changes.

Row 6, after A, replaces an earlier answer of yours, which left the line breaks between the arrays of an array of arrays to the author.

Row 1, input:
```csharp
var a = new[] { new X { A = 1 }, new X { A = 2 } };
```

Row 1, before (`main`):
```csharp
var a = new[]
        {
            new X
            {
                A = 1
            }, new X
               {
                   A = 2
               }
        };
```

Row 1, after, A and B:
```csharp
var a = new[]
        {
            new X
            {
                A = 1
            },
            new X
            {
                A = 2
            }
        };
```

Row 2, input:
```csharp
var a = new[] { new X { A = 1 }.Get(), new X { A = 2 }.Get() };
```

Row 2, before (`main`):
```csharp
var a = new[]
        {
            new X
            {
                A = 1
            }.Get(), new X
                     {
                         A = 2
                     }.Get()
        };
```

Row 2, after, A:
```csharp
var a = new[]
        {
            new X
            {
                A = 1
            }.Get(),
            new X
            {
                A = 2
            }.Get()
        };
```

Row 3, input:
```csharp
var a = new Func<int>[] { () => { return 1; }, () => { return 2; } };
```

Row 3, before (`main`):
```csharp
var a = new Func<int>[]
        {
            () =>
            {
                return 1;
            }, () =>
               {
                   return 2;
               }
        };
```

Row 3, after, A:
```csharp
var a = new Func<int>[]
        {
            () =>
            {
                return 1;
            },
            () =>
            {
                return 2;
            }
        };
```

Row 4, input:
```csharp
var a = new[] { k switch { 1 => 2, _ => 3 }, 4 };
```

Row 4, before (`main`):
```csharp
var a = new[]
        {
            k switch
            {
                1 => 2,
                _ => 3
            }, 4
        };
```

Row 4, after, A:
```csharp
var a = new[]
        {
            k switch
            {
                1 => 2,
                _ => 3
            },
            4
        };
```

Row 5, input:
```csharp
var a = new[] { from i in l select i, l };
```

Row 5, before (`main`):
```csharp
var a = new[]
        {
            from i in l
            select i, l
        };
```

Row 5, after, A:
```csharp
var a = new[]
        {
            from i in l
            select i,
            l
        };
```

Row 6, input:
```csharp
var a = new[] { new[] { 1,
                2 }, new[] { 3, 4 } };
```

Row 6, before (`main`):
```csharp
var a = new[]
        {
            new[]
            {
                1,
                2
            }, new[] { 3, 4 }
        };
```

Row 6, after, A:
```csharp
var a = new[]
        {
            new[]
            {
                1,
                2
            },
            new[] { 3, 4 }
        };
```

Row 7, input:
```csharp
var a = new int[][] { [1,
                       2], [3, 4] };
```

Row 7, before (`main`):
```csharp
var a = new int[][]
        {
            [
                1,
                2
            ], [3, 4]
        };
```

Row 7, after, A:
```csharp
var a = new int[][]
        {
            [
                1,
                2
            ],
            [3, 4]
        };
```

Row 8, input:
```csharp
var a = new[] { X.Make(1,
                       2), X.Make(3, 4) };
```

Row 8, before (`main`):
```csharp
var a = new[]
        {
            X.Make(1,
                   2), X.Make(3, 4)
        };
```

Row 8, after, A:
```csharp
var a = new[]
        {
            X.Make(1,
                   2),
            X.Make(3, 4)
        };
```

Row 9, input:
```csharp
var a = new[] { @"one
two", "three" };
```

Row 9, before (`main`):
```csharp
var a = new[]
        {
            @"one
two", "three"
        };
```

Row 9, after, A:
```csharp
var a = new[]
        {
            @"one
two",
            "three"
        };
```

Row 10, input:
```csharp
var a = new[] { new X { A = 1 }, /* d */ new X { A = 2 } };
```

Row 10, before (`main`):
```csharp
var a = new[]
        {
            new X
            {
                A = 1
            }, /* d */ new X
                       {
                           A = 2
                       }
        };
```

Row 10, after, A and B:
```csharp
var a = new[]
        {
            new X
            {
                A = 1
            }, /* d */
            new X
            {
                A = 2
            }
        };
```

Row 11, input:
```csharp
int[,] a = { { 1,
               2 }, { 3, 4 } };
```

Row 11, before and after, A and B:
```csharp
int[,] a = {
               {
                   1,
                   2
               },
               { 3, 4 }
           };
```

Row 12, input:
```csharp
var a = new[] { 1, 2,
                3, 4 };
```

Row 12, before and after, A and B:
```csharp
var a = new[]
        {
            1, 2,
            3, 4
        };
```

Why A: one rule for every element, and the one that arrays with rows, `new List<X> { … }`, `[ … ]`, and argument lists already follow; an element behind the last line of another one is easy to miss, whatever the first one is.

**2 · Formatter · array initializers — the other elements of such an array**

Principle: when one element gets lines of its own (question 1), do the remaining elements of that array keep the author's line breaks?

- **A (recommended)** — no: every element of that array starts its own line.
- **B** — yes: only the element itself and the one directly behind it start a line.

| Row | Input | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|
| 1 | `new X(), new X { A = 1 }, new X(), new X()` | everything behind one another | four elements, each on its own line | the last two stay on one line |
| 2 | `1, 2,⏎3, new X { A = 1 }, 4, 5` | the author's lines kept | six elements, each on its own line | `1, 2,` and `4, 5` stay on one line |
| 3 | `{ 1,⏎2 }, { 3, 4 }, { 5, 6 }` in `int[,]` | the last two rows on one line | each row on its own line | as before |
| 4 | row 1's kind of array inside a tuple | everything behind one another | each element on its own line | the last two stay on one line |
| 5 | `1, 2,⏎3, 4`: no element spans several lines (question 1, row 12) | the author's lines kept | as before | as before |

The rows are complete: such an array has other elements in front of the element, behind it, or both; its elements are values or rows; and it stands in a tuple or elsewhere. In a `for` header every element has its own line already. Row 3 does not depend on the answer to question 1.

Row 3, after A, changes more than an earlier answer of yours, which moved only the row directly behind a multi-line row.

Row 1, input:
```csharp
var a = new[] { new X(), new X { A = 1 }, new X(), new X() };
```

Row 1, before (`main`):
```csharp
var a = new[]
        {
            new X(), new X
                     {
                         A = 1
                     }, new X(), new X()
        };
```

Row 1, after, A:
```csharp
var a = new[]
        {
            new X(),
            new X
            {
                A = 1
            },
            new X(),
            new X()
        };
```

Row 1, after, B:
```csharp
var a = new[]
        {
            new X(),
            new X
            {
                A = 1
            },
            new X(), new X()
        };
```

Row 2, input:
```csharp
var a = new object[] { 1, 2,
                       3, new X { A = 1 }, 4, 5 };
```

Row 2, before (`main`):
```csharp
var a = new object[]
        {
            1, 2,
            3, new X
               {
                   A = 1
               }, 4, 5
        };
```

Row 2, after, A:
```csharp
var a = new object[]
        {
            1,
            2,
            3,
            new X
            {
                A = 1
            },
            4,
            5
        };
```

Row 2, after, B:
```csharp
var a = new object[]
        {
            1, 2,
            3,
            new X
            {
                A = 1
            },
            4, 5
        };
```

Row 3, input:
```csharp
int[,] a = { { 1,
               2 }, { 3, 4 }, { 5, 6 } };
```

Row 3, before (`main`):
```csharp
int[,] a = {
               {
                   1,
                   2
               },
               { 3, 4 }, { 5, 6 }
           };
```

Row 3, after, B: as before.

Row 3, after, A:
```csharp
int[,] a = {
               {
                   1,
                   2
               },
               { 3, 4 },
               { 5, 6 }
           };
```

Row 4, input:
```csharp
var a = (k, new[] { new X { A = 1 }, new X(), new X() });
```

Row 4, before (`main`):
```csharp
var a = (k,
         new[]
         {
             new X
             {
                 A = 1
             }, new X(), new X()
         });
```

Row 4, after, A:
```csharp
var a = (k,
         new[]
         {
             new X
             {
                 A = 1
             },
             new X(),
             new X()
         });
```

Row 4, after, B:
```csharp
var a = (k,
         new[]
         {
             new X
             {
                 A = 1
             },
             new X(), new X()
         });
```

Why A: `new List<X> { … }`, `[ … ]`, and argument lists already put every element on its own line as soon as one spans several, and rows such as `1, 2,` read as a table only while nothing breaks them up; an array of plain values keeps its rows.

## Internal choices

- The issue reports a maintainer decision; by `sdd/policy.md`, *Issue intake*, it is a proposal, so question 1 contains the issue's own case (row 1) and its answer decides it. Alternative: treat row 1 as settled; rejected.
- The questions contradict recorded decisions on purpose: `sdd/changes/2026-11/region-column-nested-rows.md` (batch 1b, 3A, and *Decisions*) leaves the line breaks between elements as written and keeps the element behind a multi-line creation of a jagged array where it is. Under 1A (row 6) and 2A (row 3) the new change doc names that decision as replaced.
- "Spans several lines" is judged as FMT-BREAK-046 judges the initializer: on the lines the phase's other requirements leave, a line break inside a token counted. Alternative: the lines as written; rejected, it would need a second pass (FMT-PIPE-004).
- The analyzers stay as they are (P11): RH5310 reports braces, not element lines. RH5310's non-goals, its closing sentence on `d`, and its jagged-array example only describe the formatter and are updated with the draft.

## Notes for the skeptic

- The rows come from `LineBreakInitializerRewriter.VisitInitializerExpression` (an array initializer returns before elements are placed), `ArrayInitializerBraceLineBreakRewriter.PlaceMultiLineRows` (only an `InitializerExpressionSyntax` row moves the element behind it; it runs after the other element layouts), `LineBreakPhase.CreateRewriters`, and FMT-BREAK-002, -006, -008, -021, -022, -044, -095, -099, -100.
- The comment layout of row 10 is what `new List<X> { … }` gives today. A comment between an element and its comma is refused as unsupported already.
- Corpus: a rough text search found no array with an element over several lines among the 20 array initializers it found in `src/` and the 45 in `thoenissen/Scruffy`.

## Follow-up candidates

_None._
