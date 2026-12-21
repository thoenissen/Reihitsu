# No rule reports a wrapped `=>` of a method, local function, constructor, finalizer, or operator whose expression body the formatter keeps

| | |
|---|---|
| Kind | rare shape |
| Component | analyzer coverage next to RH5401 and RH5419 (P11); formatter FMT-BREAK-026 |

## Input

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    async T RunAsync() =>
        await T.Delay(1);
}
```

## Output today

Not reported by RH5401 or RH5419, which report a wrapped arrow only for properties and indexers:

```text
no-diagnostic
```

Observed with `scripts/apply-fix.sh --diagnostics-only RH5401 <fixture-dir>` and `scripts/apply-fix.sh --diagnostics-only RH5419 <fixture-dir>`, under LF and CRLF. Formatting the document joins the arrow (FMT-BREAK-026): `async T RunAsync() => await T.Delay(1);`. Under P11 the formatter may do more than the analyzers, and a method's arrow is a different construct from those rules', so covering it would be a new rule; no corpus file holds the shape, and the input damages no code.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | issue #2098 | #2376 |
