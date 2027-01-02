# An accessor block with a comment behind its statement and a documentation comment behind its brace becomes an expression body

| | |
|---|---|
| Kind | rare shape |
| Component | formatter structural phase, conversion of an accessor block to `=>`; FMT-STRUCT-012, FMT-DOC-003, FMT-DOC-014 |

## Input

```csharp
class C
{
    int _v;

    int P
    {
        get { return _v; }
        set { _v = value; /* a */
        } /** d */
    }
}
```

## Output today

`scripts/format.sh <file>` converts the last accessor:

```csharp
class C
{
    int _v;

    int P
    {
        get => _v;
        set => _v = value; /* a */ /** d */
    }
}
```

The neighbours:

- With `// a` in place of `/* a */`, `/** d */` gets a line of its own below an empty line.
- With `/* d */` in place of `/** d */`, the block is kept.
- With the two comments around the block of an accessor that is not the last one, the block is kept.

FMT-STRUCT-012 keeps a block when both the statement and the brace carry a trailing comment, and FMT-DOC-014 treats a documentation comment that documents nothing as one that trails the text in front of it. The parser gives the comment to the `}` of the accessor list. The output compiles and no comment is lost.

## Question

After, A (recommended; written from the requirements, not run): the block is kept, as with `/* d */`:

```csharp
class C
{
    int _v;

    int P
    {
        get => _v;
        set
        {
            _v = value; /* a */
        } /** d */
    }
}
```

After, B: unchanged from today; FMT-STRUCT-012 names the documentation comment as an exception.

Why A: it is what the requirements state, and what the same comments give at every other accessor.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | comment-closing-line | #2506 |
