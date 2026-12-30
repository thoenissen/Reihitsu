# A member that shares its line with a header element: no rule reports it, the formatter splits it

| | |
|---|---|
| Kind | rare shape |
| Component | new Layout rule candidate (next to RH5103, RH5404); formatter FMT-BREAK-007 |

## Input

```csharp
namespace N; class C
{
}
```

```csharp
using System; class C
{
}
```

## Output today

No diagnostic: RH5103 and RH5404 each report `no-diagnostic` on both inputs. Whole-document formatting splits them:

```csharp
namespace N;

class C;
```

```csharp
using System;

class C;
```

Observed on the branch of the sighting below with `scripts/apply-fix.sh --diagnostics-only RH5103 <fixture-dir>` (likewise RH5404) and `scripts/format.sh <fixture-dir>`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-29 | issues #2252, #2251 | #2539 |
