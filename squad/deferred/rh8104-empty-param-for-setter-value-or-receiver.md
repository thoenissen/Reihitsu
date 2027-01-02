# An empty `<param>` for a setter's `value` or an extension block's receiver has no diagnostic

| | |
|---|---|
| Kind | rare shape |
| Component | RH8104 |

## Input

```csharp
public static class Extensions
{
    /// <summary>
    /// Size
    /// </summary>
    /// <param name="value"></param>
    public static int Size { get; set; }

    /// <summary>
    /// Numbers
    /// </summary>
    /// <param name="values"></param>
    extension(int values)
    {
    }
}
```

## Output today

Neither element is reported, LF and CRLF alike, by RH8104, RH8101, RH8102, or RH8032 (`scripts/apply-fix.sh --diagnostics-only <rule> <fixture-dir>`). The same empty element on `public static void Run(int value)` is reported by RH8104. No user code is damaged. A text search found no such shape in `src/`; `thoenissen/Scruffy` was not searched.

## Question

**RH8104 · Element parameter documentation must have text — an empty description of a setter's `value` or of a receiver**

After, A (recommended): RH8104 on both elements.

After, B: not reported, as today.

Why A: the element is as empty as one on a method.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | documentation-rules-every-declaration | #2463 |
