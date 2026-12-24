# RH7303 reports every region inside an element

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-TYPEREGION-007 (new), SHARED-TYPEREGION-008 (new), SHARED-TYPEREGION-005, SHARED-TYPEREGION-006, RH7303-001, RH7303-002, RH7303-004, RH7303-005, RH7303-006 (new), RH7304-001, RH7304-005, RH7309-005, RH7310-001, RH7310-002, RH7310-004, RH7310-005, SHARED-FIX-007 |

## What

- **SHARED-TYPEREGION-005**: a region directive is inside an element when it stands behind the first token of a member, a type, an extension block, a namespace, a using directive, an extern alias directive, or an attribute list of the file, up to the last token, and not between the members a type, an extension block, an enum, or a namespace holds. Before, only a block, an accessor list, a lambda, a local function, and a statement counted.
- **SHARED-TYPEREGION-007**: a region that starts inside an element and ends directly behind it is inside the element with both directives.
- **SHARED-TYPEREGION-008**: in a file with top-level statements, a region that holds a top-level statement or a part of one, or stands between two of them, is inside an element with both directives. Every other region of the file is judged as in any other file.
- **SHARED-TYPEREGION-006**: the top-level regions of a type are the pairs, as the compiler pairs them, whose two directives both lie between the type's own members. A pair with one directive elsewhere is left out as a whole, with one exception: RH7308, RH7311, and RH7401 to RH7412 keep counting a region that starts in the header of a type and ends between the type's members, as [the change that keeps the casing of region names](region-name-casing.md) decided. Before, the requirement did not decide a type in which a region crosses the start or the end of a member. A `#region` without an `#endregion` between the members still counts as enclosing everything behind it, as before.
- **RH7303** reports every directive inside an element, and its fix removes both lines of a region whose two directives are reported. **RH7304** and **RH7310** report no region with a directive inside an element. The rules that read a type's regions — RH7305, RH7305A, RH7308, RH7309, RH7311, RH7401 to RH7412, and the ordering rules RH7102, RH7103, RH7109, and RH7110 — no longer count such a region, apart from the exception that SHARED-TYPEREGION-006 states.
- **RH7303-001, RH7303-005**: an `#endregion` that no `#region` opens is reported inside an element, without a fix, like a `#region` that no `#endregion` closes.
- **RH7303-006**: the RH7303 fix is withheld where nothing but lines of region directives, whichever regions they belong to, stands between a comment and the code behind the region, so the comment would stand directly above that code. The comment check is the one of the RH7310 fix, which is withheld for a comment above the one region it removes.
- **RH7310-005**: a comment that starts the line directly above the `#region` withholds the fix, and a comment behind code keeps it, as before. The fix met neither statement for every comment: it missed a second comment on the line and took a `/** */` comment behind code for one that starts the line (change 22). The requirement now also says that a `/* */` comment over several lines counts, as it did for the fix already.
- **RH7309-005**: the RH7309 fix is withheld when a region directive between two of the regions it reorders has its partner elsewhere.
- **SHARED-FIX-007**: a fix that removes region lines on the first or the last lines of a file leaves no blank line at the start and no line break at the end, also where a directive then ends the file. Before, the requirement named only the start and the end of a body.
- **Fix All of RH7303 and RH7310** gives what the single fixes give one after another, as SHARED-FIX-002 already requires; before, it left blank lines behind where two removed regions stand next to each other or one inside the other (change 23).

The formatter's output does not change. It refuses a file with a region inside a member or a header already; FMT-UNSUP-023 now reads the places between declarations from SHARED-TYPEREGION-005 instead of stating them again.

## Why

RH7303 is titled "Do not place regions within elements", but stayed silent on a region in an expression body, an initializer, a parameter list, an attribute, or a type's header. The rules that read a type's outline counted those regions as regions of the type. RH7311 compared the regions of two initializers, and the RH7309 fix swapped the elements of an initializer, which changes what the program computes.

The same fix moves regions across a region directive whose partner stands elsewhere, so that region encloses other members afterwards. With the pairs left out, more types reach that fix, so it has to refuse them.

## Visible output changes

"Before" is the output on `main`, read with `scripts/apply-fix.sh`; for change 21, whose input does not compile, by running the analyzer directly; and for change 23 by one Fix All application. A block without a second block is the input, with the change stated below it.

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

An enum member's region that ends behind the comma, `A =`, `#region X`, `1,`, `#endregion`, or in front of it, `A`, `#region X`, `= 1`, `#endregion`, `,`, is such a region as well; before, it was not reported. A directive between an enum member and its comma whose partner stands between declarations is not reported, as before.

A member that `#if` excludes does not stand between: with `void N()` in an excluded branch between `M` and the `#endregion`, both directives are reported and removed, and in a build that compiles `N`, only the `#region` is.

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

The other regions with one directive in a header:

| Region | Before | After |
|---|---|---|
| starts in the header, ends at another place between declarations: between the type's members, in front of its `}`, or behind the next type | not reported | only `#region` reported, no fix |
| starts above the type, ends in its header | not reported | only `#endregion` reported, no fix |
| one directive in the header, the other inside a member of any type, in a body | only the directive in the body reported, no fix | both reported, fix offered |
| the same with an expression body, an initializer, or a parameter list | not reported | both reported, fix offered |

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

The same holds for a region that starts above the usings and ends inside the first statement, and for one that starts inside the last statement and ends at the end of the file, behind a type, between the members of a type, or in a type's header or expression body. A region with one directive inside a statement and the other in front of or inside the next statement, or in the block body of a later type's member, is reported with both directives before and after.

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

A region that starts inside such a directive and ends directly behind it is reported with both directives, too. For a region that starts above one and ends inside it, or that starts inside one and ends behind the next, only the directive inside is reported, without a fix.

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

### 13. RH7305, RH7305A, RH7309, and the ordering rules — a region that starts in the header of the type and ends in its body

```csharp
class C
#region Body
{
    int _a;

    #endregion
}
```

Before: RH7305 does not report `C`. After: RH7305 reports `C`, because `Body` is no region of its members. RH7305A follows in the same way for a type with several kinds of member.

RH7309, RH7102, RH7103, RH7109, and RH7110 no longer count such a region either:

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

class D
#region Members
{
    private int _a;

    #endregion

    public int B;
}
```

Before: RH7309 reports `#region Methods`, and RH7110 does not report `B`. After: RH7309 reports nothing, because `IDisposable` does not count, and RH7110 reports `B`, because `_a` and `B` both lie outside every region. RH7102, RH7103, and RH7109 compare a constant, a static, or a `readonly` member behind such a region with the members in it in the same way.

RH7308, RH7311, and RH7401 to RH7412 keep counting such a region, so their output does not change:

```csharp
abstract class Event
{
    public abstract string Name { get; }
}

class A : Event
#region Event
{
    public override string Name => "";

    public string Path => "";

    #endregion
}
```

Before and after: RH7402 does not report `Name`, and RH7406 reports `Path`. RH7303 reports `#region Event` after, without a fix (change 5).

### 14. The rules that read a type's regions — a region that starts in the header and ends behind the type

```csharp
class C : System.IDisposable
#region Body
{
    #region IDisposable

    public void Dispose()
    {
    }

    #endregion

    #region Methods

    public void M()
    {
    }

    #endregion

    #region Methods

    private int _a;

    #endregion
}
#endregion
```

Before: the open `Body` puts every region of `C` one level deeper, so no member lies in a top-level region: RH7305 and RH7305A report `C`, and RH7309 and RH7311 report nothing. After: the three regions are the regions of `C`, so RH7305 and RH7305A do not report it, RH7309 reports both `Methods` regions, which follow `IDisposable`, and RH7311 reports the second `Methods`.

The other rules follow in the same way. RH7110 no longer compares members of two different regions of such a type; RH7401 no longer reports an override of a member of `B` that lies in its region `B`; and RH7308 reports a method in its region `Fields`, which it did not. RH7309 also reports such regions where `Body` closes between two of them; RH7305 does not report `C` there, before or after. RH7311 does not report the second `Methods` there, before or after, because it counts `Body` (change 13), and the first `Methods` is nested in it.

### 15. The rules that judge a member by its region — a region that starts inside an earlier member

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

Before: neither RH7401 nor RH7110 reports `N`. After: RH7401 reports `N`, which lies in no region, and RH7110 reports it as well, because `N` and the private `M` now both lie outside every region and are compared. RH7102, RH7103, and RH7109 follow like RH7110. RH7402 to RH7404 and RH7409 to RH7412 follow in the same way. With `#region Fields` in place of `#region B`, RH7308 reports `N` before, and does not after. RH7405 to RH7408 lose a report on a member in such a region in the same way.

### 16. RH7305 and the ordering rules — an outer region around a region that ends directly behind its member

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

### 17. The rules that read a type's regions — an outer region around a region that crosses a member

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

### 18. RH7309 — the fix next to a region directive whose partner stands elsewhere

```csharp
class C : System.IDisposable
{
    void A()
    {
        #region Rest
    }

    #region IDisposable

    public void Dispose()
    {
    }

    #endregion

    #endregion

    #region Methods

    public void M()
    {
    }

    #endregion
}
```

Before: RH7309 reports `Methods`, and the fix swaps the two regions, so `Rest` encloses `M` instead of `Dispose`. After: RH7309 reports `Methods`, and no fix is offered. The same holds where the partner of the lone `#endregion` stands above the type or between the members of an earlier nested type. Where it stands in the type's header or in an earlier member's expression body, and where a lone `#region` between the two regions has its `#endregion` in a later member's block body or behind the type, RH7309 does not report `Methods` before, and reports it without a fix after. Where the lone `#region` stands in an expression body between the two regions, or its `#endregion` in the expression body of a later member, the fix wrote code that does not compile before, and is not offered after.

A region that lies wholly inside a member between two of the type's regions does not withhold the fix. In an expression body, `int A() =>`, `#region Value`, `1`, `#endregion`, `;`, the fix wrote code that does not compile before; after, it swaps the two regions around `A`.

### 19. RH7303 — the fix next to a comment at the end of the region

```csharp
class C
{
    void M()
    {
        #region Work
        M();
        // About the end of Work
        #endregion
        N();
    }

    void N()
    {
    }
}
```

Before: both directives are reported, and the fix leaves `// About the end of Work` directly above `N();`. After: both are reported, and no fix is offered. The same holds for a `/* */` comment over several lines, and for a comment directly above a region that holds nothing and is directly followed by code. Another comment, a directive such as the `#region` of the next region, or a `)` directly below the `#endregion` counts like code. It also holds for each of several regions that hold only each other:

```csharp
class C
{
    void M()
    {
        N();
        // The setup follows
        #region Setup
        #region Inner
        #endregion
        #endregion
        N();
    }

    void N()
    {
    }
}
```

Before: all four directives are reported, and Fix All leaves `// The setup follows` directly above the second `N();`. After: all four are reported, and no fix is offered. With a blank line or a closing brace below the `#endregion`, the fix is offered as before.

### 20. RH7303 and RH7310 — the fix on the first and the last lines of a file

```csharp
using System;

Console.WriteLine(1);

#region Setup

Console.WriteLine(2);

#endregion
```

Before: only `#region Setup` is reported, and no fix is offered. After: both directives are reported, and the fix gives a file that ends with the last `;`, without a line break behind it:

```csharp
using System;

Console.WriteLine(1);

Console.WriteLine(2);
```

| Removed region | Before | After |
|---|---|---|
| RH7303, `#endregion` on the last line | no fix offered | no line break left at the end |
| RH7303, `#region` on the first line, a blank line below it | the file starts with a blank line, which RH5028 reports | no blank line left at the start |
| RH7310, empty region on the last lines | the line breaks in front of the region are left at the end, and RH5603 reports them | no line break left at the end |
| RH7310, empty region on the first lines, a blank line below it | the file starts with a blank line, which RH5028 reports | no blank line left at the start |

The same holds where a directive of any kind ends the file after the removal, for both rules. For RH7310, with `⏎` for a line break at the end of the file:

```csharp
class C
{
}

#pragma warning restore CS1591 // end

#region Types

#endregion
```

Before, the fix leaves the line break of the directive and a second one, and RH5603 reports them:

```csharp
class C
{
}

#pragma warning restore CS1591 // end⏎
⏎
```

After:

```csharp
class C
{
}

#pragma warning restore CS1591 // end
```

A line break at the end of the file stays as written where the removed region does not stand on the last lines.

### 21. RH7303 — an `#endregion` that no `#region` opens

```csharp
class C
{
    void M(int a,
           #endregion
           int b)
    {
        M(a, b);
        #endregion
        M(b, a);
    }

    int F() =>
        #endregion
        1;

    #endregion
}
```

Before: not reported, wherever it stands. After: the three `#endregion` directives inside `M` and `F` are reported, and no fix is offered, because there is no region to remove. The last one stands between declarations and is not reported.

The same holds for such a directive in front of a token of a top-level statement, and for an `#endregion` in a branch of an `#if` whose `#region` stands outside that branch, which the compiler does not pair. The code does not compile before or after (CS1028, or CS1027 in the branch of an `#if`).

RH7303-001 decides it: before this change it already required a report for every `#endregion` inside executable code, each directive on its own, and `main` did not meet that for an `#endregion` without a `#region`. The places this change adds follow the same requirement. A `#region` that no `#endregion` closes was reported in a block body and in front of a top-level statement before, without a fix, and still is; the other places inside an element are new for it, as for any region directive.

### 22. RH7310 — the fix next to a line with two comments, or with a `/** */` comment behind code

```csharp
class C
{
    void M()
    {
    }

    /* a */ // b
    #region Methods
    #endregion
    void N()
    {
    }
}
```

Before: the `#region` is reported, and the fix leaves `/* a */ // b` directly above `void N()`. After: it is reported, and no fix is offered. The same holds where the first of the two comments starts an earlier line, as in `/* a`, `b */ // c`.

```csharp
class C
{
    int _a; /** a */
    #region Methods
    #endregion
    int _b;
}
```

Before: the `#region` is reported, and no fix is offered. After: it is reported, and the fix gives

```csharp
class C
{
    int _a; /** a */
    int _b;
}
```

### 23. RH7303 and RH7310 — Fix All on regions next to each other or inside each other

```csharp
class C
{
    int _a;

    #region Methods
    #endregion

    #region Properties
    #endregion
}
```

Before: one Fix All application of RH7310 removes the four lines, but leaves a blank line in front of the closing brace:

```csharp
class C
{
    int _a;

}
```

After:

```csharp
class C
{
    int _a;
}
```

Applying the two fixes one after another gives this result before and after. In the same way, where the two regions stand directly below each other, Fix All left the blank line below them behind an opening brace, and both blank lines around them between two members. For RH7303:

```csharp
class C
{
    void M()
    {
        #region Outer
        #region Inner

        M();

        #endregion
        #endregion
    }
}
```

Before: Fix All leaves a blank line above and below `M();`. After: it leaves none. It also left two blank lines between the code of two regions where the second `#region` stands directly below the first `#endregion`, with a blank line above and below the two directives.

### 24. The rule page of RH7303

*Description* names the places inside a declaration that are reported — a method body, an accessor, a lambda, an expression body, an initializer, a parameter list, the arguments of an attribute, and the header of a type — and says that a region around top-level statements is reported as well. Before, it named only executable code. It names the usings of a file, next to its types, among the regions that are the intended use. *Why is this a problem?* gains the sentence "A region in a parameter list, a base list, or an initializer groups no members at all; it only hides part of a single declaration."

No other rule page changes.

## Decisions

### Every region inside a member or a header is reported

The maintainer decided that RH7303 reports every region directive behind the first and in front of the last token of a member, or in the header of a type, an extension block, or a namespace, and not only the places that hold executable code. The regions between the members of a nested type or an extension block are not reported. One boundary replaces a list of places that keeps missing members.

### A region that ends directly behind its member is reported as a whole

The maintainer decided that both directives of a region that starts inside a member and ends directly behind it are reported and removed together, also for a block body. For a region that ends behind the next member, or that starts above a member and ends inside it, only the directive inside the member is reported, and no fix is offered.

The case of an enum member's comma follows from this answer and the one above, and was not asked separately: the comma stands behind the last token of the member and in no header.

### Regions around usings and types stay in a file with top-level statements

The maintainer decided that such a file's regions are reported when they hold a top-level statement or stand between two of them, with both directives. Regions around usings only, around types only, and between the members of a type are not reported. `reihitsu-format` still refuses such a file for them (FMT-UNSUP-023), and its own message names the region.

### A region that ends directly behind the type it starts in is reported as a whole

The maintainer decided that both directives of a region that starts in the header of a type, an extension block, or a namespace and ends directly behind that declaration are reported and removed together, as for a member. The region encloses nothing but the rest of the declaration it starts in.

### A region that holds a part of a top-level statement is reported as a whole

The maintainer decided that a region that holds only a part of a top-level statement is reported with both directives, like one that holds a whole statement, and that the fix is offered.

### Using directives and extern alias directives count as elements

The maintainer decided that a region directive inside a using directive or an extern alias directive is reported. These two kinds are the complete list; a region around whole directives is not reported.

### The fix leaves no blank line at the start and no line break at the end of a file

The maintainer decided that the RH7303 and RH7310 fixes remove the blank lines and line breaks that the removal leaves at the two edges of a file. Left in place, RH5028 and RH5603 would report them.

The maintainer decided in a later answer that this includes the line break of a directive that ends the file after the removal. The first answer had left that line break in place. Since then, [a file that ends in a directive ends without a line break](directive-final-line-break.md): the formatter removes that line break, and RH5603 reports it.

### The type rules leave out a pair, not a directive

The maintainer decided that a region with one directive inside an element and the other between declarations is left out as a pair by the rules that read a type's regions, so the region around it ends where the compiler ends it. The compiler pairs the directives, so the one that is left belongs to no other region. Leaving out each directive on its own would let the `#endregion` that is left close the region around it. In change 17 with an expression body, `int M() =>`, `#region Work`, `1;`, RH7305 does not report `C` today; leaving out each directive on its own would add a report on a type whose members all lie in `Methods`.

### A region that starts in the header of a type and ends in its body still counts for the rules that read its name

The maintainer decided that RH7308, RH7311, and RH7401 to RH7412 keep counting a region that starts in the header of a type and ends between its members, as [the change that keeps the casing of region names](region-name-casing.md) decided, although RH7303 now reports its `#region`, without a fix. RH7305, RH7305A, RH7309, RH7102, RH7103, RH7109, and RH7110 do not count it. The two lists are complete. A region that starts in the header and ends directly behind the type counts for no rule, and RH7303 reports both of its directives with a fix. RH7302, RH7306, and RH7307 keep checking the region's name as that change decided. This is the one exception to the decision above.

### Changes 18, 19, and 21 to 24 were not asked

The maintainer was not asked about these changes. Each is decided as follows:

- **18 and 19, where a fix is no longer offered**: a fix that would move a region around other members, or a comment onto other code, is unsafe (SHARED-FIX-003), and withholding a fix for a rare class of inputs puts no output in question (`sdd/policy.md`, *Code-fix coverage*). A region that RH7303 reports, or a region with one directive elsewhere, is such a class. The new RH7309 reports in change 18, and the fix that now moves a member with a region inside it, follow from the answer that the type rules leave out a pair, and from RH7309's unchanged requirements.
- **21**: RH7303-001 already required a report for every `#endregion` inside executable code, and the answer on members and headers extends it to the other places.
- **22**: the unchanged first statement of RH7310-005 withholds the fix for a comment that starts the line, and its unchanged list of what keeps the fix names a comment behind code. The fix did not meet either for these two inputs. A comment that starts an earlier line withheld the fix already when it stood alone.
- **23**: SHARED-FIX-002, unchanged, requires that Fix All equals the single fixes one after another.
- **24**: the page describes what the answers on members and headers and on top-level statements decide.

## Alternatives considered

- **Count a region that starts in the header of a type and ends in its body for no rule** — rejected: the maintainer chose to keep what the change to the region names decided, so RH7402 keeps accepting the region it accepted before.
- **Add only the places that hold executable code** (expression bodies, initializers, constructor-initializer arguments, parameter defaults, attribute arguments) — rejected: a list of places misses members, and a region in a base list or a parameter list groups no member either.
- **Report only the `#region` of a region that ends directly behind its member** — rejected: it leaves the usual form of a region in an expression body or an initializer without a fix.
- **Report every region in a file with top-level statements** — rejected: it asks to remove the regions around the members of a type, for which RH7305 asks.
- **Report every position the formatter refuses** — rejected: the formatter also refuses a region between a member of an enum and its comma, and every region of a file with top-level statements. Those regions group declarations.
- **Report only the `#region` of a region that ends directly behind the type it starts in, and only the directive inside a statement of a region that holds a part of one** — rejected: the user would get a report without a fix for a region that groups no declaration.
- **Leave regions inside a using directive or an extern alias directive unreported** — rejected: such a region groups no directive.
- **Leave the line breaks at the edges of a file to RH5028 and RH5603** — rejected: the fix would leave a second correction behind.
- **Keep the line break of a directive that ends the file after the removal** — rejected: `reihitsu-format` removes it and RH5603 reports it, so the fix would leave a second correction behind here too.
- **Judge each region alone for the comment** — rejected: with one empty region directly inside another, both fixes would be offered and Fix All would leave the comment on other code.
- **Keep offering the RH7303 fix next to a comment at the end of the region** — rejected: the comment would then describe the code behind the region.
- **Move the blocks across a region directive that belongs to neither** — rejected: the region would enclose other members than the author wrote; RH7309 still reports the order, and such a shape is rare.
