# The RH7501 fix puts the `break` directly below the block

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH7501-004 |

## What

The RH7501 code fix moves the `break` that ends a section's block behind the block's closing brace. Until now, a blank line in front of the `break` moved with it. The fix put the `break` behind the brace with that blank line in between. RH7501-004 left this case open.

With this change, the fix removes the blank lines in front of the `break`, so the `break` and the comments that move with it start directly below the closing brace. This includes two or more blank lines in a row, and a blank line behind the opening brace when the `break` is the block's only statement. A comment in front of the `break` moves with it only when no blank line separates the two. A comment above a blank line stays in the block, in front of the closing brace, and the blank lines between that comment and the `break` are removed.

What RH7501 reports does not change. Two neighbouring cases of the same fix change with it, because the split has to read line ends and blank lines in the same trivia:

- A `break` behind a `///` documentation comment now lines up with the closing brace, as RH7501-004 already required. Until now it kept its old column.
- The fix is no longer offered when a comment that spans several lines would move with the `break`. Until now the first line of such a comment moved to the brace's column and its other lines kept theirs.

The fix's result for a `break` with no blank line and no such comment in front of it does not change.

## Why

RH5010 asks for a blank line in front of a `break` that follows another statement inside a block. SHARED-BLANK-004 exempts only a `break` that the section owns directly. So nearly every section that RH7501 reports, in code that satisfies RH5010, has this blank line. For that code, the fix always produced `}`, a blank line, and `break;`. That is not the shape the rule asks for, and not the shape the rule page and the formatter's braced sections (FMT-SWITCH-002) show. The blank line separated the `break` from the work inside the block. Behind the brace, the brace does that job.

SHARED-FIX-003 ties a comment to the code below it only when no blank line separates them. So the `break` does not take along a comment that a blank line separates from it, and that comment stays with the code above it, in the block.

The maintainer chose both outputs (thoenissen/Reihitsu#1437).

## Visible output changes

The RH7501 code-fix result changes. The formatter's output, the diagnostics, and the CLI do not change. The rule page's example gains the blank line that RH5010 asks for, and its correction stays as it was.

A blank line, and two blank lines, in front of the `break`:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();

                    break;
                }

            case 2:
                {
                    A();


                    break;
                }
        }
    }

    void A()
    {
    }
}
```

Before:

```csharp
            case 1:
                {
                    A();
                }

                break;

            case 2:
                {
                    A();
                }


                break;
```

After:

```csharp
            case 1:
                {
                    A();
                }
                break;

            case 2:
                {
                    A();
                }
                break;
```

A blank line behind the opening brace of a block that holds only the `break`:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {

                    break;
                }
        }
    }
}
```

Before:

```csharp
            case 1:
                {
                }

                break;
```

After:

```csharp
            case 1:
                {
                }
                break;
```

Comments and blank lines in front of the `break`:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();

                    // leave the section
                    break;
                }

            case 2:
                {
                    A();
                    // about A

                    break;
                }

            case 3:
                {
                    A();

                    // first

                    // second
                    break; // done
                }
        }
    }

    void A()
    {
    }
}
```

Before:

```csharp
            case 1:
                {
                    A();
                }

                // leave the section
                break;

            case 2:
                {
                    A();
                }
                // about A

                break;

            case 3:
                {
                    A();
                }

                // first

                // second
                break; // done
```

After:

```csharp
            case 1:
                {
                    A();
                }
                // leave the section
                break;

            case 2:
                {
                    A();
                    // about A
                }
                break;

            case 3:
                {
                    A();

                    // first
                }
                // second
                break; // done
```


A `///` documentation comment in front of the `break`:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                    /// leave the section
                    break;
                }
        }
    }

    void A()
    {
    }
}
```

Before:

```csharp
            case 1:
                {
                    A();
                }
                /// leave the section
                    break;
```

After:

```csharp
            case 1:
                {
                    A();
                }
                /// leave the section
                break;
```

A comment that spans several lines and would move with the `break`:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                    /* leave
                       the section */
                    break;
                }
        }
    }

    void A()
    {
    }
}
```

Before:

```csharp
            case 1:
                {
                    A();
                }
                /* leave
                       the section */
                break;
```

After: no code fix is offered; the diagnostic stays. The same holds for two or more `///` lines in a row, and for a comment behind the `break` on its line that spans several lines.

Code fixes that format the affected node: none. The RH7501 fix edits the switch section without the formatter, and no formatter output changes.

## Decisions

### The fix removes the blank lines in front of the moved `break`

Maintainer answer (thoenissen/Reihitsu#1437, option A of the first output question): the fix removes every blank line in front of the moved `break`, so `break;` stands directly below `}`. This includes two or more blank lines in a row, and a blank line behind `{` when the `break` is the block's only statement. The first two *Before* and *After* pairs above show it.

### A comment moves with the `break` only when no blank line separates them

Maintainer answer (thoenissen/Reihitsu#1437, option A of the second output question): a comment in front of the `break` moves with it only when no blank line separates the two. A comment above a blank line stays in the block, and the blank lines between it and the `break` are removed. For `A();`, a blank line, `// first`, a blank line, `// second`, and `break;`, `// first` stays in the block, and `// second` and `break;` move directly below `}` (`case 3` of the third pair above).

### A `break` behind a `///` comment lines up with the closing brace

Decided without asking the maintainer: RH7501-004 already required the moved `break` to start in the column of `}`, so no output is in question. A `///` documentation comment keeps the line end that ends it inside its own trivia, and the fix did not count that line end, so the `break` behind it kept its old column. The split this change adds reads line ends and blank lines in the same trivia, so the fix now reads every line end, that of a `///` comment included, by the one rule the repository's code fixes share. The `///` pair above shows the result.

### The blank lines in front of the `break` are what the diagnostic is about

SHARED-FIX-006 keeps the blank lines between a changed node and its neighbours, unless those blank lines are the code the diagnostic is about. The fix changes the `break`'s neighbour from the statement in front of it to the block's closing brace. A blank line that separated the `break` from that statement does not carry over to the brace. RH7501-004 states that these blank lines count as part of what the RH7501 diagnostic is about. SHARED-FIX-006 itself does not change.

### The cut lies at the last blank line in front of the `break`

The `break`'s leading trivia is split at the last blank line in it:

- what lies behind that line moves with the `break`;
- the comments in front of that line stay in the block, with the blank lines among them as written;
- the run of blank lines that ends at that line is removed.

The check reads only the `break`'s own leading trivia (a cheap syntactic check, `sdd/policy.md`, *Special cases do not grow the source*). A blank line is a line that holds only whitespace outside a comment, so an empty line inside a comment that spans several lines does not split it.

### A comment that spans several lines withholds the fix only when it moves

Decided without asking the maintainer: withholding a fix for a rare input class puts no output in question (`sdd/policy.md`, *Code-fix coverage*).

The lines of a comment that spans several lines cannot all move with the `break` without changing the comment's text (SHARED-FIX-007, *Moved code*). Such a comment directly at a `break` is rare, so the fix is withheld, which is a cheap check of the comments that move. The comments that move are those on the lines that move with the `break`, on the `break`'s own line, and inside the `break` statement, such as `break /* … */;`. Two or more `///` lines in a row form one documentation comment that spans several lines and are decided the same way, whatever the documentation mode of the parse. Two kinds of comment that spans several lines do not move, so they do not withhold the fix:

- a comment that stays in the block, above a blank line;
- a comment that starts on the line of the token in front of the `break`; it belongs to that token and stays with it, as it does today.


## Alternatives considered

- **The blank line moves with the `break` (the old result)** — rejected by the maintainer: it leaves the section in a shape the rule does not ask for.
- **Everything in front of the `break` moves, and only the blank lines directly behind the brace go** — rejected by the maintainer: it moves a comment about the code above to the `break` and keeps a blank line between that comment and the `break`.
- **Everything in front of the `break` moves, and every blank line among it goes** — rejected by the maintainer: it joins a comment about the code above to the `break`.
- **Re-indent every line of a moving comment that spans several lines** — rejected: it changes the text of a `/* */` comment, and for `///` lines it needs a rewrite of the documentation comment's structured trivia, for a rare input.
