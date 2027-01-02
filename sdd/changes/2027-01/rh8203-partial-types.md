# RH8203 judges each part of a partial type by its own comment

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | RH8203-001, RH8203-002, RH8203-004, SHARED-DIAG-004 |
| Depends on | [The rules that require documentation elements judge each part of a partial member by its own documentation](../2026-12/partial-member-part-documentation.md) |

## What

RH8203 judges each part of a partial type like a type declared in one part with the same comments. The specs left the parts of a partial type uncovered until now.

- **The comment.** A part is judged by its own comment alone. A part without an `<inheritdoc>` element is not reported because another part has one, and a part with `<inheritdoc/>` is reported whatever another part holds: `<inheritdoc cref="…"/>`, malformed XML, or a description.
- **The base list.** Whether the type inherits documentation is a fact of the type: a base list on any part counts for every part, also when that part is in generated code.
- **Generated code.** Nothing is reported in a part that is in generated code: one in a generated file, one that carries the `[GeneratedCode]` attribute, or one inside a type declaration that carries it. This holds for the part itself and for every declaration inside it. What the comment of such a part holds changes nothing on a hand-written part.

This holds for every type that can be partial: a class, struct, interface, record, record struct, and union. The order of the parts does not matter.

Nothing changes for these neighbours:

- a type with the `partial` modifier and only one part;
- a part of a partial method, property, indexer, event, or constructor, which is judged by its own comment already, unless it lies in a part of a type that carries the `[GeneratedCode]` attribute or is inside a type that does;
- a union that SHARED-DOC-019 leaves unjudged: a `<param>` or `<paramref>` element on any part keeps every part from being reported;
- the rules that require a type to be documented, and RH8108, which judge the joined documentation of all parts and report a type once (SHARED-DOC-026).

The rule page stays as it is: `<inheritdoc/>` is still allowed only on a declaration that inherits documentation, and the way to fix it is the same.

## Why

The rule read two documentations at once: the part's own comment and the joined comments of all parts. One `<inheritdoc/>` therefore reported every part with a comment, also one that has only a `<summary>` and nothing to correct, and a `cref` attribute or malformed XML on one part hid an `<inheritdoc/>` on another. It looked for the base list on the reported part alone, so a part was reported although the type inherits documentation. And the compiler hides reports in a type marked with `[GeneratedCode]`, but not in a marked part of a type with several parts, so the rule reported code that a generator rewrites.

## Visible output changes

### 1. No part has a base list

Before:

```csharp
/// <summary>Service</summary>
public partial class {|RH8203:A|} { }

/// {|RH8203:<inheritdoc/>|}
public partial class A { }

/// <inheritdoc cref="object"/>
public partial class B { }

/// <inheritdoc/>
public partial class B { }
```

After; the second part of `B` is a new report:

```csharp
/// <summary>Service</summary>
public partial class A { }

/// {|RH8203:<inheritdoc/>|}
public partial class A { }

/// <inheritdoc cref="object"/>
public partial class B { }

/// {|RH8203:<inheritdoc/>|}
public partial class B { }
```

These types keep their reports:

```csharp
/// {|RH8203:<inheritdoc/>|}
public partial class C { }

/// {|RH8203:<inheritdoc/>|}
public partial class C { }

/// {|RH8203:<inheritdoc/>|}
public partial class D { }

public partial class D { }

/// {|RH8203:<inheritdoc/>|}
public partial class E { }

/// <inheritdoc cref="object"/>
public partial class E { }

/// {|RH8203:<inheritdoc/>|}
public partial class F { }

/// <remarks>a & b</remarks>
public partial class F { }
```

### 2. The `<inheritdoc/>` stands in a later comment or comes from an `<include>` element

The name of the part is reported in this case, as for a type in one part. Before:

```csharp
/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class {|RH8203:A|} { }

/// <summary>Service</summary>
public partial class {|RH8203:A|} { }

/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class B { }

/// <remarks>a & b</remarks>
public partial class B { }

/// <inheritdoc cref="object"/>
public partial class C { }

/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class C { }
```

After; the reports on `B` and `C` are new:

```csharp
/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class {|RH8203:A|} { }

/// <summary>Service</summary>
public partial class A { }

/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class {|RH8203:B|} { }

/// <remarks>a & b</remarks>
public partial class B { }

/// <inheritdoc cref="object"/>
public partial class C { }

/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class {|RH8203:C|} { }
```

An `<include>` element that brings in `<inheritdoc/>` in place of the two comments changes the same way.

These types keep their reports:

```csharp
/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class {|RH8203:D|} { }

/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class {|RH8203:D|} { }

/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class {|RH8203:E|} { }

/// {|RH8203:<inheritdoc/>|}
public partial class E { }
```

### 3. A part has a base list

Before:

```csharp
/// <summary>Base</summary>
public class Base { }

/// {|RH8203:<inheritdoc/>|}
public partial class A { }

public partial class A : Base { }

/// <summary>Service</summary>
public partial class {|RH8203:B|} { }

/// <inheritdoc/>
public partial class B : Base { }

/// {|RH8203:<inheritdoc/>|}
public partial class C { }

/// <inheritdoc/>
public partial class C : Base { }
```

After: not reported.

### 4. A part carries the `[GeneratedCode]` attribute

Before:

```csharp
using System.CodeDom.Compiler;

/// <summary>Base</summary>
public class Base { }

/// <summary>Service</summary>
public partial class {|RH8203:A|} { }

/// {|RH8203:<inheritdoc/>|}
[GeneratedCode("Generator", "1.0")]
public partial class A { }

/// {|RH8203:<inheritdoc/>|}
public partial class B { }

/// {|RH8203:<inheritdoc/>|}
[GeneratedCode("Generator", "1.0")]
public partial class B { }

/// {|RH8203:<inheritdoc/>|}
public partial class C { }

/// <summary>Service</summary>
[GeneratedCode("Generator", "1.0")]
public partial class {|RH8203:C|} { }

public partial class D { }

/// {|RH8203:<inheritdoc/>|}
[GeneratedCode("Generator", "1.0")]
public partial class D { }

/// {|RH8203:<inheritdoc/>|}
public partial class E { }

[GeneratedCode("Generator", "1.0")]
public partial class E : Base { }

/// <summary>Service</summary>
public partial class {|RH8203:F|} { }

/// <inheritdoc/>
[GeneratedCode("Generator", "1.0")]
public partial class F : Base { }

/// <inheritdoc cref="object"/>
[GeneratedCode("Generator", "1.0")]
public partial class G { }

/// <inheritdoc/>
public partial class G { }

/// <remarks>a & b</remarks>
[GeneratedCode("Generator", "1.0")]
public partial class H { }

/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class H { }
```

After; the reports on `G` and `H` are new:

```csharp
using System.CodeDom.Compiler;

/// <summary>Base</summary>
public class Base { }

/// <summary>Service</summary>
public partial class A { }

/// <inheritdoc/>
[GeneratedCode("Generator", "1.0")]
public partial class A { }

/// {|RH8203:<inheritdoc/>|}
public partial class B { }

/// <inheritdoc/>
[GeneratedCode("Generator", "1.0")]
public partial class B { }

/// {|RH8203:<inheritdoc/>|}
public partial class C { }

/// <summary>Service</summary>
[GeneratedCode("Generator", "1.0")]
public partial class C { }

public partial class D { }

/// <inheritdoc/>
[GeneratedCode("Generator", "1.0")]
public partial class D { }

/// <inheritdoc/>
public partial class E { }

[GeneratedCode("Generator", "1.0")]
public partial class E : Base { }

/// <summary>Service</summary>
public partial class F { }

/// <inheritdoc/>
[GeneratedCode("Generator", "1.0")]
public partial class F : Base { }

/// <inheritdoc cref="object"/>
[GeneratedCode("Generator", "1.0")]
public partial class G { }

/// {|RH8203:<inheritdoc/>|}
public partial class G { }

/// <remarks>a & b</remarks>
[GeneratedCode("Generator", "1.0")]
public partial class H { }

/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class {|RH8203:H|} { }
```

### 5. A part lies in a generated file

The hand-written file, before:

```csharp
/// <summary>Base</summary>
public class Base { }

/// <summary>Service</summary>
public partial class {|RH8203:A|} { }

/// {|RH8203:<inheritdoc/>|}
public partial class B { }

/// <inheritdoc/>
public partial class C { }

/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class D { }
```

The generated file, compiled first, in which nothing is reported, before and after:

```csharp
// <auto-generated/>
/// <inheritdoc/>
public partial class A { }

public partial class B : Base { }

/// <inheritdoc cref="object"/>
public partial class C { }

/// <remarks>a & b</remarks>
public partial class D { }
```

The hand-written file, after; the reports on `C` and `D` are new:

```csharp
/// <summary>Base</summary>
public class Base { }

/// <summary>Service</summary>
public partial class A { }

/// <inheritdoc/>
public partial class B { }

/// {|RH8203:<inheritdoc/>|}
public partial class C { }

/// <remarks>Remarks</remarks>

/// <inheritdoc/>
public partial class {|RH8203:D|} { }
```

### 6. A nested part lies inside a part that carries the attribute

Before:

```csharp
using System.CodeDom.Compiler;

/// <summary>Outer</summary>
public partial class Outer
{
    /// <summary>Nested</summary>
    public partial class {|RH8203:Nested|} { }
}

[GeneratedCode("Generator", "1.0")]
public partial class Outer
{
    /// {|RH8203:<inheritdoc/>|}
    public partial class Nested { }
}
```

After: not reported.

### 7. Other declarations inside a part that carries the attribute

Before:

```csharp
using System.CodeDom.Compiler;

/// <summary>Service</summary>
public partial class C
{
    /// {|RH8203:<inheritdoc/>|}
    public partial void Run();

    /// <summary>Stops</summary>
    public partial void Stop();
}

[GeneratedCode("Generator", "1.0")]
public partial class C
{
    /// <summary>Runs</summary>
    public partial void Run() { }

    /// {|RH8203:<inheritdoc/>|}
    public partial void Stop() { }

    /// {|RH8203:<inheritdoc/>|}
    public void Pause() { }

    /// {|RH8203:<inheritdoc/>|}
    public int Count;

    /// {|RH8203:<inheritdoc/>|}
    public int Size { get; set; }

    /// {|RH8203:<inheritdoc/>|}
    public class Nested { }

    /// {|RH8203:<inheritdoc/>|}
    public enum E { }

    /// {|RH8203:<inheritdoc/>|}
    public delegate void Handler();
}
```

After: only the `<inheritdoc/>` of `Run` in the hand-written part is reported. Every other kind of declaration inside the marked part changes the same way.

## Decisions

### Each part is judged by its own comment

Decided by the maintainer (output question 1, option A): every hand-written part whose own comment holds `<inheritdoc/>` is reported, and a part whose comment holds none never is. Each element has to be replaced where it stands, so every one is marked at once, and a partial type behaves like a partial member. The answer covers entries 1 and 2 with the new reports there, and the new reports in entries 4 and 5, where the `cref` attribute or the malformed XML stands on a generated part.

### A base list on any part counts

Part of the same question, where it holds under both options: a base list on any part, generated or not, counts for the whole type. It also follows from SHARED-DIAG-004, which decides a fact about the declaration as a whole by the symbol.

### Nothing is reported in a part in generated code

Part of the same question, under both options, for the part and for the declarations inside it. SHARED-DIAG-001 already forbids every report in code marked with the attribute, and SHARED-DOC-026 names which parts of a type are in generated code; RH8203 uses the same condition. The attribute has to stand on the part of the type: a hand-written defining part whose implementing part lies in a marked part of the type is not marked itself and stays reported.

### The partial type joins the existing requirements

RH8203-001 and RH8203-004 already judge a partial member this way, and SHARED-DOC-026 already sends the rules that check a written element to the second paragraph of SHARED-DIAG-004. A new shared requirement would serve one rule and restate that principle.

## Alternatives considered

- **Judge the type once, by the comments of all hand-written parts together** — rejected by the maintainer: a second `<inheritdoc/>` would come up only after the first is replaced, and an `<inheritdoc cref="…"/>` on one part would hide an `<inheritdoc/>` on another.
- **Only remove the wrong reports and add none** — rejected: whether an `<inheritdoc/>` is reported would still depend on the comment of another part.
- **Count only a base list that the reported part writes** — rejected: a base list belongs to the type, and a part that does not repeat it inherits the same documentation.
