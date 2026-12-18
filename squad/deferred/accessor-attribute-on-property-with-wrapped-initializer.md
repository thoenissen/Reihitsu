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

Since the change that stopped an initializer from counting when the line-break phase and the attribute-placement rules judge whether a property is on one line, RH5527 and RH5530 no longer report the input (`scripts/apply-fix.sh RH5527 <fixture-dir>` and `scripts/apply-fix.sh RH5530 <fixture-dir>`: `no-diagnostic`, LF and CRLF), and whole-document formatting gives

```csharp
    public int Value { [return: Obsolete] get; set; } = 1;
```

so the fix result and the formatter no longer disagree: option B below now holds. Observed on the branch of the run of issues #1552 and #2059 at `961c4cb`.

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
| 2026-12-18 | issues #1552, #2059 | #2323 |
