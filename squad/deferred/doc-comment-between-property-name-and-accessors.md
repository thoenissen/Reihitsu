# A `/** */` comment between a property's name and its accessor list gets blank lines

| | |
|---|---|
| Kind | rare shape |
| Component | formatter documentation-comment phase (`DocumentationCommentFormattingPhase`) |

## Input

```csharp
class C
{
    public int P3 /** d3 */ { get; set; }
}
```

## Output today

A list of plain auto accessors, as in the input above, is now refused as a whole (FMT-UNSUP-025):

```text
error: A.cs(3,19): unsupported syntax: a comment or directive in front of the { of an accessor list. The file was left unchanged.
```

For a property whose accessors have bodies, the comment stays on the line of the name, without blank lines, which is option A of the question this entry carried:

```csharp
class C
{
    private int _r;

    public int P3 /** d3 */ { get { return _r; } }
}
```

gives

```csharp
class C
{
    private int _r;

    public int P3 /** d3 */
    {
        get => _r;
    }
}
```

Observed with `scripts/format.sh`. The event form was not run again.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2303 | #2278 |
| 2026-12-17 | issue #2136 | #2318 |
| 2026-12-25 | undocumenting-comment-own-line: the property form gets no blank lines any more | #2486 |
