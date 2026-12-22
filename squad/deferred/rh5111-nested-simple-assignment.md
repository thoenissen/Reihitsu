# RH5111 on a simple assignment nested in another expression

| | |
|---|---|
| Kind | rare shape |
| Component | RH5111 (its spec requirement RH5111-001, and the analyzer for the value of an initializer) |

## Input

```csharp
internal class C
{
    private void M()
    {
        int x;
        int y;
        int b;

        y = x
            = 4;

        var a = b
                = 5;
    }
}
```

## Output today

RH5111 reports `x = 4`, although RH5111-001 names only an assignment that forms an expression statement or a member of an object initializer. It does not report `b = 5`, nor any other simple assignment that is the whole value of a declarator's or a property's initializer (LF and CRLF, `scripts/apply-fix.sh --diagnostics-only RH5111 <fixture-dir>`). The formatter joins both (`scripts/format.sh`):

```csharp
        y = x = 4;

        var a = b = 5;
```

Observed at `c2a859c`. The first is a gap in the spec's text, whose clarification needs a covering test; the second is the rule's own gap under P11. Neither damages code. A search of `src/` found no such shape; `thoenissen/Scruffy` was not searched.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | rule-reports-same-shape | #2437 |
