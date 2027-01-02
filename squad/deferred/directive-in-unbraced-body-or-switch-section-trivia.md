# An unbraced body or a switch section whose trivia holds a directive that could move into the block stays unbraced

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

A further variant of the switch side: a balanced `#if` group that lies wholly between two middle statements of a section (`case 1:` `A();` `#if X` `A();` `#endif` `A();` `break;`). FMT-SWITCH-010 leaves that section unbraced as well, and FMT-STRUCT-003 leaves every body unbraced that holds a conditional directive. No corpus hit in `src`.

The proposal is to brace the body when the directives in the carried trivia belong to no other build (`#pragma`, `#region`, `#nullable`). A conditional directive is out of it: the maintainer decided that a body stays unbraced where a conditional directive can make the braces unsafe, because adding braces is a service and no duty. For example:

```csharp
        if (a)
        {
#pragma warning disable CS0168
            A();
#pragma warning restore CS0168
        }
```

## Output today

Both inputs are unchanged: the body and the section stay unbraced, as FMT-STRUCT-003 and FMT-SWITCH-010 require today. The bodies of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do` follow the same requirement. RH5405 reports the `if` body and offers no fix (`no-fix-offered`, LF and CRLF).

Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs` (once per input) and `scripts/apply-fix.sh RH5405 <fixture-dir>`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-01 | issue #1537 | #1535 |
| 2026-12-21 | issues #1659, #1538 (balanced group between middle statements) | #2384 |
| 2026-12-30 | brace-embedded-statements (every owner of a body) | #2546 |
