# Where the line break between two members on one line goes is stated in three places

| | |
|---|---|
| Kind | cleanup |
| Component | `BlankLineCodeFixUtilities` (SHARED-FIX-007; RH2001, RH3202, RH3203, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5417, RH5419 and the member fix bases), formatter `MemberLineStartRewriter` (FMT-BREAK-007), `ReihitsuFormatter.FormatSplitFieldInContext` (RH7101) |

## Input

- `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs`: `FormatMemberOnLinesOfItsOwnAsync` and `BreakGaps`, which predict the formatter's break from the trivia ownership of the two tokens; the separated member starts at the line's own whitespace (SHARED-FIX-007, *Where the separated code starts*).
- `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/MemberLineStartRewriter.cs` with `TokenGapNormalizer.NormalizeGapBeforeToken`.
- `src/Reihitsu.Formatter/ReihitsuFormatter.cs`: `FormatSplitFieldInContext`, which reads the phases' layout.

One owner that reads the phases' result would move the separated member to the declaration's depth where the line's whitespace differs (a tab stays a tab today), which is a visible change the maintainer would decide; the alternative is a test that compares the helper's break with the formatter's on every gap shape.

## Output today

On a gap without a comment and on a one-line `/* */` gap, the RH3202 fix and the formatter agree (`private int _a; /* one */` then the method on its own line). On a gap whose only line break is inside a multi-line comment, both keep the method behind `*/`, but they place its body differently:

```csharp
        private int _a; /* one
        two */ public int M() => _a;
```

`scripts/format.sh --dry-run` indents `{`, `return _a;`, `}` by 8, 12, 8 spaces; `scripts/apply-fix.sh RH3202 <dir>` (LF and CRLF, `fixed`) indents them by 15, 19, 15 spaces, under `public`. Only alignment differs; no code is lost. RH7101 on `private int _x; /* one` / `two */ private int _a, _b;` gives the formatter's output. Observed on `main` at `e2e198d0`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-09 | issue #2195 | #2182 |
