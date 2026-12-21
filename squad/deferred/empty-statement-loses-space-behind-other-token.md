# An empty statement behind a token other than a label's colon loses the space in front of it

| | |
|---|---|
| Kind | rare shape |
| Component | formatter horizontal-spacing phase (FMT-SPACE-004, no space before `;`) |

## Input

```csharp
class C
{
    void M(bool b, object o)
    {
        while (b) ;
        M(b, o); ;
        lock (o) ;
    }
}
```

## Output today

```csharp
class C
{
    void M(bool b, object o)
    {
        while (b);
        M(b, o);;

        lock (o);
    }
}
```

Produced with `scripts/format.sh` on the branch of the run that made a label's colon keep one space in front of an empty statement (FMT-SPACE-042). The same holds for `for (;;) ;` and `do ; while (b);`. RH3102 reports every empty statement. No corpus file holds the shape (the `while (…);` lines in `src/` and `thoenissen/Scruffy` end `do` statements).

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | issues #1559, #1550 | #2375 |
