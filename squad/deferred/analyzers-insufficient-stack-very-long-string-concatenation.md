# A string concatenation of thousands of operands overflows the stack of RH1003 and makes RH2009 fail

| | |
|---|---|
| Kind | rare shape |
| Component | RH1003 analyzer (`IsFlattenableAddition`), RH2009 analyzer |

## Input

A string concatenation of N operands in one expression, shown here with three:

```csharp
class C
{
    string M(string a)
    {
        return a + "x" + a;
    }
}
```

## Output today

On a thread with a stack of 1.5 MB, RH1003 passes 3,500 operands and overflows the stack at 4,000, which ends the process. At 3,500 operands, RH2009 reports `AD0001`. Both were run in a harness that analyzes on such a thread; a larger stack hides them. No user code is damaged. The repository's `src/` was not searched for a chain of this length, and no corpus file is known.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | rh8401-documents-nothing | #2509 |
