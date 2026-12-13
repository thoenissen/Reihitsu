# An accessor attribute on a property whose initializer value is written on the next line

| | |
|---|---|
| Kind | rare shape |
| Component | RH5527 and RH5530 analyzers and code fixes (shared single-line check `IsSingleLineExcludingAttributeLists`); the formatter's accessor-list layout and initializer join (FMT-BREAK-016, FMT-BREAK-032); SHARED-DIAG-008 |

## Input

```csharp
using System;

internal class C
{
    public int Value { [return: Obsolete] get; set; } =
        1;
}
```

## Output today

Whole-document formatting joins the value and keeps the list on the property's line:

```csharp
    public int Value { [return: Obsolete] get; set; } = 1;
```

RH5527 reports `[return: Obsolete]` on the input, judged on the source as written; its fix (`fixed (1 action(s), 1 iteration(s))`, LF and CRLF) writes

```csharp
    public int Value { [return: Obsolete]
        get; set; } =
        1;
```

and formatting that result gives a different end state than formatting the input:

```csharp
    public int Value
    {
        [return: Obsolete]
        get;
        set;
    } = 1;
```

RH5530 gives the same with `[Obsolete]` in place of `[return: Obsolete]`.

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh RH5527 <fixture-dir>`, `scripts/apply-fix.sh RH5530 <fixture-dir>`, and `scripts/format.sh --dry-run Input.cs` on the input and on the fix result.

## Question

**1 · RH5527 · Return value attributes must be on their own line - accessor attribute on a property whose initializer value wraps**

Input: as above.

Before (`main`): reported; the fix gives the layout under *Output today*.

After, A (recommended): unchanged from *Before*.

After, B: not reported, because formatting keeps the list on the property's line once the value is joined.

Why A: B needs the rule to predict the formatter's initializer join for a shape people seldom write.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-01 | issue #2062 | #2053 |
