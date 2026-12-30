# The member fixes are withheld where only a comment that spans several lines separates two members

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-020 (new); SHARED-FIX-007, SHARED-ATTR-026, SHARED-ATTR-032, RH2001-007, RH5110-006, RH5111-005, RH5113-005 (changed: they point to the case in which SHARED-FIX-020 withholds the fix); SHARED-GETONLY-008 (clarified: its own condition of the same content becomes a reference to SHARED-FIX-020) |
| Depends on | [Code behind the closing line of a comment that spans several lines is unsupported](code-behind-comment-closing-line.md) |

## What

A code fix that gives the member it changes lines of its own is no longer offered when only a comment that spans several lines separates the changed member from another member of the same member list: the comment starts on the line on which the one member ends, and the other member stands on the comment's closing line, behind its `*/`. This holds for `/** */` and `/* */` comments, and whether the changed member stands in front of the comment or behind it. What decides is the gap between the two members, in which the fix would write the line break that separates them if the gap stood on one line; for an enum member, that is the gap behind the comma in front of it, not the one behind it. The diagnostic stays (SHARED-FIX-020).

The fixes stay offered, with the output they give today, when the member behind the comment stands on the line below the `*/`, and when the comment starts a line of its own. A comment that starts and ends on one line changes nothing either.

The formatter does not change: it refuses such a file (FMT-UNSUP-026). No diagnostic changes, and no rule page changes: `documentation/rules/general-notes.md` covers a diagnostic without a code fix.

## Why

The member fixes put the changed member on lines of its own and move a member behind it to the next line (SHARED-FIX-007). For this shape they did only the first: the fixed member got its lines, and the other member stayed behind the `*/`. No requirement decided the case for them; for RH3209 and RH3210 alone, SHARED-GETONLY-008 withheld the fix.

Two requirements withhold many of these fixes already, but not all. A `/* */` comment withholds a fix that changes one of its lines (SHARED-FIX-017), so a fix that edits another line of the member escapes. A comment inside the code a fix formats withholds the fix through the formatter's refusal (SHARED-FIX-010); a `/** */` comment behind the changed member belongs to the next member, and a `/* */` comment in front of the changed member belongs to the previous one, so both escape, and so does every comment under a fix that does not use the formatter. A `/** */` comment that documents a member is not one RH5104 reports, so SHARED-FIX-017 does not count it. Which of the fixes were offered therefore followed no rule a user could see.

The shape is rare: no file in this repository's `src/` holds a token behind such a comment's `*/`.

## Visible output changes

Every *before* is the output of `main` at a28f32e, produced with `scripts/apply-fix.sh`, with the same result for LF and CRLF.

### 1. The fixes that lay out a member, in front of a documentation comment

Each member below is reported by the rule the table names, and today that rule's fix is offered.

```csharp
class C
{
    private int P { get; set; } /** a
        */ int _aa;

    int M() => 1; /** b
        */ int _bb;

    C() => M(); /** c
        */ int _cc;

    public static C operator +(C a, C b) => a; /** d
        */ int _dd;

    public static implicit operator int(C a) => 1; /** e
        */ int _ee;

    ~C() => M(); /** f
        */ int _ff;

    void N<T>() where T : class
    {
    } /** g
        */ int _gg;

    public int Q { get; } =
        1; /** h
        */ int _hh;

    int _q
        ; /** i
        */ int _ii;

    public int R
        => 1; /** j
        */ int _jj;

    class D { int _x; } /** k
        */ int _kk;

    public int S
    {
        get; set;
    } /** l
        */ int _ll;

    class E { } /** m
        */ int _mm;

    struct F { } /** n
        */ int _nn;

    interface G { } /** o
        */ int _oo;

    record H(int X) { } /** p
        */ int _pp;

    record struct I(int X) { } /** q
        */ int _qq;

    void O() { } /** r
        */ int _rr;

    union U(int, string) { } /** s
        */ int _ss;

    public int this[int i]
        => 1; /** t
        */ int _tt;
}
```

Before, with every one of these fixes applied:

```csharp
class C
{
    private int _p; /** a
        */ int _aa;

    int M()
    {
        return 1;
    } /** b
        */ int _bb;

    C()
    {
        M();
    } /** c
        */ int _cc;

    public static C operator +(C a, C b)
    {
        return a;
    } /** d
        */ int _dd;

    public static implicit operator int(C a)
    {
        return 1;
    } /** e
        */ int _ee;

    ~C()
    {
        M();
    } /** f
        */ int _ff;

    void N<T>()
        where T : class
    {
    } /** g
        */ int _gg;

    public int Q { get; } = 1; /** h
        */ int _hh;

    int _q; /** i
        */ int _ii;

    public int R => 1; /** j
        */ int _jj;

    class D
    {
        int _x;
    } /** k
        */ int _kk;

    public int S { get; set; } /** l
        */ int _ll;

    class E; /** m
        */ int _mm;

    struct F; /** n
        */ int _nn;

    interface G; /** o
        */ int _oo;

    record H(int X); /** p
        */ int _pp;

    record struct I(int X); /** q
        */ int _qq;

    void O()
    {
    } /** r
        */ int _rr;

    union U(int, string); /** s
        */ int _ss;

    public int this[int i] => 1; /** t
        */ int _tt;
}
```

After: no fix offered for any of them; the diagnostics stay.

| Rule | Member |
|---|---|
| RH2001 `Private auto-implemented properties should not be used` | `P` |
| RH3202 `Expression style methods should not be used` | `M` |
| RH3203 `Expression style constructors should not be used` | `C` |
| RH3205 `Expression style operators should not be used` | `operator +` |
| RH3206 `Expression style conversion operators should not be used` | `operator int` |
| RH3207 `Expression style finalizers should not be used` | `~C` |
| RH5110 `Generic type constraints should be on their own line with proper indentation` | `N` |
| RH5111 `Assignments must have proper line breaks` | `Q` |
| RH5113 `Declaration semicolon must stay on the declaration line` | `_q` |
| RH5401 `Expression style get-only properties should be single lined` | `R` |
| RH5404 `Element must not be on a single line` | `D`, and the empty types `E`, `F`, `G`, `H`, `I`, and `U` |
| RH5408 `Simple auto-properties should be single lined` | `S` |
| RH5412 `Empty classes should use semicolon declarations` | `E` |
| RH5413 `Empty structs should use semicolon declarations` | `F` |
| RH5414 `Empty interfaces should use semicolon declarations` | `G` |
| RH5415 `Empty records should use semicolon declarations` | `H` |
| RH5416 `Empty record structs should use semicolon declarations` | `I` |
| RH5417 `Function and accessor body braces must not share a line` | `O` |
| RH5418 `Empty unions should use semicolon declarations` | `U` |
| RH5419 `Expression style get-only indexers should be single lined` | `this[int i]` |

The list is complete for the fixes that lay out a member. RH3209 (`Get-only properties should use an expression body`), RH3210 (`Get-only indexers should use an expression body`), and RH7101 (`Do not combine fields`) offer no fix for this shape before and after.

### 2. The fixes that place an attribute list on its own line, in front of a documentation comment

They separate the member from the member behind it as well (SHARED-ATTR-026). Input:

```csharp
using System;

class C
{
    [Obsolete] class D { int _x; } /** a
        */ int _a;

    [Obsolete] struct E { int _x; } /** b
        */ int _b;

    [Obsolete] enum F { X } /** c
        */ int _c;

    [Obsolete] C() { } /** d
        */ int _d;

    [Obsolete] void M() { } /** e
        */ int _e;

    [Obsolete] int P { get; set; } /** f
        */ int _f;

    [Obsolete] int _p; /** g
        */ int _g;

    [Obsolete] event Action Q; /** h
        */ int _h;

    [Obsolete] interface G { void N(); } /** i
        */ int _i;

    [Obsolete] delegate void H(); /** j
        */ int _j;

    [return: CLSCompliant(false)] int O() { return 1; } /** k
        */ int _k;
}
```

Before, with the fixes of RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, and RH5527 (`Class attributes must be on their own line` and its counterparts for structs, enums, constructors, methods, properties, fields, events, interfaces, delegates, and return values) applied, one for each member from top to bottom:

```csharp
using System;

class C
{
    [Obsolete]
    class D { int _x; } /** a
        */ int _a;

    [Obsolete]
    struct E { int _x; } /** b
        */ int _b;

    [Obsolete]
    enum F { X } /** c
        */ int _c;

    [Obsolete]
    C() { } /** d
        */ int _d;

    [Obsolete]
    void M() { } /** e
        */ int _e;

    [Obsolete]
    int P { get; set; } /** f
        */ int _f;

    [Obsolete]
    int _p; /** g
        */ int _g;

    [Obsolete]
    event Action Q; /** h
        */ int _h;

    [Obsolete]
    interface G { void N(); } /** i
        */ int _i;

    [Obsolete]
    delegate void H(); /** j
        */ int _j;

    [return: CLSCompliant(false)]
    int O() { return 1; } /** k
        */ int _k;
}
```

After: no fix offered for any of them; the diagnostics stay. The list is complete: the other rules of this kind place the lists of an assembly, a module, or an accessor, which are no members. The lists of a local function, which RH5513 and RH5527 place as well, are no lists of a member either; section 7 shows them. Section 6 holds the enum members of RH5517.

### 3. A type written on one line

The member fixes keep the members of such a type on their lines, but the member behind the `*/` stands there all the same. Input, for RH5417:

```csharp
class D { void N() { } /** e
    f */ int _b; }
```

Before:

```csharp
class D { void N()
          {
          } /** e
    f */ int _b; }
```

After: no fix offered. RH3209 and RH3210 offer none there today.

### 4. The changed member in front of an ordinary comment

A `/* */` comment withholds the fix today only where the fix changes the line on which the comment starts. Where the fix edits other lines of the member, it is offered. Input, for RH2001 on `P`, RH5110 on `M`, RH5111 on `Q`, RH5404 on `D`, RH5408 on `R`, and RH5417 on the accessors of `O`:

```csharp
using System;

class C
{
    private int[] P { get; set; } =
    {
        1,
    }; /* a
        */ int _a;

    void M<T>() where T : class
    {
    } /* b
        */ int _b;

    public int Q { get; }
        = N(1,
            2); /* c
        */ int _c;

    class D { int _x;
    } /* d
        */ int _d;

    public int[] R
    {
        get; set;
    } = new[]
        {
            1,
        }; /* e
        */ int _e;

    public int O
    {
        get { return 1; }
        set { }
    } /* f
        */ int _f;

    static int N(int a, int b)
    {
        return a + b;
    }
}
```

Before, with these fixes applied:

```csharp
using System;

class C
{
    private int[] _p = {
                           1
                       }; /* a
        */ int _a;

    void M<T>()
        where T : class
    {
    } /* b
        */ int _b;

    public int Q { get; } = N(1,
                              2); /* c
        */ int _c;

    class D
    {
        int _x;
    } /* d
        */ int _d;

    public int[] R { get; set; } = new[]
                                   {
                                       1
                                   }; /* e
        */ int _e;

    public int O
    {
        get
        {
            return 1;
        }
        set
        {
        }
    } /* f
        */ int _f;

    static int N(int a, int b)
    {
        return a + b;
    }
}
```

Input, for the attribute-placement fixes of section 2, one for each member from top to bottom:

```csharp
using System;

class C
{
    [Obsolete] class D
    {
    } /* a
        */ int _a;

    [Obsolete] struct E
    {
    } /* b
        */ int _b;

    [Obsolete] enum F
    {
        X
    } /* c
        */ int _c;

    [Obsolete] C()
    {
    } /* d
        */ int _d;

    [Obsolete] void M()
    {
    } /* e
        */ int _e;

    [Obsolete] int P
    {
        get => 1;
        set
        {
        }
    } /* f
        */ int _f;

    [Obsolete] int _p =
        1; /* g
        */ int _g;

    [Obsolete] event Action Q
    {
        add
        {
        }
        remove
        {
        }
    } /* h
        */ int _h;

    [Obsolete] interface G
    {
    } /* i
        */ int _i;

    [Obsolete] delegate void H(int a,
                               int b); /* j
        */ int _j;

    [return: CLSCompliant(false)] int O()
    {
        return 1;
    } /* k
        */ int _k;
}
```

Before, with these fixes applied:

```csharp
using System;

class C
{
    [Obsolete]
    class D
    {
    } /* a
        */ int _a;

    [Obsolete]
    struct E
    {
    } /* b
        */ int _b;

    [Obsolete]
    enum F
    {
        X
    } /* c
        */ int _c;

    [Obsolete]
    C()
    {
    } /* d
        */ int _d;

    [Obsolete]
    void M()
    {
    } /* e
        */ int _e;

    [Obsolete]
    int P
    {
        get => 1;
        set
        {
        }
    } /* f
        */ int _f;

    [Obsolete]
    int _p =
        1; /* g
        */ int _g;

    [Obsolete]
    event Action Q
    {
        add
        {
        }
        remove
        {
        }
    } /* h
        */ int _h;

    [Obsolete]
    interface G
    {
    } /* i
        */ int _i;

    [Obsolete]
    delegate void H(int a,
                               int b); /* j
        */ int _j;

    [return: CLSCompliant(false)]
    int O()
    {
        return 1;
    } /* k
        */ int _k;
}
```

After: no fix offered for any of them; the diagnostics stay. The other fixes of section 1 were offered in no input run.

### 5. The changed member behind the comment

Behind a `/** */` comment, the fixes of section 1 are withheld today because the formatter refuses their code; the fixes that do not use the formatter are offered. Input, for RH5113 on `_q` and the attribute-placement fixes, one for each member below it from top to bottom:

```csharp
using System;

class C
{
    int _a; /** a
        */ int _q
        ;

    int _b; /** b
        */ [Obsolete] class D { int _x; }

    int _c; /** c
        */ [Obsolete] struct E { int _x; }

    int _d; /** d
        */ [Obsolete] enum F { X }

    int _e; /** e
        */ [Obsolete] C() { }

    int _f; /** f
        */ [Obsolete] void M() { }

    int _g; /** g
        */ [Obsolete] int P { get; set; }

    int _h; /** h
        */ [Obsolete] int _p;

    int _i; /** i
        */ [Obsolete] event Action Q;

    int _j; /** j
        */ [Obsolete] interface G { void N(); }

    int _k; /** k
        */ [Obsolete] delegate void H();

    int _l; /** l
        */ [return: CLSCompliant(false)] int O() { return 1; }
}
```

Before, with these fixes applied:

```csharp
using System;

class C
{
    int _a; /** a
        */ int _q;

    int _b; /** b
        */ [Obsolete]
    class D { int _x; }

    int _c; /** c
        */ [Obsolete]
    struct E { int _x; }

    int _d; /** d
        */ [Obsolete]
    enum F { X }

    int _e; /** e
        */ [Obsolete]
    C() { }

    int _f; /** f
        */ [Obsolete]
    void M() { }

    int _g; /** g
        */ [Obsolete]
    int P { get; set; }

    int _h; /** h
        */ [Obsolete]
    int _p;

    int _i; /** i
        */ [Obsolete]
    event Action Q;

    int _j; /** j
        */ [Obsolete]
    interface G { void N(); }

    int _k; /** k
        */ [Obsolete]
    delegate void H();

    int _l; /** l
        */ [return: CLSCompliant(false)]
    int O() { return 1; }
}
```

After: no fix offered for any of them; the diagnostics stay.

Behind a `/* */` comment, the code the formatter gets does not hold the comment, so the fixes of section 1 are offered as well, where they leave the comment's closing line as written. Input, for RH3202 on `M`, RH3203 on `C`, RH3205 and RH3206 on the operators, RH3207 on `~C`, RH5111 on `Q`, RH5113 on `_q`, RH5401 on `R`, RH5404 on `D`, RH5408 on `S`, RH5412 on `E`, RH5413 on `F`, RH5414 on `G`, RH5415 on `H`, RH5416 on `I`, RH5417 on `O`, RH5418 on `U`, and RH5419 on the indexer:

```csharp
using System;

class C
{
    int _a; /* a
        */ int M()
        => 1;

    int _b; /* b
        */ C()
        => M();

    int _c; /* c
        */ public static C operator +(C a, C b)
        => a;

    int _d; /* d
        */ public static implicit operator int(C a)
        => 1;

    int _e; /* e
        */ ~C()
        => M();

    int _f; /* f
        */ [Obsolete]
    public int Q { get; } =
        1;

    int _g; /* g
        */ [Obsolete]
    int _q
        ;

    int _h; /* h
        */ [Obsolete]
    public int R
        => 1;

    int _i; /* i
        */ [Obsolete]
    class D { int _x; }

    int _j; /* j
        */ [Obsolete]
    public int S
    {
        get; set;
    }

    int _k; /* k
        */ [Obsolete]
    class E { }

    int _l; /* l
        */ [Obsolete]
    struct F { }

    int _m; /* m
        */ [Obsolete]
    interface G { }

    int _n; /* n
        */ [Obsolete]
    record H(int X) { }

    int _o; /* o
        */ [Obsolete]
    record struct I(int X) { }

    int _p; /* p
        */ void O()
    { }

    int _r; /* r
        */ [Obsolete]
    union U(int, string) { }

    int _s; /* s
        */ [Obsolete]
    public int this[int i]
        => 1;
}
```

Before, with these fixes applied:

```csharp
using System;

class C
{
    int _a; /* a
        */ int M()
           {
               return 1;
           }

    int _b; /* b
        */ C()
           {
               M();
           }

    int _c; /* c
        */ public static C operator +(C a, C b)
           {
               return a;
           }

    int _d; /* d
        */ public static implicit operator int(C a)
           {
               return 1;
           }

    int _e; /* e
        */ ~C()
           {
               M();
           }

    int _f; /* f
        */ [Obsolete]
           public int Q { get; } = 1;

    int _g; /* g
        */ [Obsolete]
    int _q;

    int _h; /* h
        */ [Obsolete]
           public int R => 1;

    int _i; /* i
        */ [Obsolete]
           class D
           {
               int _x;
           }

    int _j; /* j
        */ [Obsolete]
           public int S { get; set; }

    int _k; /* k
        */ [Obsolete]
           class E;

    int _l; /* l
        */ [Obsolete]
           struct F;

    int _m; /* m
        */ [Obsolete]
           interface G;

    int _n; /* n
        */ [Obsolete]
           record H(int X);

    int _o; /* o
        */ [Obsolete]
           record struct I(int X);

    int _p; /* p
        */ void O()
           {
           }

    int _r; /* r
        */ [Obsolete]
           union U(int, string);

    int _s; /* s
        */ [Obsolete]
           public int this[int i] => 1;
}
```

RH5404 also reports the empty types and gives the same result for them. Input, for the attribute-placement fixes of the second list of each member:

```csharp
using System;

class C
{
    int _a; /* a
        */ [CLSCompliant(false)]
    [Obsolete] class D
    {
    }

    int _b; /* b
        */ [CLSCompliant(false)]
    [Obsolete] struct E
    {
    }

    int _c; /* c
        */ [CLSCompliant(false)]
    [Obsolete] enum F
    {
        X
    }

    int _d; /* d
        */ [CLSCompliant(false)]
    [Obsolete] C()
    {
    }

    int _e; /* e
        */ [CLSCompliant(false)]
    [Obsolete] void M()
    {
    }

    int _f; /* f
        */ [CLSCompliant(false)]
    [Obsolete] int P { get; set; }

    int _g; /* g
        */ [CLSCompliant(false)]
    [Obsolete] int _p;

    int _h; /* h
        */ [CLSCompliant(false)]
    [Obsolete] event Action Q;

    int _i; /* i
        */ [CLSCompliant(false)]
    [Obsolete] interface G
    {
    }

    int _j; /* j
        */ [CLSCompliant(false)]
    [Obsolete] delegate void H();

    int _k; /* k
        */ [Obsolete]
    [return: CLSCompliant(false)] int O()
    {
        return 1;
    }
}
```

Before, with these fixes applied:

```csharp
using System;

class C
{
    int _a; /* a
        */ [CLSCompliant(false)]
    [Obsolete]
    class D
    {
    }

    int _b; /* b
        */ [CLSCompliant(false)]
    [Obsolete]
    struct E
    {
    }

    int _c; /* c
        */ [CLSCompliant(false)]
    [Obsolete]
    enum F
    {
        X
    }

    int _d; /* d
        */ [CLSCompliant(false)]
    [Obsolete]
    C()
    {
    }

    int _e; /* e
        */ [CLSCompliant(false)]
    [Obsolete]
    void M()
    {
    }

    int _f; /* f
        */ [CLSCompliant(false)]
    [Obsolete]
    int P { get; set; }

    int _g; /* g
        */ [CLSCompliant(false)]
    [Obsolete]
    int _p;

    int _h; /* h
        */ [CLSCompliant(false)]
    [Obsolete]
    event Action Q;

    int _i; /* i
        */ [CLSCompliant(false)]
    [Obsolete]
    interface G
    {
    }

    int _j; /* j
        */ [CLSCompliant(false)]
    [Obsolete]
    delegate void H();

    int _k; /* k
        */ [Obsolete]
    [return: CLSCompliant(false)]
    int O()
    {
        return 1;
    }
}
```

After: no fix offered for any of them; the diagnostics stay. RH2001 was offered in no input run for this position, and RH5110 does not report a declaration directly behind a comment (RH5110-006). RH3209, RH3210, and RH7101 offer no fix in sections 4 and 5 before and after.

A type written on one line is no exception here either. Input, for RH5417:

```csharp
class C { int _a; /* c
    d */ void M()
    { } }
```

Before:

```csharp
class C { int _a; /* c
    d */ void M()
         {
         } }
```

After: no fix offered.

### 6. Enum members behind a comma

The fix of RH5517 (`Field attributes must be on their own line`) breaks the line between a comma and the first attribute list of the enum member behind it (SHARED-ATTR-032), so on one line it separates that member from the one in front. Across a comment that spans several lines, it left the member behind the `*/`. Behind an ordinary comment, the fix is offered today only where it leaves the comment's lines as written, such as for a list that spans several lines. Input:

```csharp
using System;

enum E
{
    V, /** a
        b */ [Obsolete] W
}

enum F
{
    V, /* c
        d */ [Obsolete(
            "e")] W
}

enum G
{
    V
    , /** f
        g */ [Obsolete] W
}
```

Before, with the fix applied to each:

```csharp
using System;

enum E
{
    V, /** a
        b */ [Obsolete]
    W
}

enum F
{
    V, /* c
        d */ [Obsolete(
            "e")]
    W
}

enum G
{
    V
    , /** f
        g */ [Obsolete]
    W
}
```

After: no fix offered for any of them; the diagnostics stay.

The other enum members keep the fix. The fix leaves the enum member behind a changed one on its line also without a comment (SHARED-ATTR-026), so `H` and `N` stay as they are, and the fix of a later list leaves the gap in front of the first list as written (SHARED-ATTR-032), so `J` does. Input:

```csharp
using System;

enum H
{
    [Obsolete] V, /** h
        i */ W
}

enum I
{
    V, /** j
        k */
    [Obsolete] W
}

enum J
{
    V, /* l
        m */ [CLSCompliant(false)]
    [Obsolete] W
}

enum K
{
    V,
    /** n
        o */ [Obsolete] W
}

enum L
{ /** p
        q */ [Obsolete] V
}

enum M
{
    V, /** r */ [Obsolete] W
}

enum N
{
    [Obsolete] V =
        1, /* s
        t */ W
}
```

Before and after:

```csharp
using System;

enum H
{
    [Obsolete]
    V, /** h
        i */ W
}

enum I
{
    V, /** j
        k */
    [Obsolete]
    W
}

enum J
{
    V, /* l
        m */ [CLSCompliant(false)]
    [Obsolete]
    W
}

enum K
{
    V,
    /** n
        o */ [Obsolete]
    W
}

enum L
{ /** p
        q */ [Obsolete]
    V
}

enum M
{
    V,
    /** r */ [Obsolete]
    W
}

enum N
{
    [Obsolete]
    V =
        1, /* s
        t */ W
}
```

### 7. Neighbours that stay as they are

Input, for RH3202 and, for the last field, RH6024 (`Binary operators must be spaced correctly`):

```csharp
class C
{
    int M() => 1; /** c
        d */
    int _a;

    int N() => 2; /** e */ int _b;

    int _c = 1+2; /** f
        g */ int _d;
}
```

Before and after:

```csharp
class C
{
    int M()
    {
        return 1;
    } /** c
        d */
    int _a;

    int N()
    {
        return 2;
    }
    /** e */ int _b;

    int _c = 1 + 2; /** f
        g */ int _d;
}
```

With the changed member behind the comment, for RH5113 and RH5513; the comment starts a line of its own, or the member stands on the line below the `*/`:

```csharp
class C
{
    int _a;
    /** a
        b */ int _p
        ;

    int _b;
    /** c
        d */ [A] void N() { }

    int _c; /* e
        f */
    int _q
        ;

    int _d; /** g
        h */
    [A] void O() { }
}

class AAttribute : System.Attribute;
```

Before and after:

```csharp
class C
{
    int _a;
    /** a
        b */ int _p;

    int _b;
    /** c
        d */ [A]
    void N() { }

    int _c; /* e
        f */
    int _q;

    int _d; /** g
        h */
    [A]
    void O() { }
}

class AAttribute : System.Attribute;
```

A token in front of the comment that belongs to no other member of the list does not withhold the fix either: the opening brace of the list, so a first member behind `{ /** c`, a line break, and `d */` keeps its fix, the end of a `using` or an extern alias directive, the `;` of a file-scoped namespace's head, and the `]` of a file attribute list. A top-level statement there is a member of the file's list and withholds it. Input, for RH5505:

```csharp
using System; /** c
    d */ [Obsolete] class C;
```

Before and after:

```csharp
using System; /** c
    d */ [Obsolete]
class C;
```

With the top-level statement `int x = 1;` in place of the `using` directive, and `System.Obsolete` as the attribute, the fix gives the same layout today and is not offered after the change.

A local function and an accessor are no members, so the fixes that place their attribute lists stay offered. Input, for RH5513 on `F` and `G` and RH5530 (`Accessor attributes must follow placement rules`) on the last accessor:

```csharp
using System;
using System.Diagnostics;

class C
{
    void M()
    {
        int x = 1; /* a
            b */ [CLSCompliant(false)]
        [Obsolete] void F() { }

        [Obsolete] void G()
        {
        } /* c
            d */ int y = 2;
    }

    int P
    {
        get => 1; /* e
            f */ [Obsolete]
        [DebuggerHidden] set { }
    }
}
```

Before and after:

```csharp
using System;
using System.Diagnostics;

class C
{
    void M()
    {
        int x = 1; /* a
            b */ [CLSCompliant(false)]
        [Obsolete]
        void F() { }

        [Obsolete]
        void G()
        {
        } /* c
            d */ int y = 2;
    }

    int P
    {
        get => 1; /* e
            f */ [Obsolete]
        [DebuggerHidden]
        set { }
    }
}
```

A fix that lays out no member, such as RH6024's, stays offered: it does not put the member on lines of its own.

## Decisions

### Withhold the fix (maintainer, this change, answer 2A)

Asked what the member fixes do with a member that stands behind the `*/` on the closing line of the comment, the maintainer chose that they are not offered, while the diagnostic stays, and that every fix that puts a member on lines of its own follows the same rule. The fix stays offered where the other member stands on the line below the `*/`, and where the comment starts and ends on one line.

"Every fix that puts a member on lines of its own" takes in the attribute-placement fixes of section 2: their own requirement separates the member from the one behind it. The answer sets no condition on the line the member starts on, so it takes in section 3 as well.

### Three cases that follow answer 2A

The answer named a `/** */` comment behind the changed member. Three further cases are decided by its reason, not by an answer of their own:

- **An ordinary comment (section 4).** With `/* */` in place of `/** */`, the result would be the same: the other member stays behind the `*/`, in a file the formatter refuses. The fix is withheld, whichever line of the member it edits.
- **The changed member behind the comment (section 5).** The two members share the same gap, whichever of them the fix changes. The fix is withheld, behind either kind of comment, as RH3209 and RH3210 withhold it on both sides already. Where the comment starts a line of its own, no other member shares its line, and the fix stays offered as today.
- **An enum member behind a comma (section 6).** On one line, the RH5517 fix gives such a member lines of its own as it does for a field, so the answer for the field fits it, behind either kind of comment and wherever the member in front of the comma ends. An enum member in front of the comma keeps its fix: the fix leaves the next enum member behind the comma on one line too, so there is no separation the comment could prevent.

### One requirement for every such fix

The condition is stated once in SHARED-FIX-020, for all fixes that separate members, instead of in the spec of each rule. It is the condition SHARED-GETONLY-008 stated for RH3209 and RH3210: two members on two lines of the text, across a gap that no line break separates. SHARED-FIX-020 states which gaps count by their cause — a gap in which the fix separates the changed member from another one — so the comma of an enum and the tokens that belong to no member need no rule of their own. With the cases above it holds for every such fix, so SHARED-GETONLY-008 refers to it; what those two fixes do does not change.

## Alternatives considered

- **Separate the other member behind the `*/`** — rejected: the fix would have to decide where the lines of the comment go, for a rare shape.
- **Keep offering the fix and leave the member behind the `*/`** — rejected: the result is not on lines of its own, and the formatter refuses it, so formatting the document does not complete it.
- **Withhold the fix only for a documentation comment behind the changed member** — rejected: the same result would stay offered for the other comment kind and the other side of the same gap, and SHARED-FIX-020 and SHARED-GETONLY-008 would state two conditions for one shape.
- **Withhold every fix that touches such a member** — rejected: a spacing fix or a rename does not claim to give the member lines of its own, and its result is correct.
