# A wrap behind a constructor initializer's colon or behind `where` joins its line

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-055 (new), FMT-BREAK-037, FMT-BREAK-010 (clarified) |

## What

Two line breaks inside a member header that structure nothing are now removed, and the blank lines with them:

- **Behind a constructor initializer's `:`** (FMT-BREAK-055). The `this` or `base` keyword joins the colon's line. FMT-BREAK-010 already moves a colon that ends the parameter list's line onto a line of its own, but it kept the line break behind the colon, so the colon stood alone and the initializer sat one level deeper below it. The join applies whether the colon ended the parameter list's line or was already written on a line of its own.
- **Between a constraint clause's `where` and its type parameter** (FMT-BREAK-037). The type parameter joins the `where` keyword's line, in the clause of a type, a method, a local function, a delegate, or an extension block. FMT-BREAK-037 already joined the line break between the type parameter and its colon and the one behind the colon, by the same reasoning; this gap was the one left.

A comment, a directive, or disabled text in either gap blocks the join (FMT-BREAK-001), as it does behind a base list's colon (FMT-BREAK-042): the `this` or `base` keyword, or the type parameter, keeps its own line at the continuation indent (FMT-INDENT-034), as today. A type parameter kept below `where` this way does not wrap the clause; the clause behind it is judged as if it stood on the keyword's line, as today. Nothing is declared unsupported.

## Why

Both wraps leave a token alone at the end of a line — the colon, or `where` — and the token below it reads as a new line of the declaration instead of as the part the token introduces. The formatter already joins every sibling gap: behind a base list's colon (FMT-BREAK-042), and between a constraint's type parameter and its colon and behind that colon (FMT-BREAK-037). thoenissen/Reihitsu#955 asked for both joins in its first part (the constructor initializer); its second part, the wrap behind `where T :`, has shipped with FMT-BREAK-037 and needs no change. thoenissen/Reihitsu#1639 asked for the join behind `where`; its *Before* block predates the continuation indent and is replaced below by the output of `main`.

No analyzer rule reports either wrap (RH5110 reports only where the `where` keyword stands, RH6021 only the spaces next to a colon on one line), so both joins are formatter-only decisions (`sdd/README.md`, P11).

## Visible output changes

Every *before* below is the output of `main` (1251eb0), produced with `scripts/format.sh` or `scripts/apply-fix.sh`.

### A constructor initializer wrapped behind its colon

```csharp
class C
{
    C(string s) :
        this(1)
    {
    }

    C(int a)
        :
        base()
    {
    }

    C(long a) :

        this(1)
    {
    }
}
```

Before:

```csharp
class C
{
    C(string s)
        :
            this(1)
    {
    }

    C(int a)
        :
            base()
    {
    }

    C(long a)
        :

            this(1)
    {
    }
}
```

After:

```csharp
class C
{
    C(string s)
        : this(1)
    {
    }

    C(int a)
        : base()
    {
    }

    C(long a)
        : this(1)
    {
    }
}
```

### A type parameter wrapped below `where`

```csharp
class C
{
    void M<T>()
        where
            T : class, new()
    {
    }

    void N<T>()
        where

        T : class,
            new()
    {
    }
}

class D<T> where
    T : class
{
    int _a;
}

delegate void E<T>()
    where
    T : struct;
```

Before:

```csharp
class C
{
    void M<T>()
        where
            T : class, new()
    {
    }

    void N<T>()
        where

            T : class,
                new()
    {
    }
}

class D<T>
    where
        T : class
{
    int _a;
}

delegate void E<T>()
    where
        T : struct;
```

After:

```csharp
class C
{
    void M<T>()
        where T : class, new()
    {
    }

    void N<T>()
        where T : class,
                  new()
    {
    }
}

class D<T>
    where T : class
{
    int _a;
}

delegate void E<T>()
    where T : struct;
```

### Code-fix results

The code fixes that format the whole declaration through the formatter give the same result as whole-document formatting. RH5417 (function body braces must not share a line), on:

```csharp
class C
{
    C(string s) :
        this(1) { }

    C(int a)
    {
    }

    void M<T>()
        where
            T : class { }
}
```

Before:

```csharp
class C
{
    C(string s)
        :
            this(1)
    {
    }

    C(int a)
    {
    }

    void M<T>()
        where
            T : class
    {
    }
}
```

After:

```csharp
class C
{
    C(string s)
        : this(1)
    {
    }

    C(int a)
    {
    }

    void M<T>()
        where T : class
    {
    }
}
```

RH5110 (generic type constraints should be on their own line), on:

```csharp
class C
{
    void M<T>() where
        T : class
    {
    }
}
```

Before:

```csharp
class C
{
    void M<T>()
        where
            T : class
    {
    }
}
```

After:

```csharp
class C
{
    void M<T>()
        where T : class
    {
    }
}
```

The fixes of RH3202, RH3203, RH3208, RH5412, RH5511, and RH5513 leave a constructor initializer or a constraint clause wrapped this way as written today, and keep doing so.

### Unchanged

A comment behind the colon or behind `where` keeps today's output:

```csharp
class B
{
    protected B(int a, int b)
    {
    }
}

class C : B
{
    C(int a) : // c
        base(a, 2)
    {
    }

    void M<T>()
        where // c
            T : class, new()
    {
    }
}
```

stays

```csharp
class B
{
    protected B(int a, int b)
    {
    }
}

class C : B
{
    C(int a)
        : // c
            base(a, 2)
    {
    }

    void M<T>()
        where // c
            T : class, new()
    {
    }
}
```

## Decisions

### A comment blocks the join instead of being declared unsupported

The new gaps follow FMT-BREAK-042, not FMT-BREAK-041: a comment, a directive, or disabled text in them blocks the join (FMT-BREAK-001), and the part behind it keeps its line at the continuation indent. Declaring such a comment unsupported would delete no special case — the join needs no guard beyond FMT-BREAK-001, which every join already has — so it is not declared (`sdd/policy.md`, *Special cases do not grow the source*).

### A type parameter kept below `where` does not wrap the clause

FMT-BREAK-037 wraps a clause whose colon a comment keeps off the type parameter's line, because its constraints then stand on a line of their own below the clause's start. A type parameter kept below `where` takes its colon and constraints along, so no constraint is hidden at the end of a line; the clause keeps the shape it has on one line. This is today's behavior, which FMT-BREAK-037 now states.

### The `where` gap is part of FMT-BREAK-037, the colon gap a requirement of its own

The `where` gap is a gap inside the constraint clause, whose joins FMT-BREAK-037 already owns, so it joins that requirement's first step. The constructor initializer has no requirement for its inner gaps; FMT-BREAK-010 decides only where its colon starts, so the gap behind the colon gets FMT-BREAK-055, the counterpart of FMT-BREAK-042.

## Alternatives considered

- **Keep the type parameter on its own line below `where`** — rejected: this is today's output (thoenissen/Reihitsu#1639's option B); it leaves `where` alone at the end of a line, while every other gap of the clause is joined.
- **Move the line break behind the colon to the front of the colon only** — rejected: that is what FMT-BREAK-010 does today, and it leaves the colon alone on its line.
