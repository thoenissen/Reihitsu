# RH8307 is silent on content beside the end of a start tag that spans lines, which the formatter moves

| | |
|---|---|
| Kind | rare shape |
| Component | RH8307 |

## Input

```csharp
class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <param
    /// name="value">First line.
    /// Second line.
    /// </param>
    void M(int value)
    {
    }
}
```

## Output today

RH8307 reports nothing (`scripts/apply-fix.sh --diagnostics-only RH8307`, LF and CRLF). The formatter (`scripts/format.sh`) rewrites the comment:

```csharp
class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <param
    /// name="value">
    /// First line.
    /// Second line.
    /// </param>
    void M(int value)
    {
    }
}
```

## Question

**RH8307 · content beside the end of a start tag that spans lines**

Before (`main`): not reported.

After, A (recommended): not reported, as today.

After, B: reported, and the fix writes what the formatter writes.

Why A: a wrapped start tag is rare, and the formatter lays the element out without the diagnostic.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | doc-element-end-tag | #2490 |
