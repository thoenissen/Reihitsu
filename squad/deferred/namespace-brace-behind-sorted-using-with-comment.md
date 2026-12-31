# The closing brace of a namespace keeps a leading space in the first pass when sorting puts a commented using directive in front of it

| | |
|---|---|
| Kind | rare shape |
| Component | formatter using-directive phase and indentation (FMT-USING, FMT-PIPE-004) |

## Input

```csharp
namespace N { using System.Linq; // keep
using System.Collections.Generic; }
```

## Output today

```csharp
namespace N
{
    using System.Collections.Generic;
    using System.Linq; // keep
 }
```

A second run removes the space in front of the closing brace. Produced with `scripts/format.sh`; an audit saw the same on `main`. No code is damaged; no corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-26 | comment-line-ends | #2496 |
| 2026-12-31 | header-blank-lines | #2562 |
