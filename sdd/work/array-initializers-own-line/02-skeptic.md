Role: skeptic
Commit: d97e524
Verdict: table checked

Table check of `01-spec-author.md` only. Both principles are asked the right way round and the recommended options stand. The tables are not complete: question 1 misses six rows, question 2 misses three, and one internal choice is an output question (question 3 below).

How the outputs were made: every *Before* is the output of `scripts/format.sh --force <dir>` on `main`'s production code, run twice, second run unchanged; row 1.14 with `--lang-version 10`. Every *After* is what the same command gives today for the same tokens with the asked line breaks written in the input, so it is stable today but not built. Inputs stand in a method body; every input quoted below compiles (`scripts/compile-fixture.sh`).

## Output questions

**3 · RH5310 · Braces of multi-line array initializers should be on their own lines — an element behind the closing brace of an inner array creation**

Only open when question 1 is answered A. Today the rule reports the closing brace of a *row* when the next element shares its line, and stays silent for an array creation because the formatter leaves that line to the author. After 1A the formatter moves the next element in both cases.

Principle: does RH5310 then report the closing brace of an array creation in the same place, as it does for a row?

| Row | The `}` in question | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|
| 1 | of an array creation, next element an array creation: `}, new[] { 2 }` | not reported | not reported | `}` reported |
| 2 | of an array creation, next element anything else: `}, 4` | not reported | not reported | `}` reported |
| 3 | of a row of a multi-dimensional array: `}, { 2 }` | `}` reported | as before | as before |
| 4 | of an element that is no array, such as `new X { … }`: `}, 4` | not reported | as before | as before |

The rows are complete: the element that ends with the brace is an array creation, a row, or no array.

Row 1, input (the `}` in front of `, new[]` is the one in question):
```csharp
int[][] a = {
                new[]
                {
                    1
                }, new[] { 2 }
            };
```

Why A: the issue asks for a layout, not for new warnings; the formatter may do more than the rule.

## Question tables

Rows checked against `LineBreakPhase.CreateRewriters`, `LineBreakInitializerRewriter`, `ArrayInitializerBraceLineBreakRewriter`, `ListElementInteriorJoinRewriter`, `WidthConstruct.GetGaps`, `RH5310…Analyzer` and its code fix, and FMT-BREAK-013, -018, -021, -022, -044, -046, -063, -095, -099, -100.

### Question 1: missing rows

| Row | Element | Before (`main`) | After, A | After, B |
|---|---|---|---|---|
| a | a conditional with a nested conditional, written on one line: `c ? (d ? 1 : 2) : 3, 4, 5` | spans several lines always; `4, 5` behind it | next element on its own line | as before |
| b | row 1 inside an inner array or `[ … ]`, nothing wrapped by the author: `new[] { new X { A = 1 } }, new[] { new X { A = 2 } }` and `[new X { A = 1 }], [new X { A = 2 }]` | next element behind `},` or `],` | next element on its own line | as before |
| c | row 1 inside a row of `X[,]`: `{ new X { A = 1 }, new X { A = 2 } }, { … }` | inside the row, the next element is behind the `},`; the next row starts its line | inside the row, next element on its own line | as A |
| d | row 1 with a comment in front of the comma: `new X { A = 1 } /* one */, 2` | `2` behind it | comment and comma stay, `2` on the next line | as A |
| e | an element whose line break the formatter joins: `1, (int)⏎k, 3`, also a tuple `(1,⏎2)`, a lambda's `=>⏎`, `l[⏎1]` | joined; array on one line | as before | as before |
| f | none spans several lines, but a `// c`, a directive, or an `#if` part stands between two elements: `1, 2, // c⏎3, 4` | the author's lines kept | as before | as before |

- **a** contradicts "the rows are complete … because the formatter always lays out something in it that way (1 to 5)". The nested conditional belongs to that group and is in no row; row 8 only holds conditionals the author wrapped.
- **b, c:** rows 6, 7, and 11 name only inner arrays, `[ … ]`, and rows *the author wrapped*. Row 11's "as before, as before" is wrong for row c: a row is an array of its own, so the answer applies between its elements.
- **d:** the spec author's note "a comment between an element and its comma is refused as unsupported already" does not hold for a comment on one line; the formatter accepts it. `new List<object> { … }` gives the same output as *After, A*.
- **e** is the other side of the boundary of rows 6 to 9. It needs showing because `new List<X> { … }` and `[ … ]`, which *Why A* names as the model, give `[1, (int)⏎k, 3]` one element per line, while the array stays `{ 1, (int)k, 3 }`.
- **f** is the other side of the boundary of row 9 (a comment *inside* an element). A `/* */` comment over several lines with an element behind it on its last line is refused as unsupported, so it needs no row.

Row a, before (`main`):
```csharp
var a = new[]
        {
            c
                ? (d
                       ? 1
                       : 2)
                : 3, 4, 5
        };
```

Row a, after, A (with 2A):
```csharp
var a = new[]
        {
            c
                ? (d
                       ? 1
                       : 2)
                : 3,
            4,
            5
        };
```

Row b, before (`main`):
```csharp
var a = new[]
        {
            new[]
            {
                new X
                {
                    A = 1
                }
            }, new[]
               {
                   new X
                   {
                       A = 2
                   }
               }
        };
```

Row b, after, A:
```csharp
var a = new[]
        {
            new[]
            {
                new X
                {
                    A = 1
                }
            },
            new[]
            {
                new X
                {
                    A = 2
                }
            }
        };
```

Row c, input:
```csharp
var a = new X[,] { { new X { A = 1 }, new X { A = 2 } }, { new X { A = 3 }, new X { A = 4 } } };
```

Row c, before (`main`), first row:
```csharp
            {
                new X
                {
                    A = 1
                }, new X
                   {
                       A = 2
                   }
            },
```

Row c, after, A and B, first row:
```csharp
            {
                new X
                {
                    A = 1
                },
                new X
                {
                    A = 2
                }
            },
```

Row d, after, A and B:
```csharp
var a = new object[]
        {
            new X
            {
                A = 1
            } /* one */,
            2
        };
```

Row e, before and after, A and B: `var a = new object[] { 1, (int)k, 3 };`

Row f, before and after, A and B:
```csharp
var a = new[]
        {
            1, 2, // c
            3, 4
        };
```

### Question 1: corrections to existing rows

- **Row 8** lists "a call, a method chain, a conditional, or an operator expression". A wrapped pattern (`k is 1⏎or 2`, `o is X { A:⏎1 }`) and a wrapped array size (`new int[⏎2]`) keep their line break too. State the row by its cause: *any other expression whose line break the formatter keeps*. No answer changes.
- **Rows 1 and 3** hold the empty forms too: `new X { }`, `() => { }`, and `delegate { }` are laid out over two or three lines today. Add them to the row text.
- **Earlier answers.** Only row 6 says that it replaces an earlier answer. That answer left *every* line break between elements to the author, rows of a multi-dimensional array excepted, so 1A, 1B, and 2A all replace it. Say it once, at the principle.
- **Rows 13 and 14** were not run by the spec author; they hold. An array in a `for` header, an array with a line over 150 characters, and `$"{new[] { … }}"` with `--lang-version 10` give the stated *Before*.

### Question 2: missing rows

Under 1A or 1B alike:

| Row | Input | Before (`main`) | After, A | After, B |
|---|---|---|---|---|
| g | a comment that labels an element: `1, /* name */ "a", new X { A = 1 }` | `1, /* name */ "a", new X` on one line | every element on its own line; the comment stays behind `1,`, so `"a"` stands below its label | `1, /* name */ "a",` stays |
| h | elements in an `#if` part that is inactive: `new X { A = 1 }, 2,⏎#if DEBUG⏎3, 4,⏎#endif⏎5, 6` | the author's lines kept | `2`, `5`, and `6` on lines of their own; `3, 4,` in the inactive part stays as written | `5, 6` stays |
| i | the only element over several lines stands in an inactive `#if` part: `1, 2,⏎#if DEBUG⏎new X { A = 1 },⏎#endif⏎4, 5` | the author's lines kept | as before | as before |

Row g is the one to show: it is the failure mode of 2A. `new List<object> { … }` and `[ … ]` put the comment there today, so it changes no recommendation.

Row g, before (`main`):
```csharp
var a = new object[]
        {
            1, /* name */ "a", new X
                               {
                                   A = 1
                               }
        };
```

Row g, after, A:
```csharp
var a = new object[]
        {
            1, /* name */
            "a",
            new X
            {
                A = 1
            }
        };
```

Row g, after, B:
```csharp
var a = new object[]
        {
            1, /* name */ "a",
            new X
            {
                A = 1
            }
        };
```

Row h, after, A:
```csharp
var a = new object[]
        {
            new X
            {
                A = 1
            },
            2,
#if DEBUG
 3, 4,
#endif
            5,
            6
        };
```

Two additions to existing rows, no new ones: **row 3** also covers rows that hold row 1 of question 1, such as `{ new X { A = 1 }, new X() }, { … }, { … }`; **row 5** should name rows on one line as well (`{ 1, 2 }, { 3, 4 },⏎{ 5, 6 }`), the other side of row 3.

### Both questions: surfaces the batch does not mention

- **"No diagnostic changes"** is question 3's to decide.
- **Code-fix results change.** The fix of RH5310 writes what the formatter writes (RH5310-005). On `new[] { X.Make(1,⏎2), 3, 4 }` it gives `2), 3, 4` on one line today (`scripts/apply-fix.sh RH5310`); after 1A and 2A, `3` and `4` stand on lines of their own. On `{ { 1,⏎2 }, { 3, 4 }, { 5, 6 } }` it keeps `{ 3, 4 }, { 5, 6 }` on one line today; after 2A they are separated. One sentence in the batch is enough: "RH5310's fix, and every fix that formats a whole member, writes the same layout." An element on one line, such as `new X { A = 1 }`, stays on one line in that fix, as today.
- **The rule page changes.** `documentation/rules/RH5310.md` says "You decide how the elements are distributed over the lines between the braces." That is no longer true after any option of question 1. `01-spec-author.md` names only the spec of RH5310. The new sentence is asked with the draft.

Rows to drop: none; `scripts/format.sh`, and so the CLI, reaches every row.

## Internal choices

The spec author's:

- **The issue's reported decision is a proposal** — `no`: question 1 asks the issue's own case.
- **Contradicting the recorded decision in `region-column-nested-rows.md`** — `no` as a choice: questions 1 and 2 ask it. The text to the maintainer needs the correction under *Corrections to existing rows*.
- **"Spans several lines" is judged on the lines the other requirements leave** — `yes`, one alternative differs: judged as `[ … ]` is (FMT-BREAK-022), where a line break the author wrote counts although it is joined. Input `new object[] { 1, (int)⏎k, 3,⏎4, 5 }`: the choice gives `1, (int)k, 3,` and `4, 5`; the alternative gives five lines. It needs no question of its own: row e of question 1 puts it in front of the maintainer. I recommend the spec author's reading, which is FMT-BREAK-046's for the array around the element and FMT-BREAK-013's for argument lists.
- **The analyzers stay as they are** — `yes`, for an array creation as the element: question 3, with input and both results.

My own: _None._
