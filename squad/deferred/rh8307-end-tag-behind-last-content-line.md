# RH8307 is silent on an end tag behind the last content line, which the formatter moves

| | |
|---|---|
| Kind | rare shape |
| Component | RH8307 |

## Input

```csharp
class C
{
    /// <summary>
    /// Value
    /// </summary>
    /// <remarks>
    /// Remarks</remarks>
    int A;
}
```

## Output today

RH8307 reports nothing (`scripts/apply-fix.sh --diagnostics-only RH8307`, LF and CRLF). The formatter (`scripts/format.sh`) rewrites the comment:

```csharp
class C
{
    /// <summary>
    /// Value
    /// </summary>
    /// <remarks>
    /// Remarks
    /// </remarks>
    int A;
}
```

## Question

**RH8307 · an end tag that stands behind the last content line**

Before (`main`): not reported.

After, A (recommended): not reported, as today.

After, B: reported, and the fix writes what the formatter writes.

Why A: the rule is about content beside the start tag, and the formatter may do more than the rules.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | doc-element-end-tag | #2490 |
