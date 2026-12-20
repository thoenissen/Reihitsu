# The `=` of an anonymous-object member or a `let` clause on a line of its own is not reported

| | |
|---|---|
| Kind | rare shape |
| Component | RH5111 (widening) or a new layout rule; the formatter's line-break phase already joins the gap |

## Input

```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = new { A
            = 1 };

        var q = from x in xs
            let y
            = x
            select y;
    }
}
```

## Output today

RH5111 reports neither gap (`no-diagnostic`, LF and CRLF). Whole-document formatting joins both:

```csharp
        var a = new
                {
                    A = 1
                };

        var q = from x in xs
                let y = x
                select y;
```

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH5111 <fixture-dir>` and `scripts/format.sh --dry-run Input.cs`.

The candidate is a widening of RH5111 or a new rule that reports either `=` when it starts or ends a line, with a fix through the formatter. RH5111 covers declarators, properties, parameters and enum members, not `NameEquals` or `let`; under P11 a rule is not widened only because it roughly fits.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-22 | issue #1931 | #1920 |
