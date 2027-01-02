# Shared — Grouping members by region

| | |
|---|---|
| ID prefix | SHARED-REGGROUP |
| Status | Active |
| Code owners | `MembersShouldBeGroupedByRegionsAnalyzerBase`, `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase`, `OverrideMemberUtilities`, `InterfaceImplementationUtilities`, `PrescribedRegionNameUtilities` |
| Uses | FMT-REGION-003, RH7311-001, SHARED-DIAG-001, SHARED-DIAG-006, SHARED-DIAG-008, SHARED-DIAG-009, SHARED-REGDESC-001, SHARED-TYPEREGION-006 |

This spec covers what the rules that group members by the type they come from share: which type declarations they check, how a region's name is matched against a type, which type an override comes from (RH7401–RH7408), which interface an implementation comes from (RH7409–RH7412), when a region is an override region (RH7405–RH7408), where the diagnostic is, and which region names are prescribed by these rules, so that the rules that read a region's name (RH7302, RH7306, RH7307, RH7308, RH7311) can leave them out. Which members a rule checks, and whether it asks for a region or forbids one, is each rule's own spec. Which top-level regions a type declaration has, when a member lies in one, and which region judges a member that lies in a region nested in one, is SHARED-TYPEREGION-006.

## Non-goals

- Whether a type has regions at all — RH7305, RH7305A — and which member kinds a region named after a member kind may hold — RH7308.
- The order of the regions — RH7309 — and whether two regions share a name — RH7311.
- A code fix. Where a member should move, and whether the region it needs exists, is the user's decision, so none of these rules offers one.

## Requirements

### SHARED-REGGROUP-001 — Class, struct, record, and union declarations are checked

A rule MUST check every class, struct, record, record struct, and union declaration, nested ones included, and each declaration of a `partial` type on its own, against that declaration's own top-level regions and the regions nested in them (SHARED-TYPEREGION-006). A rule MUST judge a member that lies in one of them by the innermost region that encloses it, as SHARED-TYPEREGION-006 states: the top-level region, or the innermost region nested in it that encloses the member. It MUST NOT check an interface declaration.

Why: Overrides and interface implementations are members of the types that inherit them, and a nested type has an outline of its own, so a region around the nested type groups the nested type, not its members. Each declaration of a partial type is what the user reads in one file. A union overrides the members of `object` and implements interfaces as a struct does, so its overrides and implementations are grouped the same way. An interface declares a contract; the outline of its body is not grouped by where its members come from.

Example — RH7401, where the nested type `N` has no region of its own and the second declaration of `D` has none either:

```csharp
class B
{
    public virtual void M()
    {
    }

    public virtual void N()
    {
    }
}

class O
{
    #region B

    class N : B
    {
        public override void {|RH7401:M|}()
        {
        }
    }

    #endregion
}

partial class D : B
{
    #region B

    public override void M()
    {
    }

    #endregion
}

partial class D
{
    public override void {|RH7401:N|}()
    {
    }
}
```

A union is checked like a struct; `ToString` overrides a member of `object`, so it belongs in a region named `Object`:

```csharp
union U(int, string)
{
    #region Methods

    public override string {|RH7401:ToString|}()
    {
        return "";
    }

    #endregion
}
```

and an interface declaration is not checked, so RH7409 does not report the explicit implementation in `IB`:

```csharp
interface IA
{
    void M();
}

interface IB : IA
{
    void IA.M()
    {
    }
}
```

is not reported.

Example — RH7401 judges a member in a nested region by the innermost region, so `M`, which lies in `Methods` inside `B`, is reported, and `N`, which lies in `B` inside `Overrides`, is not:

```csharp
class B
{
    public virtual void M()
    {
    }

    public virtual void N()
    {
    }
}

class D : B
{
    #region B

    #region Methods

    public override void {|RH7401:M|}()
    {
    }

    #endregion

    #endregion

    #region Overrides

    #region B

    public override void N()
    {
    }

    #endregion

    #endregion
}
```

### SHARED-REGGROUP-002 — A region name matches the type's simple name

A region MUST match the type exactly when the region's name — its description (SHARED-REGDESC-001) — equals the type's simple name, compared ordinally: the name's value without a verbatim `@`, without its namespace or containing type, and without a type parameter or type argument list. A name with different casing or with any further text MUST NOT match.

Why: One spelling per type keeps the regions of every type in a code base alike, and the simple name is the same for every construction of a generic type, so the members of `B<int>` and `B<string>` group under the same name. The `@` is spelling, not part of the name. Comparing exactly keeps the region's name the type's name instead of a text that only resembles it.

Example — RH7401, with the base type `B<T>`:

```csharp
class B<T>
{
    public virtual void M()
    {
    }

    public virtual void N()
    {
    }

    public virtual void O()
    {
    }

    public virtual void P()
    {
    }
}

class C : B<int>
{
    #region   B

    public override void M()
    {
    }

    #endregion

    #region B<T>

    public override void {|RH7401:N|}()
    {
    }

    #endregion

    #region b

    public override void {|RH7401:O|}()
    {
    }

    #endregion

    #region B // base

    public override void {|RH7401:P|}()
    {
    }

    #endregion
}
```

The description of the first region is `B`, whatever whitespace surrounds it; `B<T>`, `b`, and `B // base` do not match. A type declared with a verbatim identifier matches its value — RH7401:

```csharp
class @Base
{
    public virtual void M()
    {
    }

    public virtual void N()
    {
    }
}

class C : @Base
{
    #region Base

    public override void M()
    {
    }

    #endregion

    #region @Base

    public override void {|RH7401:N|}()
    {
    }

    #endregion
}
```

A type whose name starts with a lower-case letter is matched the same way, so a region that capitalizes the name does not match — RH7401:

```csharp
class myBase
{
    public virtual void M()
    {
    }

    public virtual void N()
    {
    }
}

class C : myBase
{
    #region myBase

    public override void M()
    {
    }

    #endregion

    #region MyBase

    public override void {|RH7401:N|}()
    {
    }

    #endregion
}
```

The same holds for an interface — RH7409:

```csharp
using System;

class C : IComparable<C>
{
    #region IComparable<C>

    int IComparable<C>.{|RH7409:CompareTo|}(C other) => 0;

    #endregion
}
```

### SHARED-REGGROUP-003 — An override comes from the type that introduced the member

The type an override comes from MUST be the type that declares the member its override chain starts from — the `virtual` or `abstract` member that the first override in the chain overrides — and not the direct base type that overrode it last. This holds for methods, properties, indexers, and events, and for `override`, `sealed override`, and `abstract override` alike. An override of a member that `object` declares MUST come from `Object`, also in a struct, whose `ToString`, `Equals`, and `GetHashCode` override members that `ValueType` overrides in turn.

Why: The type that introduced a member defines its contract. Grouping by that type keeps every override of one member under one name across a hierarchy, however many levels override it again.

Example — RH7401:

```csharp
class B
{
    public virtual void M()
    {
    }
}

class D : B
{
    #region B

    public override void M()
    {
    }

    #endregion

    public virtual void N()
    {
    }
}

class E : D
{
    #region D

    public override void {|RH7401:M|}()
    {
    }

    public override void N()
    {
    }

    #endregion
}

struct S
{
    #region ValueType

    public override string {|RH7401:ToString|}() => "";

    #endregion
}

class C
{
    #region Object

    public override string ToString() => "";

    #endregion
}
```

`E.M` comes from `B`, because `D.M` only overrides it again; `E.N` comes from `D`, which introduced `N`; `S.ToString` and `C.ToString` come from `Object`.

### SHARED-REGGROUP-004 — An implementation comes from the interface that declares the member

The interface an explicit interface implementation comes from MUST be the interface its name is qualified with. The interface an implicit implementation comes from MUST be the interface that declares the member it implements, also when the type lists only an interface derived from it. An implicit implementation that implements members of several interfaces MUST come from each of them, so a region whose name matches any one of them is a region of the member's interface (SHARED-DIAG-009), whatever the order of the interfaces in the base list. A member that is an override MUST NOT come from an interface, even when it implements an interface member; it comes from its base type (SHARED-REGGROUP-003).

Why: The interface that declares a member is the contract the member fulfils, and it is the name the member is implemented under, whichever derived interface the type lists. A member that fulfils the contracts of two interfaces is in its place under either name; the order of the base list is incidental. An override that also implements an interface member is grouped once, under the type it overrides, so that one member is never asked to lie in two regions.

Example — RH7409:

```csharp
interface IA
{
    void M();
}

interface IB : IA
{
    void N();
}

interface IC
{
    void O();
}

class C : IB, IC
{
    #region IB

    public void {|RH7409:M|}()
    {
    }

    public void N()
    {
    }

    #endregion

    #region IC

    void IC.O()
    {
    }

    #endregion
}
```

`M` implements a member that `IA` declares, so it comes from `IA`, although `C` lists `IB`. An override that implements an interface member comes from its base type:

```csharp
interface IA
{
    void M();
}

abstract class B
{
    public abstract void M();
}

class D : B, IA
{
    #region B

    public override void M()
    {
    }

    #endregion
}
```

is not reported by RH7409. A member that implements a member of each of two interfaces comes from both; the example of SHARED-DIAG-009 shows it.

### SHARED-REGGROUP-005 — The diagnostic is on the member's name

A rule MUST report one diagnostic per reported member declaration, located on its identifier: for an explicit interface implementation the identifier after the interface name, and for an indexer the `this` keyword. A field-like event declaration declares one event per declarator: a rule MUST judge each declarator on its own and MUST report one diagnostic per reported declarator, located on that declarator's identifier (SHARED-DIAG-006).

Why: The name is what a reader scans for, and one diagnostic per member lets the user move members one at a time. Each declarator of a field-like event is an event of its own, which can override or implement another member than its neighbours, so its position among the declarators decides nothing.

Example — RH7410, RH7411, and RH7412:

```csharp
using System;

interface I
{
    int P { get; }

    int this[int i] { get; }

    event EventHandler E;
}

class C : I
{
    int I.{|RH7410:P|} => 0;

    public int {|RH7412:this|}[int i] => 0;

    public event EventHandler {|RH7411:E|};
}
```

Example — RH7411, where each declarator of one field-like event declaration is judged and reported on its own:

```csharp
using System;

interface IA
{
    event EventHandler A;
}

interface IB
{
    event EventHandler X;

    event EventHandler Y;

    event EventHandler Z;
}

class C : IA, IB
{
    #region IA

    public event EventHandler A, {|RH7411:X|};

    #endregion

    public event EventHandler {|RH7411:Y|}, {|RH7411:Z|};
}
```

`A` lies in the region of its interface and `X` does not, although both share one declaration; `Y` and `Z` lie in no region, so each has a diagnostic of its own.

### SHARED-REGGROUP-006 — An override region

A region of a type declaration — a top-level region or a region nested in one (SHARED-TYPEREGION-006) — MUST count as an override region when its name matches (SHARED-REGGROUP-002) the type that an override comes from (SHARED-REGGROUP-003), for an override of any member kind — a method, a property, an indexer, or an event, each declarator of a field-like event on its own — that any declaration of the type declares, wherever that override lies — in the region, in another region, in none, or in another declaration of a `partial` type. A region whose name matches no type that such an override comes from MUST NOT count as an override region. Which member kind a rule reports, and that the override making a region an override region is of another kind or in another part, MUST NOT change the verdict (SHARED-DIAG-009).

Why: A region named after a base type of the type's overrides is where those overrides belong, whether or not they have been moved there yet; a member that overrides nothing does not belong in it. A region that only happens to carry a base type's name, in a type that overrides nothing of it, is an ordinary region. Whether the override that makes it an override region is a method or a property, and which part of a `partial` type declares it, is incidental: the region groups the same base type's members either way.

Example — RH7405, where the override lies outside the region named after its base type:

```csharp
class B
{
    public virtual void M()
    {
    }
}

class C : B
{
    public override void M()
    {
    }

    #region B

    public void {|RH7405:N|}()
    {
    }

    #endregion
}
```

while a region named after a base type that the type overrides nothing of is not an override region:

```csharp
class B
{
}

class C : B
{
    #region B

    public void N()
    {
    }

    #endregion
}
```

is not reported.

Example — RH7405, where the override that makes `B` an override region is a property:

```csharp
class B
{
    public virtual int P => 0;
}

class C : B
{
    #region B

    public override int P => 1;

    public void {|RH7405:N|}()
    {
    }

    #endregion
}
```

Example — RH7405, where the override lies in another declaration of the `partial` type:

```csharp
class B
{
    public virtual void M()
    {
    }
}

partial class C : B
{
    public override void M()
    {
    }
}

partial class C
{
    #region B

    public void {|RH7405:N|}()
    {
    }

    #endregion
}
```

### SHARED-REGGROUP-007 — A region name the grouping rules prescribe

A region name MUST count as prescribed for a type when it matches (SHARED-REGGROUP-002) a type or an interface in whose region RH7401–RH7404 or RH7409–RH7412 require a member of that type to lie: the type an override comes from (SHARED-REGGROUP-003), or an interface an implementation comes from (SHARED-REGGROUP-004). The members that prescribe a name are therefore the ones these rules check — the method, property, indexer, and event declarations, each declarator of a field-like event on its own, in every declaration of the type. A member that none of these rules checks MUST NOT prescribe a name, although it overrides or implements another one: the property the compiler derives from a positional record parameter, a member the compiler synthesizes, such as the `Equals` of a derived record, or an operator. A name that equals the name of a base type or an interface that no such member comes from, or that holds a prescribed name together with other text, MUST NOT count as prescribed; SHARED-REGGROUP-008 alone adds to this, for a region in or around a branch the build excludes.

The description (SHARED-REGDESC-001) of a `#region` or `#endregion` directive is a prescribed region name when it is prescribed for the directive's type: the innermost class, struct, interface, record, record struct, union, enum, or extension block declaration that the analyzed build compiles and that the directive belongs to (SHARED-TYPEREGION-006). A directive between the first token of a declaration and its `{` therefore belongs to that type, and one in front of the whole declaration does not. An interface, an enum, and an extension block have no members that prescribe a name, because the grouping rules do not check them, and a directive that belongs to no such declaration has no type whose members could prescribe one.

Whether a name is prescribed MUST NOT depend on where the member that prescribes it lies, on what the region holds, on whether the directive lies between members, inside an element body, or inside a branch that `#if` excludes, or on the severity of the grouping rules. A member in a generated part of a `partial` type prescribes a name like any other, although no rule reports it there (SHARED-DIAG-001). The members are those the analyzed build compiles (SHARED-DIAG-008): a member that an excluded branch holds prescribes no name.

The rules that leave out a prescribed region name are RH7302, RH7306, RH7307, RH7308, and RH7311, each as far as its own spec states. This list is complete.

Why: RH7401–RH7404 and RH7409–RH7412 leave the user no choice of name: a member they check has to lie in a region that carries exactly the name of the type it comes from. A rule that reports because of that name asks for a region the grouping rules then report, so no layout would satisfy both. A member they do not check can lie in any region, so it takes no choice away. The name is judged, not the region's content, because a region under a prescribed name that is still empty, or that lies in another part of a `partial` type, is where the grouping rules send the member (SHARED-REGGROUP-006, SHARED-DIAG-009). A name that no member asks for is the author's choice and is judged like every other.

Example — RH7302, where `M` prescribes the name `myBase` in both declarations of `C`, whatever the region holds, while `D` overrides nothing:

```csharp
class myBase
{
    public virtual void M()
    {
    }
}

partial class C : myBase
{
    public override void M()
    {
        #region myBase
        System.Console.WriteLine();
        #endregion
    }

    {|RH7302:#region myBase members|}

    int _a;

    #endregion

    enum E
    {
        {|RH7302:#region myBase|}
        A
        #endregion
    }
}

partial class C
{
    #region myBase

    int _b;

    #endregion

#if false
    #region myBase

    int _c;

    #endregion
#endif
}

class D : myBase
{
    {|RH7302:#region myBase|}

    int _a;

    #endregion
}
```

Example — RH7302, where the region in the header of `C` belongs to `C`, the region in front of `C` belongs to no type, and the region in the header of `N` belongs to `N`, which overrides nothing:

```csharp
class myBase
{
    public virtual void M()
    {
    }
}

{|RH7302:#region myBase|}

class C
    #region myBase
    : myBase
    #endregion
{
    public override void M()
    {
    }

    class N
        {|RH7302:#region myBase|}
    {
        int _a;

        #endregion
    }
}

#endregion
```

Example — RH7302, where the override lies in a generated part of the type. With this file of the project:

```csharp
// <auto-generated/>
class myBase
{
    public virtual void M()
    {
    }
}

partial class C : myBase
{
    public override void M()
    {
    }
}
```

the region in the part the user wrote is not reported:

```csharp
partial class C
{
    #region myBase

    int _a;

    #endregion
}
```

Example — RH7302, where the interface and the base record are the source of members that no grouping rule checks: the property of the positional parameter `P`, the members the compiler synthesizes for `D`, and the operator:

```csharp
interface iFoo
{
    int P { get; }
}

record R(int P) : iFoo
{
    {|RH7302:#region iFoo|}

    public int A { get; set; }

    #endregion
}

record myBase
{
    public int Q { get; set; }
}

record D : myBase
{
    {|RH7302:#region myBase|}

    public int A { get; set; }

    #endregion
}

interface iAdd<T>
    where T : iAdd<T>
{
    static abstract T operator +(T a, T b);
}

class C : iAdd<C>
{
    {|RH7302:#region iAdd|}

    public static C operator +(C a, C b)
    {
        return a;
    }

    #endregion
}
```

### SHARED-REGGROUP-008 — A region name in or around a branch the build excludes

For RH7302, RH7306, RH7307, and RH7311, the description of a directive MUST also count as a prescribed region name when it matches (SHARED-REGGROUP-002) any base type or any interface of the directive's type (SHARED-REGGROUP-007), direct or inherited, and one of these conditions holds:

- The directive lies in a branch — `#if`, `#elif`, or `#else` — that the analyzed build excludes. RH7311 does not compare such a region at all (RH7311-001), so this condition changes nothing for it.
- The analyzed build compiles the directive, and a branch that the build excludes lies between the `#region` and the `#endregion` of its pair (FMT-REGION-003).

This MUST NOT depend on what the region or the excluded branch holds, also when the branch is empty, on where in the region the branch lies, or on the kind of the type, so the base interface of an interface counts as well. For a region that the analyzed build compiles and that has no excluded branch between its two directives, the name of a base type or an interface alone MUST NOT count, also when an excluded branch elsewhere in the type holds the member that asks for the name. For RH7308, the name of a base type or an interface alone MUST NOT count in any region. This list of rules is complete.

The base types and interfaces are those the directive's type has in the analyzed build. A base list that the build excludes MUST NOT add to them, whether `#if` excludes only the base list or the whole type declaration. A directive in a type declaration that is excluded as a whole belongs to the compiled type around it (SHARED-REGGROUP-007), so the base types and interfaces of that type decide, and none do when no type is around it.

Why: The member that asks for the name usually lies in the same excluded branch, or in the excluded branch that the region encloses, and the analyzed build does not know its members. Reporting the name would ask for another one that RH7401–RH7404 or RH7409–RH7412 then report in the build that compiles the branch, so a project built both ways would have no name without a diagnostic. The base types and interfaces the type has in the analyzed build are known, so a name that matches one is recognized without working out another build. Whether a member in the branch really asks for the name stays open there, so the region is left out also when it holds only a field. In a region without an excluded branch, the members are known and decide. RH7308 reports a member, not the name, and a member that the build compiles can move to another region without a rule asking for it back. A base list in an excluded branch is disabled text, and reading it would take a parser for that text, so a region named after a type that only such a base list names stays reported; in a project built both ways, that region has no name without a diagnostic, which is the accepted cost.

Example — RH7302 in a build that does not define `FEATURE`. The region that holds only a field is left out as well, and so are the name of an inherited base type and the name of the base interface of `J`; `fields` names no base type or interface:

```csharp
class myBase
{
    public virtual void M()
    {
    }
}

class B : myBase
{
}

interface iFoo
{
}

class C : B, iFoo
{
#if FEATURE
    #region myBase

    public override void M()
    {
    }

    #endregion

    #region iFoo

    int _a;

    #endregion

    {|RH7302:#region fields|}

    int _b;

    #endregion
#endif
}

interface J : iFoo
{
#if FEATURE
    #region iFoo

    void N();

    #endregion
#endif
}
```

Example — RH7302 in a build that does not define `FEATURE`, where the build compiles the regions. `myBase` and `iFoo` in `C` enclose an excluded branch, whatever it holds; `fields` encloses one but names no base type or interface; and the excluded override in `D` lies outside the region:

```csharp
class myBase
{
    public virtual void M()
    {
    }
}

interface iFoo
{
}

class C : myBase, iFoo
{
    #region myBase

#if FEATURE
    public override void M()
    {
    }
#endif

    #endregion

    #region iFoo

    int _a;

#if FEATURE
    int _b;
#endif

    #endregion

    {|RH7302:#region fields|}

#if FEATURE
    int _c;
#endif

    #endregion
}

class D : myBase
{
#if FEATURE
    public override void M()
    {
    }
#endif

    {|RH7302:#region myBase|}

    int _a;

    #endregion
}
```

In an excluded branch, a region is reported when the build excludes the whole type declaration, as for `D`, or its base list, as for `E`:

```csharp
class myBase
{
    public virtual void M()
    {
    }
}

#if FEATURE
class D : myBase
{
    {|RH7302:#region myBase|}

    public override void M()
    {
    }

    #endregion
}
#endif

class E
#if FEATURE
    : myBase
#endif
{
#if FEATURE
    {|RH7302:#region myBase|}

    public override void M()
    {
    }

    #endregion
#endif
}
```

The same name in code the build compiles is reported when no member asks for it and the region encloses no excluded branch:

```csharp
interface iFoo
{
}

class C : iFoo
{
#if !FEATURE
    {|RH7302:#region iFoo|}

    int _a;

    #endregion
#endif
}
```
