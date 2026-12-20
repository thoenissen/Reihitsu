# The modifiers of a lambda or an anonymous method out of order (`async static`) are not reported

| | |
|---|---|
| Kind | rare shape |
| Component | a new organization rule beside RH7105/RH7106; the formatter does not reorder modifiers |

## Input

```csharp
using System;
using System.Threading.Tasks;

public class C
{
    public void M()
    {
        Func<Task> f = async static () => await Task.Yield();
        Func<Task> g = async static delegate { await Task.Yield(); };
    }
}
```

The proposed compliant order is the declaration modifier order: `static async () => …`.

## Output today

RH7105 and RH7106 report nothing (`no-diagnostic`, LF and CRLF); both check declaration modifier lists only. Whole-document formatting keeps `async static` on both and only lays out the anonymous method's block:

```csharp
        Func<Task> f = async static () => await Task.Yield();
        Func<Task> g = async static delegate
                       {
                           await Task.Yield();
                       };
```

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH7105|RH7106 <fixture-dir>` and `scripts/format.sh --dry-run Input.cs`.

The candidate is a new rule with a fix that reorders the modifiers; a different construct from the declarations RH7105 checks, so not a widening of it.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-30 | issue #2046 | #2034 |
