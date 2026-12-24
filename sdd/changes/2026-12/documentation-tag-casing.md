# A new rule reports documentation tags that are not written in lower case

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH8205-001, RH8205-002, RH8205-003, RH8205-004, RH8205-005, RH8205-006, RH8205-007, RH8205-008 |

## What

A new rule, RH8205 "XML documentation tags must be written in lower case", reports an element of a documentation comment whose tag is a known documentation tag in another casing, such as `<Summary>` or `<PARAM>`. Its code fix, with Fix All, writes the name in lower case in the start tag and the end tag and changes nothing else.

No other rule and no formatter output changes.

## Why

XML names are case-sensitive. The compiler copies `<Summary>` into the documentation file as written, where a tool that looks for `<summary>` does not find it. When only one of the two tags is wrong, as in `<Summary>Text</summary>`, the XML is malformed and the compiler drops the whole comment with CS1570. No rule names the mistake today.

## Visible output changes

RH8205 is new, so nothing below is reported by it before, and no fix is offered. The diagnostic's title and message are "XML documentation tags must be written in lower case"; the code fix is titled "Write documentation tag in lower case". Each *Before* shows the reported spans, each *After* the result of the code fix.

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

The known tags are exactly `c`, `code`, `completionlist`, `description`, `example`, `exception`, `include`, `inheritdoc`, `item`, `list`, `listheader`, `para`, `param`, `paramref`, `permission`, `remarks`, `returns`, `see`, `seealso`, `summary`, `term`, `typeparam`, `typeparamref`, and `value`.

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

### Not reported

```csharp
class C
{
    /// <summary>Holds a List<Item></summary>
    int A;

    /// <Summary>Text</remarks>
    int B;

    /// <x:Summary xmlns:x="urn:x">Text</x:Summary>
    int D;

    /// <code><List><Item>1</Item></List></code>
    int E;

    /// <summary>A<BR/>B</summary>
    int F;

    /// <custom>Text</Custom>
    int G;
}
```

## Decisions

### The rule exists and offers a fix

Decided by the maintainer before this change: a known documentation tag in another casing is reported by a rule of its own, whose fix corrects the start tag and the end tag, instead of being treated as the known tag.

### A tag in an XML namespace is not a documentation tag

The maintainer decided before this change that documentation tags are case-sensitive and have no namespace: `<x:summary>` is not a summary. `<x:Summary>` in lower case would still not be one, so it is not reported.

### Both comment forms are judged alike

A `/** */` comment documents a declaration like a `///` comment, and the fix changes only names, so it needs no layout and works in both.

### The rule is RH8205

RH8201 to RH8204 are about which documentation tags are used; RH8301 to RH8309 are about how the elements are laid out and ordered. The casing decides which tag is used.

## Alternatives considered

- **Report the start tag and the end tag separately** — rejected: they are one mistake, and one fix corrects both.
- **Report an element whose tags do not belong together, without a fix** — rejected: in `List<Item>`, the author forgot to escape a type, and asking for `<item>` would be wrong advice. The compiler reports the malformed XML.
- **Report the content of `<code>` and `<c>` as well** — rejected: a sample shown as written may use `<Item>` or `<Value>` as a name of its own, and the fix would change the sample.
- **Include the HTML tags `<a>`, `<b>`, `<br/>`, `<i>`, and `<u>`** — rejected: they format text and carry no documentation of their own, and HTML itself does not distinguish their casing.
- **Let the fix lay the element out as well** — rejected: the layout belongs to RH8304, RH8305, and RH8307.
