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

```csharp
class C
{
    public int P3

    /** d3 */ {
        get;
        set;
    }
}
```

The comment keeps its place between the name and `{`. An indexer and an event with accessors get the same blank line. A `/* d3 */` comment in the same place gives `public int P3 /* d3 */` with `{` on the next line and no blank line. The method form, `int M1 /** d6 */ () => 1;`, is refused: `error: C.cs(3,12): unsupported syntax: a comment or directive in front of the ( of a parameter list. The file was left unchanged.`

Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs`.

## Question

**1 · Formatter · a documentation comment between a property's name and its accessor list**

Input:
```csharp
public int P3 /** d3 */ { get; set; }
```

Before (`main`):
```csharp
public int P3

/** d3 */ {
    get;
    set;
}
```

After, A (recommended): the comment stays on the line of the name, without blank lines.
```csharp
public int P3 /** d3 */
{
    get;
    set;
}
```

After, B: the comment moves onto its own line above the member.
```csharp
/** d3 */
public int P3
{
    get;
    set;
}
```

Why A: it is the layout a `/* */` comment in the same place gets today, and it keeps the comment next to what it follows.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2303 | #2278 |
