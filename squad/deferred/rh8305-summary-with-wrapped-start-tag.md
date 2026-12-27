# RH8305 is silent on a summary that spans three lines only through its wrapped start tag, which the formatter rewrites

| | |
|---|---|
| Kind | rare shape |
| Component | RH8305 |

## Input

```csharp
class C
{
    /// <summary
    /// a="1"
    /// >Value</summary>
    int A;
}
```

## Output today

RH8305 reports nothing (`scripts/apply-fix.sh --diagnostics-only RH8305`, LF and CRLF). The formatter (`scripts/format.sh`) rewrites the comment:

```csharp
class C
{
    /// <summary
    /// a="1"
    /// >
    /// Value
    /// </summary>
    int A;
}
```

## Question

**RH8305 · a summary whose start tag spans lines**

Before (`main`): not reported.

After, A (recommended): not reported, as today.

After, B: reported, and the fix writes what the formatter writes.

Why A: a `<summary>` whose start tag spans lines is rare, and the formatter lays it out without the diagnostic.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | doc-element-end-tag | #2490 |
