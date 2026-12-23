# Implementer — wrap-remaining-constructs, cost of nested code

Role: implementer
Commit: the commit that adds this file
Verdict: test disputed

The wrap by width no longer needs one run of the phases per nesting level, and `TraceScriptDeepNestingTests` passes. No output changed in any comparison. One cost test fails because its control input became cheaper; I dispute it and did not change it. My prompt carried no intended fix or suspected cause.

Paths are below `src/Reihitsu.Formatter/Pipeline/` unless they start with `sdd/` or `tests/`.

## Issue thoenissen/Reihitsu#2229

Both issues share the mechanism. Everything is in *Whole run*.

## Issue thoenissen/Reihitsu#2230

See *Whole run*.

## Whole run

### Cause, by measurement

- **Runs.** The wrap broke one break point per line and run, so nesting depth n took n + 1 runs of the phases (`args-last`, nesting 200: 201 runs). `origin/main` does the same for argument lists and chains. This change made every new construct do it too.
- **Cost of one run.** At nesting 400, one run spent most of its time in one phase. For nested argument lists that was the indentation phase, where every list read every token inside it and walked up from it. For nested patterns and arrays it was the line-break phase, where the text of the whole construct was built at every level.

### Changes

| File | What changed | Requirement |
|---|---|---|
| `Core/WidthWrap/OverlongLine.cs`, `LinePiece.cs` (new) | A line still breaks the break point that goes first. It now also breaks those that would follow in any case, because the piece of the line that holds them is too long in every column the layout can give it. The rest waits for the next run | FMT-BREAK-077, 079 to 081, 098 |
| `Core/WidthWrap/WidthWrapper.cs`, `WidthConstruct.cs`, `WidthConstructSurroundings.cs` (new) | The walk hands down what surrounds a node and records which break points lie inside which, and how many braces are around a line. A line break the wrap writes is followed by one space, which the indentation phase replaces | FMT-BREAK-077, FMT-PIPE-042 |
| `Core/Utilities/JoinedConstructUtilities.cs` | Two helpers are `public` now; `FindForStatementOfHeader` is gone, since the walk knows the header | – |
| `Indentation/Utilities/ListElementAligner.cs`, `LineStartOwners.cs` (new) | The owner of every line start is found once per tree instead of once per list around it | FMT-INDENT-012 |
| `LineBreaks/Utilities/LineBreakTriviaUtilities.cs`, `LineBreaks/Rewriter/ArrayInitializerBraceLineBreakRewriter.cs` | "Spans several lines" stops at the first line break instead of building the text of the construct | FMT-BREAK-022, 046 |
| `sdd/specs/README.md`, `line-breaks.md`, `indentation.md` | Only the `Code owners` rows | – |
| `sdd/formatter-architecture.md` | Half a sentence on the nested break points | – |

### Slow shapes, before and after

Time of `FormatSyntaxTree` in seconds, limit 150, nesting 200, one sample each. "Before" is 1d3427c. n is the nesting.

| Shape, repeated n times around the innermost code | `origin/main` | before | after |
|---|---|---|---|
| `(` … ` + 1)(0)` (the trace fixture) | 0.14 | 5.2 | 0.25 |
| `(` … ` + 1)(0, 1)` | 0.21 | 11.2 | 0.42 |
| `F(1, ` … `)` | 20.6 | 13.7 | 2.2 |
| `F(` … `, 1)` | 20.2 | 17.1 | 0.47 |
| `a` followed by n times `(0, 1)` | 4.9 | 4.5 | 0.25 |
| `1 + (` … `)` | 0.08 | 3.6 | 1.6 |
| `(` … ` + 1)` | 0.09 | 3.5 | 0.17 |
| `1 + F(` … `)` | 0.12 | 16.3 | 2.0 |
| `(c + ` … ` is 1 or 2)` | 0.15 | 12.3 | 1.8 |
| `1 + F(() => { return ` … `; })` | 0.57 | 30.9 | 0.96 |
| `if (…)` with `c > 1 && (c > 2 \|\| ` … `)` | 0.15 | 13.2 | 1.8 |
| `case int i when …` with `(1 + ` … `)` | 0.07 | 3.9 | 1.3 |
| `F(c > 1 ? 1 : ` … `)` | 0.16 | 31.8 | 2.1 |
| `o is` with `1 or (` … `)` | 0.08 | 8.7 | 2.2 |
| `o is` with `{ A: 1, B: ` … ` }` | 0.14 | 12.0 | 2.1 |
| `o is` with `[1, ` … `]` | 0.07 | 3.8 | 2.4 |
| `o is` with `(1, ` … `)` | 0.06 | 5.0 | 3.0 |
| `[1, ` … `]` | 0.06 | 4.3 | 2.4 |
| `new object[] { 1, ` … ` }` | 0.23 | 15.0 | 1.6 |
| rows: `{ 1, ` … ` }` | 0.09 | 8.4 | 1.8 |
| `new X { A = 1 + ` … ` }` | 0.27 | 10.2 | 0.58 |
| `c switch { 1 => 1 + ` … `, _ => 1 }` | 0.31 | 15.5 | 0.84 |
| `a.A(x => ` … `).B()` | 33.0 | 28.7 | 0.46 |
| `F(x => ` … `, 1)` | 24.0 | 23.2 | 0.47 |
| arguments of a base type: `F(1, ` … `)` | 0.27 | 14.7 | 2.1 |
| `for` condition: `1 + (` … `)` | 0.07 | 4.0 | 1.5 |
| `for` initializer: `F(1, ` … `)` | 0.13 | 15.3 | 2.3 |
| `F(1, c > 1 ? 1 : 2 + [1, (` … `)])` | 0.58 | over 50 | 5.5 |

- **Never slow:** nested `for` headers (before 1.7 s, after 1.1 s; 2.2 s and 2.1 s for a block in the header), nested `? :` without a call, tuples, and tuples or lambdas around blocks.
- **The number of runs no longer grows.** For example, `F(1, ` … `)` takes 26 runs and `[1, ` … `]` 31 at every nesting from 100 to 800. The shapes that nest in the front of the line or around braces take 2.
- **Growth.** From nesting 400 to 800 the time grows by a factor of 1.2 to 2.7. From 800 to 1600 it grows by up to 4.5, and the output also grows by 4: n nested levels give about n lines indented by up to n levels. Time in proportion to the nesting itself is therefore not reachable for these shapes. The output at nesting 1600 has up to 77 million characters.
- **Limits of the table.** The 400 to 1600 figures were taken partly beside another measurement. At limit 80 the factors are about the same.
- **Cost test hint:** the run count is what broke. A ratio of two nestings measures it, but the output grows with the square of the nesting, so a bound for linear growth does not fit. A control input that is already wrapped, or a count of the phase runs, does not have this problem.

The trace fixture through the Release CLI (`--check`, limit 150, process start included):

| Nesting | `origin/main` | after |
|---|---|---|
| 50 / 100 / 200 / 400 | 1.9 (first start) / 0.4 / 0.4 / 0.5 s | 0.4 / 0.4 / 0.6 / 0.8 s |
| 1600 | 1.4 s | 2.2 s |
| 4800 | 3.1 s | 6.3 s |
| 6400 | 3.9 s | reported as an error: insufficient stack |

The last row: with its default stack, the CLI reports "Insufficient stack" for this fixture from a nesting between 4800 and 5600 on; `origin/main` does so between 6000 and 7000. `origin/main` reports it at 6400 as well when the author wrote the line breaks. The trace has a larger stack and is not affected.

### Not repaired: nested `orderby` clauses

`from y in a orderby y.A, y.B select (` … `)` still needs about 4 runs per level: 386 runs and 8 to 10 s at nesting 100, 40 s at 200. At nesting 25 it takes 2.7 s on `origin/main`, 2.9 s before, and 1.8 s now. A break in front of a clause takes its mark, so the clause is joined and measured again. `origin/main` has this behavior, and I left it.

### Output comparison

Output of 1d3427c against my code, by hash. No file differs in any of these runs:

- **Final code:** 2432 C# files of the repository at 40, 80, and 150 characters, and 5500 generated files at 35, 70, and 90 (3000 files at 35 and 70, 2500 others at 90).
- **Code before the last change, which only replaced how `SpansMultipleLines` walks the tokens:** the repository's files at 60, and generated files at 30, 50, 110, and 150.
- **Earlier states of my code:** 7000 generated files at 20, 30, 40, 60, 80, 100, and 120. I did not repeat these on the final code, apart from 3000 of them at 30.

The generated files hold random nested code of all constructs, with authored line breaks, and in part comments and verbatim and raw strings.

The generated files found three mistakes in my first versions that the repository's files did not show; all are corrected.

### Policy owners

- Which break point goes first: `rg -n "SelectFirst|BreaksFirst" src` finds `OverlongLine` only.
- Which lists get one element per line: `rg -n "GetCountingToken" src` finds `JoinedConstructUtilities` as the owner; `WidthConstructSurroundings` adds the array initializer to it.
- Which construct owns a line: `SyntaxIndentationUtilities.IsOwningConstruct`; `LineStartOwners` and `ListElementInteriorUtilities.FindOwningConstruct` both ask it.

### Production diff size

Whole run against `origin/main`: 25 files under `src`, 2056 insertions, 345 deletions. This round: 10 files, 992 insertions, 185 deletions, documentation comments included. New types, all internal: `LinePiece`, `WidthConstructSurroundings`, `LineStartOwners`.

### Deleted special cases

_N/A._

### Tests run

Release, on the final code, 0 warnings. "Discovered" is the number `--list-tests` gives.

| Project | Result | Discovered |
|---|---|---|
| Tooling, whole, deep nesting included | 629 passed, 0 failed, 8 min | 629 |
| Formatter, whole, without the cost tests | 12755 passed, 0 failed | 12755 |
| Architecture, whole | 367 passed, 0 failed | 367 |
| Cost tests, alone | Analyzer 33 passed; Formatter 34 passed, 1 failed (below) | – |
| Analyzer: RH3202, RH5102, RH5111, RH5115, RH5302 | 823 passed | focused |
| CLI: maximum line length and wrap | 103 passed | focused |

The self-hosting tests were not run.

### Disputed tests or scope

1. **`LongExpressionCostTests.NestedWrappedTypeArgumentListsCostAboutAsMuchAsOnOneLine` fails.** It allows the wrapped lists 4 times the memory of the same lists on one line. Both inputs became cheaper, the control much more:

   | | Wrapped | Control | Ratio |
   |---|---|---|---|
   | Before (sum of the phases) | about 204 MB | about 108 MB | about 2 |
   | After (the test's own figures) | 111 MB | 15 MB | 7.6 |

   What is left is 99 MB in the line-break phase, unchanged from 1d3427c: `LineBreakListRewriter` joins nested type argument lists level by level. The indentation phase had hidden it. Either the test gets another bound or control, or that join is rewritten to work once per file.
2. **FMT-PIPE-042 says the wrap "MUST NOT compute a length ahead of the phases".** The wrap still measures the lines the phases wrote, but it now also concludes that a piece of such a line stays too long in every column. It predicts no column and no length, only a lower bound. The spec author should decide whether the sentence needs a clause for this.
3. **Scope.** The changes to `ListElementAligner`, `SpansMultipleLines`, and the array rewriter speed up code that existed before this change. Without them one run at nesting 400 takes about 0.8 s in the indentation phase alone.

### Architecture findings

_None._

### Follow-up candidates

- **Blank line in front of nested parenthesized patterns (adjacent-fix candidate, a few lines in `LineBreakInitializerRewriter.VisitParenthesizedPattern`).** `origin/main` writes a blank line in front of the element when the author's `((` stands in column 1: `o is [1,⏎((int⏎or 2))]`. With any indentation in front of `((` it does not. The space the wrap writes keeps the wrap clear of it.
- **Nested `orderby` clauses**, as described above. The input is rare: queries nested in the `select` of each other, over the limit.

### Processes and files

My worktrees, the measuring program, and the generated files are deleted, and no process of my runs is left. The machine restarted once during this work (about 01:16 UTC). The files were intact, and every test result and time in the tables was taken after it.
