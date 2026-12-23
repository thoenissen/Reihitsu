# An opening brace with a comment behind it behaves like one without

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5022-001, RH5022-003, RH5022-004, RH5031-001, RH5031-003, RH8302-002, SHARED-BLANK-005, SHARED-BLANK-010 (new), SHARED-FIX-007, FMT-BLANK-007, FMT-BLANK-010 |

## What

A comment behind an opening brace, of any kind, belongs to the brace's line. For the blank line below it, `{ // note` behaves exactly like `{`:

- RH5022 reports the blank line directly below the brace also when a comment stands behind the brace, and its code fix deletes the run of blank lines. Until now it reported the line only when nothing but whitespace followed the brace. What follows the blank line does not matter; a `#region` or `#endregion` directive is no exception.
- RH5031 no longer asks for a blank line above a region directive that stands directly below such a brace.
- The formatter no longer inserts that blank line and removes one that stands there. In front of anything but a region directive it already removed it.
- Every code fix that removes a region directive line takes the blank line it leaves below such a brace with it, also when the comment spans lines.

Which line lies directly below an opening brace is stated once, in SHARED-BLANK-010.

A comment on a line of its own below the brace is not part of the brace's line. The blank line below it is not reported and stays, and RH5031 still asks for one between it and a region directive. The comment behind the brace itself is not reported and not moved.

## Why

The blank line sits directly below the brace and separates nothing, whether or not a comment stands behind the brace. The formatter removed it everywhere but in front of a region directive (FMT-BLANK-007), so analyzer and formatter disagreed, and the mirrored rules already look past such a comment: RH5024 reports the blank line above `} // note`, and RH5025 the one above `{ // note`.

In front of a region directive, SHARED-BLANK-005 counted the brace's line with a comment as content and required the blank line. The brace is the section boundary there with or without the comment, so the requirement treats both alike.

## Visible output changes

### RH5022 · a comment behind the brace

```csharp
class C
{
    void M(int a)
    { // note

        a++;
    }

    void N(int a)
    { /* a
         b */

        a++;
    }
}
```

Before: not reported. After:

```csharp
class C
{
    void M(int a)
    { // note
{|RH5022:
|}        a++;
    }

    void N(int a)
    { /* a
         b */
{|RH5022:
|}        a++;
    }
}
```

After the code fix:

```csharp
class C
{
    void M(int a)
    { // note
        a++;
    }

    void N(int a)
    { /* a
         b */
        a++;
    }
}
```

### RH5022, RH5031, and the formatter · a region directive below such a brace

```csharp
class C
{ // note

    #region R

    int _x;

    #endregion // R
}
```

Before: RH5022 reports nothing, and the formatter leaves the code unchanged. After, RH5022 reports the blank line:

```csharp
class C
{ // note
{|RH5022:
|}    #region R

    int _x;

    #endregion // R
}
```

After the RH5022 code fix, and after formatting:

```csharp
class C
{ // note
    #region R

    int _x;

    #endregion // R
}
```

The same holds in front of an `#endregion`. For this last block as the input — before, RH5031 reports the `#region`:

```csharp
class C
{ // note
    {|RH5031:#region R|}

    int _x;

    #endregion // R
}
```

and its code fix and the formatter insert the blank line; after, RH5031 does not report it, and the formatter leaves it unchanged. On the command line, `--check` therefore reports a file that holds the first form and passes one that holds the second.

### RH5404 · the formatted type holds such a brace

The RH5404 fix lays out the reported type through the formatter, so its result changes with the formatter's:

```csharp
class C
{ // note

    #region R

    int _x;

    #endregion // R

    int _y; }
```

Before:

```csharp
class C
{ // note

    #region R

    int _x;

    #endregion // R

    int _y;
}
```

After:

```csharp
class C
{ // note
    #region R

    int _x;

    #endregion // R

    int _y;
}
```

### RH7303 and RH7310 · a removed region below a brace whose comment spans lines

```csharp
class C
{
    void M(int a)
    { /* a
         b */

        #region R

        a++;

        #endregion // R
    }
}
```

Before, the RH7303 fix leaves the blank line below the comment:

```csharp
class C
{
    void M(int a)
    { /* a
         b */

        a++;
    }
}
```

After:

```csharp
class C
{
    void M(int a)
    { /* a
         b */
        a++;
    }
}
```

Behind a comment that does not span lines, the fixes already removed it. SHARED-FIX-007 already demanded the removal at the start of a body.

### Unchanged · a comment on a line of its own

RH5022 and RH5031 report nothing in this code before and after, and the formatter leaves it unchanged:

```csharp
class C
{ // note
    // own line

    #region R

    int _x;

    #endregion // R

    void M(int a)
    { // note
        // own line

        a++;
    }

    void N(int a)
    {
        // own line

        a++;
    }
}
```

## Decisions

### The blank line below a brace with a comment is reported, for every kind of comment

The maintainer decided this: the blank line below `{ // note` and below `{ /* a⏎b */` is reported and deleted by the fix, whatever kind of comment stands behind the brace.

### A region directive is no exception

The maintainer decided this: the blank line between `{ // note` and a `#region` or `#endregion` is reported as well, the RH5022 fix and the formatter both delete it, and RH5031 no longer asks for it, so `{ // note` behaves exactly like `{`. That reason also decides a delimited documentation comment that stays behind the brace: FMT-BLANK-010 no longer keeps a blank line between it and a region directive directly below the brace.

### A blank line below a comment on a line of its own stays

The maintainer decided this: such a blank line is not reported and stays, with or without a comment behind the brace.

### The comment behind the brace gets a rule of its own

The maintainer decided that this change handles only the blank lines. That a comment should not stand behind an opening brace is a matter for a new rule, in a change of its own.

### The line break that ends the brace's line is read from the text

A line break inside a delimited comment ends no line of code, so the line below a comment that spans lines is the line below the brace. A `///` comment ends with its line, so a second `///` line below the brace is a comment on a line of its own, although the parser may read both as one documentation comment. Read from the syntax tree, the answer would depend on the documentation mode the code is parsed with.

### One decision, stated and made once

RH5022, SHARED-BLANK-005 (RH5031 and the formatter), and SHARED-FIX-007 (the RH7303 and RH7310 fixes) ask the same question. SHARED-BLANK-010 states the answer and the others refer to it. Until now the fixes looked past a comment on one line but not past one that spans lines, and would have left a line that RH5022 now reports.

### RH8302 stays silent in front of a region directive

RH8302-002 is unchanged: behind a documentation comment, a blank line in front of a region directive is not reported by RH8302, also below a brace. RH5022 reports it there.

## Alternatives considered

- **Leave the line unreported and state the exclusion in RH5022-001** — rejected: the analyzer would stay silent on a blank line of the rule's own construct that the formatter removes.
- **Keep the blank line in front of a region directive as an exception of RH5022** — rejected: `{ // note` would behave differently from `{`, for the sake of a blank line that separates nothing.
- **Report the blank line below a comment on a line of its own as well** — rejected: the author's comment stands between the brace and the blank line, so the line is not directly below the brace.
- **Report only a `//` comment behind the brace** — rejected: the reason holds for every comment, and the formatter treats them alike.
