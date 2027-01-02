# The line-break phase, run alone on formatted output, leaves a trailing space in a tuple whose pattern holds a comment

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase (FMT-PIPE-027) |

## Input

```csharp
class P
{
    public int A { get; set; }

    public int B { get; set; }
}

class C
{
    void M(object o)
    {
        var a = (o is P
                   and
                   {
                       // note
                       A: 1,
                       B: 2
                   },
                 1);
    }
}
```

## Output today

The formatter's whole output is stable. The line-break phase, run alone on that output as FMT-PIPE-027 asks, returns a trailing space behind `P`. The run saw this in a unit test that called the phase directly, not through a script. No user code is damaged, and the corpus was not searched for the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | pattern-combinator-line | #2566 |
