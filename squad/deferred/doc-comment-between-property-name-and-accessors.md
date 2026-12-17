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

The shape remains for a property or indexer list whose accessors have bodies, and for an event's list; both still get the blank line:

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

    public int P3

    /** d3 */ {
        get => _r;
    }
}
```

and `event Action E /** e */ { add { _h += value; } remove { _h -= value; } }` gives `event Action E`, a blank line, then `/** e */ {` with the accessors spread below. A `/* d3 */` comment in the same place gives `public int P3 /* d3 */` with `{` on the next line and no blank line. The method form, `int M1 /** d6 */ () => 1;`, is refused: `error: C.cs(3,12): unsupported syntax: a comment or directive in front of the ( of a parameter list. The file was left unchanged.`

Observed with `scripts/format.sh --dry-run` on the tree of the pull request that declared FMT-UNSUP-025 (thoenissen/Reihitsu#2318).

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
| 2026-12-17 | issue #2136 | #2318 |
