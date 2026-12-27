# RH8203 reports a partial type twice when one part has a summary and another `<inheritdoc/>`

| | |
|---|---|
| Kind | rare shape |
| Component | RH8203 |

## Input

```csharp
/// <summary>H</summary>
public partial class H<T> { }

/// <inheritdoc/>
public partial class H<T> { }
```

## Output today

RH8203 reports the name `H` of the first part and `<inheritdoc/>` of the second. No file of `src/` or `thoenissen/Scruffy` holds the shape.

No code is damaged. Produced with `scripts/apply-fix.sh --diagnostics-only RH8203`, under LF and CRLF.

## Question

**RH8203 · `<inheritdoc>` must be used with an inheriting class — one finding, two reports**

Input: as above. The case is complete.

Before (`main`): the name of the first part and `<inheritdoc/>` are reported.

After, A (recommended): only `<inheritdoc/>` is reported.

After, B: as today.

Why A: there is one element to remove, and the other documentation rules report a partial type once.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | documented-by-compiler | #2511 |
