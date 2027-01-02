# Array initializer written without spaces gets no space after `{` but one before `}`

| | |
|---|---|
| Kind | rare shape |
| Component | formatter, horizontal whitespace inside an array initializer's braces |

## Input

```csharp
class C{void M(){int[]c=new[]{1,2};}}
```

## Output today

`scripts/format.sh` on the input above (a file outside the repository):

```csharp
class C
{
    void M()
    {
        int[] c = new[] {1, 2 };
    }
}
```

The space inside the braces is uneven: none after `{`, one before `}`. Seen in an example of the trivia-free measurement; no corpus file was named that holds the shape as authored.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | trivia-free-accepted-gaps | #2310 |
