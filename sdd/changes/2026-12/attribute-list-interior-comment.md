# An attribute list with a comment or directive between its brackets is placed like every other list

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-069 (new: a comment, a directive, or disabled text between an attribute list's brackets does not change its placement), FMT-BREAK-027 (changed: the placement the requirement left unspecified for such a list is decided, by FMT-BREAK-069), SHARED-ATTR-029 (new: such trivia does not withhold the placement fix), SHARED-ATTR-011 (retired: the placement fix was withheld for such a list), RH5505-004, RH5507-004, RH5509-004, RH5511-004, RH5513-005, RH5515-004, RH5517-004, RH5519-004, RH5521-004, RH5525-004, RH5527-004, RH5530-005 (changed: a comment or directive inside the list no longer withholds the fix), RH5501-004, RH5503-004, RH5523-004 (retired: nothing they withheld the fix for is left), RH5501-003, RH5503-003, RH5505-003, RH5507-003, RH5509-003, RH5511-003, RH5513-004, RH5515-003, RH5517-003, RH5519-003, RH5521-003, RH5523-003, RH5525-003, RH5527-003, RH5530-004 (example added), RH5401-003 (example changed) |
| Depends on | [A `param:` or `typevar:` list on a declaration is laid out like every other list](param-typevar-lists-on-declarations.md) |

## What

**Formatter** (FMT-BREAK-069, FMT-BREAK-027). An attribute list that holds a comment, a directive, or disabled text between its brackets — in the trivia between two of its tokens, from its `[` through its `]`, inside an attribute's argument list as well — is placed like every other list of its owner, in both directions. On a declaration, the declaration starts its own line behind the list; behind a list of a parameter, a type parameter, or a lambda, the token behind it is joined onto the line of the list's `]`; on the compilation unit, a file attribute list behind such a list starts its own line, as FMT-BREAK-064 already requires behind every file attribute list. A list that the trivia keeps over several lines is placed by the line of its `]`. Only the gap behind the `]` changes; the trivia between the brackets stays between the same two tokens. A field or an event field with a comment between its brackets stays refused as unsupported (FMT-UNSUP-004), so the formatter leaves it as written; with only a directive or disabled text there, its list is placed like the others. Before, the line-break phase left such a list where it was written, and FMT-BREAK-027 left its placement unspecified.

**Placement fixes** (SHARED-ATTR-029, SHARED-ATTR-011). The fixes of the attribute placement rules are offered for such a list, as for any other, and rewrite only the gap behind its `]`. Before, they were withheld for it, and the diagnostic stayed without a fix. The rules report what they reported before; only the fix changes. The list-shape fixes, which rewrite the inside of a list, stay withheld for it (SHARED-ATTR-019, SHARED-ATTR-020).

**Fixes that format a declaration with its attribute lists.** A code fix that formats a declaration through the formatter, its attribute lists included, now places such a list as the formatter places it: RH5401, RH5419, RH5408, the empty-type fixes RH5412, RH5413, RH5414, RH5415, RH5416, and RH5418, and RH5111, which formats an enum member with its enum as context. Their specs already say that they lay the lists out as FMT-BREAK-027 does; only RH5401's example shows such a list, and it changes.

## Why

The formatter left such a list on the line of what follows it, while every placement rule reported that output and offered no fix, so `reihitsu-format` output was not clean for the attribute placement rules and the diagnostic could only be cleared by hand. The maintainer decided that such a list is placed like every other list. The comment or directive stays inside the brackets, so placing the list changes nothing the author wrote between them; with the formatter giving that layout, the reason the fix was withheld — only the author could tell whether the new layout reads right — no longer holds, and the fix writes what the formatter writes.

## Visible output changes

Each *before* is today's output, from `scripts/format.sh` or `scripts/apply-fix.sh`; each *after* was checked on the change applied to a copy of the repository outside the branch. Every formatter output is stable on a second pass, and the attribute placement rules report nothing on it. The one input that keeps a diagnostic is a field or an event field with a comment between its brackets: the formatter refuses the file (FMT-UNSUP-004), as before, and only the RH5517 or RH5519 fix places its list.

### 1 · Formatter — such a list on a declaration, a parameter, a lambda, and an accessor

The input compiles.

```csharp
// input
using System;

class A : Attribute;

class C
{
    public int Value { [A /* c */] get; set; }

    [A /* c */] void M()
    {
    }

    void N([A /* c */]
        int a, int b)
    {
        Func<int, int> f = [A /* c */]
            (int x) => x;
    }

    [A
#if DEBUG
    , Obsolete
#endif
    ] void O()
    {
    }
}
```

```csharp
// before — RH5530 reports the list of get, RH5513 the lists of M and O, RH5523 the list of a; none offers a fix
using System;

class A : Attribute;

class C
{
    public int Value
    {
        [A /* c */] get;
        set;
    }

    [A /* c */] void M()
    {
    }

    void N([A /* c */]
           int a,
           int b)
    {
        Func<int, int> f = [A /* c */]
            (int x) => x;
    }

    [A
#if DEBUG
    , Obsolete
#endif
     ] void O()
    {
    }
}
```

```csharp
// after — no placement rule reports it
using System;

class A : Attribute;

class C
{
    public int Value
    {
        [A /* c */]
        get;
        set;
    }

    [A /* c */]
    void M()
    {
    }

    void N([A /* c */] int a, int b)
    {
        Func<int, int> f = [A /* c */] (int x) => x;
    }

    [A
#if DEBUG
    , Obsolete
#endif
     ]
    void O()
    {
    }
}
```

### 2 · Formatter — a line comment in front of the `]`, a comment in an argument, a list the split leaves whole, and both sides of the boundary

The input compiles once `A`, with an optional `int` parameter, and `B` are declared as attribute classes, as FMT-BREAK-069's example declares them. `Q` and `R` hold their comment outside the brackets and are unchanged; they are shown as the other side of the boundary.

```csharp
// input
class C
{
    [A // c
    ] void M()
    {
    }

    [A(1 /* c */)] void N()
    {
    }

    [A /* c */, B] void O()
    {
    }

    void P([A // c
        ]
        int a)
    {
    }

    /* c */ [A] void Q()
    {
    }

    [A] /* c */ void R()
    {
    }
}
```

```csharp
// before
class C
{
    [A // c
     ] void M()
    {
    }

    [A(1 /* c */)] void N()
    {
    }

    [A /* c */, B] void O()
    {
    }

    void P([A // c
            ]
           int a)
    {
    }

    /* c */ [A]
    void Q()
    {
    }

    [A] /* c */
    void R()
    {
    }
}
```

```csharp
// after
class C
{
    [A // c
     ]
    void M()
    {
    }

    [A(1 /* c */)]
    void N()
    {
    }

    [A /* c */, B]
    void O()
    {
    }

    void P([A // c
            ] int a)
    {
    }

    /* c */ [A]
    void Q()
    {
    }

    [A] /* c */
    void R()
    {
    }
}
```

The list of `O` holds two attributes; the one-attribute-per-list rule (RH5514) reports it before and after, with no fix, because a comment between its brackets keeps the formatter from splitting it (FMT-STRUCT-028).

### 3 · Placement fixes — offered for such a list

The rules are, and the list is complete: RH5501, RH5503, RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, RH5527, and RH5530, which put the token behind the list on the next line, and RH5523, which joins it onto the list's line. Each was checked on its spec's example.

```csharp
// input — RH5513 reports each list
class C
{
    [A /* c */] void M()
    {
    }

    [A // c
    ] void N()
    {
    }

    [A
#if DEBUG
    , B
#endif
    ] void O()
    {
    }
}
```

Before: no fix offered.

```csharp
// after
class C
{
    [A /* c */]
    void M()
    {
    }

    [A // c
    ]
    void N()
    {
    }

    [A
#if DEBUG
    , B
#endif
    ]
    void O()
    {
    }
}
```

```csharp
// input — RH5523 reports each list
class C
{
    void M([A /* c */]
           int a,
           [B // c
           ]
           int b)
    {
    }
}
```

Before: no fix offered.

```csharp
// after
class C
{
    void M([A /* c */] int a,
           [B // c
           ] int b)
    {
    }
}
```

### 4 · Fixes that format the declaration through the formatter

These fixes format a declaration together with its attribute lists, so the list now starts its own line in their result. Checked: RH5401, RH5419, RH5408, RH5412, and RH5111; RH5413, RH5414, RH5415, RH5416, and RH5418 share RH5412's fix. Checked and unchanged, because they format only the body or keep the header as written: RH3202, RH3203, RH3208, RH5110, and RH5404. The list names the fixes checked; it is not claimed complete beyond them.

```csharp
// input — RH5401, RH5419, RH5408, and RH5412 each report one declaration
using System;

class A : Attribute;

class C
{
    [A /* c */] int U
        => 1;

    [A /* c */] int this[int a]
        => a;

    [A /* c */] int P
    {
        get;
        set;
    }
}

[A /* c */] class E
{
}
```

```csharp
// before — each fix's result
class C
{
    [A /* c */] int U => 1;

    [A /* c */] int this[int a] => a;

    [A /* c */] int P { get; set; }
}

[A /* c */] class E;
```

```csharp
// after
class C
{
    [A /* c */]
    int U => 1;

    [A /* c */]
    int this[int a] => a;

    [A /* c */]
    int P { get; set; }
}

[A /* c */]
class E;
```

RH5111 formats an enum member it reports, with its enum as context, so the member's list now starts its own line in its result as well. RH5111-005 is unchanged: such a comment does not withhold the fix, and only the place of the member's name changes.

```csharp
// input — RH5111 reports the member A
enum E
{
    [System.Obsolete /* c */] A
        = 1,
    B
}
```

```csharp
// before — the fix's result
enum E
{
    [System.Obsolete /* c */] A = 1,
    B
}
```

```csharp
// after
enum E
{
    [System.Obsolete /* c */]
    A = 1,
    B
}
```

### 5 · Formatter — a file attribute list behind one with a comment between its brackets

Today's output deviates from FMT-BREAK-064, which this change leaves unchanged and which already requires every file attribute list to start its own line behind the `]` of another; the change brings the output back to it. The input compiles.

```csharp
// input
using System;

[assembly: A /* c */] [assembly: B]
[module: A /* c */] [module: B]

[AttributeUsage(AttributeTargets.All)]
class A : Attribute;

[AttributeUsage(AttributeTargets.All)]
class B : Attribute;
```

```csharp
// before — unchanged; RH5501 reports the first line and RH5503 the second, and neither offers a fix
using System;

[assembly: A /* c */] [assembly: B]
[module: A /* c */] [module: B]

[AttributeUsage(AttributeTargets.All)]
class A : Attribute;

[AttributeUsage(AttributeTargets.All)]
class B : Attribute;
```

```csharp
// after — RH5501 and RH5503 report nothing; their fixes give the same split
using System;

[assembly: A /* c */]
[assembly: B]
[module: A /* c */]
[module: B]

[AttributeUsage(AttributeTargets.All)]
class A : Attribute;

[AttributeUsage(AttributeTargets.All)]
class B : Attribute;
```

### 6 · Formatter — a list the split leaves whole on a struct and a union

A list with a comment between its brackets holds two attributes here, so the structural transforms leave it whole (FMT-STRUCT-028), and the line-break phase places it like the list of `O` in the second example: the declaration starts its own line behind it. The input compiles from C# 15 on once `A` and `B` are declared as attribute classes.

```csharp
// input
[A /* c */, B] struct S;

[A /* c */, B] union U(int, string);
```

```csharp
// before — unchanged; RH5507 reports each list and offers no fix
[A /* c */, B] struct S;

[A /* c */, B] union U(int, string);
```

```csharp
// after — RH5507 reports nothing
[A /* c */, B]
struct S;

[A /* c */, B]
union U(int, string);
```

RH5508, the struct rule of one attribute per list, reports each list before and after, with no fix, as RH5514 does for `O` in the second example (SHARED-ATTR-019).

## Decisions

### The placement of such a list

The maintainer chose that a list with a comment, a directive, or disabled text between its brackets is placed like every other list, in both directions (FMT-BREAK-069). The comment stays inside the brackets, and the formatted output is clean for the placement rules.

### The placement fixes are offered for such a list

Decided by the lead on the spec author's recommendation as a rare shape: no file of this repository's `src/` or of `thoenissen/Scruffy` holds a comment or directive between an attribute list's brackets, the fix damages no code, and RH5044 already reports such a comment. The fix rewrites only the gap behind the `]`, so it writes what the formatter writes, under the maintainer's answer above (SHARED-ATTR-029).

### File attribute lists, fields, and the boundaries

Decided by the lead on the skeptic's findings, as nothing visible is in question. A file attribute list behind such a list starts its own line because FMT-BREAK-064, unchanged, requires it; FMT-BREAK-069 names the case, and a formatter test pins it. A field or an event field with a comment between its brackets stays refused by FMT-UNSUP-004, which FMT-BREAK-069 and SHARED-ATTR-029 state, so the placement fix is offered for it while the formatter leaves the file as written. A comment around the target's `:` is between the brackets like any other position. Trivia in front of the `[`, such as a documentation comment, withholds no fix, as before (SHARED-ATTR-029). The examples with `#if DEBUG` stay, parsed with no `DEBUG` symbol defined, as the CLI parses them.

### Declaring the shape unsupported stays the fallback, not taken

The maintainer named declaring the shape unsupported as the fallback if placing such a list like every other turned out to need more than a cheap check. It does not: the placement changes the same gap behind the `]` that every other list's placement changes, and no special case is added; the skip that left such a list as written is the one removed.

### Spec structure

SHARED-ATTR-011 is retired rather than inverted, and the new behavior gets SHARED-ATTR-029, so no test tag keeps an ID whose meaning flipped. The formatter's side is a requirement of its own, FMT-BREAK-069, with its own reason, which FMT-BREAK-027 points to. Each placement rule's withheld-fix requirement keeps the reasons that remain, a missing enclosing brace and an enclosing brace off its depth column; where none remains, the requirement is retired: RH5523-004 named only the comment, and RH5501-004 and RH5503-004 name reasons that need an enclosing brace, which an assembly or module attribute list never has in code that parses.

## Alternatives considered

- **Keep today's output, specify it, and make the placement rules not report such a list** — rejected by the maintainer: two placements for one owner, depending on whether a comment sits inside the brackets, and a list on a declaration that stays on the declaration's line.
- **Declare the shape unsupported** — rejected by the maintainer as long as placing the list needs no more than a cheap check, which holds: every file with a conditional attribute or a comment between an attribute list's brackets would have been refused, and the code fixes that format such a declaration withheld.
- **Leave the placement unspecified** — rejected: the formatted output kept a diagnostic no fix could clear.
