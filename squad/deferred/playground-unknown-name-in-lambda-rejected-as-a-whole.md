# The Playground does not see an unknown name in a lambda that the compiler rejects as a whole

| | |
|---|---|
| Kind | rare shape |
| Component | the Playground's line about unknown types, which no longer exists (PLAY-024, retired) |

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

```text
M: total 0
```

RH2009 computes the same total in the project, because `&` never counts (RH2009-003), so the missing declaration makes no difference, and the page shows no line about unknown types for any code. Derived from RH2009-003 and PLAY-022. Before, RH2009 counted 1 for a `bool` property `Settings.On`, and the page did not say that its total could differ.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | cognitive-complexity-visualizer | #2481 |
| 2026-12-30 | rh2009-syntax-only | #2550 |
