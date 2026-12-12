# A comment or directive in a declaration's head is unsupported

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-UNSUP-017 (four gaps added), FMT-UNSUP-024 (new), FMT-BREAK-011 (changed: a comment, a directive, or disabled text in front of a parameter list's `(`, or between an indexer's `this` and its `[`, refuses the input), FMT-BREAK-045 (changed: the same in front of the `(` behind a lambda's return type), FMT-UNSUP-014 (example only), FMT-BREAK-056 (changed: a comment, a directive, or disabled text in the gap refuses the input), FMT-BREAK-057 (changed: the same), FMT-BREAK-058 (clarified: a comment in front of the `[` is refused), FMT-BREAK-024 (example only), FMT-INDENT-015 (example only), FMT-INDENT-034 (clarified; example only), RH5419-003 (example only), RH5419-004 (changed: a comment between `this` and `[` withholds the fix), RH5110-006 (example only), SHARED-FIX-010 (example text only) |
| Depends on | [A declaration's head joins its type and its name, and the keywords of a delegate, an event, and an operator head](declaration-head-joins.md), [An auto-accessor list joins the line a wrapped declaration ends on](accessor-list-wrapped-declaration.md), [Gaps no rule owned join their line, and a comment in them is unsupported](unowned-gap-joins.md) |

## What

The formatter declares the comments, directives, and disabled text in a declaration's head unsupported, in six places, each on a line of its own and on one line alike:

- **Between a declaration's type and its name** (FMT-UNSUP-017, a new row): behind the type of each declaration FMT-BREAK-056 joins to its name — a variable declaration, a property, an indexer, an event declared with an accessor list, a method, a local function, a delegate, an operator, a `foreach` loop variable, a `catch` variable, a declaration expression (`out int x`, a deconstruction), a declaration pattern, a `var` pattern, and a typed `from` or `join` variable. The list is complete: it is the list of FMT-BREAK-056. A parameter's and a tuple element's type and name are not in it.
- **Behind the keyword of a declaration head** (FMT-UNSUP-017, a new row): behind the `delegate`, `event`, `implicit`, `explicit`, `operator`, or `checked` keyword that FMT-BREAK-057 joins to the token behind it.
- **Between an indexer's `this` and its `[`** (FMT-UNSUP-017, a new row), the gap FMT-BREAK-011 joins.
- **In front of the `(` of a parameter list** (FMT-UNSUP-017, a new row), behind the declaration's token in front of it, the gap FMT-BREAK-011 and FMT-BREAK-045 join: the name of a method, a constructor, a finalizer, a delegate, a local function, a type with a primary constructor, or a union, the `>` of a type parameter list, an operator's token, a conversion operator's type, the `delegate` of an anonymous method, the `extension` keyword, and a lambda's explicit return type.
- **Inside a declaration's type** (FMT-UNSUP-024, new): between two tokens of the type of a declaration of the first list, of a parameter of every parameter list, of a lambda's explicit return type, and of a conversion operator's type, and between two tokens of the name of an explicit interface specifier, nested types included — such as inside a type argument list or a tuple type.

Every formatting entry point refuses an input that holds one of them, returns it unchanged, and reports it with a reason and the location of the first comment, directive, or disabled text in that place; the CLI leaves the file unchanged and reports it; every code fix whose formatted node holds one is withheld (SHARED-FIX-010), its diagnostic staying.

A comment inside a variable declaration was already refused (FMT-UNSUP-004), and a directive inside a field declaration with several declarators (FMT-UNSUP-010); those keep their reasons. New for variable declarations is a directive or disabled text between the type and the name, or inside the type, of a local or of a field with one declarator. A region directive in one of these places was already refused as one inside a member (FMT-UNSUP-023); it now gives the reason of the place.

FMT-BREAK-056, FMT-BREAK-057, and FMT-BREAK-045 no longer keep a comment in their gaps, and FMT-BREAK-011 refuses one in front of a parameter list's opening parenthesis or bracket: the joins never meet one where the input holds the declaration. An input that holds a parameter list without the token in front of it, as the input of RH5107's and RH5109's fixes does, does not hold the shape (FMT-UNSUP-003), and the join still refuses a comment there (*Checked and kept*). FMT-BREAK-058 no longer names a comment in front of an indexer's `[` as one that does not keep the list from being joined. The examples of FMT-BREAK-024, FMT-INDENT-015, FMT-INDENT-034, RH5419, RH5110, and FMT-UNSUP-014 that used one of these places as their vehicle use another one.

Not refused: a comment above a declaration or behind its line, between a parameter's type and its name, between a declaration's name and its type parameter list, behind the `(` of a parameter list, in front of the `(` of a lambda that is the lambda's first token, behind a lambda's attribute list, inside a type inside an expression, a base type, a constraint's type, or the type of a type or recursive pattern, a nameless `catch` declaration, or a using alias.

No analyzer rule is added or changed, and no rule page changes.

## Why

thoenissen/Reihitsu#2122 carries the maintainer's answer from the run of [accessor-list-wrapped-declaration.md](accessor-list-wrapped-declaration.md): a comment between a declaration's type and its name, as in `public int // c⏎Q`, is not supported at that position, and the shape is declared in a change of its own. In this change's run the maintainer was asked how far the shape reaches and answered that every place asked about is declared: directives and disabled text with comments, every declaration kind of FMT-BREAK-056, a comment inside a declaration's type and between an indexer's `this` and its `[`, and a comment behind the keyword of a declaration head. The maintainer's reason: these comments keep the source from being formatted properly, and they are places for comments that are not wanted.

On `main` the line-break phase joins a declaration's type and its name (FMT-BREAK-056) and the keyword of a declaration head and the token behind it (FMT-BREAK-057), but refuses to join across a comment, a directive, or disabled text (FMT-BREAK-001). The name then stays below its type on a continuation line (FMT-INDENT-034), and a declaration's head is the one place left where the formatter keeps it split. [declaration-head-joins.md](declaration-head-joins.md) recorded the earlier answer to keep these comments; this change replaces it for the places above. With comments, directives, and disabled text refused in the two joined gaps, the joins lose their refusal (*Special cases*). A comment inside a declaration's type lets no special case go: the guards that keep such a line serve the same lists in types the change does not declare. The maintainer declared it anyway.

Asked how far the declared places reach, the maintainer answered the second batch of this run: directives and disabled text inside a declaration's type and between `this` and `[` are refused with comments; a parameter's type, a lambda's return type, and a conversion operator's type count as a declaration's type, because these places cannot be formatted sensibly, while a type inside an expression stays formatted; the name of an explicit interface specifier is declared with the type; and the gap in front of the `(` of a parameter list is declared in this change, because such code should not be written at all and rules (RH5035) report it. With that gap and the gap in front of an indexer's `[` refused, the join of a parameter list's opening parenthesis or bracket onto its declaration loses its refusal too (*Special cases*).

## Visible output changes

Every *before* below is the output of `main` at dc12bb4 — the production code of this run's branch at 5f9acaa — produced with `scripts/format.sh` for the formatter and with `scripts/apply-fix.sh` for the code fixes. The final newline that the formatter removes is left out. The CLI's line has the form it prints today for the other unsupported shapes.

### 1. A comment or directive between a declaration's type and its name refuses the file

Input — the issue's example:

```csharp
class C
{
    public int // c
        Q
    {
        get;
        set;
    } =
        5;
}
```

Before: the accessor list and the initializer join the name's line, and the name stays below its type.

```csharp
class C
{
    public int // c
        Q { get; set; } = 5;
}
```

After: the file is unchanged, and the CLI reports `error: <path>(3,16): unsupported syntax: a comment or directive between a declaration's type and its name. The file was left unchanged.`

Input — directives and disabled text, in a property and in a local:

```csharp
class C
{
    public int
#if X
        // x
#endif
        P { get; set; }

    void M()
    {
        int
#if X
#endif
            x = 1;
    }
}
```

Before: unchanged; the line breaks around the directives are kept.

After: unchanged, and the CLI reports `error: <path>(4,1): unsupported syntax: a comment or directive between a declaration's type and its name. The file was left unchanged.`

Input — a comment on one line:

```csharp
class C
{
    public int /* c */ P { get; set; }
}
```

Before: unchanged.

After: unchanged, and the CLI reports `error: <path>(3,16): unsupported syntax: a comment or directive between a declaration's type and its name. The file was left unchanged.`

Input — the other declaration kinds; each place is refused on its own:

```csharp
using System;
using System.Linq;

class C
{
    public int // c
        Get()
    {
        return 1;
    }

    int // c
        this[int i] => i;

    void M(int[] xs, object o)
    {
        foreach (var // c
            z in xs)
        {
        }

        try
        {
        }
        catch (Exception // c
            e)
        {
        }

        if (o is int // c
            i)
        {
        }

        N(out int /* c */ w);
        var q = from int // c
                    y in xs
                select y;
    }

    void N(out int a) => a = 1;
}
```

Before:

```csharp
using System;
using System.Linq;

class C
{
    public int // c
        Get()
    {
        return 1;
    }

    int // c
        this[int i] => i;

    void M(int[] xs, object o)
    {
        foreach (var // c
            z in xs)
        {
        }

        try
        {
        }
        catch (Exception // c
            e)
        {
        }

        if (o is int // c
            i)
        {
        }

        N(out int /* c */ w);

        var q = from int // c
            y in xs
                select y;
    }

    void N(out int a)
    {
        a = 1;
    }
}
```

After: the input unchanged, and the CLI reports `error: <path>(6,16): unsupported syntax: a comment or directive between a declaration's type and its name. The file was left unchanged.`

### 2. A comment or directive behind the keyword of a declaration head refuses the file

Input:

```csharp
using System;

class C
{
    public static C operator // c
        -(C a) => a;

    public static implicit /* c */ operator int(C c) => 0;

    public event
#if X
#endif
        Action E;
}

delegate // c
    int D();
```

Before:

```csharp
using System;

class C
{
    public static C operator // c
        -(C a)
    {
        return a;
    }

    public static implicit /* c */ operator int(C c)
    {
        return 0;
    }

    public event
#if X
#endif
        Action E;
}

delegate // c
    int D();
```

After: the input unchanged, and the CLI reports `error: <path>(5,30): unsupported syntax: a comment or directive behind delegate, event, implicit, explicit, operator, or checked in a declaration. The file was left unchanged.`

### 3. A comment or directive inside a declaration's type, or between `this` and `[`, refuses the file

Input:

```csharp
using System.Collections.Generic;

class C
{
    public List<int // c
        > T { get; set; }

    public (int, // c
        int) U { get; set; }

    int this /* c */
        [byte a] => a;
}
```

Before:

```csharp
using System.Collections.Generic;

class C
{
    public List<int // c
                > T { get; set; }

    public (int, // c
            int) U { get; set; }

    int this /* c */
        [byte a] => a;
}
```

After: the input unchanged, and the CLI reports `error: <path>(5,21): unsupported syntax: a comment or directive inside a declaration's type. The file was left unchanged.` Without the two properties, the indexer alone is refused with `error: <path>(5,14): unsupported syntax: a comment or directive between this and the [ of an indexer. The file was left unchanged.`

### 4. A comment or directive inside a parameter's type, a lambda's return type, a conversion operator's type, or an explicit interface specifier's name refuses the file

Input:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(List<int // c
        > a)
    {
        Func<List<int>> f = List<int // c
            > () => null;
    }

    public static implicit operator List<int // c
        >(C c) => null;
}
```

Before:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(List<int // c
                > a)
    {
        Func<List<int>> f = List<int // c
                                 > () => null;
    }

    public static implicit operator List<int // c
                                         >(C c)
    {
        return null;
    }
}
```

After: the input unchanged, and the CLI reports `error: <path>(6,21): unsupported syntax: a comment or directive inside a declaration's type. The file was left unchanged.`

Input:

```csharp
using System.Collections.Generic;

class C : IComparer<string>
{
    int IComparer<string // c
        >.Compare(string a, string b) => 0;
}
```

Before:

```csharp
using System.Collections.Generic;

class C : IComparer<string>
{
    int IComparer<string // c
                  >.Compare(string a, string b)
    {
        return 0;
    }
}
```

After: the input unchanged, and the CLI reports `error: <path>(5,26): unsupported syntax: a comment or directive inside a declaration's type. The file was left unchanged.`

### 5. A comment or directive in front of the `(` of a parameter list refuses the file

Input — a constructor, a method, a conversion operator, a local function, an anonymous method, a lambda with a return type, a delegate, and a record:

```csharp
using System;

class C
{
    C /* c */ (int a)
    {
    }

    int Get // c
        (int a) => a;

    public static implicit operator int /* c */ (C c) => 0;

    void M()
    {
        int Local /* c */ (int b) => b;
        Func<int, int> f = delegate /* c */ (int x) { return x; };
        Func<int, int> g = int // c
            (int x) => x;
    }
}

delegate int D /* c */ (int a);

record R /* c */ (int A);
```

Before:

```csharp
using System;

class C
{
    C /* c */ (int a)
    {
    }

    int Get // c
        (int a)
    {
        return a;
    }

    public static implicit operator int /* c */ (C c)
    {
        return 0;
    }

    void M()
    {
        int Local /* c */ (int b)
        {
            return b;
        }

        Func<int, int> f = delegate /* c */ (int x)
                           {
                               return x;
                           };
        Func<int, int> g = int // c
            (int x) => x;
    }
}

delegate int D /* c */ (int a);

record R /* c */ (int A);
```

After: the input unchanged, and the CLI reports `error: <path>(5,7): unsupported syntax: a comment or directive in front of the ( of a parameter list. The file was left unchanged.`

### 6. A region directive in one of these places gives the place's reason

Inputs:

```csharp
using System.Collections.Generic;

class C
{
    public List<
#region Element
        int
#endregion
        > P { get; set; }
}
```

```csharp
class C
{
    public int
#region Name
#endregion
        P { get; set; }
}
```

Before: both refused, with `error: <path>(6,1): unsupported syntax: a region directive inside a member. The file was left unchanged.` and `error: <path>(4,1): unsupported syntax: a region directive inside a member. The file was left unchanged.`

After: both still refused, with the reasons of the new places: `error: <path>(6,1): unsupported syntax: a comment or directive inside a declaration's type. The file was left unchanged.` and `error: <path>(4,1): unsupported syntax: a comment or directive between a declaration's type and its name. The file was left unchanged.` The region shape is listed after every other one (FMT-UNSUP-023).

### 7. Neighbours that stay formatted

A comment in front of a declaration, behind its line, inside a base type and a constraint's type, between a parameter's type and its name, in front of the `(` of a lambda that is the lambda's first token, inside the type of an object creation, a `typeof`, and a cast, and behind the `(` of a parameter list:

```csharp
using System;
using System.Collections.Generic;

class C : List<int /* c1 */>
{
    // c2
    public int P { get; set; } // c3

    void M<T>(int /* c4 */ a, Func<int, int> f)
        where T : IComparable<int /* c5 */>
    {
        Use(/* c6 */(int x) => x);

        var b = new List<int /* c7 */>();
        var t = typeof(List<int /* c8 */>);
        var d = (List<int /* c9 */>)null;
    }

    void N(/* c10 */int a)
    {
    }

    void Use(Func<int, int> f)
    {
    }
}
```

Before and after: unchanged.

A comment behind a lambda's attribute list, in front of its `(`, stays formatted as today (maintainer, batch 3, answer A):

```csharp
using System;

class A : Attribute;

class C
{
    void M()
    {
        Func<int, int> g = [A] /* c */ (int x) => x;
    }
}
```

Before and after: the code behind the attribute list starts a line of its own, as it does without the comment and behind the attribute list of a lambda with a return type or a modifier.

```csharp
using System;

class A : Attribute;

class C
{
    void M()
    {
        Func<int, int> g = [A] /* c */
            (int x) => x;
    }
}
```

### 8. Code fixes that format a node holding the shape are withheld

Their diagnostics stay (SHARED-FIX-010).

RH5111 (`Assignments must have proper line breaks`), on the issue's example in change 1. Before: the fix is offered and gives the formatter's output shown there. After: no fix offered.

RH5419 (`Expression style get-only indexers should be single lined`), input:

```csharp
class C
{
    int this /* c */ [sbyte a,
                      sbyte b] => a;
}
```

Before: the fix is offered and gives

```csharp
class C
{
    int this /* c */ [sbyte a, sbyte b] => a;
}
```

After: no fix offered (RH5419-004).

RH3202 (`Expression style methods should not be used`), input:

```csharp
class C
{
    int // c
        Get() => 1;
}
```

Before: the fix is offered and gives

```csharp
class C
{
    int // c
        Get()
    {
        return 1;
    }
}
```

After: no fix offered.

RH5110 (`Generic type constraints should be on their own line with proper indentation`), input:

```csharp
class C
{
    void /* d */ M<U>() where U : struct
    {
    }
}
```

Before: the fix is offered and gives

```csharp
class C
{
    void /* d */ M<U>()
        where U : struct
    {
    }
}
```

After: no fix offered.

RH7101 (`Do not combine fields`), input:

```csharp
class C
{
    private int _a, _b;

    int // c
        Get()
    {
        return _a + _b;
    }
}
```

Before: the fix is offered and splits the field into `private int _a;` and `private int _b;`. After: no fix offered; the fix formats the whole type, so the shape anywhere in the type withholds it.

RH2001 (`Private auto-implemented properties should not be used`), input:

```csharp
using System.Collections.Generic;

class C
{
    private List<
#if X
#endif
        int> Value { get; set; }
}
```

Before: the fix is offered and gives `int> _value;` in place of `int> Value { get; set; }`. After: no fix offered; the field the fix builds holds the directive inside its type. For a comment between a property's type and its name, or inside its type, RH2001 was withheld already (RH2001-007, and FMT-UNSUP-004 for the field it builds), and that does not change.

RH3202 (`Expression style methods should not be used`), inputs:

```csharp
class C
{
    int Get /* c */ (int a) => a;
}
```

```csharp
using System.Collections.Generic;

class C
{
    int Count(List<int /* c */> a) => a.Count;
}
```

Before: the fix is offered on both and converts the expression body into a block (`int Get /* c */ (int a)⏎{⏎return a;⏎}`, `int Count(List<int /* c */> a)⏎{⏎return a.Count;⏎}`). After: no fix offered on either. A fix that formats only a parameter list, such as RH5107's and RH5109's, keeps its fix for a comment behind the token in front of the list's `(`, on that token's line, which its input does not hold (FMT-UNSUP-003). For a comment or a directive inside a parameter's type nothing changes for these two fixes: each already withholds its fix for a comment or a directive anywhere inside the list (RH5107-004, RH5109-004).

The same holds for every other fix that formats through the formatter, wherever the node it formats holds the shape. No rule page changes: the rules lose their fix only for the refused shape, which `documentation/rules/general-notes.md` covers ("A diagnostic without a code fix").

## Special cases

### Deleted

- **The join's refusal in the gaps of a declaration's head** — `ContinuationJoinRewriter.IsJoinedGap` joins `JoinedGap.DeclarationTypeName` and `JoinedGap.DeclarationHeadKeyword` only when `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` finds no comment, directive, or disabled text in the gap. No such gap reaches the phase any more: both tokens of the gap belong to the declaration, so a node-level input either holds both and the precheck sees the shape, or the gap's token in front lies outside it and the gap is not joined (FMT-UNSUP-003).
- **The spec text that kept a comment there** — FMT-BREAK-056's, FMT-BREAK-057's, and FMT-BREAK-045's paragraphs on a comment in the gap, FMT-BREAK-045's example of a comment that keeps the line break, FMT-BREAK-056's example of a comment that keeps the name on a continuation line, and FMT-BREAK-058's sentence that a comment in front of an indexer's `[` does not keep the list from being joined.
- **The join's refusal in front of a parameter list's opener** — `LineBreakListRewriter.CollapseOwnedOpenParenToDeclarationLine` joins the `(` of a parameter list, or the `[` of an indexer's, onto the declaration's token in front of it only when `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` finds no comment, directive, or disabled text in the gap. Its callers pass the owner — a method, a constructor, a finalizer, an operator, a conversion operator, a delegate, a local function, an indexer, an anonymous method, a type with a primary constructor, a union, an extension block, or a lambda with a return type — which holds both tokens of the gap, so the precheck refuses every input in which the join would meet one.

### Checked and kept

- **`LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` in the `JoinedGap.StatementSemicolon` arm** — a directive or disabled text in front of a statement's `;` stays supported (FMT-UNSUP-017), and the join still refuses it.
- **The refusal in `LineBreakListRewriter.CollapseOpenParenToDeclarationLine`** — the parameter-list visit joins the `(` onto the token in front of it also when its input holds the parameter list without that token, as the node-level input of RH5107's and RH5109's fixes does; such an input does not hold the shape (FMT-UNSUP-003), so the refusal still serves it.
- **The guards that keep a comment's line inside a type argument list or a tuple type** — `ListElementInteriorJoinRewriter.CanJoin`, the refusal of FMT-BREAK-014 to join a first element across a comment, the alignment of FMT-INDENT-015, and the continuation line of FMT-INDENT-034. They serve the same lists in a type inside an expression, a base type, and a constraint's type, which are not declared.
- **FMT-BREAK-024's qualifier "a declaration that stays over several lines"** — it also serves an indexer whose parameter list a comment keeps wrapped and a declaration that a multi-line literal or comment spans. Only its example of a comment between the type and the name changes.
- **RH5419's measurement whether the indexer would still span several lines (RH5419-004)** — every comment, directive, and disabled text in front of the `[` is refused now, but the measurement also serves a parameter list and an expression the formatter keeps wrapped.
- **RH2001's check that the field keeps every comment and directive (RH2001-007)** — it serves every place whose trivia the field does not carry, the accessor list among them.
- **`DeclaredNameSpacingRule`** — it writes the space between a type and its name and reads no trivia.

## Decisions

### Declare the gap between a declaration's type and its name (maintainer, run of thoenissen/Reihitsu#1830)

Shown the RH5111 result on the issue's example, the maintainer answered that a comment between a declaration's type and its name is not supported at that position, and chose to declare it in a change of its own (recorded in [accessor-list-wrapped-declaration.md](accessor-list-wrapped-declaration.md), *Decisions*). This change is that declaration.

### Directives and disabled text with comments (maintainer, batch 1, answer 1A)

A directive or disabled text between the type and the name is refused as a comment is. With comments alone, the join would keep its refusal for directives, and the shape would delete nothing.

### On one line too (lead, from the answered pattern)

`public int /* c */ P { get; set; }` is refused as well. The maintainer's answer names the position, with no condition on line breaks, as for every other gap of FMT-UNSUP-017.

### Every declaration kind of FMT-BREAK-056 (maintainer, batch 1, answer 2A)

The maintainer was shown the complete list — property, indexer, event with accessors, method, local function, delegate, operator, variable declaration, `foreach` variable, `catch` variable, `out` or deconstruction declaration, type or `var` pattern with a name, and typed `from` or `join` variable — and chose all of it. The gap between a parameter's or a tuple element's type and its name, which is not in it, stays supported.

### A comment inside a declaration's type and between `this` and `[` (maintainer, batch 1, answer 3B)

Both are declared in this change. The maintainer was told that no special case had been found that these places would let go, and chose them on the reason above.

### Behind the keyword of a declaration head (maintainer, batch 1, answer 4B)

The gaps behind `delegate`, `event`, `implicit`, `explicit`, `operator`, and `checked` are declared in this change, with the gap behind the type, which the earlier answer in [declaration-head-joins.md](declaration-head-joins.md) had kept supported together with it.

### Directives and disabled text inside the type and between `this` and `[` (maintainer, batch 2, answer 1A)

A directive or disabled text inside a declaration's type and between an indexer's `this` and its `[` is refused as a comment is, as in every other declared place but in front of a statement's `;`.

### A parameter's type, a lambda's return type, and a conversion operator's type (maintainer, batch 2, answer 2B)

These types count as a declaration's type for FMT-UNSUP-024, with the reason that a comment there cannot be formatted sensibly. A type inside an expression stays formatted, as both options of the question showed; a lambda's parameters and return type count wherever the lambda stands. The answer names parameters without a condition, so the parameters of every parameter list count, an anonymous method's and a lambda's among them. The gap between a parameter's type and its name stays supported (batch 1, 2A). The other types no answer names — a base type, a constraint's type, the type of a type or recursive pattern, of a nameless `catch` declaration, and of a using alias — stay formatted: they are unchanged, and declaring them would delete nothing.

### The name of an explicit interface specifier (maintainer, batch 2, answer 3B)

A comment inside the name of an explicit interface specifier (`IComparer<string // c⏎>.Compare`) is declared with the type, under FMT-UNSUP-024 and its reason. The gaps next to the `.` of that name are FMT-UNSUP-017's already.

### In front of the `(` of a parameter list (maintainer, batch 2, answer 4B)

A comment, a directive, or disabled text between a declaration's token and the `(` of its parameter list is declared in this change, with the reason `a comment or directive in front of the ( of a parameter list`: such code should not be written at all, and RH5035 reports it. The maintainer was shown constructors, methods, local functions, delegates, operators, records, and lambdas with a return type as the owners of that gap. The other owners of the same join — a finalizer, a conversion operator, a class, a struct, or an interface with a primary constructor, a union, an extension block, and an anonymous method — follow the answered pattern: the answer's place is "in front of the ( of a parameter list", RH5035 reports a comment there for each of them, and the join's refusal goes only when every owner is declared. The gap in front of the `(` of a lambda that is the lambda's first token is not this place: the code around the lambda owns it, and RH5035 reports no comment there.

### Not behind a lambda's attribute list (maintainer, batch 3, answer A)

The gap between a lambda's attribute list and its `(` (`[A] /* c */ (int x) => x`) is not declared, and a comment there stays formatted as today. RH5035 reports such a comment, but no join of the line-break phase owns the gap: behind an attribute list that does not stay on the lambda's line (FMT-BREAK-027 keeps only a `param:` or `typevar:` list there), the code starts a line of its own with or without the comment, as behind the attribute list of a lambda with a return type or a modifier and behind a declaration's attribute list, which stay supported. The comment changes nothing about the layout, and declaring it would delete no special case. An earlier draft declared the gap from answer 4B's pattern, on the premise that the comment keeps the parameter list off the attribute list's line; that premise was measured false, and the maintainer chose to leave the gap supported.

### The reason texts and the region shape (maintainer, batch 2, answer 5A)

The maintainer accepted the reason texts as proposed: `a comment or directive between a declaration's type and its name`, `a comment or directive behind delegate, event, implicit, explicit, operator, or checked in a declaration`, `a comment or directive between this and the [ of an indexer`, `a comment or directive in front of the ( of a parameter list`, and `a comment or directive inside a declaration's type`, the last also for a parameter's type, a lambda's return type, a conversion operator's type, and an explicit interface specifier's name. A region directive in one of these places, refused today as one inside a member (FMT-UNSUP-023), gives the new place's reason, because the region shape is listed after every other (*Visible output changes*, 6).

### Rows of FMT-UNSUP-017, and one new requirement

The four gaps the line-break phase joins are rows of FMT-UNSUP-017, which lists every gap the phase joins and refuses, with a reason each. The inside of a declaration's type is no gap the phase joins, so it is a requirement of its own, FMT-UNSUP-024.

## Alternatives considered

- **Refuse comments only** — rejected by the maintainer (1A): the join would keep its refusal for directives.
- **Members and local functions only** — rejected by the maintainer (2A): the gap is the same in every declaration, and the statement-level kinds would keep the join's refusal.
- **Keep a comment inside the type and between `this` and `[` supported** — rejected by the maintainer (3B).
- **Declare the keyword gaps in a change of their own** — rejected by the maintainer (4B).
- **Only comments inside the type and between `this` and `[`** — rejected by the maintainer (batch 2, 1A).
- **Only the types of the declarations of FMT-BREAK-056** — rejected by the maintainer (batch 2, 2B): parameters, a lambda's return type, and a conversion operator's type count too.
- **Keep a comment inside an explicit interface specifier's name supported** — rejected by the maintainer (batch 2, 3B).
- **Declare the gap in front of a parameter list's `(` in a change of its own** — rejected by the maintainer (batch 2, 4B).
- **Declare the gap behind a lambda's attribute list**, with the reason of the gap in front of a parameter list's `(` or with a reason of its own for every lambda's attribute list — rejected by the maintainer (batch 3, A).
- **Fold the inside of the type into FMT-UNSUP-017** — rejected: FMT-UNSUP-017 lists gaps the line-break phase joins, and the inside of a type is many gaps that the phase decides as in every other type.
- **Delete FMT-BREAK-024's qualifier for a declaration that stays over several lines**, as the issue proposed — rejected: it also serves indexers and multi-line literals and comments.
