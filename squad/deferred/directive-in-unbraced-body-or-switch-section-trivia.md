# An `if`/`else` body or a switch section whose trivia holds a directive that could move into the block stays unbraced

| | |
|---|---|
| Kind | rare shape |
| Component | formatter `StructuralTransformPhase` (`ControlFlowBraceTransform.CanWrap`, FMT-STRUCT-003), `SwitchCaseBracePhase` (`SwitchCaseBraceRewriter.SectionCarriesDirectives`, FMT-SWITCH-010); RH5405 code fix |

## Input

```csharp
class C
{
    void M(bool a)
    {
        if (a)
#pragma warning disable CS0168
            A();
#pragma warning restore CS0168
    }

    void A()
    {
    }
}
```

The switch-section counterpart: `case 1:` followed by the same `#pragma` pair around `A();`, then `break;`.

The proposal is to narrow both guards to the directives that would end up on the wrong side of a brace (an unbalanced `#if`, disabled text across the brace position) and to brace the body when the directives lie wholly inside the carried trivia (`#pragma`, `#region`, `#nullable`, a balanced `#if`), for example:

```csharp
        if (a)
        {
#pragma warning disable CS0168
            A();
#pragma warning restore CS0168
        }
```

## Output today

Both inputs are unchanged: the body and the section stay unbraced, as FMT-STRUCT-003 and FMT-SWITCH-010 require today. RH5405 reports the `if` body and offers no fix (`no-fix-offered`, LF and CRLF).

Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs` (once per input) and `scripts/apply-fix.sh RH5405 <fixture-dir>`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-01 | issue #1537 | #1535 |
