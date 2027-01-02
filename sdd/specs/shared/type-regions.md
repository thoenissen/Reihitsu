# Shared — Regions of a type

| | |
|---|---|
| ID prefix | SHARED-TYPEREGION |
| Status | Active |
| Code owners | `TypesOrganizedWithRegionsAnalyzerBase` |
| Uses | FMT-REGION-003 |

This spec covers what the region rules share about where a region sits: when a region directive is inside an element or between declarations (RH7303, RH7304, RH7310), what the top-level regions of a type declaration are and which declaration a region belongs to (RH7302, RH7305, RH7305A, RH7306, RH7307, RH7308, RH7309, RH7311, RH7401–RH7412), which regions a rule compares with each other (RH7311), and what RH7305 (every type with members) and RH7305A (only types with several kinds of member) share beyond that: which type declarations they check, which members they count, when a type counts as organized with regions, and where the diagnostic is. Which of these regions or types a rule reports is each rule's own spec.

## Non-goals

- Which members belong in which region — RH7308 — and the order of the regions — RH7309.
- The names of the regions — RH7302, RH7306, RH7307, RH7311.
- A code fix for RH7305 or RH7305A. Which regions a type should have is the user's decision, so neither rule offers one.
- How `#region` and `#endregion` directives pair — FMT-REGION-003.

## Requirements

### SHARED-TYPEREGION-001 — Top-level type declarations are checked

A rule MUST check every class, struct, interface, record, record struct, and union declaration that is not declared inside another type, and each declaration of a `partial` type on its own. It MUST NOT report a type declared inside another type, an enum declaration, or a delegate declaration.

Why: A nested type is a member of the type around it, so the enclosing type's regions already group it; asking for regions inside it as well would demand a second outline for one entry of the first. An enum's members are values, not a mix of declarations to navigate. A union's body holds methods, properties, static fields, and nested types like a struct's body, so its outline is read the same way. Each declaration of a partial type is what the user reads in one file, so it is checked with the members it declares itself.

Example — RH7305:

```csharp
class {|RH7305:C|}
{
    #region Methods

    void M()
    {
    }

    #endregion

    class D
    {
        int _x;

        void N()
        {
        }
    }
}

enum E
{
    A,
    B,
}

union {|RH7305:U|}(int, string)
{
    int Get() => 1;
}
```

`C` is reported because its nested type `D` lies outside every region, and the union `U` because its method lies outside every region; `D` and `E` are not reported. For a partial type, only the declaration with a member outside every region is reported:

```csharp
partial class P
{
    #region Methods

    void A()
    {
    }

    #endregion
}

partial class {|RH7305:P|}
{
    void B()
    {
    }
}
```

### SHARED-TYPEREGION-002 — The members a type declares itself are counted

A rule MUST count the members the type declaration declares directly: nested types (enums and extension blocks included), delegates, fields, constructors, finalizers, properties, indexers, events in both forms, methods, operators, and conversion operators. It MUST NOT report a type that declares none of them.

A nested declaration counts as one member of the type around it; what it declares itself MUST NOT be counted for the type around it. A region among the members of a nested class, struct, interface, record, record struct, union, or extension block, or among the values of a nested enum, MUST belong to that nested declaration (SHARED-TYPEREGION-006).

Why: These are the declarations a reader navigates by. A type without any — an empty class or a positional record whose members are all generated from its parameter list — has nothing to organize. A nested type or enum is one entry of the outline around it; what lies inside its braces is its own outline.

Example — RH7305:

```csharp
class C
{
}

record R(int X);

union U(int, string);
```

is not reported — a union's case types are not members it declares — and neither is a type whose only member is a nested enum in a region, whatever regions the enum has among its values:

```csharp
class C
{
    #region Types

    enum E
    {
        #region Values
        A,
        #endregion
    }

    #endregion
}
```

### SHARED-TYPEREGION-003 — A type is organized when every counted member is in a top-level region

A type declaration MUST count as organized with regions exactly when every member it counts (SHARED-TYPEREGION-002) lies in one of its top-level regions (SHARED-TYPEREGION-006).

Why: The top-level regions of a type's body are its outline. A region around the type groups types, not members, and a region inside a method body hides statements, not members, so neither tells the reader where a member is. A nested region still lies inside the outer one, so a member in it is accounted for.

Example — RH7305, a member inside a nested region counts:

```csharp
class C
{
    #region Members

    #region Fields

    int _a;

    #endregion

    void M()
    {
    }

    #endregion
}
```

is not reported, while a region around the type or inside a body does not count:

```csharp
#region Types
class {|RH7305:C|}
{
    void M()
    {
        #region Body
        var a = 1;
        #endregion
    }
}
#endregion
```

### SHARED-TYPEREGION-004 — The diagnostic is on the type's name

A rule MUST report at most one diagnostic per type declaration, located on the type's identifier.

Why: The finding is about the type's shape as a whole, not about one member; one diagnostic on the name keeps a type with many members outside regions from flooding the list.

Example:

```csharp
interface {|RH7305:I|}
{
    void M();

    int P { get; }
}
```

### SHARED-TYPEREGION-005 — Inside an element and between declarations

A region directive stands in front of the token whose leading trivia holds it. The elements are a member of a type, of an extension block, or of an enum; a type, a delegate, an extension block, and a namespace declaration; a using directive; an extern alias directive; and an attribute list of the file. A top-level statement is not an element in this sense; SHARED-TYPEREGION-008 decides the regions around top-level statements.

A rule MUST treat a region directive as inside an element when an element holds the directive's token behind that element's first token, except when the token is:

- the first token of another element, such as a member of a type;
- the comma behind a member of an enum; or
- the closing brace of a type, an extension block, an enum, or a namespace.

A rule MUST treat every other region directive as between declarations, unless SHARED-TYPEREGION-007 or SHARED-TYPEREGION-008 treats it as inside an element. An element is an entry of a list of declarations or directives that a file, a namespace, a type, an extension block, or an enum holds, so, apart from a file's top-level statements, which SHARED-TYPEREGION-008 decides, the places between declarations are those where such a list can take another entry: in front of an element's first token, in front of the closing brace that ends the list, at the end of the file, and between a member of an enum and its comma. The conditions, each with both sides:

- **Inside a member.** Every place behind a member's first token up to its last token is inside it: a body, an accessor list, a lambda, an expression body, an initializer, the value of an enum member, a parameter list, a parameter's default value, constructor-initializer arguments, a gap between two modifiers or two attribute lists, and the arguments of an attribute. A directive above the member, its attribute lists included, stands in front of its first token and is between declarations.
- **In the header of a type, an extension block, or a namespace.** A directive in front of the opening brace, or in the base list, the type parameters, the primary-constructor parameters, or the constraints, is inside the type. A directive between the members the braces enclose, above the first one, or in front of the closing brace is between declarations, at every depth.
- **Excluded code.** A directive in a branch that `#if` excludes is judged by the same token as any other: the next token the build compiles.

Why: The maintainer decided that a region belongs between declarations and nowhere else. Between declarations it groups members, types, or namespaces, which is what regions are for; inside an element it hides statements or splits a list, and groups no member. One boundary, read from the token behind the directive, replaces a list of places, which would keep missing members. The rules that report misplaced regions, align region directives, or remove empty regions need the same line between the two, or one rule would align a directive that another asks to remove.

Example — RH7303, which reports region directives inside an element:

```csharp
using System;
using System.ComponentModel;

interface IA
{
}

interface IB
{
}

class A(int value)
{
    public int Value => value;
}

class C : A,
          IA,
          {|RH7303:#region Interfaces|}
          IB
          {|RH7303:#endregion|}
{
    int[] _values =
    [
        {|RH7303:#region Values|}
        1,
        2
        {|RH7303:#endregion|}
    ];

    C(int a)
        : base(
            {|RH7303:#region Arguments|}
            a
            {|RH7303:#endregion|}
            )
    {
    }

    int P
    {
        {|RH7303:#region Accessors|}
        get { return 1; }
        {|RH7303:#endregion|}
    }

    int F() =>
        {|RH7303:#region Result|}
        1
        {|RH7303:#endregion|}
        ;

    [Obsolete]
    {|RH7303:#region Attributes|}
    [Description(
        {|RH7303:#region Text|}
        "x"
        {|RH7303:#endregion|}
        )]
    {|RH7303:#endregion|}
    void M(int a,
           {|RH7303:#region Optional|}
           int b =
               {|RH7303:#region Default|}
               1
               {|RH7303:#endregion|}
           {|RH7303:#endregion|}
           )
    {
        {|RH7303:#region Work|}
        M(a, b);
        {|RH7303:#endregion|}
    }
}

class D<T>
    {|RH7303:#region Constraints|}
    where T : class
    {|RH7303:#endregion|}
{
}

enum E
{
    A =
        {|RH7303:#region Value|}
        1
        {|RH7303:#endregion|}
}
```

while directives between declarations are not reported:

```csharp
#region Usings
using System;
#endregion

#region Types
namespace N
{
    #region Classes
    class C
    {
        #region Fields
        int _a;
        #endregion

        #region Methods
        [Obsolete]
        void M()
        {
        }
        #endregion
    }
    #endregion

    enum E
    {
        #region Values
        A
        #endregion
        ,
        B
    }

    static class X
    {
        extension(int value)
        {
            #region Methods
            public int Twice() => value * 2;
            #endregion
        }
    }
}
#endregion
```

### SHARED-TYPEREGION-006 — The top-level regions of a type declaration

The top-level regions of a class, struct, interface, record, record struct, or union declaration MUST be the `#region`–`#endregion` pairs, paired as FMT-REGION-003 states, whose two directives both lie between declarations (SHARED-TYPEREGION-005), inside the declaration's braces and outside its nested type, enum, and extension block declarations, and that are not nested in another such pair. A `#region` in such a place that no `#endregion` closes MUST count as enclosing everything behind it, so no pair behind it is a top-level region; it is no region of the declaration itself. A pair of which one directive or both lie anywhere else — inside an element (SHARED-TYPEREGION-005, SHARED-TYPEREGION-007, SHARED-TYPEREGION-008), outside the declaration's braces, or inside the braces of a nested declaration — MUST NOT count as a region of the declaration, and neither of its directives may open or close another region, except for the rules and the pair the next paragraph names. A member MUST count as lying in a top-level region when it lies wholly between the region's `#region` and `#endregion`, also when it lies in a region nested in it. Each declaration of a `partial` type has its own top-level regions.

One pair with a directive outside the declaration's braces counts for some rules: the pair whose `#region` lies in the declaration's header, behind the start of its first token and in front of its `{`, and whose `#endregion` lies between declarations, inside the declaration's braces and outside its nested declarations.

- **RH7308, RH7311, and RH7401–RH7412** MUST count such a pair as a region of the declaration: a top-level region when no other region of the declaration encloses it. A region it encloses is nested in it, so it is no top-level region.
- **RH7305, RH7305A, RH7309, RH7102, RH7103, RH7109, and RH7110** MUST NOT count it. A region it encloses is judged as if the pair were not there, and a member that lies in no other region lies outside every region.

The two lists are complete. A pair whose `#region` lies in the header and whose `#endregion` stands directly behind the declaration MUST NOT count for any rule. RH7303 reports the `#region` of the first pair and both directives of the second (SHARED-TYPEREGION-005, SHARED-TYPEREGION-007).

A region MUST belong to the innermost class, struct, interface, record, record struct, union, enum, or extension block declaration whose braces enclose it. For RH7302, RH7306, RH7307, RH7308, RH7311, and RH7401–RH7412, the whole declaration counts instead of its braces: a region directive MUST belong to the innermost of these declarations that has its first token, which may open an attribute list, in front of the directive and its last token behind it. A region that opens in front of the first token of a declaration does not belong to it. A rule MUST NOT compare a region with a region of another declaration, and a code fix MUST NOT move a region or a member from one declaration into another. A rule MUST NOT compare the descriptions of two regions that lie in different branches — `#if`, `#elif`, or `#else` — of one conditional directive. A rule that judges a member by the description of the region it lies in MUST judge it by the innermost region that encloses it; a rule that uses a region only as the scope within which it compares members is not covered by this sentence.

Why: The regions directly in a type's body form the type's outline, and a nested region is a sub-heading of the region around it, so a member belongs to the outline entry of its outer region. A region around the type belongs to the enclosing scope, a region of a nested type, enum, or extension block to that declaration's outline, a region inside a member groups no member, and a region that starts in the type's header is misplaced; none of them is an entry of this type's outline. A pair is left out as a whole, because an `#endregion` belongs to the `#region` the compiler pairs it with: counting the directive that is left would let it close a region it does not belong to. A `#region` without an `#endregion` does not compile, but it is on screen while a user types a region; everything behind it lies in it until the `#endregion` is written. A region that opens in the header of a declaration stands behind the start of that declaration, and the rules that ask for a region name and the rules that judge that name have to read it as a region of the same type, or one rule would ask for a region that another one reports. The rules that check the outline itself — whether every member lies in a region, in which order the regions stand, and which members stand together in one — read only the regions that stand where regions belong. A region that starts in the header and ends behind the declaration encloses the whole body and heads no group of members, so no rule reads it. The maintainer decided both lists and that a region that ends behind the type counts for no rule. The heading closest to a member is the one that describes it, so a sub-heading, not the heading above it, says what the member should be. No build compiles two branches of one conditional directive, so their regions never appear in one outline, and the same description in both names the same part of the type in two configurations.

Example — RH7311, which compares the descriptions of top-level regions:

```csharp
class C
{
    #region Methods

    #region Methods

    void M()
    {
    }

    #endregion

    #endregion

    class D
    {
        #region Methods

        void N()
        {
        }

        #endregion
    }

    {|RH7311:#region Methods|}

    void O()
    {
    }

    #endregion
}
```

The nested `Methods` region and the region of `D` are not top-level regions of `C`, so only the second top-level `Methods` region of `C` is reported.

Example — RH7311, the region of the nested enum `E` belongs to `E` and is not compared with the regions of `C`:

```csharp
class C
{
    #region Values

    int _a;

    #endregion

    enum E
    {
        #region Values
        A,
        #endregion
    }
}
```

is not reported.

Example — RH7402 accepts the region `Event` of `A`, which opens between the first token of the declaration and its `{`, and not the one in front of `B`:

```csharp
abstract class Event
{
    public abstract string Name { get; }
}

[System.Serializable]
#region Event
class A : Event
{
    public override string Name => "";

    #endregion
}

#region Event
[System.Serializable]
class B : Event
{
    public override string {|RH7402:Name|} => "";

    #endregion
}
```

Example — RH7402 and RH7406 count the region `Event` of `A`, which starts in the header and ends in the body, so RH7402 does not report `Name`, and RH7406 reports `Path`, which overrides nothing. They do not count the one of `B`, which ends directly behind the type, so RH7402 reports `Name`, and RH7406 does not report `Path`. RH7303 reports the `#region` of `A` and both directives of `B`:

```csharp
abstract class Event
{
    public abstract string Name { get; }
}

class A : Event
{|RH7303:#region Event|}
{
    public override string Name => "";

    public string {|RH7406:Path|} => "";

    #endregion
}

class B : Event
{|RH7303:#region Event|}
{
    public override string {|RH7402:Name|} => "";

    public string Path => "";
}
{|RH7303:#endregion|}
```

Example — RH7308 judges `M` by the region `Fields` that starts in the header of `C`, and not by the one that ends behind `D`:

```csharp
class C
#region Fields
{
    void {|RH7308:M|}()
    {
    }

    #endregion
}

class D
#region Fields
{
    void M()
    {
    }
}
#endregion
```

Example — RH7308 judges `Value` by the `Properties` region nested in `Fields`:

```csharp
class C
{
    #region Fields

    private int _value;

    #region Properties

    public int Value => _value;

    #endregion

    #endregion
}
```

is not reported.

Example — RH7311 does not compare the regions of the `#if` and `#else` branches:

```csharp
class C
{
#if DEBUG
    #region Fields

    int _a;

    #endregion
#else
    #region Fields

    int _b;

    #endregion
#endif
}
```

is not reported.

Example — RH7110 uses the top-level region `Members` only as the scope of its comparison, so it compares `B` in the nested region `Inner` with `_a`:

```csharp
class C
{
    #region Members

    private int _a;

    #region Inner

    public int {|RH7110:B|};

    #endregion

    #endregion
}
```

Example — RH7311, the region of the extension block belongs to the block, so the top-level regions of `E` are the two `Methods` regions outside it:

```csharp
public static class E
{
    #region Methods

    public static int Zero() => 0;

    #endregion

    extension(int value)
    {
        #region Methods

        public int Twice() => value * 2;

        #endregion
    }

    {|RH7311:#region Methods|}

    public static int One() => 1;

    #endregion
}
```

Only the second top-level `Methods` region of `E` is reported; the block's region is compared with neither.

Example — RH7305, `E` has no top-level region, because the only region lies inside the extension block:

```csharp
public static class {|RH7305:E|}
{
    extension(int value)
    {
        #region Members

        public int Twice() => value * 2;

        #endregion
    }
}
```

The block is a member of `E` (SHARED-TYPEREGION-002) that lies outside every top-level region of `E`, so `E` is reported. A region of `E` around the whole block counts:

```csharp
public static class E
{
    #region Extensions

    extension(int value)
    {
        #region Members

        public int Twice() => value * 2;

        #endregion
    }

    #endregion
}
```

is not reported.

Example — RH7311, the regions inside the two initializers are not regions of `C`, so their descriptions are not compared:

```csharp
class C
{
    int[] _a =
    [
        #region Values
        1,
        2
        #endregion
    ];

    int[] _b =
    [
        #region Values
        3,
        4
        #endregion
    ];
}
```

is not reported.

Example — RH7305, a region that starts inside `M` and ends behind `N` is left out as a pair, so the last `#endregion` closes `Methods`, which holds every member:

```csharp
class C
{
    #region Methods

    void M()
    {
        #region Work
    }

    void N()
    {
    }

    #endregion

    void O()
    {
    }

    #endregion
}
```

is not reported, and neither is a type whose nested type holds only the `#region` of a pair, `Inner`, that ends outside it:

```csharp
class C
{
    #region Types

    class D
    {
        #region Inner

        int _x;
    }

    #endregion

    int _a;

    #endregion
}
```

Example — RH7305, a `#region` that nothing closes encloses the region behind it, so `Fields` is no top-level region of `C`. The code does not compile (CS1038):

```csharp
class {|RH7305:C|}
{
    #region Outer

    #region Fields

    int _a;

    #endregion
}
```

Example — RH7305 does not count a region that starts in the header of `C`, so `_a` lies in no region:

```csharp
class {|RH7305:C|}
#region Body
{
    int _a;

    #endregion
}
```

Example — RH7309 does not count the region `IDisposable` that starts in the header of `C`, so `Methods` follows no region of an interface:

```csharp
class C : System.IDisposable
#region IDisposable
{
    public void Dispose()
    {
    }

    #endregion

    #region Methods

    public void M()
    {
    }

    #endregion
}
```

is not reported.

Example — RH7110 does not count the region `Members` that starts in the header of `C`, so `_a` and `B` both lie outside every region and are compared. RH7102, RH7103, and RH7109 compare in the same way:

```csharp
class C
#region Members
{
    private int _a;

    #endregion

    public int {|RH7110:B|};
}
```

With the `#region` directly behind the `{`, `_a` lies in a region and `B` in none, so `B` is not reported.

Example — RH7311 counts a region that starts in the header and ends in the body. In `C`, it is compared with the region behind it. In `D`, it encloses the first `Methods` region, which is then no top-level region, so the second one repeats none:

```csharp
class C
#region Methods
{
    void M()
    {
    }

    #endregion

    {|RH7311:#region Methods|}

    void N()
    {
    }

    #endregion
}

class D
#region Body
{
    #region Methods

    void M()
    {
    }

    #endregion

    #endregion

    #region Methods

    void N()
    {
    }

    #endregion
}
```

Example — RH7311, a region that starts in the header of `C` and ends behind `C` does not enclose the regions of `C` in this sense, so both `Methods` regions are top-level regions:

```csharp
class C
#region Body
{
    #region Methods

    void M()
    {
    }

    #endregion

    {|RH7311:#region Methods|}

    void N()
    {
    }

    #endregion
}
#endregion
```

### SHARED-TYPEREGION-007 — A region that ends directly behind the element it starts in

When the `#region` of a pair (FMT-REGION-003) lies inside an element (SHARED-TYPEREGION-005) and its `#endregion` does not, a rule MUST treat the `#endregion` as inside an element too when it stands directly behind the innermost element that holds the `#region`'s token behind its first token. Directly behind an element is in front of the token that follows the element's last token and, for a member of an enum with a comma behind it, also in front of the token that follows that comma; the end of the file counts as a token. The tokens are those the build compiles, as in SHARED-TYPEREGION-005, so a member in a branch that `#if` excludes does not stand between the element and the `#endregion`. In every other case that SHARED-TYPEREGION-008 does not decide, the two directives of a pair MUST be judged each on its own, so an `#endregion` between declarations stays there:

- when another member, or the closing brace of the type around the element, stands between the element and the `#endregion`;
- when the region starts in the header of a type and ends between the type's members; and
- when the `#region` stands above an element and the `#endregion` inside it.

Why: The maintainer decided that such a region is misplaced as a whole: it encloses nothing but the rest of the element it starts in, so it groups no declaration, and both directives go together. This is the usual way to write a region in an expression body or an initializer, because the `#endregion` can stand inside the member only when the `;` gets a line of its own. A region that reaches further, or that starts above the element, encloses a declaration, and which of its directives is wrong is the author's to say.

Example — RH7303, both directives of a region that ends directly behind its element are reported:

```csharp
class C
{
    int F() =>
        {|RH7303:#region Value|}
        1;
        {|RH7303:#endregion|}

    int _a =
        {|RH7303:#region Start|}
        1;
        {|RH7303:#endregion|}

    void M()
    {
        {|RH7303:#region Work|}
        M();
    }
    {|RH7303:#endregion|}
}

enum E
{
    A =
        {|RH7303:#region First|}
        1,
        {|RH7303:#endregion|}
    B
        {|RH7303:#region Second|}
        = 2
        {|RH7303:#endregion|}
    ,
    D
}

class D
{|RH7303:#region Body|}
{
    int _a;
}
{|RH7303:#endregion|}
```

and so are both of a region with only excluded code between the element and the `#endregion`, where `DEBUG` is not defined; where it is defined, `N` stands between the two, and only the `#region` is reported:

```csharp
class C
{
    void M()
    {
        {|RH7303:#region Work|}
    }

#if DEBUG
    void N()
    {
    }
#endif
    {|RH7303:#endregion|}
}
```

Example — RH7303, a region that reaches further, or that starts above the element:

```csharp
class C
{
    int F() =>
        {|RH7303:#region Rest|}
        1;

    int G() => 2;

    #endregion

    #region Above

    void M()
    {
        {|RH7303:#endregion|}
    }

    class D
    {
        void N()
        {
            {|RH7303:#region Work|}
        }
    }

    #endregion

    int _a;
}

class E
{|RH7303:#region Header|}
{
    #endregion

    int _a;
}
```

reports only the directive inside the element.

### SHARED-TYPEREGION-008 — Regions in a file with top-level statements

In a file with top-level statements, a rule MUST treat both directives of a pair (FMT-REGION-003) as inside an element when the pair's `#region` stands in front of the last token of the last top-level statement and its `#endregion` behind the first token of the first one: when the region holds a top-level statement or a part of one, or stands between two of them or inside one, whatever else it holds. It MUST treat a directive without a partner as inside an element when the token it stands in front of belongs to a top-level statement, the statement's first token included. SHARED-TYPEREGION-005 and SHARED-TYPEREGION-007 MUST decide every other region directive of the file as in a file without top-level statements, so a region that lies wholly in front of the first or wholly behind the last top-level statement, such as one around usings, around types, or between the members of a type, is between declarations.

Why: The maintainer decided this boundary. The top-level statements of a file together are the body of the program's entry point, so a region that holds one of them or splits them hides statements, as a region in a method body does. A region around usings, around types, or between the members of a type groups declarations exactly as in any other file, and RH7305 asks for the regions in such a type. A directive without a partner — the code does not compile until the partner is written — holds no known part of the file, so the token below it decides.

Example — RH7303:

```csharp
#region License
// Text
#endregion

#region Usings
using System;
#endregion

{|RH7303:#region Setup|}
Console.WriteLine(1);
{|RH7303:#endregion|}

{|RH7303:#region Note|}
// Text
{|RH7303:#endregion|}

Console.WriteLine(2);

Func<int> f = () =>
    {|RH7303:#region Value|}
    1;
    {|RH7303:#endregion|}

#region Types
class D
{
    #region Fields
    int _a;
    #endregion

    int M() =>
        {|RH7303:#region Result|}
        1;
        {|RH7303:#endregion|}
}
#endregion
```

The regions `License`, `Usings`, `Types`, and `Fields` are not reported. `License` and `Usings` stand in front of the first statement, `Types` and `Fields` behind the last; `Result` lies inside the member `M` (SHARED-TYPEREGION-005, SHARED-TYPEREGION-007).

Example — RH7303, a region around usings and a statement, and one around a statement and a type:

```csharp
{|RH7303:#region Start|}
using System;

Console.WriteLine(1);
{|RH7303:#endregion|}

{|RH7303:#region End|}
Console.WriteLine(2);

class D
{
}
{|RH7303:#endregion|}
```
