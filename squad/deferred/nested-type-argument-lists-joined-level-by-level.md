# `LineBreakListRewriter` joins nested type argument lists level by level

| | |
|---|---|
| Kind | cleanup |
| Component | formatter line-break phase, `LineBreakListRewriter` |

## Input

`src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs` joins each type argument list in its own visit, so the lists inside it are rewritten again at every level. `JoinedConstructJoinRewriter` joins the gaps of `for` headers and tuples once per file instead.

## Output today

The output is right; only the cost differs. At a nesting of 400 wrapped lists the line-break phase allocates about 99 MB, against about 15 MB for the same lists written on one line. `LongExpressionCostTests.NestedWrappedTypeArgumentListsCostAboutAsMuchAsOnOneLine` therefore measures at a nesting of 100. As a whole file, a nesting of 400 takes 0.6 s.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | issues #2229, #2230 | #2431 |
