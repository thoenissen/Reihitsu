# No space in front of the opening bracket of a type, a declaration, or an attribute

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-039, FMT-INDENT-031, FMT-SPACE-002, FMT-SPACE-021, FMT-SPACE-024, FMT-SPACE-027, FMT-SPACE-043 |

## What

The formatter removes the whitespace in front of the `(` or the `[` that opens an array rank specifier, a function pointer's calling-convention list, an indexer declaration's parameter list, the size of a fixed-size buffer, an attribute's argument list, or a parameter list other than a lambda's, a union's list of case types included (FMT-SPACE-043). Until now, no rule decided these gaps, so each kept what the author wrote, with several spaces collapsed to one (FMT-SPACE-002).

FMT-SPACE-002 names the new rule in its order. FMT-BREAK-039, FMT-SPACE-021, FMT-SPACE-024, and FMT-SPACE-027 change only in wording: they leave a gap they do not decide to FMT-SPACE-043.

## Why

The formatter already decided the gap in front of `(` and `[` for invocations, object creations, element accesses, and `typeof`, and left the same pairs in declarations, types, and attributes to the author. The output therefore depended on whether the author typed a space, and on where a line break stood: the line-break phase joins `void N⏎()` to `void N()`, while `void N ()` kept its gap.

## Visible output changes

### Formatter — types, declarations, and attributes (FMT-SPACE-043)

```csharp
using System;

class C
{
    int [] _a = new int [3];

    int this [int i] => i;

    [Obsolete ("x")]
    C (int x)
    {
    }

    ~C ()
    {
    }

    delegate void D (int x);

    void N ((int, int) [] t, int? [] n, params int [] xs)
    {
        Span<int> s = stackalloc int [3];
        Action<int> a = delegate (int x) { };
        int[] [] j = new int [2] [];
        var o = typeof(int []);

        void L (int y)
        {
        }
    }

    void M<T> (T t)
    {
    }

    public static C operator + (C a, C b)
    {
        return a;
    }

    public static implicit operator int (C c)
    {
        return 0;
    }

    public static explicit operator (int, int) (C c)
    {
        return default;
    }
}

static class E
{
    extension (string s)
    {
    }
}

record R (int X);

class K (int a)
{
    public int P => a;
}

struct S (int a)
{
    public int P => a;
}

union U (int, string);
```

Before: every gap in front of a `(` or `[` above is kept as written, and the body of the anonymous method is laid out as below. The code written without these spaces already stays tight.

After:

```csharp
using System;

class C
{
    int[] _a = new int[3];

    int this[int i] => i;

    [Obsolete("x")]
    C(int x)
    {
    }

    ~C()
    {
    }

    delegate void D(int x);

    void N((int, int)[] t, int?[] n, params int[] xs)
    {
        Span<int> s = stackalloc int[3];
        Action<int> a = delegate(int x)
                        {
                        };
        int[][] j = new int[2][];
        var o = typeof(int[]);

        void L(int y)
        {
        }
    }

    void M<T>(T t)
    {
    }

    public static C operator +(C a, C b)
    {
        return a;
    }

    public static implicit operator int(C c)
    {
        return 0;
    }

    public static explicit operator (int, int)(C c)
    {
        return default;
    }
}

static class E
{
    extension(string s)
    {
    }
}

record R(int X);

class K(int a)
{
    public int P => a;
}

struct S(int a)
{
    public int P => a;
}

union U(int, string);
```

### Formatter — a fixed-size buffer and a calling convention (FMT-SPACE-043)

```csharp
unsafe struct F
{
    public fixed int _b [4];
    public delegate* unmanaged [Cdecl]<int, void> _f;
}
```

Before: unchanged.

After:

```csharp
unsafe struct F
{
    public fixed int _b[4];
    public delegate* unmanaged[Cdecl]<int, void> _f;
}
```

### Formatter — an interface's parameter list (FMT-SPACE-043)

The input parses but does not compile (CS9122):

```csharp
interface I (int a)
{
    void M();
}
```

Before: unchanged.

After:

```csharp
interface I(int a)
{
    void M();
}
```

### Formatter — a comment in front of an attribute's argument list (FMT-SPACE-013, FMT-SPACE-043)

```csharp
using System;

class C
{
    [Obsolete /* c */ ("x")]
    void M()
    {
    }
}
```

Before: unchanged.

After:

```csharp
using System;

class C
{
    [Obsolete /* c */("x")]
    void M()
    {
    }
}
```

FMT-SPACE-013 applies a rule's decision behind the last comment of a gap. The calling-convention list of a function pointer behaves alike where the comment is not refused, as in a cast: `(delegate* unmanaged /* c */ [Cdecl]<void>)p` becomes `(delegate* unmanaged /* c */[Cdecl]<void>)p`.

### Code fixes

A code fix writes the tight form only in the code it lays out as the formatter does (SHARED-FIX-007); code it keeps as written keeps its gaps. RH3202 shows both, because it keeps the member's signature and lays out the block body it writes (SHARED-BODY-003):

```csharp
using System;

class C
{
    int [] M (int n) => Get(() => { int [] a = new int [n]; });

    int[] Get(Action a)
    {
        return null;
    }
}
```

Before, `M` becomes:

```csharp
    int [] M (int n)
    {
        return Get(() =>
                   {
                       int [] a = new int [n];
                   });
    }
```

After, `M` becomes:

```csharp
    int [] M (int n)
    {
        return Get(() =>
                   {
                       int[] a = new int[n];
                   });
    }
```

No rule page changes: no analyzer rule reports these gaps, and the formatter is not described on rule pages.

## Decisions

### No space in front of these brackets

The maintainer chose the tight form (thoenissen/Reihitsu#2357, answer 1A) for a complete list: array rank specifiers, an indexer declaration's `[`, an attribute's argument list, and the parameter list of a method, a constructor, a destructor, a local function, an operator, a conversion operator, a delegate, a record's or a class's primary constructor, an extension block, and an anonymous method. The space of `stackalloc [] { 1, 2 }`, the one behind `new` in `new (int, int)[2]`, and the one between `operator` and its symbol stay.

### A struct's primary constructor and a union's case types

The maintainer added both to the list, since they are written like a class's and a record's (answer 1A of the run's question round).

### An interface's parameter list

The maintainer added it to the list, as the only further addition (question 4, answer A, of the run's second question round): `interface I (int a)` becomes `interface I(int a)`, although it parses but does not compile (CS9122). FMT-SPACE-043 therefore names the parameter list of a type declaration, whatever its keyword.

### A fixed-size buffer and a calling convention

The maintainer added both to the list (answer 2A of the run's question round).

### Decided by the list the bracket opens

The requirement is stated by the list that the bracket opens in the syntax tree, not by the token in front of the bracket, which can be a name, a keyword, an operator's symbol, or the end of a type. It is a requirement of its own and not part of FMT-SPACE-034, which is about the argument lists of calls and element accesses.

## Alternatives considered

- **Keep each gap as the author wrote it** — rejected by the maintainer.
- **Keep the gap of an interface's parameter list as written** — rejected by the maintainer.
- **Leave out structs, unions, fixed-size buffers, and calling conventions** — rejected by the maintainer; `struct S (int a)` would have stayed apart next to `class K(int a)`.
