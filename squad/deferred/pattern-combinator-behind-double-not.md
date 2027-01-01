# A pattern combinator behind a double `not` in front of a multi-line pattern stays in the middle of a line

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase, `PatternChainUtilities` (FMT-BREAK-017) |

## Input

```csharp
class P
{
    public int A { get; set; }
}

class C
{
    void M(object o)
    {
        var a = o is not not {
            A: 1
        } or null;
        var b = o is not {
            A: 1
        } or null;
    }
}
```

## Output today

`scripts/format.sh <file>` starts a line with the combinator behind one `not`, and leaves it behind the brace after two:

```csharp
class P
{
    public int A { get; set; }
}

class C
{
    void M(object o)
    {
        var a = o is not not
                  {
                      A: 1
                  } or null;
        var b = o is not
                  {
                      A: 1
                  }
                  or null;
    }
}
```

FMT-BREAK-017 names one `not` only, and RH5309 follows it. No user code is damaged, and no corpus file is known to hold the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | pattern-combinator-line | #2566 |
