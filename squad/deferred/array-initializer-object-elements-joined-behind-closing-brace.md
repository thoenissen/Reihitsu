# Array initializer of object-initializer elements written on one line joins the next element behind `}`

| | |
|---|---|
| Kind | rare shape |
| Component | formatter, line breaks between array-initializer elements |

## Input

```csharp
class Item{public int X{get;set;}}class C{void M(){var a=new[]{new Item{X=1},new Item{X=2}};}}
```

## Output today

`scripts/format.sh` on the input above (a file outside the repository):

```csharp
class Item
{
    public int X { get; set; }
}
class C
{
    void M()
    {
        var a = new[]
                {
                    new Item
                    {
                        X = 1
                    }, new Item
                       {
                           X = 2
                       }
                };
    }
}
```

The second element stays behind the first element's closing brace and its initializer is indented from there. No corpus file was named that holds the shape as authored.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | trivia-free-accepted-gaps | #2310 |
