# RH5113 does not report the `;` of a member without a body or of a kept expression body

| | |
|---|---|
| Kind | rare shape |
| Component | RH5113 (Declaration semicolon must stay on the declaration line) |

## Input

```csharp
abstract class C
{
    public abstract void M()
        ;

    public int P => 1
        ;
}
```

## Output today

`no-diagnostic` under LF and CRLF (`scripts/apply-fix.sh RH5113 <fixture-dir> --diagnostics-only` at `f841f98`). RH5113 reports the `;` of a field, an event field, a delegate, and a property with an initializer only; the formatter joins the `;` of every member declaration, of a type declared with `;`, of a directive, and of a kept expression body (FMT-BREAK-009). Under P11 the member declarations are the rule's own gap (a behavior change of RH5113); directives and namespaces are another construct. Damages no code; no corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | token-alone-joins (issues #2103, #2104, #2108) | #2382 |
