# RH7303 reports every region inside an element

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-TYPEREGION-007 (new), SHARED-TYPEREGION-008 (new), SHARED-TYPEREGION-005, SHARED-TYPEREGION-006, RH7303-001, RH7303-002, RH7303-004, RH7303-005, RH7304-001, RH7304-005, RH7310-001, RH7310-002, RH7310-004 |

## What

- **SHARED-TYPEREGION-005**: a region directive is inside an element when it stands behind the first token of a member, a type, an extension block, a namespace, a using directive, an extern alias directive, or an attribute list of the file, up to the last token, and not between the members a type, an extension block, an enum, or a namespace holds. Before, only a block, an accessor list, a lambda, a local function, and a statement counted.
- **SHARED-TYPEREGION-007**: a region that starts inside an element and ends directly behind it is inside the element with both directives.
- **SHARED-TYPEREGION-008**: in a file with top-level statements, a region that holds a top-level statement or a part of one, or stands between two of them, is inside an element with both directives. Every other region of the file is judged as in any other file.
- **SHARED-TYPEREGION-006**: the top-level regions of a type are the pairs, as the compiler pairs them, whose two directives both lie between the type's own members. A pair with one directive elsewhere is left out as a whole. Before, the requirement did not decide a type in which a region crosses the start or the end of a member.
- **RH7303** reports every directive inside an element, and its fix removes both lines of a region whose two directives are reported. **RH7304** and **RH7310** report no region with a directive inside an element. The rules that read a type's regions — RH7305, RH7305A, RH7308, RH7309, RH7311, RH7401 to RH7412, and the ordering rules RH7102, RH7103, RH7109, and RH7110 — no longer count such a region.

The formatter does not change. It refuses a file with a region inside a member or a header already (FMT-UNSUP-023).

## Why

RH7303 is titled "Do not place regions within elements", but stayed silent on a region in an expression body, an initializer, a parameter list, an attribute, or a type's header. The rules that read a type's outline counted those regions as regions of the type. RH7311 compared the regions of two initializers, and the RH7309 fix swapped the elements of an initializer, which changes what the program computes.

## Visible output changes

"Before" is the output on `main`, read with `scripts/apply-fix.sh`. A block without a second block is the input, with the change stated below it.

### 1. RH7303 — a region inside a member or a header

```csharp
interface IA
{
}

interface IB
{
}

class C : IA,
          #region Interfaces
          IB
          #endregion
{
    void M(int a,
           #region Optional
           int b
           #endregion
           )
    {
    }
}
```

Before: not reported. After: all four directives are reported, and the fix gives

```csharp
interface IA
{
}

interface IB
{
}

class C : IA,
          IB
{
    void M(int a,
           int b
           )
    {
    }
}
```

The same holds for every other place inside an element: an expression body, a field or property initializer, the value of an enum member, a parameter's default value, constructor-initializer arguments, a gap between two modifiers or two attribute lists, the arguments of an attribute, `[assembly: …]` included, and the type parameters, the primary-constructor parameters, the constraints, and the gap in front of the opening brace of a type, an extension block, or a namespace.

### 2. RH7303 — a region that starts inside a member and ends directly behind it

```csharp
class C
{
    int F() =>
        #region Value
        1;
        #endregion

    void M()
    {
        #region Work
        M();
    }
    #endregion
}
```

Before: only `#region Work` is reported, and no fix is offered. After: all four directives are reported, and the fix gives

```csharp
class C
{
    int F() =>
        1;

    void M()
    {
        M();
    }
}
```

An enum member's region that ends behind the comma, `A =`, `#region X`, `1,`, `#endregion`, is such a region as well.

### 3. RH7303 — a region with only one directive inside a member

```csharp
class C
{
    int F() =>
        #region Rest
        1;

    int G() => 2;

    #endregion

    #region Above

    int H() =>
        #endregion
        3;
}
```

Before: not reported. After: `#region Rest` and the `#endregion` inside `H` are reported, and no fix is offered. In a block body, both are reported today and stay so.

### 4. RH7303 — regions in a file with top-level statements

```csharp
#region Usings
using System;
#endregion

#region License
// Text
#endregion

Console.WriteLine(1);

#region Setup
Console.WriteLine(2);
#endregion

#region Types
class D
{
}
#endregion
```

Before: the `#endregion` of `Usings`, both directives of `License`, and `#region Setup` are reported. After: both directives of `Setup` are reported, and nothing else. The fix removes the two lines of `Setup`.

A region around usings and statements, or around statements and types, is reported with both directives. Before, the first was not reported, and the second only at its `#region`.

### 5. RH7303 — a region around the body of a type or a namespace

```csharp
class C
#region Body
{
    int _a;
}
#endregion
```

Before: not reported. After: both directives are reported, and the fix gives

```csharp
class C
{
    int _a;
}
```

A region that starts in the header and ends between the members is reported only at its `#region`, without a fix.

### 6. RH7303 — a region that holds a part of a top-level statement

```csharp
using System;

Func<int> f = () =>
    #region Value
    1;
    #endregion

class D
{
}
```

Before: only `#region Value` is reported, and no fix is offered. After: both directives are reported, and the fix gives

```csharp
using System;

Func<int> f = () =>
    1;

class D
{
}
```

The same holds for a region that starts above the usings and ends inside the first statement, and for one that starts inside the last statement and ends behind a type.

### 7. RH7303 — a region inside a using directive or an extern alias directive

```csharp
using
    #region Name
    System
    #endregion
    ;

class C
{
}
```

Before: not reported. After: both directives are reported, and the fix gives

```csharp
using
    System
    ;

class C
{
}
```

### 8. RH7304 — regions with a directive inside an element

```csharp
class C
{
  #region Methods

    int F() =>
      #region Value
        1;
      #endregion

  #endregion
}
```

Before: all four directives are reported. After: none is reported. RH7303 reports the two of `Value`.

### 9. RH7304 — a misaligned region in front of the first top-level statement

```csharp
  #region Usings
using System;
  #endregion

Console.WriteLine(1);
```

Before: not reported. After: both directives are reported, and the fix gives

```csharp
#region Usings
using System;
#endregion

Console.WriteLine(1);
```

### 10. RH7310 — an empty region inside an element

```csharp
class C
#region Header
#endregion
{
    void M(
        #region Parameters
        #endregion
        int a)
    {
    }
}
```

Before: RH7310 reports `Header` and `Parameters`, and RH7303 reports nothing. After: RH7303 reports all four directives, and RH7310 nothing.

### 11. RH7310 — an empty region in front of the first top-level statement

```csharp
using System;

#region Setup
#endregion

Console.WriteLine(1);
```

Before: RH7303 reports both directives, and RH7310 nothing. After: RH7310 reports the `#region`, and RH7303 nothing. The RH7310 fix gives

```csharp
using System;

Console.WriteLine(1);
```

### 12. RH7311 and RH7309 — regions inside an initializer

```csharp
using System;

class C : IDisposable
{
    int[] _a =
    [
        #region IDisposable
        1,
        #endregion
        #region First
        2
        #endregion
    ];

    int[] _b =
    [
        #region First
        3
        #endregion
    ];

    public void Dispose()
    {
    }
}
```

Before: RH7309 reports both `First` regions, and RH7311 reports the second one. After: neither rule reports anything, and the RH7309 fix no longer moves the elements of an initializer.

### 13. RH7305 and RH7305A — a region that starts in the header of the type

```csharp
class C
#region Body
{
    int _a;

    #endregion
}
```

Before: RH7305 does not report `C`. After: RH7305 reports `C`, because `Body` is no region of its members. RH7305A follows in the same way for a type with several kinds of member.

### 14. The rules that judge a member by its region — a region that starts inside an earlier member

```csharp
class B
{
    public virtual void N()
    {
    }
}

class C : B
{
    int M() =>
        #region B
        1;

    public override void N()
    {
    }

    #endregion
}
```

Before: RH7401 does not report `N`. After: RH7401 reports `N`, which lies in no region. RH7402 to RH7404 and RH7409 to RH7412 follow in the same way. With `#region Fields` in place of `#region B`, RH7308 reports `N` before, and does not after. RH7405 to RH7408 lose a report on a member in such a region in the same way.

### 15. RH7305 and the ordering rules — an outer region around a region that ends directly behind its member

```csharp
class C
{
    #region Members

    private void M()
    {
        #region Work
    }
    #endregion

    public void O()
    {
    }

    #endregion
}
```

Before: the first `#endregion` closes `Members`, so RH7305 reports `C`, and RH7110 compares `O` with no member. After: the last `#endregion` closes `Members`, so RH7305 does not report `C`, and RH7110 reports `O`, which follows the private `M` in one region. RH7102, RH7103, and RH7109 compare the members of `Members` in the same way.

### 16. The rules that read a type's regions — an outer region around a region that crosses a member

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

Before: RH7305 reports `C`, because the first `#endregion` closes `Methods`. After: RH7305 does not report `C`, because the last `#endregion` closes `Methods`, as the compiler pairs them.

The same holds for a region that starts above a member and ends inside it, and for one that starts between the members of a nested type and ends behind that type. Every other rule that reads a type's regions reads the outer region with the same bounds.

## Decisions

### Every region inside a member or a header is reported

The maintainer decided that RH7303 reports every region directive behind the first and in front of the last token of a member, or in the header of a type, an extension block, or a namespace, and not only the places that hold executable code. The regions between the members of a nested type or an extension block are not reported. One boundary replaces a list of places that keeps missing members.

### A region that ends directly behind its member is reported as a whole

The maintainer decided that both directives of a region that starts inside a member and ends directly behind it are reported and removed together, also for a block body. For a region that ends behind the next member, or that starts above a member and ends inside it, only the directive inside the member is reported, and no fix is offered.

### Regions around usings and types stay in a file with top-level statements

The maintainer decided that such a file's regions are reported when they hold a top-level statement or stand between two of them, with both directives. Regions around usings only, around types only, and between the members of a type are not reported. `reihitsu-format` still refuses such a file for them (FMT-UNSUP-023), and its own message names the region.

### The type rules leave out a pair, not a directive

A region with one directive inside an element and the other between declarations is left out as a pair. The compiler pairs the directives, so the one that is left belongs to no other region. Leaving out each directive on its own would let the `#endregion` that is left close the region around it. In change 16 with an expression body, `int M() =>`, `#region Work`, `1;`, RH7305 does not report `C` today; leaving out each directive on its own would add a report on a type whose members all lie in `Methods`.

## Alternatives considered

- **Add only the places that hold executable code** (expression bodies, initializers, constructor-initializer arguments, parameter defaults, attribute arguments) — rejected: a list of places misses members, and a region in a base list or a parameter list groups no member either.
- **Report only the `#region` of a region that ends directly behind its member** — rejected: it leaves the usual form of a region in an expression body or an initializer without a fix.
- **Report every region in a file with top-level statements** — rejected: it asks to remove the regions around the members of a type, for which RH7305 asks.
- **Report every position the formatter refuses** — rejected: the formatter also refuses a region between a member of an enum and its comma, and every region of a file with top-level statements. Those regions group declarations.
