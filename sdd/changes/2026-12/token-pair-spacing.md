# Spacing for token pairs no rule decided

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-SPACE-002, FMT-SPACE-005, FMT-SPACE-006, FMT-SPACE-009, FMT-SPACE-020, FMT-SPACE-022, FMT-SPACE-024, FMT-SPACE-030, FMT-SPACE-034, FMT-SPACE-035, FMT-SPACE-036, FMT-SPACE-037, FMT-SPACE-038, FMT-SPACE-039, FMT-SPACE-040, FMT-SPACE-041 |

## What

The horizontal-spacing phase decides token pairs it used to leave to the author, which it only collapsed (FMT-SPACE-002):

- **FMT-SPACE-034** removes the space in front of the `(` of an argument list — of an invocation, an object creation, a constructor initializer, or a primary-constructor base type — and in front of the `[` of an element access: `M (a)`, `new List<int> ()`, `nameof (a)`, `: base (1)`, `class D(int a) : B (a);`, and `arr [0]` become `M(a)`, `new List<int>()`, `nameof(a)`, `: base(1)`, `class D(int a) : B(a);`, and `arr[0]`.
- **FMT-SPACE-035** removes the space between a keyword and the parenthesis its expression owns — `typeof`, `default`, `sizeof`, `checked`, `unchecked`, `__makeref`, `__reftype`, and `__refvalue`: `typeof (C)`, `default (int)`, and `checked (a + 1)` become `typeof(C)`, `default(int)`, and `checked(a + 1)`.
- **FMT-SPACE-036** removes the space on both sides of the alias qualifier: `global :: System` becomes `global::System`.
- **FMT-SPACE-037** puts one space behind the `{` of an initializer or a property pattern written on one line. FMT-SPACE-009 already puts one in front of the `}`, so `new int[] {1, 2}`, `new[]{1,2}`, and `o is string{Length:1}` become `new int[] { 1, 2 }`, `new[] { 1, 2 }`, and `o is string { Length: 1 }`.
- **FMT-SPACE-038** puts one space between a member's or a local function's modifier and the `(` of a tuple type that starts the declared type — the tuple type itself, or an array, nullable, or pointer type built on it: `public(int, int) G;`, `public(int, int)[] A;`, and `static(int A,int B)M()` become `public (int, int) G;`, `public (int, int)[] A;`, and `static (int A, int B) M()`.
- **FMT-SPACE-039** puts one space in front of a switch expression's `switch`, whatever token ends the expression in front of it: `N(i)switch`, `"x"switch`, `s!switch`, and `r.End..switch` become `N(i) switch`, `"x" switch`, `s! switch`, and `r.End.. switch`.
- **FMT-SPACE-040** removes the space on both sides of a range operator: `s[ .. 1]` and `text[from .. to]` become `s[..1]` and `text[from..to]`. The `..` of a spread element and of a slice pattern is not a range operator and keeps its gap: `[.. items]`. A gap between the range's `..` and a token that touches it with a dot keeps its gap too, so `[.. ..5]`, where the spread's operand is a range without a left operand, stays as written.
- **FMT-SPACE-041** puts one space behind every `when` keyword — of a `case` guard, a switch-expression arm, and a `catch` filter: `when!b`, `when-i > 0`, and `when(b)` become `when !b`, `when -i > 0`, and `when (b)`.
- **FMT-SPACE-005** covers a function pointer's parameter list as well: `delegate* < int, void >` becomes `delegate*<int, void>`.
- **FMT-SPACE-006** covers the dot of an explicit interface specifier as well: `void I . M()` becomes `void I.M()`.

FMT-SPACE-002's rule order gains the new rules behind the existing ones. FMT-SPACE-009, FMT-SPACE-020, FMT-SPACE-022, FMT-SPACE-024, and FMT-SPACE-030 now point to the new rules where they said a gap was not decided, and their examples show the new output. The non-goal that listed these pairs is reduced to the pairs that stay undecided.

## Why

No spacing rule covered these pairs, so the formatter kept the author's separator, and code written without spaces, or with spaces where none belong, read unformatted after a formatter run. Three spacing issues ask for them, and the maintainer decided the outputs:

- thoenissen/Reihitsu#1440 holds the pairs split off from thoenissen/Reihitsu#958: element access and invocation (with `typeof`), `::`, the inside of one-line initializer braces, the explicit-interface dot (decided in question round 5 of thoenissen/Reihitsu#912, Q1 of thoenissen/Reihitsu#1107), and the function pointer's angle brackets (round 9 of thoenissen/Reihitsu#912, SP-Q2 of thoenissen/Reihitsu#1369), and the modifier in front of a tuple type (1.9.0 question round).
- thoenissen/Reihitsu#2179 measured the property-pattern brace, the modifier in front of a tuple type, `)` or `]` in front of `switch`, the one-line array initializer, and the range operator on trivia-free input.
- thoenissen/Reihitsu#2153 asks for the gap behind `when`, which the spec listed as a non-goal.

Several of these gaps are joined by the line-break phase with the minimal separator (FMT-BREAK-031): an argument list (FMT-BREAK-039), an element access (FMT-BREAK-040), a name split at its `::` or at an explicit interface specifier's dot (FMT-BREAK-052), and the gap behind a modifier (FMT-BREAK-041). Joined, `M⏎(a)` came out `M(a)` while `M (a)` written on one line kept its space, and `static⏎(int, int) F()` came out `static(int, int) F()` while the author's `static (int, int) F()` kept its space. With the rules, the output no longer depends on where the author broke the line.

## Visible output changes

### Formatter — argument lists and element access (FMT-SPACE-034)

```csharp
using System;
using System.Collections.Generic;

class C
{
    int this[int i] => i;

    int M(int a, int[] arr, int[][] j, Func<int, int> f, int[] n)
    {
        M (a, arr, j, f, n);

        var l = new List<int> ();
        var g = Array.Empty<int> ();
        var s = nameof (a);
        var e = arr [0] + j[0] [1] + this [a] + f (a);
        var c = n? [0];

        return arr [a];
    }
}
```

Before: unchanged, except `n? [0]`, which becomes `n?[0]`.

After:

```csharp
using System;
using System.Collections.Generic;

class C
{
    int this[int i] => i;

    int M(int a, int[] arr, int[][] j, Func<int, int> f, int[] n)
    {
        M(a, arr, j, f, n);

        var l = new List<int>();
        var g = Array.Empty<int>();
        var s = nameof(a);
        var e = arr[0] + j[0][1] + this[a] + f(a);
        var c = n?[0];

        return arr[a];
    }
}
```

### Formatter — constructor initializers and primary-constructor base types (FMT-SPACE-034)

```csharp
class B
{
    public B(int a)
    {
    }

    public B() : this (0)
    {
    }
}

class D(int a) : B (a);

class E : B
{
    public E() : base (1)
    {
    }
}
```

Before:

```csharp
class B
{
    public B(int a)
    {
    }

    public B()
        : this (0)
    {
    }
}

class D(int a) : B (a);

class E : B
{
    public E()
        : base (1)
    {
    }
}
```

After:

```csharp
class B
{
    public B(int a)
    {
    }

    public B()
        : this(0)
    {
    }
}

class D(int a) : B(a);

class E : B
{
    public E()
        : base(1)
    {
    }
}
```

### Formatter — a keyword's own parenthesis (FMT-SPACE-035)

```csharp
using System.Collections.Generic;

class C
{
    void M(int a)
    {
        var t = typeof (C);
        var u = typeof  (List<int>);
        var d = default (int);
        var c = checked (a + 1);
        var k = unchecked (a + 1);
        var s = sizeof (int);
        var r = __makeref (a);
        var y = __reftype (r);
        var v = __refvalue (r, int);
    }
}
```

Before:

```csharp
using System.Collections.Generic;

class C
{
    void M(int a)
    {
        var t = typeof (C);
        var u = typeof (List<int>);
        var d = default (int);
        var c = checked (a + 1);
        var k = unchecked (a + 1);
        var s = sizeof (int);
        var r = __makeref (a);
        var y = __reftype (r);
        var v = __refvalue (r, int);
    }
}
```

After:

```csharp
using System.Collections.Generic;

class C
{
    void M(int a)
    {
        var t = typeof(C);
        var u = typeof(List<int>);
        var d = default(int);
        var c = checked(a + 1);
        var k = unchecked(a + 1);
        var s = sizeof(int);
        var r = __makeref(a);
        var y = __reftype(r);
        var v = __refvalue(r, int);
    }
}
```

### Formatter — the alias qualifier (FMT-SPACE-036)

```csharp
using X = global ::System.IO;

class C
{
    void M()
    {
        var s = global :: System.String.Empty;
        var t = typeof(global:: System.Int32);
    }
}
```

Before: unchanged.

After:

```csharp
using X = global::System.IO;

class C
{
    void M()
    {
        var s = global::System.String.Empty;
        var t = typeof(global::System.Int32);
    }
}
```

### Formatter — the braces of a one-line initializer or property pattern (FMT-SPACE-037)

```csharp
using System.Collections.Generic;

class P
{
    public int X { get; set; }
}

class C
{
    void M(object o, P t)
    {
        var a = new int[] {1, 2};
        var b = new byte[]{1,2};
        var c = new[]{1,2};
        int[] d = {1, 2 };
        System.Span<int> e = stackalloc int[] {1, 2};
        var f = new Dictionary<int, int>
                {
                    {1, 2}
                };
        var p = o is P{X:1};
        var q = t is {X: 1} r;
        var s = new int[] {};
    }
}
```

Before:

```csharp
using System.Collections.Generic;

class P
{
    public int X { get; set; }
}

class C
{
    void M(object o, P t)
    {
        var a = new int[] {1, 2 };
        var b = new byte[] {1, 2 };
        var c = new[] {1, 2 };
        int[] d = {1, 2 };
        System.Span<int> e = stackalloc int[] {1, 2 };
        var f = new Dictionary<int, int>
                {
                    {1, 2 }
                };
        var p = o is P {X: 1 };
        var q = t is {X: 1 } r;
        var s = new int[] { };
    }
}
```

After:

```csharp
using System.Collections.Generic;

class P
{
    public int X { get; set; }
}

class C
{
    void M(object o, P t)
    {
        var a = new int[] { 1, 2 };
        var b = new byte[] { 1, 2 };
        var c = new[] { 1, 2 };
        int[] d = { 1, 2 };
        System.Span<int> e = stackalloc int[] { 1, 2 };
        var f = new Dictionary<int, int>
                {
                    { 1, 2 }
                };
        var p = o is P { X: 1 };
        var q = t is { X: 1 } r;
        var s = new int[] { };
    }
}
```

### Formatter — a modifier in front of a tuple type (FMT-SPACE-038)

```csharp
class C
{
    public(int, int) G;

    public(int, int)[] A;

    public(int, int)? O;

    public(int, int) P { get; set; }

    static(int A,int B)M()
    {
        return default;
    }

    public static(int, int) operator +(C a, C b)
    {
        return default;
    }

    void N()
    {
        static(int, int) K()
        {
            return default;
        }

        static(int, int)[] L()
        {
            return default!;
        }
    }
}

struct S
{
    public readonly(int, int) M()
    {
        return default;
    }
}
```

Before: unchanged, except `static(int A,int B)M()`, which becomes `static(int A, int B) M()`.

After:

```csharp
class C
{
    public (int, int) G;

    public (int, int)[] A;

    public (int, int)? O;

    public (int, int) P { get; set; }

    static (int A, int B) M()
    {
        return default;
    }

    public static (int, int) operator +(C a, C b)
    {
        return default;
    }

    void N()
    {
        static (int, int) K()
        {
            return default;
        }

        static (int, int)[] L()
        {
            return default!;
        }
    }
}

struct S
{
    public readonly (int, int) M()
    {
        return default;
    }
}
```

### Formatter — the token in front of a switch expression's `switch` (FMT-SPACE-039)

```csharp
class C
{
    int N(int x)
    {
        return x;
    }

    int M(int a, int[] arr)
    {
        var w = N(a)switch { 1 => 2, _ => 3 };

        return arr[0]switch { 1 => 2, _ => w };
    }
}
```

Before:

```csharp
class C
{
    int N(int x)
    {
        return x;
    }

    int M(int a, int[] arr)
    {
        var w = N(a)switch
                {
                    1 => 2,
                    _ => 3
                };

        return arr[0]switch
               {
                   1 => 2,
                   _ => w
               };
    }
}
```

After:

```csharp
class C
{
    int N(int x)
    {
        return x;
    }

    int M(int a, int[] arr)
    {
        var w = N(a) switch
                {
                    1 => 2,
                    _ => 3
                };

        return arr[0] switch
               {
                   1 => 2,
                   _ => w
               };
    }
}
```

Every other token that can end the governing expression gets the space as well:

```csharp
using System;

class C
{
    int N(int x)
    {
        return x;
    }

    void M(int i, string s, int[] arr, Range r)
    {
        var a = N(i)switch { _ => 1 };
        var b = arr[0]switch { _ => 1 };
        var c = "x"switch { _ => 1 };
        var d = $"x"switch { _ => 1 };
        var e = """x"""switch { _ => 1 };
        var f = 'c'switch { _ => 1 };
        var g = 1.5switch { _ => 1 };
        var h = s!switch { _ => 1 };
        var j = i++switch { _ => 1 };
        var k = i--switch { _ => 1 };
        var l = new[] { 1 }switch { _ => 1 };
        var m = i switch { _ => 1 }switch { _ => 1 };
        var n = r.End..switch { _ => 1 };
    }
}
```

Before:

```csharp
using System;

class C
{
    int N(int x)
    {
        return x;
    }

    void M(int i, string s, int[] arr, Range r)
    {
        var a = N(i)switch
                {
                    _ => 1
                };
        var b = arr[0]switch
                {
                    _ => 1
                };
        var c = "x"switch
                {
                    _ => 1
                };
        var d = $"x"switch
                {
                    _ => 1
                };
        var e = """x"""switch
                {
                    _ => 1
                };
        var f = 'c'switch
                {
                    _ => 1
                };
        var g = 1.5switch
                {
                    _ => 1
                };
        var h = s!switch
                {
                    _ => 1
                };
        var j = i++switch
                {
                    _ => 1
                };
        var k = i--switch
                {
                    _ => 1
                };
        var l = new[] { 1 }switch
                {
                    _ => 1
                };
        var m = i switch
                {
                    _ => 1
                }switch
                {
                    _ => 1
                };
        var n = r.End..switch
                {
                    _ => 1
                };
    }
}
```

After:

```csharp
using System;

class C
{
    int N(int x)
    {
        return x;
    }

    void M(int i, string s, int[] arr, Range r)
    {
        var a = N(i) switch
                {
                    _ => 1
                };
        var b = arr[0] switch
                {
                    _ => 1
                };
        var c = "x" switch
                {
                    _ => 1
                };
        var d = $"x" switch
                {
                    _ => 1
                };
        var e = """x""" switch
                {
                    _ => 1
                };
        var f = 'c' switch
                {
                    _ => 1
                };
        var g = 1.5 switch
                {
                    _ => 1
                };
        var h = s! switch
                {
                    _ => 1
                };
        var j = i++ switch
                {
                    _ => 1
                };
        var k = i-- switch
                {
                    _ => 1
                };
        var l = new[] { 1 } switch
                {
                    _ => 1
                };
        var m = i switch
                {
                    _ => 1
                } switch
                {
                    _ => 1
                };
        var n = r.End.. switch
                {
                    _ => 1
                };
    }
}
```

### Formatter — the range operator (FMT-SPACE-040)

```csharp
using System.Collections.Generic;

class C
{
    void M(string s, string text, int from, int to, int[] arr, List<int> items)
    {
        var a = s[ .. 1];
        var b = text[from .. to];
        var c = s[^1 ..];
        var d = s[.. ^1];
        var e = arr[0 .. 2];
        List<int> f = [.. items];
        var g = arr is [1, .. var rest];
    }
}
```

Before: unchanged, except `s[ .. 1]`, which becomes `s[.. 1]`.

After:

```csharp
using System.Collections.Generic;

class C
{
    void M(string s, string text, int from, int to, int[] arr, List<int> items)
    {
        var a = s[..1];
        var b = text[from..to];
        var c = s[^1..];
        var d = s[..^1];
        var e = arr[0..2];
        List<int> f = [.. items];
        var g = arr is [1, .. var rest];
    }
}
```

A spread element whose operand is a range:

```csharp
using System;
using System.Collections.Generic;

static class RangeEnumeration
{
    public static IEnumerator<int> GetEnumerator(this Range range)
    {
        for (var i = range.Start.Value; i < range.End.Value; i++)
        {
            yield return i;
        }
    }
}

class C
{
    void M(int n)
    {
        List<int> a = [.. ..5];
        List<int> b = [..  .. n];
        List<int> c = [.. 1 .. n];
    }
}
```

Before: unchanged, except `[..  .. n]`, which becomes `[.. .. n]`, and `[.. 1 .. n]`, which stays.

After:

```csharp
using System;
using System.Collections.Generic;

static class RangeEnumeration
{
    public static IEnumerator<int> GetEnumerator(this Range range)
    {
        for (var i = range.Start.Value; i < range.End.Value; i++)
        {
            yield return i;
        }
    }
}

class C
{
    void M(int n)
    {
        List<int> a = [.. ..5];
        List<int> b = [.. ..n];
        List<int> c = [.. 1..n];
    }
}
```

A range next to another dot (the input parses but does not compile, because a range or a `double` is no `Index`):

```csharp
class C
{
    void M(int[] a)
    {
        var p = a[.. ..];
        var q = a[1 .. ..2];
        var r = a[.. .. 2];
        var t = a[1 .. .5];
    }
}
```

Before: unchanged.

After:

```csharp
class C
{
    void M(int[] a)
    {
        var p = a[.. ..];
        var q = a[1.. ..2];
        var r = a[.. ..2];
        var t = a[1.. .5];
    }
}
```

### Formatter — the gap behind `when` (FMT-SPACE-041)

```csharp
class W
{
    int M(int i, bool b)
    {
        switch (i)
        {
            case 2 when!b:
                return 8;
            case 3 when-i > 0:
                return 9;
        }

        try
        {
        }
        catch (System.Exception) when(b)
        {
        }

        return i switch
               {
                   int when(b) => 10,
                   _ => 0,
               };
    }
}
```

Before: unchanged.

After:

```csharp
class W
{
    int M(int i, bool b)
    {
        switch (i)
        {
            case 2 when !b:
                return 8;
            case 3 when -i > 0:
                return 9;
        }

        try
        {
        }
        catch (System.Exception) when (b)
        {
        }

        return i switch
               {
                   int when (b) => 10,
                   _ => 0,
               };
    }
}
```

### Formatter — a function pointer's parameter list (FMT-SPACE-005)

```csharp
unsafe class C
{
    delegate* < int, void > _f;
    delegate* unmanaged[Cdecl] < int, void > _g;
    delegate* managed <int> _h;
}
```

Before: unchanged.

After:

```csharp
unsafe class C
{
    delegate*<int, void> _f;
    delegate* unmanaged[Cdecl]<int, void> _g;
    delegate* managed<int> _h;
}
```

### Formatter — the dot of an explicit interface specifier (FMT-SPACE-006)

```csharp
interface I
{
    void M();

    int P { get; }
}

class C : I
{
    void I . M()
    {
    }

    int I .P => 1;
}
```

Before: unchanged.

After:

```csharp
interface I
{
    void M();

    int P { get; }
}

class C : I
{
    void I.M()
    {
    }

    int I.P => 1;
}
```

RH6016 reports both dots of the input; formatted code no longer raises it there.

### Formatter — lines aligned to a token that moves

A token that moves one column with the new spacing moves every line the indentation phase aligns to it: the operator of a wrapped binary expression aligned under its first operand, and an argument aligned under the first argument.

```csharp
class C
{
    bool M(int[] arr, int i, bool b)
    {
        var y = arr [i +
                     1];

        switch (i)
        {
            case 1 when(b &&
                        b):
                return y > 0;
        }

        return F (i,
                  b);
    }

    static bool F(int i, bool b)
    {
        return b;
    }
}
```

Before:

```csharp
class C
{
    bool M(int[] arr, int i, bool b)
    {
        var y = arr [i
                     + 1];

        switch (i)
        {
            case 1 when(b
                        && b):
                return y > 0;
        }

        return F (i,
                  b);
    }

    static bool F(int i, bool b)
    {
        return b;
    }
}
```

After:

```csharp
class C
{
    bool M(int[] arr, int i, bool b)
    {
        var y = arr[i
                    + 1];

        switch (i)
        {
            case 1 when (b
                         && b):
                return y > 0;
        }

        return F(i,
                 b);
    }

    static bool F(int i, bool b)
    {
        return b;
    }
}
```

### Code fixes

A code fix that formats a node through the formatter writes the new spacing inside the part of the node it formats, as formatting the document does; a fix that keeps a part as written keeps its gaps as written. For example, RH3202 formats the method whose expression body it converts:

```csharp
class C
{
    int M(int[] a, object o, string s, int i) => o is string{Length:1} ? a [i] : F (s[1 .. 2].Length)switch { 1 => new int[] {1}[0], _ => 0 };

    static int F(int x)
    {
        return x;
    }
}
```

Before:

```csharp
class C
{
    int M(int[] a, object o, string s, int i)
    {
        return o is string {Length: 1 }
                   ? a [i]
                   : F (s[1 .. 2].Length)switch
                     {
                         1 => new int[] {1 }[0],
                         _ => 0
                     };
    }

    static int F(int x)
    {
        return x;
    }
}
```

After:

```csharp
class C
{
    int M(int[] a, object o, string s, int i)
    {
        return o is string { Length: 1 }
                   ? a[i]
                   : F(s[1..2].Length) switch
                     {
                         1 => new int[] { 1 }[0],
                         _ => 0
                     };
    }

    static int F(int x)
    {
        return x;
    }
}
```

No rule page changes: the formatter is not described on rule pages, and what the analyzers report does not change. The spacing rules RH6001 to RH6024 report nothing in any of the outputs above.

## Decisions

### The decided outputs

The maintainer decided each output in an earlier question round, recorded on the issues: the element access, invocation, `typeof`, `::`, and initializer-brace pairs with thoenissen/Reihitsu#958 and thoenissen/Reihitsu#1440; the explicit-interface dot in Q1 of thoenissen/Reihitsu#1107; the function pointer's angle brackets in SP-Q2 of thoenissen/Reihitsu#1369; and, in the 1.9.0 question round, the modifier in front of a tuple type, the property-pattern brace, `)` or `]` in front of `switch`, the range operator with the spread element keeping its space, and one space behind every `when` keyword.

### Answers of the run's question batch

The maintainer answered three questions the issues left open (answer A each):

- **Constructor initializers and primary-constructor base types are argument lists like any other.** FMT-SPACE-034 makes `: this (0)`, `: base (1)`, and `class D(int a) : B (a);` tight, as `new B (1)` is. An attribute's argument list is not part of this change.
- **Every keyword that owns its parenthesis is written as `typeof` is.** FMT-SPACE-035 covers `default`, `sizeof`, `checked`, `unchecked`, `__makeref`, `__reftype`, and `__refvalue` besides `typeof`, so `default (int)` does not stay apart next to `typeof(C)`. `nameof` and `__arglist` are invocations and FMT-SPACE-034's.
- **One space in front of every switch expression's `switch`.** FMT-SPACE-039 decides the gap whatever token ends the governing expression — `)`, `]`, `}`, a literal, the end of an interpolated string, a postfix `!`, `++`, or `--`, or the `..` of a range without a right operand — not only behind `)` and `]`. It decides before FMT-SPACE-040, so `r.End..switch` becomes `r.End.. switch` while every range keeps its tight bounds.

### A gap next to a dot keeps its spacing

FMT-SPACE-040 does not decide the gap on a side of a range's `..` when the token on that side touches the `..` with a dot — the token in front ends with `.`, or the token behind starts with `.`: removing that gap would put three dots in a row, which the lexer reads as one token the compiler rejects (CS8635), so the gap keeps the author's spacing, collapsed, and the range's other gap is still removed. The spread element is the case that compiles: `[.. ..5]` stays `[.. ..5]`, which also follows the maintainer's answer on thoenissen/Reihitsu#2179 — only the range operator is tight, a spread element keeps its space. The other neighbours — the `..` of a range in front of or behind another range's `..`, and a real literal such as `.5` — occur only in inputs that do not compile, but the formatter refuses only syntax errors, so it must not turn them into a file that does not parse: `a[1 .. ..2]` becomes `a[1.. ..2]`, and `a[1 .. .5]` becomes `a[1.. .5]`. The boundary is stated by the dot that touches the `..`, not by the kinds of neighbour found so far, so the rule needs no list of them.

### The modifier rule follows the token in front of the type

FMT-SPACE-038 applies whenever the declared type starts with the `(` of a tuple type, not only when the type is itself a tuple type: `public(int, int)[] A;`, `public(int, int)? O;`, and a local `static(int, int)[] K()` get the space as `public(int, int) G;` does. This follows the decided reason — the modifier is a keyword in front of a type — which gives one output whatever the tuple type is built into, as FMT-SPACE-024 already writes `this (int, int)[] t` for a parameter. A tuple type further inside the type, as in `public List<(int, int)> L;`, does not stand behind the modifier.

### Not in this change

What the analyzers report does not change. thoenissen/Reihitsu#1440 leaves the analyzers to a later change, and its request to check RH6021's exemption of conditional and named-argument colons for consistency is not part of this change.

### One requirement per decision

Each pair is its own requirement with its own reason, apart from two extensions: the function pointer's parameter list joins FMT-SPACE-005, whose angle brackets it shares, and the explicit-interface dot joins FMT-SPACE-006, whose name-path dots it shares. The space behind `when` is a requirement of its own beside FMT-SPACE-020, which decides the space in front of it, as FMT-SPACE-033 is beside the keyword rule.

### The rules come last in the order

The new rules stand behind every existing rule in FMT-SPACE-002's order. Where an existing rule decides one of their pairs, it gives the same output: FMT-SPACE-012 and FMT-SPACE-028 make `new()` and `with()` tight, FMT-SPACE-009 writes the space inside an empty initializer, FMT-SPACE-012 puts a space behind the member modifier `new`, and FMT-SPACE-031 puts one behind `when` or a modifier in front of an identifier written with `@`. Which code carries each rule is left to the implementation, as long as the output is the one stated.

## Alternatives considered

- **Keep the pairs collapse-only, as the non-goal stated** — rejected by the maintainer: `arr [0]`, `{1, 2 }`, and `when(b)` read unformatted after a formatter run.
- **One space in front of the `(` and `[` instead of none** — rejected: the line-break phase already joins these parts without a space (FMT-BREAK-039, FMT-BREAK-040), and the maintainer decided `M(a)` and `arr[0]`.
- **Tighten the `..` of a spread element and a slice pattern too** — rejected by the maintainer: they stand in front of a whole element or pattern, not between two bounds, and keep their space.
- **Keep the space in front of a constructor initializer's and a base type's argument list** — rejected by the maintainer: they pass arguments to a constructor as `new B(1)` does, and the line-break phase already joins `base⏎(1)` to `base(1)`.
- **Tighten only `typeof`, leaving `default`, `sizeof`, `checked`, and `unchecked` as written** — rejected by the maintainer: each owns its parenthesis as `typeof` does.
- **Put the space in front of `switch` only behind `)` and `]`** — rejected by the maintainer: `"x"switch`, `s!switch`, and `}switch` glue the keyword to the expression as `N(i)switch` does, and `r.End.. switch` would lose its space to the range rule.
