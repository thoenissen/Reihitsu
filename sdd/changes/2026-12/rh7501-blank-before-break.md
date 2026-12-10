# The RH7501 fix puts the `break` directly below the block

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH7501-004 |

## What

The RH7501 code fix moves the `break` that ends a section's block behind the block's closing brace. Until now, a blank line in front of the `break` moved with it. The fix put the `break` behind the brace with that blank line in between. RH7501-004 left this case open.

With this change, the fix removes the blank lines in front of the `break`, so the `break` and the comments that move with it start directly below the closing brace. This includes two or more blank lines in a row, and a blank line behind the opening brace when the `break` is the block's only statement. A comment in front of the `break` moves with it only when no blank line separates the two. A comment above a blank line stays in the block, in front of the closing brace, and the blank lines between that comment and the `break` are removed.

What RH7501 reports does not change. Three neighbouring cases of the same fix change with it. The first two change because the split has to read line ends and blank lines in the same trivia, and the third because the fix has to know where the line it puts the `break` on starts:

- The fix is no longer offered when a comment that spans several lines would move with the `break`. Until now the first line of such a comment moved to the brace's column and its other lines kept theirs.
- The fix is no longer offered when a documentation comment of either form, `///` or `/** */`, would move with the `break`, or stands on the `break`'s line, inside the `break` statement, or behind the token in front of the `break` on its line. Until now a `break` behind a `///` comment kept its old column, a documentation comment of either form behind the `break` stayed in the block at the start of its line while the next token joined the `break`'s line, one behind the statement in front of the `break` moved away from that statement and put the closing brace on its line, and the result differed with the documentation mode of the parse. A `/** */` comment above the `break` or inside its statement moved correctly until now; the fix is withheld for it too, so that one check covers every place.
- The fix is no longer offered when the block's closing brace does not end its line: a token follows the brace before the next line end, such as the next section's `case` label or the switch's closing brace, or a documentation comment of either form stands behind the brace on its line. Until now the fix put the `break` on the brace's line and moved the comment or token behind the brace to the start of the next line. This was so before this change as well. A comment behind the brace that is not a documentation comment does not withhold the fix, and its result does not change.

The fix's result for a `break` with no blank line and none of these comments at it, in a block whose closing brace ends its line, does not change.

## Why

RH5010 asks for a blank line in front of a `break` that follows another statement inside a block. SHARED-BLANK-004 exempts only a `break` that the section owns directly. So nearly every section that RH7501 reports, in code that satisfies RH5010, has this blank line. For that code, the fix always produced `}`, a blank line, and `break;`. That is not the shape the rule asks for, and not the shape the rule page and the formatter's braced sections (FMT-SWITCH-002) show. The blank line separated the `break` from the work inside the block. Behind the brace, the brace does that job.

SHARED-FIX-003 ties a comment to the code below it only when no blank line separates them. So the `break` does not take along a comment that a blank line separates from it, and that comment stays with the code above it, in the block.

The maintainer chose both outputs. The answers were given in the chat of the session that implemented thoenissen/Reihitsu#1437, not on the issue.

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

After: no code fix is offered; the diagnostic stays.

A `///` comment behind the `break`:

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
                    break; /// done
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
/// done
                }
                break;         }
    }
```

After: no code fix is offered; the diagnostic stays. The same holds for a `///` comment behind the statement in front of the `break` on its line, for one inside the `break` statement, and in every documentation mode of the parse.

A `/** */` comment behind the `break`, in the input above with `break; /** done */` in place of `break; /// done`, gives today the same *Before* as the `///` comment, with `/** done */` in its place, and the same *After*: no code fix is offered.

A `/** */` comment above the `break`:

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
                    /** leave the section */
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
                /** leave the section */
                break;
```

After: no code fix is offered; the diagnostic stays. The same holds for a `/** */` comment on the `break`'s line in front of it, inside the `break` statement, behind the statement in front of the `break` on its line, and behind the opening brace of a block that holds only the `break`, on one line or on several, in every documentation mode of the parse. The empty comment `/**/` is not a documentation comment and does not withhold the fix.

A documentation comment behind the block's closing brace, and the next section's `case` label behind it:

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
                } /** after the block */

            case 2:
                {
                    A();
                    break;
                } case 3:
                {
                    A();
                }
                break;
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
                }                 break;
/** after the block */

            case 2:
                {
                    A();
                }                 break;
case 3:
```

After: no code fix is offered for either section; the diagnostics stay. The same holds for a `///` comment behind the brace, for a documentation comment behind it that spans several lines, for the switch's closing brace behind it, and for a token behind a comment that starts on the brace's line and spans several lines, with no line end between them, in every documentation mode of the parse. A comment behind the brace that is not a documentation comment, such as `} // after the block`, `} /* after the block */`, or the empty comment `/**/`, does not withhold the fix, also when it spans several lines: it stays behind the brace, and the `break` starts below its last line, as until now.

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

After: no code fix is offered; the diagnostic stays. The same holds for a comment behind the `break` on its line that spans several lines.

Code fixes that format the affected node: none. The RH7501 fix edits the switch section without the formatter, and no formatter output changes.

## Decisions

### The fix removes the blank lines in front of the moved `break`

Maintainer answer (option A of the first output question, given in the session chat): the fix removes every blank line in front of the moved `break`, so `break;` stands directly below `}`. This includes two or more blank lines in a row, and a blank line behind `{` when the `break` is the block's only statement. The first two *Before* and *After* pairs above show it.

### A comment moves with the `break` only when no blank line separates them

Maintainer answer (option A of the second output question, given in the session chat): a comment in front of the `break` moves with it only when no blank line separates the two. A comment above a blank line stays in the block, and the blank lines between it and the `break` are removed. For `A();`, a blank line, `// first`, a blank line, `// second`, and `break;`, `// first` stays in the block, and `// second` and `break;` move directly below `}` (`case 3` of the third pair above).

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

The lines of a comment that spans several lines cannot all move with the `break` without changing the comment's text (SHARED-FIX-007, *Moved code*). Such a comment directly at a `break` is rare, so the fix is withheld, which is a cheap check of the comments that move. The comments that move are those on the lines that move with the `break`, on the `break`'s own line, and inside the `break` statement, such as `break /* … */;`. Two kinds of comment that spans several lines do not move, so they do not withhold the fix:

- a comment that stays in the block, above a blank line;
- a comment that starts on the line of the token in front of the `break`; it belongs to that token and stays with it, as it does today.

### A documentation comment at the `break` withholds the fix

Decided without asking the maintainer: withholding a fix for a rare input class puts no output in question (`sdd/policy.md`, *Code-fix coverage*).

The fix is not offered when a documentation comment of either form, `///` or `/** */`, stands on a line that would move with the `break`, on the `break`'s own line, inside the `break` statement, or behind the token in front of the `break` on that token's line. A documentation comment there documents nothing (SHARED-COMMENT-001), so the class is rare. Where the syntax tree puts such a comment depends on the documentation mode of the parse: parsed, a documentation comment of either form behind code is the leading trivia of the next token, so one behind `break;` belongs to the closing brace and one behind the statement in front belongs to the `break`; not parsed, it is the trailing trivia of the token in front. Whether two `///` lines in a row form one comment that spans several lines depends on the mode too. The cause is the form of the comment, not the `///` text: an earlier draft withheld the fix only for `///` and let `/** */` comments behind code through to the same misplacement. The check reads a comment's text as SHARED-COMMENT-001 does for a parse that does not read documentation comments, so it is the same in every mode, and the fix does not model how the parser groups or places such comments. A documentation comment on a line that stays in the block, above a blank line, does not withhold the fix, and neither does the empty comment `/**/`.


### A block whose closing brace does not end its line withholds the fix

Decided without asking the maintainer: withholding a fix for a rare input class puts no output in question (`sdd/policy.md`, *Code-fix coverage*).

The fix puts the `break` behind the block's closing brace and leaves the trivia behind the brace as they are, so it relies on the brace ending its line. It is not offered when a token follows the brace before the next line end, or when a documentation comment of either form stands behind the brace on its line. A line end is the end of a line outside a comment, so a token behind a comment that starts on the brace's line and spans several lines, with no line end between them, withholds the fix too. Parsed, a documentation comment behind the brace is the leading trivia of the token behind it, so the brace's own trivia end no line; not parsed, the comment and its line end belong to the brace. The fix reads documentation comments behind the brace as it reads them at the `break`, by their text, so it behaves the same in every documentation mode. Code on the closing brace's line, and a documentation comment behind code, are rare. This was the case before this change too; it is refused in this change because it is the same cause as the documentation comments at the `break`: the fix assumed where a line ends instead of checking it. A comment behind the brace that is not a documentation comment ends with the brace's line end in every mode, so it does not withhold the fix.

## Alternatives considered

- **The blank line moves with the `break` (the old result)** — rejected by the maintainer: it leaves the section in a shape the rule does not ask for.
- **Everything in front of the `break` moves, and only the blank lines directly behind the brace go** — rejected by the maintainer: it moves a comment about the code above to the `break` and keeps a blank line between that comment and the `break`.
- **Everything in front of the `break` moves, and every blank line among it goes** — rejected by the maintainer: it joins a comment about the code above to the `break`.
- **Re-indent every line of a moving comment that spans several lines** — rejected: it changes the text of a `/* */` comment, and for `///` lines it needs a rewrite of the documentation comment's structured trivia, for a rare input.
- **Move a single `///` line with the `break`, and withhold the fix only for two or more `///` lines in a row** — rejected: in the mode that does not parse documentation comments, it has to imitate from the text how the parser groups `///` lines, and it still missed `///` comments behind the `break` and inside its statement. Withholding the fix for every documentation comment at the `break` covers the whole class with one check of the comment's text.
- **Withhold the fix only for `///` comments, or only where a documentation comment is misplaced today** — rejected: a `/** */` documentation comment behind code is placed by the parser exactly like a `///` comment, so a `///`-only check misses it, and a check of only the misplaced positions is a list of cells that a new position escapes. Withholding the fix for both forms in every place at the `break` refuses the class by its cause.
- **Put the `break` on a line of its own and break the brace's line behind it** — rejected: it rearranges the line of the closing brace and moves the next section's label, the switch's closing brace, or a comment that belongs behind the brace, which RH7501-004 leaves as laid out, for a rare input.
- **Withhold the fix only for documentation comments behind the brace, or only for a token on the brace's line** — rejected: both are places of one cause, that the brace does not end its line, and a check of one place lets the other through.
