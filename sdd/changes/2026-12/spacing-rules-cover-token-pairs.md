# The spacing rules report the token pairs the formatter spaces

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH6001-001, RH6001-002, RH6006-002, RH6006-003, RH6007-002, RH6007-003, RH6009-003, RH6009-004, RH6016-001 (changed); RH6006-004, RH6006-005, RH6006-006, RH6007-004, RH6007-005, RH6009-005, RH6009-006 (new); RH6026-001 to RH6026-004 and RH6027-001 to RH6027-004 (new rules); wording or examples only: RH6001-004, RH6009-001, RH6009-002, RH6016-002, RH6016-004 |
| Depends on | [Spacing for token pairs no rule decided](token-pair-spacing.md), [Spacing rules do not report a gap that touches a comment](spacing-next-to-comments.md) |

## What

- **RH6006 "Opening parenthesis must be spaced correctly"** also reports whitespace in front of a `(` that belongs to what stands in front of it: an argument list, a parameter list except a lambda's, and the parenthesis of `typeof`, `default`, `sizeof`, `checked`, and `unchecked`.
- **RH6007 "Opening square brackets must be spaced correctly"** also reports whitespace in front of the `[` of an element access, an array type or size, an indexer's parameters, a fixed-size buffer's size, and a function pointer's calling conventions.
- **RH6001 "Keywords must be spaced correctly"** also reports a `when` directly followed by a `(`.
- **RH6009 "Opening braces must be spaced correctly"** also reports a missing space behind a `{`, except behind an interpolation's.
- **RH6016 "Member access symbols must be spaced correctly"** also reports a `::` with whitespace on either side.
- **A new rule, RH6026 "Keywords must be preceded by a space"**, reports the `switch` of a switch expression, the `with` of a `with` expression, and a `when` without exactly one space in front of it.
- **A new rule, RH6027 "Range operators must be spaced correctly"**, reports a range's `..` with whitespace between it and a bound.
- **Every new diagnostic has a code fix with Fix All**, which changes nothing but the reported gap.

Not changed: the formatter, the command-line tool, and the Playground; a gap with a line break or with a comment next to the token, which no spacing rule reports; and the message and the title of every existing rule and code fix.

## Why

The formatter writes a decided gap for each of these pairs, but no rule reported a wrong one, so a project that runs only the analyzers saw no diagnostic and no fix. Several rules also checked one side of their token only: `{1, 2}` was reported at its `}` and not at its `{`, and `M ( a)` behind its `(` and not in front of it.

## Visible output changes

In each entry, the first block is the input, and the marks in it are the diagnostics reported after the change; before it, none of them is reported and no fix is offered. The second block is what the code fixes write.

### RH6006 — whitespace in front of an argument list, a parameter list, and a keyword's own parenthesis

```csharp
using System;
using System.Collections.Generic;

class B
{
    public B(int a)
    {
    }
}

class D : B
{
    [Obsolete{|RH6006: |}("old")]
    public D{|RH6006: |}()
        : base{|RH6006: |}(1)
    {
    }

    int M{|RH6006: |}(int a, object o)
    {
        var l = new List<int>{|RH6006: |}();
        var s = nameof{|RH6006: |}(a);
        B b = new{|RH6006: |}(2);
        var t = typeof{|RH6006: |}(C);
        var d = default{|RH6006: |}(int);
        var z = sizeof{|RH6006: |}(int);
        var c = checked{|RH6006: |}(a + 1);
        var u = unchecked{|RH6006: |}(a + 1);
        var x = 2 * (a + 1);
        var p = o is ValueTuple<int, int> (1, 2);

        void L{|RH6006: |}(int y)
        {
        }

        return M{|RH6006: |}(a, l);
    }
}

class C
{
}
```

```csharp
using System;
using System.Collections.Generic;

class B
{
    public B(int a)
    {
    }
}

class D : B
{
    [Obsolete("old")]
    public D()
        : base(1)
    {
    }

    int M(int a, object o)
    {
        var l = new List<int>();
        var s = nameof(a);
        B b = new(2);
        var t = typeof(C);
        var d = default(int);
        var z = sizeof(int);
        var c = checked(a + 1);
        var u = unchecked(a + 1);
        var x = 2 * (a + 1);
        var p = o is ValueTuple<int, int> (1, 2);

        void L(int y)
        {
        }

        return M(a, l);
    }
}

class C
{
}
```

### RH6007 — whitespace in front of an opening square bracket

```csharp
using System;

class C
{
    int this{|RH6007: |}[int i] => i;

    int M(int{|RH6007: |}[] arr, int[] n)
    {
        int[] c = [1, 2];
        var d = new int{|RH6007: |}[3];
        Span<int> g = stackalloc [] { 1 };

        return arr{|RH6007: |}[0] + this{|RH6007: |}[1];
    }
}
```

```csharp
using System;

class C
{
    int this[int i] => i;

    int M(int[] arr, int[] n)
    {
        int[] c = [1, 2];
        var d = new int[3];
        Span<int> g = stackalloc [] { 1 };

        return arr[0] + this[1];
    }
}
```

### RH6001 and RH6026 — the gaps next to `when`, and in front of `switch` and `with`

A `when` glued on both sides is reported by both rules, each for its own side; the fix of each rule corrects that side.

```csharp
record P(int X)
{
    P Q()
    {
        return this;
    }

    int M(int[] arr, int i, bool b)
    {
        var p = Q(){|RH6026:with|}
                    {
                        X = 2
                    };
        var a = i  {|RH6026:switch|}
                {
                    1 {|RH6001:when|}(b) => 2,
                    2 when!b => 3,
                    _ => 4
                };

        return arr[0]{|RH6026:switch|}
               {
                   (1){|RH6026:when|} b => p.X,
                   (2){|RH6001:{|RH6026:when|}|}(b) => 1,
                   _ => a
               };
    }
}
```

```csharp
record P(int X)
{
    P Q()
    {
        return this;
    }

    int M(int[] arr, int i, bool b)
    {
        var p = Q() with
                    {
                        X = 2
                    };
        var a = i switch
                {
                    1 when (b) => 2,
                    2 when!b => 3,
                    _ => 4
                };

        return arr[0] switch
               {
                   (1) when b => p.X,
                   (2) when (b) => 1,
                   _ => a
               };
    }
}
```

### RH6009 — a missing space behind an opening brace

A brace that misses the space on both sides, such as the one of `new byte[]{1, 2 }`, was reported before and still gives one diagnostic; its fix now writes the space on both sides instead of only in front of the brace.

```csharp
using System;
using System.Collections.Generic;

class C
{
    public int X {|RH6009:{|}get; set; }

    void M(object o)
    {
        var a = new int[] {|RH6009:{|}1, 2 };
        var b = new byte[]{|RH6009:{|}1, 2 };
        var c = new int[,] {|RH6009:{|}{|RH6009:{|}1, 2 }, { 3, 4 } };
        var d = o is C {|RH6009:{|}X: 1 };
        var e = new C {|RH6009:{|}X = 1 };
        var f = new {|RH6009:{|}X = 1 };
        Func<int> g = () => {|RH6009:{|}return 1; };
        var h = $"{a}";
    }
}
```

```csharp
using System;
using System.Collections.Generic;

class C
{
    public int X { get; set; }

    void M(object o)
    {
        var a = new int[] { 1, 2 };
        var b = new byte[] { 1, 2 };
        var c = new int[,] { { 1, 2 }, { 3, 4 } };
        var d = o is C { X: 1 };
        var e = new C { X = 1 };
        var f = new { X = 1 };
        Func<int> g = () => { return 1; };
        var h = $"{a}";
    }
}
```

In `c`, the second brace was reported before as well, because the first one stands directly in front of it; the first is new.

### RH6016 — whitespace next to `::`

```csharp
using X = global {|RH6016:::|}System.IO;

class C
{
    void M()
    {
        var a = global {|RH6016:::|} System.String.Empty;
    }
}
```

```csharp
using X = global::System.IO;

class C
{
    void M()
    {
        var a = global::System.String.Empty;
    }
}
```

### RH6027 — whitespace around a range operator

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(string s, int from, int to, List<int> items, int[] arr)
    {
        var a = s[from {|RH6027:..|} to];
        var b = s[1 {|RH6027:..|}];
        var c = s[{|RH6027:..|} ^1];
        Range d = ..5;
        List<int> f = [..items];
        var g = arr is [1, ..var rest];
    }
}
```

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(string s, int from, int to, List<int> items, int[] arr)
    {
        var a = s[from..to];
        var b = s[1..];
        var c = s[..^1];
        Range d = ..5;
        List<int> f = [..items];
        var g = arr is [1, ..var rest];
    }
}
```

### The texts of the new rules and the rule pages

| Rule | Title and message | Code-fix title |
|---|---|---|
| RH6026 | Keywords must be preceded by a space | Fix space in front of keyword |
| RH6027 | Range operators must be spaced correctly | Fix range operator spacing |

Both rules get a page of their own. The pages of RH6001, RH6006, RH6007, RH6009, and RH6016 describe what their rule now reports, with one more case in the examples of the last four.

## Decisions

### The decided outputs

The maintainer decided each output in the run's first question batch, choosing the recommended option each time:

- RH6006 and RH6007 report both sides of their bracket, declarations, types, and attributes included, instead of a new rule for the front side or a report on calls and element accesses only. `void N ()` is as wrong as `N ()`, and one rule for both sides also matches the comma and the member-access dot.
- The space behind `typeof`, `default`, `sizeof`, `checked`, and `unchecked` is RH6006's, not RH6001's, which is about a missing space. The five keywords are a complete list.
- `when` joins RH6001 in front of a `(` only; `when!b`, `case(3)`, `await(t)`, and `is(1)` are not reported.
- The gap in front of `switch`, `with`, and `when` gets a rule of its own, which asks for exactly one space.
- `::` joins RH6016.
- A range's `..` gets a rule of its own; the `..` of a spread element and of a slice pattern is not reported.
- RH6009 reports every `{` except an interpolation's, not only those of an initializer and a property pattern.

### Cases that follow these answers

- **A local function's parameter list** is reported like a method's: it is written the same, and the reason of the answer, that `void N ()` is as wrong as `N ()`, holds for it word for word.
- **The side of a range's `..` without a bound** is not RH6027's. The answer's reason is that a range joins two bounds into one value; on a side without one there is nothing to join, and the space there is needed (`= ..5`, `b ? 1.. : ..2`, `r.End.. switch`) or reported already (`[ ..2]` by RH6007, `[1.. ]` by RH6008).
- **A side with a dot** (`a[1 .. .5]`) is not reported, because three dots in a row do not parse; the formatter keeps that gap for the same reason.

### Two opening braces next to each other share one gap

In `{{1, 2 }`, the outer brace misses the space behind it and the inner one the space in front of it. Both are reported, as the `?` and the `.` of `s ? .Length` are, because each brace is judged on its own. The gap needs one space, so the fixes of both diagnostics together write one.

### RH6009 can report formatted code inside a one-line interpolation before C# 11

There, the formatter cannot break a block, an anonymous object, or a switch expression over several lines, and it decides the space behind such a brace only for an accessor list, an initializer, and a property pattern. `$"{new {X = 1 }.X}"` stays as written and is now reported; the fix corrects it, and the formatter keeps the corrected form. The maintainer asked for every brace, and RH6009 already reports a `{` directly behind the `(` of a pattern, which the formatter keeps too.

### The other side of a brace is decided on its own

RH6009 now checks two sides, so a comment on one side no longer silences the other (SHARED-SPACING-002), as for every rule that checks two sides.

## Alternatives considered

- **New rules for the front side of `(` and `[`, for `::`, or for the space behind `{`** — rejected by the maintainer: each existing rule names the token whose spacing is wrong.
- **RH6001 for the gap in front of `switch`, `with`, and `when`** — rejected by the maintainer: that gap stands on the other side of the keyword.
- **Report only a missing space in front of `switch`, `with`, and `when`** — rejected by the maintainer: the formatter and the other rules ask for exactly one.
- **RH6027 for every `..`, with one space behind a spread's and a slice's** — rejected by the maintainer: they share only the symbol with a range and have the opposite spacing.
- **Report the pairs without a fix** — rejected: each fix changes the whitespace of one gap, so it can be delivered for every reported case.
- **Withhold the RH6009 fix where two opening braces share a gap** — rejected: `{{1, 2 }, {3, 4 } }` is a usual way to write a rectangular array.
