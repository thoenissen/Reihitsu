# RH5302 and RH5308 offer a fix without effect for an operator behind a multi-line comment's closing `*/`

| | |
|---|---|
| Kind | rare shape |
| Component | RH5302 and RH5308 code fixes (SHARED-COMMENT-012, SHARED-FIX-005) |

## Input

```csharp
class C
{
    bool M(bool a, bool b)
    {
        var x = a
                /* x
                   y */ && b;
        var y = a
                    /* x
                       y */ ? b
                    : a;

        return x && y;
    }
}
```

## Output today

RH5302 and RH5308 report the operators as before and offer no fix (`no-fix-offered`, LF and CRLF). Whole-document formatting leaves the file unchanged and reports `unsupported syntax: code behind the closing line of a comment that spans several lines` (FMT-UNSUP-026).

Observed with `scripts/apply-fix.sh` and `scripts/format.sh --dry-run`. No corpus file holds the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | issue #1273 | #2467 |
| 2026-12-27 | comment-closing-line: neither fix is offered any more, which settles the entry; it can be dropped. RH5110, RH5206, RH5301, RH5303, and RH5305 offered a fix without effect in the same position on `main` | #2506 |
| 2027-01-01 | pattern-combinator-line: RH5302 also reports `\|\|` in `a /* x⏎y */ \|\| b`, where the comment starts behind code, so SHARED-COMMENT-012 judges the operator as standing in the middle of the line. No fix is offered, and the formatter refuses the file. The corpus was not searched | #2566 |
