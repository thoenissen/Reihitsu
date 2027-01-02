# Thousands of comments in one argument list: deciding the RH5104 fix grows faster than the comment count

| | |
|---|---|
| Kind | rare shape |
| Component | RH5104 code fix: the `GetNextToken` calls per diagnostic in `IsListElement` and `SeparatesTokensThatWouldMerge`, which walk the children of the surrounding list |

## Input

One call whose argument list holds N arguments on lines of their own, with a comment in front of each comma:

```csharp
class C
{
    void M(params int[] a)
    {
        M(1/* c */,
          1/* c */,
          // … N arguments …
          1);
    }
}
```

## Output today

The output is right. Deciding whether the fix is offered for every comment, as Fix All does, took about 0.01 s for 250 comments and 0.47 s for 2,000 before the fix checked whether the tokens around a comment would merge. With that check, 8,000 comments take about 4.3 s, of which the check takes about 0.6 s. Each number was measured once. Reading the token behind the comment with `FindToken` instead of `GetNextToken` should avoid the walk in the check; this was not tried. No code is damaged, and no corpus file is known to hold the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-26 | comment-removal-joins-tokens | #2505 |
