# Documentation rules report on every declaration that can be documented

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-DOC-020 (added), SHARED-DOC-021 (added), SHARED-DOC-015 (changed), SHARED-DIAG-004 (second paragraph extended), RH8101-001 (clarified), RH8102-001 (changed), RH8103-001 (changed), RH8109-001 (changed), RH8110-001 (changed), RH8202-001 (changed) |

## What

RH8102, RH8103, RH8109, RH8110, and RH8202 report a `<param>`, `<typeparam>`, or `<value>` element that describes something the declaration does not have, does not name what it describes, or repeats the summary. Until now, each rule checked only some kinds of declarations, and RH8102 and RH8109 only declarations with at least one parameter or type parameter.

- **Every declaration that can be documented is checked** by all five rules (SHARED-DOC-020): every type, delegate, member, enum member, and extension block, whatever its accessibility, explicit interface implementations included. A comment the compiler gives no documentation entry, such as one in front of a namespace or an accessor, is still not reported. Neither is one on the defining part of a partial constructor, as SHARED-DIAG-013 states.
- **A declaration without parameters has none to describe** (SHARED-DOC-015): every named `<param>` on it is reported by RH8102, and every named `<typeparam>` on a declaration without type parameters by RH8109. A union's case types are not parameters. The parts of a partial type are judged one by one, by the parameter list each part carries.
- **The `value` of a setter is a parameter** (SHARED-DOC-021): RH8102 does not report `<param name="value">` behind the parameters of a property or indexer that has a `set` or `init` accessor. In any other position, it is reported like every other misplaced element. A `value` without an element is still not reported.

RH8101, RH8104, RH8108, and RH8111 check the declarations they checked before.

## Why

The same element was reported on one declaration and passed over on another, only because of the declaration's kind or because it had some other parameter: `<param name="c">` was reported on `M(int a, int b)` and not on `M()`, and `<param>` without a name on a class and not on an interface. No reason stood behind these boundaries. The element documents something that does not exist, and that is as wrong on a field as on a method. This is each rule's own gap in the sense of [P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11), not a new construct.

## Visible output changes

In every *after* block, the marked spans are reported. Every block states all diagnostics of the five rules for its input.

### 1. RH8102 and RH8109 — declarations without parameters or type parameters

```csharp
// input; before: not reported
/// <summary>
/// Service
/// </summary>
/// <param name="z">Z</param>
/// <typeparam name="T">T</typeparam>
public class Service
{
    /// <summary>
    /// Creates the service
    /// </summary>
    /// <param name="a">A</param>
    /// <typeparam name="T">T</typeparam>
    public Service()
    {
    }

    /// <summary>
    /// Count
    /// </summary>
    /// <param name="a">A</param>
    /// <typeparam name="T">T</typeparam>
    public int Count { get; }

    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="a">A</param>
    /// <typeparam name="T">T</typeparam>
    public void Run()
    {
    }
}
```

```csharp
// after
/// <summary>
/// Service
/// </summary>
/// {|RH8102:<param name="z">Z</param>|}
/// {|RH8109:<typeparam name="T">T</typeparam>|}
public class Service
{
    /// <summary>
    /// Creates the service
    /// </summary>
    /// {|RH8102:<param name="a">A</param>|}
    /// {|RH8109:<typeparam name="T">T</typeparam>|}
    public Service()
    {
    }

    /// <summary>
    /// Count
    /// </summary>
    /// {|RH8102:<param name="a">A</param>|}
    /// {|RH8109:<typeparam name="T">T</typeparam>|}
    public int Count { get; }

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

The same holds for the other kinds of declarations without parameters or type parameters: structs, interfaces, records, record structs, enums, delegates, destructors, indexers, fields, events, operators, and conversion operators.

A member of an extension block does not declare the receiver or the type parameters of the block. RH8102 already reported the receiver's name on a method with a parameter of its own:

```csharp
// input; before: not reported
using System.Collections.Generic;

/// <summary>
/// Extensions
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Lists
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="values">Values</param>
    extension<T>(List<T> values)
    {
        /// <summary>
        /// Resets the list
        /// </summary>
        /// <typeparam name="T">Element</typeparam>
        /// <param name="values">Values</param>
        public void Reset()
        {
        }
    }
}
```

```csharp
// after
using System.Collections.Generic;

/// <summary>
/// Extensions
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Lists
    /// </summary>
    /// <typeparam name="T">Element</typeparam>
    /// <param name="values">Values</param>
    extension<T>(List<T> values)
    {
        /// <summary>
        /// Resets the list
        /// </summary>
        /// {|RH8109:<typeparam name="T">Element</typeparam>|}
        /// {|RH8102:<param name="values">Values</param>|}
        public void Reset()
        {
        }
    }
}
```

The `__arglist` of a parameter list has no name, so no element describes it. RH8102 already reported every other name in its position:

```csharp
// input; before: not reported
/// <summary>
/// Service
/// </summary>
public static class Service
{
    /// <summary>
    /// Runs
    /// </summary>
    /// <param name="a">A</param>
    /// <param name="__arglist">Arguments</param>
    public static void Run(int a, __arglist)
    {
    }
}
```

```csharp
// after
/// <summary>
/// Service
/// </summary>
public static class Service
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

### 2. RH8103 and RH8110 — elements without a name on further kinds of declarations

```csharp
// input; before: not reported
/// <summary>
/// Contract
/// </summary>
/// <param>Unnamed</param>
public interface IContract
{
    /// <summary>
    /// Size
    /// </summary>
    /// <param>Unnamed</param>
    /// <typeparam>Unnamed</typeparam>
    int Size { get; }
}

/// <summary>
/// Service
/// </summary>
public class Service
{
    /// <summary>
    /// Creates the service
    /// </summary>
    /// <typeparam>Unnamed</typeparam>
    public Service()
    {
    }
}
```

```csharp
// after
/// <summary>
/// Contract
/// </summary>
/// {|RH8103:<param>Unnamed</param>|}
public interface IContract
{
    /// <summary>
    /// Size
    /// </summary>
    /// {|RH8103:<param>Unnamed</param>|}
    /// {|RH8110:<typeparam>Unnamed</typeparam>|}
    int Size { get; }
}

/// <summary>
/// Service
/// </summary>
public class Service
{
    /// <summary>
    /// Creates the service
    /// </summary>
    /// {|RH8110:<typeparam>Unnamed</typeparam>|}
    public Service()
    {
    }
}
```

RH8103 newly checks interfaces, enums, destructors, properties, fields, and events; RH8110 newly checks enums, constructors, destructors, properties, indexers, fields, events, operators, and conversion operators.

### 3. RH8202 — `<value>` on every declaration, with its code fix

```csharp
// input; before: not reported
/// <summary>
/// Contract
/// </summary>
/// <value>Contract</value>
public interface INotifier
{
    /// <summary>
    /// Count
    /// </summary>
    int Count { get; }
}

/// <summary>
/// Notifier
/// </summary>
public class Notifier : INotifier
{
    /// <summary>
    /// Limit
    /// </summary>
    /// <value>Limit</value>
    private const int Limit = 1;

    /// <summary>
    /// Count
    /// </summary>
    /// <value>Count</value>
    int INotifier.Count => Limit;

    /// <summary>
    /// Runs
    /// </summary>
    /// <value>Not a property</value>
    public void Run()
    {
    }
}
```

```csharp
// after
/// <summary>
/// Contract
/// </summary>
/// {|RH8202:<value>Contract</value>|}
public interface INotifier
{
    /// <summary>
    /// Count
    /// </summary>
    int Count { get; }
}

/// <summary>
/// Notifier
/// </summary>
public class Notifier : INotifier
{
    /// <summary>
    /// Limit
    /// </summary>
    /// {|RH8202:<value>Limit</value>|}
    private const int Limit = 1;

    /// <summary>
    /// Count
    /// </summary>
    /// {|RH8202:<value>Count</value>|}
    int INotifier.Count => Limit;

    /// <summary>
    /// Runs
    /// </summary>
    /// {|RH8202:<value>Not a property</value>|}
    public void Run()
    {
    }
}
```

```csharp
// after the code fix, which removes the element as it does on a property
/// <summary>
/// Contract
/// </summary>
public interface INotifier
{
    /// <summary>
    /// Count
    /// </summary>
    int Count { get; }
}

/// <summary>
/// Notifier
/// </summary>
public class Notifier : INotifier
{
    /// <summary>
    /// Limit
    /// </summary>
    private const int Limit = 1;

    /// <summary>
    /// Count
    /// </summary>
    int INotifier.Count => Limit;

    /// <summary>
    /// Runs
    /// </summary>
    public void Run()
    {
    }
}
```

The same holds for every other kind of declaration, and for an explicitly implemented indexer.

### 4. All five rules — an enum member

```csharp
// input; before: not reported
/// <summary>
/// Color
/// </summary>
public enum Color
{
    /// <summary>
    /// Red
    /// </summary>
    /// <param name="shade">Shade</param>
    /// <param>Unnamed</param>
    /// <typeparam name="T">Type</typeparam>
    /// <typeparam>Unnamed</typeparam>
    /// <value>Red</value>
    Red
}
```

```csharp
// after; the RH8202 code fix removes the <value> line
/// <summary>
/// Color
/// </summary>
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
```

### 5. All five rules — an extension block

```csharp
// input; before: not reported
using System.Collections.Generic;

/// <summary>
/// Extensions
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Lists
    /// </summary>
    /// <typeparam name="TItem">Element</typeparam>
    /// <typeparam>Unnamed</typeparam>
    /// <param name="list">List</param>
    /// <param>Unnamed</param>
    /// <value>Lists</value>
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

    /// <summary>
    /// Text values
    /// </summary>
    /// <param name="value">Value</param>
    extension(string)
    {
    }
}
```

```csharp
// after; the RH8202 code fix removes the <value> line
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

    /// <summary>
    /// Text values
    /// </summary>
    /// {|RH8102:<param name="value">Value</param>|}
    extension(string)
    {
    }
}
```

### 6. RH8102, RH8103, and RH8202 — a union

```csharp
// input; before: not reported
/// <summary>
/// Shape
/// </summary>
/// <param name="circle">Circle</param>
/// <param>Unnamed</param>
/// <value>Shape</value>
public union Shape(int, string);
```

```csharp
// after; the RH8202 code fix removes the <value> line
/// <summary>
/// Shape
/// </summary>
/// {|RH8102:<param name="circle">Circle</param>|}
/// {|RH8103:<param>Unnamed</param>|}
/// {|RH8202:<value>Shape</value>|}
public union Shape(int, string);
```

A `<typeparam>` element that names a type parameter of a non-generic union is reported by RH8109, as on any other declaration.

### 7. RH8102 — `<param name="value">` on properties, indexers, and events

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
    /// <param name="value">Count</param>
    public int Count { get; }

    /// <summary>
    /// Weight
    /// </summary>
    /// <param name="other">Weight</param>
    public int Weight { get; set; }

    /// <summary>
    /// Changed
    /// </summary>
    /// <param name="value">Handler</param>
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
}
```

| Declaration and element | Before | After |
|---|---|---|
| `Size { get; set; }`, `value` | not reported | not reported |
| `Width { get; init; }`, `value` | not reported | not reported |
| `Count { get; }`, `value` | not reported | RH8102 on the element |
| `Weight { get; set; }`, `other` | not reported | RH8102 on the element |
| event `Changed`, `value` | not reported | RH8102 on the element |
| indexer with `set`, `value` behind `index` | RH8102 on the element | not reported |

The `value` counts as the last parameter, so its position counts:

```csharp
/// <summary>
/// Grid
/// </summary>
public class Grid
{
    /// <summary>
    /// Item
    /// </summary>
    /// <param name="value">New item</param>
    public int this[int index] { get => index; set { } }

    /// <summary>
    /// Item
    /// </summary>
    /// <param name="value">New item</param>
    /// <param name="index">Index</param>
    public int this[long index] { get => 0; set { } }

    /// <summary>
    /// Item
    /// </summary>
    /// <param name="x">Column</param>
    /// <param name="value">New item</param>
    public int this[int x, int y] { get => 0; set { } }

    /// <summary>
    /// Size
    /// </summary>
    /// <param name="other">Other</param>
    /// <param name="value">New size</param>
    public int Size { get; set; }

    /// <summary>
    /// Width
    /// </summary>
    /// <param name="value">New width</param>
    /// <param name="value">New width again</param>
    public int Width { get; set; }

    /// <summary>
    /// Height
    /// </summary>
    /// <param>Unnamed</param>
    /// <param name="value">New height</param>
    public int Height { get; set; }
}
```

| Declaration and elements | Before | After |
|---|---|---|
| `this[int index]`: only `value` | RH8102 on `value` | RH8102 on `value` |
| `this[long index]`: `value`, `index` | RH8102 on both | RH8102 on both |
| `this[int x, int y]`: `x`, `value` | RH8102 on `value` | RH8102 on `value` |
| `Size`: `other`, `value` | not reported | RH8102 on both |
| `Width`: `value`, `value` | not reported | RH8102 on the second |
| `Height`: unnamed, `value` | not reported | RH8103 on the unnamed element, RH8102 on `value` |

### 8. RH8102 — a part of a partial type without the parameter list

```csharp
// input; before: not reported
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
/// <param name="x">X</param>
public partial class Point
{
}
```

```csharp
// after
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

### 9. Rule pages

| Page | Before | After |
|---|---|---|
| RH8102, *Description* | "This rule requires `<param>` tags to match the declaration's parameters and appear in the same order." | the same, followed by "A `<param>` tag on a declaration that has no such parameter, such as a class, a property, or a field, is reported as well. The `value` of a `set` or `init` accessor counts as the last parameter of its property or indexer." |
| RH8102, *How to fix it* | "Rename or reorder the `<param>` tags so they exactly match the parameter list." | the same, followed by "Remove a tag that describes no parameter of the declaration." |
| RH8103, *Description* | "This rule requires each `<param>` tag to declare the parameter name through its `name` attribute." | "This rule requires each `<param>` tag to declare the parameter name through its `name` attribute, on every kind of declaration." |
| RH8103, *How to fix it* | "Add the correct `name` attribute to every `<param>` tag." | the same, followed by "Remove the tag when the declaration has no parameter it describes." |
| RH8109, *Description* | "This rule requires `<typeparam>` tags to match the declaration's generic type parameters and appear in the same order." | the same, followed by "A `<typeparam>` tag on a declaration that has no such type parameter, such as a non-generic class, a constructor, or a property, is reported as well." |
| RH8109, *How to fix it* | "Rename or reorder the `<typeparam>` tags so they line up exactly with the generic type parameter list." | the same, followed by "Remove a tag that describes no type parameter of the declaration." |
| RH8110, *Description* | "This rule requires each `<typeparam>` tag to declare the generic type parameter name through its `name` attribute." | "This rule requires each `<typeparam>` tag to declare the generic type parameter name through its `name` attribute, on every kind of declaration." |
| RH8110, *How to fix it* | "Add the correct `name` attribute to every `<typeparam>` tag." | the same, followed by "Remove the tag when the declaration has no type parameter it describes." |
| RH8202, *Description* | "This rule forbids the `<value>` tag in the XML documentation of properties and indexers." | "This rule forbids the `<value>` tag in the XML documentation of every declaration." |
| RH8202, *Why is this a problem?* | ends with "… keeps every property in the code base documented the same way." | the same, followed by "On a field, a constant, or an enum member, the tag repeats the summary just the same; on any other declaration, such as a method or a class, it describes a value that does not exist." |

The rows are complete; the examples on the pages stay as they are.

## Decisions

### The rules report on every declaration that can be documented

Decided by the maintainer before the change was written (thoenissen/Reihitsu#1195 Q2 and thoenissen/Reihitsu#1199 Q3, option A each): the element documents something that does not exist. A declaration can be documented when the compiler generates a documentation entry for it, which is what the requirement names, so a kind of declaration that C# gains later is covered without a new decision.

The same reason decides three further cases, in each of which the compiler binds the element to nothing: `<param name="__arglist">` in the position of an `__arglist`, an element on a member of an extension block that names the block's receiver or type parameter, and `<param name="value">` on `extension(string)`, whose receiver has no name.

### RH8202 reports explicit interface implementations

Decided by the maintainer (thoenissen/Reihitsu#1199 Q1): only a *missing* summary is exempt on an explicit implementation. It holds for every kind of member, properties and indexers included, so an explicit method is not reported next to a silent explicit property.

### Enum members and extension blocks are declarations of their own

Decided by the maintainer (output questions 1 and 2, option A each): all five rules report on both. An enum member has a documentation entry of its own, and an extension block has a parameter and type parameters that its documentation can misname. Correctly named elements on an extension block are not reported. Extension blocks that the compiler merges into one entry are checked one by one, like the parts of a partial type, because the compiler warns on each.

### RH8102 and RH8103 report on a union

Decided by the maintainer (output question 3, option A). This reverses, for these two rules, the earlier decision in [Naming and documentation rules for union declarations](../2026-11/union-naming-documentation.md) that RH8101 to RH8104 do not check a union. No `<param>` on a union can describe anything, and a named one makes the generation of the documentation file fail. RH8101 and RH8104 still do not check a union. SHARED-DOC-019 does not apply to RH8102 and RH8103, because they read the comment as written and not the compiler's expansion of it.

### The `value` of a setter exists

Decided by the maintainer (output question 4, option A): RH8102 does not report `<param name="value">` on a property with a `set` or `init` accessor. A get-only property and an event have no such parameter in the compiler's documentation, so the element is reported there. The same decision for an indexer with such an accessor had been taken before (thoenissen/Reihitsu#1449) and is carried out here, so a property and an indexer do not differ.

The `value` counts as the last parameter, so its position counts. Decided by the maintainer in a later question (option A): a `value` in front of the other parameters, in place of a parameter without an element, a second time, or behind a surplus or unnamed element is reported, as RH8102 does for every other parameter. This refines the decision above, which is about a `value` that is the only element of a property.

### Each part of a partial type is judged by its own parameter list

Decided by the maintainer (output question 5, option A): the part the comment stands on has no such parameter, and the compiler warns there and only there. SHARED-DIAG-004 names these elements as text that one part writes independently of the others.

### The rule pages state the wider scope

Decided by the maintainer (option A): the pages of all five rules change, with the texts of section 9. On a declaration without parameters, the advice to rename or reorder a tag, or to give it a name, does not help; the reader has to remove it.

### One shared requirement states the declarations

The five rules reference SHARED-DOC-020 instead of listing declaration kinds, so the lists cannot drift apart again.

## Alternatives considered

- **Keep a list of declaration kinds in each rule's requirement** — rejected: the five lists had already come to differ without a reason.
- **Leave extension blocks to rules of their own**, as RH8031 to RH8033 are for missing documentation — rejected by the maintainer (output question 2): the elements and their mistakes are the same as on a method.
- **Judge a partial type's `<param>` elements against the parameter list of any part** — rejected by the maintainer (output question 5): the compiler does not bind the element there.
- **Report `<param name="value">` on every property** — rejected by the maintainer (output question 4): the compiler accepts it on a property that can be set.
- **Never report `<param name="value">` where a setter exists**, whatever its position — rejected by the maintainer: the position of every other parameter's description counts as well.
- **Change only the page of RH8202** — rejected by the maintainer: the other four pages would not say that the rules report on declarations without parameters, nor what to do there.
- **Widen RH8104 and RH8111 to the same declarations** — rejected: nothing asks for it; this change is about elements that describe nothing, not about elements without text.
