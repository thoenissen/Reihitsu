# Ordering fixes: a moved member indented off its slot that holds a string or comment spanning lines

| | |
|---|---|
| Kind | rare shape |
| Component | RH7102, RH7103, RH7107, RH7108, RH7109 code fixes (SHARED-ORDER-010) |

## Input

```csharp
class C
{
    private int _a;
        private readonly string _b = """
            x
            """;
}
```

## Output today

Reported at (4,33)-(4,35), `RH7109: Readonly fields must appear before non-readonly fields.`; no fix offered (`no-fix-offered`).

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH7109 <fixture-dir>` and `scripts/apply-fix.sh RH7109 <fixture-dir>`, under LF and CRLF.

Both neighbours are fixed: the same raw string field in its slot's column moves above `_a` unchanged, and the shifted field with a one-line string `"x"` moves above `_a` into the slot's column. Only RH7109 was run; the other four rules share the withholding by SHARED-ORDER-010.

## Question

**RH7109 · Readonly elements must appear before non-readonly elements — a moved field indented off its slot that holds a raw string over several lines**

Input:
```csharp
class C
{
    private int _a;
        private readonly string _b = """
            x
            """;
}
```

Before (`main`): no fix offered.

After, A (recommended): every line of the raw string moves as the line of its opening quotes moves:
```csharp
class C
{
    private readonly string _b = """
        x
        """;
    private int _a;
}
```

After, B: unchanged, no fix offered; the diagnostic stays.

Why A: every fix that moves lines then follows the one line rule the RH7004 and RH3004 fixes already follow.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-11 | issue #2240 | #2223 |
