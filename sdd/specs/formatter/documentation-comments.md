# Formatter — Documentation comments

| | |
|---|---|
| ID prefix | FMT-DOC |
| Status | Active |
| Code owners | `DocumentationCommentFormattingPhase`, `DocCommentElementNormalizer`, `DocumentationCommentUtilities`, `KeptDocumentationComments` |
| Uses | FMT-BLANK-007, FMT-BLANK-010, FMT-BLANK-011, FMT-BLANK-012, FMT-BLANK-018, FMT-BLANK-020, FMT-BREAK-001, FMT-BREAK-012, FMT-BREAK-038, FMT-BREAK-044, FMT-BREAK-104, FMT-CLEAN-005, FMT-CLEAN-006, FMT-CLEAN-009, FMT-CLEAN-012, FMT-EOL-003, FMT-INDENT-002, FMT-INDENT-029, FMT-INDENT-034, FMT-PIPE-001, FMT-PIPE-002, FMT-PIPE-004, FMT-PIPE-018, FMT-PIPE-032, FMT-SPACE-001, FMT-SPACE-014, FMT-SPACE-046, FMT-STRUCT-001, FMT-STRUCT-012, FMT-STRUCT-015, FMT-STRUCT-026, FMT-STRUCT-031, FMT-TAB-001, FMT-UNSUP-004, FMT-UNSUP-017, FMT-USING-006, RH8304-001, SHARED-BLANK-011, SHARED-COMMENT-001, SHARED-COMMENT-003, SHARED-DOC-017, SHARED-DOC-023 |

This spec covers what the documentation-comment phase decides about documentation comments: moving a single-line (`///`) or delimited (`/** … */`) documentation comment that documents a declaration and is written behind other source text onto a new line, leaving one that documents nothing where it was written and with its text as written, and, for single-line comments that document a declaration only, the separator after each `///` exterior and the line layout of the XML elements inside the comment, whether an element shares a line with the one before it included. It is the normalization of documentation-comment text that FMT-PIPE-002 allows. The code fixes of RH8305, RH8307, and RH8310 lay out the one element they fix through `ReihitsuFormatter.FormatDocumentationElementInDocumentAsync`, which gives that element the text this phase gives it and changes nothing else (FMT-PIPE-032), so the element layout of FMT-DOC-008 to FMT-DOC-011 and FMT-DOC-016 to FMT-DOC-020 is also their output.

## Non-goals

- The text of delimited documentation comments (`/** … */`). This phase decides only where such a comment starts its line (FMT-DOC-001, FMT-DOC-002, FMT-DOC-003) and leaves its text alone (FMT-DOC-012).
- The whitespace at the end of the lines of a comment this phase does not lay out — FMT-CLEAN-012, which covers every comment.
- Blank lines around a documentation comment, including the blank line that appears above a relocated comment — FMT-BLANK, and FMT-USING-006 above a comment that sorting puts on a line of its own.
- The column of the `///` exterior and of the documented code — FMT-INDENT.
- The line-break sequence of the lines this phase writes — FMT-PIPE-007 and FMT-EOL.
- XML validity and content: the formatter does not add, remove, reorder, or rename elements or attributes, does not check `cref` targets, and does not reflow prose.
- Ordinary `//` comments, even when they look like documentation.
- The line of a documentation comment that already starts its own line, whether or not it documents a declaration.

## Requirements

### FMT-DOC-001 — Documentation of a declaration written behind other text moves onto a new line

When a documentation comment — single-line (`///`) or delimited (`/** … */`) — documents a declaration, as SHARED-COMMENT-001 defines it, and starts on a line behind other source text, the formatter MUST start a new line directly in front of the comment. The whitespace between that source text and the comment MUST be removed, and the source text MUST stay on its line. A single-line comment ends its line, so the declaration starts the next line; code that the author wrote behind a delimited comment on its line stays behind it.

The other source text is whatever stands in front of the comment on its line, a token or another comment: the `;` or `}` of a member, the comma behind an enum member, the opening brace of a type, an enum, or a namespace, an ordinary comment, or an earlier documentation comment. What stands there does not matter, and neither does what follows the comment on its line. FMT-DOC-002 states where the line break goes when the text in front is a comment.

What decides is whether the comment documents a declaration, not the token behind it: a comment in front of any other code documents nothing, and so does a comment in front of a declaration when an ordinary comment or a directive stands between it and a later documentation comment (SHARED-COMMENT-001). FMT-DOC-003 decides such a comment. Whether a comment documents a declaration is read on the code as the structural transforms leave it, which run before this phase (FMT-PIPE-001): a comment between a declaration's closing brace and a semicolon that FMT-STRUCT-031 removes stands in front of the next declaration once the semicolon is gone, documents it, and moves.

Why: The compiler attaches a documentation comment to the declaration that follows it, so a comment behind `int A;` documents `B`, not `A`. Starting a new line in front of it makes the layout say what the compiler already does. Moving the comment is this phase's decision for both forms, so it is taken once, before any phase that places lines or blank lines sees the comment; the blank line above the moved comment is FMT-BLANK-012's doing. A node-level entry point keeps a documentation comment that leads its target where it stands (FMT-PIPE-018). Both forms document alike, so both move, behind a brace and behind an earlier comment as behind a member. A delimited comment does not end its line, so the declaration behind it stays where the author wrote it, and the comment and the declaration share the new line; the comment's text is not rewritten (FMT-DOC-012).

Example:

```csharp
class C
{
    int A; /// <inheritdoc/>
    int B;
}
```

```csharp
class C
{
    int A;

    /// <inheritdoc/>
    int B;
}
```

The same holds behind an opening brace, for both forms:

```csharp
class C
{ /// <inheritdoc/>
    void M()
    {
    }
}
```

```csharp
class C
{
    /// <inheritdoc/>
    void M()
    {
    }
}
```

A delimited documentation comment behind an enum member:

```csharp
enum E
{
    First, /** doc */
    Second
}
```

```csharp
enum E
{
    First,

    /** doc */
    Second
}
```

A delimited documentation comment behind a comment that trails the code, with the documented member behind it on its line:

```csharp
class C
{
    int A; /* c */ /** doc */ int B;
}
```

```csharp
class C
{
    int A; /* c */

    /** doc */ int B;
}
```

Behind an opening brace, a delimited comment that ends the line and one with the declaration behind it on its line:

```csharp
class C
{ /** doc */
    void M()
    {
    }
}

class D { /** d */ int A; /** e */ int B; }
```

```csharp
class C
{
    /** doc */
    void M()
    {
    }
}

class D
{
    /** d */ int A;

    /** e */ int B;
}
```

A comment in front of a semicolon that FMT-STRUCT-031 removes documents the declaration behind it:

```csharp
class A
{
    int _a;
} /** x */ ;

class E
{
    int _e;
}
```

```csharp
class A
{
    int _a;
}

/** x */
class E
{
    int _e;
}
```

The other side — the comment behind `_a` documents nothing, because `// note` stands between it and the documentation comment of `_b`, and the comment behind the brace of `N` stands in front of a namespace:

```csharp
namespace N
{ /** n */
    namespace O
    {
        class C
        {
            int _a; /// a

            // note
            /// b
            int _b;
        }
    }
}
```

is left unchanged (FMT-DOC-003).

### FMT-DOC-002 — Comments before the documentation stay in front of it

When the source text in front of a documentation comment that FMT-DOC-001 moves ends with another comment, ordinary or documentation, the formatter MUST insert the line break between that comment and the documentation comment and MUST keep the earlier comment on its line. Where several documentation comments of one declaration stand on one line, each of them starts its own line. When the earlier comment starts its line, no blank line goes between the two.

This holds for both forms. A documentation comment that documents nothing is not moved off an earlier comment either (FMT-DOC-003).

Why: The earlier comment is not code the documentation could belong to, but it still must not end up between the documentation and the code it documents, and its text must survive (FMT-PIPE-002). A `///` comment and a `/** */` comment behind another comment document the same declaration, so they are placed alike.

Example:

```csharp
/* banner */ /// <inheritdoc/>
class C
{
    int A;
}
```

```csharp
/* banner */
/// <inheritdoc/>
class C
{
    int A;
}
```

Delimited comments, at the end of the line and with the declaration behind them:

```csharp
class C
{
    /* a */ /** b */
    int A;

    /** c */ /** d */
    int B;

    /* e */ /** f */ int D; /** g */ /** h */ int E;
}
```

```csharp
class C
{
    /* a */
    /** b */
    int A;

    /** c */
    /** d */
    int B;

    /* e */
    /** f */ int D;

    /** g */
    /** h */ int E;
}
```

The other side — in front of a using directive and of a statement, the documentation comments document nothing and stay behind the earlier comment:

```csharp
/* banner */ /// license
using System;

class C
{
    void M(int a)
    {
        a++;

        /* b */ /** c */
        a++;
    }
}
```

is left unchanged.

### FMT-DOC-003 — A comment that documents nothing stays as it was written

The formatter MUST leave the text of every line of a documentation comment, single-line or delimited, that documents nothing (SHARED-COMMENT-001) as written, apart from the whitespace at the end of the line, which FMT-CLEAN-012 removes from every comment: FMT-DOC-005 to FMT-DOC-011 and FMT-DOC-016 to FMT-DOC-020 do not apply to it. When such a comment is written behind other source text on its line, the formatter MUST NOT move it. This holds wherever the comment stands, on a line of its own or behind other source text: what decides is that the compiler does not read it as the documentation of a declaration, not the token behind it, read on the code as the structural transforms leave it (FMT-DOC-001). The one exception concerns the place, not the text: a comment behind a using directive that sorting would turn into the documentation of a type moves as FMT-USING-006 states, with its text as written. As explanation only, such a comment stands in front of or behind a statement or a using directive, inside an expression, a list, or a query, in front of an accessor, a clause, a parameter, or a namespace, behind an attribute list, at the end of the file, or in front of a token that closes or continues a construct, such as a `;`, a `)`, a `}`, or the `.` of a member access.

A run of `///` lines that starts behind other source text is one comment, so its later lines are text of that comment and keep the columns they were written in, also where the code the comment stands behind moves to another column. A tab in front of the `///` of a later line is written as four spaces (FMT-TAB-001), so the column kept is the one that replacement gives the line. What belongs to the run is read on the source: a `///` comment below a blank line is a comment of its own, also when the formatter removes that blank line. Such a comment, like every line below the run, is placed like any other line (FMT-INDENT-002, FMT-INDENT-034). FMT-DOC-014 states how the code around the comment is laid out.

Why: Such a comment documents nothing; the compiler reports CS1587 wherever it stands and does not read it as documentation, so it is an ordinary comment whose text the formatter keeps (FMT-PIPE-002). Moving it would tear expressions and lists apart and turn a remark on one line into a remark on the next without giving the comment a meaning, and laying out its elements would rewrite text that documents nothing, so the formatter lays nothing out in it and leaves the decision to the author. A `//` comment with the same text is treated alike, on a line of its own as behind code. The formatter reads a run of `///` lines as one comment, as the parser does, although the rules that report a comment's position report each line of the run on its own (SHARED-COMMENT-003): a rule counts what the author has to move, line by line, while the formatter has to place the run without tearing apart what is written across its lines, such as an XML element.

Example:

```csharp
class C
{
    void M()
    {
        var x = 1; /// stray
    }
}
```

and

```csharp
class C
{
    void M()
    {
        var x = 1; /** stray */
    }
}
```

are left unchanged. A comment before the `;` of a member declaration never reaches this phase: the formatter refuses the input that holds it (FMT-UNSUP-004, FMT-UNSUP-017), so

```csharp
class C
{
    int A => 1 /// stray
        ;
}
```

is left unchanged as a whole and reported as unsupported.

A comment before the `.` of a chain link stays behind code, and the links behind it are aligned (FMT-INDENT-029):

```csharp
using System.Linq;

class C
{
    object M(int[] items)
    {
        return items.Where(x => x > 0) /// x
                 .Select(x => x)
                     .ToList();
    }
}
```

```csharp
using System.Linq;

class C
{
    object M(int[] items)
    {
        return items.Where(x => x > 0) /// x
                    .Select(x => x)
                    .ToList();
    }
}
```

A comment behind a statement stays, also when another statement follows, and so do its later lines:

```csharp
class C
{
    void M(int a)
    {
        a++; ///<summary>x</summary>
        a--; /// one
             /// two
        a++; /** three */
        a--;
    }
}
```

is left unchanged. The later lines keep their columns when the code in front of the comment is indented:

```csharp
class C
{
    void M(int a)
    {
    a++; /// one
    /// two
    a--;
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++; /// one
    /// two
        a--;
    }
}
```

Example — `→` marks a tab. A tab in front of the `///` of a later line becomes four spaces, behind a member as behind a statement:

```csharp
class C
{
    int _a; /// one
→/// two

    // x
    /// <summary>
    /// S
    /// </summary>
    int _b;
}
```

```csharp
class C
{
    int _a; /// one
    /// two

    // x
    /// <summary>
    /// S
    /// </summary>
    int _b;
}
```

Example — a blank line stands between the two comments in the source, so `/// what` is no later line of `/// why`; the blank line below the brace goes (FMT-BLANK-007), and `/// what` is placed at the column of the block:

```csharp
class C {
  void M(int a) {
    if (a > 0) { /// why

      /// what
      a++;
    }
  }
}
```

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
        { /// why
            /// what
            a++;
        }
    }
}
```

The elements of a comment that stays are not laid out, and its separators are not normalized, in front of a closing brace either:

```csharp
class C
{
    int A; /// <summary>end</summary>
}
```

```csharp
class C
{
    int A; ///<remarks>a
    /// b</remarks>
}
```

are left unchanged.

Example — on a line of its own, in front of a statement and behind an attribute list, the text stays as written; the comment in front of `_b` documents a declaration and is laid out (FMT-DOC-005, FMT-DOC-008):

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        ///w
        a--;

        ///<summary>Local.</summary>
        a++;

        /// <summary>One.</summary><remarks>Two
        /// three</remarks>
        a--;
    }

    [Obsolete]

    /// <summary>Behind the attribute list.</summary>
    void A()
    {
    }

    ///<summary>Documents _b.</summary>
    int _b;
}
```

```csharp
using System;

class C
{
    void M(int a)
    {
        a++;

        ///w
        a--;

        ///<summary>Local.</summary>
        a++;

        /// <summary>One.</summary><remarks>Two
        /// three</remarks>
        a--;
    }

    [Obsolete]

    /// <summary>Behind the attribute list.</summary>
    void A()
    {
    }

    /// <summary>
    /// Documents _b.
    /// </summary>
    int _b;
}
```

A comment in front of a local function documents nothing (SHARED-COMMENT-001), so an end tag behind its last content line, a wrapped inline element, and an element directly behind another one stay as well:

```csharp
class C
{
    void M()
    {
        L();

        /// <summary>Runs.</summary><remarks>
        /// Text <b>bold
        /// still bold</b>
        /// Last line.</remarks>
        void L()
        {
        }
    }
}
```

is left unchanged.

A comment that sorting puts on a line of its own (FMT-USING-006) keeps its text as well:

```csharp
using System.Text; ///<summary>a</summary>
using System.Linq;

class C
{
    int A;
}
```

```csharp
using System.Linq;

///<summary>a</summary>
using System.Text;

class C
{
    int A;
}
```

### FMT-DOC-004 — Relocated documentation is normalized in the same run

A single-line documentation comment that FMT-DOC-001 or FMT-DOC-002 moves MUST also receive the element and exterior normalization of FMT-DOC-005 to FMT-DOC-011 and FMT-DOC-016 to FMT-DOC-020 in the same run, unless FMT-DOC-013 leaves its text as written.

Why: A single run must produce the final shape (FMT-PIPE-004); a moved comment that is normalized only on the next run would make the formatter non-idempotent.

Example:

```csharp
class C
{
    int A; /// <summary>Gets B.</summary>
    int B;
}
```

```csharp
class C
{
    int A;

    /// <summary>
    /// Gets B.
    /// </summary>
    int B;
}
```

### FMT-DOC-005 — One space separates `///` from its content

On every line of a single-line documentation comment whose `///` exterior is followed by content, the formatter MUST make the first character after the exterior a single space: a missing separator MUST be inserted, and a separator that is another whitespace character, such as a tab, MUST be replaced by a space. Whitespace after that first character with content behind it belongs to the content and MUST be kept; the end of the line is FMT-CLEAN-012's.

This requirement does not apply to a comment that FMT-DOC-003 or FMT-DOC-013 leaves as written.

Why: One space is the canonical separator. Anything beyond it is indentation the author chose inside the content — for example in a `<code>` block or a continued list item — and must not be flattened.

Example:

```csharp
class C
{
    ///Gets the value.
    int A;
}
```

```csharp
class C
{
    /// Gets the value.
    int A;
}
```

A `///` followed by a tab and `Gets the value.` gives the same output, while this input, whose last line carries four spaces of content indentation, is left unchanged:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    ///    indented content
    int A;
}
```

### FMT-DOC-006 — Exterior-only lines

On a documentation line that carries only whitespace after `///`, the formatter MUST remove that whitespace, a single space included, so the line is a bare `///`.

This requirement does not apply to a comment that FMT-DOC-003 or FMT-DOC-013 leaves as written; FMT-CLEAN-012 gives its lines the same shape.

Why: A line made of `///` and whitespace has no content to separate, so the separator rule of FMT-DOC-005 has nothing to apply to; the formatter drops what cannot be a separator. One space at the end of a line is as invisible as three, and every empty line looks the same, whether the author or the formatter wrote it (FMT-DOC-008); the maintainer decided this. The space is not without effect in the XML documentation file the compiler generates: the compiler removes one space behind `///` only when every line of the comment has one, so with a bare `///` in the comment, each of its other lines, also those of a `<code>` sample, starts with that space in the generated file. The maintainer was told of it, and the source keeps the bare `///`.

Example — not shown as blocks because the difference is trailing whitespace: in a comment with the lines `///` followed by three spaces and `///` followed by one space, both become `///`.

### FMT-DOC-007 — Later slashes on a line are content

The formatter MUST treat only the first `///` of a line, after its leading whitespace, as the exterior. Any further `///` on the same line is content and MUST be left unchanged.

Why: Content such as a URL or a code sample can contain three slashes; treating them as another exterior would rewrite the author's text.

Example:

```csharp
class C
{
    /// <summary>
    /// See http://example.com/// for details.
    /// </summary>
    int A;
}
```

is left unchanged.

### FMT-DOC-008 — A summary spans at least three lines

The formatter MUST rewrite a `<summary>` element whose end tag starts less than two lines below the line on which its start tag ends so that the start tag, the content, and the end tag each start a `///` line of their own. A summary is never collapsed to one line. A summary without content, such as `<summary></summary>`, gets one content line, a bare `///`.

An element is a `<summary>` when the name in its start tag is exactly `summary`, compared character by character, and the element is in no XML namespace (SHARED-DOC-023). Every other element, one whose name differs from `summary` only in casing included, is laid out as FMT-DOC-009, FMT-DOC-010, and FMT-DOC-016 state for elements in general, so it stays on one line when it is written on one.

This requirement does not apply to a comment that FMT-DOC-003 or FMT-DOC-013 leaves as written, nor to a `<summary>` inside a `<code>` element (FMT-DOC-018).

Why: The repository style puts summary text on its own lines, so a summary reads the same however short it is and grows by adding lines rather than by rewrapping the tags. XML names are case-sensitive, and the documentation tags have no namespace, so `<Summary>` and `<x:summary>` are other elements than `<summary>`; a tag in the wrong casing is reported by RH8205, not laid out as if it were the known one.

Example:

```csharp
class C
{
    /// <summary>Gets the value.</summary>
    int A;
}
```

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    int A;
}
```

A summary without content — the line between the tags is a bare `///`, without a space behind it:

```csharp
class C
{
    /// <summary></summary>
    int A;

    /// <summary> </summary>
    int B;
}
```

```csharp
class C
{
    /// <summary>
    ///
    /// </summary>
    int A;

    /// <summary>
    ///
    /// </summary>
    int B;
}
```

The output of the first example also results when the end tag shares a line with the content in a two-line summary:

```csharp
class C
{
    /// <summary>
    /// Gets the value.</summary>
    int A;
}
```

A start tag that spans lines counts with the line on which it ends:

```csharp
class C
{
    /// <summary
    /// xml:lang="en"
    /// >Gets the value.</summary>
    int A;
}
```

```csharp
class C
{
    /// <summary
    /// xml:lang="en"
    /// >
    /// Gets the value.
    /// </summary>
    int A;
}
```

The other side — elements that are not a `<summary>`, because the name has another casing or a prefix, or because the element is in a default XML namespace, declared on it or on an element around it:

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

is left unchanged.

An empty default namespace, and a declared prefix that the element does not use, leave the element a `<summary>`:

```csharp
class C
{
    /// <summary xmlns="">Gets the value.</summary>
    int A;

    /// <summary xmlns:x="urn:x">Gets the value.</summary>
    int B;
}
```

```csharp
class C
{
    /// <summary xmlns="">
    /// Gets the value.
    /// </summary>
    int A;

    /// <summary xmlns:x="urn:x">
    /// Gets the value.
    /// </summary>
    int B;
}
```

An element that is not a `<summary>` is laid out like every other element when it is written on several lines — one content line that starts beside the start tag is collapsed (FMT-DOC-009), and several lines are put into block form:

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

### FMT-DOC-009 — Content that starts on the start-tag line and continues is moved off it

When the first content of an XML element starts on the line on which its start tag ends and the element's end tag starts on a later line, the formatter MUST rebuild the element: if the content has more than one line, every content line and the end tag each start a `///` line of their own below the start tag; if the content has exactly one line and the element is not a `<summary>`, the element MUST be collapsed: the content and the end tag stand directly behind the start tag. A start tag that spans lines keeps its own line breaks.

Why: Content that begins beside the start tag but ends below it is the half-wrapped shape that appears when a one-line element grows. The formatter picks the nearest canonical form: a single line when everything fits on one, otherwise the expanded block form. Whether the start tag wraps says nothing about the content behind it, so an element gets the same shape either way.

This requirement does not apply to an inline element (FMT-DOC-017), to an element inside a `<code>` element (FMT-DOC-018), or to a comment that FMT-DOC-003 or FMT-DOC-013 leaves as written.

Example — more than one content line:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>First line.
    /// Second line.</remarks>
    int A;
}
```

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
}
```

One content line:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>Only line.
    /// </remarks>
    int A;
}
```

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>Only line.</remarks>
    int A;
}
```

The start tag spans lines — in `a` and `b`, the content starts beside the end of the start tag and the end tag is on a later line; in `c`, content and end tag stand on the line on which the start tag ends, so it is not covered:

```csharp
class C
{
    /// <summary>
    /// Runs.
    /// </summary>
    /// <param
    /// name="a">First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="b">Only line.
    /// </param>
    /// <param
    /// name="c">Only line.</param>
    void M(int a, int b, int c)
    {
    }
}
```

```csharp
class C
{
    /// <summary>
    /// Runs.
    /// </summary>
    /// <param
    /// name="a">
    /// First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="b">Only line.</param>
    /// <param
    /// name="c">Only line.</param>
    void M(int a, int b, int c)
    {
    }
}
```

### FMT-DOC-010 — Elements already in a canonical shape are left alone

The formatter MUST NOT rebuild an element in one of these shapes, unless it is a `<summary>` that FMT-DOC-008 rewrites:

- the content and the end tag stand on the line on which the start tag ends;
- the content starts on a line below the one on which the start tag ends, and ends on a line above the end tag, whether it has one line or several, whatever the indentation of the end tag, and also when the first or last content line is empty;
- the element has no content other than white space.

Why: Both the one-line and the block form are canonical; rewriting them would only churn the author's choice. An element without content has nothing that could stand beside a tag.

Example:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Already aligned.
    /// </remarks>
    /// <example>
    /// </example>
    /// <param name="x">One line.</param>
    void M(int x)
    {
    }
}
```

is left unchanged.

### FMT-DOC-011 — Rebuilding keeps the content

When the formatter rebuilds an element under FMT-DOC-008, FMT-DOC-009, or FMT-DOC-016, it MUST keep the content's text, its inline XML, and the indentation, relative to the `///` separator, of every content line that already starts a `///` line. It MUST write every line of the element without whitespace at its end, a line of its start tag and of an element nested in it included, whitespace being what FMT-CLEAN-012 calls so, also where the line was written with some. It MUST drop only leading and trailing content lines that are empty, and MUST write an empty interior content line as a bare `///`; a summary without content keeps the one empty line FMT-DOC-008 gives it. Nested elements that need rebuilding MUST be rebuilt in the same run. Text in front of the element's start tag and behind its end tag MUST stay on the line of that tag; whether an element behind the end tag stays there, FMT-DOC-020 states. A line the rebuild adds MUST start with the spaces and tabs in front of the comment's first `///` and nothing else: code, a delimited comment, or a byte order mark in front of that `///` is not repeated.

Why: The rebuild changes only where the tags sit. A byte order mark is the encoding signature of the text, not indentation, so it stays once at the start of the text (FMT-CLEAN-009). Significant indentation inside `<code>` or a continued `<param>` description, inline elements such as `<see>` and `<c>`, and paragraph breaks are part of what the author wrote (FMT-PIPE-002). Rebuilding nested elements in one run keeps the formatter idempotent (FMT-PIPE-004). Text beside an element's tags is prose around the element, which the formatter does not reflow. Whitespace at the end of a line is no content (FMT-CLEAN-012); the phase leaves none in the lines it lays out, because FMT-PIPE-032 takes them without a cleanup phase behind it. The empty line directly behind a start tag separates nothing, so an element that is laid out anyway loses it, whichever of its tags was out of place.

Example — nested elements and code indentation:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>Use it like this:
    /// <code>if (x)
    ///     M();</code>
    /// </remarks>
    int A;
}
```

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Use it like this:
    /// <code>
    /// if (x)
    ///     M();
    /// </code>
    /// </remarks>
    int A;
}
```

A comment at the start of a text that begins with a byte order mark: the lines `U+FEFF/// <summary>S</summary>`, `class C`, `{`, `    int A;`, `}` become `U+FEFF/// <summary>`, `/// S`, `/// </summary>`, `class C`, `{`, `    int A;`, `}` — only the first line starts with the byte order mark.

Inline XML and a paragraph break:

```csharp
class C
{
    /// <summary>Uses <see cref="C"/> and <c>A</c>.
    ///
    /// Second paragraph.</summary>
    int A;
}
```

```csharp
class C
{
    /// <summary>
    /// Uses <see cref="C"/> and <c>A</c>.
    ///
    /// Second paragraph.
    /// </summary>
    int A;
}
```

An empty first line — `A` is rebuilt, because its end tag moves (FMT-DOC-016), and loses it; `B` is not rebuilt (FMT-DOC-010) and keeps it:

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

Empty lines at the edge of a `<code>` sample — `A` and `B` are rebuilt, because a tag of `<code>` moves (FMT-DOC-016, FMT-DOC-009), and lose them; in `D`, each tag already has a line of its own (FMT-DOC-010), so both stay:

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
    /// <code>if (x)
    ///     M();
    ///
    /// </code>
    int B;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    ///
    /// if (x)
    ///     M();
    ///
    /// </code>
    int D;
}
```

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
    /// if (x)
    ///     M();
    /// </code>
    int B;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code>
    ///
    /// if (x)
    ///     M();
    ///
    /// </code>
    int D;
}
```

Text in front of the start tag and behind the end tag:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// See <note>First line.
    /// Second line.</note> and more.
    /// </remarks>
    int A;
}
```

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// See <note>
    /// First line.
    /// Second line.
    /// </note> and more.
    /// </remarks>
    int A;
}
```

### FMT-DOC-012 — Delimited documentation comments are not rewritten

The formatter MUST NOT rewrite the text of a delimited documentation comment (`/** … */`), apart from the end of its lines (FMT-CLEAN-012, FMT-EOL-003): FMT-DOC-004 to FMT-DOC-011 and FMT-DOC-016 to FMT-DOC-020 apply to single-line documentation comments only. FMT-DOC-001 to FMT-DOC-003 decide where a delimited comment written behind code starts its line; moving it changes none of its text.

Why: Rebuilding a delimited comment would require inventing a `*` continuation style the repository has not defined. Only the `///` form has a canonical layout here. Where a delimited comment written behind code starts its line is a question of position, not of text, and this phase decides it for both forms (FMT-DOC-001).

Example:

```csharp
class C
{
    /** <summary>Gets the value.</summary> */
    int A;
}
```

is left unchanged.

### FMT-DOC-013 — Documentation with an element without an end tag of its own is left as written

When an XML element of a single-line documentation comment has no end tag of its own, as SHARED-DOC-017 defines it — no end tag at all, or one with another name — at the top level or nested inside another element, the formatter MUST leave the text of every line of that comment as written, apart from the whitespace at the end of the line, which FMT-CLEAN-012 removes from every comment: FMT-DOC-005 to FMT-DOC-011 and FMT-DOC-016 to FMT-DOC-020 do not apply to it, not even to its complete elements. The code that follows the comment MUST stay code. When FMT-DOC-001 moves such a comment from behind code onto a line of its own, or FMT-DOC-002 puts a line break between it and an earlier comment on its line, the formatter MUST move the comment and leave its text as written.

End-tag names are compared as the compiler reads XML: exactly, prefix and local name, so `</returns>` is no end tag of its own for `<Returns>`. The text is what follows the indentation of each line; the column of each line is FMT-INDENT's, as for an ordinary comment.

This requirement covers a documentation comment that documents a declaration, whether it starts its own line or FMT-DOC-001 or FMT-DOC-002 moves it; the text of a comment that documents nothing is left as written by FMT-DOC-003, whatever elements it holds.

Why: The parser lets an element without an end tag run to the end of the comment, and an end tag with another name is not the element's end, so the comment is not well-formed and where the author meant the element to end is unknown. Laying it out would either guess that end or take the code that follows into the comment, and laying out only the rest of the comment would leave half-normalized documentation. Incomplete documentation is corrected by hand. Moving the comment changes none of its text and keeps it documenting the declaration below it.

Example:

```csharp
class C
{
    /// <summary>S
    int A;

    /// <summary>Gets the value.</summary>
    /// <remarks>Text
    /// more
    int B;

    /// <summary>S</returns>
    int D;

    /// <Returns>Nothing</returns>
    void E()
    {
    }
}
```

is left unchanged, including the one-line `<summary>` of `B`.

A comment behind code that FMT-DOC-001 moves:

```csharp
class C
{
    int A; /// <summary>S
    int B;
}
```

```csharp
class C
{
    int A;

    /// <summary>S
    int B;
}
```

A comment that FMT-DOC-002 separates from an earlier comment on its line:

```csharp
class C
{
    int A;

    /* c */ /// <summary>S
    int B;
}
```

```csharp
class C
{
    int A;

    /* c */
    /// <summary>S
    int B;
}
```

### FMT-DOC-014 — Code around a comment that documents nothing is laid out as around an ordinary comment

The formatter MUST lay out the code around a documentation comment that documents nothing (SHARED-COMMENT-001) as it lays out the code around an ordinary comment in the same place: as around a `/* */` comment for a delimited comment and as around a `//` comment for a single-line one. A comment written behind other source text trails that text on its line, although the parser puts it into the leading trivia of the token behind it. In particular:

- **Line breaks.** Where a requirement starts a new line for the token behind the comment, the line break goes between the comment and that token (FMT-BREAK-001), also where a transform inserts a brace there (FMT-STRUCT-026). Where no requirement does, the token stays on the comment's line: the comment is no line break and wraps no list, no clause, and no expression.
- **Blank lines.** In front of a comment behind other source text no blank line goes, because it does not start its line. In front of one that starts its line, the blank lines are decided as in front of an ordinary comment there: FMT-BLANK-011 puts one above a comment on a line of its own, and FMT-BLANK-018 decides them above a delimited comment that shares its line with the code behind it. The blank lines behind the comment are decided as behind an ordinary comment, wherever the comment stands: a blank line a requirement asks for goes behind it, and the author's stays where it would stay behind an ordinary comment (FMT-BLANK-010, FMT-BLANK-020).
- **Moved code.** Where the formatter moves the source text in front of the comment, such as a using directive or a comma that starts a line, the comment goes with it (FMT-USING-006, FMT-BREAK-012, FMT-BREAK-038), unless it would then document a declaration (FMT-DOC-015).
- **Spaces.** In a gap that stays on one line, a run of whitespace in front of a `/** */` comment becomes one space (FMT-SPACE-014). In front of a comment that ends its line in the output, whitespace stays as written (FMT-SPACE-001). Where the comment touches code, in front of it or behind it, it gets one space there, as every ordinary comment does (FMT-SPACE-046): `a++;/// x` becomes `a++; /// x`.
- **The end of the file.** Behind a comment that ends the file, the final line break goes, also behind a `///` comment (FMT-CLEAN-005, FMT-CLEAN-006).

What another requirement states for a documentation comment itself takes precedence, such as: the unbraced bodies (FMT-STRUCT-001) in an interpolation of a non-verbatim interpolated string before C# 11 stay unbraced when the interpolation holds a documentation comment, and the spaces next to such a comment there are not decided as next to an ordinary one (both FMT-BREAK-044). Two conversions differ from those next to an ordinary comment, because the parser puts a documentation comment in front of a closing brace into that brace's leading trivia, which the conversion would delete: an accessor block with such a comment in front of its closing brace keeps its braces (FMT-STRUCT-012), and a get-only property or indexer with one in front of the closing brace of its accessor list keeps the list (FMT-STRUCT-015, FMT-DOC-015). For the same reason, a blank line below such a `///` comment behind an opening brace stays where SHARED-BLANK-011 keeps it to keep a directive valid.

Why: A comment that documents nothing is a remark on the code around it, however its delimiters are written. One layout for every such remark needs no list of positions, and the remark stays next to what it describes. Which token's trivia holds the comment is a detail of the parser that a reader does not see.

Example — comments that stay on their line, also where the clause behind one starts a new line (FMT-BREAK-104); the comments behind `_a` and in front of `_d` document a declaration, and the first of the two starts a new line:

```csharp
using System; /// a
using System.Linq;

class C
{
    int _a; /// documents _b
    int _b;

    int _c; /// detached
    // note
    /// documents _d
    int _d;

    int P { get; } /** e */ = 1;

    int N(int a, /** f */ int b)
    { /// g
        var x = 1; /// h
        var y = 2; /** i */
        x = N(x, /** j */ y);

        return N(x, /// k
                 y);
    }

    object Q(int[] xs)
    {
        return from x in xs where (x > 0) /** l */ select x;
    }
}
```

```csharp
using System; /// a
using System.Linq;

class C
{
    int _a;

    /// documents _b
    int _b;

    int _c; /// detached

    // note
    /// documents _d
    int _d;

    int P { get; } /** e */ = 1;

    int N(int a, /** f */ int b)
    { /// g
        var x = 1; /// h
        var y = 2; /** i */
        x = N(x, /** j */ y);

        return N(x, /// k
                 y);
    }

    object Q(int[] xs)
    {
        return from x in xs
               where (x > 0) /** l */
               select x;
    }
}
```

Example — the code behind the comment starts a new line, and the comment stays behind the code in front of it:

```csharp
using System;
using System.IO; /** a */ using System.Linq;

class C
{
    [Obsolete] /** b */ int P { get { return 1; } /** c */ set { } }

    void M(int a) { /** d */ a++; /** e */ a--; }

    void N(int a)
    {
        if (a > 0)
        {
            a++;
        } /** f */ else
        {
            a--;
        }

        while (a > 0) /** g */ a--;
        if (a < 0) a++; /** h */
        if (a < 1) return; /** i */ a--;
    }
}
```

```csharp
using System;
using System.IO; /** a */
using System.Linq;

class C
{
    [Obsolete] /** b */
    int P
    {
        get => 1; /** c */
        set
        {
        }
    }

    void M(int a)
    { /** d */
        a++; /** e */
        a--;
    }

    void N(int a)
    {
        if (a > 0)
        {
            a++;
        } /** f */
        else
        {
            a--;
        }

        while (a > 0) /** g */
        {
            a--;
        }

        if (a < 0)
        {
            a++; /** h */
        }

        if (a < 1)
        {
            return; /** i */
        }

        a--;
    }
}
```

Example — behind a comment that ends its line, the author's blank line stays, and a blank line a requirement asks for is inserted; without either, there is none:

```csharp
class C
{
    void M(int a)
    {
        a++; /// one

        a--;
        /* two */ /// three
        a++;
        a--; /// four
        return;
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++; /// one

        a--;

        /* two */ /// three
        a++;
        a--; /// four

        return;
    }
}
```

Example — on a line of its own, the comment gets the blank line above it that a `//` or `/* */` comment gets, and the author's blank lines below it stay, collapsed to one; above a `/** */` comment that shares its line with the code behind it, none is inserted, and one goes in front of a closing brace; the comment in front of `_b` documents a declaration, so the blank line below it goes (FMT-BLANK-010):

```csharp
class C
{
    void M(int a)
    {
        a++;
        /// one


        a--;
        /** two */ a++;

        if (a > 0)
        {
            a--;

        /** three */ }
    }

    int _a;

    /** documents _b */

    int _b;
}
```

```csharp
class C
{
    void M(int a)
    {
        a++;

        /// one

        a--;
        /** two */ a++;

        if (a > 0)
        {
            a--;
        /** three */ }
    }

    int _a;

    /** documents _b */
    int _b;
}
```

Example — several comments behind the code, with a comment on a line of its own below them: all of them stay, and the blank line of FMT-BLANK-011 goes above the comment on its own line:

```csharp
class C
{
    int M(int a)
    {
        a++; /** a */ /* b */ /// c
        // d
        return a;
    }

    void N(int a)
    {
        a++; /** a */ /* b */ /// c
        /* d */
        a--;
    }
}
```

```csharp
class C
{
    int M(int a)
    {
        a++; /** a */ /* b */ /// c

        // d
        return a;
    }

    void N(int a)
    {
        a++; /** a */ /* b */ /// c

        /* d */
        a--;
    }
}
```

Example — an accessor block with such a comment in front of its closing brace is kept, and one with the comment behind its closing brace is converted:

```csharp
class C
{
    int P { get { return 1; /** x */ } set { } }

    int Q { get { return 1; } /** y */ set { } }
}
```

```csharp
class C
{
    int P
    {
        get
        {
            return 1; /** x */
        }
        set
        {
        }
    }

    int Q
    {
        get => 1; /** y */
        set
        {
        }
    }
}
```

Example — several spaces in front of a comment in a gap on one line become one, and in front of a comment that ends its line they stay; a comment that touches code gets one space, whether or not it ends its line:

```csharp
class C
{
    void N(int a, int b)
    {
        N(1,    /** x */ 2);
        N(1    /** y */, 2);
        N(1,/** z */ 2);
        a++;    /** e */
        a++;    /** f */ a--;
        a++;/** g */
        a--;/// h
    }
}
```

```csharp
class C
{
    void N(int a, int b)
    {
        N(1, /** x */ 2);
        N(1 /** y */, 2);
        N(1, /** z */ 2);
        a++;    /** e */
        a++;    /** f */
        a--;
        a++; /** g */
        a--; /// h
    }
}
```

Example — not shown as blocks because the difference is the final line break: a file whose last line is `} /// x`, followed by a line break, ends with `} /// x`, as a file whose last line is `} // x` ends with `} // x`.

### FMT-DOC-015 — No rewrite turns a comment that documents nothing into documentation

A rewrite of the formatter that moves, removes, or converts code MUST NOT make a documentation comment that documents nothing document a declaration. What decides is SHARED-COMMENT-001, read on the code as the rewrite would leave it: the comment then stands in front of a declaration, and nothing detaches it from that declaration. The requirement of each rewrite states what the formatter does instead:

- **Sorted using directives.** A comment behind a directive that becomes the last one of its block, in front of a type, gets a line of its own above its directive (FMT-USING-006), also when only the move of a later documentation comment would let it document the type.
- **A get-only property or indexer converted to an expression body.** A comment in front of the closing brace of its accessor list would stand behind the member, in front of the next one, so the list stays (FMT-STRUCT-015).

The one exception is a semicolon behind a declaration's closing brace: where FMT-STRUCT-031 removes it, a comment in front of it then documents the declaration that follows, as it would had the author not written the semicolon (FMT-DOC-001).

An accessor block with such a comment in front of its closing brace is not a case of this requirement: behind an accessor no declaration follows. It stays because the conversion would delete the brace whose trivia holds the comment (FMT-STRUCT-012).

Why: The comment is a remark on the code it was written behind. Turned into documentation, it would change what the compiler and the editor show for a declaration the author did not describe, and the next run would move it once more (FMT-DOC-001, FMT-PIPE-004). A removed semicolon declares nothing, so the code without it is the code the author meant.

Example — `/** s */` is kept from documenting `B`, while `/** t */`, behind the closing brace of `B`'s accessor list and in front of no member, documents nothing either way:

```csharp
class C
{
    int A { get { return 1; } /** s */ }

    int B { get { return 1; } } /** t */
}
```

```csharp
class C
{
    int A
    {
        get => 1; /** s */
    }

    int B => 1; /** t */
}
```

FMT-USING-006 shows the using directives, and FMT-DOC-001 shows the removed semicolon.

### FMT-DOC-016 — An end tag behind the last content line starts its own line

When the last content of an XML element ends on the line on which the element's end tag starts, and the element's start tag ends on an earlier line, the formatter MUST rebuild the element: every content line and the end tag each start a `///` line of their own below the start tag. The last content is the last character of the element's text that is not white space, or the last other XML node, such as a nested element, an XML comment, or a CDATA section; a node that spans lines counts with the line on which it ends.

This holds for every element that this requirement does not exclude, a `<summary>` and a `<code>` included, at the top level of the comment or nested, and whatever its length: an element with one content line gets its end tag on a line of its own as well and is not collapsed onto the start-tag line. An element whose content and end tag stand on the line on which its start tag ends is not covered, and neither are an inline element (FMT-DOC-017), an element inside a `<code>` element (FMT-DOC-018), and a comment that FMT-DOC-003 or FMT-DOC-013 leaves as written.

Why: An end tag behind the last line of a block is the same half-wrapped shape as content beside the start tag (FMT-DOC-009), seen from the other end. The block form has each tag on a line of its own, so a line is added to the text without touching the tag. A single content line on a line of its own shows that the author chose the block form, and only the end tag is out of place.

Example — a top-level and a nested element:

```csharp
class C
{
    /// <summary>
    /// First line.
    /// Second line.</summary>
    /// <remarks>
    /// <para>
    /// First line.
    /// Second line.</para>
    /// </remarks>
    int A;
}
```

```csharp
class C
{
    /// <summary>
    /// First line.
    /// Second line.
    /// </summary>
    /// <remarks>
    /// <para>
    /// First line.
    /// Second line.
    /// </para>
    /// </remarks>
    int A;
}
```

One content line below the start tag, and, on the other side, one content line beside the start tag, which FMT-DOC-009 decides:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Only line.</remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>Only line.
    /// </remarks>
    int B;
}
```

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Only line.
    /// </remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>Only line.</remarks>
    int B;
}
```

The last content is a node that ends on the end tag's line — in `A` a nested element, whose own end tag moves too, in `B` an inline element that wraps:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <para>
    /// First line.
    /// Second line.</para></remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <b>bold
    /// still bold</b></remarks>
    int B;
}
```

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
    /// </remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// Text <b>bold
    /// still bold</b>
    /// </remarks>
    int B;
}
```

The start tag spans lines — the end tag of `x` stands behind the last of two content lines, while the content and the end tag of `y` stand on the line on which the start tag ends:

```csharp
class C
{
    /// <summary>
    /// Runs.
    /// </summary>
    /// <param
    /// name="x">First line.
    /// Second line.</param>
    /// <param
    /// name="y">Only line.</param>
    void M(int x, int y)
    {
    }
}
```

```csharp
class C
{
    /// <summary>
    /// Runs.
    /// </summary>
    /// <param
    /// name="x">
    /// First line.
    /// Second line.
    /// </param>
    /// <param
    /// name="y">Only line.</param>
    void M(int x, int y)
    {
    }
}
```

### FMT-DOC-017 — Inline elements keep their line breaks

The formatter MUST NOT rebuild an inline element: its tags and its text stay on the lines on which they were written, also when it spans lines, wherever it stands — inside another element or at the top level of the comment, in the middle of a line, at its start, or directly behind another element (FMT-DOC-020).

An element is an inline element when the name in its start tag, or in its empty-element tag, is exactly one of `a`, `b`, `c`, `em`, `i`, `paramref`, `see`, `strong`, `tt`, `typeparamref`, and `u`, compared character by character, and the element is in no XML namespace (SHARED-DOC-023). The list is complete: every other element, such as `<seealso>`, `<B>`, or an element the compiler does not know, is laid out as FMT-DOC-008 to FMT-DOC-010 and FMT-DOC-016 state, unless it stands inside a `<code>` element (FMT-DOC-018). The name and the namespace alone decide, not the element's position.

The element around an inline element and an element nested inside one are each judged on their own, and two elements nested in an inline element are separated like any others (FMT-DOC-020). When the element around it is rebuilt, the lines of the inline element are content lines of that element and are kept as FMT-DOC-011 states. The `///` separators of its lines are normalized as on every other line (FMT-DOC-005, FMT-DOC-006).

Why: An inline element marks words of a sentence, so its line breaks are those of the running text, which the formatter does not reflow. Putting its tags on lines of their own tears the sentence apart. Another casing, a prefix, and a default namespace each make another XML name, and what an element of another name means is unknown, so it is laid out like every unknown element.

Example — the `<remarks>` element is rebuilt, and the inline elements in it keep their line breaks:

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
    int A;
}
```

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
    int A;
}
```

An inline element at the top level, and with its end tag behind its last line:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <b>Bold
    /// text</b>
    /// <em>
    /// First line.
    /// Second line.</em>
    int A;
}
```

is left unchanged.

The other side — elements that are not inline elements, also where they stand in running text, nested inside an inline element, or carry a prefix:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <note>First line.
    /// Second line.</note>
    /// <i>Text <para>First line.
    /// Second line.</para></i>
    /// <x:b xmlns:x="urn:x">First line.
    /// Second line.</x:b>
    /// </remarks>
    /// <seealso cref="C">The
    /// type</seealso>
    int A;
}
```

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    /// <note>
    /// First line.
    /// Second line.
    /// </note>
    /// <i>Text <para>
    /// First line.
    /// Second line.
    /// </para></i>
    /// <x:b xmlns:x="urn:x">
    /// First line.
    /// Second line.
    /// </x:b>
    /// </remarks>
    /// <seealso cref="C">
    /// The
    /// type
    /// </seealso>
    int A;
}
```

A tag in another casing is not an inline element — `<B>` and `<EM>` are laid out where they span lines, `<SEE/>` starts its own line behind an element that spans lines (FMT-DOC-020), and the `<B>` that is written on one line stays as it is:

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

An element in a default XML namespace is not an inline element, while an empty default namespace and a declared prefix that the element does not use change nothing:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks xmlns="urn:x">
    /// Text <b>bold
    /// still bold</b>
    /// </remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks xmlns="">
    /// Text <b>bold
    /// still bold</b>
    /// </remarks>
    int B;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks xmlns:x="urn:x">
    /// Text <b>bold
    /// still bold</b>
    /// </remarks>
    int D;
}
```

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
    /// </remarks>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks xmlns="">
    /// Text <b>bold
    /// still bold</b>
    /// </remarks>
    int B;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks xmlns:x="urn:x">
    /// Text <b>bold
    /// still bold</b>
    /// </remarks>
    int D;
}
```

### FMT-DOC-018 — Elements inside `<code>` stay as written

The formatter MUST NOT rebuild an XML element that stands inside a `<code>` element, at any depth and whatever its name, a `<summary>`, an unknown element, and a further `<code>` included, and MUST NOT start a new line in front of it (FMT-DOC-020): its tags and its content stay on the lines on which they were written. The `<code>` element itself is laid out like every other element, so its own tags move as FMT-DOC-009 and FMT-DOC-016 state, and it then loses the empty lines at the edges of its content (FMT-DOC-011), unless it stands inside another `<code>` element.

An element is a `<code>` element here when the name in its start tag is `code` in any casing and the element is in no XML namespace (SHARED-DOC-023). The casing does not count here, unlike in FMT-DOC-008 and FMT-DOC-017. The `///` separators of the lines are normalized as on every other line (FMT-DOC-005, FMT-DOC-006).

Why: The lines inside `<code>` are the sample itself, so a line break added or removed there changes what the documentation shows. The tags of `<code>` are not part of the sample, and an empty line between a tag and the sample separates nothing, as in every other element. A sample inside `<Code>` is a sample all the same: RH8205 reports the tag, and correcting it would not bring back the line breaks of a sample that had been laid out before. An element in an XML namespace is unknown, so nothing says that its content is a sample.

Example — every element inside `<code>` keeps its line breaks, and the end tag of `<code>` moves:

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
    /// <Grid><Text>Hello
    /// </Text></Grid>
    /// <summary>Sample</summary></code>
    /// </example>
    int A;
}
```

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
    /// <Grid><Text>Hello
    /// </Text></Grid>
    /// <summary>Sample</summary>
    /// </code>
    /// </example>
    int A;
}
```

The other side — the same element beside a `<code>` element, not inside it, is laid out:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <example>
    /// <Text>Hello
    /// world</Text>
    /// <code>
    /// <Text>Hello
    /// world</Text>
    /// </code>
    /// </example>
    int A;
}
```

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <example>
    /// <Text>
    /// Hello
    /// world
    /// </Text>
    /// <code>
    /// <Text>Hello
    /// world</Text>
    /// </code>
    /// </example>
    int A;
}
```

A `<code>` element in another casing — its own tags move, and the sample stays as written:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <Code><Grid><Text>Hello
    /// world</Text></Grid></Code>
    int A;
}
```

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <Code>
    /// <Grid><Text>Hello
    /// world</Text></Grid>
    /// </Code>
    int A;
}
```

An element in an XML namespace is not a `<code>` element, so the elements inside it are laid out; an empty default namespace changes nothing:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code xmlns="urn:x">
    /// <Text>Hello
    /// world</Text>
    /// </code>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <x:code xmlns:x="urn:x">
    /// <Text>Hello
    /// world</Text>
    /// </x:code>
    int B;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code xmlns="">
    /// <Text>Hello
    /// world</Text>
    /// </code>
    int D;
}
```

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code xmlns="urn:x">
    /// <Text>
    /// Hello
    /// world
    /// </Text>
    /// </code>
    int A;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <x:code xmlns:x="urn:x">
    /// <Text>
    /// Hello
    /// world
    /// </Text>
    /// </x:code>
    int B;

    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <code xmlns="">
    /// <Text>Hello
    /// world</Text>
    /// </code>
    int D;
}
```

### FMT-DOC-019 — Moved lines take the indentation of the start tag's line

When the formatter rebuilds an element so that its end tag starts a `///` line of its own (FMT-DOC-008, FMT-DOC-009, FMT-DOC-016), it MUST indent the end tag, and the first content line when that content stood behind the start tag, as the line on which the start tag begins is indented. The indentation of a line is the white space between its `///` separator — the one character of FMT-DOC-005 — and its first other character. Text in front of the start tag on that line does not count as indentation, and neither does the indentation of a later line of a start tag that spans lines. The line is read as it is laid out: where another element's end tag moves to the start of that line, or the element itself moves to a line of its own (FMT-DOC-020), the new indentation counts, not that of the line as written. The entry point that lays out one element alone moves nothing in front of that element, so it reads the line of that element's start tag as written (FMT-PIPE-032).

The end tag of a rebuilt element is indented this way also when it already had a line of its own. The other content lines keep their indentation (FMT-DOC-011), and an element that is not rebuilt keeps that of its end tag (FMT-DOC-010).

One case is excluded, here and for the line FMT-DOC-020 adds: the element in question starts on the line on which a start tag that spans lines ends, as written or after the formatter joined the content and the end tag of that start tag's element onto that line, and the element of that start tag has to be rebuilt, after such a join a second time, because laying out an element nested in it put its content on several lines, as a `<summary>` written on one line does. The enclosing element is then rebuilt after the lines that depend on its last start-tag line, and those lines keep the indentation that line had before.

Why: The end tag stands under its start tag, and the first line keeps its place next to the second. An author who indents a list item writes its lines that way. An end tag that moves leaves the deeper indentation of the content behind; indenting the lines of an element behind it as that content would put its end tag under nothing. The excluded case is rare, and only white space differs in it; covering it would mean predicting, while a nested element is laid out, how a later step rebuilds the element around it.

Example — the end tag alone moves, the content and the end tag move, and the content moves while the end tag has a line of its own:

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
    /// </remarks>
    int A;
}
```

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
    /// </remarks>
    int A;
}
```

Two start tags on one line, text in front of the start tag, and a start tag that spans lines:

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    ///   <item><description>First line.
    ///   Second line.</description></item>
    ///   See <note>First line.
    ///   Second line.</note>
    ///   <note
    ///      type="tip">First line.
    ///   Second line.</note>
    /// </remarks>
    int A;
}
```

```csharp
class C
{
    /// <summary>
    /// Gets the value.
    /// </summary>
    /// <remarks>
    ///   <item>
    ///   <description>
    ///   First line.
    ///   Second line.
    ///   </description>
    ///   </item>
    ///   See <note>
    ///   First line.
    ///   Second line.
    ///   </note>
    ///   <note
    ///      type="tip">
    ///   First line.
    ///   Second line.
    ///   </note>
    /// </remarks>
    int A;
}
```

An indented summary, and, on the other side, an end tag that is indented differently from its start tag in an element that is not rebuilt:

```csharp
class C
{
    ///   <summary>Gets the value.</summary>
    ///   <remarks>
    ///   First line.
    /// </remarks>
    int A;
}
```

```csharp
class C
{
    ///   <summary>
    ///   Gets the value.
    ///   </summary>
    ///   <remarks>
    ///   First line.
    /// </remarks>
    int A;
}
```

A start tag on a line that an end tag moves to — the lines of the second `<note>` take the indentation the line has once `</note>` stands at its start, not that of `Second line.`:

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

### FMT-DOC-020 — An element directly behind another one starts its own line when one of the two spans lines

When an XML element starts on the line on which the element directly before it ends, with nothing but white space between the two, and at least one of the two stands on several lines once it is laid out, the formatter MUST start a new `///` line in front of the element and MUST remove the white space between the two. An element stands on several lines when it ends on a later line than the one on which its start tag begins, so an element whose start tag alone spans lines counts as well. When each of the two stands on one line once it is laid out, both MUST stay on their line, also when one of them was written on several lines and is collapsed onto one (FMT-DOC-009).

This holds at the top level of the comment and for elements nested in another element, an inline element included. Each element is judged against the one directly before it. An element that consists of one tag, such as `<br/>`, `<hr/>`, or `<include/>`, counts like every other element, in front and behind; its tag is its start tag.

An inline element (FMT-DOC-017) counts as text, with an end tag or without one: it keeps its place behind another element, and an element behind it stays on its line, whichever of the two spans lines. Everything else that is not white space between the two elements — text, an XML comment, a CDATA section, or a character reference, one that stands for white space such as `&#32;` included — keeps the element on its line as well. An element inside a `<code>` element stays as written (FMT-DOC-018), and a comment that FMT-DOC-003 or FMT-DOC-013 leaves as written is not covered.

The new line starts as FMT-DOC-011 states for a line a rebuild adds, and MUST take the indentation of the line on which the start tag of the element before it begins, as that line is laid out (FMT-DOC-019), wherever that element ends. Text behind the moved element stays on the line on which that element ends.

Why: Elements beside each other are parts of the same kind, such as the items of a list or the parameters of a method. Once one of them takes several lines, an element that starts behind another one is easy to miss, and its tags do not stand under each other. Two short elements on one line, such as a term and its description, read as one entry, so the author's line stays; whether two such elements at the top level share a line is reported by RH8304 (RH8304-001) and not decided by the formatter. The elements are judged as they are laid out, so the result does not depend on how an element was written that ends up on one line, and a summary written on one line, which spans three lines afterwards, needs no second run (FMT-PIPE-004). An inline element marks words of a sentence, and an element behind words stays on their line. The indentation comes from the start tag in front, so the two start tags stand under each other also where the element in front ends on a line that is indented differently.

Example — in a list, the second item starts behind the end tag of the first, and both span lines; `<term>` and `<description>` are on one line each and stay together:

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

At the top level — only the element in front spans lines, as written or, as the summary of `A`, only once it is laid out; `<remarks>` and `<example>` are on one line each and stay together:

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

Only the element behind spans lines, and several elements on one line, of which the start tag of `<note>` spans lines:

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

An element that is collapsed onto one line, in front and behind, and, on the other side, `<term>` in block form, which keeps its three lines:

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

Elements that consist of one tag, in front and behind; on the last line, each element is on one line, so all stay:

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

An inline element in front, also one without an end tag — the element behind it is laid out where it stands:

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

A tag in another casing is neither a `<summary>` nor an inline element — `<Summary>` stands on one line, so `<remarks>` stays behind it, and `<para>` starts its own line behind `<B>`:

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

Two elements nested in an inline element are separated, while the tags of the inline element stay where they are:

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

The element in front ends on a line that is indented differently from the one on which it begins — its end tag has another indentation, or its start tag spans lines:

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

The other side — text or an XML comment between the elements, an inline element behind another one, and elements inside `<code>`:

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

is left unchanged.
