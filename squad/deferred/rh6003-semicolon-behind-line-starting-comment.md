# RH6003 and the formatter: whitespace in front of a semicolon behind a comment that starts its line

| | |
|---|---|
| Kind | rare shape |
| Component | RH6003 analyzer, formatter horizontal-spacing phase (FMT-SPACE-001) |

## Input

```csharp
class C
{
    delegate void D()
        /* c */ ;
}
```

## Output today

The formatter leaves the input as written. RH6003 reports the space in front of the semicolon at (4,16)-(4,17), `RH6003: Semicolons must be spaced correctly`, and its fix is not offered (`no-fix-offered`).

Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs`, `scripts/apply-fix.sh --diagnostics-only RH6003 <fixture-dir>`, and `scripts/apply-fix.sh RH6003 <fixture-dir>` (the last two under LF and CRLF alike).

## Question

**RH6003 · Semicolons must be spaced correctly — a semicolon behind a comment that starts its line**

Input:
```csharp
class C
{
    delegate void D()
        /* c */ ;
}
```

Before (`main`): the formatter leaves it as written; RH6003 reports the space between `/* c */` and `;` at (4,16); no fix offered.

After, A (recommended): the formatter removes the space:
```csharp
class C
{
    delegate void D()
        /* c */;
}
```

After, B: the formatter leaves it as written, and RH6003 does not report a semicolon whose comment starts its line: no diagnostic, the input unchanged.

Why A: formatted code then raises no RH6003, as RH6003's own spec states.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2273 | #2262 |
| 2026-12-20 | issues #1559, #1550 — a `/** d */  ;` at the start of a statement line keeps its double space; RH6003 reports it without a fix | #2375 |
