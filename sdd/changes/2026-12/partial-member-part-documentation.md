# The rules that require documentation elements judge each part of a partial member by its own documentation

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-DOC-020, SHARED-DOC-001, SHARED-DOC-005, SHARED-DOC-011, SHARED-DOC-012, SHARED-DIAG-004, RH8017-001, RH8018-001, RH8020-001, RH8021-001, RH8022-001, RH8023-001, RH8024-001, RH8025-001, RH8028-001, RH8029-001, RH8101-001, RH8105-001, RH8108-001, RH8203-001, RH8203-004 |

## What

A rule that reports a declaration because its documentation lacks an element judges each part of a member that is declared in a defining and an implementing part by the documentation comment that this part carries, including what its `<include>` elements bring in. What the other part carries no longer changes whether a part is reported. SHARED-DOC-020 states this once for these rules, and the second paragraph of SHARED-DIAG-004 names them next to RH8201, RH8203, and RH8306:

- RH8101 (`<param>`), RH8105 (`<returns>`), and RH8108 (`<typeparam>`);
- RH8020 to RH8025, RH8028, and RH8029, which require a summary on a method, property, indexer, or event.

The specs left the parts of a partial member uncovered for these rules until now. For these rules, only verdicts on the defining part change, because the implementing part was already judged by its own comment:

- a defining part whose comment lacks an element is reported also when the implementing part has the element or `<inheritdoc/>`;
- a defining part whose comment has every required element is no longer reported because the implementing part's comment lacks one.

The same principle holds where an ordinary comment, a preprocessor directive, or disabled text stands between two documentation comments of a part. The compiler reads only the documentation comments behind the last of them, and SHARED-DOC-004 leaves open what such a declaration is judged by. A part now gets the verdict of a declaration in one part with the same leading trivia, as SHARED-DOC-020 states for the rules above and RH8203-004 for RH8203:

- the rules above keep every verdict on the implementing part; on the defining part, the verdict now follows its own leading trivia instead of the implementing part's comment;
- RH8203 no longer reports a part, defining or implementing, only because an `<inheritdoc>` element stands in front of such a separator in a later documentation comment or in the content of an `<include>` element, as it does not report a declaration in one part for it.

RH8203 also gives a part the verdict of a declaration in one part where the part's documentation comments, with the content their `<include>` elements bring in, hold more than one `<inheritdoc>` element or are malformed XML. RH8203-001 covers none of these comments, and what it decides stays as it is; RH8203-004 adds that a part and a declaration in one part agree, for every documentation comment and for the implementing part of a constructor too.

The rules that require an element follow the same principle for every documentation comment whose verdict their specs leave open: XML that is not well-formed, and a tag name or a `name` attribute written in a form they do not cover. The defining part gets the verdict of a declaration in one part with the same comment, so it can gain a report as well as lose one; the implementing part already had that verdict.

Nothing changes for these neighbours:

- a part without a documentation comment: the rules that require a summary report it, and RH8101, RH8105, and RH8108 do not, whatever the other part carries;
- a partial constructor, for RH8017, RH8018, and RH8101: a rule never reports its defining part (SHARED-DIAG-013), and its implementing part is judged by its own comment, as before;
- a member with `[GeneratedCode]` on either part: the attribute marks the whole member as generated, so neither part is reported (SHARED-DIAG-001);
- a partial type: the compiler joins the comments of all its parts into one documentation, so a `<typeparam>` on one part still documents the type parameter for every part. The specs leave partial types uncovered as before;
- extension declarations, which RH8032 and RH8033 check: they are no partial members, and SHARED-DOC-013 decides which of them share their documentation.

The rule pages stay as they are: each rule still requires the same element on a documented declaration.

## Why

The compiler gives the symbol of a defining part the implementing part's comment whenever that part has one. The rules read the symbol's documentation, so they judged the defining part by a comment that stands elsewhere: they reported a parameter directly below the `<param>` element that describes it, and stayed silent about a part whose comment describes nothing. The same two comments gave a different result when the parts swapped them.

The case is reached by a member whose two parts are both written by hand and by one whose implementing part lies in a file that only its name or its `<auto-generated>` comment marks as generated. It is not reached by the .NET source generators for regular expressions, logging, and library imports, which write `[GeneratedCode]` on the implementing part.

## Visible output changes

### A comment with only a summary, next to a complete one or `<inheritdoc/>`

`I.Read` is fully documented.

```csharp
public partial class C : I
{
    /// <summary>Converts</summary>
    public partial int Convert<T>(int value);

    /// <summary>Converts</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Convert<T>(int value) => 0;

    /// <summary>Reads</summary>
    public partial int Read<T>(int value);

    /// <inheritdoc/>
    public partial int Read<T>(int value) => 0;
}
```

Before: not reported.

After:

```csharp
public partial class C : I
{
    /// <summary>Converts</summary>
    public partial {|RH8105:int|} Convert<{|RH8108:T|}>(int {|RH8101:value|});

    /// <summary>Converts</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Convert<T>(int value) => 0;

    /// <summary>Reads</summary>
    public partial {|RH8105:int|} Read<{|RH8108:T|}>(int {|RH8101:value|});

    /// <inheritdoc/>
    public partial int Read<T>(int value) => 0;
}
```

### A complete comment on the defining part

```csharp
public partial class C
{
    /// <summary>Parses</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Parse<T>(int value);

    /// <summary>Parses</summary>
    public partial int Parse<T>(int value) => 0;
}
```

Before:

```csharp
public partial class C
{
    /// <summary>Parses</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Parse<{|RH8108:T|}>(int {|RH8101:value|});

    /// <summary>Parses</summary>
    public partial {|RH8105:int|} Parse<{|RH8108:T|}>(int {|RH8101:value|}) => 0;
}
```

After:

```csharp
public partial class C
{
    /// <summary>Parses</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Parse<T>(int value);

    /// <summary>Parses</summary>
    public partial {|RH8105:int|} Parse<{|RH8108:T|}>(int {|RH8101:value|}) => 0;
}
```

RH8105 reported the defining part in this case only when its `<returns>` element came from an `<include>` element; it no longer does.

### A generated implementing part without `[GeneratedCode]`

```csharp
public partial class C
{
    /// <summary>Runs</summary>
    /// <param name="value">Value</param>
    public partial void Run(int value);
}
```

The implementing part lies in a generated file:

```csharp
// <auto-generated/>
public partial class C
{
    /// <remarks>Generated</remarks>
    public partial void Run(int value)
    {
    }
}
```

Before: RH8101 is reported on `value` of the defining part.

After: not reported.

### Parts that name a parameter differently

```csharp
public partial class C
{
    /// <summary>Runs</summary>
    /// <param name="a">A</param>
    public partial void Run(int a);

    /// <summary>Runs</summary>
    /// <param name="b">B</param>
    public partial void Run(int b)
    {
    }
}
```

Before: RH8101 is reported on `a` of the defining part.

After: not reported.

### A defining part without a summary of its own

```csharp
using System;

public partial class C
{
    /// <remarks>Remarks</remarks>
    public partial void Run();

    /// <summary>Runs</summary>
    public partial void Run() { }

    /// <remarks>Remarks</remarks>
    public override partial string ToString();

    /// <inheritdoc/>
    public override partial string ToString() => "";

    /// <remarks>Remarks</remarks>
    public partial int Count { get; }

    /// <summary>Count</summary>
    public partial int Count => 0;

    /// <remarks>Remarks</remarks>
    public partial int this[int index] { get; }

    /// <summary>Item</summary>
    public partial int this[int index] => 0;

    /// <remarks>Remarks</remarks>
    public partial event Action Changed;

    /// <summary>Raised after a change</summary>
    public partial event Action Changed { add { } remove { } }
}
```

Before: not reported. With the two comments of a member swapped, the implementing part is reported, before and after.

After:

```csharp
using System;

public partial class C
{
    /// <remarks>Remarks</remarks>
    public partial void {|RH8020:Run|}();

    /// <summary>Runs</summary>
    public partial void Run() { }

    /// <remarks>Remarks</remarks>
    public override partial string {|RH8020:ToString|}();

    /// <inheritdoc/>
    public override partial string ToString() => "";

    /// <remarks>Remarks</remarks>
    public partial int {|RH8022:Count|} { get; }

    /// <summary>Count</summary>
    public partial int Count => 0;

    /// <remarks>Remarks</remarks>
    public partial int {|RH8024:this|}[int index] { get; }

    /// <summary>Item</summary>
    public partial int this[int index] => 0;

    /// <remarks>Remarks</remarks>
    public partial event Action {|RH8028:Changed|};

    /// <summary>Raised after a change</summary>
    public partial event Action Changed { add { } remove { } }
}
```

RH8021, RH8023, RH8025, and RH8029 change the same way for members in the private group.

### A summary from an `<include>` element on the defining part

The file `docs.xml` next to the source:

```xml
<doc>
    <summary>From the file</summary>
</doc>
```

```csharp
public partial class C
{
    /// <include file='docs.xml' path='doc/*'/>
    public partial void Run();

    /// <remarks>Remarks</remarks>
    public partial void Run() { }
}
```

Before:

```csharp
public partial class C
{
    /// <include file='docs.xml' path='doc/*'/>
    public partial void {|RH8020:Run|}();

    /// <remarks>Remarks</remarks>
    public partial void {|RH8020:Run|}() { }
}
```

After:

```csharp
public partial class C
{
    /// <include file='docs.xml' path='doc/*'/>
    public partial void Run();

    /// <remarks>Remarks</remarks>
    public partial void {|RH8020:Run|}() { }
}
```

The other rules that require a summary change the same way.

### An ordinary comment or a directive between two documentation comments

```csharp
public partial class C
{
    /// <summary>Runs</summary>
    /// <param name="value">Value</param>
    // Note
    /// <remarks>Remarks</remarks>
    public partial void Run(int value);

    /// <summary>Runs</summary>
    /// <param name="value">Value</param>
    public partial void Run(int value) { }

    /// <summary>Stops</summary>
    // Note
    /// <param name="value">Value</param>
    public partial void Stop(int value);

    /// <summary>Stops</summary>
    public partial void Stop(int value) { }

    /// <remarks>Remarks</remarks>
    // Note
    /// <summary>Closes</summary>
    public partial void Close();

    /// <remarks>Remarks</remarks>
    public partial void Close() { }

    /// <remarks>Remarks</remarks>

    /// <summary>Resets</summary>
    // Note
    /// <remarks>Remarks</remarks>
    public partial void Reset();

    /// <summary>Resets</summary>
    public partial void Reset() { }
}
```

Before:

```csharp
public partial class C
{
    /// <summary>Runs</summary>
    /// <param name="value">Value</param>
    // Note
    /// <remarks>Remarks</remarks>
    public partial void Run(int value);

    /// <summary>Runs</summary>
    /// <param name="value">Value</param>
    public partial void Run(int value) { }

    /// <summary>Stops</summary>
    // Note
    /// <param name="value">Value</param>
    public partial void Stop(int {|RH8101:value|});

    /// <summary>Stops</summary>
    public partial void Stop(int {|RH8101:value|}) { }

    /// <remarks>Remarks</remarks>
    // Note
    /// <summary>Closes</summary>
    public partial void {|RH8020:Close|}();

    /// <remarks>Remarks</remarks>
    public partial void {|RH8020:Close|}() { }

    /// <remarks>Remarks</remarks>

    /// <summary>Resets</summary>
    // Note
    /// <remarks>Remarks</remarks>
    public partial void Reset();

    /// <summary>Resets</summary>
    public partial void Reset() { }
}
```

After:

```csharp
public partial class C
{
    /// <summary>Runs</summary>
    /// <param name="value">Value</param>
    // Note
    /// <remarks>Remarks</remarks>
    public partial void Run(int {|RH8101:value|});

    /// <summary>Runs</summary>
    /// <param name="value">Value</param>
    public partial void Run(int value) { }

    /// <summary>Stops</summary>
    // Note
    /// <param name="value">Value</param>
    public partial void Stop(int value);

    /// <summary>Stops</summary>
    public partial void Stop(int {|RH8101:value|}) { }

    /// <remarks>Remarks</remarks>
    // Note
    /// <summary>Closes</summary>
    public partial void Close();

    /// <remarks>Remarks</remarks>
    public partial void {|RH8020:Close|}() { }

    /// <remarks>Remarks</remarks>

    /// <summary>Resets</summary>
    // Note
    /// <remarks>Remarks</remarks>
    public partial void {|RH8020:Reset|}();

    /// <summary>Resets</summary>
    public partial void Reset() { }
}
```

An implementing part with such leading trivia keeps its result, because it was already judged like a declaration in one part. A block comment, a preprocessor directive, and disabled text in place of `// Note` give the same results. RH8105, RH8108, and the other rules that require a summary change the same way.

### XML that is not well-formed

```csharp
public partial class C
{
    /// <summary>a & b</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Run<T>(int value);

    /// <summary>Runs</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Run<T>(int value) { }

    /// <summary>Stops</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Stop<T>(int value);

    /// <summary>a & b</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Stop<T>(int value) { }

    /// <remarks>a & b</remarks>
    public partial void Close();

    /// <summary>Closes</summary>
    public partial void Close() { }
}
```

Before:

```csharp
public partial class C
{
    /// <summary>a & b</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Run<T>(int value);

    /// <summary>Runs</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Run<T>(int value) { }

    /// <summary>Stops</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Stop<{|RH8108:T|}>(int {|RH8101:value|});

    /// <summary>a & b</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Stop<{|RH8108:T|}>(int {|RH8101:value|}) { }

    /// <remarks>a & b</remarks>
    public partial void Close();

    /// <summary>Closes</summary>
    public partial void Close() { }
}
```

After:

```csharp
public partial class C
{
    /// <summary>a & b</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Run<{|RH8108:T|}>(int {|RH8101:value|});

    /// <summary>Runs</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Run<T>(int value) { }

    /// <summary>Stops</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Stop<T>(int value);

    /// <summary>a & b</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    public partial void Stop<{|RH8108:T|}>(int {|RH8101:value|}) { }

    /// <remarks>a & b</remarks>
    public partial void {|RH8020:Close|}();

    /// <summary>Closes</summary>
    public partial void Close() { }
}
```

Each result after the change is the one a declaration in one part with the same comment has before and after. RH8105 and the other rules that require a summary change the same way, where the element they require does not stand at the top level of the first documentation comment: there it counts although the XML is not well-formed, before and after. The other forms of XML that is not well-formed, such as a missing end tag, an undefined entity, or an undeclared namespace prefix, give the same results.

### An element written in a form that the specs leave open

```csharp
public partial class C
{
    /// <summary>Runs</summary>
    /// <param name=" value ">Value</param>
    public partial void Run(int value);

    /// <summary>Runs</summary>
    /// <param name="value">Value</param>
    public partial void Run(int value) { }

    /// <summary>Stops</summary>
    /// <Param name="value">Value</Param>
    public partial void Stop(int value);

    /// <summary>Stops</summary>
    public partial void Stop(int value) { }
}
```

Before:

```csharp
public partial class C
{
    /// <summary>Runs</summary>
    /// <param name=" value ">Value</param>
    public partial void Run(int value);

    /// <summary>Runs</summary>
    /// <param name="value">Value</param>
    public partial void Run(int value) { }

    /// <summary>Stops</summary>
    /// <Param name="value">Value</Param>
    public partial void Stop(int {|RH8101:value|});

    /// <summary>Stops</summary>
    public partial void Stop(int {|RH8101:value|}) { }
}
```

After:

```csharp
public partial class C
{
    /// <summary>Runs</summary>
    /// <param name=" value ">Value</param>
    public partial void Run(int {|RH8101:value|});

    /// <summary>Runs</summary>
    /// <param name="value">Value</param>
    public partial void Run(int value) { }

    /// <summary>Stops</summary>
    /// <Param name="value">Value</Param>
    public partial void Stop(int value);

    /// <summary>Stops</summary>
    public partial void Stop(int {|RH8101:value|}) { }
}
```

Each result after the change is the one a declaration in one part with the same comment has before and after. The same holds for every other form that SHARED-DOC-005, SHARED-DOC-011, SHARED-DOC-012, and RH8105-001 leave open, such as a tag name with a namespace prefix, a `name` attribute with an escape sequence, or an included file that is not well-formed XML, and for the other rules.

### RH8203: an included `<inheritdoc>` in front of an ordinary comment or a directive

The file `docs.xml` next to the source:

```xml
<doc>
    <inheritdoc/>
</doc>
```

```csharp
public partial class C
{
    /// <include file='docs.xml' path='doc/*'/>
    // Note
    /// <summary>Runs</summary>
    public partial void Run();

    /// <summary>Runs</summary>
    public partial void Run() { }

    /// <summary>Stops</summary>
    public partial void Stop();

    /// <include file='docs.xml' path='doc/*'/>
    // Note
    /// <summary>Stops</summary>
    public partial void Stop() { }

    /// <summary>Closes</summary>
    // Note
    /// <include file='docs.xml' path='doc/*'/>
    public partial void Close();

    /// <summary>Closes</summary>
    public partial void Close() { }
}
```

Before:

```csharp
public partial class C
{
    /// <include file='docs.xml' path='doc/*'/>
    // Note
    /// <summary>Runs</summary>
    public partial void {|RH8203:Run|}();

    /// <summary>Runs</summary>
    public partial void Run() { }

    /// <summary>Stops</summary>
    public partial void Stop();

    /// <include file='docs.xml' path='doc/*'/>
    // Note
    /// <summary>Stops</summary>
    public partial void {|RH8203:Stop|}() { }

    /// <summary>Closes</summary>
    // Note
    /// <include file='docs.xml' path='doc/*'/>
    public partial void {|RH8203:Close|}();

    /// <summary>Closes</summary>
    public partial void Close() { }
}
```

After:

```csharp
public partial class C
{
    /// <include file='docs.xml' path='doc/*'/>
    // Note
    /// <summary>Runs</summary>
    public partial void Run();

    /// <summary>Runs</summary>
    public partial void Run() { }

    /// <summary>Stops</summary>
    public partial void Stop();

    /// <include file='docs.xml' path='doc/*'/>
    // Note
    /// <summary>Stops</summary>
    public partial void Stop() { }

    /// <summary>Closes</summary>
    // Note
    /// <include file='docs.xml' path='doc/*'/>
    public partial void {|RH8203:Close|}();

    /// <summary>Closes</summary>
    public partial void Close() { }
}
```

The result is the same when the other part has no documentation comment, and with a block comment, a preprocessor directive, or disabled text in place of `// Note`.

### RH8203: an `<inheritdoc/>` in a later documentation comment, in front of an ordinary comment or a directive

```csharp
public partial class C
{
    /// <remarks>Remarks</remarks>

    /// <inheritdoc/>
    // Note
    /// <summary>Runs</summary>
    public partial void Run();

    /// <summary>Runs</summary>
    public partial void Run() { }

    /// <summary>Stops</summary>
    public partial void Stop();

    /// <remarks>Remarks</remarks>

    /// <inheritdoc/>
    // Note
    /// <summary>Stops</summary>
    public partial void Stop() { }

    /// <inheritdoc/>
    // Note
    /// <summary>Closes</summary>
    public partial void Close();

    /// <summary>Closes</summary>
    public partial void Close() { }

    /// <remarks>Remarks</remarks>
    // Note
    /// <inheritdoc/>
    public partial void Open();

    /// <summary>Opens</summary>
    public partial void Open() { }
}
```

Before:

```csharp
public partial class C
{
    /// <remarks>Remarks</remarks>

    /// <inheritdoc/>
    // Note
    /// <summary>Runs</summary>
    public partial void {|RH8203:Run|}();

    /// <summary>Runs</summary>
    public partial void Run() { }

    /// <summary>Stops</summary>
    public partial void Stop();

    /// <remarks>Remarks</remarks>

    /// <inheritdoc/>
    // Note
    /// <summary>Stops</summary>
    public partial void {|RH8203:Stop|}() { }

    /// {|RH8203:<inheritdoc/>|}
    // Note
    /// <summary>Closes</summary>
    public partial void Close();

    /// <summary>Closes</summary>
    public partial void Close() { }

    /// <remarks>Remarks</remarks>
    // Note
    /// <inheritdoc/>
    public partial void {|RH8203:Open|}();

    /// <summary>Opens</summary>
    public partial void Open() { }
}
```

After:

```csharp
public partial class C
{
    /// <remarks>Remarks</remarks>

    /// <inheritdoc/>
    // Note
    /// <summary>Runs</summary>
    public partial void Run();

    /// <summary>Runs</summary>
    public partial void Run() { }

    /// <summary>Stops</summary>
    public partial void Stop();

    /// <remarks>Remarks</remarks>

    /// <inheritdoc/>
    // Note
    /// <summary>Stops</summary>
    public partial void Stop() { }

    /// {|RH8203:<inheritdoc/>|}
    // Note
    /// <summary>Closes</summary>
    public partial void Close();

    /// <summary>Closes</summary>
    public partial void Close() { }

    /// <remarks>Remarks</remarks>
    // Note
    /// <inheritdoc/>
    public partial void {|RH8203:Open|}();

    /// <summary>Opens</summary>
    public partial void Open() { }
}
```

The result is the same when the other part has no documentation comment, and with a block comment, a preprocessor directive, or disabled text in place of `// Note`. An `<inheritdoc/>` in the first documentation comment, when it is the only `<inheritdoc>` element, is reported before and after, as on a declaration in one part.

### RH8203: an `<inheritdoc>` in a later documentation comment next to a second one or to malformed XML

```csharp
public partial class C
{
    /// <inheritdoc/>

    /// <inheritdoc cref="object"/>
    public partial void Run();

    /// <summary>Runs</summary>
    public partial void Run() { }

    /// <summary>Stops</summary>
    public partial void Stop();

    /// <remarks>Remarks</remarks>

    /// <inheritdoc cref="object"/>
    // Note
    /// <inheritdoc/>
    public partial void Stop() { }

    /// <remarks>Remarks

    /// <inheritdoc/>
    public partial void Close();

    /// <summary>Closes</summary>
    public partial void Close() { }
}
```

Before:

```csharp
public partial class C
{
    /// <inheritdoc/>

    /// <inheritdoc cref="object"/>
    public partial void Run();

    /// <summary>Runs</summary>
    public partial void Run() { }

    /// <summary>Stops</summary>
    public partial void Stop();

    /// <remarks>Remarks</remarks>

    /// <inheritdoc cref="object"/>
    // Note
    /// <inheritdoc/>
    public partial void Stop() { }

    /// <remarks>Remarks

    /// <inheritdoc/>
    public partial void {|RH8203:Close|}();

    /// <summary>Closes</summary>
    public partial void Close() { }
}
```

After:

```csharp
public partial class C
{
    /// {|RH8203:<inheritdoc/>|}

    /// <inheritdoc cref="object"/>
    public partial void Run();

    /// <summary>Runs</summary>
    public partial void Run() { }

    /// <summary>Stops</summary>
    public partial void Stop();

    /// <remarks>Remarks</remarks>

    /// <inheritdoc cref="object"/>
    // Note
    /// <inheritdoc/>
    public partial void {|RH8203:Stop|}() { }

    /// <remarks>Remarks

    /// <inheritdoc/>
    public partial void Close();

    /// <summary>Closes</summary>
    public partial void Close() { }
}
```

Each result is the one a declaration in one part with the same comments has before and after. The result is the same on the defining and the implementing part.

### RH8203: the implementing part of a constructor

```csharp
public partial class C
{
    /// <summary>Creates</summary>
    public partial C(int size);

    /// <inheritdoc/>

    /// <inheritdoc cref="object"/>
    public partial C(int size) { }

    /// <summary>Creates</summary>
    public partial C(string name);

    /// <remarks>Remarks</remarks>

    /// <inheritdoc/>
    // Note
    /// <summary>Creates</summary>
    /// <param name="name">Name</param>
    public partial C(string name) { }
}
```

Before:

```csharp
public partial class C
{
    /// <summary>Creates</summary>
    public partial C(int size);

    /// <inheritdoc/>

    /// <inheritdoc cref="object"/>
    public partial C(int size) { }

    /// <summary>Creates</summary>
    public partial C(string name);

    /// <remarks>Remarks</remarks>

    /// <inheritdoc/>
    // Note
    /// <summary>Creates</summary>
    /// <param name="name">Name</param>
    public partial {|RH8203:C|}(string name) { }
}
```

After:

```csharp
public partial class C
{
    /// <summary>Creates</summary>
    public partial C(int size);

    /// {|RH8203:<inheritdoc/>|}

    /// <inheritdoc cref="object"/>
    public partial C(int size) { }

    /// <summary>Creates</summary>
    public partial C(string name);

    /// <remarks>Remarks</remarks>

    /// <inheritdoc/>
    // Note
    /// <summary>Creates</summary>
    /// <param name="name">Name</param>
    public partial C(string name) { }
}
```

The implementing part of a constructor changes in the same cases as a part of a method. Its defining part is not reported, before and after.

## Decisions

### RH8101, RH8105, and RH8108 judge each part by its own comment

Maintainer answer (question 1, option A): each part of a partial member is judged by its own comment, as RH8201 and RH8203 already do ([Documentation rules: which elements and parts are reported](../2026-11/documentation-rules-reported-elements.md)). The answer accepts what this asks of a member that inherits no documentation: each hand-written part needs a comment with a summary, `<inheritdoc/>` is reported there by RH8203, and so the full description stands on both parts:

```csharp
public partial class C
{
    /// <summary>Converts</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Convert<T>(int value);

    /// <summary>Converts</summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="value">Value</param>
    /// <returns>Result</returns>
    public partial int Convert<T>(int value) => 0;
}
```

is not reported.

### The rules that require a summary judge each part by its own comment too

Maintainer answer (question 2, option A): RH8020 to RH8025, RH8028, and RH8029 follow the same principle. A defining part without a summary of its own is reported, and one whose summary comes from an `<include>` element is not.

### Documentation whose verdict the specs leave open gives a part the verdict of a declaration in one part

This holds for a separator between two documentation comments, for XML that is not well-formed, and for an element written in a form that the specs leave open. It follows the pattern of the answers to questions 1 and 2: they judge a part by its own comment, and the verdict of a declaration in one part with the same leading trivia is the only one that does so without the other part. It is also the verdict the implementing part already had for the rules that require an element.

### RH8203 gives a part the verdict of a declaration in one part

Maintainer answer (question 3, option A): RH8203 gives every part of a partial member the verdict of a declaration in one part with the same documentation comments, also where they hold content that the compiler ignores, more than one `<inheritdoc>` element, or malformed XML. The answer accepts the new reports as well as the ones that go. It names every part, so it holds for the implementing part of a constructor too.

### The neighbouring shapes stay as they are

The answers to questions 1 and 2 include that, for the rules that require an element, a part without a comment, a partial constructor, a partial type, and a member with `[GeneratedCode]` on either part keep their results.

### One shared requirement instead of one per rule

The rules differ only in the element they require. SHARED-DOC-020 states whose documentation a part is judged by, for every rule that reports a declaration because its documentation lacks an element, and each rule spec refers to it.

## Alternatives considered

- **Judge a defining part whose comment is not well-formed XML by the implementing part's comment, as before** — rejected: the report would still depend on a comment that stands elsewhere, and the same broken comment is reported on a declaration in one part.
- **Join all documentation comments of a part, also across an ordinary comment or a directive** — rejected: elements the compiler ignores would count on a part and not on a declaration in one part, and reports on implementing parts would disappear.
- **Keep every RH8203 report on a part as it was** (question 3, option B) — rejected: a part would be reported for content that the compiler ignores, or not reported for an `<inheritdoc>` element that is reported on a declaration in one part, and the parts of a partial member would need a reading of their own.
- **Judge the member once, by the comment the compiler writes to the documentation file** — rejected: the implementing part's comment then decides alone, so an incomplete comment on the defining part stays unreported, and RH8201 and RH8203 judge the same two comments part by part.
- **Count an element that either part has for both parts** — rejected: the compiler joins the comments of a partial type, but not those of a partial member; a `<param>` on the defining part is missing from the documentation file when the implementing part has a comment without it, and no diagnostic would say so.
- **Remove only the wrong reports**, so that a complete part is no longer reported and nothing new is — rejected: an incomplete comment on the defining part would still be reported or not depending on the other part's comment.
- **Leave the rules that require a summary unchanged** — rejected: they would be the only documentation rules that require an element and judge the defining part by the other part's comment, and the same two comments would keep giving a different result when the parts swap them.
- **Leave the case unspecified and unchanged** — rejected: the rules contradict the comment directly above the reported parameter.
