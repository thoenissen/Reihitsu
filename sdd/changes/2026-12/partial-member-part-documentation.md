# RH8101, RH8105, and RH8108 judge each part of a partial member by its own documentation

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-DOC-020, SHARED-DOC-011, SHARED-DOC-012, SHARED-DIAG-004, RH8101-001, RH8105-001, RH8108-001 |

## What

RH8101 (`<param>`), RH8105 (`<returns>`), and RH8108 (`<typeparam>`) judge each part of a method or indexer that is declared in a defining and an implementing part by the documentation comment that this part carries, including what its `<include>` elements bring in. What the other part carries no longer changes whether a part is reported. SHARED-DOC-020 states this once for the three rules, and the second paragraph of SHARED-DIAG-004 names them next to RH8201 and RH8203. The specs of the three rules left the parts of a partial member uncovered until now.

Only verdicts on the defining part change. The implementing part was already judged by its own comment:

- a defining part whose comment lacks an element is reported also when the implementing part has the element or `<inheritdoc/>`;
- a defining part whose comment has every required element is no longer reported because the implementing part's comment lacks one.

Nothing changes for these neighbours:

- a partial constructor: a rule never reports its defining part (SHARED-DIAG-013), and its implementing part is judged by its own comment, as before;
- a partial type: the compiler joins the comments of all its parts into one documentation, so a `<typeparam>` on one part still documents the type parameter for every part. The specs leave partial types uncovered as before;
- extension declarations, which RH8032 and RH8033 check: they are no partial members, and SHARED-DOC-013 decides which of them share their documentation.

The rule pages stay as they are: each rule still requires the same element on a documented declaration.

## Why

The compiler gives the symbol of a defining part the implementing part's comment whenever that part has one. The three rules read the symbol's documentation, so they judged the defining part by a comment that stands elsewhere: they reported a parameter directly below the `<param>` element that describes it, and stayed silent about a part whose comment describes nothing. The first case also occurs when a source generator writes the implementing part with a comment of its own, as the .NET regular-expression generator does with a `<remarks>` element; the author of the defining part cannot change that comment.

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

### A generated implementing part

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

## Decisions

### One shared requirement instead of three rule requirements

The three rules differ only in the element they require. SHARED-DOC-020 states whose documentation a part is judged by, and each rule spec refers to it.

### The rules that require a summary are not changed

RH8001 to RH8029 decide whether a declaration is documented at all, which is a different question from which elements its documentation has. The parts of a partial element stay uncovered there (SHARED-DOC-001, SHARED-DOC-005).

## Alternatives considered

- **Judge the member once, by the comment the compiler writes to the documentation file** — rejected: the implementing part's comment then decides alone, so an incomplete comment on the defining part stays unreported, and RH8201 and RH8203 judge the same two comments part by part.
- **Count an element that either part has for both parts** — rejected: the compiler joins the comments of a partial type, but not those of a partial member; a `<param>` on the defining part is missing from the documentation file when the implementing part has a comment without it, and no diagnostic would say so.
- **Leave the case unspecified and unchanged** — rejected: the rules contradict the comment directly above the reported parameter.
