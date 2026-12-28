# Shared — Element documentation

| | |
|---|---|
| ID prefix | SHARED-DOC |
| Status | Active |
| Code owners | `SplitElementDocumentationAnalyzerBase`, `DocumentationAnalysisUtilities`, `DirectDocumentationSyntaxChecker`, `XmlDocumentationExpander`, `DocumentationText`, `PartialTypeDocumentation`, `ExtensionDocumentation`, `AnalysisContextExtensions`, `DocumentationCommentCodeFixUtilities` |
| Uses | FMT-DOC-013, RH8030-001, RH8031-001, RH8101-001, RH8107-003, RH8202-001, RH8203-001, RH8204-001, RH8309-001, SHARED-COMMENT-001, SHARED-DIAG-001, SHARED-DIAG-004, SHARED-DIAG-006, SHARED-DIAG-013, SHARED-FIX-002, SHARED-FIX-003, SHARED-FIX-006, SHARED-ORDER-002, SHARED-ORDER-006, SHARED-ORDER-009 |

This spec covers the rules that require one kind of element to be documented. It defines which declarations such a rule checks, the private and non-private groups that split each kind between two rules, the declarations it exempts, and when a declaration counts as documented. It also defines what every documentation rule relies on: which documentation comments belong to a declaration, when a summary has text, when the parameters and type parameters of an element count as documented, whose documentation comment a part of a partial member is judged by, how a partial type is judged as a whole, which spelling of a tag name counts, what documentation with malformed XML counts for, and in which documentation modes documentation rules run. For the rules that check the descriptions of parameters, type parameters, and return values, it defines when such a description has text, how the descriptions are paired with the parameters, which of them count the `value` of a setter, and when a description lacks a name. For the rules that check the elements a declaration's documentation holds, it defines which declarations they check. For the code fixes that remove, unwrap, or reorder documentation elements, it defines when an element has an end tag of its own and withholds them for one that has none; for those that remove or unwrap an element, it withholds them for one with a tag that the parser had to repair; for the code fixes that remove an element, it defines which lines go with it. For the rules and the formatter requirements that recognize an element by its tag and refer to it, it defines when an element is in an XML namespace and therefore no documentation element. Each rule that uses this spec states which element kind it checks, which group, and where its diagnostic is located.

## Non-goals

- Which element kind and which group a rule checks, and where its diagnostic is located — each rule's spec.
- Which `<summary>` elements are checked for text, and where that diagnostic is located — RH8030 and RH8031; whether `<inheritdoc>` is used where nothing is inherited — RH8203.
- Which parameters and type parameters a rule checks, and where its diagnostic is located — RH8032, RH8033, RH8101 to RH8104, and RH8108 to RH8111; the documentation of return values — RH8105 to RH8107.
- The content, order, and layout of a documentation comment — RH8301 to RH8310, apart from which comments they judge (SHARED-DOC-004) and the elements for which their code fixes are withheld (SHARED-DOC-017, SHARED-DOC-029).

## Requirements

### SHARED-DOC-001 — Every declaration of the rule's element kind is checked

A rule MUST check the declarations of the element kind it names wherever they are declared — in a namespace, at file level, or nested in a class, struct, interface, record, record struct, union, enum, or extension block — and MUST decide each declaration on its own: whether a containing declaration is documented MUST NOT change whether a nested one is reported.

This requirement covers an element with a single declaration and each part of a method, property, indexer, event, or constructor declared in a defining and an implementing part, which is a declaration of its own here and is judged as SHARED-DOC-022 specifies. A type declared in several parts with the `partial` modifier is one declaration here and is judged as SHARED-DOC-026 specifies.

Why: Each element has its own entry in the generated documentation and its own tooltip in the editor. A documented container says nothing about what a nested element is for, and an undocumented container is reported by its own rule.

Example — RH8001:

```csharp
public class {|RH8001:Outer|}
{
    public class {|RH8001:Inner|}
    {
    }
}

/// <summary>
/// Documented
/// </summary>
public class Documented
{
    public class {|RH8001:Nested|}
    {
    }
}
```

Example — RH8020, in the body of a union:

```csharp
/// <summary>
/// Holder
/// </summary>
public union Holder(int, string)
{
    public int {|RH8020:Count|}() => 0;
}

public union {|RH8035:Shape|}(int, string)
{
    public int {|RH8020:Sides|}() => 0;
}
```

### SHARED-DOC-002 — Private and non-private groups

A declaration MUST belong to exactly one of two groups, decided by its own kind and modifiers and the kind of declaration that directly contains it:

- the private group, when it is a static constructor — a constructor declaration whose modifiers include `static` — whichever kind of declaration contains it and whichever other modifiers it has;
- the private group, when its modifiers include `private` and none of `public`, `internal`, `protected`, and `file`, or when it has none of these five modifiers and is declared directly in a class, struct, record, record struct, union, or extension block;
- the non-private group otherwise — including a `private protected` declaration, a `file` type, and a declaration without any of these five modifiers in a namespace, at file level, or in an interface.

The accessibility of the containing declarations MUST NOT change the group.

The modifiers of a type declared in several parts are the modifiers of all its parts together (SHARED-DIAG-004), a part in generated code included, so every part belongs to the one group of the type, whichever part writes the access modifier.

Why: The split separates what other code can use from the implementation details of one type, so a project can require documentation for the first and decide separately about the second. A `private protected` element is visible to derived types, so other code builds on it. Without a modifier, C# makes an element declared in a class, struct, record, union, or extension block private, and one declared in a namespace or an interface internal or public. A partial type takes the accessibility that any of its parts declares, so a part that omits it says nothing about the type. A static constructor cannot state an accessibility, in an interface as little as in a class, and no code can call it: it is always an implementation detail of the type that declares it, so the accessibility that other members of that type have by default says nothing about it. The group is decided from the declaration as written, so a nested element keeps its rule when its container's accessibility changes.

Example — RH8001, which checks the non-private group:

```csharp
class {|RH8001:TopLevel|}
{
}

file class {|RH8001:FileLocal|}
{
}

/// <summary>
/// Outer
/// </summary>
public class Outer
{
    private protected class {|RH8001:Shared|}
    {
    }

    private class Hidden
    {
        public class {|RH8001:Visible|}
        {
        }
    }
}

/// <summary>
/// Contract
/// </summary>
public interface I
{
    class {|RH8001:Nested|}
    {
    }
}
```

Example — RH8002, which checks the private group:

```csharp
/// <summary>
/// Outer
/// </summary>
public class Outer
{
    private class {|RH8002:Explicit|}
    {
    }

    class {|RH8002:Implicit|}
    {
    }

    private protected class Shared
    {
    }

    protected class Derived
    {
    }
}

/// <summary>
/// Value
/// </summary>
public struct S
{
    class {|RH8002:InStruct|}
    {
    }
}
```

Example — RH8001 and RH8002, on partial types; the second part of `Visible` and the first part of `Shown` write no access modifier, but the types are in the non-private group, and each type is reported once (SHARED-DOC-026):

```csharp
/// <summary>
/// Outer
/// </summary>
public class Outer
{
    public partial class {|RH8001:Visible|}
    {
    }

    partial class Visible
    {
    }

    partial class {|RH8001:Shown|}
    {
    }

    internal partial class Shown
    {
    }

    partial class {|RH8002:Hidden|}
    {
    }

    private partial class Hidden
    {
    }
}
```

Example — RH8021, which checks the methods of the private group:

```csharp
/// <summary>
/// Extensions
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Text values
    /// </summary>
    /// <param name="value">Value</param>
    extension(string value)
    {
        int {|RH8021:Implicit|}() => 0;

        private int {|RH8021:Explicit|}() => 0;

        public int Visible() => 0;

        internal int Assembly() => 0;
    }
}
```

Example — RH8021 and RH8036, which check the private group, in the body of a union:

```csharp
/// <summary>
/// Holder
/// </summary>
public union Holder(int, string)
{
    int {|RH8021:Implicit|}() => 0;

    private int {|RH8021:Explicit|}() => 0;

    public int Visible() => 0;

    union {|RH8036:Nested|}(int, long);
}
```

Example — RH8018, which checks the constructors of the private group, and RH8020, which checks the methods of the non-private group. The static constructor of an interface is in the private group, while a static method without an access modifier next to it is in the non-private group:

```csharp
/// <summary>
/// Contract
/// </summary>
public interface I
{
    static {|RH8018:I|}()
    {
    }

    static void {|RH8020:Run|}()
    {
    }
}
```

### SHARED-DOC-003 — An enum member belongs to the group of its enum

An enum member MUST belong to the group that SHARED-DOC-002 decides for the enum that declares it.

Why: An enum member cannot carry an access modifier; it is visible wherever its enum is, so the enum's group is the member's group.

Example — RH8013, which checks the members of enums in the non-private group:

```csharp
public enum Visible
{
    {|RH8013:First|},
}

/// <summary>
/// Outer
/// </summary>
public class Outer
{
    enum Hidden
    {
        Second,
    }
}
```

Example — RH8014, which checks the members of enums in the private group:

```csharp
/// <summary>
/// Outer
/// </summary>
public class Outer
{
    enum Hidden
    {
        {|RH8014:Second|},
    }

    protected enum Visible
    {
        First,
    }
}
```

### SHARED-DOC-004 — The documentation comments of a declaration precede it

The documentation comments of a declaration MUST be the `///` and `/** */` comments in its leading trivia, which comes before the declaration's first token — its first attribute list, modifier, keyword, or name — and which document the declaration as SHARED-COMMENT-001 decides: when an ordinary comment or a preprocessor directive stands between two such comments, only the comments behind the last such separator document it. A `///` or `/** */` comment in front of that separator documents nothing: a documentation rule MUST NOT report an element of it, and its elements MUST NOT count for one. A documentation comment between an attribute list and the rest of the declaration MUST NOT belong to the declaration. Ordinary comments, preprocessor directives, and disabled text between the last documentation comment and the declaration MUST NOT separate them.

A `///` comment that starts behind code on its line, after the last token of the code in front of the declaration, MUST count as a documentation comment of that declaration, like a `///` comment that starts its own line in front of it. A rule about the layout of documentation comments, such as RH8301, RH8302, or RH8303, MUST judge such a comment as if it started its own line. A code fix that moves neither the declaration the comment documents nor the code the comment stands behind MUST leave the comment behind that code where it stands, except the RH8303 fix, which moves it onto a line of its own above the declaration. When the documentation mode of the syntax tree is `Parse` or `Diagnose`, a code fix that moves the declaration the comment documents, and not the code the comment stands behind, MUST carry the comment with the declaration, as SHARED-ORDER-002 states for the comments in a moved declaration's leading trivia; where the comment then starts is not covered by this requirement. A fix that cannot carry it, for example because a preprocessor directive between the comment and the declaration starts the code the fix moves, MUST NOT be offered (SHARED-FIX-003); the diagnostic is still reported. A member or accessor move that a fix makes within its list moves whole lines only, and the comment would need a line of its own at the new position, so such a move is not offered for a declaration whose comment stands behind code (SHARED-ORDER-009). When the documentation mode is `None`, the comment is an ordinary comment behind the code in front of it, not a documentation comment of the declaration: a code fix that moves the declaration MUST leave the comment behind that code, as it leaves a `//` comment behind code. A code fix that moves the code the comment stands behind is not covered by this requirement.

Why: The compiler attaches the documentation comments that precede a declaration, attributes included, and ignores one that follows an attribute list as misplaced. It also ignores one that an ordinary comment or a directive separates from a later one (CS1587), so such a comment is a remark that never reaches the generated documentation. A rule that read a different comment would disagree with the documentation the compiler generates. A `///` comment behind code is attached to the declaration below it as well — when documentation comments are parsed, the compiler places it in that declaration's leading trivia — and a reader takes it as the start of that declaration's documentation; judged by where it starts instead of by what it is, it would escape every layout rule while it is laid out worst. Moving it off the code line is the correction RH8303 names, because a blank line above a documentation comment needs the comment on a line of its own; any other fix that moved it while its declaration stays would change code its diagnostic is not about (SHARED-FIX-006). A fix that moves the declaration itself is about that declaration, and its documentation belongs to it: leaving the comment behind would detach the documentation from what it documents. A directive between the comment and the declaration can start the block a fix moves, as a `#region` directive starts the region block that RH7309 moves; such a fix cannot carry the comment, and moving the declaration without it would hand the documentation to whatever code follows, so the fix is withheld instead. When documentation comments are not parsed, the compiler attaches the comment to no declaration: it is ordinary trailing trivia of the code in front of it, like a `//` comment behind a closing brace, and it stays with that code.

Example — RH8001:

```csharp
using System;

/// <summary>
/// Before the attribute
/// </summary>
[Obsolete]
public class A
{
}

[Obsolete]
/// <summary>
/// After the attribute
/// </summary>
public class {|RH8001:B|}
{
}

/// <summary>
/// Before a directive
/// </summary>
#if DEBUG
#endif
public class C
{
}

/// <summary>
/// Before an ordinary comment
/// </summary>
// Ordinary comment
public class D
{
}
```

Example — RH8001, RH8020, and RH8107, where an ordinary comment or a directive stands between two documentation comments; only the later one counts, and only its elements are reported:

```csharp
/// <summary>
/// Dropped
/// </summary>
// Ordinary comment
/// <remarks>
/// Remarks
/// </remarks>
public class {|RH8001:E|}
{
    /// <remarks>
    /// Remarks
    /// </remarks>
    /// <returns>Dropped</returns>
    #region Methods

    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8107:<returns>Nothing</returns>|}
    public void Run()
    {
    }

    #endregion // Methods

    /// <inheritdoc/>
    /* Ordinary comment */
    /// <remarks>
    /// Remarks
    /// </remarks>
    public void {|RH8020:Stop|}()
    {
    }
}
```

Example — RH8026, where the comment behind `A` documents `B`:

```csharp
public class C
{
    public int {|RH8026:A|}; /// <summary>Value</summary>
    public int B;
}
```

Example — RH8302 and RH8303 judge the comment behind `A` as if it started its line:

```csharp
class C
{
    int A; {|RH8303:///|} <summary>
    /// B</summary>
{|RH8302:
|}    int B;
}
```

The RH8303 fix moves the comment onto a line of its own above `B`:

```csharp
class C
{
    int A; {|RH8303:///|} <summary>
    /// B</summary>
    int B;
}
```

```csharp
class C
{
    int A;

    /// <summary>
    /// B</summary>
    int B;
}
```

Example — RH7103, with the documentation mode `Parse` or `Diagnose`, where the comment behind `Run`'s closing brace documents `Create`:

```csharp
public class C
{
    public void Run()
    {
    } /// <summary>Creates</summary>
    public static void {|RH7103:Create|}()
    {
    }
}
```

is reported, and no code fix is offered. Moving `Create` would have to carry the comment as `Create`'s documentation, onto a line of its own at the new position, a line break the author did not write; leaving it behind `Run`'s closing brace would make it document `Run` (SHARED-ORDER-009).

With the documentation mode `None`, the same comment is an ordinary comment behind `Run`'s closing brace:

```csharp
public class C
{
    public void Run()
    {
    } /// <summary>Creates</summary>
    public static void {|RH7103:Create|}()
    {
    }
}
```

The fix moves `Create` in front of `Run`, and the comment stays behind `Run`'s closing brace, as `// Creates` would.

The same holds when a directive stands between the comment and the declaration and would travel with the declaration as well (SHARED-ORDER-006). With the documentation mode `Parse` or `Diagnose`,

```csharp
public class C
{
    public void Run()
    {
    } /// <summary>Creates</summary>
#if DEBUG
#endif
    public static void {|RH7103:Create|}()
    {
    }
}
```

is reported, and no code fix is offered.

### SHARED-DOC-005 — A top-level `<summary>` or `<inheritdoc>` documents the element

A declaration MUST count as documented exactly when its documentation has a `<summary>` or an `<inheritdoc>` element at its top level, that is, not nested inside another element; an empty element (`<summary/>`) counts. A declaration without documentation comments, and one whose documentation has neither element at its top level, MUST count as undocumented.

The documentation of a declaration is the content of its documentation comments, as SHARED-DOC-004 defines them, joined as SHARED-DOC-006 states, with the content that `<include>` elements bring in (SHARED-DOC-007). SHARED-DOC-024 states which tag names count, and SHARED-DOC-025 that malformed XML documents nothing. For a part of a partial member, the documentation is the one SHARED-DOC-022 gives that part, and for a partial type the one SHARED-DOC-026 states.

Why: The compiler builds one documentation for the element, and a reader sees that and nothing else, so a declaration is documented when that documentation says what it is. `<summary>` is the element every documentation tool shows, and `<inheritdoc>` takes the whole documentation, summary included, from the element it inherits from. Whether the summary also has text is a separate rule (RH8030). A `<summary>` nested in `<remarks>` or another element is not the element's summary, and other elements such as `<remarks>` alone do not give a reader the one-line description a tooltip shows.

Example — RH8001:

```csharp
/// <summary>
/// Documented
/// </summary>
public class A
{
}

/// <inheritdoc/>
public class B : A
{
}

/// <summary/>
public class C
{
}

/** <summary>Block comment</summary> */
public class D
{
}

public class {|RH8001:E|}
{
}

/// <remarks>
/// <summary>Nested</summary>
/// </remarks>
public class {|RH8001:F|}
{
}

/// Plain text
public class {|RH8001:G|}
{
}
```

### SHARED-DOC-006 — A later documentation comment counts too

When a declaration has more than one documentation comment, as SHARED-DOC-004 defines them, they are one documentation: a `<summary>` or an `<inheritdoc>` element at the top level of a later one MUST count as SHARED-DOC-005 specifies, like one in the first. When none of them has either element at its top level, the declaration MUST count as undocumented.

Why: The compiler joins documentation comments that are separated only by whitespace and line breaks into one documentation of the element, so a summary in the second comment is part of it.

Example — RH8001:

```csharp
/// <remarks>
/// Remarks
/// </remarks>

/// <summary>
/// Summary
/// </summary>
public class A
{
}

/// <remarks>
/// First
/// </remarks>

/// <remarks>
/// Second
/// </remarks>
public class {|RH8001:B|}
{
}
```

### SHARED-DOC-007 — An included documentation file counts

A `<summary>` or an `<inheritdoc>` element that an `<include>` element of the documentation brings in at the top level MUST count as SHARED-DOC-005 specifies. An `<include>` element whose file the compilation cannot resolve, or whose selected content has neither element at the top level, MUST NOT make the declaration documented.

This requirement covers an included file that is well-formed XML. The tag names in it are compared as SHARED-DOC-024 states.

Why: An `<include>` element is replaced by the selected content of the file when the compiler builds the documentation, so the summary in that file is the element's summary.

Example — RH8001, with a file `docs.xml` next to the source:

```xml
<doc>
    <members>
        <member name="A">
            <summary>From the file</summary>
        </member>
        <member name="B">
            <remarks>Only remarks</remarks>
        </member>
        <member name="U">
            <Summary>Another tag</Summary>
        </member>
    </members>
</doc>
```

```csharp
/// <include file='docs.xml' path='doc/members/member[@name="A"]/*'/>
public class A
{
}

/// <include file='docs.xml' path='doc/members/member[@name="U"]/*'/>
public class {|RH8001:U|}
{
}

/// <include file='docs.xml' path='doc/members/member[@name="B"]/*'/>
public class {|RH8001:B|}
{
}

/// <include file='missing.xml' path='doc/members/member[@name="A"]/*'/>
public class {|RH8001:C|}
{
}
```

### SHARED-DOC-008 — Documentation comments are not judged when documentation is not parsed

A rule whose subject is a documentation comment — its elements, its lines, or its position, as RH8001 to RH8310 judge them — MUST NOT report anything in a syntax tree whose documentation mode is `None`. It MUST check syntax trees whose documentation mode is `Parse` or `Diagnose`.

A documentation rule whose subject is not a documentation comment — an ordinary comment, such as RH8401 judges, the text of the file, such as RH8402 judges, or code, such as the attribute RH8501 judges — MUST check syntax trees in every documentation mode, `None` included.

Why: Without documentation parsing, a documentation comment is plain trivia whose elements cannot be identified, so every element would look undocumented. RH0002 reports that mode. Only documentation comments depend on the parsing: an ordinary comment written with documentation slashes, a copyright header, and the arguments of an attribute are text and syntax that every mode keeps, so a rule about them has the same subject whether documentation is parsed or not. Staying silent would switch such a rule off only because the project does not generate documentation.

Example — RH8001: with the documentation mode `None`,

```csharp
public class C
{
}
```

is not reported; with the mode `Parse` or `Diagnose`, it is reported on `C`.

Example — RH8501, which reads an attribute and no documentation comment: with the documentation mode `None`,

```csharp
using System.Diagnostics.CodeAnalysis;

class C
{
    [{|RH8501:SuppressMessage|}("Design", "CA1000")]
    void M()
    {
    }
}
```

is reported.

Example — RH8401, whose subject is an ordinary comment written with documentation slashes: with the documentation mode `None`,

```csharp
class C
{
    void M()
    {
        {|RH8401:///|} workaround
    }
}
```

is reported.

### SHARED-DOC-009 — Explicit interface implementations are not checked

A rule that requires the declarations of its element kind to be documented MUST NOT report a method, property, indexer, event, operator, or conversion operator declaration that explicitly implements an interface member — one whose name is qualified by the interface, such as `void IDisposable.Dispose()` — whatever its documentation and whichever type or interface declares it.

The exemption is from having to be documented only. An element that the documentation of such an implementation holds is judged by the rule that checks the element, so RH8030-001 reports a `<summary>` without text on it.

Why: An explicit implementation can only be reached through the interface, so the editor and the generated documentation lead the reader to the interface member it implements, and that member carries the description. A summary on the implementation would only repeat it, and it would drift when the interface member changes. That is no reason to pass over a summary that is written and says nothing.

Example — RH8021, which checks the methods of the private group:

```csharp
using System;

/// <summary>
/// Resource
/// </summary>
public class Resource : IDisposable
{
    void IDisposable.Dispose()
    {
    }

    void {|RH8021:Release|}()
    {
    }
}
```

Example — RH8020, which checks the methods of the non-private group:

```csharp
/// <summary>
/// Contract
/// </summary>
public interface IContract
{
    /// <summary>
    /// Runs the contract
    /// </summary>
    void Run();
}

/// <summary>
/// Derived contract
/// </summary>
public interface IDerived : IContract
{
    void IContract.Run()
    {
    }

    void {|RH8020:Stop|}();
}
```

### SHARED-DOC-010 — A summary without text

A `<summary>` element MUST count as without text exactly when nothing in its content counts as text, at any depth:

- **A character** counts as text unless it is white space, a format character (Unicode category Cf), such as a zero-width space (`&#x200B;`) or a soft hyphen (`&#xAD;`), or a control character (Unicode category Cc), such as `&#x7F;`. A character is a Unicode code point, so one that the compiler holds as a pair of UTF-16 units, such as `&#xE0001;`, has the category of the pair and not of its units. White space is every character that Unicode classifies as white space, a no-break space (`&#160;`) among them. Every other character counts, also one that shows nothing, such as U+3164 or U+2800. It makes no difference whether a character is written directly, as a character reference, or in a CDATA section.
- **The start of a line of the comment** — the `///` of a documentation comment, and the `*` or run of `*` that starts a line of a `/** */` comment after its leading white space — is part of the line break and does not count. Any other `*`, such as one after a space or in the middle of a line, is a character.
- **A `<paramref>` or `<typeparamref>` element** counts as text when one of its attributes has a value that holds a character that counts, such as `name="value"`. So does **a `<see>`, `<seealso>`, or `<a>` element** with such an attribute, such as `cref`, `langword`, or `href`, when nothing, not even white space, stands between its tags.
- **The value of an attribute** is judged as the compiler writes it, and in a `cref` value, whichever element has it, the prefix does not count: the first character and a colon behind it. The compiler writes `!:` in front of a name that it cannot bind, so `cref=""` becomes `cref="!:"` and holds no character that counts, neither where it is written nor where an included file has it, while `cref="Nope"` becomes `cref="!:Nope"` and does. A declaration of a prefix, such as `xmlns:x="urn:x"`, is an attribute like any other. An `xmlns` attribute with a value puts the element in an XML namespace, so it is one of the other elements below (SHARED-DOC-023), and an empty one holds no character.
- **An `<inheritdoc>` element** counts as text.
- **An `<include>` element** counts as text when what the compiler writes in its place does. Where the compiler brings nothing in, it writes an XML comment and may leave the element behind it; an `<include>` element that it leaves there counts as every other element does.
- **Every other element**, and a `<paramref>`, `<typeparamref>`, `<see>`, `<seealso>`, or `<a>` element that does not count for its attributes, counts as text when its own content does.
- **An XML comment and a processing instruction** do not count, whatever they hold.

The tag names are compared as SHARED-DOC-024 states, so `<SEE cref="A"/>` is one of the other elements, and so is a written `<Include>` element, although the compiler puts the content of the file in its place as well. The content that an `<include>` element brings in is judged as the compiler writes it, so what an `<Include>` element inside the file brings in counts like the rest of that content. An `<include>` element in documentation that SHARED-DOC-025 discards MUST be judged as if the XML outside the judged element were well-formed.

This requirement does not cover an `<include>` element inside an element whose own XML is malformed. Nor does it cover how these count:

- an `<include>` element that uses, in its tags or its content, a namespace prefix that is declared only outside it, such as `<include x:a="1" file='docs.xml' path='doc/empty/*'/>` in a `<summary xmlns:x="urn:x">`: its XML is well-formed only together with the XML around it;
- a `*` that starts a line of a `/** */` comment inside an `<include>` element that the compiler leaves in place, when the compiler keeps that `*` in what it writes, as it keeps one of the line start `**`: the compiler's output does not tell it from a `*` in the text.

Why: The summary is the one line the editor's tooltip and the generated documentation show for an element. A summary that shows nothing leaves the reader exactly where a missing summary would, while it looks as if the element were documented. Whether markup stands in it does not matter: an empty paragraph, an XML comment, or a character without a glyph gives the reader no more than a blank does. U+3164 is a letter and U+2800 a symbol to Unicode, so no category tells that they show nothing. A CDATA section is only another way to write characters, and the editor shows them. An element such as `<see cref="A"/>` or `<paramref name="value"/>` has no text of its own, but the editor writes the name it refers to in its place, and `<inheritdoc>` and `<include>` take the text from elsewhere. The editor writes that name for a `<see>` element, and the address for an `<a>` element, only when nothing stands between its tags; otherwise it shows what stands there. It writes the value of every attribute of such an element, that of a prefix declaration too. Of the `cref` value of a `<see>`, `<seealso>`, or `<a>` element it writes only what stands behind the prefix, so a reference to nothing leaves nothing to read. For a `<paramref>` or `<typeparamref>` element it writes the prefix as well, `!:` for `cref=""` and `T:` for `cref="T:"`; but a prefix alone names nothing, so it gives the reader no more than an empty tooltip does. The editor writes no attribute of any other element, such as the `src` of an `<img>`. A tag in another casing is no documentation tag for any other rule either, so it does not stand for text, whatever a tool makes of it.

Example — RH8030:

```csharp
/// {|RH8030:<summary></summary>|}
public class A
{
}

/// {|RH8030:<summary/>|}
public class B
{
}

/// {|RH8030:<summary>
/// </summary>|}
public class C
{
}

/// {|RH8030:<summary>&#32;</summary>|}
public class D
{
}

/**
 * {|RH8030:<summary>
 * </summary>|}
 */
public class E
{
}

/**
 ** {|RH8030:<summary>
 ** </summary>|}
 */
public class J
{
}

/** <summary> * </summary> */
public class K
{
}

/// {|RH8030:<summary>&#160;</summary>|}
public class F
{
}

/// <summary>
/// Text
/// </summary>
public class G
{
}

/**
 * <summary>
 * Text
 * </summary>
 */
public class H
{
}
```

Example — RH8030, on content without text and, below, content with text:

```csharp
/// {|RH8030:<summary><!-- later --></summary>|}
public class A
{
}

/// {|RH8030:<summary><para/></summary>|}
public class B
{
}

/// {|RH8030:<summary><c></c></summary>|}
public class C
{
}

/// {|RH8030:<summary><?pi ?></summary>|}
public class D
{
}

/// {|RH8030:<summary><see/></summary>|}
public class E
{
}

/// {|RH8030:<summary>&#x200B;</summary>|}
public class F
{
}

/// {|RH8030:<summary>&#x7F;</summary>|}
public class G
{
}

/// {|RH8030:<summary><![CDATA[ ]]></summary>|}
public class H
{
}

/// {|RH8030:<summary>
/// <para>
/// <c>&#xAD;</c>
/// </para>
/// </summary>|}
public class O
{
}

/// {|RH8030:<summary><see langword=""/></summary>|}
public class P
{
}

/// {|RH8030:<summary><see cref="A"> </see></summary>|}
public class Q
{
}

/// {|RH8030:<summary><SEE cref="A"/></summary>|}
public class R
{
}

/// {|RH8030:<summary><a href="https://example.com"> </a></summary>|}
public class Y
{
}

/// {|RH8030:<summary><a/></summary>|}
public class Z
{
}

/// {|RH8030:<summary><img src="a.png"/></summary>|}
public class AA
{
}

/// {|RH8030:<summary><Inheritdoc cref="A"/></summary>|}
public class AB
{
}

/// {|RH8030:<summary>&#xE0001;</summary>|}
public class AC
{
}

/// {|RH8030:<summary><see cref=""/></summary>|}
public class AF
{
}

/// {|RH8030:<summary><see cref="T:"/></summary>|}
public class AG
{
}

/// {|RH8030:<summary><see xmlns="urn:x"/></summary>|}
public class AH
{
}

/// {|RH8030:<summary><see xmlns=""/></summary>|}
public class AI
{
}
```

```csharp
/// <summary><![CDATA[Reads a < b]]></summary>
public class I
{
}

/// <summary><c>Text</c></summary>
public class J
{
}

/// <summary><see cref="J"/></summary>
public class K
{
}

/// <summary><see langword="null"/></summary>
public class L
{
}

/// <summary><inheritdoc cref="J"/></summary>
public class M
{
}

/// <summary>&#x3164;</summary>
public class N
{
}

/// <summary><para><see cref="J"></see></para></summary>
public class S
{
}

/// <summary><see cref="J">Text</see></summary>
public class T
{
}

/// <summary><seealso href="https://example.com"/></summary>
public class U
{
}

/// <summary><typeparamref name="TItem"/></summary>
/// <typeparam name="TItem">Item</typeparam>
public class V<TItem>
{
}

/// <summary><SEE>Text</SEE></summary>
public class W
{
}

/// <summary><a href="https://example.com"/></summary>
public class X
{
}

/// <summary><a href="https://example.com">Manual</a></summary>
public class AD
{
}

/// <summary>&#x1F600;</summary>
public class AE
{
}

/// <summary><see cref="Nope"/></summary>
public class AJ
{
}

/// <summary><see xmlns:x="urn:x"/></summary>
public class AK
{
}
```

Example — RH8030, with a file `docs.xml` next to the source:

```xml
<doc>
    <words><c>From the file</c></words>
    <empty><para/></empty>
    <inner><Include file='docs.xml' path='doc/words/*'/></inner>
    <nothing><see cref=""/></nothing>
    <unresolved><see cref="Nope"/></unresolved>
    <prefix><see xmlns:x="urn:x"/></prefix>
</doc>
```

```csharp
/// <summary><include file='docs.xml' path='doc/words/*'/></summary>
public class A
{
}

/// {|RH8030:<summary><include file='docs.xml' path='doc/empty/*'/></summary>|}
public class B
{
}

/// {|RH8030:<summary><include file='missing.xml' path='doc/words/*'/></summary>|}
public class C
{
}

/// <summary><include file='missing.xml' path='doc/words/*'>Text</include></summary>
public class D
{
}

/// {|RH8030:<summary><Include file='docs.xml' path='doc/words/*'/></summary>|}
public class E
{
}

/// <summary><include file='docs.xml' path='doc/inner/*'/></summary>
public class F
{
}

/// {|RH8030:<summary><include file='docs.xml' path='doc/nothing/*'/></summary>|}
public class G
{
}

/// <summary><include file='docs.xml' path='doc/unresolved/*'/></summary>
public class H
{
}

/// <summary><include file='docs.xml' path='doc/prefix/*'/></summary>
public class I
{
}
```

### SHARED-DOC-011 — Parameters are checked only on documentation without `<inheritdoc>`

A rule that requires each parameter or type parameter of an element to be documented MUST NOT report any of them when the element's declaration has no documentation comment, as SHARED-DOC-004 defines its documentation comments. It MUST NOT report any of them either when the element's documentation has an `<inheritdoc>` element at its top level, whether in its first documentation comment, in a later one, in the content that an `<include>` element brings in, or, for an extension declaration, in the documentation it shares as SHARED-DOC-013 specifies. For a part of a partial member, the documentation is the one SHARED-DOC-022 gives that part, and for the type parameters of a partial type the one SHARED-DOC-026 states. An element that SHARED-DOC-024 does not count as `<inheritdoc>`, and an `<inheritdoc>` element in documentation that SHARED-DOC-025 discards, MUST NOT exempt a parameter; a declaration whose documentation is discarded still has a documentation comment, so its parameters are reported.

Why: An element without documentation is reported by the rule that requires its summary, and one diagnostic there says more than one on every parameter. `<inheritdoc>` takes the descriptions of the parameters from the element it inherits from, together with the rest of the documentation.

Example — RH8032:

```csharp
/// <summary>
/// Extensions
/// </summary>
public static class Extensions
{
    extension(string value)
    {
    }

    /// <inheritdoc/>
    extension(int value)
    {
    }

    /// <remarks>
    /// Remarks
    /// </remarks>

    /// <inheritdoc/>
    extension(byte value)
    {
    }

    /// <summary>
    /// Long values
    /// </summary>
    extension(long {|RH8032:value|})
    {
    }

    /// <INHERITDOC/>
    /// <summary>
    /// Characters
    /// </summary>
    extension(char {|RH8032:value|})
    {
    }

    /// <inheritdoc/>
    // Ordinary comment
    /// <summary>
    /// Single values
    /// </summary>
    extension(float {|RH8032:value|})
    {
    }

    /// <inheritdoc/>
    /// <remarks>
    /// a & b
    /// </remarks>
    extension(double {|RH8032:value|})
    {
    }
}
```

Example — RH8032, with a file `docs.xml` next to the source:

```xml
<doc>
    <members>
        <member name="I">
            <inheritdoc/>
        </member>
    </members>
</doc>
```

```csharp
/// <summary>
/// Extensions
/// </summary>
public static class Extensions
{
    /// <include file='docs.xml' path='doc/members/member[@name="I"]/*'/>
    extension(float value)
    {
    }
}
```

### SHARED-DOC-012 — A parameter is documented by a top-level element with its name

A parameter MUST count as documented when the element's documentation has a `<param>` element at its top level whose `name` attribute equals the parameter's name, compared character by character and case-sensitively; a type parameter MUST count as documented when it has such a `<typeparam>` element. The tag names are compared as SHARED-DOC-024 states, in an included file as well, so neither `<PARAM name="value">` nor a `<param>` element in an XML namespace documents a parameter. The parameter's name is the value of its identifier: without the `@` of a verbatim identifier, with a Unicode escape sequence decoded, and with format characters (Unicode category Cf) removed. So `name="class"` documents `@class` and `name="@class"` does not, and `name="a"` documents a parameter declared as `\u0061`.

The value of the `name` attribute is its text with character references decoded, and nothing else is done to it: a value with white space in front of or behind the name, with a Unicode escape sequence such as `\u0061`, or with a format character differs from the name and MUST NOT count, although the compiler accepts it. The attribute name MUST be matched case-sensitively, as SHARED-DOC-016 matches it.

The element MUST count whether it is in the first documentation comment, in a later one, in the content that an `<include>` element brings in, or, for an extension declaration, in the documentation it shares as SHARED-DOC-013 specifies, and whether or not it has text. An element nested inside another element, and one whose `name` differs from the parameter's name, MUST NOT count. For a part of a partial member, the documentation is the one SHARED-DOC-022 gives that part, and for the type parameters of a partial type the one SHARED-DOC-026 states. Documentation that SHARED-DOC-025 discards documents no parameter.

This requirement covers a parameter or type parameter with a name. An included file is covered when it is well-formed XML.

Why: The compiler and documentation tools pair a `<param>` or `<typeparam>` with the parameter whose name it carries, and that name is the identifier's value, without the `@` that only lets a keyword be used as a name, with its escape sequences decoded, and with its format characters removed, as C# does when it compares identifiers. One with a different name, or one inside `<remarks>` or another element, describes nothing that the tooltip shows for the parameter. The compiler also accepts a `name` attribute with an escape sequence, a format character, or white space around the name, but it writes the value unchanged into the documentation, and the editor then finds no description for the parameter; no other documentation rule would point that out. The compiler and the editor accept `<PARAM>` too, but a tag name counts only in one spelling, as for every other documentation element. Whether the description has text is a separate rule.

Example — RH8032 and RH8033:

```csharp
using System.Collections.Generic;

/// <summary>
/// Extensions
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Text values
    /// </summary>
    /// <param name="value">Value</param>
    extension(string value)
    {
    }

    /// <summary>
    /// Integer values
    /// </summary>
    /// <param name="Value">Value</param>
    extension(int {|RH8032:value|})
    {
    }

    /// <summary>
    /// Long values
    /// </summary>
    /// <remarks>
    /// <param name="value">Value</param>
    /// </remarks>
    extension(long {|RH8032:value|})
    {
    }

    /// <remarks>
    /// Remarks
    /// </remarks>

    /// <summary>
    /// Lists
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="values">Values</param>
    extension<T>(List<T> values)
    {
    }

    /// <summary>
    /// Pairs
    /// </summary>
    /// <typeparam name="TKey">Key</typeparam>
    /// <param name="pairs">Pairs</param>
    extension<TKey, {|RH8033:TValue|}>(Dictionary<TKey, TValue> pairs)
    {
    }

    /// <summary>
    /// Bytes
    /// </summary>
    /// <param name="class">Value</param>
    extension(byte @class)
    {
    }

    /// <summary>
    /// Characters
    /// </summary>
    /// <param name="@class">Value</param>
    extension(char {|RH8032:@class|})
    {
    }

    /// <summary>
    /// Arrays
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="items">Items</param>
    extension<@T>(T[] items)
    {
    }

    /// <summary>
    /// Sets
    /// </summary>
    /// <typeparam name="@T">Element</typeparam>
    /// <param name="items">Items</param>
    extension<{|RH8033:@T|}>(HashSet<T> items)
    {
    }

    /// <summary>
    /// Unsigned values
    /// </summary>
    /// <param name="a">Value</param>
    extension(ushort \u0061)
    {
    }

    /// <summary>
    /// Queues
    /// </summary>
    /// <typeparam name="U">Element</typeparam>
    /// <param name="queue">Queue</param>
    extension<\u0055>(Queue<U> queue)
    {
    }
}
```

Example — RH8101 and RH8108, on tag names that do not count:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <PARAM name="value">Value</PARAM>
    public void Casing(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Runs
    /// </summary>
    /// <x:param xmlns:x="urn:x" name="value">Value</x:param>
    public void Prefix(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Runs
    /// </summary>
    /// <param xmlns="urn:x" name="value">Value</param>
    public void Namespace(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Runs
    /// </summary>
    /// <TYPEPARAM name="T">Element</TYPEPARAM>
    public void Generic<{|RH8108:T|}>()
    {
    }
}
```

Example — RH8101, on the value of the `name` attribute; `&#101;` is the character `e`:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <param name=" value ">Value</param>
    public void Spaces(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="va&#x200B;lue">Value</param>
    public void FormatCharacter(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="v\u0061lue">Value</param>
    public void Escape(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="value x">Value</param>
    public void TwoWords(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Runs
    /// </summary>
    /// <param Name="value">Value</param>
    public void AttributeCasing(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="valu&#101;">Value</param>
    public void CharacterReference(int value)
    {
    }
}
```

Example — RH8032 and RH8033, with a file `docs.xml` next to the source:

```xml
<doc>
    <members>
        <member name="A">
            <summary>From the file</summary>
            <typeparam name="T">Element</typeparam>
            <param name="values">Values</param>
        </member>
    </members>
</doc>
```

```csharp
using System.Collections.Generic;

/// <summary>
/// Extensions
/// </summary>
public static class Extensions
{
    /// <include file='docs.xml' path='doc/members/member[@name="A"]/*'/>
    extension<T>(IEnumerable<T> values)
    {
    }
}
```

### SHARED-DOC-013 — Merged extension declarations share their documentation

Extension declarations that the compiler merges into one extension — it gives them one documentation ID and writes one documentation entry that joins their documentation comments — MUST share that documentation, and SHARED-DOC-011, SHARED-DOC-012, and RH8031-001 MUST read it for each of them. Extension declarations that the compiler does not merge MUST NOT share their documentation.

The compiler merges the extension declarations of one static class, whether they are in one declaration of the class or in several partial declarations of it, in one file or in several, whose parameter and type parameters it treats as the same: the same type, so that `string` and `System.String` merge while `string` and `string?` do not, and tuple types merge only with the same element names; the same parameter name; the same `ref`, `in`, `ref readonly`, and `scoped` modifiers; the same attributes with the same arguments on the parameter and on each type parameter; and the same type-parameter names with the same constraints, in any order.

When the documentation of one of the merged declarations is discarded as SHARED-DOC-025 states, only that declaration MUST count as undocumented; the others share what is written on the rest of them.

Why: A reader sees the one documentation entry the compiler writes for the merged extension, so a `<param>` written on any of its declarations documents the parameter of all of them. A malformed comment on one declaration makes the compiler discard the whole entry, but only that comment has to change, so only its declaration is reported for it. Following the compiler's own grouping keeps the rule from disagreeing with the generated documentation for any of the ways two declarations can differ.

Example — RH8032:

```csharp
#nullable enable

/// <summary>
/// Extensions
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Text values
    /// </summary>
    extension(string value)
    {
    }

    /// <summary>
    /// More text values
    /// </summary>
    /// <param name="value">Value</param>
    extension(string value)
    {
    }

    /// <summary>
    /// Nullable text values
    /// </summary>
    extension(string? {|RH8032:value|})
    {
    }

    /// <summary>
    /// Integer values
    /// </summary>
    /// <param name="value">Value</param>
    extension(int value)
    {
    }

    /// <summary>
    /// More integer values
    /// </summary>
    extension(int {|RH8032:other|})
    {
    }

    /// <summary>
    /// Long values
    /// </summary>
    extension(long value)
    {
    }

    /// <inheritdoc/>
    extension(long value)
    {
    }

    /// <summary>
    /// Characters
    /// </summary>
    /// <param name="value">Value</param>
    extension(char value)
    {
    }

    /// <summary>
    /// More characters
    /// </summary>
    extension(System.Char value)
    {
    }

    /// <summary>
    /// Pairs
    /// </summary>
    /// <param name="pair">Pair</param>
    extension((int A, int B) pair)
    {
    }

    /// <summary>
    /// Other pairs
    /// </summary>
    extension((int C, int D) {|RH8032:pair|})
    {
    }

    /// <summary>
    /// Read-only references
    /// </summary>
    /// <param name="number">Number</param>
    extension(in double number)
    {
    }

    /// <summary>
    /// Writable references
    /// </summary>
    extension(ref double {|RH8032:number|})
    {
    }
}
```

Example — RH8032 and RH8033:

```csharp
using System;
using System.Collections.Generic;

/// <summary>
/// Marks a declaration
/// </summary>
[AttributeUsage(AttributeTargets.All)]
public sealed class MarkAttribute : Attribute
{
    /// <summary>
    /// Creates the attribute
    /// </summary>
    /// <param name="value">Value</param>
    public MarkAttribute(int value)
    {
    }
}

/// <summary>
/// Extensions
/// </summary>
public static partial class Extensions
{
    /// <summary>
    /// Lists
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="values">Values</param>
    extension<T>(List<T> values)
    {
    }

    /// <summary>
    /// More lists
    /// </summary>
    extension<T>(List<T> values)
    {
    }

    /// <summary>
    /// Arrays
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="values">Values</param>
    extension<T>(T[] values)
    {
    }

    /// <summary>
    /// More arrays
    /// </summary>
    /// <param name="values">Values</param>
    extension<{|RH8033:U|}>(U[] values)
    {
    }

    /// <summary>
    /// Sequences
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="items">Items</param>
    extension<T>(IEnumerable<T> items) where T : IComparable, IDisposable
    {
    }

    /// <summary>
    /// More sequences
    /// </summary>
    extension<T>(IEnumerable<T> items) where T : IDisposable, IComparable
    {
    }

    /// <summary>
    /// Sets of references
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="items">Items</param>
    extension<T>(ISet<T> items) where T : class
    {
    }

    /// <summary>
    /// Sets of values
    /// </summary>
    /// <param name="items">Items</param>
    extension<{|RH8033:T|}>(ISet<T> items) where T : struct
    {
    }

    /// <summary>
    /// Read-only lists
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="items">Items</param>
    extension<T>(IList<T> items)
    {
    }

    /// <summary>
    /// Marked read-only lists
    /// </summary>
    /// <param name="items">Items</param>
    extension<[Mark(0)] {|RH8033:T|}>(IList<T> items)
    {
    }

    /// <summary>
    /// Spans
    /// </summary>
    /// <param name="span">Span</param>
    extension(ref Span<int> span)
    {
    }

    /// <summary>
    /// Scoped spans
    /// </summary>
    extension(scoped ref Span<int> {|RH8032:span|})
    {
    }

    /// <summary>
    /// Read-only references
    /// </summary>
    /// <param name="number">Number</param>
    extension(in decimal number)
    {
    }

    /// <summary>
    /// Read-only references, declared otherwise
    /// </summary>
    extension(ref readonly decimal {|RH8032:number|})
    {
    }

    /// <summary>
    /// Marked longs
    /// </summary>
    /// <param name="value">Value</param>
    extension([Mark(1)] long value)
    {
    }

    /// <summary>
    /// Longs marked otherwise
    /// </summary>
    extension([Mark(2)] long {|RH8032:value|})
    {
    }

    /// <summary>
    /// Marked integers
    /// </summary>
    /// <param name="value">Value</param>
    extension([Mark(1)] int value)
    {
    }

    /// <summary>
    /// More marked integers
    /// </summary>
    extension([Mark(1)] int value)
    {
    }

    /// <summary>
    /// Single values
    /// </summary>
    /// <param name="value">Value</param>
    extension(float value)
    {
    }
}

/// <summary>
/// More extensions
/// </summary>
public static partial class Extensions
{
    /// <summary>
    /// More single values
    /// </summary>
    extension(float value)
    {
    }
}
```

### SHARED-DOC-014 — A parameter, type-parameter, or return-value description without text

A `<param>`, `<typeparam>`, or `<returns>` element MUST count as without text exactly when a `<summary>` element with the same content counts as without text under SHARED-DOC-010, and as having text otherwise.

This requirement covers what SHARED-DOC-010 covers, applied to the content of the `<param>`, `<typeparam>`, or `<returns>` element.

Why: The description of a parameter, a type parameter, or a return value is what the editor's tooltip shows next to it, so a description of white space leaves the reader as uninformed as a missing one, the same way an empty summary does. Judging all of them by one definition keeps the rules that require text from disagreeing about the same content.

Example — RH8104, RH8106, and RH8111:

```csharp
/// <summary>
/// Container
/// </summary>
/// {|RH8111:<typeparam name="T"></typeparam>|}
public class C<T>
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8104:<param name="a"/>|}
    /// {|RH8104:<param name="b">&#32;</param>|}
    /// <param name="c">Value</param>
    /// {|RH8106:<returns>
    /// </returns>|}
    public int M(int a, int b, int c) => 0;

    /**
     * <summary>
     * Runs
     * </summary>
     * {|RH8104:<param name="a">
     * </param>|}
     * <returns>Value</returns>
     */
    public int N(int a) => 0;
}
```

Example — RH8104, RH8106, and RH8111, on markup with and without text:

```csharp
/// <summary>
/// Container
/// </summary>
/// {|RH8111:<typeparam name="T"><para/></typeparam>|}
/// <typeparam name="U"><see cref="string"/></typeparam>
public class C<T, U>
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8104:<param name="a"><!-- later --></param>|}
    /// <param name="b"><![CDATA[a < b]]></param>
    /// {|RH8106:<returns>&#x200B;</returns>|}
    public int M(int a, int b) => 0;

    /// <summary>
    /// Runs
    /// </summary>
    /// <returns><see langword="true"/></returns>
    public bool N() => true;
}
```

### SHARED-DOC-015 — Parameter descriptions follow the order of the parameters

A rule that checks whether the `<param>` elements of a declaration's documentation comment match the declaration's parameters, or its `<typeparam>` elements the declaration's type parameters, MUST pair the elements at the top level of the declaration's documentation comments, as SHARED-DOC-004 defines them, with the parameters by position, counted on from one comment to the next (SHARED-DOC-027): the first element with the first parameter, the second element with the second parameter, and so on, counting every element whether or not it has a name. It MUST report an element whose `name` attribute differs from the name of the parameter in the same position, compared as SHARED-DOC-012 compares a `name` attribute with a parameter's name, and an element whose position is after the last parameter. It MUST NOT report an element that has no `name` attribute or whose `name` attribute is empty or only white space, an element nested inside another element, or a parameter that has no element.

The parameters of a declaration are the ones its own parameter list declares, and its type parameters the ones its own type parameter list declares; for an extension block, the parameter is its receiver. A declaration without such a list has none, so every element with a name is after the last parameter and MUST be reported. This includes a part of a partial type whose parameter list another part carries, and a union, whose case types are types and not parameters. A parameter without a name — the receiver of `extension(string)`, or the `__arglist` of a parameter list — still takes its position, and every name differs from it, `__arglist` included.

The tag names are compared as SHARED-DOC-024 states. This requirement covers a `name` attribute whose value is empty, only white space, a C# identifier without a Unicode escape sequence or a format character in it, or `__arglist`. Whether the `value` of a `set` or `init` accessor is a parameter is specified by SHARED-DOC-021.

Why: Readers and documentation tools take the descriptions in the order they are written, and a reader who scans them against the signature attaches each description to the parameter in its position. A description that names no parameter in its position, or that comes after the last one, describes something the signature does not have there. That holds just the same when the signature has no parameters at all: the description documents something that does not exist. The compiler binds no element to a parameter without a name. A partial type's documentation is read part by part in its files, and the compiler warns about a `<param>` element on the part that does not carry the parameter list, and only there. An element without a name is reported by the rule that requires the name, and a parameter without a description by the rule that requires one, so neither is reported twice.

Example — RH8102 and RH8109:

```csharp
/// <summary>
/// Pair
/// </summary>
/// {|RH8109:<typeparam name="TSecond">Second</typeparam>|}
/// {|RH8109:<typeparam name="TFirst">First</typeparam>|}
public class Pair<TFirst, TSecond>
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="a">A</param>
    /// {|RH8102:<param name="c">C</param>|}
    public void M(int a, int b)
    {
    }

    /// <summary>
    /// Runs
    /// </summary>
    /// <param>Unnamed</param>
    /// <param name="b">B</param>
    /// {|RH8102:<param name="c">Extra</param>|}
    public void N(int a, int b)
    {
    }

    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="a">A</param>
    /// <remarks>
    /// <param name="z">Nested</param>
    /// </remarks>
    public void O(int a, int b)
    {
    }

    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="class">Class</param>
    /// {|RH8102:<param name="@event">Event</param>|}
    public void P(int @class, int @event)
    {
    }
}
```

Example — RH8102 and RH8109, on declarations without parameters or type parameters:

```csharp
/// <summary>
/// Service
/// </summary>
/// {|RH8102:<param name="z">Z</param>|}
/// {|RH8109:<typeparam name="T">T</typeparam>|}
public class Service
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8102:<param name="a">A</param>|}
    /// {|RH8109:<typeparam name="T">T</typeparam>|}
    public void Run()
    {
    }
}
```

Example — RH8102, on the parts of a partial type; only the first part carries the parameter list:

```csharp
/// <summary>
/// Point
/// </summary>
/// <param name="x">X</param>
public partial class Point(int x)
{
    public int X { get; } = x;
}

/// <remarks>
/// Second part
/// </remarks>
/// {|RH8102:<param name="x">X</param>|}
public partial class Point
{
}
```

Example — RH8102, on extension blocks with and without a named receiver:

```csharp
/// <summary>
/// Extensions
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Integer values
    /// </summary>
    /// <param name="value">Value</param>
    extension(int value)
    {
    }

    /// <summary>
    /// Text values
    /// </summary>
    /// {|RH8102:<param name="value">Value</param>|}
    extension(string)
    {
    }
}
```

Example — RH8102, on a parameter list that ends with `__arglist`:

```csharp
/// <summary>
/// Service
/// </summary>
public static class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="a">A</param>
    /// {|RH8102:<param name="__arglist">Arguments</param>|}
    public static void Run(int a, __arglist)
    {
    }
}
```

### SHARED-DOC-016 — A parameter description names its parameter

A rule that requires the `<param>` or `<typeparam>` elements of a declaration's documentation comments to name a parameter MUST report each such element at the top level of each comment, as SHARED-DOC-004 defines them, that has no `name` attribute or whose `name` attribute is empty or only white space. The attribute name MUST be matched case-sensitively, so an element that has only a `Name` attribute has no `name` attribute. An element nested inside another element MUST NOT be reported.

The tag names are compared as SHARED-DOC-024 states. This requirement covers a `name` attribute whose value is empty, only white space, or a C# identifier.

Why: The `name` attribute is the only link between a description and its parameter. Without it, the compiler and the documentation tools cannot pair the description with any parameter, so the tooltip shows nothing for the parameter, and the reader has to guess which one the text is about.

Example — RH8103 and RH8110:

```csharp
/// <summary>
/// Container
/// </summary>
/// {|RH8110:<typeparam>Element</typeparam>|}
public class C<T>
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8103:<param>First</param>|}
    /// {|RH8103:<param name="">Second</param>|}
    /// {|RH8103:<param name=" ">Third</param>|}
    /// {|RH8103:<param Name="d">Fourth</param>|}
    /// <param name="e">Fifth</param>
    /// <remarks>
    /// <param>Nested</param>
    /// </remarks>
    public void M(int a, int b, int c, int d, int e)
    {
    }
}
```

### SHARED-DOC-017 — An end tag with another name is no end tag of its own

An XML element of a documentation comment that is written with a start tag MUST count as having an end tag of its own only when the parser closes it with an end tag that carries the name of its start tag. Such an element without an end tag, and one that the parser closes with an end tag of another name — `<returns>` in `<remarks><returns>Nothing</remarks>`, which `</remarks>` closes — has no end tag of its own. The names MUST be compared as the compiler reads XML: exactly, prefix and local name, character by character, so `</Returns>` is no end tag of its own for `<returns>`. The code fixes of RH8107, RH8202, and RH8204 MUST NOT be offered for a reported element that has no end tag of its own, and the code fix of RH8309 MUST NOT be offered when any top-level element of the reported comment has no end tag of its own, whether or not the fix would move it; the diagnostic is still reported. An empty element, such as `<returns/>`, `<value/>`, or `<placeholder/>`, needs no end tag, and this requirement does not withhold a fix for it. SHARED-DOC-029 withholds the fixes of RH8107, RH8202, and RH8204 for an element with a tag of its own that the parser had to repair.

Why: An end tag with another name belongs to an element around the reported one, and an element without an end tag runs to the end of the comment. An empty element whose tag is complete ends at its `/>`, so removing it touches nothing else. Removing or unwrapping the reported element up to where the parser ends it would also remove the end tag of the element around it, or the documentation and the code that follow it. Moving the element up to where the parser ends it would carry an end tag of another name with it, or take the documentation and the declaration that follow it into the element. A comment with a top-level element that has no end tag of its own is incomplete documentation, which the author corrects by hand and the formatter does not lay out (FMT-DOC-013), so the RH8309 fix is withheld for it even when that element would keep its position. Documentation XML is read the way the compiler reads it, and XML names are case-sensitive.

Example — RH8107 reports the `<returns>` element of the `void` method, which `</remarks>` closes:

```csharp
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <remarks><returns>Nothing</remarks>
    public void Run()
    {
    }
}
```

and no code fix is offered.

Example — RH8107 reports the `<returns>` element, which `</Returns>` closes; the names differ in case, so the end tag is not its own:

```csharp
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <returns>Nothing</Returns>
    public void Run()
    {
    }
}
```

and no code fix is offered.

Example — RH8202 reports the `<value>` element, which has no end tag:

```csharp
public class C
{
    /// <summary>
    /// Gets the size
    /// </summary>
    /// <value>The size
    public int Size { get; }
}
```

and no code fix is offered.

Example — RH8204 reports the `<placeholder>` element, which has no end tag:

```csharp
/// <summary>C</summary>
public class C
{
    /// <remarks>Fast</remarks>
    /// <placeholder>Later text
    public void Run()
    {
    }
}
```

and no code fix is offered.

Example — RH8309 reports the `<summary>` element after `<returns>` in all three comments:

```csharp
class C
{
    /// <returns>R</returns>
    /// <summary>S
    int A() => 0;

    /// <returns>R</returns>
    /// <summary>
    /// S
    /// </summary>
    /// <param name="a">P
    int M(int a) => a;

    /// <returns>R</returns>
    /// <summary>
    /// S
    /// </summary>
    /// <seealso cref="C">X
    int N() => 0;
}
```

In the first comment, the reported element has no end tag; in the second, the `<param>` element, which the fix would move in front of `<returns>`, has none; in the third, the `<seealso>` element, which keeps its position, has none. No code fix is offered for any of them.

Example — an empty `<returns/>` element ends at its `/>`, so the RH8107 fix is offered and removes its line:

```csharp
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8107:<returns/>|}
    public void Run()
    {
    }
}
```

```csharp
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    public void Run()
    {
    }
}
```

### SHARED-DOC-018 — A removed element takes only the lines it owns

A code fix that removes a reported documentation element MUST remove the element. When the element occupies its lines alone — nothing but the documentation exterior (`///`, `*`) and white space before it on its first line, nothing but white space after it on its last line — the fix MUST remove those whole lines. Otherwise it MUST remove the element and the horizontal white space that separates it from the content it shares a line with, and keep that content. The code fixes of RH8107 and RH8202 remove their reported element this way.

The fix MUST remove no other element of the comment, reported or not, apart from one that lies inside the reported element and goes with it. Fix All removes every reported element whose fix is offered, as SHARED-FIX-002 specifies, also when several of them share a line or lie inside each other: the result is that of the single fixes applied one after another, so a line that held nothing but removed elements is removed as a whole. SHARED-DOC-028 states when the fix is withheld because of another comment in front of the declaration or of the character behind the element, and SHARED-DOC-029 when it is withheld because the parser had to repair one of the element's own tags.

Why: An element on its own lines leaves an empty `///` line if only the element is removed. Content that shares the line — a `<summary>` written on one line — belongs to the documentation and stays. Another reported element is content like any other until its own fix is applied: each has its own diagnostic, and a fix corrects what its diagnostic marks.

Example — the RH8107 fix:

```csharp
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8107:<returns>
    /// Nothing
    /// </returns>|}
    /// <param name="a">A</param>
    public void Run(int a)
    {
    }

    /// <summary>Runs</summary> {|RH8107:<returns>Nothing</returns>|}
    public void Run2()
    {
    }
}
```

```csharp
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="a">A</param>
    public void Run(int a)
    {
    }

    /// <summary>Runs</summary>
    public void Run2()
    {
    }
}
```

Example — several reported elements, for the RH8107 fix:

```csharp
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8107:<returns>First</returns>|} {|RH8107:<returns>Second</returns>|}
    public void Run()
    {
    }

    /// <summary>Stops</summary> {|RH8107:<returns>First</returns>|} {|RH8107:<returns>Second</returns>|}
    public void Stop()
    {
    }

    /// <summary>
    /// Pauses
    /// </summary>
    /// {|RH8107:<returns>Outer {|RH8107:<returns>Inner</returns>|}</returns>|}
    public void Pause()
    {
    }
}
```

The fix of the first element of `Run` leaves the line `/// <returns>Second</returns>`, the fix of the first element of `Stop` leaves `/// <summary>Stops</summary> <returns>Second</returns>`, and the fix of the inner element of `Pause` leaves `/// <returns>Outer</returns>`; what is left is still reported. The fix of the outer element of `Pause` removes the inner one with it. Fix All gives

```csharp
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    public void Run()
    {
    }

    /// <summary>Stops</summary>
    public void Stop()
    {
    }

    /// <summary>
    /// Pauses
    /// </summary>
    public void Pause()
    {
    }
}
```

### SHARED-DOC-019 — A union whose documentation holds a parameter element is not judged

A rule that uses this requirement, except RH8030, which judges such a union like any other declaration (RH8030-001), MUST NOT report anything for a union, written with the `union` keyword, when a documentation comment of one of its declarations — the one SHARED-DOC-004 defines, or a later one that SHARED-DOC-006 counts — holds a parameter element at any depth: neither the union, nor an element of its documentation, nor one of its type parameters. A parameter element is an element whose tag name, without a namespace prefix it may carry, is `param` or `paramref` in any letter case: `<param>`, `<Param>`, `<PARAMREF/>`, and `<x:param/>` are parameter elements. For a partial union declared in several parts, this holds for every part when the documentation of any one part holds such an element. This holds in every documentation mode in which the rule runs (SHARED-DOC-008), whatever else the documentation holds.

Independently of which elements the documentation holds, the rule MUST NOT fail with an exception on any union because the compiler's expansion of the union's documentation fails: when that expansion fails for a union, the rule reports nothing for that union — for a partial union, for none of its parts — as for a union with a parameter element. This covers content that only an `<include>` element brings in as well as any other documentation the compiler cannot expand for a union.

A declaration nested in the union's body is judged on its own, as SHARED-DOC-001 specifies.

Why: A union's case types have no names, so a parameter element on a union refers to nothing, and the input is rare: the compiler fails with CS1569 when it writes the documentation file of such a union, and when documentation comments are diagnosed (documentation mode `Diagnose`, the default), the compiler's own expansion of that union's documentation, which these rules rely on, throws for it — under `Parse` it does not. The refusal of a parameter element is nevertheless independent of the documentation mode, so that the rule's output for this input does not depend on the mode, and it is decided on the comment's syntax alone. Which elements the compiler binds as parameter names is the compiler's decision, so a rule does not rely on predicting it: a failed expansion leaves the union unjudged instead of failing the rule. Judging such a union's documentation anyway would take more than a cheap check, so the rules leave it to be corrected by hand and judge nothing about it. A union without a parameter element, whose documentation the compiler expands, is judged as each rule's spec states.

Example — RH8035 and RH8036: with every documentation mode,

```csharp
/// <param name="Circle">Circle</param>
public union Shape(int, string);

/// <summary>
/// Outer
/// </summary>
public class Outer
{
    /// <remarks>See <paramref name="x"/></remarks>
    private union Inner(int, string);
}
```

is not reported, although neither union has a `<summary>`; without the `param` and `paramref` elements, RH8035 reports `Shape` and RH8036 reports `Inner`.

Example — RH8108:

```csharp
/// <summary>
/// Result
/// </summary>
/// <param name="x">X</param>
public union Result<T>(T, string);
```

is not reported, although `T` has no `<typeparam>` element.

Example — RH8203:

```csharp
/// <inheritdoc/>
/// <param name="Circle">Circle</param>
public union Shape(int, string);

/// <summary>
/// Holder <paramref name="x"/>
/// </summary>
/// <inheritdoc/>
public union Holder(int, string);
```

is not reported, although neither union has a base list; without the `param` and `paramref` elements, both `<inheritdoc/>` elements are reported.

Example — a partial union; RH8035 and RH8203:

```csharp
/// <inheritdoc/>
public partial union Shape(int, string);

/// <param name="Circle">Circle</param>
public partial union Shape;
```

is not reported, although the union has no base list and no `<summary>`: the second part's `param` element leaves both parts unjudged.

Example — a method in the body of such a union is judged on its own; RH8108:

```csharp
/// <summary>
/// Holder
/// </summary>
/// <param name="x">X</param>
public union Holder<T>(T, string)
{
    /// <summary>
    /// Runs
    /// </summary>
    public void Run<{|RH8108:TItem|}>()
    {
    }
}
```

`T` is not reported; `TItem` is.

Example — a tag name in another letter case; RH8035, RH8108, and RH8203: with every documentation mode,

```csharp
/// <Param name="Circle">Circle</Param>
public union Shape(int, string);

/// <inheritdoc/>
/// <summary>
/// Holder <PARAMREF name="x"/>
/// </summary>
public union Holder(int, string);

/// <summary>
/// Result
/// </summary>
/// <typeparam name="T">T</typeparam>
/// <pAram name="x">X</pAram>
public union Result<T>(T, string);
```

is not reported: RH8035 does not report `Shape`, although it has no `<summary>`; RH8203 reports neither `<inheritdoc/>`; RH8108 reports nothing for `Result`. With the tag names in lower case the outcome is the same; without the parameter elements, RH8035 reports `Shape` and RH8203 reports the `<inheritdoc/>` of `Holder`.

### SHARED-DOC-020 — Documentation elements are checked on every declaration that can be documented

A rule that uses this requirement MUST check the documentation comments, as SHARED-DOC-004 defines them, of every declaration for which the compiler generates a documentation entry, whatever the kind of the declaration: a class, struct, interface, record, record struct, union, enum, or delegate; a constructor, destructor, method, property, indexer, field, event, operator, or conversion operator; an enum member; and an extension block. Whether the declaration has parameters or type parameters, its accessibility, and whether it explicitly implements an interface member MUST NOT change whether it is checked. Declarations that share one entry — the parts of a partial type or member, and the extension blocks that the compiler merges as SHARED-DOC-013 states — MUST each be checked on their own, by the documentation comments each one carries. The defining part of a partial constructor is not checked, as SHARED-DIAG-013 states.

A documentation comment in front of code for which the compiler generates no documentation entry — a namespace, an accessor, a parameter, or a local function — MUST NOT be reported.

Why: The element describes something the declaration does not have, describes it without saying what it is, or repeats what the summary says, and that is wrong in every documentation entry a reader opens. A boundary by declaration kind would report an element on a class and pass over the same element on an interface. An explicit implementation is exempt only from having to be documented (SHARED-DOC-009); what is written on it can be wrong like any other documentation. A documentation comment without an entry never reaches the generated documentation, whatever its elements say; the compiler warns about the comment as a whole.

Example — RH8102, RH8103, RH8109, RH8110, and RH8202:

```csharp
using System;

/// <summary>
/// Contract
/// </summary>
/// {|RH8103:<param>Unnamed</param>|}
/// {|RH8202:<value>Contract</value>|}
public interface IContract
{
    /// <summary>
    /// Count
    /// </summary>
    /// {|RH8102:<param name="count">Count</param>|}
    /// {|RH8110:<typeparam>Unnamed</typeparam>|}
    int Count { get; }
}

/// <summary>
/// Color
/// </summary>
/// {|RH8102:<param name="shade">Shade</param>|}
public enum Color
{
    /// <summary>
    /// Red
    /// </summary>
    /// {|RH8102:<param name="shade">Shade</param>|}
    /// {|RH8103:<param>Unnamed</param>|}
    /// {|RH8109:<typeparam name="T">Type</typeparam>|}
    /// {|RH8110:<typeparam>Unnamed</typeparam>|}
    /// {|RH8202:<value>Red</value>|}
    Red
}

/// <summary>
/// Service
/// </summary>
public class Service : IContract
{
    /// <summary>
    /// Size
    /// </summary>
    /// {|RH8109:<typeparam name="T">Type</typeparam>|}
    private int _size;

    /// <summary>
    /// Creates the service
    /// </summary>
    /// {|RH8110:<typeparam>Unnamed</typeparam>|}
    public Service()
    {
        _size = 1;
    }

    /// <summary>
    /// Releases the service
    /// </summary>
    /// {|RH8103:<param>Unnamed</param>|}
    ~Service()
    {
    }

    /// <summary>
    /// Changed
    /// </summary>
    /// {|RH8102:<param name="handler">Handler</param>|}
    public event EventHandler Changed;

    /// <summary>
    /// Count
    /// </summary>
    /// {|RH8202:<value>Count</value>|}
    int IContract.Count => _size;

    /// <summary>
    /// Raises the event
    /// </summary>
    public void Raise() => Changed?.Invoke(this, EventArgs.Empty);
}
```

Example — RH8102, RH8103, RH8109, RH8110, and RH8202, on extension blocks:

```csharp
using System.Collections.Generic;

/// <summary>
/// Extensions
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Lists
    /// </summary>
    /// {|RH8109:<typeparam name="TItem">Element</typeparam>|}
    /// {|RH8110:<typeparam>Unnamed</typeparam>|}
    /// {|RH8102:<param name="list">List</param>|}
    /// {|RH8103:<param>Unnamed</param>|}
    /// {|RH8202:<value>Lists</value>|}
    extension<T>(List<T> values)
    {
    }

    /// <summary>
    /// Sets
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="values">Values</param>
    extension<T>(HashSet<T> values)
    {
    }
}
```

Example — RH8102, on two extension blocks that the compiler merges into one entry:

```csharp
/// <summary>
/// Extensions
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Integer values
    /// </summary>
    /// {|RH8102:<param name="number">Number</param>|}
    extension(int value)
    {
    }

    /// <remarks>
    /// Second block
    /// </remarks>
    /// {|RH8102:<param name="number">Number</param>|}
    extension(int value)
    {
    }
}
```

Example — documentation comments for which the compiler generates no documentation entry:

```csharp
/// <param name="a">On a namespace</param>
/// <value>On a namespace</value>
namespace N
{
    public class C
    {
        public int Size
        {
            /// <param name="b">On an accessor</param>
            /// <value>On an accessor</value>
            get => 0;
        }

        public void Run(
            /// <typeparam name="T">On a parameter</typeparam>
            int a)
        {
            /// <param>On a local function</param>
            void Local()
            {
            }

            Local();
        }
    }
}
```

is not reported.

### SHARED-DOC-021 — The `value` of a setter is a parameter

A rule that pairs `<param>` elements with parameters as SHARED-DOC-015 specifies MUST count the `value` of a `set` or `init` accessor as a parameter named `value` that follows the parameters of the declaration: it is the only parameter of a property that has such an accessor, and the last one of such an indexer. Its position counts like that of every other parameter: a `<param name="value">` element in that position MUST NOT be reported, one in any other position MUST be reported, and so MUST an element with another name in that position. A property or indexer without a `set` or `init` accessor, and an event, whatever its accessors, MUST NOT have this parameter, so a `<param name="value">` element behind their parameters is reported.

The `value` is a parameter only for this pairing. A rule that requires each parameter to be documented, such as RH8101, MUST NOT count it, so a `value` without a `<param>` element is not reported.

This requirement covers what SHARED-DOC-015 covers.

Why: The setter really has a parameter named `value`, and the compiler binds the element to it, so the element describes something that exists. It is the last parameter the setter receives, so a reader who scans the descriptions against the signature expects its description last; a misplaced one misleads like any other. What `value` means follows from the summary of the property or indexer, so nobody has to describe it. Without a setter, and on an event, the compiler binds the element to nothing and warns about it.

Example — RH8102:

```csharp
using System;

/// <summary>
/// Box
/// </summary>
public class Box
{
    /// <summary>
    /// Size
    /// </summary>
    /// <param name="value">New size</param>
    public int Size { get; set; }

    /// <summary>
    /// Width
    /// </summary>
    /// <param name="value">Initial width</param>
    public int Width { get; init; }

    /// <summary>
    /// Count
    /// </summary>
    /// {|RH8102:<param name="value">Count</param>|}
    public int Count { get; }

    /// <summary>
    /// Weight
    /// </summary>
    /// {|RH8102:<param name="other">Weight</param>|}
    public int Weight { get; set; }

    /// <summary>
    /// Changed
    /// </summary>
    /// {|RH8102:<param name="value">Handler</param>|}
    public event EventHandler Changed
    {
        add
        {
        }
        remove
        {
        }
    }

    /// <summary>
    /// Item
    /// </summary>
    /// <param name="index">Index</param>
    /// <param name="value">New item</param>
    public int this[int index]
    {
        get => index;
        set
        {
        }
    }

    /// <summary>
    /// Item
    /// </summary>
    /// <param name="index">Index</param>
    /// {|RH8102:<param name="value">Item</param>|}
    public int this[long index] => 0;
}
```

Example — RH8102, on a `value` that does not stand directly behind the parameters:

```csharp
/// <summary>
/// Grid
/// </summary>
public class Grid
{
    /// <summary>
    /// Item
    /// </summary>
    /// {|RH8102:<param name="value">New item</param>|}
    public int this[int index] { get => index; set { } }

    /// <summary>
    /// Item
    /// </summary>
    /// {|RH8102:<param name="value">New item</param>|}
    /// {|RH8102:<param name="index">Index</param>|}
    public int this[long index] { get => 0; set { } }

    /// <summary>
    /// Item
    /// </summary>
    /// <param name="x">Column</param>
    /// {|RH8102:<param name="value">New item</param>|}
    public int this[int x, int y] { get => 0; set { } }

    /// <summary>
    /// Size
    /// </summary>
    /// {|RH8102:<param name="other">Other</param>|}
    /// {|RH8102:<param name="value">New size</param>|}
    public int Size { get; set; }

    /// <summary>
    /// Width
    /// </summary>
    /// <param name="value">New width</param>
    /// {|RH8102:<param name="value">New width again</param>|}
    public int Width { get; set; }

    /// <summary>
    /// Height
    /// </summary>
    /// <param>Unnamed</param>
    /// {|RH8102:<param name="value">New height</param>|}
    public int Height { get; set; }
}
```

Example — RH8101, on an indexer whose `value` is not described:

```csharp
/// <summary>
/// Grid
/// </summary>
public class Grid
{
    /// <summary>
    /// Item
    /// </summary>
    /// <param name="index">Index</param>
    public int this[int index] { get => index; set { } }
}
```

is not reported.

### SHARED-DOC-022 — A part of a partial member is judged by its own documentation

A rule that reports a declaration because its documentation lacks an element the rule requires — a summary, or the description of a parameter, a type parameter, or the return value — MUST judge each part of a method, property, indexer, event, or constructor that is declared with the `partial` modifier in a defining and an implementing part by that part's own documentation, as the second paragraph of SHARED-DIAG-004 states: the documentation comments of that part, as SHARED-DOC-004 defines them, and the content their `<include>` elements bring in. A part MUST be reported exactly when the rule would report a declaration in one part that carries the same documentation. What the other part's documentation holds — every required element, only some of them, or `<inheritdoc>` — and whether the other part has a documentation comment at all MUST NOT change whether a part is reported; when both parts lack the element, both are reported, each located on itself. A part without a documentation comment is therefore undocumented for a rule that requires a summary (SHARED-DOC-005) and is not reported by a rule that requires the description of a parameter, a type parameter, or the return value. The names that a part's `<param>` and `<typeparam>` elements have to match are the names that part declares.

Which parts a rule can report is not changed. The defining part of a partial constructor is not reported (SHARED-DIAG-013), and a part in generated code is not reported (SHARED-DIAG-001). When only the file that holds one part is generated, by its name or its `<auto-generated>` comment, the part in the other file is still judged as the first paragraph states. When either part carries the `[GeneratedCode]` attribute, neither part is reported, because the attribute marks the whole member as generated.

This requirement covers every documentation comment that a part of a partial member carries. It decides which documentation the part is judged by, not the verdict on documentation that the rule's own requirements leave open, such as an included file that is not well-formed XML. For such documentation, it states one thing: the part MUST be reported exactly when the rule would report a declaration in one part that has the same leading trivia, whatever the other part carries. The parts of a partial type are judged together, as SHARED-DOC-026 states.

Why: Each part of a partial member carries a documentation comment of its own, written and read where that part stands, and both can be incomplete independently. The compiler documents the member with only one of the two comments — the implementing part's whenever that part has one — so a verdict read from the member marks a parameter as undocumented directly below the `<param>` element that describes it, stays silent about a part whose comment describes nothing, and gives the same two comments a different result when the parts swap them. Judged by its own comment, each part gets the verdict its reader can check in front of it. Where something other than white space stands between two documentation comments, the compiler reads only the comments behind it; a part whose comments were all joined would count elements that the compiler ignores, and moving a member's comment to a part would change its verdict. The compiler likewise keeps no element of documentation whose XML is not well-formed; judged by the other part's comment instead, a broken comment would be reported or not depending on what stands elsewhere, while the same comment on a declaration in one part always has the same verdict. The price is that a member that inherits no documentation needs its full description on both hand-written parts: each part needs a comment with a summary, and `<inheritdoc/>` stands for the description only where there is one to inherit (RH8203).

Example — RH8101, RH8105, and RH8108:

```csharp
/// <summary>
/// Contract
/// </summary>
public interface I
{
    /// <summary>
    /// Reads
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    int Read<T>(int value);

    /// <summary>
    /// Writes
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    int Write<T>(int value);
}

/// <summary>
/// Service
/// </summary>
public partial class C : I
{
    /// <summary>
    /// Converts
    /// </summary>
    public partial {|RH8105:int|} Convert<{|RH8108:T|}>(int {|RH8101:value|});

    /// <summary>
    /// Converts
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Convert<T>(int value) => 0;

    /// <summary>
    /// Parses
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Parse<T>(int value);

    /// <summary>
    /// Parses
    /// </summary>
    public partial {|RH8105:int|} Parse<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

    /// <summary>
    /// Reads
    /// </summary>
    public partial {|RH8105:int|} Read<{|RH8108:T|}>(int {|RH8101:value|});

    /// <inheritdoc/>
    public partial int Read<T>(int value) => 0;

    /// <inheritdoc/>
    public partial int Write<T>(int value);

    /// <summary>
    /// Writes
    /// </summary>
    public partial {|RH8105:int|} Write<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

    /// <summary>
    /// Counts
    /// </summary>
    public partial {|RH8105:int|} Count<{|RH8108:T|}>(int {|RH8101:value|});

    /// <summary>
    /// Counts
    /// </summary>
    public partial {|RH8105:int|} Count<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

    /// <summary>
    /// Sums
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Sum<T>(int value);

    public partial int Sum<T>(int value) => 0;
}
```

Example — RH8101, RH8105, and RH8108, with a file `docs.xml` next to the source:

```xml
<doc>
    <members>
        <member name="Full">
            <summary>From the file</summary>
            <typeparam name="T">Element</typeparam>
            <param name="value">Value</param>
            <returns>Result</returns>
        </member>
        <member name="Summary">
            <summary>From the file</summary>
        </member>
    </members>
</doc>
```

```csharp
/// <summary>
/// Service
/// </summary>
public partial class C
{
    /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
    public partial int Convert<T>(int value);

    /// <summary>
    /// Converts
    /// </summary>
    public partial {|RH8105:int|} Convert<{|RH8108:T|}>(int {|RH8101:value|}) => 0;

    /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
    public partial {|RH8105:int|} Parse<{|RH8108:T|}>(int {|RH8101:value|});

    /// <include file='docs.xml' path='doc/members/member[@name="Full"]/*'/>
    public partial int Parse<T>(int value) => 0;
}
```

Example — RH8101, where the implementing parts of `Run` and `Stop` lie in a file that is generated by its `<auto-generated>` comment; the file with the defining parts:

```csharp
/// <summary>
/// Service
/// </summary>
public partial class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="value">Value</param>
    public partial void Run(int value);

    /// <summary>
    /// Stops
    /// </summary>
    public partial void Stop(int {|RH8101:value|});
}
```

The generated file, in which nothing is reported:

```csharp
// <auto-generated/>
public partial class C
{
    /// <remarks>
    /// Generated
    /// </remarks>
    public partial void Run(int value)
    {
    }

    /// <summary>
    /// Stops
    /// </summary>
    /// <param name="value">Value</param>
    public partial void Stop(int value)
    {
    }
}
```

Example — RH8101, where one part carries the `[GeneratedCode]` attribute:

```csharp
using System.CodeDom.Compiler;

/// <summary>
/// Service
/// </summary>
public partial class C
{
    /// <summary>
    /// Runs
    /// </summary>
    public partial void Run(int value);

    /// <summary>
    /// Runs
    /// </summary>
    [GeneratedCode("Generator", "1.0")]
    public partial void Run(int value)
    {
    }

    /// <summary>
    /// Stops
    /// </summary>
    [GeneratedCode("Generator", "1.0")]
    public partial void Stop(int value);

    /// <summary>
    /// Stops
    /// </summary>
    public partial void Stop(int value)
    {
    }
}
```

is not reported.

Example — RH8017, RH8020, RH8022, RH8024, and RH8028; the defining part of a constructor is not reported (SHARED-DIAG-013):

```csharp
using System;

/// <summary>
/// Service
/// </summary>
public partial class C
{
    /// <remarks>
    /// Remarks
    /// </remarks>
    public partial C(int size);

    /// <summary>
    /// Creates
    /// </summary>
    public partial C(int size)
    {
    }

    /// <summary>
    /// Creates
    /// </summary>
    public partial C(string name);

    /// <remarks>
    /// Remarks
    /// </remarks>
    public partial {|RH8017:C|}(string name)
    {
    }

    /// <remarks>
    /// Remarks
    /// </remarks>
    public partial void {|RH8020:Run|}();

    /// <summary>
    /// Runs
    /// </summary>
    public partial void Run()
    {
    }

    /// <summary>
    /// Stops
    /// </summary>
    public partial void Stop();

    /// <remarks>
    /// Remarks
    /// </remarks>
    public partial void {|RH8020:Stop|}()
    {
    }

    /// <remarks>
    /// Remarks
    /// </remarks>
    public partial void {|RH8020:Reset|}();

    /// <remarks>
    /// Remarks
    /// </remarks>
    public partial void {|RH8020:Reset|}()
    {
    }

    public partial void {|RH8020:Close|}();

    /// <summary>
    /// Closes
    /// </summary>
    public partial void Close()
    {
    }

    /// <remarks>
    /// Remarks
    /// </remarks>
    public override partial string {|RH8020:ToString|}();

    /// <inheritdoc/>
    public override partial string ToString() => "";

    /// <remarks>
    /// Remarks
    /// </remarks>
    public partial int {|RH8022:Count|} { get; }

    /// <summary>
    /// Count
    /// </summary>
    public partial int Count => 0;

    /// <remarks>
    /// Remarks
    /// </remarks>
    public partial int {|RH8024:this|}[int index] { get; }

    /// <summary>
    /// Item
    /// </summary>
    public partial int this[int index] => 0;

    /// <remarks>
    /// Remarks
    /// </remarks>
    public partial event Action {|RH8028:Changed|};

    /// <summary>
    /// Raised after a change
    /// </summary>
    public partial event Action Changed
    {
        add
        {
        }
        remove
        {
        }
    }
}
```

Example — RH8018, RH8021, RH8023, RH8025, and RH8029, the rules for the private group:

```csharp
using System;

/// <summary>
/// Service
/// </summary>
public partial class C
{
    /// <summary>
    /// Creates
    /// </summary>
    private partial C(int size);

    /// <remarks>
    /// Remarks
    /// </remarks>
    private partial {|RH8018:C|}(int size)
    {
    }

    /// <remarks>
    /// Remarks
    /// </remarks>
    partial void {|RH8021:Run|}();

    /// <summary>
    /// Runs
    /// </summary>
    partial void Run()
    {
    }

    /// <remarks>
    /// Remarks
    /// </remarks>
    private partial int {|RH8023:Count|} { get; }

    /// <summary>
    /// Count
    /// </summary>
    private partial int Count => 0;

    /// <remarks>
    /// Remarks
    /// </remarks>
    private partial int {|RH8025:this|}[int index] { get; }

    /// <summary>
    /// Item
    /// </summary>
    private partial int this[int index] => 0;

    /// <remarks>
    /// Remarks
    /// </remarks>
    private partial event Action {|RH8029:Changed|};

    /// <summary>
    /// Raised after a change
    /// </summary>
    private partial event Action Changed
    {
        add
        {
        }
        remove
        {
        }
    }
}
```

Example — RH8020 and RH8022, with a file `docs.xml` next to the source:

```xml
<doc>
    <members>
        <member name="Summary">
            <summary>From the file</summary>
        </member>
        <member name="Remarks">
            <remarks>From the file</remarks>
        </member>
    </members>
</doc>
```

```csharp
/// <summary>
/// Service
/// </summary>
public partial class C
{
    /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
    public partial void Run();

    /// <remarks>
    /// Remarks
    /// </remarks>
    public partial void {|RH8020:Run|}()
    {
    }

    /// <include file='docs.xml' path='doc/members/member[@name="Remarks"]/*'/>
    public partial int {|RH8022:Count|} { get; }

    /// <include file='docs.xml' path='doc/members/member[@name="Summary"]/*'/>
    public partial int Count => 0;
}
```

Example — RH8020 and RH8101, with an ordinary comment between two documentation comments; each part of `Start` gets the verdict of `Run`, and each part of `Stop` the verdict of `Close`:

```csharp
/// <summary>
/// Service
/// </summary>
public partial class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="value">Value</param>
    // Note
    /// <remarks>
    /// Remarks
    /// </remarks>
    public void {|RH8020:Run|}(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Starts
    /// </summary>
    /// <param name="value">Value</param>
    // Note
    /// <remarks>
    /// Remarks
    /// </remarks>
    public partial void {|RH8020:Start|}(int {|RH8101:value|});

    /// <summary>
    /// Starts
    /// </summary>
    /// <param name="value">Value</param>
    // Note
    /// <remarks>
    /// Remarks
    /// </remarks>
    public partial void {|RH8020:Start|}(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Closes
    /// </summary>
    // Note
    /// <param name="value">Value</param>
    public void {|RH8020:Close|}(int value)
    {
    }

    /// <summary>
    /// Stops
    /// </summary>
    // Note
    /// <param name="value">Value</param>
    public partial void {|RH8020:Stop|}(int value);

    /// <summary>
    /// Stops
    /// </summary>
    // Note
    /// <param name="value">Value</param>
    public partial void {|RH8020:Stop|}(int value)
    {
    }
}
```

Example — RH8101, RH8108, and RH8020, with XML that is not well-formed; the defining part of `Start` gets the verdict of `Run`, and that of `Stop`, which is complete, is not reported although the implementing part's comment is broken:

```csharp
/// <summary>
/// Service
/// </summary>
public partial class C
{
    /// <summary>
    /// Runs a & b
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public void {|RH8020:Run|}<{|RH8108:T|}>(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Starts a & b
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void {|RH8020:Start|}<{|RH8108:T|}>(int {|RH8101:value|});

    /// <summary>
    /// Starts
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Start<T>(int value)
    {
    }

    /// <summary>
    /// Stops
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Stop<T>(int value);

    /// <summary>
    /// Stops a & b
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void {|RH8020:Stop|}<{|RH8108:T|}>(int {|RH8101:value|})
    {
    }

    /// <remarks>
    /// Closes a & b
    /// </remarks>
    public partial void {|RH8020:Close|}();

    /// <summary>
    /// Closes
    /// </summary>
    public partial void Close()
    {
    }
}
```

Example — RH8101, with a `name` attribute and a tag name that do not count (SHARED-DOC-012); the defining part of `Start` gets the verdict of `Run`, and that of `Stop` the verdict of `Close`:

```csharp
/// <summary>
/// Service
/// </summary>
public partial class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <param name=" value ">Value</param>
    public void Run(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Starts
    /// </summary>
    /// <param name=" value ">Value</param>
    public partial void Start(int {|RH8101:value|});

    /// <summary>
    /// Starts
    /// </summary>
    /// <param name="value">Value</param>
    public partial void Start(int value)
    {
    }

    /// <summary>
    /// Closes
    /// </summary>
    /// <Param name="value">Value</Param>
    public void Close(int {|RH8101:value|})
    {
    }

    /// <summary>
    /// Stops
    /// </summary>
    /// <Param name="value">Value</Param>
    public partial void Stop(int {|RH8101:value|});

    /// <summary>
    /// Stops
    /// </summary>
    public partial void Stop(int {|RH8101:value|})
    {
    }
}
```

### SHARED-DOC-023 — An element in an XML namespace is not a documentation element

A requirement that recognizes an XML element of a documentation comment by its tag, such as `<summary>`, `<code>`, or `<b>`, and refers to this requirement MUST NOT take an element that is in an XML namespace for that element. An element is in an XML namespace exactly when one of these holds:

- the name in its start tag, or in its empty-element tag, has a prefix, whether or not a declaration for the prefix is found;
- the innermost `xmlns` attribute, on the element itself or on an element around it, whatever the name of that element, has a value that is not empty.

A declaration of a prefix, such as `xmlns:x="urn:x"`, is not an `xmlns` attribute in this sense, so it changes nothing for an element whose name does not use the prefix. In which casing a tag is recognized is stated by the requirement that refers to this one.

Why: The documentation tags have no namespace. An element with a prefix or in a default namespace has another name, although its tag may be spelled like a documentation tag, and what it means is unknown.

Example — RH8205 reports a known tag in another casing, and reports none of the elements that are in an XML namespace:

```csharp
class C
{
    /// <x:Summary xmlns:x="urn:x">Text</x:Summary>
    int A;

    /// <custom xmlns="urn:x"><Para>Text</Para></custom>
    int B;

    /// <x:custom xmlns:x="urn:x" xmlns="urn:y"><Para>Text</Para></x:custom>
    int D;

    /// <custom xmlns="urn:x"><{|RH8205:Para|} xmlns="">Text</Para></custom>
    int E;

    /// <{|RH8205:Summary|} xmlns:x="urn:x">Text</Summary>
    int F;
}
```

### SHARED-DOC-024 — Documentation tags are matched exactly

A documentation rule that looks for an element by its tag name MUST compare the name character by character, case included, and MUST NOT take an element that is in an XML namespace for a documentation element (SHARED-DOC-023). So `<Summary>`, `<x:summary xmlns:x="urn:x">`, and `<summary xmlns="urn:x">` are no `<summary>` element: they document nothing, and no rule about the summary reports them. The same MUST hold for `inheritdoc`, `returns`, `value`, and the names RH8309-001 orders, for `param` and `typeparam`, both in the rules that check a written element (RH8102 to RH8104 and RH8109 to RH8111) and in those that require one (SHARED-DOC-012), for the elements that stand for text (SHARED-DOC-010), and for the elements that an `<include>` element brings in. An element written with a start tag is identified by the name in its start tag.

Three questions are decided elsewhere: which elements mark text that is still to be written (RH8204-001 matches `placeholder` in any letter case and in any namespace), which elements hold sample code (RH8107-003 and RH8202-001), and which elements leave a union unjudged (SHARED-DOC-019).

Why: XML names are case-sensitive and belong to a namespace. The compiler copies `<Summary>` into the documentation as it is written, and a tool that shows the summary does not find it, so the reader sees what a missing summary shows. A rule that accepted it, or reported it as a wrong summary, would disagree with that documentation. RH8205 reports the wrong casing itself.

Example — RH8001, RH8020, RH8105, RH8106, and RH8202:

```csharp
/// <Summary>
/// Service
/// </Summary>
public class {|RH8001:C|}
{
    /// <x:inheritdoc xmlns:x="urn:x"/>
    public void {|RH8020:Run|}()
    {
    }

    /// <summary xmlns="urn:x">
    /// Stops
    /// </summary>
    public void {|RH8020:Stop|}()
    {
    }

    /// <summary>
    /// Counts
    /// </summary>
    /// <RETURNS></RETURNS>
    public {|RH8105:int|} Count() => 0;

    /// <summary>
    /// Size
    /// </summary>
    /// <VALUE>Size</VALUE>
    /// {|RH8202:<value>Size</value>|}
    public int Size => 0;
}
```

Example — an element around them puts elements in an XML namespace; RH8107, RH8201, and RH8202 look for nested elements as well, and only RH8201 reports, on the comment of `ToString`:

```csharp
public class C
{
    /// <remarks xmlns="urn:x"><returns>Nothing</returns><value>Value</value></remarks>
    public void Run()
    {
    }

    ///{|RH8201: <remarks xmlns="urn:x"><inheritdoc/></remarks>
|}    public override string ToString() => "";
}
```

Example — RH8102 to RH8104 report nothing here, although neither element names a parameter of the method and the first has no text:

```csharp
public class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <PARAM name="z"></PARAM>
    /// <PARAM>Unnamed</PARAM>
    public void Run()
    {
    }
}
```

### SHARED-DOC-025 — Malformed XML documents nothing

When the XML of one of a declaration's documentation comments, as SHARED-DOC-004 defines them, is not well-formed, so that the compiler discards the declaration's documentation (CS1570), none of that documentation MUST count for a rule that requires documentation, the well-formed comments next to the malformed one included. The declaration is undocumented, its `<inheritdoc>` element exempts nothing, and none of its `<param>`, `<typeparam>`, and `<returns>` elements describes anything. The rules that require documentation are RH8001 to RH8029, RH8031 to RH8036, RH8101, RH8105, and RH8108.

Which comments document the declaration does not change: a malformed comment in front of a declaration still documents it as SHARED-COMMENT-001 decides, so it is no ordinary comment, and RH8401 judges it like a well-formed one.

RH8030 MUST NOT report a `<summary>` element of such documentation. Every other rule that checks a written element — RH8102 to RH8104, RH8106, RH8107, RH8109 to RH8111, RH8201 to RH8204, RH8305, RH8306, and RH8309 — MUST judge the elements of a malformed comment as its own requirements state for a well-formed one, as the parser reads them, an element without an end tag included where the rule's spec covers it. For RH8203, this holds for an `<inheritdoc>` element in the declaration's first documentation comment, as RH8203-001 states.

A malformed comment that documents nothing (SHARED-DOC-004) MUST NOT change what the declaration's own documentation counts for. For a part of a partial type, SHARED-DOC-026 states what a malformed comment on any part changes, RH8030-001 what it changes for an empty summary, and RH8101-001 what it changes for the parameters of a primary constructor. Malformed XML in a part in generated code MUST NOT keep the documentation of the hand-written parts from counting, although the compiler discards it as well. For an extension declaration that shares its documentation, SHARED-DOC-013 states it.

Why: The compiler writes no documentation at all for a declaration with a malformed comment, so the reader sees what a missing comment shows, and one malformed comment takes the others with it. Asking for text in a summary that nobody will see, beside the report that the declaration is undocumented, would name one problem twice. An element that has to go or change, in contrast, stays wrong whether or not the XML around it is well-formed, so repairing the XML must not be what brings its report up.

Example — RH8001, RH8020, RH8026, RH8101, RH8105, and RH8107:

```csharp
/// <summary>
/// Service a & b
/// </summary>
public class {|RH8001:C|}
{
    /// <summary>
    /// Runs a & b
    /// </summary>
    /// {|RH8107:<returns>Nothing</returns>|}
    public void {|RH8020:Run|}()
    {
    }

    /// <summary>
    /// Adds a & b
    /// </summary>
    /// <param name="value">Value</param>
    /// <returns>Sum</returns>
    public {|RH8105:int|} {|RH8020:Add|}(int {|RH8101:value|}) => value;

    /// <inheritdoc/>
    /// <remarks>
    /// a & b
    /// </remarks>
    public override {|RH8105:string|} {|RH8020:ToString|}() => "";

    /// <summary></summary>
    /// <remarks>
    /// a & b
    /// </remarks>
    public int {|RH8026:Count|};

    /// <summary>
    /// Size
    /// </summary>

    /// <remarks>
    /// a & b
    /// </remarks>
    public int {|RH8026:Size|};

    /// <summary>
    /// a & b
    /// </summary>
    // Ordinary comment
    /// <summary>
    /// Weight
    /// </summary>
    public int Weight;
}
```

RH8030 reports nothing here, also not the empty summary of `Count`.

### SHARED-DOC-026 — A partial type has one documentation and one report

The documentation of a type declared in several parts with the `partial` modifier MUST be the documentation of all its hand-written parts together. A part in generated code as SHARED-DIAG-001 names it is not hand-written: it lies in a generated file, or the `[GeneratedCode]` attribute is written on the part itself or on a type declaration around it, at any depth. An attribute on another part of a containing type does not count, because that part is not around it. For a part in generated code, neither an element nor malformed XML in its documentation comments MUST change whether or where the type is reported, and only its modifiers count (SHARED-DOC-002). A union that SHARED-DOC-019 leaves unjudged is excepted: RH8035, RH8036, and RH8108 report nothing for it, also when only a generated part holds the parameter element.

The rules that require a type to be documented — RH8001 to RH8010, RH8035, and RH8036 — MUST report the type at most once, and RH8108 MUST report each of its type parameters at most once:

- When the XML of a hand-written part's documentation comments is malformed, the compiler discards the documentation of the whole type (SHARED-DOC-025). The type is undocumented, none of its type parameters is described, and every diagnostic MUST stand on the first hand-written part whose XML is malformed, whatever the other parts hold.
- Otherwise, when the documentation satisfies the rule, nothing is reported, whichever hand-written part holds the element.
- Otherwise the diagnostic MUST stand on the first hand-written part that the rule would report if that part were the whole declaration. A part without a documentation comment is such a part for a rule that requires a summary, and not for RH8108 (SHARED-DOC-011).

The first part is the first one in the order in which the compiler is given the source files, and within one file the one that is written first. Which rule reports the type is decided by the group of the type (SHARED-DOC-002).

This requirement covers a class, struct, interface, record, record struct, or union. The parameters of a type's primary constructor, which RH8101 checks, are not covered here; RH8101-001 states what malformed XML on another part, hand-written or generated, changes for them. The rules that check a written element judge the comment of each part on its own, as SHARED-DOC-020 and the second paragraph of SHARED-DIAG-004 state; RH8030-001 names the one case in which another part keeps an empty summary from being reported.

Why: The compiler joins the comments of all parts and writes one documentation entry for the type, so one missing summary is one finding, and a part without a comment lacks nothing when another part has the summary. The report stands where the correction is made: when one part is malformed, repairing its XML brings back what the other parts say, while a summary written on another part would be discarded as well. When every part is well-formed, writing the missing element on the reported part corrects it. The attribute marks everything inside the declaration it is written on, so a nested part there is rewritten by the generator like a part in a generated file, and a report on it could not be corrected. What a source generator writes is no description of the type: some generators put `<inheritdoc/>` on every part they add, and if that counted, a class that nobody has documented would pass.

Example — RH8001:

```csharp
/// <summary>
/// Documented
/// </summary>
public partial class A
{
}

public partial class A
{
}

public partial class {|RH8001:B|}
{
}

/// <remarks>
/// Second part
/// </remarks>
public partial class B
{
}

/// <summary>
/// Complete
/// </summary>
public partial class D
{
}

/// <remarks>
/// a & b
/// </remarks>
public partial class {|RH8001:D|}
{
}

public partial class Cache
{
}

/// <summary>
/// Loads & saves entries
/// </summary>
public partial class {|RH8001:Cache|}
{
}

/// <remarks>
/// a & b
/// </remarks>
public partial class {|RH8001:Disk|}
{
}

/// <summary>
/// a & b
/// </summary>
public partial class Disk
{
}
```

Example — RH8001 and RH8002, where the second part of each type lies in a file that is generated by its `<auto-generated>` comment; the hand-written file:

```csharp
public partial class {|RH8001:None|}
{
}

/// <summary>
/// Documented
/// </summary>
public partial class Summary
{
}

/// <remarks>
/// Slow
/// </remarks>
public partial class {|RH8001:Remarks|}
{
}

/// <summary>
/// Outer
/// </summary>
public partial class Outer
{
    partial class {|RH8001:Shown|}
    {
    }

    partial class {|RH8002:Hidden|}
    {
    }
}
```

The generated file, in which nothing is reported:

```csharp
// <auto-generated/>
/// <inheritdoc/>
partial class None
{
}

/// <remarks>
/// a & b
/// </remarks>
partial class Summary
{
}

/// <inheritdoc/>
partial class Remarks
{
}

partial class Outer
{
    /// <inheritdoc/>
    public partial class Shown
    {
    }

    /// <inheritdoc/>
    partial class Hidden
    {
    }
}
```

Example — RH8001 and RH8108, where one part carries the `[GeneratedCode]` attribute:

```csharp
using System.CodeDom.Compiler;

public partial class {|RH8001:A|}
{
}

/// <summary>
/// Generated
/// </summary>
[GeneratedCode("Generator", "1.0")]
public partial class A
{
}

/// <summary>
/// Documented
/// </summary>
public partial class B<{|RH8108:T|}>
{
}

/// <typeparam name="T">Generated</typeparam>
[GeneratedCode("Generator", "1.0")]
public partial class B<T>
{
}
```

Example — RH8001 and RH8108, where the attribute is written on a type declaration around one part; the parts of `Outer` that do not carry it, and what they hold, are hand-written:

```csharp
using System.CodeDom.Compiler;

[GeneratedCode("Generator", "1.0")]
public partial class Outer
{
    /// <summary>
    /// Generated
    /// </summary>
    public partial class Generic<T>
    {
    }

    /// <summary>
    /// Generated
    /// </summary>
    public partial class Documented
    {
    }

    public partial class Undocumented
    {
    }

    /// <remarks>
    /// a & b
    /// </remarks>
    public partial class Malformed
    {
    }

    public partial class Middle
    {
        /// <summary>
        /// Generated
        /// </summary>
        public partial class Deep
        {
        }
    }
}

/// <summary>
/// Outer
/// </summary>
public partial class Outer
{
    /// <summary>
    /// Text
    /// </summary>
    public partial class Generic<{|RH8108:T|}>
    {
    }

    public partial class {|RH8001:Documented|}
    {
    }

    public partial class {|RH8001:Undocumented|}
    {
    }

    /// <summary>
    /// Text
    /// </summary>
    public partial class Malformed
    {
    }

    /// <summary>
    /// Middle
    /// </summary>
    public partial class Middle
    {
        public partial class {|RH8001:Deep|}
        {
        }
    }
}
```

Example — RH8035, RH8036, and RH8108, where the attribute is written on a type declaration around one part of each union:

```csharp
using System.CodeDom.Compiler;

[GeneratedCode("Generator", "1.0")]
public partial class Outer
{
    /// <summary>
    /// Generated
    /// </summary>
    public partial union Figure
    {
    }

    public partial union Shape
    {
    }

    /// <summary>
    /// Generated
    /// </summary>
    private partial union Hidden
    {
    }

    /// <typeparam name="T">Generated</typeparam>
    public partial union Result<T>
    {
    }

    /// <remarks>
    /// a & b
    /// </remarks>
    public partial union Malformed
    {
    }
}

/// <summary>
/// Outer
/// </summary>
public partial class Outer
{
    public partial union {|RH8035:Figure|}(int, string);

    public partial union {|RH8035:Shape|}(int, string);

    private partial union {|RH8036:Hidden|}(int, string);

    /// <summary>
    /// Text
    /// </summary>
    public partial union Result<{|RH8108:T|}>(T, string);

    /// <summary>
    /// Text
    /// </summary>
    public partial union Malformed(int, string);
}
```

Example — RH8035; the parameter element of the generated part leaves `Shape` unjudged (SHARED-DOC-019), while the `<remarks>` element of the generated part of `Figure` changes nothing:

```csharp
using System.CodeDom.Compiler;

public partial union Shape(int, string);

/// <param name="value">Value</param>
[GeneratedCode("Generator", "1.0")]
public partial union Shape
{
}

public partial union {|RH8035:Figure|}(int, string);

/// <remarks>Remarks</remarks>
[GeneratedCode("Generator", "1.0")]
public partial union Figure
{
}
```

Example — RH8108; the first part of `F` describes `T`, but the compiler discards that description together with the malformed comment, so the second part, which has to change, carries both diagnostics:

```csharp
/// <summary>
/// First part
/// </summary>
public partial class E<{|RH8108:T|}>
{
}

/// <remarks>
/// Second part
/// </remarks>
public partial class E<T>
{
}

/// <summary>
/// First part
/// </summary>
/// <typeparam name="T">Element</typeparam>
public partial class F<T, U>
{
}

/// <remarks>
/// a & b
/// </remarks>
public partial class F<{|RH8108:T|}, {|RH8108:U|}>
{
}

public partial class G<T>
{
}

/// <summary>
/// Second part
/// </summary>
public partial class G<{|RH8108:T|}>
{
}

/// <summary>
/// First part
/// </summary>
public partial class H<T>
{
}

/// <remarks>
/// Second part
/// </remarks>
/// <typeparam name="T">Element</typeparam>
public partial class H<T>
{
}
```

### SHARED-DOC-027 — The elements of every documentation comment are checked

A rule that checks the elements a declaration's documentation holds MUST check the elements of each documentation comment of the declaration, as SHARED-DOC-004 defines them, as if the comments were one (SHARED-DIAG-006): an element is reported or not whatever the number of comments and whichever of them holds it, and a rule that counts elements by position (SHARED-DOC-015) MUST count on from one comment to the next. The rules are RH8102 to RH8104, RH8106, RH8107, RH8109 to RH8111, RH8201, RH8202, and RH8306. A code fix changes only the comment that holds the reported element.

Which `<summary>` elements RH8030 checks, and which `<inheritdoc>` element RH8203 considers, is stated by their own specs.

Why: The compiler joins documentation comments that only white space separates into one documentation, so a blank line between two elements does not change what the reader sees. The rules that require an element already find it in a later comment (SHARED-DOC-006).

Example — RH8102, RH8103, RH8104, RH8106, RH8107, RH8110, RH8111, and RH8202; the `<param>` element of `b` is the second one of `Subtract`, although it is the first one of its comment:

```csharp
/// <summary>
/// Service
/// </summary>
public class C
{
    /// <summary>
    /// Adds
    /// </summary>

    /// {|RH8104:<param name="a"></param>|}
    /// {|RH8102:<param name="z">Second</param>|}
    /// {|RH8106:<returns></returns>|}
    public int Add(int a, int b) => a + b;

    /// <summary>
    /// Subtracts
    /// </summary>
    /// <param name="a">First</param>

    /// <param name="b">Second</param>
    /// <returns>Difference</returns>
    public int Subtract(int a, int b) => a - b;

    /// <summary>
    /// Runs
    /// </summary>

    /// {|RH8103:<param>First</param>|}
    /// {|RH8111:<typeparam name="T"></typeparam>|}
    /// {|RH8110:<typeparam>Second</typeparam>|}
    /// {|RH8107:<returns>Nothing</returns>|}
    /// {|RH8202:<value>Value</value>|}
    public void Run<T>(int a)
    {
    }
}
```

### SHARED-DOC-028 — No element is removed where that can change what the compiler reads as documentation

A code fix that removes a reported documentation element (SHARED-DOC-018) MUST NOT be offered when at least one of these two conditions holds:

- **Another comment.** The leading trivia of the declaration holds more than one `///` or `/** */` comment, and at least one of them does not document the declaration (SHARED-COMMENT-001) or is a `/** */` comment. Which of the comments holds the reported element does not matter.
- **The character behind the element.** The first character behind the element on the line it ends on, spaces and tabs left out, is a `/` or a `*`, unless that `*` starts the `*/` that ends the comment. What stands in front of the element does not matter, and neither does the number of comments.

What the removal would leave does not matter for either condition. The diagnostic is still reported. This requirement withholds the fix in no other case: when no `/` or `*` stands behind the element in this way, it does not withhold the fix for a declaration with a single `///` or `/** */` comment, nor for several `///` comments that all document the declaration.

Why: Next to another comment that the first condition names, the removal can change which comments the compiler reads as documentation. When it takes all the documentation below an ordinary comment, the ignored comment above becomes the documentation, and a remark is published. When the element is all of a `/** */` comment, `/***/` can be left, which is an ordinary comment, so a summary above it documents nothing any more. A `/` or `*` behind the element can move up to the characters in front of it: a `/` behind `///` and a `*` behind `/**` make an ordinary comment that starts with `////` or `/***`, and a `/` behind a `*`, such as the one that starts a line of a `/** */` comment, ends the comment there, so the rest of it becomes code. Spaces between the element and the character do not prevent this, because the removal can take them with the element, and neither does another element in front, which another fix can remove. Telling the harmless removals from these would mean predicting how the compiler reads the text that is left. The input is rare, so its elements are removed by hand.

Example — RH8107; a comment does not document the declaration, whether or not other documentation would be left:

```csharp
class C
{
    /// <summary>Old text</summary>
    // Ordinary comment
    /// {|RH8107:<returns>Nothing</returns>|}
    void Run()
    {
    }

    /// <summary>Old text</summary>
    // Ordinary comment
    /// <summary>Stops</summary>
    /// {|RH8107:<returns>Nothing</returns>|}
    void Stop()
    {
    }
}
```

is reported, and no code fix is offered.

Example — RH8107; one of several comments is a `/** */` comment, whichever comment holds the element. On `Pause`, removing the first element alone would leave `/***/` between the summary and the second one:

```csharp
class C
{
    /// <summary>Pauses</summary>
    /**{|RH8107:<returns>Nothing</returns>|}*/
    /// {|RH8107:<returns>Again</returns>|}
    void Pause()
    {
    }

    /// <summary>Resumes</summary>
    /// {|RH8107:<returns>Nothing</returns>|}

    /** <remarks>Slow</remarks> */
    void Resume()
    {
    }
}
```

is reported, and no code fix is offered.

Example — RH8107; a `/` or `*` stands behind the element. The removal would leave `////` on `Run`, `/***` on `Stop`, and `*/` in the middle of the comment on `Pause`; on `Wait` it would be harmless:

```csharp
class C
{
    /// <summary>Runs</summary>
    ///{|RH8107:<returns>Nothing</returns>|} /
    /// <remarks>Slow</remarks>
    void Run()
    {
    }

    /**{|RH8107:<returns>Nothing</returns>|}* <summary>Stops</summary> */
    void Stop()
    {
    }

    /** <summary>Pauses</summary>
     *{|RH8107:<returns>Nothing</returns>|}/ <remarks>Slow</remarks> */
    void Pause()
    {
    }

    /// <summary>Waits</summary>
    /// {|RH8107:<returns>Nothing</returns>|} /
    void Wait()
    {
    }
}
```

is reported, and no code fix is offered.

Example — `///` comments that all document the declaration, a single `/** */` comment, whose `*/` is all that stands behind the element, and an ordinary comment that detaches no documentation; the fix is offered:

```csharp
class C
{
    /// <summary>Runs</summary>

    /// {|RH8107:<returns>First</returns>|}
    /// <remarks>Slow</remarks>

    /// {|RH8107:<returns>Second</returns>|}
    /// <example>Example</example>
    void Run()
    {
    }

    /** {|RH8107:<returns>Nothing</returns>|} */
    void Pause()
    {
    }

    // Ordinary comment
    /// <summary>Resumes</summary>
    /// {|RH8107:<returns>Nothing</returns>|}
    void Resume()
    {
    }
}
```

Fix All gives

```csharp
class C
{
    /// <summary>Runs</summary>

    /// <remarks>Slow</remarks>

    /// <example>Example</example>
    void Run()
    {
    }

    /** */
    void Pause()
    {
    }

    // Ordinary comment
    /// <summary>Resumes</summary>
    void Resume()
    {
    }
}
```

### SHARED-DOC-029 — An element with a tag the parser had to repair is not removed or unwrapped

The code fixes of RH8107, RH8202, and RH8204 MUST NOT be offered when the parser had to repair one of the reported element's own tags: the tag of an empty element, or the start tag or the end tag of any other. The parser repairs a tag when it supplies a token that is not written, such as the closing `/>` or `>`, or when it skips text that it cannot read as part of the tag. The diagnostic is still reported.

The repair alone decides, whether or not a fix would take text along. When the closing `/>` or `>` of a tag is not written, the parser supplies it in front of the next `<` or at the end of the comment; when a `>` stands earlier in the text that follows, the parser closes the tag there and has to repair it for the words in between. An attribute value without quotes, as in `<placeholder id=1/>`, is a repair as well.

A tag that the parser reads without a repair does not withhold the fix, also when its `/>` or `>` stands on a later line, or when the quoted value of an attribute holds a `<` or `>`. Only the element's own tags count: a repaired tag of another element next to it, inside it, or around it does not withhold its fix. An element that has no end tag of its own is decided by SHARED-DOC-017.

Why: The fixes rely on the element ending where the parser ends it. Once the parser has repaired a tag, that end is a guess, and the element can cover text that the author wrote behind the tag: the words up to the next `<` or `>`, or, when the quote of an attribute value is not closed, the rest of the comment. That text is not what the diagnostic is about, so removing it drops part of a comment (SHARED-FIX-003). The syntax tree does not show whether a repair took such text along: `<placeholder>a</placeholder the file` is read the same way whether the next `>` belongs to the tag or to the sentence behind it. The author corrects the tag by hand.

Example — RH8204; the `/>` is not written, with a `/` and without one, in front of an end tag, and with nothing behind the tag:

```csharp
class C
{
    /// <summary>
    /// Reads {|RH8204:<placeholder / the file
    /// and the folder|}
    /// </summary>
    void Read()
    {
    }

    /// <summary>Loads {|RH8204:<placeholder the file|}</placeholder></summary>
    void Load()
    {
    }

    /// <summary>Saves {|RH8204:<placeholder /|}</summary>
    void Save()
    {
    }
}
```

is reported, and no code fix is offered.

Example — RH8204; the closing `>` or `/>` is not written, and the parser closes the tag — an end tag, a start tag, and the tag of an empty element — at a later `>` or `/>` of the text:

```csharp
class C
{
    /// <summary>
    /// Reads {|RH8204:<placeholder>a</placeholder the file
    /// where a >|} b
    /// </summary>
    void Read()
    {
    }

    /// <summary>
    /// Loads {|RH8204:<placeholder / the file
    /// where a > b</placeholder>|} again
    /// </summary>
    void Load()
    {
    }

    /// <summary>
    /// Saves {|RH8204:<placeholder / the file
    /// and the folder/>|} again
    /// </summary>
    void Save()
    {
    }
}
```

is reported, and no code fix is offered.

Example — RH8202:

```csharp
class C
{
    /// {|RH8202:<value / the file
    /// and the folder|}
    /// <remarks>Text</remarks>
    void Run()
    {
    }

    /// {|RH8202:<value>Text</value the file
    /// where a >|} b
    /// <remarks>Text</remarks>
    void Stop()
    {
    }
}
```

is reported, and no code fix is offered.

Example — RH8107; in the last two comments, the `>` of the end tag is not written, and the text behind it runs up to a `<` and up to a `>`:

```csharp
class C
{
    /// {|RH8107:<returns / the file
    /// and the folder|}
    /// <remarks>Text</remarks>
    void Run()
    {
    }

    /// {|RH8107:<returns>Nothing</returns the file
    /// and the folder|}
    /// <remarks>Text</remarks>
    void Stop()
    {
    }

    /// {|RH8107:<returns>Nothing</returns the file
    /// where a >|} b
    /// <remarks>Text</remarks>
    void Wait()
    {
    }
}
```

is reported, and no code fix is offered.

Example — RH8204; the quote of an attribute value is not closed, so the element runs to the end of the comment:

```csharp
class C
{
    /// <summary>Runs</summary>
    /// <placeholder id="1 the file
    /// <remarks>Text</remarks>
    void Run()
    {
    }
}
```

is reported from `<placeholder` through the line break at the end of the last line of the comment, and no code fix is offered.

Example — RH8204; an attribute value without quotes is a repair, and the same value in quotes, also with a `<` or `>` in it, is none:

```csharp
class C
{
    /// <summary>Reads {|RH8204:<placeholder id=1/>|} the file</summary>
    void Read()
    {
    }

    /// <summary>Loads {|RH8204:<placeholder id="1"/>|} the file</summary>
    void Load()
    {
    }

    /// <summary>Saves {|RH8204:<placeholder id="a<b>c">the</placeholder>|} file</summary>
    void Save()
    {
    }
}
```

```csharp
class C
{
    /// <summary>Reads {|RH8204:<placeholder id=1/>|} the file</summary>
    void Read()
    {
    }

    /// <summary>Loads  the file</summary>
    void Load()
    {
    }

    /// <summary>Saves the file</summary>
    void Save()
    {
    }
}
```

Example — RH8204; complete tags, with the `/>` on the line of the tag or on the next one, and an element next to and around one with a repaired tag:

```csharp
class C
{
    /// <summary>Reads {|RH8204:<placeholder/>|} the file</summary>
    void Read()
    {
    }

    /// <summary>
    /// Loads {|RH8204:<placeholder
    /// />|} the file
    /// </summary>
    void Load()
    {
    }

    /// <summary>Saves {|RH8204:<placeholder>the</placeholder>|} file</summary>
    /// <remarks>Slow {|RH8204:<placeholder / text|}</remarks>
    void Save()
    {
    }

    /// <summary>Opens {|RH8204:<placeholder>a <c / the file</placeholder>|} again</summary>
    void Open()
    {
    }
}
```

```csharp
class C
{
    /// <summary>Reads  the file</summary>
    void Read()
    {
    }

    /// <summary>
    /// Loads  the file
    /// </summary>
    void Load()
    {
    }

    /// <summary>Saves the file</summary>
    /// <remarks>Slow {|RH8204:<placeholder / text|}</remarks>
    void Save()
    {
    }

    /// <summary>Opens a <c / the file again</summary>
    void Open()
    {
    }
}
```
