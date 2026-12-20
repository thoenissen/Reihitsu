# A comment that starts the line of an initializer's closing brace keeps the brace behind it

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase (`LineBreakInitializerRewriter`), FMT-BREAK-021 |

## Input

```csharp
class D
{
    public int X;
}

class C
{
    void M()
    {
        var d = new D { X = 1
        /* c */ };
    }

    void N()
    {
        var d = new D { X = 1
        /** d */ };
    }
}
```

## Output today

The `}` stays behind the comment; with `/** d */` a blank line is added above the comment line:

```csharp
    void M()
    {
        var d = new D
                {
                    X = 1
                /* c */ };
    }

    void N()
    {
        var d = new D
                {
                    X = 1

                /** d */ };
    }
```

Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs`. Issue #2051 reports the same for assigned and non-assigned initializers, and behind an element and behind a comma alike.

## Question

**1 · Formatter · a comment that starts the line of an initializer's closing brace**

Input: as above.

Before (`main`): as under *Output today*.

After, A (recommended): the brace goes on its own line below the comment, and no blank line is added.

```csharp
        var d = new D
                {
                    X = 1
                    /* c */
                };
```

After, B: unchanged from *Before*; the brace stays glued to the comment, and the layout rules state the exception.

Why A: the initializer's closing brace stands on its own line everywhere else, and the blank line above `/** d */` follows from nothing the author wrote.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-30 | issue #2051 | #2045 |
