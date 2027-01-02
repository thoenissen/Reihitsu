# Spacing rules do not report a gap that touches a comment

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH6001-001, RH6001-002, RH6001-004, RH6002-001, RH6002-002, RH6002-004, RH6002-006, RH6003-001, RH6003-004, RH6005-001, RH6005-004, RH6006-001, RH6007-001, RH6008-001, RH6008-003, RH6009-001, RH6009-004, RH6010-001, RH6010-004, RH6011-001, RH6011-004, RH6012-001, RH6012-004, RH6013-001, RH6014-001, RH6015-001, RH6016-001, RH6016-002, RH6016-005, RH6017-001, RH6018-001, RH6019-001, RH6020-001, RH6021-001, RH6021-002, RH6021-005, RH6022-001, SHARED-SPACING-001, SHARED-SPACING-002, SHARED-WS-002, SHARED-GAP-001 |

## What

A spacing rule is about the whitespace between code, and a comment counts like whitespace there. So no spacing rule reports a gap that touches a comment, neither for whitespace that should not be there nor for a missing space. The new requirement SHARED-SPACING-001 decides it by where the whitespace directly next to the checked token ends: at a comment, the side is not reported; at a token or a line break, the rule decides it as before. The kind of the comment decides nothing.

A rule that checks both sides of a token decides each side on its own (SHARED-SPACING-002). The token stays reported when the side without the comment is wrong, and the fix corrects only that side.

The change covers every spacing rule from RH6001 to RH6022. RH6004 has no such case, because no comment can stand on the line in front of a directive. RH6023 and RH6024 behave this way already (SHARED-OPSPACE-001).

RH6003, RH6008, RH6011, and RH6012 no longer need SHARED-WS-002: a run they report follows code on the same line and touches no comment, so no comment and no directive can be in the gap. SHARED-WS-002 stays for the rules that check the whitespace behind a token, where a comment can stand on a later line of the gap. SHARED-GAP-001 stays for RH5402, and for a comment on a wrapped side of RH6016 and RH6021. Neither changes what it requires.

The formatter does not change.

## Why

Most of these diagnostics came without a fix, so the user could clear them only by moving the comment or editing around it. Whether a comment sticks to the code next to it is a question about the comment, not about the token the rule checks; thoenissen/Reihitsu#1160 is about that question.

## Visible output changes

### Whitespace next to a comment — RH6003, RH6006 to RH6008, RH6011 to RH6015, RH6017 to RH6020, RH6022

Before:

```csharp
using System;
using System.Collections.Generic;

class C
{
    int /* c */{|RH6015: |}? _a;

    [{|RH6013: |}/* c */ Obsolete /* c */{|RH6014: |}]
    unsafe void M(int[] arr, int a, int* p)
    {
        M({|RH6006: |}/* c */ arr, a, p) /* c */{|RH6003: |};
        M({|RH6006: |}// c
            arr, a, p);
        _ = arr[{|RH6007: |}/* c */ 0 /* c */{|RH6008: |}];
        _ = new List /* c */{|RH6011: |}<int /* c */{|RH6012: |}>();
        a /* c */{|RH6017: |}++;
        _ = -{|RH6018: |}/* c */ a;
        _ = +{|RH6019: |}/* c */ a;
        _ = *{|RH6020: |}/* c */ p;
        _ = new{|RH6022: |}/* c */ [] { 1 };
    }
}
```

No code fix is offered for any of them.

After: none of them is reported.

### A missing space next to a comment — RH6001, RH6005, RH6009, RH6010

Before:

```csharp
class C
{
    int P/* c */{|RH6009:{|} get; set;/* c */{|RH6010:}|}

    public static C {|RH6005:operator|}/* c */-(C a, C b) => a;

    void M(int a)
    {
        {|RH6001:if|}/* c */(a > 0)
        {
        }
    }
}
```

The code fixes insert the space:

```csharp
class C
{
    int P/* c */ { get; set;/* c */ }

    public static C operator /* c */-(C a, C b) => a;

    void M(int a)
    {
        if /* c */(a > 0)
        {
        }
    }
}
```

After: none of them is reported, so no code fix is offered. No other rule reports the missing space.

### A comma next to a comment — RH6002

Before:

```csharp
class C
{
    void M(int a, int b, int c)
    {
        M(a{|RH6002:,|}/* c */b, c);
        M(a{|RH6002:,|}  /* c */ b, c);
        M(a, /* c */ b /* c */ {|RH6002:,|} c);
        M(a{|RH6002:,|}/** c */b, c);
        M(a, /** c */ b /** c */ {|RH6002:,|} c);
    }
}
```

The code fix sets the whitespace:

```csharp
class C
{
    void M(int a, int b, int c)
    {
        M(a,/* c */ b, c);
        M(a, /* c */ b, c);
        M(a, /* c */ b /* c */, c);
        M(a, /** c */b, c);
        M(a, /** c */ b/** c */ , c);
    }
}
```

After: none of them is reported, so no code fix is offered. The formatter still writes `M(a, /* c */ b /* c */ , c)` as `M(a, /* c */ b /* c */, c)`.

### A comma with a comment on one side and wrong spacing on the other — RH6002

```csharp
class C
{
    void M(int a, int b)
    {
        M(a {|RH6002:,|}/* c */b);
        M(a /* c */ {|RH6002:,|}b);
        M(a {|RH6002:,|}/** c */b);
        M(a /** c */ {|RH6002:,|}b);
    }
}
```

The commas are reported before and after. Before, the code fix writes the spacing on both sides:

```csharp
class C
{
    void M(int a, int b)
    {
        M(a,/* c */ b);
        M(a /* c */, b);
        M(a, /** c */b);
        M(a/** c */ , b);
    }
}
```

After, it corrects only the side without the comment:

```csharp
class C
{
    void M(int a, int b)
    {
        M(a,/* c */b);
        M(a /* c */ , b);
        M(a,/** c */b);
        M(a /** c */ , b);
    }
}
```

### A member-access symbol or a colon next to a comment — RH6016, RH6021

Before:

```csharp
class B
{
}

class C {|RH6021::|}/* c */ B
{
}

class D /* c */{|RH6021::|} B
{
    void M(string s)
    {
        _ = s /* c */ {|RH6016:.|}Length;
        _ = s{|RH6016:.|} /* c */ Length;
        _ = s /* c */ {|RH6016:.|} /* c */ Length;
    }
}
```

No code fix is offered for any of them.

After: none of them is reported.

### A member-access symbol or a colon with a comment on one side and wrong spacing on the other — RH6016, RH6021

```csharp
class B
{
}

class C{|RH6021::|}/* c */ B
{
}

class D /* c */{|RH6021::|}B
{
    void M(string s)
    {
        _ = s {|RH6016:.|} /* c */ Length;
        _ = s /* c */ {|RH6016:.|} Length;
    }
}
```

The colons and the dots are reported before and after. Before, no code fix is offered. After, the code fix corrects the side without the comment:

```csharp
class B
{
}

class C :/* c */ B
{
}

class D /* c */: B
{
    void M(string s)
    {
        _ = s. /* c */ Length;
        _ = s /* c */ .Length;
    }
}
```

### Unchanged: whitespace that touches no comment

```csharp
class C
{
    void M(int a)
    {
        M({|RH6006: |}a);
        M({|RH6006:  |}
            // c
            a);
    }
}
```

is reported before and after. The first is fixed. The second keeps its withheld fix, because the comment stands on another line of the gap (SHARED-WS-002).

No rule page changes: each page describes the rule's normal case, and a narrowed report next to a comment is not described there.

## Decisions

### A spacing rule is about the whitespace between code

The maintainer confirmed the general rule: a comment counts like whitespace between code, so `M(a,/* c */b)` is no error of RH6002. That a comment does not stick to code is a separate rule, thoenissen/Reihitsu#1160, and not part of this change; a comment directly behind `(` and a `,` directly behind a comment are its exceptions. Code without an error of either rule is `M(a, /* c */ b)`, `M(a /* c */, b)`, and `M(/* c */ a, b)`.

### Every spacing rule stops, in both directions

The maintainer chose that every spacing rule, RH6001 to RH6024, stops reporting a gap that touches a comment, whether whitespace is there that should not be or a space is missing. Accepted with it: RH6001, RH6002, RH6005, RH6009, and RH6010 lose the fixes they offered next to a comment, and no rule reports the missing space until a rule about comments that touch code exists (thoenissen/Reihitsu#1160).

### The side without the comment stays reported and gets its fix

For RH6016 and RH6021, the maintainer chose that a token with a comment on one side and wrong spacing on the other stays reported, and that the fix is offered and corrects only the side without the comment.

### RH6002 decides its two sides the same way

The maintainer chose the same for a comma with a comment on one side and wrong spacing on the other: it is reported, and the fix corrects only the side without the comment. `M(a ,/* c */b)` becomes `M(a,/* c */b)`, and `M(a ,/** c */b)` becomes `M(a,/** c */b)`.

### A space between a comment and the comma is not reported

The maintainer chose that `M(a /* c */ , b)` is not reported. `M(a /* c */ ,b)` is reported for its right side, and the fix gives `M(a /* c */ , b)`. The formatter still writes `M(a /* c */, b)`.

### Stated by where the whitespace ends

SHARED-SPACING-001 reads the whitespace directly next to the token and what it ends at, not a list of comment kinds or positions. So `//`, `/* */`, `///`, and `/** */` comments are decided alike, and trailing whitespace behind `(` with a comment on the next line stays reported.

### One shared requirement

The decision is the same for every rule, so it is specified once under `shared/`, and each rule's spec references it.

## Alternatives considered

- **Only the rules the issue names stop** — rejected by the maintainer: RH6001, RH6002, RH6005, RH6008, RH6009, and RH6010 would keep reporting the same kind of gap.
- **A rule stops only where the formatter leaves the gap as written** — rejected by the maintainer: whether a gap next to a comment is reported would differ from rule to rule.
- **Any comment in the gap silences the rule, also one on another line** — rejected: trailing whitespace behind `(` with a comment on the next line touches no comment, and the diagnostic would be lost for whitespace nobody set off from a comment.
- **The fix of RH6002 keeps writing the spacing on both sides of the comma** — rejected by the maintainer: it would correct a side the rule does not report.
- **RH6016 and RH6021 stay silent, or offer no fix, when one side holds a comment** — rejected: the other side is wrong whatever stands behind the token.
