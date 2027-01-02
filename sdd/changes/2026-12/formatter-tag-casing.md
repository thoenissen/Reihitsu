# The formatter recognizes documentation tags by their exact XML name

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-DOC-008, FMT-DOC-017, FMT-DOC-018, RH8205-003, RH8305-001, RH8305-002, RH8307-002, RH8307-004, SHARED-DOC-023 |
| Depends on | [A new rule reports documentation tags that are not written in lower case](documentation-tag-casing.md) |

## What

The formatter knows three kinds of documentation elements by name: `<summary>`, which spans at least three lines, the inline elements such as `<b>` and `<see>`, which keep their line breaks, and `<code>`, whose content is a sample and stays as written. Until now it compared the names without regard to casing, ignored a prefix for `summary`, and ignored a default XML namespace for all three.

From now on, `summary` and the names of the inline elements are compared exactly, and an element with a prefix or in a default XML namespace is none of the three. Such an element is laid out like every other element the formatter does not know. A `<code>` element is still recognized in any casing.

RH8305 no longer reports an element that is not a `<summary>`. RH8307 reports an element at the top level that is no longer an inline element. The code fixes of both rules write the formatter's layout, so they change with it.

## Why

XML names are case-sensitive, and the documentation tags have no namespace. `<Summary>`, `<x:summary xmlns:x="urn:x">`, and `<summary xmlns="urn:x">` are therefore other elements than `<summary>`, so laying them out as if they were hides the mistake. RH8205 reports a known tag in the wrong casing and corrects it; once it has, the formatter lays the element out as what it is.

## Visible output changes

### An element that is not a `<summary>`, on one line

Input:

```csharp
class C
{
    /// <Summary>Gets the value.</Summary>
    int A;

    /// <x:summary xmlns:x="urn:x">Gets the value.</x:summary>
    int B;

    /// <summary xmlns="urn:x">Gets the value.</summary>
    int D;

    /// <remarks xmlns="urn:x"><summary>Gets the value.</summary></remarks>
    int E;

    /// <Summary></Summary>
    int F;
}
```

Before:

```csharp
class C
{
    /// <Summary>
    /// Gets the value.
    /// </Summary>
    int A;

    /// <x:summary xmlns:x="urn:x">
    /// Gets the value.
    /// </x:summary>
    int B;

    /// <summary xmlns="urn:x">
    /// Gets the value.
    /// </summary>
    int D;

    /// <remarks xmlns="urn:x">
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// </remarks>
    int E;

    /// <Summary>
    ///
    /// </Summary>
    int F;
}
```

After:

the input unchanged.

### An element that is not a `<summary>`, on several lines

`<Summary>` with several content lines, as `B` below, is laid out as before.

Input:

```csharp
class C
{
    /// <Summary>Only line.
    /// </Summary>
    int A;

    /// <Summary>First line.
    /// Second line.</Summary>
    int B;

    /// <x:summary xmlns:x="urn:x">Only line.
    /// </x:summary>
    int D;

    /// <summary xmlns="urn:x">Only line.
    /// </summary>
    int E;
}
```

Before:

```csharp
class C
{
    /// <Summary>
    /// Only line.
    /// </Summary>
    int A;

    /// <Summary>
    /// First line.
    /// Second line.
    /// </Summary>
    int B;

    /// <x:summary xmlns:x="urn:x">
    /// Only line.
    /// </x:summary>
    int D;

    /// <summary xmlns="urn:x">
    /// Only line.
    /// </summary>
    int E;
}
```

After:

```csharp
class C
{
    /// <Summary>Only line.</Summary>
    int A;

    /// <Summary>
    /// First line.
    /// Second line.
    /// </Summary>
    int B;

    /// <x:summary xmlns:x="urn:x">Only line.</x:summary>
    int D;

    /// <summary xmlns="urn:x">Only line.</summary>
    int E;
}
```

An element without content, on two lines, gets no line between its tags; an end tag behind the content still moves:

Input:

```csharp
class C
{
    /// <Summary>
    /// Only line.</Summary>
    int A;

    /// <Summary>
    /// </Summary>
    int B;
}
```

Before:

```csharp
class C
{
    /// <Summary>
    /// Only line.
    /// </Summary>
    int A;

    /// <Summary>
    ///
    /// </Summary>
    int B;
}
```

After:

```csharp
class C
{
    /// <Summary>
    /// Only line.
    /// </Summary>
    int A;

    /// <Summary>
    /// </Summary>
    int B;
}
```

### An element next to a tag in another casing

`<Summary>` stays on one line, so the element behind it stays there too. `<B>` no longer counts as text, so an element behind it that spans lines starts its own line.

Input:

```csharp
class C
{
    /// <Summary>Total</Summary><remarks>Remarks</remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <B>Note</B><para>First line.
    /// Second line.</para>
    /// </remarks>
    int B;
}
```

Before:

```csharp
class C
{
    /// <Summary>
    /// Total
    /// </Summary>
    /// <remarks>Remarks</remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <B>Note</B><para>
    /// First line.
    /// Second line.
    /// </para>
    /// </remarks>
    int B;
}
```

After:

```csharp
class C
{
    /// <Summary>Total</Summary><remarks>Remarks</remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <B>Note</B>
    /// <para>
    /// First line.
    /// Second line.
    /// </para>
    /// </remarks>
    int B;
}
```

### An inline tag in another casing

The names are exactly `a`, `b`, `c`, `em`, `i`, `paramref`, `see`, `strong`, `tt`, `typeparamref`, and `u`; in lower case, they keep their line breaks as before.

Input:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <B>bold
    /// still bold</B> and <B>short</B>.
    /// <para>First line.
    /// Second line.</para><SEE cref="C"/>
    /// </remarks>
    /// <EM>Top
    /// level</EM>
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
    /// Text <B>bold
    /// still bold</B> and <B>short</B>.
    /// <para>
    /// First line.
    /// Second line.
    /// </para><SEE cref="C"/>
    /// </remarks>
    /// <EM>Top
    /// level</EM>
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
    /// Text <B>
    /// bold
    /// still bold
    /// </B> and <B>short</B>.
    /// <para>
    /// First line.
    /// Second line.
    /// </para>
    /// <SEE cref="C"/>
    /// </remarks>
    /// <EM>
    /// Top
    /// level
    /// </EM>
    int A;
}
```

### Inline elements and `<code>` in a default XML namespace

Input:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks xmlns="urn:x">
    /// Text <b>bold
    /// still bold</b>
    /// <code>
    /// <Text>Hello
    /// world</Text>
    /// </code>
    /// </remarks>
    int A;
}
```

Before:

the input unchanged.

After:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks xmlns="urn:x">
    /// Text <b>
    /// bold
    /// still bold
    /// </b>
    /// <code>
    /// <Text>
    /// Hello
    /// world
    /// </Text>
    /// </code>
    /// </remarks>
    int A;
}
```

An empty default namespace, `xmlns=""`, and a declared prefix that the element does not use change nothing.

### RH8305 · Summary element must span at least three lines

Before — `B` and `D` are reported, and the fix puts each on three lines:

```csharp
class C
{
    /// <Summary>Gets the value.</Summary>
    int A;

    /// {|RH8305:<x:summary xmlns:x="urn:x">Gets the value.</x:summary>|}
    int B;

    /// {|RH8305:<summary xmlns="urn:x">Gets the value.</summary>|}
    int D;
}
```

After: nothing is reported.

A tag nested in a reported summary is laid out as the formatter now lays it out. The diagnostic on the summary below is the same as before; the result of the fix changes:

Input:

```csharp
class C
{
    /// <summary>Text <B>bold
    /// still bold</B></summary>
    int A;
}
```

Before:

```csharp
class C
{
    /// <summary>
    /// Text <B>bold
    /// still bold</B>
    /// </summary>
    int A;
}
```

After:

```csharp
class C
{
    /// <summary>
    /// Text <B>
    /// bold
    /// still bold
    /// </B>
    /// </summary>
    int A;
}
```

### RH8307 · Content after opening XML tag must be on same line as closing tag

Before: nothing is reported. After — an element at the top level that is not an inline element is reported:

```csharp
class C
{
    /// <summary>
    /// Value
    /// </summary>
    /// {|RH8307:<EM>Top
    /// level</EM>|}
    /// {|RH8307:<b xmlns="urn:x">Bold
    /// text</b>|}
    int A;
}
```

and the fix gives:

```csharp
class C
{
    /// <summary>
    /// Value
    /// </summary>
    /// <EM>
    /// Top
    /// level
    /// </EM>
    /// <b xmlns="urn:x">
    /// Bold
    /// text
    /// </b>
    int A;
}
```

RH8307 reports the elements in the next two examples as before; the results of its fix change. The first example shows elements that are not a `<summary>`, with one content line. RH8305 reported `B` and `D` as well and no longer does, so RH8307 alone reports them.

Input:

```csharp
class C
{
    /// <Summary>Only line.
    /// </Summary>
    int A;

    /// <x:summary xmlns:x="urn:x">Only line.
    /// </x:summary>
    int B;

    /// <summary xmlns="urn:x">Only line.
    /// </summary>
    int D;
}
```

Before:

```csharp
class C
{
    /// <Summary>
    /// Only line.
    /// </Summary>
    int A;

    /// <x:summary xmlns:x="urn:x">
    /// Only line.
    /// </x:summary>
    int B;

    /// <summary xmlns="urn:x">
    /// Only line.
    /// </summary>
    int D;
}
```

After:

```csharp
class C
{
    /// <Summary>Only line.</Summary>
    int A;

    /// <x:summary xmlns:x="urn:x">Only line.</x:summary>
    int B;

    /// <summary xmlns="urn:x">Only line.</summary>
    int D;
}
```

Tags nested in the reported `<remarks>` element:

Input:

```csharp
class C
{
    /// <summary>
    /// Value
    /// </summary>
    /// <remarks>Text <B>bold
    /// still bold</B>
    /// <Summary>Nested</Summary>
    /// </remarks>
    int A;
}
```

Before:

```csharp
class C
{
    /// <summary>
    /// Value
    /// </summary>
    /// <remarks>
    /// Text <B>bold
    /// still bold</B>
    /// <Summary>
    /// Nested
    /// </Summary>
    /// </remarks>
    int A;
}
```

After:

```csharp
class C
{
    /// <summary>
    /// Value
    /// </summary>
    /// <remarks>
    /// Text <B>
    /// bold
    /// still bold
    /// </B>
    /// <Summary>Nested</Summary>
    /// </remarks>
    int A;
}
```

## Decisions

### Documentation tags are case-sensitive and have no namespace

Decided by the maintainer before this change: `<Summary>Text</Summary>` is left as written by the formatter and reported by RH8205; `<x:summary xmlns:x="urn:x">` and `<summary xmlns="urn:x">` are not a summary, and RH8305 does not report them.

### An inline tag in another casing is an unknown element

Decided by the maintainer: `<B>` and `<EM>` are laid out like every other unknown element, and RH8307 reports them at the top level. Only line breaks in running text change. When the formatter runs before the RH8205 fix, the tags stay on lines of their own after the fix has written `<b>`.

### `<code>` is recognized in any casing

Decided by the maintainer: the elements inside `<Code>` stay as written. The line breaks of a sample are its content, and correcting the tag afterwards would not bring them back. RH8205 already treats the content of `<Code>` as a sample.

### A wrongly cased summary on several lines is laid out like every other element

Decided by the maintainer: `<Summary>` with one content line beside its start tag is collapsed onto one line, as `<remarks>` is, and with several lines it gets the block form. Once RH8205 has corrected the tag, the formatter writes the summary on three lines.

The same follows for `<x:summary xmlns:x="urn:x">` and `<summary xmlns="urn:x">`, which are not a summary either: on one line they stay as written, and on several lines they are laid out like every other element.

### A default XML namespace counts for every tag the formatter knows

Decided by the maintainer: in `<remarks xmlns="urn:x">`, `<b>` and `<code>` are unknown elements. A prefix already had this effect for both.

One case follows from this decision and from *`<code>` is recognized in any casing*: `<Code xmlns="urn:x">` is not a `<code>` element, because the casing does not count and the namespace does.

### RH8305 changes together with the formatter

The formatter keeps `<x:summary xmlns:x="urn:x">Text</x:summary>` on one line from now on. If RH8305 still reported it, its fix would change nothing and the diagnostic would stay for good, which SHARED-DIAG-010 forbids.

### The namespace test is a shared requirement

RH8205 already stated when an element is in an XML namespace. The formatter now relies on the same test, so SHARED-DOC-023 states it once, and RH8205-003 refers to it. What RH8205 reports does not change.

## Alternatives considered

- **Keep `<B>` and `<EM>` as inline elements** — rejected: the formatter would then tell `<Summary>` from `<summary>`, but not `<B>` from `<b>`.
- **Recognize `<code>` in lower case only** — rejected: the formatter would change the sample itself, which correcting the tag does not undo.
- **Leave a `<Summary>` that spans lines as written** — rejected: a wrongly cased tag would be the only unknown element that is not laid out, which again recognizes it as a summary.
- **Let the default XML namespace count for `<summary>` only** — rejected: one rule for every tag is simpler, and it is the one that already holds for a prefix.
- **Leave `<Summary>` to the formatter, which writes `<summary>`** — rejected: the formatter does not rename elements; RH8205 and its fix do.
- **Leave RH8305 to a later change** — rejected: until then, its fix would have no effect on the two elements in a namespace.
