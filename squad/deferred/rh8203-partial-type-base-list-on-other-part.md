# RH8203 reports `<inheritdoc/>` on a partial type whose base list is on another part

| | |
|---|---|
| Kind | rare shape |
| Component | RH8203 |

## Input

```csharp
public class Base { }

/// <inheritdoc/>
public partial class Derived { }

public partial class Derived : Base { }
```

## Output today

RH8203 reports `<inheritdoc/>`, although `Derived` inherits from `Base`. No file of `src/` or `thoenissen/Scruffy` holds the shape.

No code is damaged. Produced with `scripts/apply-fix.sh --diagnostics-only RH8203`, under LF and CRLF.

## Question

**RH8203 · `<inheritdoc>` must be used with an inheriting class — the base list is on another part**

Input: as above. The case is complete.

Before (`main`): `<inheritdoc/>` is reported.

After, A (recommended): not reported.

After, B: as today.

Why A: the type has a base class, whichever part names it.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | documented-by-compiler | #2511 |
