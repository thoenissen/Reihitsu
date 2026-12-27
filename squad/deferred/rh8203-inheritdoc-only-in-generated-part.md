# RH8203 reports the name of a hand-written part when only a generated part has `<inheritdoc/>`

| | |
|---|---|
| Kind | rare shape |
| Component | RH8203 |

## Input

```csharp
using System.CodeDom.Compiler;

/// <summary>Service</summary>
public partial class Service { }

/// <inheritdoc/>
[GeneratedCode("Generator", "1.0")]
public partial class Service { }
```

## Output today

RH8203 reports the name `Service` of the hand-written part and `<inheritdoc/>` of the generated part. A search of the corpus for the shape is not recorded.

No code is damaged. Produced with `scripts/apply-fix.sh --diagnostics-only RH8203`, under LF and CRLF.

## Question

**RH8203 · `<inheritdoc>` must be used with an inheriting class — the element is in a generated part**

Input: as above. The case is complete.

Before (`main`): the name of the hand-written part and `<inheritdoc/>` are reported.

After, A (recommended): the name of the hand-written part is not reported.

After, B: as today.

Why A: the hand-written part holds nothing to correct.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | documented-by-compiler | #2511 |
