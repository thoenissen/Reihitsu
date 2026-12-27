# The documentation rules judge the documentation the compiler writes

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH8001-002, RH8002-002, RH8003-002, RH8004-002, RH8005-002, RH8006-002, RH8007-002, RH8008-002, RH8009-002, RH8010-002, RH8030-001, RH8031-001, RH8031-002, RH8031-003, RH8035-002, RH8036-002, RH8104-001, RH8105-001, RH8106-001, RH8107-001, RH8107-006, RH8108-001, RH8108-002, RH8111-001, RH8201-001, RH8201-004, RH8201-005, RH8202-001, RH8202-003, RH8203-001, RH8203-002, RH8203-004, RH8204-001, RH8305-001, RH8305-002, RH8306-001, RH8309-001, RH8309-003, RH8309-007, RH8309-008, SHARED-DIAG-004, SHARED-DOC-001, SHARED-DOC-002, SHARED-DOC-004, SHARED-DOC-005, SHARED-DOC-006, SHARED-DOC-007, SHARED-DOC-011, SHARED-DOC-012, SHARED-DOC-013, SHARED-DOC-015, SHARED-DOC-016, SHARED-DOC-017, SHARED-DOC-018, SHARED-DOC-020, SHARED-DOC-022 (changed); SHARED-DOC-023, SHARED-DOC-024, SHARED-DOC-025, SHARED-DOC-026, SHARED-DOC-027 (added) |
| Depends on | [The rules that require documentation elements judge each part of a partial member by its own documentation](partial-member-part-documentation.md), [A comment that documents nothing is an ordinary comment, wherever it stands](comment-that-documents-nothing.md), [A new rule reports documentation tags that are not written in lower case](documentation-tag-casing.md) |

## What

A declaration counts as documented exactly when the documentation the compiler writes for it has a `<summary>` or an `<inheritdoc>` element at its top level. The rules that check a written element look at the comments that make up this documentation.

- **Comments the compiler ignores.** A `///` or `/** */` comment that documents nothing (SHARED-COMMENT-001) documents no declaration, and none of its elements is reported (SHARED-DOC-004).
- **Joined comments.** Several documentation comments with only white space between them are one documentation. The rules that check a written element check all of them (SHARED-DOC-026), and RH8309 compares the order across them.
- **Tag names.** An element is a documentation element only when its name is written in lower case, without a prefix, and in no XML namespace (SHARED-DOC-023).
- **Malformed XML.** It documents nothing for the rules that require documentation; the rules that check a written element, except RH8030, keep reporting it (SHARED-DOC-024).
- **Partial types.** The parts have one documentation, one group, and at most one report (SHARED-DOC-025, SHARED-DOC-002).
- **Extension declarations.** RH8031 reads the same documentation as every other rule that requires a summary: `<inheritdoc>`, a later comment, an included file, and another merged declaration count.

Nothing changes for these neighbours:

- the parts of a partial method, property, indexer, event, or constructor: each is judged by its own comment (SHARED-DOC-022);
- `<Param>` and `<Typeparam>` as the description of a parameter for RH8032, RH8033, RH8101, and RH8108, and which characters count as text;
- an empty summary in a later documentation comment, which RH8030 does not report;
- `<Code>` and `<Example>`, which keep protecting their content from RH8107 and RH8202, and a parameter element in any casing, which keeps a union unjudged (SHARED-DOC-019);
- the output of the formatter, which still lays out `<Summary>` and `<x:summary>`.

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
| RH8107 on `<returns>` of `Stop` | not reported | reported |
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

The fixes of RH8107 and RH8202 are not offered when the element is all the documentation the declaration has and an ignored comment stands above it, because the compiler would then read the ignored comment as documentation. This input is reported without a fix; before, it was not reported:

```csharp
class C
{
    /// <summary>Old text</summary>
    // Note
    /// <returns>Nothing</returns>
    void Run() { }
}
```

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
| `F` | RH8108 on `T` and `U` of both parts, RH8001 on the second part | RH8108 on `U` of the first part and on `T` of the second, RH8001 on the second part |

RH8005 to RH8010, RH8035, and RH8036 change the same way. The rule pages of RH8001 to RH8010, RH8035, and RH8036 gain this paragraph, with the kind of type the page is about:

> The parts of a `partial` class count together: the access modifier and the `<summary>` or `<inheritdoc/>` can be on any part, and a class without documentation is reported once.

The page of RH8108 says that one part with the tag is enough.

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
| RH8305 on the summaries of `Width` and `B` | reported | not reported |
| RH8030 on `<Summary></Summary>` of `A` | reported | not reported |
| RH8026 on `A` and `B` | not reported | reported |
| RH8309 on `<summary>` of `D` | reported | not reported |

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

| Diagnostic | Before (`main`) | After |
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

| Diagnostic | Before (`main`) | After |
|---|---|---|
| RH8104 on `<param name="a"></param>`, RH8102 on `<param name="z">`, and RH8106 on `<returns></returns>` of `Add` | not reported | reported |
| RH8102 on `<param name="b">` of `Subtract` | not reported | not reported |
| RH8111, RH8110, RH8109, RH8103, RH8107, and RH8202 on the six elements of `Run`, in this order | not reported | reported |
| RH8306 on the summary of `Size` | not reported | reported |
| RH8201 on `ToString` | reported | not reported |
| RH8030 on `<summary></summary>` of `Count` | not reported | not reported |

The RH8107 and RH8202 fixes remove the element from the comment that holds it.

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
    // Note
    /// <summary>
    /// Count
    /// </summary>
    int _count;
}
```

| Diagnostic | Before (`main`) | After |
|---|---|---|
| RH8309 on `<summary>` of `Run` | not reported | reported, no fix offered |
| RH8309 on `<summary>` of `Add` | reported, fix offered | reported, fix offered |
| RH8309 on `<param>` of `Add` | not reported | reported, no fix offered |
| RH8309 on `<summary>` of `_count` | not reported | not reported |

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
}
```

| Extension declaration | Before (`main`) | After |
|---|---|---|
| `string`, `short`, and `int` | RH8031 on `extension` | not reported |
| `char`, merged by the compiler | RH8031 on the second `extension` | not reported |
| `byte`, merged by the compiler | RH8031 on both `extension` keywords | RH8031 on both `extension` keywords |
| `long` | RH8031 on `extension` | RH8031 on `<summary></summary>` |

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

| Extension declaration | Before (`main`) | After |
|---|---|---|
| first `long` | RH8032 on `value` | not reported |
| second `long` | RH8032 on `value` | RH8031 on `extension`, RH8032 on `value` |
| first `T[]` | RH8031 on `extension` | not reported |
| second `T[]` | RH8032 on `value`, RH8033 on `T` | RH8031 on `extension`, RH8032 on `value`, RH8033 on `T` |

### 10. `<placeholder>` in another casing or in a namespace

```csharp
/// <summary>Service</summary>
public class Service
{
    /// <summary>Saves the <PlaceHolder>customer</PlaceHolder></summary>
    public void Save() { }

    /// <summary>Loads the <x:placeholder xmlns:x="urn:x">customer</x:placeholder></summary>
    public void Load() { }

    /// <summary>Stops the <placeholder>customer</placeholder></summary>
    public void Stop() { }
}
```

| Diagnostic | Before (`main`) | After |
|---|---|---|
| RH8204 on `<PlaceHolder>` and `<x:placeholder>` | reported | not reported |
| RH8204 on `<placeholder>` | reported | reported |

RH8205 does not report `<PlaceHolder>`, because it is no known documentation tag.

## Decisions

### Malformed XML documents nothing

Decided by the maintainer: the rules that require documentation — RH8001 to RH8029, RH8031 to RH8036, RH8101, RH8105, and RH8108 — report the declaration. The rules that check a single written element — RH8102 to RH8104, RH8106, RH8107, RH8109 to RH8111, RH8201 to RH8204, RH8305, RH8306, and RH8309 — keep reporting it, and RH8030 stays silent. Both lists are complete. The compiler writes no documentation at all for such a declaration, and an element that has to go or change stays wrong whether or not the XML around it is well-formed.

Two cases follow from this reason, because one malformed comment makes the compiler discard the comments next to it as well: `Run` in entry 1, whose summary stands in a well-formed comment in front of a malformed one, is reported, and RH8030 is silent about an empty summary in such a neighbour.

### No rule reports an element of a comment the compiler ignores

Decided by the maintainer, wherever the comment stands, RH8204 included: such a comment is an ordinary remark that never reaches the generated documentation, and RH8205, RH8305, and RH8309 already leave it alone.

### A partial type has one report

Decided by the maintainer: one report per type, on the first part that would be reported if it stood alone, and a type is public when any part says so. It holds for RH8001 to RH8010, RH8035, RH8036, and RH8108, and the list is complete. The compiler writes one documentation entry for the type, so one missing summary is one finding. RH8108 reports a type parameter, so for it the answer holds for each type parameter.

### Tag names are case-sensitive and have no namespace

Decided by the maintainer before this change and recorded in [the change doc of RH8205](documentation-tag-casing.md). This change applies the decision to the elements the other documentation rules look for. RH8107 matched `returns` in any casing until now.

### To be decided

Entries 5 to 10, and the fix that entry 2 withholds, show the recommended output. No recorded answer decides them yet.

## Alternatives considered

- **Report no element of a malformed comment** — rejected: the element would come up as a new report once the XML is repaired.
- **Keep accepting a malformed comment as documentation** — rejected: the generated documentation has nothing for the declaration.
- **Report a placeholder in every comment** — rejected: a remark in a method body is no documentation.
- **Report every undocumented part of a partial type** — rejected: it repeats one finding.
- **Judge the parts of a partial member on the merged documentation as well** — rejected: [an earlier decision](partial-member-part-documentation.md) judges each part by its own comment, because the compiler takes the documentation from one of the two parts instead of joining them.
- **Name RH8205 as the only report for `<Summary>`** — rejected: the declaration has no summary, and a project may turn RH8205 off.
