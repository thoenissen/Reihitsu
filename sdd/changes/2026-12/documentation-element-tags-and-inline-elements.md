# End tags behind the content and elements directly behind another one move, and inline elements and code samples keep their line breaks

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-DOC-016, FMT-DOC-017, FMT-DOC-018, FMT-DOC-019, FMT-DOC-020 (all added), FMT-DOC-008, FMT-DOC-009, FMT-DOC-010, FMT-DOC-011, FMT-PIPE-032, RH8305-004, RH8307-001, RH8307-002, RH8307-004 (all changed), FMT-DOC-003, FMT-DOC-004, FMT-DOC-012, FMT-DOC-013, FMT-PIPE-037 (all clarified: they name the new requirements next to the existing ones), RH8304-001, SHARED-DIAG-010 (both clarified: RH8304 reports what it reported) |

## What

These decisions about the XML elements of a `///` documentation comment change:

- **An end tag behind the last content line starts its own line** (FMT-DOC-016). It holds for every laid-out element, nested ones included, whatever its length. An element with one content line below its start tag gets its end tag moved as well; it is not joined onto one line.
- **Inline elements keep their line breaks** (FMT-DOC-017). `a`, `b`, `c`, `em`, `i`, `paramref`, `see`, `strong`, `tt`, `typeparamref`, and `u` stay as written, wherever they stand. The list is complete; every other element outside `<code>` is laid out, `seealso` and an unknown one included.
- **Elements inside `<code>` stay as written** (FMT-DOC-018), at any depth. Only the tags of `<code>` itself are laid out.
- **Moved lines take the indentation of the start tag's line** (FMT-DOC-019). An end tag and a first content line that the formatter puts on lines of their own are indented as the line on which the start tag begins, as that line is laid out. Excluded is an element on the line on which a start tag that spans lines ends, as written or after the formatter joined the content and the end tag of that start tag's element onto that line, when the element of that start tag has to be rebuilt, after such a join a second time, because laying out an element nested in it put its content on several lines. The fixes of RH8305 and RH8307 take the line of the reported element as it is written (FMT-PIPE-032).
- **An element directly behind another one starts its own line when one of the two spans lines** (FMT-DOC-020). It holds at the top level and nested, also for elements that consist of one tag, such as `<br/>`. The elements are judged as they are laid out, and two that are then each on one line stay together. The moved element is indented as the line on which the element in front begins. An element behind text or behind an inline element, an inline element itself, and everything inside `<code>` are left alone.
- **A start tag that spans lines counts with the line on which it ends** (FMT-DOC-008, FMT-DOC-009). Content beside its end is laid out as for a start tag on one line.

RH8307 no longer reports an inline element at the top level of a comment, because the formatter keeps it (SHARED-DIAG-010). It does not report the moved end tag or content beside the end of a start tag that spans lines: neither shape has ever been its subject.

## Why

The formatter moved content off the line of the start tag, but left an end tag behind the last content line, unless the element was a summary on two lines. One half-wrapped shape was corrected and its mirror image was not. An inline element marks words of a sentence; laying it out like a block put its start tag at the end of a line of prose and its end tag on a line of its own, which tore the sentence apart. An element inside `<code>` is part of a sample, and a line break added there changes the sample.

The lines a rebuild adds started directly behind `/// `, so a list item that was indented lost its indentation in some lines and kept it in others. Content beside the end of a start tag that wraps before an attribute was not laid out, although the wrap says nothing about the content.

An element that starts behind the end tag of another one was left there, also when that end tag moved to a line of its own: two list items that span lines then met in a line such as `</item><item>`, with the tags of the second one under nothing.

## Visible output changes

*Before* is the output on `main`, *After* the output of this change.

### 1. The end tag behind the last content line

`A` shows several content lines and one content line. `B` shows what goes with the move: a nested element, whose neighbouring text stays beside its tags; an empty first line, which the element loses (item 6); and two end tags behind each other.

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

### 3. The indentation of moved lines

The `<item>` elements show an end tag behind the content, content beside the start tag, and the latter with an end tag that has a line of its own. Text in front of the start tag, as in front of `<note>`, does not count as indentation.

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    ///     <item>
    ///         First line.
    ///         Second line.</item>
    ///     <item>First line.
    ///     Second line.</item>
    ///     <item>First line.
    ///     Second line.
    ///     </item>
    /// </list>
    ///   See <note>First line.
    ///   Second line.</note>
    /// </remarks>
    int A;

    ///   <summary>Gets the value.</summary>
    int B;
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
    /// <list type="bullet">
    ///     <item>
    ///         First line.
    ///         Second line.</item>
    ///     <item>
    /// First line.
    ///     Second line.
    /// </item>
    ///     <item>
    /// First line.
    ///     Second line.
    /// </item>
    /// </list>
    ///   See <note>
    /// First line.
    ///   Second line.
    /// </note>
    /// </remarks>
    int A;

    ///   <summary>
    /// Gets the value.
    /// </summary>
    int B;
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
    /// <list type="bullet">
    ///     <item>
    ///         First line.
    ///         Second line.
    ///     </item>
    ///     <item>
    ///     First line.
    ///     Second line.
    ///     </item>
    ///     <item>
    ///     First line.
    ///     Second line.
    ///     </item>
    /// </list>
    ///   See <note>
    ///   First line.
    ///   Second line.
    ///   </note>
    /// </remarks>
    int A;

    ///   <summary>
    ///   Gets the value.
    ///   </summary>
    int B;
}
```

Where the start tag stands on a line that an end tag moves to, the indentation that line then has counts:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    ///   <note>
    ///       First line.
    ///       Second line.</note> and <note>First line.
    ///       Second line.</note>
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
    ///   <note>
    ///       First line.
    ///       Second line.</note> and <note>
    /// First line.
    ///       Second line.
    /// </note>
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
    ///   <note>
    ///       First line.
    ///       Second line.
    ///   </note> and <note>
    ///   First line.
    ///       Second line.
    ///   </note>
    /// </remarks>
    int A;
}
```

### 4. Start tags that span lines

```csharp
class C
{
    /// <summary
    /// xml:lang="en"
    /// >Runs.</summary>
    /// <param
    /// name="a">First line.
    /// Second line.</param>
    /// <param
    /// name="b">First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="c">Only line.
    /// </param>
    void M(int a, int b, int c)
    {
    }
}
```

Before: the input unchanged.

After:

```csharp
class C
{
    /// <summary
    /// xml:lang="en"
    /// >
    /// Runs.
    /// </summary>
    /// <param
    /// name="a">
    /// First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="b">
    /// First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="c">Only line.</param>
    void M(int a, int b, int c)
    {
    }
}
```

An element whose content and end tag both stand beside the end of the start tag, such as `/// name="d">Only line.</param>`, stays as written, unless it is a summary. A summary without content gets three lines as well, as it does behind a start tag on one line.

### 5. Elements inside `<code>`

The `<code>` element's own end tag moves; everything inside stays.

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <example>
    /// <code>
    /// <Text>
    /// Hello
    /// world</Text>
    /// <Text>Hello
    /// world</Text>
    /// <Text>Hello
    /// </Text>
    /// <summary>Sample</summary></code>
    /// </example>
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
    /// <example>
    /// <code>
    /// <Text>
    /// Hello
    /// world</Text>
    /// <Text>
    /// Hello
    /// world
    /// </Text>
    /// <Text>Hello</Text>
    /// <summary>
    /// Sample
    /// </summary></code>
    /// </example>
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
    /// <example>
    /// <code>
    /// <Text>
    /// Hello
    /// world</Text>
    /// <Text>Hello
    /// world</Text>
    /// <Text>Hello
    /// </Text>
    /// <summary>Sample</summary>
    /// </code>
    /// </example>
    int A;
}
```

### 6. An empty first line

`A` loses it, because its end tag moves; `B`, whose end tag already has a line of its own, keeps it.

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    ///
    /// First line.
    /// Second line.</remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    ///
    /// First line.
    /// Second line.
    /// </remarks>
    int B;
}
```

Before: the input unchanged.

After:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// First line.
    /// Second line.
    /// </remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    ///
    /// First line.
    /// Second line.
    /// </remarks>
    int B;
}
```

The same holds for a `<code>` element: `A` loses the empty first line of its sample, and `B`, whose tags already have lines of their own, keeps the empty lines at both edges.

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    ///
    /// if (x)
    ///     M();</code>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    ///
    /// if (x)
    ///     M();
    ///
    /// </code>
    int B;
}
```

Before: the input unchanged.

After:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    /// if (x)
    ///     M();
    /// </code>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    ///
    /// if (x)
    ///     M();
    ///
    /// </code>
    int B;
}
```

An empty last line of a sample that starts beside `<code>` is dropped on `main` already, and still is.

### 7. RH8307 · Content after opening XML tag must be on same line as closing tag

An inline element at the top level of a comment is no longer reported; every other element there still is. The shapes of item 4 are still not reported.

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

### 8. The fixes of RH8305 and RH8307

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

The RH8307 fix on an indented `<remarks>` element with a sample:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    ///   <remarks>Text
    ///   <para>First line.
    ///   Second line.</para>
    ///   <code>
    ///   <Text>Hello
    ///   world</Text></code>
    ///   </remarks>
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
    ///   <remarks>
    /// Text
    ///   <para>
    /// First line.
    ///   Second line.
    /// </para>
    ///   <code>
    ///   <Text>
    /// Hello
    ///   world
    /// </Text></code>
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
    ///   <remarks>
    ///   Text
    ///   <para>
    ///   First line.
    ///   Second line.
    ///   </para>
    ///   <code>
    ///   <Text>Hello
    ///   world</Text>
    ///   </code>
    ///   </remarks>
    int A;
}
```

The RH8305 fix on an indented summary:

```csharp
class C
{
    ///   <summary>Gets the value.</summary>
    int A;
}
```

Before:

```csharp
class C
{
    ///   <summary>
    /// Gets the value.
    /// </summary>
    int A;
}
```

After:

```csharp
class C
{
    ///   <summary>
    ///   Gets the value.
    ///   </summary>
    int A;
}
```

The fixes on an element that starts behind an end tag in another indentation than that element's start tag: the added lines are indented as the line on which the reported element starts, which the fix leaves as written. RH8307 on `<example>` in `A`, RH8305 on `<summary>` in `B`:

```csharp
class C
{
    ///   <remarks>
    ///       First line.
    ///       Second line.</remarks><example>Third line.
    ///   Fourth line.</example>
    int A;

    ///   <remarks>
    ///       First line.
    ///       Second line.</remarks><summary>Gets the value.</summary>
    int B;
}
```

Before:

```csharp
class C
{
    ///   <remarks>
    ///       First line.
    ///       Second line.</remarks><example>
    /// Third line.
    ///   Fourth line.
    /// </example>
    int A;

    ///   <remarks>
    ///       First line.
    ///       Second line.</remarks><summary>
    /// Gets the value.
    /// </summary>
    int B;
}
```

After:

```csharp
class C
{
    ///   <remarks>
    ///       First line.
    ///       Second line.</remarks><example>
    ///       Third line.
    ///   Fourth line.
    ///       </example>
    int A;

    ///   <remarks>
    ///       First line.
    ///       Second line.</remarks><summary>
    ///       Gets the value.
    ///       </summary>
    int B;
}
```

### 9. Code fixes that format code

A code fix that formats a node writes a `///` comment inside that node as the formatter does (SHARED-FIX-007), so it follows items 1 to 6, 10, and 11. A comment in front of the node stays as written (FMT-PIPE-010). The RH5205 fix, which lays out a statement lambda, is an example; every other fix whose formatted node holds such a comment changes the same way.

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

### 10. An element directly behind another one

In a list, the second item starts behind the end tag of the first. `<term>` and `<description>` are on one line each and stay together.

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <list type="bullet">
    ///   <item>
    ///     First.
    ///     Second.</item><item>Third.
    ///     Fourth.</item>
    ///   <item><term>Name</term><description>Text.</description></item>
    /// </list>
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
    /// <list type="bullet">
    ///   <item>
    ///     First.
    ///     Second.</item><item>
    /// Third.
    ///     Fourth.
    /// </item>
    ///   <item><term>Name</term><description>Text.</description></item>
    /// </list>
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
    /// <list type="bullet">
    ///   <item>
    ///     First.
    ///     Second.
    ///   </item>
    ///   <item>
    ///   Third.
    ///     Fourth.
    ///   </item>
    ///   <item><term>Name</term><description>Text.</description></item>
    /// </list>
    int A;
}
```

At the top level, `<param name="a">` starts behind a summary that spans lines, `<returns>` behind a parameter that does, and `<remarks>` behind a summary that spans lines once it is laid out. `<remarks>` and `<example>` are on one line each and stay together.

```csharp
class C
{
    /// <summary>
    /// Runs.
    /// </summary><param name="a">The value.</param>
    /// <param name="b">First line.
    /// Second line.</param> <returns>The result.</returns>
    int M(int a, int b)
    {
        return a + b;
    }

    /// <summary>Total</summary><remarks>Remarks</remarks><example>Example</example>
    int A;
}
```

Before:

```csharp
class C
{
    /// <summary>
    /// Runs.
    /// </summary><param name="a">The value.</param>
    /// <param name="b">
    /// First line.
    /// Second line.
    /// </param> <returns>The result.</returns>
    int M(int a, int b)
    {
        return a + b;
    }

    /// <summary>
    /// Total
    /// </summary><remarks>Remarks</remarks><example>Example</example>
    int A;
}
```

After:

```csharp
class C
{
    /// <summary>
    /// Runs.
    /// </summary>
    /// <param name="a">The value.</param>
    /// <param name="b">
    /// First line.
    /// Second line.
    /// </param>
    /// <returns>The result.</returns>
    int M(int a, int b)
    {
        return a + b;
    }

    /// <summary>
    /// Total
    /// </summary>
    /// <remarks>Remarks</remarks><example>Example</example>
    int A;
}
```

Only the element behind spans lines, and several elements on one line, of which `<note>` has a start tag that spans lines:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <list type="table">
    ///   <item><term>Name</term><description>First line.
    ///   Second line.</description></item>
    /// </list>
    /// <remarks>
    /// <para>One</para><para>Two</para><note
    /// type="tip">Three</note><para>Four</para><para>Five</para>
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
    /// <list type="table">
    ///   <item>
    /// <term>Name</term><description>
    /// First line.
    ///   Second line.
    /// </description>
    /// </item>
    /// </list>
    /// <remarks>
    /// <para>One</para><para>Two</para><note
    /// type="tip">Three</note><para>Four</para><para>Five</para>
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
    /// <list type="table">
    ///   <item>
    ///   <term>Name</term>
    ///   <description>
    ///   First line.
    ///   Second line.
    ///   </description>
    ///   </item>
    /// </list>
    /// <remarks>
    /// <para>One</para><para>Two</para>
    /// <note
    /// type="tip">Three</note>
    /// <para>Four</para><para>Five</para>
    /// </remarks>
    int A;
}
```

An element that was written on two lines and is joined onto one counts as an element on one line, in front and behind. `<term>` in block form keeps its three lines, so the element behind it moves:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <term>Name
    /// </term><description>Text.</description>
    /// <term>Name</term><description>Text.
    /// </description>
    /// <term>
    /// Name
    /// </term><description>Text.</description>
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
    /// <term>Name</term><description>Text.</description>
    /// <term>Name</term><description>Text.</description>
    /// <term>
    /// Name
    /// </term><description>Text.</description>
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
    /// <term>Name</term><description>Text.</description>
    /// <term>Name</term><description>Text.</description>
    /// <term>
    /// Name
    /// </term>
    /// <description>Text.</description>
    /// </remarks>
    int A;
}
```

Elements that consist of one tag count like every other element. On the last line, each element is on one line, so all stay:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <para>
    /// First line.
    /// Second line.
    /// </para><br/>
    /// <hr/><para>
    /// First line.
    /// Second line.
    /// </para>
    /// <include file="a.xml"
    /// path="b"/><para>Text.</para>
    /// <hr/><para>Text.</para><br/>
    /// </remarks>
    int A;
}
```

Before: the input unchanged.

After:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <para>
    /// First line.
    /// Second line.
    /// </para>
    /// <br/>
    /// <hr/>
    /// <para>
    /// First line.
    /// Second line.
    /// </para>
    /// <include file="a.xml"
    /// path="b"/>
    /// <para>Text.</para>
    /// <hr/><para>Text.</para><br/>
    /// </remarks>
    int A;
}
```

An inline element in front counts as text, with an end tag or without one, so the element behind it stays on its line:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <b>Note</b><para>First line.
    /// Second line.</para>
    /// <b>Bold
    /// text</b><para>Third line.</para>
    /// <see cref="C"/><para>First line.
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
    /// <b>Note</b><para>
    /// First line.
    /// Second line.
    /// </para>
    /// <b>
    /// Bold
    /// text
    /// </b><para>Third line.</para>
    /// <see cref="C"/><para>
    /// First line.
    /// Second line.
    /// </para>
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
    /// <b>Note</b><para>
    /// First line.
    /// Second line.
    /// </para>
    /// <b>Bold
    /// text</b><para>Third line.</para>
    /// <see cref="C"/><para>
    /// First line.
    /// Second line.
    /// </para>
    /// </remarks>
    int A;
}
```

Two elements nested in an inline element are separated; the tags of the inline element stay where they are (item 2):

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <i><para>First line.
    /// Second line.</para><para>Third line.</para></i>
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
    /// <i>
    /// <para>
    /// First line.
    /// Second line.
    /// </para><para>Third line.</para>
    /// </i>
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
    /// <i><para>
    /// First line.
    /// Second line.
    /// </para>
    /// <para>Third line.</para></i>
    /// </remarks>
    int A;
}
```

The moved element is indented as the line on which the element in front begins, also where that element ends on a line with another indentation:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <list type="bullet">
    ///   <item>
    ///     First line.
    ///     </item><item>
    ///     Second line.
    ///   </item>
    /// </list>
    /// <remarks>
    ///   <note
    ///       type="tip">Text.</note><para>Text.</para>
    /// </remarks>
    int A;
}
```

Before: the input unchanged.

After:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <list type="bullet">
    ///   <item>
    ///     First line.
    ///     </item>
    ///   <item>
    ///     Second line.
    ///   </item>
    /// </list>
    /// <remarks>
    ///   <note
    ///       type="tip">Text.</note>
    ///   <para>Text.</para>
    /// </remarks>
    int A;
}
```

The other side — an element behind text, behind an XML comment, or inside `<code>`, and an inline element behind another one:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <para>
    /// First line.
    /// Second line.
    /// </para> and <para>Third line.</para>
    /// <para>
    /// First line.
    /// Second line.
    /// </para><!-- c --><para>Third line.</para>
    /// <para>
    /// First line.
    /// Second line.
    /// </para><c>x</c>
    /// <code>
    /// <Text>
    /// Hello
    /// </Text><Text>World</Text>
    /// </code>
    /// </remarks>
    int A;
}
```

Before and after: the input unchanged.

The fixes of RH8305 and RH8307 separate the elements nested in the reported one the same way, and leave the reported element and the one behind it where they stand. The RH8307 fix on the `<remarks>` element:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks><para>First line.
    /// Second line.</para><para>Third line.</para>
    /// </remarks><example>Example</example>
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
    /// <para>
    /// First line.
    /// Second line.
    /// </para><para>Third line.</para>
    /// </remarks><example>Example</example>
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
    /// <para>
    /// First line.
    /// Second line.
    /// </para>
    /// <para>Third line.</para>
    /// </remarks><example>Example</example>
    int A;
}
```

RH8304 reports what it reported, and its fix is unchanged. Where one of two top-level elements spans lines, the formatter now separates them as well; the pairs it still keeps on one line — two elements that are each on one line, and an inline element, such as `<c>`, with the element in front of it or behind it — RH8304 keeps reporting.

### 11. Content that starts with `///` right behind a start tag

`///` right behind a start tag is text of the element. When the element was laid out, it was dropped; now it is kept, as FMT-DOC-011, which does not change, demands.

```csharp
class C
{
    /// <summary>/// Gets the value.</summary>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>/// First line.
    /// Second line.
    /// </remarks>
    /// <example>/// Only line.
    /// </example>
    int B;
}
```

Before:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// First line.
    /// Second line.
    /// </remarks>
    /// <example>Only line.</example>
    int B;
}
```

After:

```csharp
class C
{
    /// <summary>
    /// /// Gets the value.
    /// </summary>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// /// First line.
    /// Second line.
    /// </remarks>
    /// <example>/// Only line.</example>
    int B;
}
```

The fixes of RH8305, on the summary of `A`, and of RH8307, on `<remarks>` and `<example>`, drop it before and keep it after in the same way. An element that is not laid out, such as `/// <remarks>/// Only line.</remarks>`, keeps it before and after.

## Decisions

### The end tag moves whatever the element's length

The maintainer chose that an end tag behind the last of several content lines gets a line of its own in every laid-out element, nested ones included. The start tag already had a line of its own in this shape, and a two-line summary already got its end tag moved.

### One content line below the start tag is not joined

The maintainer chose that, in an element other than `<summary>`, the end tag moves down to its own line. The author already put the content on a line of its own, so only the end tag is out of place.

### Inline elements are a complete list of names

The maintainer chose that the eleven named elements stay as written and that every other element keeps its layout. It changes only elements that belong to a sentence.

The name is compared case-insensitively, as FMT-DOC-008 compares `summary`. A name with a prefix, such as `x:b`, is another name (SHARED-DOC-017, RH8205-004) and therefore not in the list, so it keeps the layout it has. The position in the line does not count, since the same word can start or end a line after any edit of the sentence.

### Moved lines are indented as the start tag's line

The maintainer chose that a moved end tag and a moved first content line take the indentation of the line on which the start tag begins, also in the fixes of RH8305 and RH8307. The end tag then stands under its start tag, and the first line keeps its place next to the second. For the same reason, the end tag of a rebuilt element is indented this way also when it already had a line of its own.

### A start tag that spans lines changes nothing for the content

The maintainer chose that content beside the end of such a start tag is laid out as for a start tag on one line, so an element gets the same shape whether or not its start tag wraps. This includes a summary, which then gets its three lines. RH8307 stays silent on these shapes.

### Everything inside `<code>` stays as written

The maintainer chose that no element inside `<code>`, at any depth, is laid out, and that only the tags of `<code>` itself are. The name is compared like the names of the inline elements: case-insensitively, and a name with a prefix is another name.

### An element whose end tag moves loses its empty first line

The maintainer chose that the empty first line goes when the end tag moves, as it does in every other element the formatter lays out. An element whose end tag already has a line of its own is not rebuilt and keeps it.

### A `<code>` element that is laid out loses the empty lines at the edges of its sample

The maintainer chose that empty lines at the edge of a sample go when the tags of `<code>` are laid out, as in every other element. A `<code>` element whose tags already have lines of their own is not rebuilt and keeps them.

### An element directly behind another one moves when one of the two spans lines

The maintainer decided that an element that starts right behind another element's end tag, with nothing but white space between them, moves to a `///` line of its own when it or the element before it spans several lines, nested or not, and that two elements that each fit on one line stay together. Inline elements, everything inside `<code>`, and elements with text between them are not affected. RH8304 keeps reporting the top-level pairs the formatter keeps on one line, so it asks for more than the formatter there, by exception to SHARED-DIAG-010. "Nested or not" includes two elements nested in an inline element: only the tags and the text of the inline element are a matter of the sentence.

The maintainer chose that the result decides whether an element spans several lines, so elements that the formatter joins onto one line stay together. A summary on one line spans three lines after the run, so judging the text as written would move the element behind it only in the next run (FMT-PIPE-004). For the same reason of one final shape, the lines of an element whose start tag stands behind a moved end tag are indented as the line that end tag then starts: the end tag stands under its start tag there as well.

A character reference such as `&#32;` between two elements is text the author wrote, so the formatter keeps the element on its line, although RH8304 counts it as white space.

### An element that consists of one tag counts like any other

The maintainer chose that an element without an end tag, such as `<br/>`, `<hr/>`, or `<include/>`, counts in front and behind as every other element does, inline elements excepted. RH8304 already treats it that way.

### An inline element in front counts as text

The maintainer chose that an element behind an inline element stays on its line, whichever of the two spans lines. An inline element marks words of a sentence, and an element behind words stays on their line. At the top level, RH8304 keeps reporting such a pair.

### A moved element is indented as the element in front

The maintainer chose that a moved element takes the indentation of the line on which the start tag of the element in front begins, not that of the line on which that element ends. The two start tags then stand under each other.

### The fixes indent as the line of the reported element is written

The maintainer chose that the fixes of RH8305 and RH8307 indent the lines they move as the line, as written, on which the start tag of the reported element begins. The fix changes only the reported element, so its lines fit the line it stands on. The formatter, which also moves the end tag in front, can give another indentation when it lays out the comment as a whole.

### RH8307 follows the formatter for inline elements

The maintainer accepted that RH8307 no longer reports an inline element at the top level. The fix would change nothing there, so the diagnostic would stay for good (SHARED-DIAG-010). The rule page does not change: it describes the elements that structure a comment, and an inline element outside every other element is a corner case. Which elements are inline has one definition, FMT-DOC-017, that the rule and the formatter share, so the rule never reports an element its fix would leave alone.

### RH8307 is not widened to the end tag

The formatter may do more than the rules. RH8307 judges content that starts beside the start tag; an end tag behind content that starts on its own line is another shape, and so is content on a later line of the start tag.

## Alternatives considered

- **Leave an end tag behind several content lines as written** — rejected: the element stays half-wrapped, while the mirrored shape is corrected.
- **Join an element whose one content line stands below the start tag** — rejected: it undoes the block form the author chose.
- **Lay out only a list of block elements and keep every other element as written** — rejected: an unknown element such as `<note>` would lose the layout it has today, and RH8307 would stop reporting it.
- **Judge an element by its position in the line** — rejected: the layout of the same element would then depend on where the prose happens to wrap.
- **Start the moved lines directly behind `/// `** — rejected: an indented element then has its tags and its first line in another column than the rest of its content.
- **Leave the content beside the end of a start tag that spans lines, or move only the end tag** — rejected: the layout of the content would depend on where the attributes wrap.
- **Lay out an element inside `<code>` like every other element** — rejected: it changes the sample the documentation shows.
- **Keep the empty first line and move only the end tag** — rejected: every other element the formatter lays out loses it.
- **Keep the empty lines at the edge of a `<code>` sample as part of the sample** — rejected: every other laid-out element loses them, and `<code>` already loses them when its content starts beside the start tag.
- **Leave an element behind another one where it stands, whatever its length** — rejected: its tags then stand under nothing, and the line `</item><item>` hides where one element ends and the next begins.
- **Start a new line in front of every element behind another one** — rejected: a term and its description on one line are one short entry, and the author's line is as good as two.
- **Judge an element that is joined onto one line as written on several** — rejected: the result would depend on how the element was written.
- **Move an element only behind an end tag, so one behind `<hr/>` stays** — rejected: RH8304 treats an element without an end tag like every other one.
- **Move an element behind an inline element** — rejected: it breaks the line behind the words the inline element marks.
- **Indent a moved element as the line on which the element in front ends** — rejected: the two start tags then do not stand under each other.
- **Indent the lines a fix moves as the formatter will indent them** — rejected: the fix leaves the elements in front where they are, so its lines would not fit the line the reported element stands on.
- **Leave out of RH8304 the elements the formatter keeps together** — rejected: at the top level, each element is a part of the documentation of its own, whatever its length.
