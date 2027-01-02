# A `///` comment behind a lambda's brace in a hole of an interpolated string nested in a raw string stops the formatter

| | |
|---|---|
| Kind | rare shape |
| Component | `RawStringLineShifts.ReplaceIndentation` (FMT-RAW) |

## Input

```csharp
class C
{
    int M(System.Func<int> f)
    {
        var a = $"""
    V {$"s{M(() => { /// a
/// b
return 1; })} end"}
    """;

        return 0;
    }
}
```

## Output today

The CLI reports an error and leaves the file unchanged:

```text
Error processing C.cs: startIndex cannot be larger than length of string. (Parameter 'startIndex')
```

Produced with `scripts/format.sh`; an audit saw the same on `main`. No code is damaged; no corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-26 | comment-line-ends | #2496 |
| 2026-12-27 | tabs-region-repeated-spaces, with a simpler input: the two-line comment `/// k` / `/// l` directly behind the expression `a` of a hole of a `$"""` string, without a lambda or a nested string | #2508 |
