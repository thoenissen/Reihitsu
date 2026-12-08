Role: implementer
Commit: 091423e
Verdict: test disputed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The shape follows decision 10 in 00-lead.md, which reuses the existing later-joins judgment and adds no fourth one.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs` | `HasElementSplitSignal` now judges every element only with `IsMultiLineAfterLaterJoins`, the judgment index lists and indexer parameter lists already use: attribute formatting, then chain layout. Before, it also counted `IsMultiLineAfterChainLayout` on the element as written, so a line break that `AttributeTargetFormattingRewriter` joins later in the pass still wrapped the list. Elements without attribute lists get the same result as before, because `IsMultiLineAfterLaterJoins` falls through to `IsMultiLineAfterChainLayout`. The `<remarks>` of `HasElementSplitSignal` and the summary of `IsMultiLineAfterLaterJoins`, which names its callers, were updated to match (FC-031). | FMT-BREAK-062, FMT-BREAK-012 |

## Policy owners
- `rg -n "_attributeFormatter.Visit|IsMultiLineAfter(LaterJoins|AttributeFormatting|ChainLayout)\(" src --type cs`: every hit is in `LineBreakListRewriter.cs`. They are `IsMultiLineAfterAttributeFormatting` (angle-bracket lists), `IsMultiLineAfterChainLayout`, `IsMultiLineAfterLaterJoins`, and the new single call in `HasElementSplitSignal`. No private copy was added. This removes one of the three judgments the skeptic counted for FMT-BREAK-012 lists: `HasElementSplitSignal` now uses the same one as FMT-BREAK-014 and FMT-BREAK-058. `IsMultiLineAfterAttributeFormatting` stays for the angle-bracket lists, which belongs to thoenissen/Reihitsu#2149.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 8 insertions(+), 9 deletions(-). No new type and no new member.

## Deleted special cases
_N/A._

## Tests run
Debug configuration, on 091423e:
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ParameterAttributeJoinInsideListTests|FullyQualifiedName~AttributeListStructuralFinalOutputTests|FullyQualifiedName~ListElementAttributeLayoutSinglePassTests|FullyQualifiedName~LongExpressionCostTests"`: Failed 2, Passed 103, Total 105. All 28 handed-over failing tests and the cost test now pass. The 2 failures are the disputed tests below.
- `scripts/test.sh --configuration Debug --project formatter`: Failed 2, Passed 9124, Total 9126. The same 2 tests.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 13973, Failed 0. This includes the 6 RH5101/RH5110/RH5111 code-fix cases (FC-032 re-run).
- `scripts/test.sh --configuration Debug --project cli`: Passed 482, Skipped 1, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Failed 0.
- `scripts/format.sh` on the changed file: Formatted 0 of 1.

## Disputed tests or scope
Two existing tests in `tests/Reihitsu.Formatter.Test/Regression/Structural/AttributeListStructuralFinalOutputTests.cs` still assert the old wrap. The spec now says the list stays on one line. Neither test is among the five the change doc lists, and neither was changed in this run. I did not change them.

1. `LineBreakInsideTheFirstMergedListStillWrapsTheParameterList` (`[Requirement("FMT-STRUCT-029")]`)
   - Input: `record R([A,⏎C] [B] int X, int Y);`, `void T([A⏎, C] [B] int x, int y)`, and a local function `L([A,⏎C] [B] int x, int y)`.
   - The test asserts that each list is wrapped, for example `void T([A, C, B] int x,⏎int y)`.
   - The spec says otherwise in three places:
     - FMT-BREAK-062, third bullet: "Where lists of one target are merged, FMT-STRUCT-029 decides which line breaks inside them the merge keeps: `void P([A,⏎D] [B] int x, int y)` becomes `void P([A, D, B] int x, int y)`".
     - FMT-STRUCT-029: a line break "between two attributes of the first list" becomes one line break between the merged list and the token behind it, which "does not wrap the parameter list (FMT-BREAK-062)". Its `Why:` adds: "`([A,⏎ C] [B] int x, int y)` [is] laid out as `([A]⏎ int x, int y)` is".
     - The change doc, *Unchanged*: "Where lists of one target are merged, the merge already drops a line break inside them".
   - Output now: `record R([A, C, B] int X, int Y);`, `void T([A, C, B] int x, int y)`, `void L([A, C, B] int x, int y)`.
2. `LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListStillWrapsTheParameterList` (`[Requirement("FMT-STRUCT-029")]`)
   - Input: `void U([A⏎       ] [B] int x, int y)`.
   - The test asserts `] int x,⏎           int y)` in both passes.
   - FMT-STRUCT-029 names a line break "in front of its `]`" among those the merge moves behind the merged list, and the line-break phase then joins that line break (FMT-BREAK-062).
   - Output now: pass 1 gives `void U([A, B           ] int x, int y)` and pass 2 gives `void U([A, B] int x, int y)`. The whitespace in front of `]` needing a second pass is unchanged from `main`, as the test's own summary says.

Both tests contradict the accepted spec. Neither is an open output question: the merged case `[A,⏎D] [B]` is FMT-BREAK-062's own example, and answer 2A covers it. I recommend routing both to the test implementer to change their expected values and names. The change doc's list of five existing tests whose expected values change should gain these two (spec author).

## Architecture findings
_None._ The change removes one divergence between the judgments of "element spans lines" and adds none. The remaining split (`IsMultiLineAfterAttributeFormatting` for angle-bracket lists, and the spec's restatements) is already filed as thoenissen/Reihitsu#2149 and thoenissen/Reihitsu#2146.

## Follow-up candidates
- Extend thoenissen/Reihitsu#2149: `HasElementSplitSignal` now delegates entirely to `IsMultiLineAfterLaterJoins`, so the issue's description of it ("as written, or after attribute formatting") is out of date. This adds to the candidate already in 00-lead.md.
