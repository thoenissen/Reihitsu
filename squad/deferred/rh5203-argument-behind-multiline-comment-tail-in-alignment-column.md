# RH5203 does not report an argument behind a multi-line comment's closing `*/` when the argument stands in the alignment column

| | |
|---|---|
| Kind | rare shape |
| Component | RH5203 analyzer (RH5203-001, SHARED-COMMENT-012) |

## Input

```csharp
class C
{
    void N()
    {
        P(1,
          /* a
        */2);
    }

    void P(params int[] values)
    {
    }
}
```

## Output today

Not reported (`no-diagnostic`, LF and CRLF). SHARED-COMMENT-012 says an argument behind the closing `*/` of a comment that spans lines does not start its line and MUST be reported whatever column it reaches. RH5203 asks `SyntaxTokenPositionUtilities.IsFirstOnLine`, which counts the argument as first on its line, and then compares the argument's column with the alignment column; `2` stands in column 11, the column of `1`, so nothing is reported.

The neighbours, each in place of the `*/` line:

| `*/` line | Column of `2` | RH5203 |
|---|---|---|
| `        */2);` | 11 | not reported |
| `      b */2);` | 11 | not reported |
| `          b */2);` | 15 | reported at (7,15)-(7,16) |
| `          b */ 2);` | 16 | reported at (7,16)-(7,17); the fix is not offered (`no-fix-offered`) |

Asking `StartsLine` instead would not report the argument either, so the repair is an explicit report for a token behind the closing `*/`, not only a swap of the fact. Whole-document formatting refuses the file as `unsupported syntax: code behind the closing line of a comment that spans several lines` (FMT-UNSUP-026). No code is changed by either tool.

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH5203 <fixture-dir>`, `scripts/apply-fix.sh RH5203 <fixture-dir>`, and `scripts/format.sh --dry-run`. The corpus holds one comment that spans lines, and no token follows its `*/` on its last line.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-13 | issue migration | #2314 |
| 2026-12-27 | comment-closing-line: still not reported; the formatter refuses the file now | #2506 |
