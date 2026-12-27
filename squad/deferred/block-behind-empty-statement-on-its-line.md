# The `{` of a block behind an empty statement on its line

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase, `LineBreakBlockRewriter`; FMT-BREAK-002 and FMT-BREAK-006, FMT-PIPE-004 |

## Input

```csharp
class C
{
    void A()
    {
    }

    void M(int x, int y)
    {
        ; { if (x == 1) { A(); } }
    }
}
```

## Output today

`scripts/format.sh <file>` gives in the first run

```csharp
        ; {
            if (x == 1)
            {
                A();
            }
        }
```

and in the second run

```csharp
        ;
        {
            if (x == 1)
            {
                A();
            }
        }
```

Where the `{` ends up depends on what the block holds:

| Input | First run | Second run |
|---|---|---|
| `; { A(); }` | `{` on its own line | the same |
| `; { if (x == 1) { A(); } }` | `; {` | `{` on its own line |
| `; { switch (y) { case 1: A(); break; } }` | `; {` | `{` on its own line |
| `; { switch (y) { case 1: { A(); } break; } }` | `; {` | `; {` |

FMT-BREAK-002 asks for the brace on its own line, and FMT-BREAK-006 leaves the statement next to an empty statement as written. No code is damaged; two of the shapes need two runs, against FMT-PIPE-004. No file of `src/` holds the shape; `thoenissen/Scruffy` was not searched. Tests hold the last row's shape stable in the second run without stating where the `{` goes.

## Question

**Formatter · line breaks: a block behind an empty statement on its line**

Input: as above.

Before (`main`): as under *Output today*.

After, A (recommended; the second run's output): the `{` starts its own line for every content.

After, B: the block stays behind the `;` for every content, as in the first run's output.

Why A: every other block's `{` starts its own line, and a second run already gives it for most contents.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | section-block-comment | #2491 |
