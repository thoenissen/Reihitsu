Role: implementer
Commit: the commit that adds this file (parent 068b2cf)
Verdict: test disputed

All handed-over tests pass except 6, disputed below. The prompt carried no intended fix or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/WidthWrap/WidthWrapper.cs` | New. Finds the lines over the maximum in a laid-out document and breaks one break point per line, unless a line in front can still move it | FMT-BREAK-077, FMT-BREAK-078, FMT-BREAK-084, FMT-BREAK-085 |
| `src/Reihitsu.Formatter/Pipeline/Core/WidthWrap/WidthConstruct.cs` | New. `Create` is the one statement of which constructs break, which hold others back, and which gaps they have | FMT-BREAK-082, FMT-BREAK-083, FMT-BREAK-086, FMT-BREAK-088 |
| `src/Reihitsu.Formatter/Pipeline/Core/WidthWrap/OverlongLine.cs` | New. Selects the break point that breaks first | FMT-BREAK-079, FMT-BREAK-080, FMT-BREAK-081, FMT-BREAK-086 |
| `src/Reihitsu.Formatter/Pipeline/Core/WidthWrap/MovedLines.cs` | New. Names the lines a break can move, without computing a column | FMT-BREAK-077 (*A line that another break moves*) |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/WrappedOrderByClauses.cs` | New. Annotation on the clauses whose line breaks the wrap wrote; removed from the output | FMT-BREAK-088, FMT-PIPE-042 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/PrimaryConstructorBaseListRewriter.cs`, `LineBreakPhase.cs`, `ContinuationJoinRewriter.cs` | New rewriter owns the gap between a primary constructor's `)` and the base list's `:`; the join rewriter leaves that gap to it | FMT-BREAK-087, FMT-BREAK-041 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs` | A marked `orderby` clause keeps its line breaks | FMT-BREAK-088 |
| `src/Reihitsu.Formatter/Pipeline/FormattingPipeline.cs`, `ReihitsuFormatter.cs`, `Data/FormattingContext.cs` | `ExecuteDocument` repeats phases and wrap; the two whole-document entry points call it | FMT-PIPE-042, FMT-PIPE-040 |
| `src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand.cs` | `--max-line-length`, else the nearest configuration file, else 150; wraps as the formatter does | `scripts/README.md` |
| `src/Reihitsu.Cli/MaximumLineLengthValue.cs`, `Program.cs` | The option name, its values, and its error have one owner for the CLI and the trace | CLI-025 |
| `sdd/formatter-architecture.md`, `Code owners` of three specs, `sdd/specs/README.md` | The new types are named | - |

## Policy owners
- What an accepted length is: `rg "TryParseWholeNumber|max-line-length" src --type cs` finds `MaximumLineLengthValue` only, used by `Program` and `PipelineTraceCommand`. `--max-parallelism` uses the same number check.
- What a chain and its links are: `rg "FluentChain\." src --type cs`; `WidthConstruct` reads `FluentChain`.
- Whether a gap holds a line break: `SyntaxTriviaUtilities.AreSeparatedByEndOfLine`; inserting one: `LineBreakTriviaUtilities.AppendEndOfLine`. Both reused.
- The gap in front of a base list's `:`: `ContinuationJoinRewriter`, and for primary constructors `PrimaryConstructorBaseListRewriter`; `PlacesBaseListOf` separates the two.

## Production diff size
`git diff --shortstat` over `src` for this commit: 15 files changed, 1151 insertions, 63 deletions. New types: `WidthWrapper`, `WidthConstruct`, `OverlongLine`, `MovedLines`, `WrappedOrderByClauses`, `PrimaryConstructorBaseListRewriter`, `MaximumLineLengthValue`; all internal.

## Deleted special cases
_N/A._

## Tests run
Release build, 0 warnings and 0 errors. Filters are those of `05-test-implementer.md`, with `ContinuationJoin|BaseTypeList` added for the formatter and `ProgramTests` for the CLI.

| Project | Result |
|---|---|
| formatter | 607 of 613 pass; the 6 failures are disputed below |
| cost | 33 of 33 pass |
| CLI | 220 of 220 pass |
| analyzer | 591 of 591 pass |
| playground | 11 of 11 pass |
| architecture | 331 of 331 pass |

Before the change the formatter filter failed 94 of 538, as handed over. I did not see the other projects fail before the change.

Corpus, a copy of `src/` and `tests/` (2396 files, taken shortly before the last change to `WidthWrapper` and `OverlongLine`), formatted twice by the CLI:

| Maximum | First run | Second run | Changed by the second run |
|---|---|---|---|
| 150 | 43.7 s, 829 files changed | 28.6 s | 0 files |
| 80 | 60.7 s, 1939 files changed | 30.3 s | 0 files |

An earlier build also ran the corpus without a limit (24.6 s and 25.8 s, 0 files changed by either run) and at 30 and 1 (second run changed 0 files). Removing all whitespace, the output equals the input in all but 4 to 8 files. Those I read (four) differ in the braces of a switch whose section now spans several lines (FMT-SWITCH-001), and with braces removed too, no file differs at any maximum.

Generated code: files of nested calls, chains, lambdas, queries with several orderings, tuples, and initializers, formatted twice each at 150, 120, 100, 80, 60, 40, 20, and 5. The first version changed 2 of 4000 files again in the second run at 150. The fix is that a line waits while a line in front that can move it still has a break point. With it, 0 of about 2000 files, both failing ones included, change again at any of the eight widths.

## Disputed tests or scope
Disputed tests:

1. `ParameterListBreaksInFrontOfTwoBaseTypes`, `ArgumentsOfTheBaseTypeBreakWhenTheirOwnLineIsTooLong`, `ParameterListOfARecordBreaks`, and the row `One base type` of `WrapByWidthHeldBackTests.BaseListOfAUnionHoldsItsCaseTypesBack` pass under LF and fail under CRLF. They expect `\r\n`, but their input is one line and holds no line break, for which FMT-PIPE-007 requires `Environment.NewLine`, `\n` on Linux. `FormatterPass.FormatDocumentText` falls back to the text the phases laid out, which holds no line break here either. The layout is right: with a `// x` line and CRLF in front, the CLI gives the expected text of the first two with `\r\n` throughout. Either the helper or the four inputs need a line break.
2. `BaseListBehindAParameterListOverSeveralLines`, row `Line break in a comment`: for `class C(int a, /* b⏎ c */ int d) : IA;` it expects `int d` on a line of its own. FMT-BREAK-012 counts lines as SHARED-BLANK-008 does, where a line break inside a comment does not count, so the list is single-line and its elements must stay. The formatter gives `class C(int a, /* b⏎ c */ int d)⏎    : IA;`; the base list part of the row (FMT-BREAK-087) holds.
3. `SpecExampleTheOutermostBreakPointBreaksFirst`, and with it the example of FMT-BREAK-079 and the same example in `sdd/changes/2026-12/wrap-by-width.md`: with the maximum 80 they break the arguments of `Join`, because "the line of `.Select(…)` is still too long". That line has 73 characters, so FMT-BREAK-077 forbids the break. The example needs a longer line or a smaller maximum.

Missing test: nothing handed over covers the instability above. The statement `var v3` below is the one that failed at 150 (in a method of a class); I did not reduce it.

```csharp
var v3 = (from q in x1 orderby (((p, q) => (from q in bb orderby x1 descending, someName, value descending select bb)) ? x1?.M0()?.M1((value && x1), someName.M0(bb, bb, someName)) : someName) descending, value select (from q in x1 orderby a.M0((from q in a orderby someName descending, bb descending, value select value), a.M0(value, someName, value).M1()?.M2().M3(someName)) descending, Call((someName, bb), (from q in someName orderby someName descending, x1 descending select bb)), ((bb, x1) ? $"t {x1} u" : $"t {value} u"), x1 select new Foo(bb, (from q in x1 orderby bb, a, a descending select x1)) { A = (x1 ? a : bb), B = (bb ? someName : someName) }));
```

Not stated in the specs: FMT-BREAK-077 says that a line another break moves is measured behind that break. It does not say that the line also waits for breaks the line in front has not made yet. The code does so, because FMT-PIPE-004 fails otherwise. The spec author may want to add it.

Scope: `MaximumLineLengthValue` is a new owner shared by `Program` and the trace. The repetition has no upper bound in the code; its end rests on the argument in FMT-BREAK-077 and FMT-PIPE-042, and no run above failed to end.

## Architecture findings
None.

## Follow-up candidates
None.
