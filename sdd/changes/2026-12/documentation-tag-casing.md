# A new rule reports documentation tags that are not written in lower case

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8205-001, RH8205-002, RH8205-003, RH8205-004, RH8205-005, RH8205-006, RH8205-007, RH8205-008 |

## What

A new rule, RH8205 "XML documentation tags must be written in lower case", reports an element of a documentation comment whose tag is a known documentation tag in another casing, such as `<Summary>` or `<PARAM>`. Its code fix, with Fix All, writes the name in lower case in the start tag and the end tag and changes nothing else.

No other rule and no formatter output changes.

## Why

XML names are case-sensitive. The compiler copies `<Summary>` into the documentation file as written, where a tool that looks for `<summary>` does not find it. When only one of the two tags is wrong, as in `<Summary>Text</summary>`, the XML is malformed and the compiler drops the whole comment with CS1570. No rule names the mistake today.

## Visible output changes

RH8205 is new, so nothing below is reported by it before, and no fix is offered. The diagnostic is a warning, and the rule is enabled by default. The diagnostic's title and message are "XML documentation tags must be written in lower case"; the code fix is titled "Write documentation tag in lower case". Each *Before* shows the reported spans, each *After* the result of the code fix.

### A known tag in another casing

Before:

```csharp
class C
{
    /// <{|RH8205:Summary|}>Gets the value.</Summary>
    int A => 0;

    /// <summary>Runs</summary>
    /// <{|RH8205:PARAM|} name="x">The x.</PARAM>
    /// <{|RH8205:SEE|} cref="A"/>
    void M(int x)
    {
    }

    /** <{|RH8205:Remarks|}>Text</Remarks> */
    int B;
}
```

After:

```csharp
class C
{
    /// <summary>Gets the value.</summary>
    int A => 0;

    /// <summary>Runs</summary>
    /// <param name="x">The x.</param>
    /// <see cref="A"/>
    void M(int x)
    {
    }

    /** <remarks>Text</remarks> */
    int B;
}
```

The known tags are exactly `a`, `b`, `br`, `c`, `code`, `completionlist`, `description`, `example`, `exception`, `i`, `include`, `inheritdoc`, `item`, `list`, `listheader`, `para`, `param`, `paramref`, `permission`, `remarks`, `returns`, `see`, `seealso`, `summary`, `term`, `typeparam`, `typeparamref`, `u`, and `value`.

### Tags that format text

Before:

```csharp
class C
{
    /// <summary>One<{|RH8205:BR|}/>two <{|RH8205:B|}>bold</B></summary>
    int A;
}
```

After:

```csharp
class C
{
    /// <summary>One<br/>two <b>bold</b></summary>
    int A;
}
```

### Start tag and end tag in different casing

Before:

```csharp
class C
{
    /// <{|RH8205:Summary|}>Text</summary>
    int A;

    /// <summary>Text</{|RH8205:Summary|}>
    int B;
}
```

After:

```csharp
class C
{
    /// <summary>Text</summary>
    int A;

    /// <summary>Text</summary>
    int B;
}
```

### An element inside an element of the same name

Before — the outer element has its own end tag, so the inner one is reported:

```csharp
class C
{
    /// <list><item>a<list><{|RH8205:Item|}>b</item></list></item></list>
    int A;
}
```

After:

```csharp
class C
{
    /// <list><item>a<list><item>b</item></list></item></list>
    int A;
}
```

When the outer element has no end tag of its own, an inner element written with a start tag is not reported, as `IList<Summary>` below shows. An inner empty element is reported all the same.

Before:

```csharp
class C
{
    /// <remarks>One <see cref="C"> and <{|RH8205:See|} cref="C"/></remarks>
    int A;
}
```

After:

```csharp
class C
{
    /// <remarks>One <see cref="C"> and <see cref="C"/></remarks>
    int A;
}
```

An unclosed element whose name has a prefix has another name, so the inner element is reported.

Before:

```csharp
class C
{
    /// <remarks xmlns:x="urn:x"><x:para>One <{|RH8205:Para|}>Two</Para></remarks>
    int A;
}
```

After:

```csharp
class C
{
    /// <remarks xmlns:x="urn:x"><x:para>One <para>Two</para></remarks>
    int A;
}
```

### Inside `<code>` and `<c>`

Before — the content is not reported, the tag itself is:

```csharp
class C
{
    /// <example>
    /// <{|RH8205:Para|}>A file:</Para>
    /// <{|RH8205:Code|}><List><Item>1</Item></List></Code>
    /// </example>
    int A;
}
```

After:

```csharp
class C
{
    /// <example>
    /// <para>A file:</para>
    /// <code><List><Item>1</Item></List></code>
    /// </example>
    int A;
}
```

An element with that name in an XML namespace is not `<code>` or `<c>`, so its content is reported.

Before:

```csharp
class C
{
    /// <x:code xmlns:x="urn:x"><{|RH8205:Para|}>Text</Para></x:code>
    int A;
}
```

After:

```csharp
class C
{
    /// <x:code xmlns:x="urn:x"><para>Text</para></x:code>
    int A;
}
```

### Not reported

```csharp
class C
{
    /// <summary>Holds a List<Item></summary>
    int A;

    /// <Summary>Text</remarks>
    int B;

    /// <summary>Repository for IList<Summary></summary>
    int D;

    /// <remarks><Para>One <Para>Two</Para></remarks>
    int E;

    /// <x:Summary xmlns:x="urn:x">Text</x:Summary>
    int F;

    /// <Summary xmlns="urn:x">Text</Summary>
    int G;

    /// <remarks>Written as <c><See cref="C"/></c></remarks>
    int H;

    /// <remarks>Foo<C> then <Para>Text</Para></remarks>
    int I;

    /// <custom>Text</Custom>
    int J;
}
```

## Decisions

### The rule exists and offers a fix

Decided by the maintainer before this change: a known documentation tag in another casing is reported by a rule of its own, whose fix corrects the start tag and the end tag, instead of being treated as the known tag.

### A tag in an XML namespace is not a documentation tag

The maintainer decided before this change that documentation tags are case-sensitive and have no namespace: `<x:summary>` is not a summary. `<x:Summary>` in lower case would still not be one, so the maintainer decided that an element with a prefix or in a default XML namespace is not reported. A prefix that is declared but not used by the element changes nothing.

One case follows from this decision: in `<x:code xmlns:x="urn:x"><Para>Text</Para></x:code>`, `Para` is reported and fixed. An element in an XML namespace is not a documentation tag, so `<x:code>` is not `<code>`, and its content is not left out as sample code.

### The known tags include the tags that format text

Decided by the maintainer: the 24 documentation tags and `a`, `b`, `br`, `i`, and `u`. A documentation comment is XML, not HTML, so the casing breaks `<BR/>` as it breaks `<See>`. A type argument such as `List<B>` has no end tag, so it is not reported.

### Tags that do not belong together are not reported

Decided by the maintainer: an element without an end tag, or with an end tag of another name, is not reported. In `List<Item>`, the author forgot to escape a type, and asking for `<item>` would be wrong advice; the compiler reports the malformed XML. Tags that differ only in casing are reported, and the fix repairs the XML.

### An unclosed element of the same name leaves an inner start tag unreported

Decided by the maintainer: in `<summary>Repository for IList<Summary></summary>`, nothing is reported. The parser gives the one end tag to the type name, so the element around it is not closed, and which start tag the end tag belongs to cannot be decided. Lower case would damage the type name and leave the XML malformed. `<remarks><Para>One <Para>Two</Para></remarks>` stays unreported for the same reason until the missing `</Para>` is written. When the outer element has its own end tag, the inner one is reported and fixed.

One case follows from this decision: in `<remarks>One <see cref="C"> and <See cref="C"/></remarks>`, `See` is reported and fixed although the `<see>` around it is not closed. An empty element is not a type written without escaping, and it needs no end tag, so no end tag is in doubt.

Another case follows from this decision and from *A tag in an XML namespace is not a documentation tag*: in `<remarks xmlns:x="urn:x"><x:para>One <Para>Two</Para></remarks>`, `Para` is reported and fixed although the `<x:para>` around it is not closed. `<x:para>` has another name and is not a documentation tag, so `</Para>` can only belong to `<Para>`.

### The content of `<code>` and `<c>` is not reported

Decided by the maintainer: the content is a sample shown as written, and `<Item>` may be the sample's own name. It holds also behind a `<C>` that is never closed. The outer tag itself is judged like any other.

### One diagnostic per element

Decided by the maintainer: the diagnostic is located on the name in the start tag, or on the name in the end tag when only that one is wrong. It reports both tags, because they are one mistake, and one fix corrects both.

### Severity and texts

Decided by the maintainer: a warning, enabled by default, with the title and message "XML documentation tags must be written in lower case" and the code-fix title "Write documentation tag in lower case".

### Both comment forms are judged alike

A `/** */` comment documents a declaration like a `///` comment, and the fix changes only names, so it needs no layout and works in both.

### The rule is RH8205

RH8201 to RH8204 are about which documentation tags are used; RH8301 to RH8309 are about how the elements are laid out and ordered. The casing decides which tag is used.

## Alternatives considered

- **Report the start tag and the end tag separately** — rejected: they are one mistake, and one fix corrects both.
- **Report an element whose tags do not belong together, without a fix** — rejected: in `List<Item>`, the author forgot to escape a type, and asking for `<item>` would be wrong advice. The compiler reports the malformed XML.
- **Report the content of `<code>` and `<c>` as well** — rejected: a sample shown as written may use `<Item>` or `<Value>` as a name of its own, and the fix would change the sample.
- **Leave out the tags that format text, `<a>`, `<b>`, `<br/>`, `<i>`, and `<u>`** — rejected: the casing breaks them exactly as it breaks the other tags.
- **Leave every element inside an element of the same name unreported** — rejected: when the outer element has its own end tag, as in a nested list, the inner one is a tag like any other.
- **Name the tag in the message** — rejected: the diagnostic already marks the name.
- **Let the fix lay the element out as well** — rejected: the layout belongs to RH8304, RH8305, and RH8307.
