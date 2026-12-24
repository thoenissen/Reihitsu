# The `=` of an anonymous-object member, a `let` clause, or an attribute's named argument on a line of its own is not reported

| | |
|---|---|
| Kind | rare shape |
| Component | a new layout rule; the formatter's line-break phase already joins the gap |

## Input

```csharp
using System;
using System.Linq;

[AttributeUsage(AttributeTargets.All, Inherited
    = false, AllowMultiple =
    true)]
class A : Attribute;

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

RH5111 reports none of the gaps (`no-diagnostic`, LF and CRLF). Whole-document formatting joins them all:

```csharp
[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]

        var a = new
                {
                    A = 1
                };

        var q = from x in xs
                let y = x
                select y;
```

The anonymous-object member and the `let` clause were observed on `main` at `e2e198d0`, the attribute at `06b9c50`, with `scripts/apply-fix.sh --diagnostics-only RH5111 <fixture-dir>` and `scripts/format.sh --dry-run Input.cs`.

The candidate is a new rule that reports such an `=` when it starts or ends a line, with a fix through the formatter. Widening RH5111 is no option: its spec excludes the `=` of constructs that are not assignments, because under P11 a rule is not widened only because it roughly fits.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-22 | issue #1931 | #1920 |
| 2026-12-23 | rh5111-nested-compound-assignments (attribute's named argument) | #2468 |
