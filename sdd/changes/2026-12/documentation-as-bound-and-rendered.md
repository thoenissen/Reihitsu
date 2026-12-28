# The documentation rules judge parameters and text by what the reader sees

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8030-001, RH8030-002, RH8031-001, RH8031-002, RH8031-003, RH8101-001, RH8306-001, SHARED-DOC-009, SHARED-DOC-010, SHARED-DOC-012, SHARED-DOC-014, SHARED-DOC-015, SHARED-DOC-022, SHARED-DOC-024, SHARED-DOC-026 (changed); RH8030-003 (added); SHARED-DIAG-001 (not changed, the code is corrected to it) |
| Depends on | [The documentation rules judge the documentation the compiler writes](documentation-as-compiled.md), [Documentation rules report on every declaration that can be documented](documentation-rules-every-declaration.md) |

## What

- **Parameters.** A `<param>` or `<typeparam>` element documents a parameter for RH8032, RH8033, RH8101, and RH8108 only when its tag is written in lower case and is in no XML namespace, as for every other documentation element (SHARED-DOC-012, SHARED-DOC-024). The `name` attribute has to be exactly the parameter's name, as before; the spec now says so for every form of the attribute.
- **Text.** A summary, or a description of a parameter, a type parameter, or a return value, has text only when something in it shows text. Empty markup, XML comments, processing instructions, and characters that show nothing are no text; a CDATA section with text and an element that refers to something, such as `<see cref="A"/>` or a link with an address, are (SHARED-DOC-010). The elements that stand for text do so only when their tag is written in lower case.
- **Several summaries.** RH8030 and RH8031 report every summary without text, whatever other summaries the declaration has, and report the `<include>` element that brings in such a summary. RH8030 also checks later documentation comments.
- **Explicit interface implementations.** RH8030 checks a summary that is written on one. It still needs none.
- **`__arglist`.** RH8101 does not report it.
- **RH8306.** XML comments and processing instructions are left out of the text the rule judges, instead of counting as a gap.
- **Generated parts.** In a part of a partial type marked `[GeneratedCode]`, on the part itself and on everything inside it, these ten rules report nothing: RH8030, RH8031, RH8032, RH8033, RH8101, RH8104, RH8106, RH8108, RH8111, and RH8306. That holds for what this change newly reports and for what these rules reported there before. This is a correction: SHARED-DIAG-001 already forbids these reports.
- **Nested parts inside a marked part.** A part of a partial type that lies inside a type declaration marked `[GeneratedCode]` is generated code, like a part in a generated file. This holds for every rule that judges a partial type by its parts: its documentation neither documents the type nor, when its XML is malformed, changes what the hand-written parts say, and the report that the type is undocumented stands on a hand-written part (SHARED-DOC-026). The rules are RH8001 to RH8010, RH8035, RH8036, and RH8108, and, for malformed XML, RH8030 and RH8101.

Nothing changes for these neighbours:

- a parameter whose `<param>` element has a `name` that is not exactly its name, such as `name=" value "`, `name="va&#x200B;lue"`, `name="v\u0061lue"`, or `name="value x"`: RH8032, RH8033, RH8101, and RH8108 report it as before, and RH8102 and RH8109 judge such an element as before;
- `<param name="value">` as the only element of an indexer with a setter: RH8102 reports it because of its position (SHARED-DOC-021);
- an empty summary on one of several merged `extension` blocks: RH8031 reports it, although another block has a summary with text;
- an empty summary on an explicit interface implementation whose documentation is malformed XML: nothing reports it, as the compiler discards that documentation (SHARED-DOC-025);
- a summary without text that an `<Include>` element, in this casing, brings in at the top level: RH8030 reports nothing. For a summary that is empty or holds only white space, RH8031 reports the `extension` keyword when nothing else documents the declaration, as before; for one that has content but no text, that report is new (entry 2);
- a summary or description without text whose `<include>` element SHARED-DOC-010 does not cover because it uses a namespace prefix declared only outside it: it is not reported;
- the parts of a partial method, property, indexer, or event: each is judged by its own comments;
- a parameter element in any casing, which keeps a union unjudged (SHARED-DOC-019);
- the rule pages: what they say holds as before.

## Why

The rules counted what is written, not what the reader gets. `<PARAM>` described a parameter although `<SUMMARY>` was no summary. `<summary><para/></summary>` passed, although the tooltip it produces is as empty as that of `<summary></summary>`. Of two summaries, an empty one was reported or not depending on which stood first, and a blank line in front of it hid it from RH8030.

## Visible output changes

Every input compiles. *Before* is the output of the rules before this change. Unless a table shows it, a diagnostic of another rule on the same code does not change.

### 1. `<param>` and `<typeparam>` in another casing or in a namespace

```csharp
/// <summary>Service</summary>
public class Service
{
    /// <summary>Runs</summary>
    /// <PARAM name="value">Value</PARAM>
    public void Casing(int value) { }

    /// <summary>Runs</summary>
    /// <x:param xmlns:x="urn:x" name="value">Value</x:param>
    public void Prefix(int value) { }

    /// <summary>Runs</summary>
    /// <param xmlns="urn:x" name="value">Value</param>
    public void Namespace(int value) { }

    /// <summary>Runs</summary>
    /// <TYPEPARAM name="T">Element</TYPEPARAM>
    public void Generic<T>() { }
}

/// <summary>Extensions</summary>
public static class Extensions
{
    /// <summary>Arrays</summary>
    /// <TypeParam name="T">Element</TypeParam>
    /// <Param name="values">Values</Param>
    extension<T>(T[] values) { }
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8101 on `value` of `Casing`, `Prefix`, and `Namespace` | not reported | reported |
| RH8108 on `T` of `Generic` | not reported | reported |
| RH8033 on `T` and RH8032 on `values` of the extension block | not reported | reported |

RH8205 reports the names in another casing, before and after. An element that an included file writes this way changes the same way.

### 2. What counts as text

```csharp
/// <summary><!-- later --></summary>
public class A { }

/// <summary><para/></summary>
public class B { }

/// <summary><c></c></summary>
public class C { }

/// <summary><?pi ?></summary>
public class D { }

/// <summary><see/></summary>
public class E { }

/// <summary>&#x200B;</summary>
public class F { }

/// <summary>&#x7F;</summary>
public class G { }

/// <summary><![CDATA[ ]]></summary>
public class H { }

/// <summary><![CDATA[Reads a < b]]></summary>
public class I { }

/// <summary><c>Text</c></summary>
public class J { }

/// <summary><see cref="A"/></summary>
public class K { }

/// <summary><see langword="null"/></summary>
public class L { }

/// <summary><inheritdoc cref="J"/></summary>
public class M { }

/// <summary>&#x3164;</summary>
public class N { }

/// <summary><see cref="A"></see></summary>
public class O { }

/// <summary><see cref="A"> </see></summary>
public class P { }

/// <summary><see langword=""/></summary>
public class Q { }

/// <summary><SEE cref="A"/></summary>
public class R { }

/// <summary><a href="https://example.com"/></summary>
public class S { }

/// <summary><a href="https://example.com"></a></summary>
public class T { }

/// <summary><a href="https://example.com"> </a></summary>
public class U { }

/// <summary><a/></summary>
public class V { }

/// <summary><img src="a.png"/></summary>
public class W { }

/// <summary><Inheritdoc cref="J"/></summary>
public class X { }

/// <summary><see cref=""/></summary>
public class Y { }

/// <summary><see cref="T:"/></summary>
public class Z { }

/// <summary><see cref="Nope"/></summary>
public class AA { }

/// <summary><see xmlns:x="urn:x"/></summary>
public class AB { }

/// <summary><see xmlns="urn:x"/></summary>
public class AC { }

/// <summary><see xmlns=""/></summary>
public class AD { }

/// <summary><paramref cref=""/></summary>
public class AE { }

/// <summary><paramref cref="T:"/></summary>
public class AF { }

/// <summary><typeparamref cref=""/></summary>
public class AG { }

/// <summary><typeparamref cref="T:"/></summary>
public class AH { }

/// <summary><paramref cref="T:System.String"/></summary>
public class AI { }

/// <summary><paramref name="value"/></summary>
public class AJ { }
```

| Summary of | Before | After |
|---|---|---|
| `A` to `H` | not reported | RH8030 on `<summary>` |
| `I` to `O`, `S`, `T`, `AA`, `AB`, `AI`, and `AJ` | not reported | not reported |
| `P`, `Q`, `R`, `U` to `Z`, and `AC` to `AH` | not reported | RH8030 on `<summary>` |

RH8205 reports the names in another casing, `SEE` and `Inheritdoc`, before and after.

The other rules about text change the same way:

```csharp
/// <summary>Container</summary>
/// <typeparam name="T"><para/></typeparam>
public class Container<T>
{
    /// <summary>Counts</summary>
    /// <param name="a"><!-- later --></param>
    /// <param name="b"><![CDATA[a < b]]></param>
    /// <returns>&#x200B;</returns>
    public int Count(int a, int b) => 0;
}

/// <summary>Extensions</summary>
public static class Extensions
{
    /// <summary><para/></summary>
    /// <param name="value">Value</param>
    extension(string value) { }
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8111 on `<typeparam>` | not reported | reported |
| RH8104 on `<param name="a">` | not reported | reported |
| RH8104 on `<param name="b">` | not reported | not reported |
| RH8106 on `<returns>` | not reported | reported |
| RH8031 on `<summary>` of the extension block | not reported | reported |

An `<include>` element counts by what it brings in. With a file `docs.xml` next to the source:

```xml
<doc>
    <words><c>From the file</c></words>
    <empty><para/></empty>
    <markup><summary><para/></summary></markup>
    <blank><summary>&#x200B;</summary></blank>
    <nothing><see cref=""/></nothing>
    <unresolved><see cref="Nope"/></unresolved>
</doc>
```

```csharp
/// <summary><include file='docs.xml' path='doc/words/*'/></summary>
public class A { }

/// <summary><include file='docs.xml' path='doc/empty/*'/></summary>
public class B { }

/// <summary><include file='missing.xml' path='doc/words/*'/></summary>
public class C { }

/// <summary><include file='missing.xml' path='doc/words/*'>Text</include></summary>
public class D { }

/// <summary><Include file='docs.xml' path='doc/words/*'/></summary>
public class E { }

/// <summary><include file='docs.xml' path='doc/nothing/*'/></summary>
public class F { }

/// <summary><include file='docs.xml' path='doc/unresolved/*'/></summary>
public class G { }

/// <summary>Extensions</summary>
public static class Extensions
{
    /// <include file='docs.xml' path='doc/markup/*'/>
    extension(string value) { }

    /// <Include file='docs.xml' path='doc/markup/*'/>
    extension(int value) { }

    /// <Include file='docs.xml' path='doc/blank/*'/>
    extension(long value) { }
}
```

| Declaration | Before | After |
|---|---|---|
| `A`, `D`, and `G` | not reported | not reported |
| `B`, `C`, `E`, and `F` | not reported | RH8030 on `<summary>` |
| the extension block of `string` | not reported | RH8031 on the `<include>` element, as for an included `<summary></summary>` (entry 3) |
| the extension blocks of `int` and `long` | not reported | RH8031 on `extension`, as for a `<summary></summary>` that `<Include>` brings in, before and after |

RH8205 reports `Include`, before and after.

When the compiler leaves an `<include>` element in place and keeps a `*` that starts a line in it, SHARED-DOC-010 does not specify whether that `*` counts as text. The output for a summary or description that holds nothing else can therefore change, and depends on the other lines of the comment. For example, this summary was not reported before, and RH8030 reports it now; with the line start `**` in the element, it is not reported, before and after:

```csharp
/** <summary><include file='missing.xml' path='doc'>
 * </include>
 </summary> */
public class A { }
```

### 3. Several summaries, and summaries outside the first comment

`empty.xml` holds `<doc><summary></summary></doc>`, and `both.xml` holds `<doc><summary></summary><summary>Text</summary></doc>`.

```csharp
/// <summary></summary>
/// <summary>Text</summary>
public class A { }

/// <summary>Text</summary>
/// <summary></summary>
public class B { }

/// <summary>Text</summary>

/// <summary></summary>
public class C { }

/// <remarks>Remarks</remarks>

/// <summary></summary>
public class D { }

/// <summary></summary>
/// <summary></summary>
public class E { }

/// <summary></summary>
public partial class F { }

/// <summary>Text</summary>
public partial class F { }

/// <include file='empty.xml' path='doc/*'/>
public class G { }

/// <include file='both.xml' path='doc/*'/>
public class H { }

/// <summary>Text</summary>
/// <include file='empty.xml' path='doc/*'/>
public class I { }
```

| Class | RH8030 before | RH8030 after |
|---|---|---|
| `A` | on the empty summary | on the empty summary |
| `B`, `C`, and `D` | not reported | on the empty summary |
| `E` | on the first summary | on both summaries |
| `F` | on the empty summary | on the empty summary |
| `G`, `H`, and `I` | not reported | on the `<include>` element |

```csharp
/// <summary>Extensions</summary>
public static class Extensions
{
    /// <summary></summary>
    /// <summary>Text values</summary>
    extension(string value) { }

    /// <summary>Integer values</summary>
    /// <summary></summary>
    extension(int value) { }

    /// <summary>Long values</summary>

    /// <summary></summary>
    extension(long value) { }

    /// <summary></summary>
    /// <summary></summary>
    extension(char value) { }
}
```

| Extension declaration | RH8031 before | RH8031 after |
|---|---|---|
| `string` | on the empty summary | on the empty summary |
| `int` and `long` | not reported | on the empty summary |
| `char` | on the first summary | on both summaries |

The same for a summary that an `<include>` element brings in on an extension declaration:

```csharp
/// <summary>Extensions</summary>
public static class Extensions
{
    /// <include file='empty.xml' path='doc/*'/>
    extension(string value) { }

    /// <summary>Integer values</summary>
    /// <include file='empty.xml' path='doc/*'/>
    extension(int value) { }

    /// <inheritdoc cref="Extensions"/>
    /// <include file='empty.xml' path='doc/*'/>
    extension(byte value) { }

    /// <include file='empty.xml' path='doc/*'/>
    extension(long value) { }

    extension(long value) { }

    /// <include file='empty.xml' path='doc/*'/>
    extension(char value) { }

    /// <summary>Characters</summary>
    extension(char value) { }
}
```

| Extension declaration | RH8031 before | RH8031 after |
|---|---|---|
| `string` | on `extension` | on the `<include>` element |
| `int` and `byte` | not reported | on the `<include>` element |
| `long`, merged by the compiler | on both `extension` keywords | on the `<include>` element only |
| `char`, merged by the compiler | not reported | on the `<include>` element |

When the block with the `<include>` element stands in a part marked `[GeneratedCode]`, nothing is reported on either block; entry 7 shows it.

### 4. Markup inside the summary of a property or indexer

```csharp
public class Box
{
    /// <summary>Gets<!-- c -->value</summary>
    public int A => 0;

    /// <summary>Value.<!-- c --></summary>
    public int B => 0;

    /// <summary>Gets<?pi ?>value</summary>
    public int C => 0;

    /// <summary>Gets<see cref="Box"/>value</summary>
    public int D => 0;

    /// <summary><para>Gets value</para></summary>
    public int E => 0;

    /// <summary>Gets&#32;value</summary>
    public int F => 0;

    /// <summary>Value&#46;</summary>
    public int G => 0;

    /// <summary><![CDATA[Gets value]]></summary>
    public int H => 0;

    /// <summary>Ge<!-- c -->ts value</summary>
    public int I => 0;
}
```

| Summary of | RH8306 before | RH8306 after |
|---|---|---|
| `A` and `C`, which read `Getsvalue` | reported | not reported |
| `B` and `D` | reported | reported |
| `E`, `F`, `G`, and `H` | not reported | not reported |
| `I`, which reads `Gets value` | not reported | reported |

### 5. An empty summary on an explicit interface implementation

```csharp
/// <summary>Resource</summary>
public class Resource : System.IDisposable, System.ICloneable
{
    /// <summary></summary>
    void System.IDisposable.Dispose() { }

    object System.ICloneable.Clone() => null;
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8030 on the summary of `Dispose` | not reported | reported |
| RH8021 on `Dispose` and `Clone` | not reported | not reported |

### 6. `__arglist`

```csharp
/// <summary>Service</summary>
public static class Service
{
    /// <summary>Runs</summary>
    /// <param name="a">A</param>
    public static void Run(int a, __arglist) { }
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8101 on `__arglist` | reported | not reported |

### 7. A part marked `[GeneratedCode]`

A correction: the unchanged requirement SHARED-DIAG-001 already demands this output. `empty.xml` is the file of entry 3, and `docs.xml` that of entry 2.

Elements without text:

```csharp
using System.CodeDom.Compiler;

/// <summary>Buffer</summary>
/// <typeparam name="T">Element</typeparam>
/// <param name="size">Size</param>
public partial class Buffer<T>(int size) { }

/// <summary></summary>
/// <typeparam name="T"></typeparam>
/// <param name="size"></param>
[GeneratedCode("Generator", "1.0")]
public partial class Buffer<T>
{
    /// <summary></summary>
    /// <typeparam name="TItem"></typeparam>
    /// <param name="start"></param>
    /// <returns></returns>
    public int Count<TItem>(int start) => 0;

    /// <summary></summary>
    public class Entry { }
}

/// <summary>Extensions</summary>
public static partial class Extensions { }

[GeneratedCode("Generator", "1.0")]
public static partial class Extensions
{
    /// <summary></summary>
    extension(string value) { }

    /// <include file='empty.xml' path='doc/*'/>
    extension(int value) { }
}
```

| Diagnostic in the marked parts | Before | After |
|---|---|---|
| RH8030 on the summaries of `Buffer`, `Count`, and `Entry` | reported | not reported |
| RH8111 on `<typeparam>` of `Buffer` and `Count` | reported | not reported |
| RH8104 on `<param>` of `Buffer` and `Count` | reported | not reported |
| RH8106 on `<returns>` of `Count` | reported | not reported |
| RH8031 on `<summary>` of the extension block of `string` | reported | not reported |
| RH8031 on `extension` of the extension block of `int` | reported | not reported |
| RH8032 on `value` of both extension blocks, which no `<param>` element describes | reported | not reported |

Parameters, extension declarations, and the summary of a property:

```csharp
using System.CodeDom.Compiler;

/// <summary>Service</summary>
public partial class Service { }

/// <remarks>Remarks</remarks>
[GeneratedCode("Generator", "1.0")]
public partial class Service(int size)
{
    /// <summary>Runs</summary>
    /// <PARAM name="value">Value</PARAM>
    public void Casing(int value) { }

    /// <summary>Runs</summary>
    /// <TYPEPARAM name="T">Element</TYPEPARAM>
    public void Generic<T>() { }

    /// <summary>Runs</summary>
    public void Missing<T>(int value) { }

    /// <summary>Ge<!-- c -->ts value</summary>
    public int Joined => 0;

    /// <summary>Gets the size</summary>
    public int Size => 0;
}

/// <summary>Extensions</summary>
public static partial class Extensions { }

[GeneratedCode("Generator", "1.0")]
public static partial class Extensions
{
    /// <summary>Arrays</summary>
    /// <TypeParam name="T">Element</TypeParam>
    /// <Param name="values">Values</Param>
    extension<T>(T[] values) { }

    /// <summary>Lists</summary>
    extension<T>(System.Collections.Generic.List<T> values) { }

    /// <Include file='docs.xml' path='doc/markup/*'/>
    /// <param name="value">Value</param>
    extension(string value) { }

    extension(long value) { }
}
```

| Diagnostic in the marked parts | Before | After |
|---|---|---|
| RH8101 on `value` of `Casing` and RH8108 on `T` of `Generic`, as in entry 1 | not reported | not reported |
| RH8101 on `size` of `Service` and on `value` of `Missing` | reported | not reported |
| RH8108 on `T` of `Missing` | reported | not reported |
| RH8306 on the summary of `Joined`, as in entry 4 | not reported | not reported |
| RH8306 on the summary of `Size` | reported | not reported |
| RH8033 on `T` and RH8032 on `values` of the extension block of `T[]`, as in entry 1 | not reported | not reported |
| RH8033 on `T` and RH8032 on `values` of the extension block of `List<T>` | reported | not reported |
| RH8031 on `extension` of the extension block of `string`, as in entry 2 | not reported | not reported |
| RH8031 on `extension` of the extension block of `long`, which has no documentation | reported | not reported |

What entries 1 to 5 newly report is not reported in a marked part either. The same code on a hand-written part next to a marked one is reported as on any other declaration.

One report on a hand-written part disappears: RH8031 on the `extension` keyword of a block without a summary, when the compiler merges the block with one in a marked part whose `<include>` element brings in a summary without text. That summary counts for every merged declaration, as entry 3 shows for `long`, and the report on the `<include>` element is left out because it stands in the marked part. So nothing reports the missing text:

```csharp
using System.CodeDom.Compiler;

/// <summary>Extensions</summary>
public static partial class Extensions
{
    extension(string value) { }

    /// <remarks>Remarks</remarks>
    extension(int value) { }

    extension(long value) { }
}

[GeneratedCode("Generator", "1.0")]
public static partial class Extensions
{
    /// <include file='empty.xml' path='doc/*'/>
    extension(string value) { }

    /// <include file='empty.xml' path='doc/*'/>
    extension(int value) { }

    /// <summary></summary>
    extension(long value) { }
}
```

| Extension declaration | RH8031 before | RH8031 after |
|---|---|---|
| `string` and `int`, hand-written | on `extension` | not reported |
| `string` and `int`, marked | on `extension` | not reported |
| `long`, hand-written, merged with a written empty summary | not reported | not reported |
| `long`, marked | on the empty summary | not reported |

### 8. A part of a nested type inside a part marked `[GeneratedCode]`

```csharp
using System.CodeDom.Compiler;

[GeneratedCode("Generator", "1.0")]
public partial class Outer
{
    /// <summary>Text</summary>
    public partial class Generic<T> { }

    /// <typeparam name="T">Element</typeparam>
    public partial class Described<T> { }

    /// <summary>Text</summary>
    public partial class Documented { }

    public partial class Undocumented { }

    /// <remarks>a & b</remarks>
    public partial class Malformed<T> { }

    public partial class Generated { }

    public partial class Generated { }
}

/// <summary>Outer</summary>
public partial class Outer
{
    /// <summary>Text</summary>
    public partial class Generic<T> { }

    /// <summary>Text</summary>
    public partial class Described<T> { }

    public partial class Documented { }

    public partial class Undocumented { }

    /// <summary>Text</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="size">Size</param>
    public partial class Malformed<T>(int size) { }
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8108 on `T` of `Generic` | on the part in the marked part of `Outer` | on the hand-written part |
| RH8108 on `T` of `Described` | not reported | on the hand-written part |
| RH8001 on `Documented` | not reported | on the hand-written part |
| RH8001 on `Undocumented` | on the part in the marked part of `Outer` | on the hand-written part |
| RH8001 on `Malformed` and RH8108 on its `T` | on the part in the marked part of `Outer` | not reported |
| RH8101 on `size` of `Malformed` | reported | not reported |
| RH8001 on `Generated`, which has no hand-written part | on its first part | not reported |

RH8002 to RH8010 change like RH8001.

Unions, which RH8108 judges like the classes above:

```csharp
using System.CodeDom.Compiler;

[GeneratedCode("Generator", "1.0")]
public partial class Outer
{
    /// <summary>Text</summary>
    public partial union Figure { }

    public partial union Shape { }
}

/// <summary>Outer</summary>
public partial class Outer
{
    public partial union Figure(int, string);

    public partial union Shape(int, string);
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8035 on `Figure` | not reported | on the hand-written part |
| RH8035 on `Shape` | on the part in the marked part of `Outer` | on the hand-written part |

RH8036 changes in the same way for private unions.

An empty summary next to malformed XML:

```csharp
using System.CodeDom.Compiler;

[GeneratedCode("Generator", "1.0")]
public partial class Outer
{
    /// <remarks>a & b</remarks>
    public partial class Nested { }
}

/// <summary>Outer</summary>
public partial class Outer
{
    /// <summary></summary>
    public partial class Nested { }
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8001 on `Nested` | on the part in the marked part of `Outer` | not reported |
| RH8030 on the summary of the hand-written part of `Nested` | not reported | reported |

RH8030 reports an `<include>` element that brings in an empty summary in the same way (entry 3).

With the attribute on the nested part itself, all these rules already treat that part as generated code, so this entry changes nothing for it.

## Decisions

### Only `<param>` and `<typeparam>` in lower case and without a namespace count

Decided by the maintainer for RH8032, RH8033, RH8101, and RH8108; the list is complete. The compiler and the editor accept `<PARAM>` as well, but every other documentation tag already counts only in this spelling.

### A `name` that is not exactly the parameter's name documents nothing

Decided by the maintainer for the same four rules; the list is complete. The compiler accepts white space around the name, a Unicode escape sequence, and a format character without a warning, but the editor shows no description for the parameter, and no other documentation rule would point that out. The value is compared after its character references are decoded, as before: `name="valu&#101;"` is the name `value`, and the editor finds it.

### What counts as text

Decided by the maintainer for the text of `<summary>` (RH8030, RH8031), `<param>` (RH8104), `<returns>` (RH8106), and `<typeparam>` (RH8111); the list is complete. An element without content counts only when it stands for text: `<see>`, `<seealso>`, `<paramref>`, and `<typeparamref>` that name something, `<a>` with an address, `<inheritdoc>`, and an `<include>` that brings text in. Each of them does so only when it is written in lower case, also where the compiler and the editor accept another casing, as they do for `<Include>`. Every other element counts by the text inside it. A character that shows nothing, a format or control character, counts as white space; U+3164 and U+2800 count as text. A CDATA section counts by its characters, because the editor shows them.

These cases follow from the answer:

- `<see langword=""/>` names nothing, and `<see cref="A"> </see>` shows only the blank between its tags, so neither is text; `<see cref="A"></see>` is the same element as `<see cref="A"/>`, and the editor shows the name.
- `<a>` is judged like `<see>`, since the editor shows its address in the same way: `<a href="…"> </a>` shows only the blank, and `<a/>` nothing. The editor shows no attribute of an `<img>`.
- The `cref` of a `<see>`, `<seealso>`, or `<a>` counts by what stands behind its prefix, the first character and a colon, because the editor shows only that. The compiler writes `!:` in front of a name it cannot bind, so `<see cref=""/>` becomes `<see cref="!:"/>` and shows nothing, whether it is written or comes from an included file; `<see cref="Nope"/>` becomes `<see cref="!:Nope"/>` and shows `Nope`.
- The declaration of a prefix is an attribute with a value, and the editor shows it: `urn:x` for `<see xmlns:x="urn:x"/>`. `<see xmlns="urn:x"/>` is in a namespace and so no documentation element, and `<see xmlns=""/>` has an empty value.
- A summary that has content but no text is no summary with text for RH8031 either where an `<Include>` element at the top level brings it in. That element has no standing as an `<include>`, so the diagnostic is on the `extension` keyword, where it is for `<summary></summary>`.
- An `<include>` that brings nothing in is left in place by the compiler, for example when the file is missing, and then counts by the text inside it like every other element, so `D` in the example with `docs.xml` has text. SHARED-DOC-010 does not cover a `*` that starts a line there and that the compiler keeps.
- What an `<include>` brings in is judged as the compiler writes it, unless the element uses a namespace prefix declared only outside it, which SHARED-DOC-010 does not cover. An `<Include>` inside the included file is expanded by then, so its content counts.

Also decided by the maintainer, for the same rules: a `<paramref>` or `<typeparamref>` whose `cref` names nothing is no text, although the editor shows the bare prefix for it, `!:` for `cref=""` and `T:` for `cref="T:"`. The lists of rules and of tags are complete. `<paramref cref="T:System.String"/>`, for which the editor shows `T:System.String`, and `<paramref name="value"/>` name something and are text.

### Every summary without text is reported

Decided by the maintainer for RH8030 and RH8031, whatever other summaries the declaration has. The editor shows only the first summary, so the tooltip can be empty although a text exists. The diagnostic of an included summary is on the `<include>` element, for RH8030 and for RH8031. For RH8031, an included empty summary therefore counts as a summary like a written one, so neither the declaration nor one merged with it is reported for having none. An `<include>` element that brings in an empty summary next to one with text is reported for the same reason, once, because the element is one place in the source.

### Only XML comments and processing instructions disappear from the text of RH8306

Decided by the maintainer: text inside a nested element or a CDATA section, and character references, stay as they are read today. The summary of `I` in entry 4 follows from it, since a comment inside a word disappears like any other.

### An empty summary on an explicit interface implementation is reported

Decided by the maintainer: such an implementation needs no documentation, but a summary that is written on it has to say something.

### `__arglist` is not reported

Decided by the maintainer for RH8101: no `<param>` element can name it.

### The ten rules of entry 7 report nothing in a part marked `[GeneratedCode]`

This follows from SHARED-DIAG-001, which forbids every report in code marked with the attribute, and from SHARED-DOC-026, which names a marked part of a partial type as generated code; both already said so before this change. The compiler hides reports in a marked type or member, but not in a marked part of a type with several parts, so the rules reported there. Each of the ten rules now reports nothing in such a part, on the same condition. The reports of other rules in such a part are outside this decision.

### A nested part inside a marked part is generated code

Decided by the maintainer for every rule that judges a partial type by its parts: the rules that require a type to be documented, RH8001 to RH8010, RH8035, and RH8036; RH8108; and, for malformed XML, RH8030 and RH8101. The list is complete. What makes the part generated is the attribute on the type declaration around it, at any depth, so a nested part in a hand-written part of the same outer type stays hand-written. Before, only an attribute on the nested part itself counted, so the report could stand in code that a generator rewrites, or be missing because a generator had written a summary or malformed XML.

Two rows of entry 8 follow from the answer: `Described`, whose only description of `T` is generated, and `Generated`, for which no hand-written part is left to carry a report.

## Alternatives considered

- **Count a parameter as documented exactly when the compiler binds the element** — rejected by the maintainer: the compiler binds `<PARAM name="value">` and `name=" value "`, but the first is spelled like no other tag that counts, and the editor finds no description under the second.
- **Count a CDATA section as no text** — rejected by the maintainer: the reader sees its characters.
- **Report an empty summary only when no other summary has text** — rejected by the maintainer: the tooltip of `A` and `F` in entry 3 is empty, and an empty `<returns>` element next to one with text is reported as well.
- **Report an included empty summary of an extension declaration on the `extension` keyword, and not at all next to a text or `<inheritdoc>`** — rejected by the maintainer: a written `<summary></summary>` in the place of the `<include>` element is reported in each of these cases, and RH8030 reports the `<include>` element.
- **Count a link by the text between its tags only** — rejected by the maintainer: the editor shows the address of `<a href="…"/>` as it does for `<see href="…"/>`.
- **Count `<SEE>` and `<Include>` as text because the compiler or the editor accepts them** — rejected by the maintainer: every other documentation tag counts in lower case only.
- **Judge RH8306 on the text as the reader sees it** — rejected by the maintainer: it adds reports for rare spellings only.
- **Count white space inside a `<see>` element as nothing** — rejected: the editor then shows the blank and not the name.
- **Count a nested part as generated only when it carries the attribute itself** — rejected by the maintainer: its generated summary would keep the hand-written part from being reported, and RH8108, which reports nothing in a marked part, would then report a type parameter nowhere.
- **Leave unions, and an empty summary next to malformed XML, as they were** — rejected by the maintainer: a union is documented by the same rules as a class, and nobody would be told about the empty summary.
- **Leave only the new reports out of a marked part, and keep those the rules made there before** — rejected: it needs a second condition to tell them apart, and keeps reports that SHARED-DIAG-001 forbids.
