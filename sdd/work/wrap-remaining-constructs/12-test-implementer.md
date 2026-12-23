# Test implementer — wrap-remaining-constructs, cost of nested code

Role: test implementer
Commit: the commit that adds this file; production code as of 6c8141a
Verdict: tests written

My prompt carried no suspected cause and no hoped-for verdict. The tests cover both issues at once, so everything is in *Whole run*. Paths are below `tests/Reihitsu.Formatter.Test/Regression/FullPipeline/`.

## Issue thoenissen/Reihitsu#2229

See *Whole run*.

## Issue thoenissen/Reihitsu#2230

See *Whole run*.

## Whole run

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LongExpressionCostTests.NestedWrappedTypeArgumentListsCostAboutAsMuchAsOnOneLine` (changed: both inputs nest 100 deep instead of 400; the bounds stay 4 and 8) | FC-046 | `AssertCostComparableToControl` | passes: memory ratio 2.6, time ratio 1.6 to 2.3 |
| `WrapByWidthNestingCostTests.NestedCodeOverTheMaximumLineLengthTakesNoMoreRunsWhenItIsNestedDeeper` (new class, 8 rows, LF and CRLF each) | FC-046 | `FormattingPipeline.ObserveContexts` | passes |

The second test carries no requirement tag: FMT-PIPE-042 allows the wrap to save the runs (MAY) and does not demand it.

### Decision 15: the claim, and the changed test

The claim of `11-implementer.md` holds. Measured with a separate program, at nesting 400 without a maximum line length:

| | Wrapped | Control | Ratio | Line-break phase, wrapped | Indentation phase, each |
|---|---|---|---|---|---|
| 1d3427c | 206.8 MB | 110.2 MB | 1.9 | 98.7 MB | 100.0 MB |
| Now | 111.1 MB | 14.5 MB | 7.7 | 98.7 MB | 4.3 MB |

- **What the test was written against.** It came with the one judgment `SpansLinesAfterThisPass` (thoenissen/Reihitsu#2226): the cost of judging each element again for every list around it, against lists on one line. The join's own cost already grew with the square of the depth then.
- **Why the depth and not another control.** At 400, nested wrapped index lists cost as much as the input (110.8 MB), but the same code judges them, so they would grow together with it. Nested wrapped tuple types and argument lists cost 11 to 16 MB, no more than the one-line lists, so they do not help either. The cost of the one-line lists now grows with the depth. The ratio by depth is 1.6 at 50, 2.6 at 100, 3.7 at 150, 4.3 at 200, 7.7 at 400.
- **Proof.** In worktrees I added one more layout of the element per list (`_ = element.NormalizeWhitespace();` at the start of `SpansLinesAfterThisPass`):

| Code | Test | Result |
|---|---|---|
| 1d3427c with that line | old, nesting 400 | fails on time only: ratio 55 (limit 8); its memory ratio is 3.5 |
| 6c8141a with that line | changed, nesting 100 | fails on memory: 20.6 MB against 3.8 MB, ratio 5.4 (limit 4) |

So the changed test still rejects a cost the old one rejected, and now through the memory, which does not depend on the machine. The added line is my model of the cost, not the historical code.

A lighter change is caught by neither: removing the check in `IsMultiLineAfterChainLayout` that skips elements on one line changes the memory by less than 0.1 MB.

### Nested code over the maximum length

The new test formats each shape at nesting 20 and 40 with a limit of 40 characters. It asserts that every level breaks (at least 20 more lines) and that the deeper input runs no more phases. It counts phases and measures no time, so it is not in the category `Cost` and is part of the default run.

| Row | One level | Phases at 20 and 40 on 1d3427c |
|---|---|---|
| Operator and parentheses | `1 + (` … `)` | 273 and 533 |
| Parentheses in front, called | `(` … ` + 1)(0)` | 273 and 533 |
| Conditional in a call | `F(k > 1 ? 1 : ` … `)` | 273 and 533 |
| Call | `F(1, ` … `)` | 273 and 533 |
| Collection expression | `[1, ` … `]` | 273 and 533 |
| Property pattern | `{ A: 1, B: ` … ` }` | 273 and 533 |
| Lambda block | `1 + F(() => { return ` … `; })` | 273 and 533 |
| Switch expression | `k switch { 1 => 1 + ` … `, _ => 1 }` | 273 and 533 |

On 1d3427c, in a worktree, all 8 rows fail on the phase count: 21 runs of 13 phases at nesting 20, 41 at 40. On the current code the runs are the same at both depths (2 to 9, by shape).

The 8 rows take 1 to 2 s together. The changed test takes about 0.3 s per run.

### Not covered, and why

- **The cost of one run at deep nesting** (the changes to `ListElementAligner` and `SpansMultipleLines`): the new test does not see it, because it counts runs. The worklist asked for the runs. No test I know of fails when only this cost comes back.
- **The other shapes of the table in `11-implementer.md`:** left out to keep the time small. I checked the run count for three of them (`F(` … `, 1)`, positional patterns, array initializers), and it is the same at nesting 20, 40, and 80.
- **Nested `orderby` clauses:** still about 4 runs per level by `11-implementer.md`, as on `origin/main`; a row would fail.

### Commands and results

- `scripts/build.sh`: 0 warnings, 0 errors. A doc comment was reworded after it.
- `scripts/test.sh --no-build --project cost --filter "FullyQualifiedName~Reihitsu.Formatter.Test"`, three times alone on an idle machine: 35 passed, 0 failed each time, 84 to 91 s. Three earlier runs beside a leftover measuring process of mine, which used one core, also passed.
- The same with `FullyQualifiedName~Reihitsu.Analyzer.Test`: 33 passed, 0 failed, once, beside that same process.
- `scripts/test.sh --no-build --project formatter --filter "FullyQualifiedName~WrapByWidthNestingCostTests"`: 8 passed, 0 failed, three times after the final build.
- `scripts/test.sh --no-build --project architecture`: 367 passed, 0 failed.

### Formatting

The new file is formatted. `LongExpressionCostTests.cs` keeps lines over 150 characters: formatting it wraps about 40 places unrelated to this change, which I left to the later rewrite step.

### Processes and files

The worktrees and the measuring program are deleted. I stopped the measuring process and the build servers my runs had started; no process of my runs is left.

### Follow-up candidates

_None._
