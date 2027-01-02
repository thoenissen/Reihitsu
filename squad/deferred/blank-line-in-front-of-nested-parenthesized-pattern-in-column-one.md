# A blank line is written in front of a nested parenthesized pattern whose `((` starts in column one

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase, `LineBreakInitializerRewriter.VisitParenthesizedPattern` |

## Input

```csharp
class C
{
    bool M(object o)
    {
        return o is [1,
((int
or 2))];
    }
}
```

## Output today

```csharp
class C
{
    bool M(object o)
    {
        return o is [
                        1,

                        (
                            (
                                int
                                or 2
                            )
                        )
                    ];
    }
}
```

Observed with the command-line tool on a fixture outside the repository. With any indentation in front of `((`, no blank line is written. The output is stable, and no user code is damaged; no corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | issues #2229, #2230 | #2431 |
