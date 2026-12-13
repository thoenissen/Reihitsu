# A postfix `++` or `--` on a line below its operand is not reported

| | |
|---|---|
| Kind | rare shape |
| Component | a new layout rule (counterpart of RH5116, the null-forgiving `!` on its expression's line); the formatter's line-break phase already joins the gap |

## Input

```csharp
class C
{
    void M(int i)
    {
        i
            ++;
        i
            --;
    }
}
```

## Output today

No rule reports either operator: RH5116 and RH6017 give `no-diagnostic` (LF and CRLF). Whole-document formatting joins both:

```csharp
    void M(int i)
    {
        i++;
        i--;
    }
```

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH5116|RH6017 <fixture-dir>` and `scripts/format.sh --dry-run Input.cs`.

The candidate is a new rule "a postfix `++`/`--` stays on its operand's line" with a fix through the formatter.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-05 | issue #2110 | #2100 |
