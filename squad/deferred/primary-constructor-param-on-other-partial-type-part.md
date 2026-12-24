# `<param>` for a primary-constructor parameter on another part of the partial type

| | |
|---|---|
| Kind | rare shape |
| Component | RH8101 |

## Input

```csharp
/// <summary>S</summary>
/// <typeparam name="T">T</typeparam>
public partial record B<T>(int X);

/// <summary>S2</summary>
/// <param name="X">X</param>
public partial record B<T>;
```

## Output today

Not reported by RH8101, with LF and CRLF: `scripts/apply-fix.sh --diagnostics-only RH8101 <fixture-dir>`. Without the `<param>` line, RH8101 is reported on `X`. The compiler warns CS1572 on that `<param>` and writes no description of `X` for the constructor. RH8102 reports that `<param>` on the second part.

## Question

RH8101-001 does not cover the parts of a partial type.

- **A (recommended)** — RH8101 is reported on `X`, because the documentation the compiler writes for the constructor does not describe it.
- **B** — unchanged: not reported.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | partial-member-documentation | #2458 |
