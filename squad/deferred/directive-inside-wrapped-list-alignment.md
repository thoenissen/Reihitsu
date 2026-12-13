# A wrapped list kept apart by a directive: the active lines are re-aligned, the excluded lines are not

| | |
|---|---|
| Kind | rare shape |
| Component | formatter (wrapped bracket and argument lists that hold a directive; disabled text is left as written); RH5111 code fix, which formats through the formatter |

## Input

```csharp
class C
{
    int[] A = new int[2];

    void M()
    {
        A[
#if DEBUG
            0
#else
            1
#endif
        ]
            = 1;
    }
}
```

## Output today

The active `1` and the `]` move to column 10; the excluded `0` stays in column 12:

```csharp
        A[
#if DEBUG
            0
#else
          1
#endif
          ] = 1;
```

The RH5111 fix gives the same text (`fixed (1 action(s), 1 iteration(s))`, LF and CRLF). Without the directive, the formatter joins the list (`A[0] = 1;`). Issue #2083 reports the same layout for an invocation target and a value's argument list. The disabled text is unchanged.

Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs` and `scripts/apply-fix.sh RH5111 <fixture-dir>`.

## Question

**1 · Formatter · a wrapped list that a directive keeps from being joined**

Input: as above.

Before (`main`): as under *Output today*.

After, A: unchanged from *Before*; the active lines and the closing delimiter are aligned, excluded lines stay where they are.

After, B (recommended): the list's lines stay in their columns, and only `] = 1` is joined.

```csharp
        A[
#if DEBUG
            0
#else
            1
#endif
        ] = 1;
```

Why B: the elements of one directive group stay in one column in every build configuration. The answer covers indexer targets, invocation targets and value argument lists alike.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-04 | issue #2083 | #2081 |
