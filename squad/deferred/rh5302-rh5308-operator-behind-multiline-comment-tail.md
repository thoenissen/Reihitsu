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

RH5302 reports the `&&` at (7,25)-(7,27) and RH5308 the `?` at (10,29)-(10,30), LF and CRLF. SHARED-COMMENT-012 asks for the reports: a token behind the closing `*/` of a comment that spans lines does not start its line. Both rules offer their fix, and it changes nothing (`no-progress`, LF and CRLF), although SHARED-FIX-005 forbids offering such a fix. Whole-document formatting leaves the lines as written. No code is changed by either tool.

Observed with `scripts/apply-fix.sh --diagnostics-only`, `scripts/apply-fix.sh`, and `scripts/format.sh`. No corpus file holds the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | issue #1273 | #2467 |
