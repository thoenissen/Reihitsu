# A comment or directive in a declaration's head is unsupported

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-UNSUP-017 (three gaps added), FMT-UNSUP-024 (new), FMT-BREAK-056 (changed: a comment, a directive, or disabled text in the gap refuses the input), FMT-BREAK-057 (changed: the same), FMT-BREAK-011 (clarified), FMT-BREAK-058 (clarified: a comment in front of the `[` is refused), FMT-BREAK-024 (example only), FMT-INDENT-015 (example only), FMT-INDENT-034 (clarified; example only), RH5419-003 (example only), RH5419-004 (changed: a comment between `this` and `[` withholds the fix), RH5110-006 (example only), SHARED-FIX-010 (example text only) |
| Depends on | [A declaration's head joins its type and its name, and the keywords of a delegate, an event, and an operator head](declaration-head-joins.md), [An auto-accessor list joins the line a wrapped declaration ends on](accessor-list-wrapped-declaration.md), [Gaps no rule owned join their line, and a comment in them is unsupported](unowned-gap-joins.md) |

## What

The formatter declares the comments, directives, and disabled text in a declaration's head unsupported, in four places, each on a line of its own and on one line alike:

- **Between a declaration's type and its name** (FMT-UNSUP-017, a new row): behind the type of each declaration FMT-BREAK-056 joins to its name — a variable declaration, a property, an indexer, an event declared with an accessor list, a method, a local function, a delegate, an operator, a `foreach` loop variable, a `catch` variable, a declaration expression (`out int x`, a deconstruction), a declaration pattern, a `var` pattern, and a typed `from` or `join` variable. The list is complete: it is the list of FMT-BREAK-056. A parameter's and a tuple element's type and name are not in it.
- **Behind the keyword of a declaration head** (FMT-UNSUP-017, a new row): behind the `delegate`, `event`, `implicit`, `explicit`, `operator`, or `checked` keyword that FMT-BREAK-057 joins to the token behind it.
- **Between an indexer's `this` and its `[`** (FMT-UNSUP-017, a new row), the gap FMT-BREAK-011 joins.
- **Inside a declaration's type** (FMT-UNSUP-024, new): between two tokens of the type of a declaration of the first list, nested types included — such as inside a type argument list or a tuple type.

Every formatting entry point refuses an input that holds one of them, returns it unchanged, and reports it with a reason and the location of the first comment, directive, or disabled text in that place; the CLI leaves the file unchanged and reports it; every code fix whose formatted node holds one is withheld (SHARED-FIX-010), its diagnostic staying.

A comment inside a variable declaration was already refused (FMT-UNSUP-004), and a directive inside a field declaration with several declarators (FMT-UNSUP-010); those keep their reasons. New for variable declarations is a directive or disabled text between the type and the name, or inside the type, of a local or of a field with one declarator.

FMT-BREAK-056 and FMT-BREAK-057 no longer keep a comment in their gaps: the joins never meet one. FMT-BREAK-058 no longer names a comment in front of an indexer's `[` as one that does not keep the list from being joined. The examples of FMT-BREAK-024, FMT-INDENT-015, FMT-INDENT-034, RH5419, and RH5110 that used one of these places as their vehicle use another one.

Not refused: a comment above a declaration or behind its line, between a parameter's type and its name, inside a parameter's type or a type inside an expression, a base list, or a constraint, between a method's name and its parameter list, and behind the `delegate` of an anonymous method.

No analyzer rule is added or changed, and no rule page changes.

## Why

thoenissen/Reihitsu#2122 carries the maintainer's answer from the run of [accessor-list-wrapped-declaration.md](accessor-list-wrapped-declaration.md): a comment between a declaration's type and its name, as in `public int // c⏎Q`, is not supported at that position, and the shape is declared in a change of its own. In this change's run the maintainer was asked how far the shape reaches and answered that every place asked about is declared: directives and disabled text with comments, every declaration kind of FMT-BREAK-056, a comment inside a declaration's type and between an indexer's `this` and its `[`, and a comment behind the keyword of a declaration head. The maintainer's reason: these comments keep the source from being formatted properly, and they are places for comments that are not wanted.

On `main` the line-break phase joins a declaration's type and its name (FMT-BREAK-056) and the keyword of a declaration head and the token behind it (FMT-BREAK-057), but refuses to join across a comment, a directive, or disabled text (FMT-BREAK-001). The name then stays below its type on a continuation line (FMT-INDENT-034), and a declaration's head is the one place left where the formatter keeps it split. [declaration-head-joins.md](declaration-head-joins.md) recorded the earlier answer to keep these comments; this change replaces it for the four places above. With comments, directives, and disabled text refused in the two joined gaps, the joins lose their refusal (*Special cases*). A comment inside a declaration's type and between `this` and `[` lets no special case go: the guards that keep such a line serve the same lists and parameter lists in other places. The maintainer declared them anyway.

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

After: the file is unchanged, and the CLI reports `Error: <path>(3,16): unsupported syntax: a comment or directive between a declaration's type and its name. The file was left unchanged.`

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

After: unchanged, and the CLI reports `Error: <path>(4,1): unsupported syntax: a comment or directive between a declaration's type and its name. The file was left unchanged.`

Input — a comment on one line:

```csharp
class C
{
    public int /* c */ P { get; set; }
}
```

Before: unchanged.

After: unchanged, and the CLI reports `Error: <path>(3,16): unsupported syntax: a comment or directive between a declaration's type and its name. The file was left unchanged.`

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

After: the input unchanged, and the CLI reports `Error: <path>(6,16): unsupported syntax: a comment or directive between a declaration's type and its name. The file was left unchanged.`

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

After: the input unchanged, and the CLI reports `Error: <path>(5,30): unsupported syntax: a comment or directive behind delegate, event, implicit, explicit, operator, or checked in a declaration. The file was left unchanged.`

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

After: the input unchanged, and the CLI reports `Error: <path>(5,21): unsupported syntax: a comment or directive inside a declaration's type. The file was left unchanged.` Without the two properties, the indexer alone is refused with `Error: <path>(5,14): unsupported syntax: a comment or directive between this and the [ of an indexer. The file was left unchanged.`

### 4. Neighbours that stay formatted

A comment in front of a declaration, behind its line, between a method's name and its parameter list, between a parameter's type and its name, and behind the `delegate` of an anonymous method:

```csharp
using System;

class C
{
    // c1
    public int P { get; set; } // c2

    int Get /* c3 */ (int a) => a;

    void M(int /* c4 */ a, Func<int, int> f)
    {
        f = delegate /* c5 */ (int x) { return x; };
    }
}
```

Before and after:

```csharp
using System;

class C
{
    // c1
    public int P { get; set; } // c2

    int Get /* c3 */ (int a)
    {
        return a;
    }

    void M(int /* c4 */ a, Func<int, int> f)
    {
        f = delegate /* c5 */ (int x)
            {
                return x;
            };
    }
}
```

A comment inside the type of a parameter, of an object creation, of a `typeof`, and of a cast:

```csharp
using System.Collections.Generic;

class C
{
    void M(List<int /* c1 */> a)
    {
        var b = new List<int /* c2 */>();
        var t = typeof(List<int /* c3 */>);
        var d = (List<int /* c4 */>)null;
    }
}
```

Before and after: unchanged.

### 5. Code fixes that format a node holding the shape are withheld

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

The same holds for every other fix that formats through the formatter, wherever the node it formats holds the shape. No rule page changes: the rules lose their fix only for the refused shape, which `documentation/rules/general-notes.md` covers ("A diagnostic without a code fix").

## Special cases

### Deleted

- **The join's refusal in the gaps of a declaration's head** — `ContinuationJoinRewriter.IsJoinedGap` joins `JoinedGap.DeclarationTypeName` and `JoinedGap.DeclarationHeadKeyword` only when `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` finds no comment, directive, or disabled text in the gap. No such gap reaches the phase any more: both tokens of the gap belong to the declaration, so a node-level input either holds both and the precheck sees the shape, or the gap's token in front lies outside it and the gap is not joined (FMT-UNSUP-003).
- **The spec text that kept a comment there** — FMT-BREAK-056's and FMT-BREAK-057's paragraphs on a comment in the gap, FMT-BREAK-056's example of a comment that keeps the name on a continuation line, and FMT-BREAK-058's sentence that a comment in front of an indexer's `[` does not keep the list from being joined.

### Checked and kept

- **`LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` in the `JoinedGap.StatementSemicolon` arm** — a directive or disabled text in front of a statement's `;` stays supported (FMT-UNSUP-017), and the join still refuses it.
- **The refusal in `LineBreakListRewriter.CollapseOwnedOpenParenToDeclarationLine` and `CollapseOpenParenToDeclarationLine`** — it serves every parameter list's opening parenthesis or bracket: methods, constructors, operators, delegates, local functions, records, and lambdas with a return type. Only the indexer's `[` is declared, so the refusal stays.
- **The guards that keep a comment's line inside a type argument list or a tuple type** — `ListElementInteriorJoinRewriter.CanJoin`, the refusal of FMT-BREAK-014 to join a first element across a comment, the alignment of FMT-INDENT-015, and the continuation line of FMT-INDENT-034. They serve the same lists in a parameter's type, in an expression, and in a base list, which are not declared.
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

The maintainer was shown the complete list — property, indexer, event with accessors, method, local function, delegate, operator, variable declaration, `foreach` variable, `catch` variable, `out` or deconstruction declaration, type or `var` pattern with a name, and typed `from` or `join` variable — and chose all of it. Parameters and tuple elements, which are not in it, stay supported.

### A comment inside a declaration's type and between `this` and `[` (maintainer, batch 1, answer 3B)

Both are declared in this change. The maintainer was told that no special case had been found that these places would let go, and chose them on the reason above. Directives and disabled text in these places, the declarations whose type counts, and the neighbouring gap in front of a method's parameter list are asked as output questions of this run; the draft follows the recommended answers: directives and disabled text with comments, the declarations of FMT-BREAK-056 only, and the method's parameter list not declared here.

### Behind the keyword of a declaration head (maintainer, batch 1, answer 4B)

The gaps behind `delegate`, `event`, `implicit`, `explicit`, `operator`, and `checked` are declared in this change, with the gap behind the type, which the earlier answer in [declaration-head-joins.md](declaration-head-joins.md) had kept supported together with it.

### Rows of FMT-UNSUP-017, and one new requirement

The three gaps the line-break phase joins are rows of FMT-UNSUP-017, which lists every gap the phase joins and refuses, with a reason each. The inside of a declaration's type is no gap the phase joins, so it is a requirement of its own, FMT-UNSUP-024.

### The reasons name the places

The four reasons follow the form of the others, which name the place of the comment: `a comment or directive between a declaration's type and its name`, `a comment or directive behind delegate, event, implicit, explicit, operator, or checked in a declaration`, `a comment or directive between this and the [ of an indexer`, and `a comment or directive inside a declaration's type`.

## Alternatives considered

- **Refuse comments only** — rejected by the maintainer (1A): the join would keep its refusal for directives.
- **Members and local functions only** — rejected by the maintainer (2A): the gap is the same in every declaration, and the statement-level kinds would keep the join's refusal.
- **Keep a comment inside the type and between `this` and `[` supported** — rejected by the maintainer (3B).
- **Declare the keyword gaps in a change of their own** — rejected by the maintainer (4B).
- **Fold the inside of the type into FMT-UNSUP-017** — rejected: FMT-UNSUP-017 lists gaps the line-break phase joins, and the inside of a type is many gaps that the phase decides as in every other type.
- **Delete FMT-BREAK-024's qualifier for a declaration that stays over several lines**, as the issue proposed — rejected: it also serves indexers and multi-line literals and comments.
