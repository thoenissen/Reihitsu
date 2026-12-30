# A member behind the closing line of a documentation comment withholds the member fixes

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-020 (new); SHARED-FIX-007, SHARED-ATTR-026, RH5111-005 (changed: they point to the case in which SHARED-FIX-020 withholds the fix); SHARED-GETONLY-008 (clarified: it names SHARED-FIX-020 beside its own, wider condition) |
| Depends on | [Code behind the closing line of a comment that spans several lines is unsupported](code-behind-comment-closing-line.md) |

## What

A code fix that gives the member it changes lines of its own is no longer offered when another member of the same member list stands directly behind the changed member on the closing line of a `/** */` comment that spans several lines, behind the comment's `*/`. The diagnostic stays (SHARED-FIX-020).

The fixes stay offered, with the output they give today, when the other member stands on the line below the `*/`, and when the comment starts and ends on one line.

The formatter does not change: it refuses such a file (FMT-UNSUP-026). No diagnostic changes, and no rule page changes: `documentation/rules/general-notes.md` covers a diagnostic without a code fix.

## Why

The member fixes put the changed member on lines of its own and move a member behind it to the next line (SHARED-FIX-007). For this shape they did only the first: the fixed member got its lines, and the other member stayed behind the `*/`. No requirement decided the case for them; for RH3209 and RH3210 alone, SHARED-GETONLY-008 withheld the fix.

The same comment written as `/* */` withholds these fixes already where they change its first line (SHARED-FIX-017), and a comment inside the code a fix formats withholds the fix through the formatter's refusal (SHARED-FIX-010). A documentation comment escapes both: it documents the member behind it, so RH5104 does not report it, and it belongs to that member, so it is not part of the code the fix formats.

The shape is rare: no file in this repository's `src/` holds a token behind such a comment's `*/`.

## Visible output changes

Every *before* is the output of `main` at a28f32e, produced with `scripts/apply-fix.sh`, with the same result for LF and CRLF.

### 1. The fixes that lay out a member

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

### 2. The fixes that place an attribute list on its own line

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

After: no fix offered for any of them; the diagnostics stay. The list is complete: the other rules of this kind place the lists of an assembly, a module, or an accessor, which are no members.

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

### 4. Neighbours that stay as they are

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

A fix that lays out no member, such as RH6024's, stays offered: it does not put the member on lines of its own.

## Decisions

### Withhold the fix (maintainer, this change, answer 2A)

Asked what the member fixes do with a member that stands behind the `*/` on the closing line of the comment, the maintainer chose that they are not offered, while the diagnostic stays, and that every fix that puts a member on lines of its own follows the same rule. The fix stays offered where the other member stands on the line below the `*/`, and where the comment starts and ends on one line.

"Every fix that puts a member on lines of its own" takes in the attribute-placement fixes of section 2: their own requirement separates the member from the one behind it. The answer sets no condition on the line the member starts on, so it takes in section 3 as well.

### One requirement for every such fix

The condition is stated once in SHARED-FIX-020, for all fixes that separate members, instead of in the spec of each rule. SHARED-GETONLY-008 keeps its own, wider condition for RH3209 and RH3210.

## Alternatives considered

- **Separate the other member behind the `*/`** — rejected: the fix would have to decide where the lines of the comment go, for a rare shape.
- **Keep offering the fix and leave the member behind the `*/`** — rejected: the result is not on lines of its own, and the formatter refuses it, so formatting the document does not complete it.
- **Withhold every fix that touches such a member** — rejected: a spacing fix or a rename does not claim to give the member lines of its own, and its result is correct.
