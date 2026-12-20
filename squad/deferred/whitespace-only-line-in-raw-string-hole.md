# A whitespace-only line of hole code in an interpolated raw string is shifted by the RH5202 fix

| | |
|---|---|
| Kind | rare shape |
| Component | RH5202 code fix (`RH5202RawStringLiteralsShouldBeFormattedCorrectlyCodeFixProvider`), RH5202-003, RH5202-005 |

## Input

`··` stands for the two spaces on the otherwise empty line inside the hole:

```csharp
class C
{
    void M(string name)
    {
        var a = $"""
            Hello {name
··
            }
            """;
    }
}
```

## Output today

RH5202 reports the literal; the fix shifts every line by five columns, the whitespace-only line included, which becomes seven spaces (`·······`; `fixed (1 action(s), 1 iteration(s))`, LF and CRLF):

```csharp
        var a = $"""
                 Hello {name
·······
                 }
                 """;
```

Whole-document formatting of the input removes the whitespace-only line instead:

```csharp
        var a = $"""
                 Hello {name
                 }
                 """;
```

The fix may not remove a line (SHARED-FIX-006), so its output is not the formatter's layout. An empty line of hole code stays empty under the fix today.

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh RH5202 <fixture-dir>` and `scripts/format.sh --dry-run Input.cs`.

## Question

**1 · RH5202 · Raw string literals should be formatted correctly - a whitespace-only line of hole code**

Input: as above.

Before (`main`): the line is shifted with the literal, as under *Output today* (seven spaces).

After, A (recommended): the fix writes the line empty, as it writes an empty line of hole code.

```csharp
        var a = $"""
                 Hello {name

                 }
                 """;
```

After, B: unchanged from *Before*.

Why A: it is the closest the fix may come to the formatter's layout without removing a line, and the line's whitespace is no part of any value.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-07 | issue #1612 | #1610 |
