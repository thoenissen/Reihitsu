# End tags behind the content move, and inline elements keep their line breaks

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-DOC-016, FMT-DOC-017 (both added), FMT-DOC-009, FMT-DOC-010, FMT-DOC-011, FMT-PIPE-032, RH8307-001, RH8307-002, RH8307-004 (all changed), FMT-DOC-003, FMT-DOC-004, FMT-DOC-012, FMT-DOC-013, FMT-PIPE-037 (all clarified: they name the new requirements next to the existing ones) |

## What

Two decisions about the XML elements of a `///` documentation comment change:

- **An end tag behind the last content line starts its own line** (FMT-DOC-016). It holds for every laid-out element, nested ones included, whatever its length. An element with one content line below its start tag gets its end tag moved as well; it is not joined onto one line.
- **Inline elements keep their line breaks** (FMT-DOC-017). `a`, `b`, `c`, `em`, `i`, `paramref`, `see`, `strong`, `tt`, `typeparamref`, and `u` stay as written, wherever they stand. The list is complete; every other element is laid out, `seealso` and an unknown one included.

RH8307 no longer reports an inline element at the top level of a comment, because the formatter keeps it (SHARED-DIAG-010). It does not report the moved end tag: that shape has never been its subject.

## Why

The formatter moved content off the line of the start tag, but left an end tag behind the last content line, unless the element was a summary on two lines. One half-wrapped shape was corrected and its mirror image was not. An inline element marks words of a sentence; laying it out like a block put its start tag at the end of a line of prose and its end tag on a line of its own, which tore the sentence apart.

## Visible output changes

*Before* is the output on `main`, *After* the output of this change.

### 1. The end tag behind the last content line

`A` shows several content lines and one content line. `B` shows what goes with the move: a nested element, whose neighbouring text stays beside its tags; an empty first line, which every rebuilt element loses (FMT-DOC-011); and two end tags behind each other.

```csharp
class C
{
    /// <summary>
    /// First line.
    /// Second line.</summary>
    /// <remarks>
    /// Only line.</remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    ///
    /// See <note>
    /// first line.
    /// Second line.</note> and more.
    /// <code>
    /// if (x)
    ///     M();</code></remarks>
    int B;
}
```

Before: the input unchanged.

After:

```csharp
class C
{
    /// <summary>
    /// First line.
    /// Second line.
    /// </summary>
    /// <remarks>
    /// Only line.
    /// </remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// See <note>
    /// first line.
    /// Second line.
    /// </note> and more.
    /// <code>
    /// if (x)
    ///     M();
    /// </code>
    /// </remarks>
    int B;
}
```

An element whose one content line stands beside its start tag is still joined: `/// <remarks>Only line.` with `/// </remarks>` below it becomes `/// <remarks>Only line.</remarks>`.

### 2. Inline elements that span lines

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>Text <b>bold
    /// still bold</b> and <see cref="C">the
    /// type</see>.
    /// <c>a
    /// </c>
    /// </remarks>
    /// <i>Top
    /// level</i>
    int A;
}
```

Before:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <b>
    /// bold
    /// still bold
    /// </b> and <see cref="C">
    /// the
    /// type
    /// </see>.
    /// <c>a</c>
    /// </remarks>
    /// <i>
    /// Top
    /// level
    /// </i>
    int A;
}
```

After:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <b>bold
    /// still bold</b> and <see cref="C">the
    /// type</see>.
    /// <c>a
    /// </c>
    /// </remarks>
    /// <i>Top
    /// level</i>
    int A;
}
```

### 3. RH8307 · Content after opening XML tag must be on same line as closing tag

An inline element at the top level of a comment is no longer reported; every other element there still is.

Before:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// {|RH8307:<b>Bold
    /// text</b>|}
    /// {|RH8307:<note>First line.
    /// Second line.</note>|}
    int A;
}
```

After:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <b>Bold
    /// text</b>
    /// {|RH8307:<note>First line.
    /// Second line.</note>|}
    int A;
}
```

### 4. The fixes of RH8305 and RH8307

Both fixes lay out the reported element as the formatter does, the elements nested in it included (FMT-PIPE-032). The RH8307 fix on the `<remarks>` element:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>Text <b>bold
    /// still bold</b>
    /// <para>
    /// First line.
    /// Second line.</para>
    /// </remarks>
    int A;
}
```

Before:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <b>
    /// bold
    /// still bold
    /// </b>
    /// <para>
    /// First line.
    /// Second line.</para>
    /// </remarks>
    int A;
}
```

After:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <b>bold
    /// still bold</b>
    /// <para>
    /// First line.
    /// Second line.
    /// </para>
    /// </remarks>
    int A;
}
```

The RH8305 fix on a summary with a wrapped inline element:

```csharp
class C
{
    /// <summary>Text <b>bold
    /// still bold</b></summary>
    int A;
}
```

Before:

```csharp
class C
{
    /// <summary>
    /// Text <b>
    /// bold
    /// still bold
    /// </b>
    /// </summary>
    int A;
}
```

After:

```csharp
class C
{
    /// <summary>
    /// Text <b>bold
    /// still bold</b>
    /// </summary>
    int A;
}
```

### 5. Code fixes that format code

A code fix that formats a node writes a `///` comment inside that node as the formatter does (SHARED-FIX-007), so it follows items 1 and 2. A comment in front of the node stays as written (FMT-PIPE-010). The RH5205 fix, which lays out a statement lambda, is an example; every other fix whose formatted node holds such a comment changes the same way.

```csharp
using System;

class C
{
    void M()
    {
        Action a = () =>
        {
            /// <remarks>
            /// First line.
            /// Second line.</remarks>
            void L()
            {
            }

            /// <remarks>
            /// Text <b>bold
            /// still bold</b>
            /// </remarks>
            void N()
            {
            }

            L();
            N();
        };
    }
}
```

Before:

```csharp
using System;

class C
{
    void M()
    {
        Action a = () =>
                   {
                       /// <remarks>
                       /// First line.
                       /// Second line.</remarks>
                       void L()
                       {
                       }

                       /// <remarks>
                       /// Text <b>
                       /// bold
                       /// still bold
                       /// </b>
                       /// </remarks>
                       void N()
                       {
                       }

                       L();
                       N();
                   };
    }
}
```

After:

```csharp
using System;

class C
{
    void M()
    {
        Action a = () =>
                   {
                       /// <remarks>
                       /// First line.
                       /// Second line.
                       /// </remarks>
                       void L()
                       {
                       }

                       /// <remarks>
                       /// Text <b>bold
                       /// still bold</b>
                       /// </remarks>
                       void N()
                       {
                       }

                       L();
                       N();
                   };
    }
}
```

## Decisions

### The end tag moves whatever the element's length

The maintainer chose that an end tag behind the last of several content lines gets a line of its own in every laid-out element, nested ones included. The start tag already had a line of its own in this shape, and a two-line summary already got its end tag moved.

### One content line below the start tag is not joined

The maintainer chose that, in an element other than `<summary>`, the end tag moves down to its own line. The author already put the content on a line of its own, so only the end tag is out of place.

### Inline elements are a complete list of names

The maintainer chose that the eleven named elements stay as written and that every other element keeps its layout. It changes only elements that belong to a sentence.

The name is compared case-insensitively, as FMT-DOC-008 compares `summary`. A name with a prefix, such as `x:b`, is another name (SHARED-DOC-017, RH8205-004) and therefore not in the list, so it keeps the layout it has. The position in the line does not count, since the same word can start or end a line after any edit of the sentence.

### RH8307 follows the formatter for inline elements

The maintainer accepted that RH8307 no longer reports an inline element at the top level. The fix would change nothing there, so the diagnostic would stay for good (SHARED-DIAG-010). The rule page does not change: it describes the elements that structure a comment, and an inline element outside every other element is a corner case.

### RH8307 is not widened to the end tag

The formatter may do more than the rules. RH8307 judges content that starts beside the start tag; an end tag behind content that starts on its own line is another shape.

## Alternatives considered

- **Leave an end tag behind several content lines as written** — rejected: the element stays half-wrapped, while the mirrored shape is corrected.
- **Join an element whose one content line stands below the start tag** — rejected: it undoes the block form the author chose.
- **Lay out only a list of block elements and keep every other element as written** — rejected: an unknown element such as `<note>` would lose the layout it has today, and RH8307 would stop reporting it.
- **Judge an element by its position in the line** — rejected: the layout of the same element would then depend on where the prose happens to wrap.
