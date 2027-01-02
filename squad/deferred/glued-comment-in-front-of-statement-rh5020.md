# A `/* */` comment glued in front of a statement at the start of its line: RH5020 reports it, the formatter inserts no blank line

| | |
|---|---|
| Kind | rare shape |
| Component | RH5020 analyzer; the formatter's blank-line phase (FMT-BLANK-011 for comments in front of statements) |

## Input

```csharp
class C
{
    void M(int a)
    {
        a++;
        /* x */ a++;
    }
}
```

## Output today

`scripts/format.sh` leaves the code unchanged (apart from the end of the file):

```csharp
class C
{
    void M(int a)
    {
        a++;
        /* x */ a++;
    }
}
```

`scripts/apply-fix.sh --diagnostics-only RH5020` reports `(6,9)-(6,16): RH5020: Comments should be preceded by a blank line.`

In front of a field, the same glued comment gets a blank line above it (FMT-BLANK-022, the maintainer's answer for fields), so the formatter and RH5020 agree there; in front of a statement they do not.

## Question

**1 · Formatter / RH5020 Comments should be preceded by a blank line · a comment glued in front of a statement**

Input: as above.

Before (`main`): unchanged; RH5020 reports `/* x */`.

After, A (recommended): the formatter inserts a blank line above a comment glued at the start of a line, as for a comment on its own line; RH5020 stays.

```csharp
class C
{
    void M(int a)
    {
        a++;

        /* x */ a++;
    }
}
```

After, B: RH5020 stops reporting a comment glued to the code behind it on the same line; the formatter stays.

Why A: the comment starts its line and reads as a comment of its own, as the maintainer decided for the same comment in front of a field.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | blank-lines-members-types | #2309 |
| 2026-12-26 | using-comment-own-line: `/* v */ using System;` below `extern alias X;`, or below a directive of its group, in the formatter's output | #2498 |
