Role: implementer
Commit: 5f0bbed
Verdict: tests pass

Repair round 1: finding 1 of `24-auditor.md` with answer 15A and decision 21, for thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230 together. My prompt carried no intended fix or suspected cause; it named the owners to prefer, which fitted.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `JoinedConstructLineBreakRewriter`, `LineBreakPhase` | A step of its own, behind the rewriters that write line breaks and in front of the one that places the braces of an array: every break point (`WidthConstruct`) outside braces in a `for` header whose last token starts on a later line than its first one gets all its unbroken gaps broken. No list of constructs or causes: the header is joined by then, so a line break that is left has to stay | FMT-BREAK-099 |
| `WidthWrapper`, `WidthWrapMarks` | The mark of a `for` statement holds how many line breaks next to a comment, a directive, or disabled text its header had. Once the phases have run and the header holds more, it loses the mark, so the phases join and lay it out again | FMT-BREAK-099, FMT-PIPE-042 |
| `WidthConstructSurroundings`, `RootConstruct`, `ReihitsuFormatterHelpers` | Two facts, `ForHeader` and `IndexOrSize`; all three facts about headers, tuples, and indexes come from the surroundings the wrap uses | FMT-PIPE-024 |
| `JoinedConstructUtilities` | `LiesInJoinedConstruct` is gone, a second statement of the same walk | FMT-PIPE-024 |
| `WidthConstruct` | `Create` takes whether the node ends a method chain, which a node-level root reads from its fact | FMT-PIPE-024 |
| `LineBreakTriviaUtilities` | `EndLineInGap` moved here from `WidthWrapper`; both callers use it | FMT-BREAK-077 |

The line breaks are counted behind the phases, not where the wrap writes them, because a phase can write one as a consequence: the wrap breaks the array in `new[] /* c */ { … }` or the chain in `( /* c */ 2 or > 3 )`, and the phase then starts a line behind the comment. Reacting only to the wrap's own line breaks left 5 of about 23,700 generated headers unstable.

## Policy owners

- Break points and gaps: `rg "WidthConstruct.Create"` gives `WidthWrapper` and `JoinedConstructLineBreakRewriter`; the statement is `WidthConstruct` alone.
- What stands in a header, a tuple, an index: `rg "IsInForHeader|IsInTuple|IsInIndexOrSize"` gives `WidthConstructSurroundings` and its readers. `JoinedConstructUtilities.GetJoinedGaps` still walks headers itself, as before.
- Line break in a gap: `rg "EndLineInGap"` gives `LineBreakTriviaUtilities` and its two callers.

## Production diff size

Run: 368 files changed, 6766 insertions(+), 2108 deletions(-). This round: 10 files changed, 357 insertions(+), 72 deletions(-). No new type.

## Deleted special cases

_N/A._

## Stability

Harness outside the repository, one process, Release build of this commit. Inputs hold `for` headers with every construct of the change in all three parts, nested up to four levels, with code between braces, multi-line strings, nested `? :`, tuples, indexes, and sizes, at 30 to 150 characters, on one line, with random line breaks, and with `/* */`, `/* */` over two lines, and `//` in any gap.

| Check | Result |
|---|---|
| 60,000 inputs (35,638 formatted, 24,362 refused as unsupported, mostly for a comment in a refused gap) | Second run changes none; no token or comment lost; no line over the limit with a break point left; no header or break point broken in part |
| Seeds 0 to 10,000 with the head before this change | 32 unstable, now 0 |
| 3,583 inputs with CRLF | Same layout as with LF |
| 2,058 headers without a comment or multi-line string, written on one line and with random line breaks outside braces | Same output |
| 17,915 targets through `FormatNodeInDocumentAsync` in headers formatted without a limit | 182 change the document; see *Disputed tests or scope* |

The two gaps `26-test-implementer.md` left out (a comment between `new[]` and `{`, a `/* */` that starts a line in front of an operator) are among the inputs and stable. The first has no test and needed the counting above.

## Output outside headers

Identical to the head before this change: all 2,442 `.cs` files of the repository at 150, 100, 70, and 40, and 8,929 generated `if`, `while`, `foreach`, call, and declaration statements. `scripts/format.sh --force src tests scripts` changes no file, so there is no second commit.

## Cost

One header with 25, 50, 100, and 200 constructs at limit 100, against the head before this change: memory grows by the same factor per doubling. A header in which the wrap breaks a gap next to a comment costs about twice as much as before, since it is laid out twice; many comments share one repetition (200 nested lists with a comment each: 74 MB before, 144 MB now; 200 siblings: 29 and 30 MB). Without a comment the cost is up by about a tenth or less. The corpus takes the same time within the noise.

One shape grows with the square, before this change as well: an invocation of an invocation, `f(a, b)(a, b)…`, in a header breaks one list per run, with or without comments (200 calls: 1,240 MB before, 1,364 MB now; with comments 1,422 and 3,029 MB). See the follow-up candidate.

## Tests run

Release, on the tree of this commit; `scripts/build.sh`: 0 warnings, 0 errors.

| Command (`scripts/test.sh --no-build`) | Result |
|---|---|
| `--project formatter` (without the cost tests) | 13083 passed, 0 failed |
| `--project architecture` | 367 passed, 0 failed |
| `--project selfhosting --filter "FullyQualifiedName~FormatterSelfHostingTests\|Name~RH2008\|Name~RH2111\|Name~RH7103\|Name~RH2009"` | 6701 passed, 0 failed |
| `--project analyzer`, RH0001, RH3202, RH5111, RH5301, RH5302, RH5307 | 998 passed, 0 failed |
| `--project cli`, maximum line length, `FormatCommandHandler`, `ProgramTests` | 330 passed, 0 failed |
| `--project cost`, alone | 33 and 35 passed, 0 failed |

The build and compiler servers of my runs are stopped. My harness and its output are in `/tmp/impl27`.

## Disputed tests or scope

- **A string over several lines that ends a construct (for the spec author).** The example of FMT-BREAK-099 and its test keep `text != @"first⏎second"` on its line, although a comparison with a string is a chain of FMT-BREAK-089. I read "between its first and its last token" literally: a line break inside the last token does not count, one inside the first does (`is @"b⏎c" or 1` is stacked, as its test asks). An interpolated string (`$@"…"`) consists of several tokens, so `text != $@"first⏎second"` puts `!=` on a line of its own. Both are stable, and no example shows the second; the text could say so.
- **Wording (for the spec author).** FMT-BREAK-099 and FMT-PIPE-042 speak of a gap next to a comment the wrap breaks. The same join is needed when a phase breaks it because of the wrap (`new[] /* c */ {`).
- **Targets that are a fragment of a construct.** The 182 targets are fragments whose line break the rest of the construct causes: `orders.Skip(1)⏎.Any` without its arguments, a nested `? :`, a parenthesized one, and patterns laid out from another column. The same kinds change before this commit (144 against 288 in one sample of 29,580); more are found because more chains are stacked. FMT-PIPE-024 gives no fact for them, and I did not check whether a code fix formats such a fragment.

## Architecture findings

_None._ The one of `24-auditor.md` is closed as decision 19 states: the line breaks that stay decide in the join and in the stacking.

## Follow-up candidates

- Cost, rare: a line in a file with a `for` header or an `orderby` clause breaks only its last break point per run (`keepsBreakPointsInFront` in `WidthWrapper`), so `f(a, b)(a, b)…` costs the square of the calls. Same before this round; no corpus hit measured.
