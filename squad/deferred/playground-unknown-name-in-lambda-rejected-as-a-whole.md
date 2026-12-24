# The Playground does not see an unknown name in a lambda that the compiler rejects as a whole

| | |
|---|---|
| Kind | rare shape |
| Component | `PlaygroundUnknownNames`, the line about unknown types (PLAY-022, PLAY-024) |

## Input

```csharp
using System;

class A
{
    Func<string, bool> _f;

    void M(bool strict)
    {
        _f ??= x => Settings.On & strict;
    }
}
```

`Settings` is declared in another file of the project, and it is the only unknown name of the code.

## Output today

The Playground with "Show cognitive complexity" ticked, measured on its counting in a Release build:

```text
M: total 0
```

The line `Some types in this code are unknown here, so a total can differ from the one RH2009 computes in your project.` is missing, although RH2009 counts 1 in the project. PLAY-022 states it as a limit: the compiler reports an error for the lambda only as a whole, and none for the name in it. The same happens for a lambda on the right side of `??`, in a tuple that is an argument, and in a `?:` or `switch` expression that is an argument. With any other unknown name in the code, the line shows.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | cognitive-complexity-visualizer | #2481 |
