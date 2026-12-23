# An opening brace with a comment behind it behaves like one without

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5022-001, RH5022-003, RH5022-004, RH5031-001, RH5031-003, RH8302-002, SHARED-BLANK-005, SHARED-BLANK-010 (new), SHARED-BLANK-011 (new), SHARED-DIAG-010, SHARED-FIX-007, FMT-BLANK-007, FMT-BLANK-010, FMT-BLANK-018 |

## What

A comment behind an opening brace, of any kind, belongs to the brace's line. For the blank line below it, `{ // note` behaves exactly like `{`:

- RH5022 reports the blank line directly below the brace also when a comment stands behind the brace, and its code fix deletes the run of blank lines. Until now it reported the line only when nothing but whitespace followed the brace. What follows the blank line does not matter; a `#region` or `#endregion` directive is no exception.
- RH5031 no longer asks for a blank line above a region directive that stands directly below such a brace.
- The formatter no longer inserts that blank line and removes one that stands there. In front of anything but a region directive it already removed it, with one exception: where the last comment on the brace's line is an ordinary one that follows a documentation comment, as in `{ /** a */ // b`, it kept the line. It now removes it there too, whatever follows the line.
- Every code fix that removes a region directive line takes the blank line it leaves below such a brace with it, also when the comment spans lines.

Which line lies directly below an opening brace is stated once, in SHARED-BLANK-010.

One rare class is reported but not rewritten: where the comments above the blank line would make a directive below it a compiler error without that line, and a directive or a comment follows it, the RH5022 fix is withheld, and the formatter and the fixes that remove region directives leave the blank line. SHARED-BLANK-011 states the class. The formatter now also leaves such a line where no brace stands in front of the comments; until now it removed it there. It still removes the line where the comment that follows is glued to a token directly before which it removes blank lines, such as a closing brace (FMT-BLANK-018).

A comment on a line of its own below the brace is not part of the brace's line. The blank line below it is not reported and stays, and RH5031 still asks for one between it and a region directive. What happens to the comment behind the brace itself does not change: RH5104 reports an ordinary comment there, and RH5022 leaves it in place.

## Why

The blank line sits directly below the brace and separates nothing, whether or not a comment stands behind the brace. In front of anything but a region directive, the formatter removed it behind almost every comment (FMT-BLANK-007), so analyzer and formatter disagreed, and the mirrored rules already look past such a comment: RH5024 reports the blank line above `} // note`, and RH5025 the one above `{ // note`.

In front of a region directive, SHARED-BLANK-005 counted the brace's line with a comment as content and required the blank line. The brace is the section boundary there with or without the comment, so the requirement treats both alike.

Where the last comment on the brace's line is an ordinary one that follows a documentation comment, the formatter kept the blank line, although FMT-BLANK-007 already demanded its removal. With RH5022 reporting the line, the formatter's own output would carry a diagnostic.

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

### The formatter · an ordinary comment behind a documentation comment on the brace's line

```csharp
class C
{ /** a */ // b

    int _x;

    void M(int a)
    { /** a */ /* b */

        a++;
    }
}
```

Before: the formatter leaves the code unchanged. After:

```csharp
class C
{ /** a */ // b
    int _x;

    void M(int a)
    { /** a */ /* b */
        a++;
    }
}
```

The same holds whatever stands below the blank line, for every kind of brace, and when another comment stands in front of the two or one of them spans lines. RH5022 reports the blank line in the input, as below every comment behind a brace. On the command line, `--check` therefore reports a file that holds the first form.

A code fix that lays out such a brace through the formatter changes its result in the same way; this was checked for RH3202, RH3208, RH5111, RH5201, RH5205, RH5206, RH5301, RH5302, RH5404, and RH7101. For example, the RH5301 fix on this initializer:

```csharp
class C
{
    int X { get; set; }

    int Y { get; set; }

    void M()
    {
        var c = new C
           { /** a */ // b

              X = 1,
              Y = 2
           };
    }
}
```

Before:

```csharp
class C
{
    int X { get; set; }

    int Y { get; set; }

    void M()
    {
        var c = new C
                { /** a */ // b

                    X = 1,
                    Y = 2
                };
    }
}
```

After:

```csharp
class C
{
    int X { get; set; }

    int Y { get; set; }

    void M()
    {
        var c = new C
                { /** a */ // b
                    X = 1,
                    Y = 2
                };
    }
}
```

### RH5404 · the formatted type holds such a brace above a region directive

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

### RH5022 and the formatter · a blank line that a directive needs

```csharp
class C
{
    void M(int a)
    { /** a */ /* b */ /// c

#if NEVER
        a--;
#endif
    }

    void N(int a)
    {
        a++;

        /* b */ /// c

#if NEVER
        a--;
#endif
    }
}
```

Before: RH5022 reports nothing, and the formatter removes the blank line in front of both `#if` directives, so its output does not compile (CS1040):

```csharp
class C
{
    void M(int a)
    { /** a */ /* b */ /// c
#if NEVER
        a--;
#endif
    }

    void N(int a)
    {
        a++;

        /* b */ /// c
#if NEVER
        a--;
#endif
    }
}
```

After: the formatter leaves the code unchanged, and RH5022 reports the line in `M` without a code fix:

```csharp
class C
{
    void M(int a)
    { /** a */ /* b */ /// c
{|RH5022:
|}#if NEVER
        a--;
#endif
    }

    void N(int a)
    {
        a++;

        /* b */ /// c

#if NEVER
        a--;
#endif
    }
}
```

The same holds when a comment follows the blank line, except that the formatter, as before, removes the line above a comment glued to a token directly before which it removes blank lines, as in `/* d */ }`; RH5022 reports that line below a brace without a code fix. Directly in front of code or a closing brace, the formatter still removes the line, and the RH5022 fix is offered. The RH7303 and RH7310 fixes also leave the line when they remove a region below such a brace and a directive or a comment follows the region; until now their result did not compile when a directive followed the region and the comments stood on one line.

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

### The formatter follows for every comment behind the brace

The first decision covers every kind of comment behind the brace, also several on its line, and FMT-BLANK-007 already demanded the removal of every blank line directly after an opening brace. Both give one output for `{ /** a */ // b`: the formatter removes the blank line below it.

### The comment behind the brace is not part of this change

The maintainer decided that this change handles only the blank lines. That a comment should not stand behind an opening brace needs no new rule for ordinary comments: RH5104 already reports a `//` or `/* */` comment there, as it does behind any other code, and its code fix moves the comment of `{ // note` above the brace. RH5104 does not report a documentation comment behind a brace (RH5104-001), and this change leaves that as it is.

### A blank line that a directive needs is reported but not removed

The first decision names every kind of comment, so RH5022 reports the line also where removing it is unsafe (SHARED-BLANK-011); SHARED-DIAG-010 names the exception. The shape is rare, so the rewrites skip it by one check of the comments and directives around the line, instead of working out whether a directive would really break. Directly in front of code or a closing brace, no directive can break, so the line goes there as the first decision says. The formatter also still removes the line above a comment glued to a closing brace or another token directly before which it removes blank lines: it does so only when the gap holds no directive or disabled text (FMT-BLANK-018), so nothing can break. The fixes use the one check and leave the line there.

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
- **Report only a `//` comment behind the brace** — rejected: the reason holds for every comment, and FMT-BLANK-007 makes no difference between them.
