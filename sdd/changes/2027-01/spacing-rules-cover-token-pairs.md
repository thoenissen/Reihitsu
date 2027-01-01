# The spacing rules report the token pairs the formatter spaces

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | RH6001-001, RH6001-002, RH6006-002, RH6006-003, RH6007-002, RH6007-003, RH6009-003, RH6009-004, RH6016-001, FMT-SPACE-037 (changed); RH6006-004, RH6006-005, RH6006-006, RH6007-004, RH6007-005, RH6009-005, RH6009-006 (new); RH6026-001 to RH6026-004 and RH6027-001 to RH6027-004 (new rules); wording or examples only: RH6001-004, RH6009-001, RH6009-002, RH6016-002, RH6016-004, FMT-BREAK-044, FMT-SPACE-002, FMT-SPACE-009, FMT-SPACE-022 |
| Depends on | [Spacing for token pairs no rule decided](../2026-12/token-pair-spacing.md), [Spacing rules do not report a gap that touches a comment](../2026-12/spacing-next-to-comments.md) |

## What

- **RH6006 "Opening parenthesis must be spaced correctly"** also reports whitespace in front of a `(` that belongs to what stands in front of it: an argument list, a parameter list except a lambda's, the `new()` constraint, and the parenthesis of `typeof`, `default`, `sizeof`, `checked`, and `unchecked`.
- **RH6007 "Opening square brackets must be spaced correctly"** also reports whitespace in front of the `[` of an element access, an array type or size, an indexer's parameters, a fixed-size buffer's size, and a function pointer's calling conventions.
- **RH6001 "Keywords must be spaced correctly"** also reports a `when` directly followed by a `(`.
- **RH6009 "Opening braces must be spaced correctly"** also reports a missing space behind a `{`, except behind an interpolation's and in front of a `;`.
- **RH6016 "Member access symbols must be spaced correctly"** also reports a `::` with whitespace on either side.
- **A new rule, RH6026 "Keywords must be preceded by exactly one space"**, reports the `switch` of a switch expression, the `with` of a `with` expression, and a `when` without exactly one space in front of it.
- **A new rule, RH6027 "Range operators must be spaced correctly"**, reports a range's `..` with whitespace between it and a bound.
- **The formatter** writes one space behind every `{` but an interpolation's, no longer only behind that of an accessor list, an initializer, or a property pattern. This changes its output only inside an interpolation of a non-verbatim string before C# 11, the one place where another brace keeps the code behind it on its line.
- **Every new diagnostic has a code fix with Fix All**, which changes nothing but the reported gap.

Not changed: the options, exit codes, and messages of the command-line tool, and the Playground page, beyond the formatter output they pass on; a gap with a line break or with a comment next to the token, which no spacing rule reports; and the message and the title of every existing rule and code fix.

## Why

The formatter writes a decided gap for each of these pairs, but no rule reported a wrong one, so a project that runs only the analyzers saw no diagnostic and no fix. Several rules also checked one side of their token only: `{1, 2}` was reported at its `}` and not at its `{`, and `M ( a)` behind its `(` and not in front of it.

The formatter itself left one of these gaps undecided: behind the `{` of a block, an anonymous object, or a switch expression that has to stay on one line, it kept `{X = 1 }`, and wrote `{i++; }` where it added the braces. RH6009 now reports that, so formatting would have created a diagnostic.

## Visible output changes

In each entry about a rule, the first block is the input, and the marks in it are the diagnostics reported after the change; before it, none of them is reported and no fix is offered. The second block is what the code fixes write.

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

        Action<int> q = delegate{|RH6006: |}(int y)
                        {
                        };
        Func<int, int> f = static (y) => y;

        void L{|RH6006: |}(int y)
        {
        }

        return M{|RH6006: |}(a, l);
    }
}

class C
{
}

class G<T>
    where T : new{|RH6006: |}()
{
}

static class E
{
    extension{|RH6006: |}(string s)
    {
    }
}

union U{|RH6006: |}(int, string);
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

        Action<int> q = delegate(int y)
                        {
                        };
        Func<int, int> f = static (y) => y;

        void L(int y)
        {
        }

        return M(a, l);
    }
}

class C
{
}

class G<T>
    where T : new()
{
}

static class E
{
    extension(string s)
    {
    }
}

union U(int, string);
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
        Action i = () => {; };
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
        Action i = () => {; };
        var h = $"{a}";
    }
}
```

In `c`, the second brace was reported before as well, because the first one stands directly in front of it; the first is new. The `{` in front of the `;` of `i` is not reported, because RH6003 allows no space there.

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
        Range e = N(1.. );
        List<int> f = [..items];
        var g = arr is [1, ..var rest];
    }

    static Range N(Range r)
    {
        return r;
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
        Range e = N(1.. );
        List<int> f = [..items];
        var g = arr is [1, ..var rest];
    }

    static Range N(Range r)
    {
        return r;
    }
}
```

A side without a bound keeps the diagnostics of the token there, unchanged from before, and gets none from RH6027:

```csharp
using System;

class C
{
    static int N(Range r)
    {
        return 1;
    }

    void M(int[] a, bool b)
    {
        var c = a[{|RH6007: |}..2];
        var d = a[1..{|RH6008: |}];
        var e = N({|RH6006: |}..2);
        var f = N(1.. );
        var g = (1.. {|RH6002:,|} 2);
        var h = b ? 1.. : ..2;
        var i = a[{|RH6007: |}{|RH6027:..|} 2];
    }
}
```

Of these, only the RH6027 of `i` is new. The fixes of all the rules together write:

```csharp
using System;

class C
{
    static int N(Range r)
    {
        return 1;
    }

    void M(int[] a, bool b)
    {
        var c = a[..2];
        var d = a[1..];
        var e = N(..2);
        var f = N(1.. );
        var g = (1.., 2);
        var h = b ? 1.. : ..2;
        var i = a[..2];
    }
}
```

### Formatter — the space behind an opening brace in a one-line interpolation before C# 11

Compiled as C# 10:

```csharp
using System;

class C
{
    static int N(Action f)
    {
        return 1;
    }

    void M(int i)
    {
        var a = $"{N(() => { if (i > 0) i++; })}";
        var b = $"{new {X = 1 }.X}";
        var c = $"{i switch {1 => 2, _ => 3 }}";
        var d = $"{N(delegate {i++; })}";
        var e = $"{N(() => { ; })}";
        var f = $"{i}";
    }
}
```

Before:

```csharp
using System;

class C
{
    static int N(Action f)
    {
        return 1;
    }

    void M(int i)
    {
        var a = $"{N(() => { if (i > 0) {i++; } })}";
        var b = $"{new {X = 1 }.X}";
        var c = $"{i switch {1 => 2, _ => 3 }}";
        var d = $"{N(delegate {i++; })}";
        var e = $"{N(() => {; })}";
        var f = $"{i}";
    }
}
```

After:

```csharp
using System;

class C
{
    static int N(Action f)
    {
        return 1;
    }

    void M(int i)
    {
        var a = $"{N(() => { if (i > 0) { i++; } })}";
        var b = $"{new { X = 1 }.X}";
        var c = $"{i switch { 1 => 2, _ => 3 }}";
        var d = $"{N(delegate { i++; })}";
        var e = $"{N(() => {; })}";
        var f = $"{i}";
    }
}
```

Compiled as C# 11 or later, the formatter breaks `a` to `e` over several lines, as before.

### Code fixes that format such an interpolation

A code fix that formats the node it changes writes the same space when that node holds such an interpolation. Found by running the fixes on code of this kind, compiled as C# 10: RH2001, RH3202, RH3203, RH3205 to RH3210, RH5111, RH5112, RH5201, RH5205, RH5206, RH5207, RH5301, RH5302, RH5401, RH5408, RH5419, and RH7101. For RH3202:

```csharp
using System;

class C
{
    static int N(Action f)
    {
        return 1;
    }

    string M(int i) => $"{N(() => {i++; })}";
}
```

Before:

```csharp
using System;

class C
{
    static int N(Action f)
    {
        return 1;
    }

    string M(int i)
    {
        return $"{N(() => {i++; })}";
    }
}
```

After:

```csharp
using System;

class C
{
    static int N(Action f)
    {
        return 1;
    }

    string M(int i)
    {
        return $"{N(() => { i++; })}";
    }
}
```

The fixes of the other rules named change their result in the same way: `{i++; }` in it becomes `{ i++; }`.

### The texts of the new rules and the rule pages

| Rule | Title and message | Code-fix title |
|---|---|---|
| RH6026 | Keywords must be preceded by exactly one space | Fix space in front of keyword |
| RH6027 | Range operators must be spaced correctly | Fix range operator spacing |

Both rules get a page of their own, which says:

| Page | Section | Text |
|---|---|---|
| RH6026 | Description | The `switch` of a switch expression, the `with` of a `with` expression, and `when` must be separated from the code in front of them on the same line by exactly one space. |
| RH6026 | How to fix it | Use a single space in front of the keyword. |
| RH6027 | Description | No space may appear between the range operator `..` and its bounds. |
| RH6027 | How to fix it | Remove the spaces around the range operator. |

The pages of the existing rules describe what their rule now reports:

| Page | Section | Before | After |
|---|---|---|---|
| RH6001 | Description | The rule covers `if`, `while`, `for`, `foreach`, `switch`, `catch`, `fixed`, `lock`, `using`, `return`, and `throw`. | The rule covers `if`, `while`, `for`, `foreach`, `switch`, `catch`, `fixed`, `lock`, `using`, `return`, `throw`, and `when`. |
| RH6006 | Description | No space may appear immediately after an opening parenthesis. | The same, and: No space may appear in front of one either when the parenthesis belongs to what stands before it: the arguments of a call, an object creation, or an attribute, the parameters of a type, a member, a local function, or an anonymous method, and the parentheses of `typeof`, `default`, `sizeof`, `checked`, and `unchecked`. |
| RH6006 | How to fix it | Remove the space immediately after the opening parenthesis. | Remove the space next to the opening parenthesis. |
| RH6007 | Description | No space may appear immediately after an opening square bracket `[`. | The same, and: No space may appear in front of the bracket either when it belongs to what stands before it: an element access (`values[0]`), an array type or size (`int[]`), or the parameters of an indexer (`this[int index]`). |
| RH6007 | How to fix it | Remove the space immediately after the opening square bracket. | Remove the space next to the opening square bracket. |
| RH6009 | Description | An opening brace `{` must be separated by a space from whatever precedes it on the same line. | An opening brace `{` must be separated by a space from whatever precedes it and from whatever follows it on the same line. |
| RH6009 | How to fix it | Insert a single space before the opening brace. | Insert a single space on the side of the opening brace where it is missing. |
| RH6016 | Description | The rule covers the member access operator `.`, the `?` that opens a conditional access (`?.` and `?[`), and the pointer member access operator `->`. | The rule covers the member access operator `.`, the `?` that opens a conditional access (`?.` and `?[`), the pointer member access operator `->`, and the `::` behind an alias such as `global`. |

The reasons on the pages of RH6001, RH6006, RH6007, and RH6009 cover the new cases as well, and the examples on the pages of RH6006, RH6007, RH6009, and RH6016 show one.

## Decisions

### The decided outputs

The maintainer decided each output in three question batches, choosing the recommended option each time. The first batch:

- RH6006 and RH6007 report both sides of their bracket, declarations, types, and attributes included, instead of a new rule for the front side or a report on calls and element accesses only. `void N ()` is as wrong as `N ()`, and one rule for both sides also matches the comma and the member-access dot.
- The space behind `typeof`, `default`, `sizeof`, `checked`, and `unchecked` is RH6006's, not RH6001's, which is about a missing space. The five keywords are a complete list.
- `when` joins RH6001 in front of a `(` only; `when!b`, `case(3)`, `await(t)`, and `is(1)` are not reported.
- The gap in front of `switch`, `with`, and `when` gets a rule of its own, which asks for exactly one space.
- `::` joins RH6016.
- A range's `..` gets a rule of its own, RH6027, with the title and message `Range operators must be spaced correctly`; the `..` of a spread element and of a slice pattern is not reported.
- RH6009 reports every `{` except an interpolation's, not only those of an initializer and a property pattern.

The second batch:

- RH6006 also reports the parentheses of a local function, an anonymous method, an extension block, and a union, and the `new()` constraint: each belongs to the name or keyword in front of it as a method's does. With the first batch, the list is complete.
- RH6027 reports only a side of a range that has a bound. A space on the other side belongs to the bracket or the comma there, whose own rule reports it.
- RH6009 does not report a `{` directly followed by a `;`, and RH6003 stays as it is. No other token but the `}` raises the question.
- The formatter writes the space behind every `{` except an interpolation's, also inside a one-line interpolation before C# 11, and RH6009 reports a brace without it. Otherwise running the formatter would create a diagnostic.
- The title and message of RH6026 are `Keywords must be preceded by exactly one space`. They say "exactly one space", as RH6005's do; "a space" would tell the user of `i  switch` nothing. Its code-fix title is `Fix space in front of keyword`.

The third batch:

- The code-fix title of RH6027 is `Fix range operator spacing`.
- The pages of RH6001, RH6006, RH6007, RH6009, RH6016, RH6026, and RH6027 read as listed above, with their examples. They leave out rare cases, which the specs list: the page of RH6009 does not say that the braces of an interpolated string are not covered, and the page of RH6027 does not say so of the `..` of a spread element and of a slice pattern.

### Cases that follow these answers

- **A side with a dot** (`a[1 .. .5]`) is not reported, because three dots in a row do not parse; the formatter keeps that gap for the same reason.
- **A documentation comment behind the brace** in such an interpolation (`{ /** d */   i++; }`): the formatter now decides the pair of the brace and the token behind it, so the gap behind the comment becomes one space, as FMT-BREAK-044 states for a decided pair. Before, it stayed as written.

### Two opening braces next to each other share one gap

In `{{1, 2 }`, the outer brace misses the space behind it and the inner one the space in front of it. Both are reported, as the `?` and the `.` of `s ? .Length` are, because each brace is judged on its own. The gap needs one space, so the fixes of both diagnostics together write one.

### One requirement for the space behind a brace

FMT-SPACE-037 is widened from two kinds of braces to every opening brace instead of getting a neighbour for the rest: it is one decision with one reason. The `{` of an accessor list stays FMT-SPACE-022's, which also decides the gap between two accessors.

### The other side of a brace is decided on its own

RH6009 now checks two sides, so a comment on one side no longer silences the other (SHARED-SPACING-002), as for every rule that checks two sides.

## Alternatives considered

- **New rules for the front side of `(` and `[`, for `::`, or for the space behind `{`** — rejected by the maintainer: each existing rule names the token whose spacing is wrong.
- **RH6001 for the gap in front of `switch`, `with`, and `when`** — rejected by the maintainer: that gap stands on the other side of the keyword.
- **Report only a missing space in front of `switch`, `with`, and `when`** — rejected by the maintainer: the formatter and the other rules ask for exactly one.
- **RH6027 for every `..`, with one space behind a spread's and a slice's** — rejected by the maintainer: they share only the symbol with a range and have the opposite spacing.
- **RH6027 for a side without a bound as well** — rejected by the maintainer: `a[ ..2]` would get two diagnostics for one space.
- **RH6009 for `{; }`, with RH6003 no longer reporting `{ ; }`** — rejected by the maintainer: a `;` takes no space in front of it anywhere else on a line except behind a label.
- **Leave the formatter as it is and let RH6009 report its output, or exempt such an interpolation from RH6009** — rejected by the maintainer: running the formatter would create the diagnostic, or the rule would need the language version and the position in the string.
- **Report the pairs without a fix** — rejected: each fix changes the whitespace of one gap, so it can be delivered for every reported case.
- **Withhold the RH6009 fix where two opening braces share a gap** — rejected: `{{1, 2 }, {3, 4 } }` is a usual way to write a rectangular array.
