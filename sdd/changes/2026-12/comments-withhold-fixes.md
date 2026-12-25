# A comment on a line of code withholds the code fixes that change that line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-017, RH5104-010 (new); RH5104-004, RH5104-006, RH5104-007, RH5104-008 (changed); wording or examples only: RH5104-005, RH2001-004, RH2001-007, RH3001-005, RH3001-009, RH3002-008, RH3003-004, RH3004-003, RH3004-011, RH3004-012, RH3005-006, RH3006-003, RH3101-006, RH3103-004, RH3103-005, RH3202-002, RH3204-003, RH3208-003, RH5101-004, RH5102-004, RH5103-003, RH5107-004, RH5108-003, RH5108-004, RH5109-004, RH5110-003, RH5110-006, RH5111-005, RH5113-005, RH5114-003, RH5201-002, RH5301-004, RH5302-005, RH5305-004, RH5307-004, RH5308-005, RH5401-003, RH5402-003, RH5403-003, RH5404-004, RH5408-003, RH5408-005, RH5417-003, RH5419-004, RH5501-003, RH5503-003, RH5505-003, RH5507-003, RH5509-003, RH5511-003, RH5513-004, RH5515-003, RH5517-003, RH5519-003, RH5521-003, RH5523-003, RH5525-003, RH5527-003, RH5530-004, RH5602-004, RH6002-006, RH6003-004, RH6016-004, RH6016-005, RH6021-005, RH7004-004, RH7004-007, RH7101-004, RH7101-007, SHARED-AFTERBRACE-001, SHARED-AFTERBRACE-002, SHARED-ATTR-017, SHARED-ATTR-020, SHARED-ATTR-026, SHARED-ATTR-029, SHARED-BODY-003, SHARED-BRACE-002, SHARED-CASING-010, SHARED-EMPTY-003, SHARED-EMPTY-005, SHARED-EMPTY-006, SHARED-EMPTY-008, SHARED-EMPTY-009, SHARED-EMPTY-010, SHARED-EMPTY-011, SHARED-EMPTY-012, SHARED-FIX-003, SHARED-FIX-007, SHARED-GAP-001, SHARED-GETONLY-003, SHARED-GETONLY-005, SHARED-GETONLY-008, SHARED-MODORDER-002, SHARED-ORDER-009, SHARED-PARENS-002, SHARED-SPACING-002, SHARED-STMT-004, SHARED-STMT-007, SHARED-TRAIL-003, SHARED-WS-001, SHARED-WS-002 |
| Depends on | [A tab in the code withholds every code fix but the one that removes it](tabs-withhold-fixes.md), [A comment that starts with three stars is an ordinary comment for every rule](three-star-comments-are-ordinary.md), [A comment that documents nothing is an ordinary comment, wherever it stands](comment-that-documents-nothing.md) |

## What

- **A comment withholds the fixes that change its line.** While a comment that RH5104 (Comments must be on their own line) reports stands on a line, no code fix is offered that would change that line. The diagnostics stay reported (SHARED-FIX-017).
- **A line that only moves is not changed.** A fix that moves the line as a whole, indents it differently, or inserts or removes a blank line next to it stays offered. So does a fix that changes only the line break behind the line.
- **Every comment RH5104 reports counts**, also one it offers no fix for, and also where RH5104 is turned off. A `///` or `/** */` comment that documents nothing and a comment that starts with `/***` are ordinary comments, so they count wherever RH5104 reports them, in every documentation mode. No other comment counts: not one on a line of its own, not a documentation comment that documents a declaration, not one on the line of a directive, and not one inside an interpolated string that spans lines.
- **Every fix but five.** The list of exceptions is complete: RH3201, RH5104, RH5601, RH6025, and RH8401. A rename and a fix within the line are withheld as well.
- **Only the file of the diagnostic counts**, on every line the fix changes there. A comment in another file that a fix changes withholds nothing.
- **A Fix All** leaves the diagnostics uncorrected whose own fix is withheld, and corrects the others.
- **The other requirements about comments stay.** Where one states that a comment does not withhold a fix, or where a fix keeps a comment, it states its own conditions only, and the new requirement applies in addition. A comment on a line of its own, a directive, and a comment inside an interpolated string that spans lines still reach those fixes, so only the handling of comments that no input reaches any more goes. Their examples now show a comment the new requirement lets through, or show that no fix is offered.

- **The RH5104 fix puts a comment above the code it stands behind.** Behind the end of a statement, a member, a `using` directive, a base list, a switch arm, an accessor, an attribute list, or an element of a comma-separated list that spans lines, the comment goes above that code, not above its last line. Behind the first line or the end of a declaration, or behind one of its attribute lists, it goes above its attributes and documentation comments as well (RH5104-010). This also holds behind code that ends with a string over several lines, where no fix was offered (RH5104-006).
- **The RH5104 fix is withheld in four cases:** where the new place would stand outside the comment's member, such as with another member, in front of another comment, or outside the comment's directive branch, or would make the comment documentation (RH5104-007, RH5104-008). It also stays withheld where that place lies inside a literal or a comment, or where the comment stands directly behind a literal in which its line begins (RH5104-006).

Not changed: what any rule reports, the formatter, the command-line tool, and the result of any fix but the RH5104 fix that is still offered.

## Why

A comment on a line of code describes the code in front of it, the code behind it, or the whole line, and nothing in the text says which. A fix that splits, joins, or rewrites the line has to decide it, and each fix decided it on its own. RH5104 already reports such a comment. Once it stands above the code, its place is clear, and the fixes are offered.

The RH5104 fix is meant to be the step that brings them back. Behind the last line of code that spans lines, it did not: it put the comment above that last line, inside the code. There, the comment withheld the fixes again, some rule about comment placement reported it without a fix, or the formatter refused the file.

## Visible output changes

In each entry, *before* is what `main` offers. Once the comment stands on a line of its own above the code the fix changes, put there by the RH5104 fix or by hand, the fix is offered. A comment that stands on a line of its own inside that code, such as inside an argument list, can still withhold it, as it does today.

### 1. A fix that splits, joins, or rewrites the line — withheld

```csharp
class C
{
    void M(int a)
    {
        a++; /* note */ if (a > 0) { }
    }

    void N(int a)
    {
        a++; a += 2; // sum
    }

    void O(int a)
    {
        a++; a--;
    }
}
```

Before: the RH5002 fix (If statements should be preceded by a blank line) in `M` and the RH5103 fix (Code must not contain multiple statements on one line) in `N` and `O` are offered and give

```csharp
class C
{
    void M(int a)
    {
        a++; /* note */

        if (a > 0) { }
    }

    void N(int a)
    {
        a++;
        a += 2; // sum
    }

    void O(int a)
    {
        a++;
        a--;
    }
}
```

After: no code fix is offered in `M` and `N`. In `O`, the fix is offered with the same result.

### 2. A rename or a fix within the line — withheld

```csharp
class C
{
    public int _count; // number of items

    int M()
    {
        int Local=1; // one

        return Local;
    }
}
```

Before: the fixes of RH2005 (Fields must be private), RH4115 (Local variable casing), and RH6023 (Assignment operators must be spaced correctly) are offered and give

```csharp
class C
{
    private int _count; // number of items

    int M()
    {
        int local = 1; // one

        return local;
    }
}
```

After: none of them is offered.

### 3. A line that only moves or is indented — unchanged, and a rewritten line — withheld

```csharp
using System;

class C
{
    int _a;
    static int _b; // shared

    void M(int b)
    {
        Action a = delegate ()
        {
            b++; // one
        };

        b++; // two
        if (b > 0)
        {
        }
    }

    int N(int a, // first
          int b) => a;

    int O(int a) => a; // whole
}
```

The fixes of RH7103 (Static elements must appear before instance elements) for `_b`, RH3004 (Use lambda syntax) for `a`, RH5002 for the `if`, and RH3202 (Expression style methods should not be used) for `N` are offered before and after, with the same results. For `O`, the RH3202 fix is offered before and gives

```csharp
    int O(int a)
    {
        return a;
    } // whole
```

After: no code fix is offered for `O`.

### 4. Comments RH5104 reports without a fix — withheld; comments it does not report — unchanged

```csharp
using System;

class C
{
    static int F(Action f) => 1;

    void M(int a)
    {
        /* c */ /* d
           e */ a++; a--;
    }

    string N(int x) => $"""
        {F(() => { x++; /* f */ if (x > 0) { } })}
        """;

    int A() => 1; /// <summary>B</summary>
    int B() => 2; /// last
}
```

| Fix | Before | After |
|---|---|---|
| RH5103 in `M` (`/* d … e */`) | offered | no code fix |
| RH3202 for `B` (`/// last`) | offered | no code fix |
| RH5002 in `N` (`/* f */`) | offered | offered, with the same result |
| RH3202 for `A` (`/// <summary>B</summary>`) | offered | offered, with the same result |

### 5. RH5104 turned off — withheld as well

```csharp
#pragma warning disable RH5104
class C
{
    void M(int a)
    {
        a++; a--; // both
    }
}
```

Before: the RH5103 fix is offered and gives `a++;` and `a--; // both` on two lines. After: no code fix is offered.

### 6. The five excepted fixes — unchanged

On `a++;// touches` (RH6025), `a++; /// slashes` (RH8401), `a++; //` (RH3201), `a++;→a--; // tab` (RH5601, `→` marks a tab), and every comment RH5104 has a fix for, the fix of the rule is offered before and after, with the same result.

### 7. A rename and the comments of each file

```csharp
class A
{
    public int count;

    int Get()
    {
        return count; // current
    }
}
```

```csharp
class B
{
    int M(A a)
    {
        return a.count; // read
    }
}
```

Before: the RH4109 fix (Public field casing) is offered in the first file and renames the field to `Count` in both. After: no code fix is offered, because of `// current`. Without `// current`, the fix is offered with the result of today; `// read` does not matter.

### 8. Commonly written code that loses its fix

Each of these fixes is offered on `main` and keeps the comment on its line, or behind the code the fix writes. After, none is offered until the comment is moved.

| Rule | Code | Before, the fix gives |
|---|---|---|
| RH5409 to RH5411 (trailing commas) | `Completed, // final value` | `Completed // final value` |
| RH2001 (private auto-properties) | `private int Count { get; set; } // counter` | `private int _count; // counter` |
| RH7004 (using declarations) | `using var s = new MemoryStream(); // resource` | `using (var s = new MemoryStream()) // resource` and a block |
| RH7101 (combined field declarations) | `private int _x, _y; // vertical` | `private int _x;` and `private int _y; // vertical` |
| RH5412 to RH5416 and RH5418 (empty type declarations) | `class B { } // note` | `class B; // note` |
| RH8402 (copyright header) | `/* old copyright */ namespace N;` as the first line | the configured header in place of the comment, and `namespace N;` below it |

This holds for a comment that starts with `/***` as well: for `class K { } /*** d ***/;`, `main` offers the RH5412 fix, which gives `class K; /*** d ***/`, and after, none is offered. On a line of its own between the brace and the semicolon, the same comment does not withhold it (SHARED-EMPTY-008).

It holds for a `///` or `/** */` comment that documents nothing, too. For `using System; /** first */ using System.Linq;`, `main` offers the RH5114 fix, which gives `using System; /** first */` and `using System.Linq;` on two lines, and for `int L(int x) => x; /// local`, the RH3208 fix, which gives a block with `} /// local`. After, neither is offered. A fix that leaves the comment's line as it is stays offered, such as the RH5002 fix for an `if` below `a++; /// other`.

### 9. Documentation — a new section and three examples

`documentation/rules/general-notes.md` gets this section in front of *Files with tab characters*:

> **Comments that share a line with code**
>
> While an ordinary comment shares a line with code, no code fix that changes that line is offered, except those of RH3201, RH5104, RH5601, RH6025, and RH8401. Apply the fix of RH5104 first, which moves the comment onto a line of its own, or move the comment by hand where that rule offers no fix. The other code fixes are then offered, unless the comment now stands inside the code they change, such as inside an argument list; move it above the statement or the declaration in that case. A code fix that only moves the line as a whole or changes its indentation stays offered. This also applies when RH5104 is turned off: turn it on, or move the comments by hand.

The examples of `RH5409.md`, `RH5410.md`, and `RH5411.md` show a comment behind the last element, for which no fix is offered any more. For RH5409, before:

```csharp
internal enum Status
{
    Ready,
    Completed, // final value
}
```

After:

```csharp
internal enum Status
{
    Ready,
    // final value
    Completed,
}
```

The corrected example has the comment at the same place and no comma. The examples of RH5410 and RH5411 change in the same way.

### 10. The RH5104 fix behind the last line of a statement, a member, a base list, or a switch arm

```csharp
class Base
{
}

class Derived
    : Base // base
{
    private readonly int _a =
        1; // field

    int M(int a)
        => a; // member

    int N(int a)
    {
        N(a +
            1); // statement

        return a switch
               {
                   1 =>
                       2, // arm
                   _ => 0
               };
    }
}
```

Before, the RH5104 fix gives

```csharp
class Base
{
}

class Derived
    // base
    : Base
{
    private readonly int _a =
        // field
        1;

    int M(int a)
        // member
        => a;

    int N(int a)
    {
        N(a +
            // statement
            1);

        return a switch
               {
                   1 =>
                       // arm
                       2,
                   _ => 0
               };
    }
}
```

After, it gives

```csharp
class Base
{
}

// base
class Derived
    : Base
{
    // field
    private readonly int _a =
        1;

    // member
    int M(int a)
        => a;

    int N(int a)
    {
        // statement
        N(a +
            1);

        return a switch
               {
                   // arm
                   1 =>
                       2,
                   _ => 0
               };
    }
}
```

Unchanged on the other side: a comment behind a line in the middle, and one behind a line that starts with a closing brace, go above that line.

```csharp
class C
{
    void N(int a, int b)
    {
        N(a, // inside
          b);

        if (a > 0)
        {
            a++;
        } // brace
    }
}
```

```csharp
class C
{
    void N(int a, int b)
    {
        // inside
        N(a,
          b);

        if (a > 0)
        {
            a++;
        // brace
        }
    }
}
```

### 11. The RH5104 fix behind a member with attributes or documentation

```csharp
using System;

class C
{
    [Obsolete]
    private int _a; // attributed

    /// <summary>
    /// Number of items
    /// </summary>
    private int _b; // documented
}
```

Before, the RH5104 fix gives

```csharp
using System;

class C
{
    [Obsolete]
    // attributed
    private int _a;

    /// <summary>
    /// Number of items
    /// </summary>
    // documented
    private int _b;
}
```

After, it gives

```csharp
using System;

class C
{
    // attributed
    [Obsolete]
    private int _a;

    // documented
    /// <summary>
    /// Number of items
    /// </summary>
    private int _b;
}
```

### 12. The RH5104 fix withheld where its new place would reorder comments or make documentation

```csharp
using System;

class C
{
    int _a; /// Number of items.
    int _b; // items

    int _c; int _x =
        1, // declarator
        _y = 2;

    void N(int a, int b)
    {
        N(a,
          // about b
          b); // end
        a =
#if X
            2;
#else
            1; // other
#endif
    }

    [Obsolete]
    void M() { } /// tail
}

class D { void O(int a) { a =
    1; // header
    }
}
```

Before: the RH5104 fix is offered for each of `// items`, `// declarator`, `// end`, `// other`, `/// tail`, and `// header` and puts the comment above its line.

After: it is offered for none of them. The list of causes is complete: the new place would stand with another member or otherwise outside the member the comment was written in, in front of another comment, outside the comment's directive branch, or would make the comment documentation. The first cause does not depend on what kind of code the comment stands behind: a declarator, a parameter, a statement, an accessor, a switch arm, an element of a list, or an attribute list counts like a whole member. It does not apply within one member, so behind `a++; b =` / `1; // c` in a method, the fix is still offered and puts the comment above `a++;`. `// items` would stand above `_a`, `// declarator` above `_c`, `// header` above the class `D`, `// end` would stand in front of `// about b`, `// other` would leave its `#if` branch, and `/// tail` would document `M` above the attribute. For two comments that RH5104 reports in the same statement, such as `N(a, // first` and `b); // second`, the fix is offered for the first one, and for the second once the first has moved; the two comments then stand above the statement in the order they were written.

### 13. A fix that changes only the line break behind the comment — unchanged

`␍` marks a carriage return; the file ends with a line break.

```text
class C␍
{␍
    int _a; // c
    int _b;␍
} // end␍

```

The RH5604 fix (Code must not contain mixed line endings), which gives every line the same line break, and the RH5603 fix (File must not end with a newline), which removes the line break behind `// end`, are offered before and after, with the same results.

### 14. The RH5104 fix behind an accessor or an element of a list that spans lines

```csharp
class C
{
    int _a;

    public int X { get; set; }

    int P
    {
        get
            => _a; // getter
        set { _a = value; }
    }

    C M()
    {
        return new C
               {
                   X =
                       1, // value
               };
    }
}
```

Before, the RH5104 fix puts `// getter` above `=> _a;` and `// value` above `1,`, and the formatter refuses the file. After, it gives

```csharp
class C
{
    int _a;

    public int X { get; set; }

    int P
    {
        // getter
        get
            => _a;
        set { _a = value; }
    }

    C M()
    {
        return new C
               {
                   // value
                   X =
                       1,
               };
    }
}
```

The same holds for every accessor and every element of a comma-separated list, such as an argument or a parameter. Unchanged on the other side: a comment behind an element that starts on the comment's line, such as `N(a, // inside`, and one in front of the last token, such as `1 /* one */;`, go above the comment's line.

### 15. The RH5104 fix behind the first line of a declaration with attributes or documentation, or behind an attribute list

```csharp
using System;

/// <summary>
/// Items
/// </summary>
class C // type
{
    /// <summary>
    /// Runs
    /// </summary>
    [Obsolete]
    void M(int a, // first
           int b) // second
    {
    }

    /// <summary>
    /// Ends
    /// </summary>
    [Obsolete] // list
    void N()
    {
    }
}
```

Before, the RH5104 fix gives

```csharp
using System;

/// <summary>
/// Items
/// </summary>
// type
class C
{
    /// <summary>
    /// Runs
    /// </summary>
    [Obsolete]
    // first
    void M(int a,
           // second
           int b)
    {
    }

    /// <summary>
    /// Ends
    /// </summary>
    // list
    [Obsolete]
    void N()
    {
    }
}
```

After, it gives the following; `// second`, behind a later line of the header, is unchanged:

```csharp
using System;

// type
/// <summary>
/// Items
/// </summary>
class C
{
    // first
    /// <summary>
    /// Runs
    /// </summary>
    [Obsolete]
    void M(int a,
           // second
           int b)
    {
    }

    // list
    /// <summary>
    /// Ends
    /// </summary>
    [Obsolete]
    void N()
    {
    }
}
```

### 16. The RH5104 fix behind an embedded statement or the statement behind a label

```csharp
class C
{
    void M(int a, int b)
    {
        if (a > 0)
            b = 1; // one

        if (a > 1)
            b = 2;
        else
            b =
                3; // two
    }
}
```

Before, the RH5104 fix puts `// one` above `b = 1;` and `// two` above `3;`. After, both go above the inner statement, not above the `if`:

```csharp
class C
{
    void M(int a, int b)
    {
        if (a > 0)
            // one
            b = 1;

        if (a > 1)
            b = 2;
        else
            // two
            b =
                3;
    }
}
```

The same holds for the body of a loop, `using`, `lock`, and `fixed`, and for the statement behind a label. A comment behind a block on one line below its header, such as `{ b = 1; } // c`, goes above the block, as before.

### 17. The RH5104 fix behind a statement or a member that ends with a string over several lines

```csharp
class C
{
    string M()
    {
        var s = """
                a
                """; // text

        return s;
    }
}
```

Before: no code fix is offered. After, the RH5104 fix gives

```csharp
class C
{
    string M()
    {
        // text
        var s = """
                a
                """;

        return s;
    }
}
```

The same holds for every string and interpolated string that spans lines. A comment directly behind the string, in front of the last token, such as `""" /* c */;`, still gets no fix.

### 18. Further inputs that follow entries 10 to 17

"Above" names the line the RH5104 fix puts the comment above.

| Input | Before | After |
|---|---|---|
| `[Obsolete(` / `"x")] // c` above a member | above `"x")]` | above `[Obsolete(` |
| `[Obsolete]` / `/* c */ void M()` | above `void M()` | above `[Obsolete]` |
| `[Obsolete]` / `public /* c */ void M()` | above `public void M()` | above `[Obsolete]` |
| `[Obsolete]` / `/** c */ void M()`, or `public /** c */ void M()` | above that line | no fix: it would document `M` |
| `[Obsolete]` / `void L() // c`, a local function | above `void L()` | above `[Obsolete]` |
| an argument `"""` … `""", // c`, the string over several lines | no fix | above the line on which the argument starts |
| `int _a; int _b =` / `1; // c` | above `1;` | no fix: it would stand with `_a` |
| `/// <summary>a</summary>` / `int _a; } // c`, the end of a type | above `int _a; }` | no fix: it would stand in front of the documentation of `_a` |
| `catch { } // c`, or `{ a++; } // c` below `finally` or `checked` | above the comment's line | unchanged |
| `[assembly: B] // c` below another attribute list of the assembly | above `[assembly: B]` | unchanged |

## Decisions

The maintainer decided all of the following, each as recommended.

### The comment withholds the fixes that change its line, not every fix in the file

Under a rule for the whole file, as for tabs, one comment that RH5104 cannot move would take every fix from the file, and one remark behind a field would take them until it is moved. The cost is that the lines a fix changes have to be known before it is offered.

### Every kind of fix is withheld

One behavior for every fix needs no boundary between kinds of fixes. The cost is that correct fixes, such as a rename on a line with a remark, wait until the comment is moved.

### A line that is only moved or indented is not changed

The comment travels on its line with its code. Otherwise a single remark in a method's body would keep the whole method from being moved. One rare case is refused instead of reasoned about: a fix may also be withheld when it leaves the comment's line alone but changes another line with the same text, because its result does not tell which of the two it changed.

### The comments are those RH5104 reports

The user sees the diagnostic that explains why the fix is missing. A comment that RH5104 cannot move is moved by hand. Where RH5104 is turned off, the comments count as well, because a fix that has to work there would still need its own handling of comments.

### Five fixes stay offered

RH3201, RH6025, and RH8401 correct the comment itself, and RH5104 moves it. RH5601 has to stay, because RH5104 offers no fix while the file holds a tab.

### Only the file of the diagnostic counts

It is the file the user sees, as for tabs.

### The line break behind a line does not belong to the line

The RH5604 and the RH5603 fix touch neither the code nor the comment. Otherwise a single remark would keep the RH5604 fix from the whole file.

### Commonly written code loses its fix as well

The maintainer confirmed every row of entry 8: no fix is offered there until the comment is moved.

### The RH5104 fix puts a comment above the statement, member, base list, or switch arm it stands behind

That fix is the way to get the other fixes back, and at the new place the formatter accepts every wrapped shape of this kind that was found where it refused the file. A comment behind a line in the middle and one behind a line that starts with a closing brace stay with their line. A `using` directive whose name stands below its `=`, an enum member, and code that follows the comment on its line follow the same reason.

### The same holds behind an accessor and an element of a comma-separated list

It is the same shape one level deeper, and the same way back to the other fixes. An attribute list that spans lines follows the same reason.

### The RH5104 fix puts a comment above the attributes and the documentation of a member

There, the formatter accepts the result, and neither RH5033 nor RH5034 reports the comment. An enum member and a type whose base list spans lines follow the same reason.

This holds behind the first line of the declaration and behind one of its attribute lists as well, not only behind the whole declaration. A comment in front of that first line, and one behind the header of a local function with attributes, follow the same reason. RH5033 does not report a comment between attribute lists of the assembly, so nothing changes there.

### The RH5104 fix puts a comment behind an embedded statement above that statement

The comment stays with the branch it was written in, not with the whole `if`, and the formatter accepts the result. The cost is that RH5036 reports a comment below `if (…)`, as it did before. A comment behind a `catch` or a `finally` stays with it for the same reason.

### The RH5104 fix is offered behind a statement or a member that ends with a string over several lines

Above the statement, the comment does not land inside the string, which was the only reason to withhold the fix. An element of a list in front of its comma follows the same reason.

### The RH5104 fix is withheld where its new place would change what the comment belongs to

The maintainer confirmed entry 12 with its complete list of causes: another member, another comment, a directive, and documentation. Code inside a member that starts on a line with another member, or with the header of its own type, follows the same reason: the comment would leave the member it was written in.

### The general notes say when a moved comment still withholds a fix

The section promises the other fixes only for a comment that does not stand inside the code they change, and says what to do where RH5104 is turned off. The examples of RH5409 to RH5411 show their comment on its own line.

### A comment on a line with code is not declared unsupported

The formatter goes on formatting files that hold such a comment. People commonly write `int _count; // number`, and every such file would be refused.

### Earlier decisions this replaces

One cause decides every case below: the earlier document offers a fix, or shows its result, on code where the fix changes a line that holds a comment RH5104 reports. There, the fix is no longer offered, whether or not the document is named here. Everything else in these documents stays in force: the diagnostics, the formatter's output, and the fixes where no such comment stands on a line they change.

- [A comment does not touch code](comment-touches-code.md) lets a fix leave a comment glued behind the code it changes, as in `}// d`, for the RH6025 fix to correct. For a comment that RH5104 reports, such a fix is no longer offered. The decision stays in force for the other comments and for the RH6025 fix itself.
- [Code fixes are withheld where they would separate comments and directives from their code or change the program](../2026-10/withhold-unsafe-fixes.md) keeps a comment behind a using declaration behind the header of the `using` statement. The RH7004 fix is no longer offered there.
- [RH5104 treats every kind of comment alike](rh5104-comment-kinds.md) lets the RH5104 fix move a `///` comment behind an attributed member between the attribute and the rest of the member, where it documents nothing. The fix now puts a comment above the attribute, where a `///` comment would document the member, so it is no longer offered there. That document also offers no fix for a comment behind an interpolated string that spans several lines. That still holds directly behind the string, but not behind the `;` or the `,` that follows it.
- [A comment or directive behind a binary operator is unsupported](../2026-11/binary-operator-comment-unsupported.md), [An element access or a null-forgiving operator written below its element joins the element's line](../2026-11/attached-part-below-element.md), [Expression-bodied indexers are single lined](../2026-11/rh5419-indexer-arrow-single-line.md), and [Get-only properties and indexers are reported for an expression body](../2026-11/get-only-expression-body-rules.md) name comments that do not withhold a fix. They still hold for the conditions those documents introduced; on a line the fix changes, the new requirement withholds it.
- [A comment that starts with three stars is an ordinary comment for every rule](three-star-comments-are-ordinary.md) records the maintainer's choice that a comment starting with `/***` next to the semicolon does not withhold the fix of RH5412 to RH5416 and RH5418, and shows the fix for `K` (`} /*** d ***/;`) and `L` (`} // note` above `; /*** e ***/`). It is no longer offered for either. That such a comment is an ordinary comment still holds, and is why it counts here.
- [A comment that documents nothing is an ordinary comment, wherever it stands](comment-that-documents-nothing.md) shows or states these fixes for a `///` or `/** */` comment on a line the fix changes, and none of them is offered any more: the RH5114 fix with such a comment between the two directives (entry 7); the RH3208 fix with one behind the local function it converts (entry 12, answer 11); and, in the documentation mode `None`, the fixes of RH3103, RH5101, RH5102, RH5107, RH5108, and RH5109, of RH7004 with the comment behind the declaration, and of RH3102 with it between the token in front of the `;` and the `;`, on one line with both (entry 14). That such a comment is an ordinary comment still holds, and is why it counts here.
- [The opening brace of a switch section's block behind a comment](section-block-brace-behind-comment.md), entry 2, shows the RH3202 fix for a lambda with `b */ { A(); break; }`. The fix would split that line, so it is no longer offered. Where the formatter puts the brace is unchanged.
- [Wrapped constraint clauses get one constraint per line, aligned to the first constraint](../2026-11/constraint-clause-wrap.md), answer Q9 and entries 13 and 15, keeps the RH5110 fix where a comment blocks a join, as in `void M<T>() where T : // c`. It is no longer offered there. For a directive, disabled text, or a comment on a line of its own, the answer still holds.
- The following documents show or state such a fix as well. Each is replaced only for the code named in the table.

| Document | Fix | Code on whose line the comment stands |
|---|---|---|
| [Brace and attribute-split fixes change only what they report](../2026-11/brace-fix-layout-line-endings.md) | RH5405, RH5514 | `if (a) M(a, b); /* c */ b++;` and `/* c */ [A, B]` |
| [An empty type body followed by a semicolon is reported and converted](../2026-11/empty-type-stray-semicolon.md) | RH5412 to RH5416, RH5418 | `}; // note` |
| [A layout fix changes only its code: the target's leading trivia, and the code around a chain, a switch expression, or a list construct, stay](../2026-11/fix-layout-scope.md) | RH5308 (entry 7) | `1 : 2) + (b ? /* c */ 3 : 4);` |
| [Code fixes end the changed code's lines as the formatter does](../2026-11/fix-line-end-as-formatter-writes.md) | RH3202 | `=> _value; /* c */` |
| [A comma that starts a line in an initializer](../2026-11/initializer-leading-comma.md) | RH5301 | `, /* c */ Y = 4 };` |
| [A wrapped link behind a prefix of property reads aligns to the last of them](../2026-11/prefix-chain-anchor.md) | RH5201 (entry 3) | `*/ .Next` |
| [RH3001 fix in whole-argument positions, no fix for constant patterns, parentheses only where binding needs them](../2026-11/rh3001-fix-scope.md) | RH3001 | a comment between the negation and the word in front of it, as in `return /* c */ !a;` |
| [The RH3004 fix keeps `static`](../2026-11/rh3004-keeps-static.md) | RH3004 (entry 4) | a comment in the parameter list that spans lines |
| [RH5201 reports a first call that the root's line does not reach](../2026-11/rh5201-first-call-behind-broken-root-line.md) | RH5201 (entry 6) | `*/ .Self();` |
| [RH5307 and RH5401 fixes judge the construct they report](../2026-11/rh5307-rh5401-fix-the-reported-construct.md) | RH5307, RH5401 | `j[0 /* c */][1,` and `[Obsolete /* c */] int U` |
| [Code fixes reach the formatter only through `ReihitsuFormatter`; RH7101 splits a field through the context entry point](../2026-11/rh7101-fix-through-context-entry-point.md) | RH7101 (entry 7) | `private int _p; /* c */ private int _x, _y;` |
| [An attribute list with a comment or directive between its brackets is placed like every other list](attribute-list-interior-comment.md) | the attribute placement fixes, and RH5111, RH5401, RH5408, and RH5419 (entries 3 to 5) | `[A /* c */] void M()` |
| [The rules of a declaration check its `param:` and `typevar:` lists, and the same accessor layout gets the same verdict for every target](attribute-placement-by-owner.md) | RH5530 (entry 1) | `int U { [A] [B] get; /* c */ set; }` |
| [The single fixes of chained members give the same result in any order](chained-members-fix-order.md) | RH5412, RH3202 (entries 6 and 7) | `} // note` above `; class E;`, and `b */ => 1; int Q() => 2;` |
| [A deconstruction that holds a declaration is a local declaration for the blank-line rules](deconstruction-local-declaration.md) | RH5021, RH5029 | `*/ var (d, e) = t;` |
| [A documentation comment behind code moves only when it documents a declaration](documentation-comments-behind-code.md) | RH7201 to RH7207, RH5417, RH3202 (entries 5, 12, and 13) | a directive or a statement the fix splits or joins, or a comment it takes away from its directive, such as `using System; /** sys */ using System.IO;` |
| [A node-level `else if` target is laid out from the start of its line](else-if-target-under-else.md) | RH5403 (entry 7) | `else /* c */ if (y) { M(y, x); }` |
| [The empty-type fixes convert a declaration with trivia between its closing brace and the semicolon](empty-type-trivia-semicolon.md) | RH5412 to RH5416, RH5418 | a comment on the line of the closing brace or of the semicolon, such as `} // note` |
| [The lines above a kept part stay with the part](kept-part-leading-comments.md) | RH5404 (entry 11) | `/* d */ int _b; }` |
| [Layout fixes keep the code of the parts inside the construct they lay out](layout-fix-parts-keep-their-code.md) | RH5404 (entry 10) | `class H { class I { int _x; } /* c */; }` |
| [A statement a fix moves takes the column one level below the line its list opens on](moved-statement-column.md) | RH5002 and the other statement fixes (entries 1 and 11) | a statement the fix separates from code or from a `*/` on its line, such as `y */ value++; if (value > 2) { }` |
| [RH5302 and RH5308 report an operator alone on its line](operator-alone-on-line.md) | RH5302, RH5308 | `/* note */ &&` |
| [The RH5105, RH5106, and RH5108 fixes lay out the whole parameter list](parameter-list-fixes-lay-out-list.md) | RH5105, RH5106, RH5108 (entry 4) | `int b) // after`, and a comment in front of the `(` on its line |
| [The RH5107 fix lays out the parameter list through the formatter](rh5107-fix-through-formatter.md) | RH5107 | a comment behind the `)` or in front of the `(` on its line |
| [RH3004: a comment behind the closing brace stands behind the lambda in every position](rh3004-brace-comment-behind-lambda.md) | RH3004 | `N(delegate () { return 1; } /* c */);` |
| [The RH3004 fix parenthesizes a lambda that is a cast, binary, or null-forgiving operand](rh3004-parenthesizes-operands.md) | RH3004 (entry 4) | `delegate () { } /* c */ + q;` |
| [The RH5111 fix is withheld only for a comment or directive around the `=`](rh5111-fix-guard-span.md) | RH5111 | `A[/* i */ 0]`, `{ // c`, and `int P { get; /* c */ set; }` |
| [The RH5113 fix is offered for refused declarations and in files with a syntax error](rh5113-fix-guards.md) | RH5113 (entry 1) | `int /* c */ _a` |
| [RH5404 reports a brace that shares its line with the body's code, and a type with a semicolon behind its braces](rh5404-brace-line-and-trailing-semicolon.md) | RH5404 (entry 6) | `class H { class I { int _x; } /* c */; }` |
| [RH5419's fix joins an indexer's parameter list only where the formatter does](rh5419-fix-follows-formatter.md) | RH5419 | `int this[long a /* c */, long b` |
| [A member that shares its line: one rule for the separation, a comment in the gap included](shared-line-break-owner.md) | every fix that separates members, and RH3209 and RH3210 | `int M() => 1; /* c */ int _b;` |
| [The shared-line rule names the fixes it applies to and moves the list's closing brace](shared-line-scope.md) | RH5404, RH5412, RH5417 | `void M() { } /* c */ }` |
| [One space behind a comment that follows an opening bracket or a `->`](space-behind-bracket-comment.md) | RH7101 | `private int _x = Offset(/* horizontal */ 1), _y;` |
| [Spacing rules do not report a gap that touches a comment](spacing-next-to-comments.md) | RH6002, RH6016, RH6021 | a token with a comment on one side and wrong spacing on the other, such as `M(a ,/* c */b);` |
| [A tab in the code withholds every code fix but the one that removes it](tabs-withhold-fixes.md) | RH7004 (entry 8) | `*/ using var s = new MemoryStream();` |
| [Tuple types, function-pointer types, and array brackets stand on one line, and a wrapped head of a property or an indexer is reported](tuple-types-and-wrapped-heads.md) | RH5408 (entry 5) | `} = N(/* first */ 1, 2);` |
| [A semicolon behind a declaration's closing brace is removed](type-semicolon-removal.md) | RH5404 | `enum E { A, B }; // note` |

## Alternatives considered

- **Withhold every fix in a file that holds such a comment** — rejected: see the first decision.
- **Withhold only the fixes that add or remove a line break** — rejected: it needs a boundary between kinds of fixes.
- **Count a line that moves or is indented as changed** — rejected: one remark would block every move and every new indentation of the code around it.
- **Count only the comments RH5104 can move** — rejected: whether a fix is offered would depend on why RH5104 has none.
- **Count every comment on a line with code** — rejected: no diagnostic would explain the missing fix, and nothing would tell the user what to do.
- **Ignore the comments where RH5104 is turned off** — rejected: the fixes would keep their own handling of comments.
- **Except only RH5104 and RH5601** — rejected: the RH6025 fix would almost never be offered, and at a `///` comment behind the last member RH8401 is the only fix that leads on.
- **Keep the RH5104 fix as it is** — rejected: behind code that spans lines, it would take the other fixes away for good.
- **Move a comment behind the last line only for statements and members, not for base lists, switch arms, accessors, and elements of lists** — rejected: the formatter would still refuse the file there after the move.
- **Put a comment behind an embedded statement above the whole `if` or loop** — rejected: it would leave the branch it was written in.
- **Keep the comment between a declaration's first line and its attributes or documentation** — rejected: RH5033 or RH5034 would report it without a fix.
- **Declare a comment on a line with code unsupported** — rejected: see the last decision about it.
- **Count the line break as part of the line** — rejected: one remark would keep the RH5604 fix from the whole file.
- **Count the comments of every file a fix changes, or only the line of the diagnostic** — rejected: the user does not see the other files, and does see the other lines.
