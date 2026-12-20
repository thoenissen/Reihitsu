# RH5030 places the blank line behind a directive when a comment stands above it behind a closing brace

| | |
|---|---|
| Kind | rare shape |
| Component | RH5030 code fix (and RH3208's fix if it shares the placement); SHARED-AFTERBRACE-001; the statement blank-line fixes (RH5002) and the formatter place it differently |

## Input

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        {
        }
        // first
#pragma warning disable CS0168
        // second
        if (a > 1)
        {
        }
    }
}
```

## Output today

The RH5030 fix (`fixed (1 action(s), 1 iteration(s))`, LF and CRLF) puts the blank line behind the directive:

```csharp
        }
        // first
#pragma warning disable CS0168

        // second
        if (a > 1)
```

RH5020 still reports `// first` on that result, (8,9)-(8,17). The RH5002 fix and whole-document formatting both put the blank line directly behind the `}`, above `// first`. Every output is stable, and nothing is moved or dropped. When the first own-line trivia behind the `}` is a directive, all of them already agree.

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh RH5030 <fixture-dir>`, `scripts/apply-fix.sh RH5002 <fixture-dir>`, `scripts/apply-fix.sh --diagnostics-only RH5020 <fixture-dir>` (on the RH5030 result), and `scripts/format.sh --dry-run Input.cs`.

## Question

**1 · RH5030 · Blank line after closing brace - a comment above a directive behind the closing brace**

Input: as above.

Before (`main`): the RH5030 fix puts the blank line behind the directive, as under *Output today*.

After, A: unchanged from *Before*.

After, B (recommended):

```csharp
        }

        // first
#pragma warning disable CS0168
        // second
        if (a > 1)
```

Why B: it is what formatting and the statement fixes give for the same gap, and it clears the comment rule on `// first` in the same fix.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-08 | issue #2171 | #2165 |
