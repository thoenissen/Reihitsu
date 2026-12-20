# Two or more blank lines inside an interpolation hole's expression are not reported by RH5023

| | |
|---|---|
| Kind | rare shape |
| Component | RH5023 analyzer and code fix; `FormattingTextAnalysisUtilities.GetNonFormattableLineIndices` in `Reihitsu.Core` (shared with RH5204, RH5602, RH6004, RH8301-RH8303); RH5023-002, SHARED-DIAG-003 |

## Input

```csharp
class C
{
    void N()
    {
        var s = $"a{
            M(1,


              2)
        }b";
    }

    int M(int a, int b)
    {
        return a + b;
    }
}
```

## Output today

RH5023 does not report it (`no-diagnostic`, LF and CRLF): the shared helper exempts the whole interpolated string, holes included. The same two blank lines in an argument list outside a string are reported (`Input.cs(7,1)-(8,1): RH5023: Code must not contain multiple blank lines in a row`).

Whole-document formatting removes the excess blank line inside the hole and re-indents the hole's `}`:

```csharp
        var s = $"a{
            M(1,

              2)
            }b";
```

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH5023 <fixture-dir>` and `scripts/format.sh --dry-run Input.cs`.

RH5023-002 says blank lines inside interpolated strings are not reported, holes included; SHARED-DIAG-003 says a hole's expression is code. A change for RH5023 has to leave the helper's other consumers unchanged; RH5204's hole indentation waits on #951.

## Question

**1 · RH5023 · Code must not contain multiple blank lines in a row - two blank lines inside an interpolation hole**

Input: as above.

Before (`main`): not reported.

After, A (recommended): reported on the second blank line, and the fix removes the excess:

```csharp
        var s = $"a{
            M(1,

              2)
        }b";
```

After, B: not reported, as today.

Why A: the code inside a hole is code, and the formatter already removes the excess there.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-07 | issue #1628 | #1618 |
