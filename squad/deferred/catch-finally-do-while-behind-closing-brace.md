# `catch`, `finally`, and the `while` of a `do` on the line of the closing brace in front of them

| | |
|---|---|
| Kind | rare shape |
| Component | no rule; RH5121 reports only an `else` there |

## Input

```csharp
using System.IO;

class C
{
    void M(bool a, int c)
    {
        try
        {
            c++;
        } catch (IOException)
        {
            c--;
        } finally
        {
            c = 0;
        }
        do
        {
            c++;
        } while (a);
    }
}
```

## Output today

`scripts/apply-fix.sh --diagnostics-only` reports nothing for RH5121 and RH5402. Formatting the document puts each keyword on a line of its own (FMT-BREAK-002, FMT-BREAK-004).

## Question

Should rules of their own report these keywords behind a closing brace, as RH5121 reports an `else`? The maintainer chose RH5121 for the `else` alone and was told that the others can follow in rules of their own. Recommendation: only when they are wanted; the formatter moves them already.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | embedded-statement-own-line | #2567 |
