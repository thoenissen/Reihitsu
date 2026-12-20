# Whitespace between `#` and the keyword of a directive other than `#region`/`#endregion` is kept

| | |
|---|---|
| Kind | rare shape |
| Component | formatter; `RegionFormattingPhase` removes the gap on paired region lines only, and no phase owns it for other directives |

## Input

```csharp
class C
{
    void M()
    {
        # if DEBUG
        Log();
        #  endif

        # pragma warning disable CS0168
        int unused;
    }

    void Log()
    {
    }
}
```

## Output today

The directives move to column 0, and the gap behind `#` stays as written:

```csharp
class C
{
    void M()
    {
# if DEBUG
        Log();
#  endif

# pragma warning disable CS0168
        int unused;
    }

    void Log()
    {
    }
}
```

Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs`. (Issue #1658 reported the input as unchanged; the directives' indentation is removed today, the gap is not.)

## Question

**1 · Formatter · whitespace between `#` and the keyword of directives other than region lines**

Input: as above.

Before (`main`): as under *Output today*.

After, A (recommended): the gap is removed on every directive, in disabled branches too; the rest of the directive is untouched.

```csharp
    void M()
    {
#if DEBUG
        Log();
#endif

#pragma warning disable CS0168
        int unused;
    }
```

After, B: unchanged from *Before*; only region lines lose the gap.

Why A: one spelling of the directive introducer across the file, and no directive is treated differently from the region lines.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-08 | issue #1658 | #1657 |
