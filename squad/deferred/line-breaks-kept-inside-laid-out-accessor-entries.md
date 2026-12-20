# Line breaks in front of an accessor's `;` and inside an accessor attribute's brackets stay in a laid-out accessor list

| | |
|---|---|
| Kind | rare shape |
| Component | Formatter, line-break phase: accessor-list layout and accessor attribute placement (FMT-BREAK-024, FMT-BREAK-027) |

## Input

```csharp
class C
{
    int P { [A] get
        ; set; }

    int Q { [
        A] get; set; }

    int R { [return:
        A] get; set; }
}
```

## Output today

```csharp
class C
{
    int P
    {
        [A]
        get
            ;
        set;
    }

    int Q
    {
        [
            A]
        get;
        set;
    }

    int R
    {
        [return:
            A]
        get;
        set;
    }
}
```

The list is laid out and the written line breaks inside each accessor entry are kept. Stable; no damage. Observed with `scripts/format.sh` on the branch of the run below at `961c4cb`; the run's auditor saw the same output on `main` at `42be213`. No corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-18 | issues #1552, #2059 | #2323 |
