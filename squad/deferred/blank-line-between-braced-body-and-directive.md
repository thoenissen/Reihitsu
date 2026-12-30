# A blank line between a body that gets braces and a directive behind it moves behind the directive

| | |
|---|---|
| Kind | rare shape |
| Component | formatter `StructuralTransformPhase` (`ControlFlowBraceTransform`, FMT-STRUCT-001), `BlankLinePhase` (FMT-BLANK-005) |

## Input

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a) F();

#if X
        F();
#endif
        F();
    }
}
```

The body of a loop, `using`, `lock`, `fixed`, or `do` behaves the same, and so does a `#pragma` in place of the group.

## Output today

The author's blank line above the directive is lost, and one is written behind the last directive. With the braces already written, the blank line stays:

```csharp
        if (a)
        {
            F();
        }
#if X
        F();
#endif

        F();
```

Observed with `scripts/format.sh Input.cs`. The corpus was not searched.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-30 | brace-embedded-statements | #2546 |
