# Implementer — wrap-remaining-constructs

Role: implementer
Commit: the commit that adds this file
Verdict: test disputed

Every requirement of the change is implemented. Eleven test cases still fail (8 in the formatter tests, 3 in the tooling tests); I dispute all of them and changed none. No prompt carried an intended fix. Paths are below `src/Reihitsu.Formatter/` unless they start with `sdd/` or `tests/`.

## Issue thoenissen/Reihitsu#2229

### Changes

| File | What changed | Requirement |
|---|---|---|
| `Pipeline/Core/WidthWrap/WidthConstruct.cs` | Operator chains, conditional expressions, pattern chains, delimited patterns, collection expressions, element and array initializers, base lists, and `for` headers are break points. A comparison with a literal, a single element, and a tuple type are none. "Held back" is gone | FMT-BREAK-086 (retired), 089 to 097, 099 |
| `Pipeline/Core/WidthWrap/OverlongLine.cs`, `WidthWrapper.cs` | A line receives every break point it is a line of, whichever line holds the unbroken gaps. The guard of a `case` label waits for its pattern. Whether a line waits is decided by the line, not by the gap. Nothing in a tuple is collected, apart from code between braces | FMT-BREAK-077, 079, 080, 082, 098, 100 |
| `Pipeline/Core/WidthWrap/MovedLines.cs` | Breaking a `for` header does not move the body, so the body need not wait another run | FMT-BREAK-077 |
| `Pipeline/Core/Utilities/WidthWrapMarks.cs` (was `WrappedOrderByClauses.cs`) | One mark for `orderby` clauses and `for` headers the wrap broke | FMT-BREAK-088, 099 |
| `Pipeline/Core/Utilities/JoinedConstructUtilities.cs` (new) | The one statement of what lies inside a `for` header or a tuple, and which gaps are joined | FMT-BREAK-063, 099, 100 |
| `Pipeline/LineBreaks/Rewriter/JoinedConstructJoinRewriter.cs` (new) | Removes the authored line breaks before every other rewriter runs | FMT-BREAK-063, 099, 100 |
| `Pipeline/LineBreaks/Rewriter/JoinedConstructLineBreakRewriter.cs` (new) | After every other rewriter, one part or one element per line where a line break is left or the wrap broke the header | FMT-BREAK-099, 100 |
| `Pipeline/LineBreaks/Utilities/JoinedLineStarts.cs` (new) | Puts the indentation back where a joined token starts a line again, so the phase alone leaves a final output unchanged | FMT-PIPE-027 |
| `Pipeline/LineBreaks/LineBreakPhase.cs`, `LineBreakListRewriter.cs`, `Pipeline/FormattingPipeline.cs` | Wiring of the rewriters and the mark | FMT-PIPE-042 |
| `Pipeline/Indentation/Contributors/ForHeaderContributor.cs` (new), `LayoutComputer.cs` | The column of the parts | FMT-INDENT-042 |
| `sdd/specs/README.md`, `line-breaks.md`, `line-breaks-joins.md`, `indentation.md` | Only the `Code owners` rows, for the new and renamed types | – |
| `sdd/formatter-architecture.md` | The renamed mark and the two rewriters | – |

### Disputed tests

1. **`WrapByWidthListTests.BaseListBehindAParameterListBreaksAfterIt`, row "Base list that is still too long".** The line `    : B(aaa), IAaaaaaaaaaa, IBbbbbbbbbb;` has exactly 40 characters, the limit of the test, so it fits (FMT-BREAK-077, 096). One more character in a name makes the row what its name says.
2. **`ForHeaderLayoutTests.PartOfAHeaderBreaksWhenItsLineIsStillTooLong`, row "Pattern chain in the condition".** The line `             i is 11111111 or 222222222;` has exactly 40 characters as well (FMT-BREAK-099).
3. **`WrapByWidthListTests.BaseListBreaksBetweenItsBaseTypes`, row "Constraint behind the base list".** The first run of the phases puts `where` on a line of its own, as before this change. The only line of the base list is then `class C<T> : IA, IB`, with 19 characters, and nothing breaks it (FMT-BREAK-077, 096).
4. **`ForHeaderLayoutTests.CommentWithoutALineBreakKeepsTheHeaderOnOneLine`, row "In front of a semicolon".** The header line has 43 characters. The comment stands in front of code, so it counts (FMT-BREAK-078), and the header gets one part per line. A shorter header tests what the name says.
5. **The helper `LengthWrappedForHeaders.GetLineLength`.** Four cases of `ForHeaderLayoutTests` fail through it: `HeaderBreaksFromOneCharacterOverTheMaximum`, rows "Header, 41 characters" and "Header on three lines whose joined line is too long"; the row "Condition only"; and `OnlyTheLineBreakPhaseRunAloneJoinsAWrappedHeader`. The helper measures the text the line-break phase returns. That phase writes only the minimal separator (FMT-BREAK-031), so it returns `for (var i = 0;i < aaaaaaa;i++)`, two spaces shorter than the 41 characters the header has when it is formatted. The formatted output of these cases is the expected one; only the check of the phase run alone fails. `LengthWrappedOrderByClauses` measures the line with its spaces for the same reason.

### Follow-up candidates

_None._

## Issue thoenissen/Reihitsu#2230

### Changes

The table of the first section covers both issues. In addition:

| File | What changed | Requirement |
|---|---|---|
| `Data/Enumerations/RootConstruct.cs`, `Utilities/ReihitsuFormatterHelpers.cs` | The fact "Joined construct" of a node-level root | FMT-PIPE-024 |
| `Pipeline/Core/Utilities/KeptParts.cs` | Where a rewriter breaks a gap of a kept part that an earlier one joined, the gap is put back as written. Without it, a kept part with a tuple or header that has to stand on several lines would lose the line breaks its layout needs | FMT-PIPE-035 |

### Disputed tests

6. **`TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit`** (`tests/Reihitsu.Tooling.Test`), rows 151 LF, 151 CRLF, and 187. The test needs a construct that stays on a line over the limit and uses a wrap in front of `||`. Its own summary says it needs another construct once the formatter wraps operators; FMT-BREAK-089 now does.

### Follow-up candidates

_None._

## Whole run

### Policy owners

- What lies inside a `for` header or a tuple: `rg -n "ForStatementSyntax|TupleExpressionSyntax|ParenthesizedVariableDesignationSyntax" src/Reihitsu.Formatter/Pipeline` finds `JoinedConstructUtilities` as the only owner of the join. The gap behind a header's `;` is also `JoinedGapUtilities`' (FMT-BREAK-041), which the change doc keeps; the new layout runs behind it.
- What the wrap breaks: `rg -n "WidthConstruct.Create" src` finds one caller, `WidthWrapper`.
- Which constructs count a removed line break: `JoinedConstructUtilities.GetCountingToken` lists the constructs of FMT-BREAK-022 that `LineBreakInitializerRewriter` lays out.

### Production diff size

18 files under `src`, 1221 insertions, 317 deletions. New types, all internal: `JoinedConstructUtilities`, `JoinedConstructJoinRewriter`, `JoinedConstructLineBreakRewriter`, `JoinedLineStarts`, `ForHeaderContributor`. `WrappedOrderByClauses` is renamed to `WidthWrapMarks`. Some lines are older code of these files that `scripts/format.sh` now wraps at 150 characters.

### Deleted special cases

_N/A._

### Tests run

The whole projects ran in Release. `WidthConstruct.cs` was then refactored, and the second column was run on the committed tree.

| Project | Whole project | On the committed tree |
|---|---|---|
| Formatter | 8 failed (disputes 1 to 5), 12737 passed | the same |
| Analyzer | 17262 passed | RH3202, RH5102, RH5111, RH5115, RH5302: 823 passed |
| CLI | 703 passed, 1 skipped | maximum line length: 76 passed |
| Tooling | 3 failed (dispute 6), 572 passed | not repeated |
| Core | 1071 passed | not repeated |
| Playground | 179 passed | 179 passed |
| Architecture | 331 passed | 331 passed |
| Cost tests, alone | – | 33 and 35 passed |
| Self-hosting without the formatter rows | – | 1 failed, 442 passed; the failure is `WorkingDocumentsDirectoryContainsNoFiles`, caused by this run's working documents |

The formatter rows of the self-hosting tests were not run. They stay red for files I did not touch; the 17 C# files I changed need no formatting.

### Checks outside the tests

- A copy of the repository's 2423 C# files was formatted at 80, 60, and 40 characters. Every run ends, and a second run changes nothing. Apart from whitespace, 7 files differ at 80 and 60 and 8 at 40. I compared four of them at 40, and they differ only in braces.
- `--check` over the same files takes as long as on `main` without a maximum (about 34 s each), and about 58 s instead of 54 s at 150 characters.

### Missing test

No test covers the change in `KeptParts`. I checked it with a temporary test, now removed: the layout-only mode on the argument list of `Outer(…)`, with the arguments as parts, one of them `(new X⏎{⏎A = 1⏎},⏎2)`, another a lambda with a `for` header on three lines around a block. Both keep their line breaks. The test implementer should add it.

### Note

A check wrote to `/tmp/e`, a directory another role had left there: the formatter ran over its four `e.cs` files. Nothing in the repository is affected.

### Architecture findings

_None._
