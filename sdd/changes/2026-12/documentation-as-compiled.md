# The documentation rules judge the documentation the compiler writes

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH8001-002, RH8002-002, RH8003-002, RH8004-002, RH8005-002, RH8006-002, RH8007-002, RH8008-002, RH8009-002, RH8010-002, RH8030-001, RH8031-001, RH8031-002, RH8031-003, RH8035-002, RH8036-002, RH8101-001, RH8104-001, RH8105-001, RH8106-001, RH8107-001, RH8107-006, RH8108-001, RH8108-002, RH8111-001, RH8201-001, RH8201-004, RH8201-005, RH8202-001, RH8202-003, RH8203-001, RH8203-002, RH8203-004, RH8204-001, RH8305-001, RH8306-001, RH8309-001, RH8309-003, RH8309-007, RH8309-008, SHARED-DIAG-004, SHARED-DOC-001, SHARED-DOC-002, SHARED-DOC-004, SHARED-DOC-005, SHARED-DOC-006, SHARED-DOC-007, SHARED-DOC-011, SHARED-DOC-012, SHARED-DOC-013, SHARED-DOC-015, SHARED-DOC-016, SHARED-DOC-017, SHARED-DOC-018, SHARED-DOC-019, SHARED-DOC-020, SHARED-DOC-022 (changed); SHARED-DOC-024, SHARED-DOC-025, SHARED-DOC-026, SHARED-DOC-027, SHARED-DOC-028 (added) |
| Depends on | [The rules that require documentation elements judge each part of a partial member by its own documentation](partial-member-part-documentation.md), [A comment that documents nothing is an ordinary comment, wherever it stands](comment-that-documents-nothing.md), [A new rule reports documentation tags that are not written in lower case](documentation-tag-casing.md), [The formatter recognizes documentation tags by their exact XML name](formatter-tag-casing.md) |

## What

A declaration counts as documented exactly when the documentation the compiler writes for it has a `<summary>` or an `<inheritdoc>` element at its top level. The rules that check a written element look at the comments that make up this documentation.

- **Comments the compiler ignores.** A `///` or `/** */` comment that documents nothing (SHARED-COMMENT-001) documents no declaration, and none of its elements is reported (SHARED-DOC-004).
- **Joined comments.** Several documentation comments with only white space between them are one documentation. The rules that check a written element check all of them (SHARED-DOC-027), and RH8309 compares the order across them and reports at most one element.
- **Tag names.** An element is a documentation element only when its name is written in lower case, as SHARED-DOC-024 states, and the element is in no XML namespace, as SHARED-DOC-023 defines it. RH8204 alone keeps reporting `<placeholder>` in every casing and namespace.
- **Malformed XML.** It documents nothing for the rules that require documentation; the rules that check a written element, except RH8030, keep reporting it (SHARED-DOC-025).
- **Partial types.** The hand-written parts have one documentation, the type has one group, which a generated part can decide as well, and at most one report (SHARED-DOC-026, SHARED-DOC-002).
- **Extension declarations.** RH8031 reads the same documentation as every other rule that requires a summary: `<inheritdoc>`, a later comment, an included file, and another merged declaration count.

Nothing changes for these neighbours:

- the parts of a partial method, property, indexer, event, or constructor: each is judged by its own comment (SHARED-DOC-022);
- `<Param>` and `<Typeparam>` as the description of a parameter for RH8032, RH8033, RH8101, and RH8108, and which characters count as text;
- the parameters of the primary constructor of a partial type, which RH8101 judges as before as long as the XML of every part is well-formed;
- RH8401, which [reports the `///` of every comment that documents nothing](rh8401-documents-nothing.md), but none of its elements; a comment with malformed XML in front of a declaration still counts as its documentation there;
- an empty summary in a later documentation comment, which RH8030 does not report;
- `<PlaceHolder>` and `<x:placeholder>`, which RH8204 reports as before;
- `<Code>` and `<Example>`, which keep protecting their content from RH8107 and RH8202, and a parameter element in any casing, which keeps a union unjudged, also when only a generated part holds it (SHARED-DOC-019);
- the output of the formatter, and which elements RH8305 takes for a `<summary>`; both are stated by [the change of the formatter's tag names](formatter-tag-casing.md).

## Why

The rules read the source text of the first documentation comment, ignored the case and the namespace of a tag, and judged each part of a type alone. Their verdicts differed from what the reader sees: a class whose only summary the compiler dropped passed, a documented partial type was reported for a part without a comment, and the same `<returns>` element was reported or not depending on a blank line in front of it.

## Visible output changes

Every input compiles. *Before* is the output of the rules before this change. Diagnostics that do not change are left out unless a row shows the other side of a boundary.

### 1. Malformed XML

```csharp
/// <summary>C</summary>
public class C
{
    /// <summary>Adds a & b</summary>
    /// <param name="value">Value</param>
    /// <returns>Sum</returns>
    public int Add(int value) => value;

    /// <inheritdoc/>
    /// <remarks>a & b</remarks>
    public int Subtract<T>(int value) => value;

    /// <summary>Runs</summary>

    /// <remarks>a & b</remarks>
    public void Run() { }

    /// <summary></summary>
    /// <remarks>a & b</remarks>
    public int Count;

    /// <summary>Text
    public int Size;

    /// <x:summary>Text</x:summary>
    public int Width;

    /// <summary>a & b</summary>
    /// <returns>Nothing</returns>
    public void Stop() { }

    /// <summary>a & b</summary>
    // Note
    /// <summary>Resets</summary>
    public void Reset() { }
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8020 and RH8105 on `Add` | not reported | reported |
| RH8101 on `value` of `Add` | reported | reported |
| RH8020, RH8105, RH8101 on `value`, and RH8108 on `T` of `Subtract` | not reported | reported |
| RH8203 on `<inheritdoc/>` of `Subtract` | reported | reported |
| RH8020 on `Run` | not reported | reported |
| RH8026 on `Count` | not reported | reported |
| RH8030 on `<summary></summary>` of `Count` | reported | not reported |
| RH8026 on `Size` and `Width` | not reported | reported |
| RH8020 on `Stop` | not reported | reported |
| RH8107 on `<returns>` of `Stop` | reported | reported |
| RH8020 on `Reset`, whose malformed comment the compiler ignores | not reported | not reported |

RH8001 to RH8029 and RH8031 to RH8036 change as shown for RH8020 and RH8026.

### 2. Elements of a comment the compiler ignores

```csharp
/// <summary>C</summary>
public class C
{
    /// <summary>Runs <placeholder>now</placeholder></summary>
    /// <returns>Nothing</returns>
    // Note
    /// <remarks>Slow</remarks>
    public void Run() { }

    /// <summary>Stops</summary>
    // Note
    /// <summary>Stops</summary>
    /// <returns>Nothing</returns>
    public void Stop()
    {
        /// Later: <placeholder>text</placeholder>
        var a = 0;
    }

    /// <summary>Resumes</summary>
    /// <inheritdoc/>
    // Note
    /// <summary>Resumes</summary>
    public void Resume() { }

    /// <remarks>Slow</remarks>
    // Note
    /// <inheritdoc/>
    public void Open() { }

    /// <summary>Old</summary>
    // Note
    /// <summary>Text</summary>
    public override string ToString() => "";
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8107 on `<returns>` of `Run` | reported | not reported |
| RH8204 on both `<placeholder>` elements | reported | not reported |
| RH8107 on `<returns>` of `Stop` | not reported | reported, no fix offered |
| RH8203 on `<inheritdoc/>` of `Resume` | reported | not reported |
| RH8203 on `Open` | reported on the name `Open` | reported on `<inheritdoc/>` |
| RH8201 on `ToString` | reported on the comment above `// Note` | reported on the comment below it |

The RH8201 fix replaces the comment it reports. Before:

```csharp
    /// <inheritdoc/>
    // Note
    /// <summary>Text</summary>
    public override string ToString() => "";
```

After:

```csharp
    /// <summary>Old</summary>
    // Note
    /// <inheritdoc/>
    public override string ToString() => "";
```

RH8030, RH8102 to RH8104, RH8106, RH8109 to RH8111, RH8202, and RH8306 change as shown for RH8107.

The fixes of RH8107 and RH8202 are not offered for a declaration that also has an ignored comment in front of it, as on `Stop`. Below an ignored comment, these elements were not reported before, so no fix that was offered is lost here.

### 3. Partial types

```csharp
/// <summary>Outer</summary>
public class Outer
{
    /// <summary>Documented</summary>
    public partial class A { }

    public partial class A { }

    public partial class B { }

    partial class B { }

    partial struct S { }

    internal partial struct S { }

    partial class P { }

    partial class P { }

    /// <summary>Complete</summary>
    public partial class D { }

    /// <remarks>a & b</remarks>
    public partial class D { }

    /// <summary>First</summary>
    public partial class E<T> { }

    /// <remarks>Second</remarks>
    public partial class E<T> { }

    /// <summary>First</summary>
    /// <typeparam name="T">T</typeparam>
    public partial class F<T, U> { }

    /// <remarks>a & b</remarks>
    public partial class F<T, U> { }

    public partial class Cache { }

    /// <summary>Loads & saves entries</summary>
    public partial class Cache { }

    /// <summary>First</summary>
    public partial class Map<T> { }

    /// <summary>Loads & saves</summary>
    /// <typeparam name="T">Element</typeparam>
    public partial class Map<T> { }
}
```

| Type | Before | After |
|---|---|---|
| `A` | RH8001 on the second part | not reported |
| `B` | RH8001 on the first part, RH8002 on the second | RH8001 on the first part |
| `S` | RH8004 on the first part, RH8003 on the second | RH8003 on the first part |
| `P` | RH8002 on both parts | RH8002 on the first part |
| `D` | RH8001 on the second part | RH8001 on the second part |
| `E` | RH8108 on `T` of both parts | RH8108 on `T` of the first part |
| `F` | RH8108 on `T` and `U` of both parts, RH8001 on the second part | RH8108 on `T` and `U` of the second part, RH8001 on the second part |
| `Cache` | RH8001 on the first part | RH8001 on the second part |
| `Map` | RH8108 on `T` of both parts | RH8108 on `T` of the second part, RH8001 on the second part |

RH8005 to RH8010, RH8035, and RH8036 change the same way.

What a part says does not count either for the rules about the parameters and the text of a summary when another hand-written part is malformed:

```csharp
/// <summary>Base</summary>
/// <param name="a">A</param>
public class Base(int a) { }

/// <inheritdoc/>
public partial class First(int a) : Base(a) { }

/// <remarks>a & b</remarks>
public partial class First { }

/// <summary>Second</summary>
/// <param name="a">A</param>
public partial class Second(int a) : Base(a) { }

/// <remarks>a & b</remarks>
public partial class Second { }

/// <inheritdoc/>
/// <remarks>a & b</remarks>
public class Third(int a) : Base(a) { }

/// <summary></summary>
public partial class Broken { }

/// <remarks>a & b</remarks>
public partial class Broken { }

/// <summary></summary>
public partial class Intact { }

/// <remarks>a and b</remarks>
public partial class Intact { }
```

| Diagnostic | Before | After |
|---|---|---|
| RH8101 on `a` of `First` | not reported | reported |
| RH8101 on `a` of `Second` | reported | reported |
| RH8101 on `a` of `Third`, a type in one part | not reported | reported |
| RH8030 on `<summary></summary>` of `Broken` | reported | not reported |
| RH8001 on the second part of `Broken` | reported | reported |
| RH8030 on `<summary></summary>` of `Intact` | reported | reported |

Documentation in a generated part does not count, but its modifiers do. The hand-written file:

```csharp
public partial class None { }

/// <summary>Main window</summary>
public partial class Summary { }

/// <remarks>Slow</remarks>
public partial class Remarks { }

/// <summary>List</summary>
public partial class List<T> { }

/// <summary>Outer</summary>
public partial class Outer
{
    partial class Inner { }
}
```

The generated file:

```csharp
// <auto-generated/>
/// <inheritdoc/>
partial class None { }

/// <inheritdoc/>
partial class Summary { }

/// <inheritdoc/>
partial class Remarks { }

/// <typeparam name="T">Element</typeparam>
partial class List<T> { }

partial class Outer
{
    /// <inheritdoc/>
    public partial class Inner { }
}
```

| Type | Before | After |
|---|---|---|
| `None` | RH8001 on the hand-written part | RH8001 on the hand-written part |
| `Summary` | not reported | not reported |
| `Remarks` | not reported | RH8001 on the hand-written part |
| `List` | not reported | RH8108 on `T` of the hand-written part |
| `Inner` | RH8002 on the hand-written part | RH8001 on the hand-written part |

A part marked with `[GeneratedCode]` is a generated part too. In

```csharp
using System.CodeDom.Compiler;

/// <summary>Settings</summary>
public partial class Settings { }

[GeneratedCode("Generator", "1.0")]
public partial class Settings { }

public partial class Context { }

/// <summary>Context</summary>
[GeneratedCode("Generator", "1.0")]
public partial class Context { }
```

RH8001 was reported on the second part of `Settings` and on the first part of `Context`; now it is reported on the first part of `Context` only.

Malformed XML in a generated part changes nothing for the parameters of a primary constructor either, whether the part carries the attribute or lies in a generated file:

```csharp
using System.CodeDom.Compiler;

/// <summary>Base</summary>
/// <param name="a">A</param>
public class Base(int a) { }

/// <inheritdoc/>
public partial class First(int a) : Base(a) { }

/// <remarks>a & b</remarks>
[GeneratedCode("Generator", "1.0")]
public partial class First { }

/// <summary>Second</summary>
/// <param name="a">A</param>
public partial class Second(int a) : Base(a) { }

/// <remarks>a & b</remarks>
[GeneratedCode("Generator", "1.0")]
public partial class Second { }

/// <summary>Third</summary>
public partial class Third(int a) : Base(a) { }

/// <remarks>a & b</remarks>
[GeneratedCode("Generator", "1.0")]
public partial class Third { }
```

| Diagnostic | Before | After |
|---|---|---|
| RH8101 on `a` of `First` | not reported | not reported |
| RH8101 on `a` of `Second` | reported | not reported |
| RH8101 on `a` of `Third`, which no part describes | reported | reported |

The rule pages of RH8001 to RH8010, RH8035, and RH8036 gain this paragraph, with the kind of type the page is about:

> The parts of a `partial` class count together: the access modifier can be on any part, and the `<summary>` or `<inheritdoc/>` on any hand-written part. Documentation in generated code does not count, and a class without documentation is reported once.

The page of RH8108 says that one hand-written part with the tag is enough and that documentation in generated code does not count.

### 4. Tag names in another casing or in a namespace

```csharp
/// <Summary>C</Summary>
public class C
{
    /// <INHERITDOC/>
    public override string ToString() => "";

    /// <summary>Adds</summary>
    /// <INHERITDOC/>
    public int Add<T>(int value) => value;

    /// <summary>Gets</summary>
    /// <RETURNS></RETURNS>
    public int Get() => 0;

    /// <summary>Runs</summary>
    /// <RETURNS>Nothing</RETURNS>
    public void Run() { }

    /// <summary>Moves</summary>
    /// <TYPEPARAM name="z"></TYPEPARAM>
    /// <TYPEPARAM>A</TYPEPARAM>
    /// <PARAM name="z"></PARAM>
    /// <PARAM>A</PARAM>
    public void Move() { }

    /// <summary>Size</summary>
    /// <VALUE>Size</VALUE>
    public int Size => 0;

    /// <Summary>Gets the value.</Summary>
    public int Value => 0;

    /// <summary xmlns="urn:x">Gets the width.</summary>
    public int Width => 0;

    /// <Summary></Summary>
    public int A;

    /// <x:summary xmlns:x="urn:x">Text</x:summary>
    public int B;

    /// <Remarks>R</Remarks>
    /// <summary>
    /// Text
    /// </summary>
    public int D;

    /// <summary>Closes</summary>
    /// <remarks xmlns="urn:x"><returns>N</returns><value>V</value><placeholder>P</placeholder></remarks>
    public void Close() { }

    /// <remarks xmlns="urn:x"><inheritdoc/></remarks>
    public override int GetHashCode() => 0;
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8001 on `C` | not reported | reported |
| RH8020 on `ToString` | not reported | reported |
| RH8201 on `<INHERITDOC/>` of `ToString` | not reported | reported; the fix writes `/// <inheritdoc/>` |
| RH8105 on `ToString` | not reported | reported |
| RH8101 on `value`, RH8108 on `T`, and RH8105 on `Add` | not reported | reported |
| RH8203 and RH8309 on `<INHERITDOC/>` of `Add` | reported | not reported |
| RH8106 on `<RETURNS></RETURNS>` of `Get` | reported | not reported |
| RH8105 on `Get` | not reported | reported |
| RH8107 on `<RETURNS>` of `Run` | reported | not reported |
| RH8102 to RH8104 and RH8109 to RH8111 on the elements of `Move` | reported | not reported |
| RH8202 on `<VALUE>` of `Size` | reported | not reported |
| RH8306 on the summaries of `Value` and `Width` | reported | not reported |
| RH8022 on `Value` and `Width` | not reported | reported |
| RH8030 on `<Summary></Summary>` of `A` | reported | not reported |
| RH8026 on `A` and `B` | not reported | reported |
| RH8309 on `<summary>` of `D` | reported | not reported |
| RH8107 on `<returns>` and RH8202 on `<value>` of `Close`, which `xmlns` on `<remarks>` puts in a namespace | reported | not reported |
| RH8204 on `<placeholder>` of `Close` | reported | reported |
| RH8201 on the comment of `GetHashCode`, whose `<inheritdoc/>` is in a namespace | not reported | reported |

RH8205 reports each name in another casing, before and after. The other rules that require a summary change as shown for RH8001, and RH8031 to RH8033 as shown for RH8001 and RH8101. An element that an included file writes this way changes the same way.

The RH8309 fix treats such an element as a custom element, which moves with the element in front of it. For

```csharp
class C
{
    /// <remarks>R</remarks>
    /// <Param name="a">A</Param>
    /// <summary>
    /// Runs
    /// </summary>
    void Run(int a) { }
}
```

the diagnostic moves from `<Param name="a">A</Param>` to the `<summary>` element. Before, the fix gave

```csharp
class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <Param name="a">A</Param>
    /// <remarks>R</remarks>
    void Run(int a) { }
}
```

After, it gives

```csharp
class C
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <remarks>R</remarks>
    /// <Param name="a">A</Param>
    void Run(int a) { }
}
```

### 5. Documentation that stands only in a comment the compiler ignores

```csharp
/// <summary>Service</summary>
// Note
/// <remarks>Slow</remarks>
public class Service
{
    /// <summary>Runs</summary>
    /// <returns>Count</returns>
    // Note
    /// <remarks>Slow</remarks>
    public int Run() => 0;

    /// <inheritdoc/>
    // Note
    /// <summary>Adds</summary>
    public int Add<T>(int value) => value;

    /// <inheritdoc/>
    // Note
    /// <summary>Text</summary>
    /// <returns>Text</returns>
    public override string ToString() => "";

    /// <remarks>Slow</remarks>
    // Note
    /// <summary>Stops</summary>
    public void Stop() { }
}

/// <param name="x">X</param>
// Note
/// <remarks>Remarks</remarks>
public union Shape(int, string);
```

| Diagnostic | Before | After |
|---|---|---|
| RH8001 on `Service` | not reported | reported |
| RH8020 and RH8105 on `Run` | not reported | reported |
| RH8101 on `value`, RH8108 on `T`, and RH8105 on `Add` | not reported | reported |
| RH8201 on the comment below `// Note` of `ToString` | not reported | reported |
| RH8020 on `Stop` | not reported | not reported |
| RH8035 on `Shape` | not reported | reported |

RH8002 to RH8036 except RH8030, RH8101, RH8105, and RH8108 change the same way.

### 6. Elements in a later documentation comment

```csharp
/// <summary>Service</summary>
public class Service
{
    /// <summary>Adds</summary>

    /// <param name="a"></param>
    /// <param name="z">Z</param>
    /// <returns></returns>
    public int Add(int a, int b) => a + b;

    /// <summary>Subtracts</summary>
    /// <param name="a">A</param>

    /// <param name="b">B</param>
    /// <returns>Difference</returns>
    public int Subtract(int a, int b) => a - b;

    /// <summary>Runs</summary>

    /// <typeparam name="T"></typeparam>
    /// <typeparam>Second</typeparam>
    /// <typeparam name="X">X</typeparam>
    /// <param>First</param>
    /// <returns>Nothing</returns>
    /// <value>Value</value>
    public void Run<T>(int a) { }

    /// <remarks>Fast</remarks>

    /// <summary>Gets the size.</summary>
    public int Size { get; }

    /// <summary>Text</summary>

    /// <inheritdoc/>
    public override string ToString() => "";

    /// <remarks>Fast</remarks>

    /// <summary></summary>
    public int Count;
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8104 on `<param name="a"></param>`, RH8102 on `<param name="z">`, and RH8106 on `<returns></returns>` of `Add` | not reported | reported |
| RH8102 on `<param name="b">` of `Subtract` | not reported | not reported |
| RH8111, RH8110, RH8109, RH8103, RH8107, and RH8202 on the six elements of `Run`, in this order | not reported | reported |
| RH8306 on the summary of `Size` | not reported | reported |
| RH8201 on `ToString` | reported | not reported |
| RH8030 on `<summary></summary>` of `Count` | not reported | not reported |

The RH8107 and RH8202 fixes remove the element from the comment that holds it. They are not offered when one of several documentation comments of the declaration is a `/** */` comment. For an element in a later comment this takes nothing away, since it was not reported before:

```csharp
class C
{
    /// <summary>Pauses</summary>
    /**<returns>Nothing</returns>*/
    /// <returns>Again</returns>
    void Pause() { }
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8107 on both `<returns>` elements | not reported | reported, no fix offered |

For an element in the first comment, a fix that was offered is withheld. Together with the elements of entry 11, these are the only ones that lose a fix, for RH8107 and RH8202 alike:

```csharp
class C
{
    /// <summary>Resumes</summary>
    /// <returns>Nothing</returns>

    /** <remarks>Slow</remarks> */
    void Resume() { }
}
```

RH8107 is reported on `<returns>` before and after. Before, the fix gave

```csharp
class C
{
    /// <summary>Resumes</summary>

    /** <remarks>Slow</remarks> */
    void Resume() { }
}
```

After, no fix is offered. When all the comments are `///` comments that document the declaration, or the declaration has a single `/** */` comment, the fix stays offered, except for the elements of entry 11.

### 7. RH8309 across documentation comments

```csharp
class C
{
    /// <remarks>Remarks</remarks>

    /// <summary>Runs</summary>
    void Run() { }

    /// <remarks>Remarks</remarks>
    /// <summary>
    /// Adds
    /// </summary>

    /// <param name="a">A</param>
    void Add(int a) { }

    /// <remarks>Remarks</remarks>
    /// <summary>
    /// Gets
    /// </summary>

    /// <returns>Value</returns>
    /// <param name="a">A</param>
    int Get(int a) => a;

    /// <remarks>Remarks</remarks>
    // Note
    /// <summary>
    /// Count
    /// </summary>
    int _count;
}
```

| Diagnostic | Before | After |
|---|---|---|
| RH8309 on `<summary>` of `Run` | not reported | reported, no fix offered |
| RH8309 on `<summary>` of `Add` | reported, fix offered | reported, fix offered |
| RH8309 on `<param>` of `Add` | not reported | not reported |
| RH8309 on `<summary>` of `Get` | reported, fix offered | reported, fix offered |
| RH8309 in the second comment of `Get` | reported on `<param>`, no fix offered | not reported |
| RH8309 on `<summary>` of `_count` | not reported | not reported |

The fix sorts the first comment only, as before. `<remarks>` then still stands in front of the elements of the second comment, so the next one is reported without a fix, as for `Run`: `<param>` of `Add`, and `<returns>` of `Get`.

### 8. RH8031 reads the documentation the compiler writes

With a file `docs.xml` next to the source:

```xml
<doc>
    <summary>From the file</summary>
</doc>
```

```csharp
/// <summary>Extensions</summary>
public static class Extensions
{
    /// <inheritdoc cref="Extensions"/>
    extension(string value) { }

    /// <include file='docs.xml' path='doc/*'/>
    extension(short value) { }

    /// <remarks>Remarks</remarks>

    /// <summary>Later</summary>
    extension(int value) { }

    /// <summary>First</summary>
    extension(char value) { }

    extension(char value) { }

    extension(byte value) { }

    extension(byte value) { }

    /// <remarks>Remarks</remarks>

    /// <summary></summary>
    extension(long value) { }

    /// <summary></summary>
    extension(float value) { }

    extension(float value) { }

    /// <summary></summary>
    extension(double value) { }

    /// <summary>Double values</summary>
    extension(double value) { }
}
```

| Extension declaration | Before | After |
|---|---|---|
| `string`, `short`, and `int` | RH8031 on `extension` | not reported |
| `char`, merged by the compiler | RH8031 on the second `extension` | not reported |
| `byte`, merged by the compiler | RH8031 on both `extension` keywords | RH8031 on both `extension` keywords |
| `long` | RH8031 on `extension` | RH8031 on `<summary></summary>` |
| `float`, merged by the compiler | RH8031 on `<summary></summary>` and on the second `extension` | RH8031 on `<summary></summary>` |
| `double`, merged by the compiler | RH8031 on `<summary></summary>` | RH8031 on `<summary></summary>` |

The page of RH8031 says that `<inheritdoc/>` is accepted.

### 9. Merged extension declarations, one of them malformed

```csharp
/// <summary>Extensions</summary>
public static class Extensions
{
    /// <summary>First</summary>
    /// <param name="value">Value</param>
    extension(long value) { }

    /// <summary>a & b</summary>
    /// <param name="value">Value</param>
    extension(long value) { }

    /// <inheritdoc/>
    extension<T>(T[] value) { }

    /// <summary>a & b</summary>
    extension<T>(T[] value) { }
}
```

| Extension declaration | Before | After |
|---|---|---|
| first `long` | RH8032 on `value` | not reported |
| second `long` | RH8032 on `value` | RH8031 on `extension`, RH8032 on `value` |
| first `T[]` | RH8031 on `extension` | not reported |
| second `T[]` | RH8032 on `value`, RH8033 on `T` | RH8031 on `extension`, RH8032 on `value`, RH8033 on `T` |

### 10. General notes

`documentation/rules/general-notes.md` said nothing about a comment that is there but does not count. It gains this section:

> ## Documentation comments the compiler ignores
>
> The documentation rules (`RH8###`) read the documentation the compiler writes. A `///` or `/** */` comment does not count as documentation when its XML is not well-formed, for example because of `&` instead of `&amp;` or `List<T>` instead of `List&lt;T&gt;`, or when an ordinary comment or a directive such as `#region` stands between it and a later documentation comment. A declaration without any other documentation is then reported as undocumented. When the XML of one comment is not well-formed, the other comments of the declaration do not count either.

### 11. A `/` or `*` behind the element that a fix removes

The RH8107 and RH8202 fixes are not offered when the first character behind the element on its line, spaces and tabs left out, is a `/` or a `*`, unless that `*` starts the `*/` that ends the comment:

```csharp
class C
{
    /// <summary>Runs</summary>
    ///<returns>Nothing</returns> /
    /// <remarks>Slow</remarks>
    void Run() { }

    /**<returns>Nothing</returns>* <summary>Stops</summary> */
    void Stop() { }

    /** <summary>Pauses</summary>
     *<returns>Nothing</returns>/ <remarks>Slow</remarks> */
    void Pause() { }

    /// <summary>Waits</summary>
    /// <returns>Nothing</returns> /
    void Wait() { }

    /** <summary>Resumes</summary> <returns>Nothing</returns> */
    void Resume() { }
}
```

RH8107 is reported on every `<returns>` before and after. Before, the fixes gave

```csharp
class C
{
    /// <summary>Runs</summary>
    ////
    /// <remarks>Slow</remarks>
    void Run() { }

    /*** <summary>Stops</summary> */
    void Stop() { }

    /** <summary>Pauses</summary>
     */ <remarks>Slow</remarks> */
    void Pause() { }

    /// <summary>Waits</summary>
    /// /
    void Wait() { }

    /** <summary>Resumes</summary> */
    void Resume() { }
}
```

so the summaries of `Run` and `Stop` no longer documented anything, and the result of `Pause` did not compile. After, only the fix of `Resume` is offered, with the same result. The fix of `Wait` was harmless and is withheld as well.

An element of this kind in a later documentation comment was not reported before (entry 6). It is now reported, and no fix is offered.

## Decisions

### Malformed XML documents nothing

Decided by the maintainer: the rules that require documentation — RH8001 to RH8029, RH8031 to RH8036, RH8101, RH8105, and RH8108 — report the declaration. The rules that check a single written element — RH8102 to RH8104, RH8106, RH8107, RH8109 to RH8111, RH8201 to RH8204, RH8305, RH8306, and RH8309 — keep reporting it, and RH8030 stays silent. Both lists are complete. The compiler writes no documentation at all for such a declaration, and an element that has to go or change stays wrong whether or not the XML around it is well-formed.

Three cases follow from this reason, because one malformed comment makes the compiler discard the comments next to it as well: `Run` in entry 1, whose summary stands in a well-formed comment in front of a malformed one, is reported; RH8030 is silent about an empty summary in such a neighbour; and it is silent about an empty summary on a part of a partial type when another hand-written part is malformed, since the type is already reported as undocumented there. The last case does not extend to a union that SHARED-DOC-019 leaves unjudged, such as one with a `<param>` element: no rule reports that union as undocumented, so RH8030 keeps reporting its empty summary, as before this change.

### No rule reports an element of a comment the compiler ignores

Decided by the maintainer, wherever the comment stands, RH8204 included: such a comment is an ordinary remark that never reaches the generated documentation, and RH8205, RH8305, and RH8309 already leave it alone.

Two cases follow from this reason and the one about malformed XML — what the compiler does not write documents nothing. A summary, an `<inheritdoc/>`, or a description that stands only in such a comment does not count, so the declarations of entry 5 are reported. And a parameter element that stands only in such a comment no longer leaves a union unjudged.

### The fixes of RH8107 and RH8202 are withheld where the removal can change what counts as documentation

Not asked, because the inputs are rare, and a rare input is left to manual correction. There are two such classes (SHARED-DOC-028), and the diagnostic stays for both.

When a declaration has several documentation comments and one of them is ignored or is a `/** */` comment, removing an element can turn an ignored comment into documentation, or leave the ordinary comment `/***/`, which takes the summary above it out of the documentation. The fix is withheld for every such declaration.

When a `/` or a `*` stands behind the element, the removal can move it up to the characters in front of the element. That can make an ordinary comment out of documentation, or end a `/** */` comment too early, so that the result does not compile. The fix is withheld whatever stands in front of the element, because another fix can remove that first.

Both hold also where the removal would be harmless, because telling the two apart means predicting how the compiler reads the text that is left.

### A partial type has one report

Decided by the maintainer: one report per type, on the first part that would be reported if it stood alone, and a type is public when any part says so. It holds for RH8001 to RH8010, RH8035, RH8036, and RH8108, and the list is complete. The compiler writes one documentation entry for the type, so one missing summary is one finding. RH8108 reports a type parameter, so for it the answer holds for each type parameter.

### A partial type with a malformed part is reported on that part

Decided by the maintainer: the report stands on the first malformed part, for the rules of the previous decision, and the list is complete. Escaping the `&` corrects the type, while a second summary on another part would only move the report to the malformed one. The compiler discards what every other part says, so RH8108 reports each type parameter there, also one that another part describes.

### `<inheritdoc/>` next to a malformed part does not exempt a primary constructor

Decided by the maintainer: RH8101 reports the parameter of a primary constructor whose part has `<inheritdoc/>` when the XML of another part is malformed, because the compiler discards the documentation of the whole type. A `<param>` element on the part, and the same comments on a type in one part, get the same report.

### Malformed XML in a generated part does not discard the description of a parameter

Decided by the maintainer, for RH8101: when the malformed part of the previous decision is generated code, the parameter is judged by what the hand-written parts say. `<inheritdoc/>` there exempts it, and a `<param>` element there describes it, although the compiler discards both. The user has written the description and cannot repair the generated comment. What a well-formed generated part says about a parameter was not part of the question and keeps its output.

### Documentation in a generated part does not count

Decided by the maintainer, for the same rules: only hand-written parts document the type, because nobody has documented a class whose only `<inheritdoc/>` comes from a source generator. With the `CommunityToolkit.Mvvm` generator, which writes one on each part it adds, every view model without documentation would otherwise lose its report. An access modifier in a generated part still decides the group.

Two cases follow from this answer. Malformed XML in a generated part changes nothing, since that part neither documents the type nor can be corrected. And a part marked with `[GeneratedCode]` is generated code like a generated file, so its documentation does not count and it is not reported.

### Elements in a later comment are checked like elements of the first

Decided by the maintainer, for RH8102 to RH8104, RH8106, RH8107, RH8109 to RH8111, RH8201, RH8202, and RH8306, and the list is complete: the compiler joins the comments, so a blank line does not change what the reader sees.

### RH8309 reports once per declaration

Decided by the maintainer: at most one report across the joined comments of a declaration, and no fix for a report in the second comment. The comments are one documentation, and the same elements in one comment get one report.

### RH8031 reads the documentation like the other rules

Decided by the maintainer: `<inheritdoc>`, an included file, a later comment, and another merged declaration count. When none of the merged declarations has a summary, each is reported, as RH8032 and RH8033 do, and an empty summary in a later comment is reported on the element.

Also decided by the maintainer: when one of the merged declarations has a written `<summary></summary>` and another has no comment, only the empty element is reported, and it is still reported when another merged declaration has a summary with text.

### Of merged extension declarations, only the malformed one is reported

Decided by the maintainer, for RH8031 to RH8033: the other declarations are judged as if the malformed one were not there, because only the malformed comment has to be repaired.

### Tag names are case-sensitive and have no namespace

Decided by the maintainer before this change and recorded in [the change doc of RH8205](documentation-tag-casing.md). This change applies the decision to the elements the other documentation rules look for, nested ones included, and takes the definition of an XML namespace from SHARED-DOC-023. RH8107 matched `returns` in any casing until now.

### RH8204 keeps reporting `<placeholder>` in any casing and namespace

Decided by the maintainer: `<PlaceHolder>` and `<x:placeholder>` stay reported. No tool looks for the name; the rule looks for text that is still to be written, and that is so in any casing. A placeholder in a comment the compiler ignores is not reported.

### The general notes name the comments that do not count

Decided by the maintainer: the section of entry 10 is added. The message of a rule names a missing comment, and the user sees one. The last two sentences were decided separately: a declaration is not reported when another comment documents it, except next to a comment that is not well-formed, which takes the others with it.

## Alternatives considered

- **Withhold the fixes of RH8107 and RH8202 only where the removal changes which comments document the declaration** — rejected: it needs a model of the text the removal leaves, and only a rare input gains a fix from it.
- **Report no element of a malformed comment** — rejected: the element would come up as a new report once the XML is repaired.
- **Keep accepting a malformed comment as documentation** — rejected: the generated documentation has nothing for the declaration.
- **Report a placeholder in every comment** — rejected: a remark in a method body is no documentation.
- **Report every undocumented part of a partial type** — rejected: it repeats one finding.
- **Judge the parts of a partial member on the merged documentation as well** — rejected: [an earlier decision](partial-member-part-documentation.md) judges each part by its own comment, because the compiler takes the documentation from one of the two parts instead of joining them.
- **Name RH8205 as the only report for `<Summary>`** — rejected: the declaration has no summary, and a project may turn RH8205 off.
- **Report a partial type with a malformed part on its first undocumented part** — rejected: writing a summary there does not correct the type.
- **Count the documentation of a generated part** — rejected: the report of every undocumented view model would be lost.
- **Report a described parameter of a primary constructor when a generated part is malformed** — rejected: it follows the compiler literally, but the user cannot correct the generated part.
- **Report every merged extension declaration when one is malformed** — rejected: it follows the compiler literally, but the comments of the others need no change.
- **Report one element out of order per comment (RH8309)** — rejected: the comments are one documentation.
- **Leave elements in a later comment unreported** — rejected: a blank line would keep deciding whether the same element is reported.
- **Match `placeholder` exactly like the other names** — rejected: no rule would report `<PlaceHolder>` any more.
