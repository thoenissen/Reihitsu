# A new rule reports nested documentation elements whose content starts beside the start tag

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8310-001, RH8310-002, RH8310-003, RH8310-004, RH8310-005, RH8310-006 (added); FMT-PIPE-032 (clarified: the element may be a nested one); RH8307-001 (clarified: *Why*); SHARED-DOC-008 (clarified: the range of rules it names) |

## What

A new rule, RH8310 "Content after opening tag of nested XML element must be on same line as closing tag", reports an XML element nested inside another element of a `///` documentation comment when its content starts on the line of its start tag and its end tag is on a later line. It is a warning, enabled by default. Its code fix, with Fix All, gives the element the formatter's layout and changes nothing around it.

RH8307 still judges only the elements at the top level of a comment. No other rule and no formatter output changes.

## Why

The formatter lays out a nested `<para>` or `<item>` in this shape as it lays out a top-level `<remarks>`, but no rule reports it, so a user who works with the analyzer alone never sees it. An accepted decision limits RH8307 to top-level elements ([Documentation rules: which elements and parts are reported](../2026-11/documentation-rules-reported-elements.md)) and leaves nested elements to a feature of its own, which this change is.

## Visible output changes

RH8310 is new, so nothing below is reported by it before, and no fix of it is offered. Each *Reported* block shows the reported spans, each *Fixed* block the result of the code fix.

The code fix of RH8310 calls the formatter's entry point for one documentation element, as the fixes of RH8305 and RH8307 do. The results of those two do not change.

### 1. A nested element in the half-wrapped shape

Reported; the `<remarks>` element of `B` is reported by RH8307, as before:

```csharp
class C
{
    /// <remarks>
    /// {|RH8310:<para>First
    /// second</para>|}
    /// {|RH8310:<para>Only
    /// </para>|}
    /// </remarks>
    int A;

    /// {|RH8307:<remarks>Text
    /// {|RH8310:<para>First
    /// second</para>|}
    /// </remarks>|}
    int B;
}
```

Fixed, by the RH8310 fixes alone; the RH8307 fix of `B` lays out the `<para>` element with it, as before:

```csharp
class C
{
    /// <remarks>
    /// <para>
    /// First
    /// second
    /// </para>
    /// <para>Only</para>
    /// </remarks>
    int A;

    /// {|RH8307:<remarks>Text
    /// <para>
    /// First
    /// second
    /// </para>
    /// </remarks>|}
    int B;
}
```

### 2. Which nested elements are checked

Every nested element except the inline elements `a`, `b`, `c`, `em`, `i`, `paramref`, `see`, `strong`, `tt`, `typeparamref`, and `u` (the list is complete) and everything inside `<code>`:

```csharp
class C
{
    /// <remarks>
    /// <list type="bullet">
    /// {|RH8310:<item>First
    /// second</item>|}
    /// </list>
    /// {|RH8310:<code>if (x)
    ///     M();</code>|}
    /// {|RH8310:<note>First
    /// second</note>|}
    /// {|RH8310:<example>First
    /// second</example>|}
    /// See {|RH8310:<seealso cref="C">the
    /// type</seealso>|} for more.
    /// Text <b>bold
    /// still bold</b> and <see cref="C">the
    /// type</see>.
    /// <code>
    /// <Text>Hello
    /// world</Text>
    /// </code>
    /// </remarks>
    int A;
}
```

Fixed:

```csharp
class C
{
    /// <remarks>
    /// <list type="bullet">
    /// <item>
    /// First
    /// second
    /// </item>
    /// </list>
    /// <code>
    /// if (x)
    ///     M();
    /// </code>
    /// <note>
    /// First
    /// second
    /// </note>
    /// <example>
    /// First
    /// second
    /// </example>
    /// See <seealso cref="C">
    /// the
    /// type
    /// </seealso> for more.
    /// Text <b>bold
    /// still bold</b> and <see cref="C">the
    /// type</see>.
    /// <code>
    /// <Text>Hello
    /// world</Text>
    /// </code>
    /// </remarks>
    int A;
}
```

An element of a comment that the formatter leaves as written — a `/** */` comment, a comment that holds an element without an end tag of its own, or a comment that documents nothing — is not reported.

### 3. A reported element inside another reported one

Each element has its own diagnostic:

```csharp
class C
{
    /// <list type="bullet">
    /// {|RH8310:<item>{|RH8310:<description>First
    /// second</description>|}</item>|}
    /// </list>
    int A;
}
```

Fixed, by the fix of `<item>` or by Fix All:

```csharp
class C
{
    /// <list type="bullet">
    /// <item>
    /// <description>
    /// First
    /// second
    /// </description>
    /// </item>
    /// </list>
    int A;
}
```

The fix of `<description>` alone leaves `<item>` as written, and it stays reported:

```csharp
class C
{
    /// <list type="bullet">
    /// {|RH8310:<item><description>
    /// First
    /// second
    /// </description></item>|}
    /// </list>
    int A;
}
```

Where the inner element has one content line, its fix alone puts both elements on one line, and neither is reported any more: `<item><description>Only`, with `</description></item>` on the next line, becomes `<item><description>Only</description></item>`. The fix of `<item>`, and Fix All, put `<item>`, `<description>Only</description>`, and `</item>` on a line each.

### 4. Shapes that stay unreported

An end tag behind the last content line, and content beside the end of a start tag that spans lines:

```csharp
class C
{
    /// <remarks>
    /// <para>
    /// First
    /// second</para>
    /// <note
    /// type="tip">First
    /// second</note>
    /// </remarks>
    int A;
}
```

is not reported.

### 5. Two reported elements directly behind each other

```csharp
class C
{
    /// <remarks>
    /// {|RH8310:<para>First
    /// second</para>|}{|RH8310:<para>Third
    /// fourth</para>|}
    /// </remarks>
    int A;
}
```

Fixed; the second start tag stays behind the first end tag:

```csharp
class C
{
    /// <remarks>
    /// <para>
    /// First
    /// second
    /// </para><para>
    /// Third
    /// fourth
    /// </para>
    /// </remarks>
    int A;
}
```

### 6. A comment written behind other text

The element is reported, and no code fix is offered:

```csharp
class C
{
    int A; /// <remarks>
    /// {|RH8310:<para>First
    /// second</para>|}
    /// </remarks>
    int B;
}
```

### 7. The texts

- The diagnostic's title and message: "Content after opening tag of nested XML element must be on same line as closing tag".
- The code fix's title: "Normalize nested XML documentation element text layout". The title of the RH8307 fix stays "Normalize XML documentation element text layout".
- A new rule page, `documentation/rules/RH8310.md`, and a new row in the rule table of the package's README. The RH8307 page does not change.

Where RH8307 and RH8310 are both reported at one place, as at the `<para>` element here, the two offered fixes have different titles; the first lays out the whole `<remarks>` element, the second only the `<para>` element:

```csharp
class C
{
    /// {|RH8307:<remarks>Text
    /// {|RH8310:<para>First
    /// second</para>|}
    /// </remarks>|}
    int A;
}
```

## Decisions

### A new rule instead of a wider RH8307

The maintainer chose option A of the first question: a new rule, RH8310, a warning that is enabled by default, with a code fix and Fix All, under the title above. RH8307 is unchanged. A rule of its own can be turned off by itself, and the earlier decision to limit RH8307 to top-level elements stands.

### Every nested element the formatter lays out is checked

The maintainer chose option A of the second question: every nested element is checked except the inline elements, whose existing list is complete, and everything inside `<code>`. The rule then reports the same elements as RH8307 does at the top level, and no second list of names has to be kept.

This answer also decides a checked element whose only content is a character reference to white space, such as `&#32;`, beside the start tag, with the end tag on a later line. The formatter lays this element out, because it takes the reference as text the author wrote and not as white space, and RH8307 reports the same shape at the top level. RH8310 therefore reports it:

```csharp
class C
{
    /// <remarks>
    /// {|RH8310:<para>&#32;
    /// </para>|}
    /// </remarks>
    int A;
}
```

Fixed:

```csharp
class C
{
    /// <remarks>
    /// <para>&#32;</para>
    /// </remarks>
    int A;
}
```

### Each element is judged on its own

The maintainer chose option A of the third question: a reported element inside another reported one is reported too. Each has the wrong shape by itself, and turning off or fixing the outer one must neither hide nor reveal the inner one.

### The neighbouring shapes stay unreported

The maintainer chose option A of the fourth question: an end tag behind the last content line, and content beside the end of a start tag that spans lines, are not reported, as RH8307 does not report them at the top level. A nested element is not judged more strictly than a top-level one.

### The code fix has a title of its own

The maintainer chose option B of the question about the texts: the code fix's title is "Normalize nested XML documentation element text layout". RH8307 and RH8310 can both be offered on one element, with different results, so the title has to tell the two fixes apart. The diagnostic's message is its title, and the rule page is accepted as this change adds it.

### What unchanged requirements decide

- The fix changes only the reported element (SHARED-FIX-006, FMT-PIPE-032). This gives the results of sections 3 and 5: the element around the reported one and the one behind it stay where they are.
- An element in a comment the formatter leaves as written is not reported (SHARED-DIAG-010 with FMT-DOC-003, FMT-DOC-012, and FMT-DOC-013).
- The fix is withheld for a comment that starts behind other text on its line (SHARED-DOC-004), as the RH8307 fix is.

## Alternatives considered

- **RH8307 also checks nested elements** — rejected by the maintainer: it would undo the earlier decision, and nested elements could not be turned off on their own.
- **Only `para`, `list`, `listheader`, `item`, `term`, `description`, and `code` are checked** — rejected by the maintainer: a `<note>` or an `<example>` in the same shape would stay unreported although the formatter lays it out.
- **Only the outermost of several nested reported elements is reported** — rejected by the maintainer: the inner element's report would depend on the outer one.
- **The rule also reports an end tag behind the last content line and content beside the end of a start tag that spans lines** — rejected by the maintainer: RH8307 leaves both alone at the top level.
- **The code fix takes the title of the RH8307 fix, "Normalize XML documentation element text layout"** — rejected by the maintainer: where both fixes are offered on one element, two actions with the same title would give different results.
- **A shared spec for the fix of RH8307 and RH8310** — rejected: RH8307-004 already states the layout, and RH8310-005 refers to it and adds only what being nested changes.
