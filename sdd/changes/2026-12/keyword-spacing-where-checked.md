# One space behind a keyword in front of a verbatim identifier and behind an operator head's `checked`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-SPACE-002, FMT-SPACE-021, FMT-SPACE-031, FMT-SPACE-032 |

## What

The horizontal-spacing phase gains two spacing rules:

- **FMT-SPACE-031** — a keyword directly followed by an identifier written with the verbatim prefix `@` gets exactly one space between the two: `where@T` becomes `where @T`, `class@C` becomes `class @C`, `namespace@N`, `case@N.K.V`, `goto@L`, and the `var` of a `var` pattern (`o is var@v`, `case var@t:`) likewise. The rule is stated by token kinds, not as a list of keywords: the left token is a keyword token, reserved or contextual, and the right token is an identifier token whose text starts with `@`. A keyword followed by its own parenthesis — `typeof(@T)`, `nameof(@x)`, `checked(@x + 1)`, `default(@T)` — is not followed by the identifier and keeps its gap.
- **FMT-SPACE-032** — the `checked` keyword of an operator or a conversion operator declaration gets exactly one space behind it, whatever token follows: `operator checked+` becomes `operator checked +`, `checked-`, `checked+=`, and a conversion's tuple type `checked(int, int)` likewise. A `checked` expression or statement is no operator head and keeps its gap.

Both rules hold for a gap written on one line and for one the line-break phase joins (FMT-BREAK-037 joins `where⏎@T`, FMT-BREAK-057 joins `checked⏎+`), as every spacing rule does (FMT-SPACE-002). FMT-SPACE-002's rule order gains both rules at its end.

## Why

The line-break joins write the minimal separator (FMT-BREAK-031), so `where⏎@T` (FMT-BREAK-037) and `checked⏎+` (FMT-BREAK-057) become `where@T` and `checked+`, the same shapes an author gets by writing them on one line. No spacing rule decided either pair, so the phase kept the empty gap (FMT-SPACE-002), while the neighbouring pairs it does decide get a space: `return @x` (FMT-SPACE-012), `operator +` (FMT-SPACE-012), and `operator checked int`, which needs its space to lex.

- A keyword in front of a verbatim identifier: written without the `@`, every such pair needs its space, and the `@` form still reads as a keyword and a name, as `return @x` already does. The maintainer chose the principle over the one case of the issue (thoenissen/Reihitsu#2115), so the decision does not depend on which keyword it is.
- The `checked` of an operator head belongs to `operator checked` and is spaced as `operator` is; `checked(int, int)` without the space reads like a `checked` expression. The maintainer chose to space it whatever follows, the tuple type of a conversion included, not only in front of an operator token (thoenissen/Reihitsu#2119).

## Visible output changes

### Formatter — a keyword in front of a verbatim identifier (FMT-SPACE-031)

```csharp
namespace@N
{
    class@C<@T>
        where@T : class
    {
        int M(int @x)
        {
            switch (x)
            {
                case@N.K.V:
                    goto@L;
            }

            @L:
            return@x;
        }
    }

    static class K
    {
        public const int V = 1;
    }
}
```

Before: unchanged, except `return@x`, which already becomes `return @x` (FMT-SPACE-012).

After:

```csharp
namespace @N
{
    class @C<@T>
        where @T : class
    {
        int M(int @x)
        {
            switch (x)
            {
                case @N.K.V:
                    goto @L;
            }

            @L:
            return @x;
        }
    }

    static class K
    {
        public const int V = 1;
    }
}
```

A joined gap:

```csharp
class C<@T>
    where
        @T : class
{
    T _x;
}
```

Before:

```csharp
class C<@T>
    where@T : class
{
    T _x;
}
```

After:

```csharp
class C<@T>
    where @T : class
{
    T _x;
}
```

### Formatter — the `var` of a `var` pattern in front of a verbatim identifier (FMT-SPACE-031)

```csharp
class @A
{
    public int P { get; set; }
}

class C
{
    void M(object o)
    {
        var@z = 1;
        var c = o is var@v;
        var d = o is @A { P: var@w };
        var e = o switch
                {
                    var@u => 1
                };
        var f = o is var
            @j;

        switch (o)
        {
            case var@t:
                break;
        }
    }
}
```

Before: the declaration `var@z = 1;` already becomes `var @z = 1;` (FMT-SPACE-021); every `var` pattern stays tight, and the joined one becomes tight:

```csharp
class @A
{
    public int P { get; set; }
}

class C
{
    void M(object o)
    {
        var @z = 1;
        var c = o is var@v;
        var d = o is @A { P: var@w };
        var e = o switch
                {
                    var@u => 1
                };
        var f = o is var@j;

        switch (o)
        {
            case var@t:
                break;
        }
    }
}
```

After:

```csharp
class @A
{
    public int P { get; set; }
}

class C
{
    void M(object o)
    {
        var @z = 1;
        var c = o is var @v;
        var d = o is @A { P: var @w };
        var e = o switch
                {
                    var @u => 1
                };
        var f = o is var @j;

        switch (o)
        {
            case var @t:
                break;
        }
    }
}
```

### Formatter — the `checked` of an operator head (FMT-SPACE-032)

```csharp
class C
{
    public static C operator +(C a, C b)
    {
        return a;
    }

    public static C operator checked+(C a, C b)
    {
        return a;
    }

    public static C operator -(C a)
    {
        return a;
    }

    public static C operator checked-(C a)
    {
        return a;
    }

    public void operator +=(C b)
    {
    }

    public void operator checked+=(C b)
    {
    }

    public static explicit operator (int, int)(C c)
    {
        return default;
    }

    public static explicit operator checked(int, int)(C c)
    {
        return default;
    }

    int M(int a)
    {
        return checked(a + 1);
    }
}
```

Before: unchanged.

After:

```csharp
class C
{
    public static C operator +(C a, C b)
    {
        return a;
    }

    public static C operator checked +(C a, C b)
    {
        return a;
    }

    public static C operator -(C a)
    {
        return a;
    }

    public static C operator checked -(C a)
    {
        return a;
    }

    public void operator +=(C b)
    {
    }

    public void operator checked +=(C b)
    {
    }

    public static explicit operator (int, int)(C c)
    {
        return default;
    }

    public static explicit operator checked (int, int)(C c)
    {
        return default;
    }

    int M(int a)
    {
        return checked(a + 1);
    }
}
```

A joined gap:

```csharp
class C
{
    public static C operator +(C a, C b)
    {
        return a;
    }

    public static C operator checked
        +(C a, C b)
    {
        return a;
    }
}
```

Before: `public static C operator checked+(C a, C b)`. After: `public static C operator checked +(C a, C b)`.

### Code fixes

Every code fix that formats a node holding one of these pairs writes the space, as formatting the document does. The fixes that format the constructs of the issues:

- RH5110 formats the declaration that owns the constraint clause:

  ```csharp
  class C<@T> where@T : class
  {
      T _x;
  }
  ```

  Before:

  ```csharp
  class C<@T>
      where@T : class
  {
      T _x;
  }
  ```

  After:

  ```csharp
  class C<@T>
      where @T : class
  {
      T _x;
  }
  ```

- RH3205 formats the operator it turns into a block body: `public static C operator checked+(C a, C b) => a;` gave `public static C operator checked+(C a, C b)` with a block body, and gives `public static C operator checked +(C a, C b)` with the same block body.
- RH3206 formats the conversion operator it turns into a block body: `public static explicit operator checked(int, int)(C c) => default;` gave `public static explicit operator checked(int, int)(C c)` with a block body, and gives `public static explicit operator checked (int, int)(C c)` with the same block body.

Every other fix that formats a member or a type holding such a pair through the formatter — the blank-line fixes and the expression-body fixes among them — writes the space in the same way.

No rule page changes: the formatter is not described on rule pages, and no analyzer reports either gap.

## Decisions

### A principle, not the constraint clause's `where` alone

The maintainer chose option A of the first question of the run: every keyword directly followed by an identifier written with `@` gets one space, not only the `where` of a constraint clause; keywords followed by their own parenthesis stay tight.

### Every operator head's `checked`, whatever follows

The maintainer chose option A of the second question of the run: one space behind the `checked` of every operator and conversion operator head, the tuple type of a conversion included; the `checked` expression stays tight.

### Rule scope stated by token kind

FMT-SPACE-031 is stated by the kinds of the two tokens in the syntax tree — a keyword token, reserved or contextual, and an identifier token written with `@` — not as a list of keywords, so a keyword no list names is covered too. An identifier token is no keyword token even where it reads as one, such as `nameof`, `dynamic`, or the `var` of a declaration, whose space in front of the name it declares is FMT-SPACE-021's (`var @z = 1;`). The `var` of a `var` pattern, by contrast, is a keyword token in the tree (`SyntaxKind.VarKeyword`, verified by parsing `o is var@v`, `{ P: var@w }`, `var@u => 1`, and `case var@t:`), so the token-kind statement covers it. An identifier without `@` cannot follow a keyword without whitespace, so its gap already holds a space, which FMT-SPACE-002 collapses to one; the rule does not have to name it.

### The `var` of a `var` pattern is spaced

The maintainer chose option A of the run's question about the `var` of a `var` pattern: `o is var@v`, `{ P: var@w }`, `var@u => 1`, and `case var@t:` get one space, like every other keyword, as the declaration `var @z = 1;` already does. This also corrects FMT-SPACE-021, whose list of gaps outside it said that the designation of a `var` pattern always keeps a whitespace run; `var@v` keeps none.

## Alternatives considered

- **Only the `where` of a constraint clause** — rejected by the maintainer: `class@C`, `namespace@N`, `case@N.K.V`, and `goto@L` would keep their empty gaps beside a spaced `where @T`.
- **Leave `where@T` as written** — rejected by the maintainer.
- **Leave the `var` of a `var` pattern tight** (`o is var@v`), reading `var` as an identifier — rejected by the maintainer: `var` would be the one keyword left glued to a verbatim identifier, beside a spaced `var @z = 1;`.
- **Space `checked` only in front of an operator token** — rejected by the maintainer: `checked(int, int)` of a conversion would keep reading like a `checked` expression.
- **Leave `checked+` as written** — rejected by the maintainer.
- **Have the line-break joins write the space** — rejected: the spaces of a joined gap are FMT-SPACE's (FMT-BREAK-031), and a join that spaced would leave the same pair written on one line tight.
