# A statement's `;` on a line of its own is not reported

| | |
|---|---|
| Kind | rare shape |
| Component | a new layout rule (counterpart of RH5113, which covers a member's `;`); the formatter's line-break phase already joins the gap |

## Input

```csharp
class C
{
    void M(int x)
    {
        M(1)
            ;
        throw new System.Exception()
            ;
    }
}
```

## Output today

No rule reports either `;`: RH5113 and RH6003 give `no-diagnostic` (LF and CRLF). Whole-document formatting joins both:

```csharp
    void M(int x)
    {
        M(1);

        throw new System.Exception();
    }
```

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH5113|RH6003 <fixture-dir>` and `scripts/format.sh --dry-run Input.cs`.

The candidate is a new rule "a statement's `;` stays on the statement's line" with a fix through the formatter; an empty statement (`while (x)⏎;`) is out of it.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-05 | issue #2109 | #2100 |
