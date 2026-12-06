Role: spec author
Commit: f747052
Verdict: #2115: shape question; #2119: shape question

## thoenissen/Reihitsu#2115

### Changed requirements

_None yet._ The full draft waits for the answer to the shape question below (`squad/roles/spec-author.md`, *Before the full draft*). No change doc and no spec diff are written yet.

### Examples for the tests

_None yet._

### Examples checked

- Question input (`/tmp/sa/q1/input.cs`): `scripts/compile-fixture.sh` — compiles. `scripts/format.sh` on a copy at f747052 — the only change is `return@x` → `return @x` (and the final newline), so the *Before* block below is today's output.
- Probes at f747052, `scripts/format.sh` on one-line input: `namespace@N`, `class@C`, `interface@I`, `struct@S`, `enum@E`, `record@R`, `case@…:`, `goto@L`, and a constraint clause's `where@T` stay tight; `return@x`, `yield return@x`, `as@I`, `is@I`, `in@xs` (foreach and `from`), query `where@x`/`select@x`, `var@v`, `void@D`, `Action@Ev`, `object@o`, `string@s` (pattern) get one space.
- Join probe at f747052: `where⏎        @T : class` gives `where@T : class` (FMT-BREAK-037 join, minimal separator per FMT-BREAK-031).

### Output questions

**Formatter · a keyword directly in front of an identifier written with `@`** (shape question: one case or a principle)

Input:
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

Before (`main`): everything stays as written except `return@x`, which already becomes `return @x`.

After, A (recommended) — every keyword directly followed by an identifier written with `@` gets one space; the list is not a list but this rule, so it holds for every such keyword:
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

After, B — only the `where` of a constraint clause gets the space; `namespace@N`, `class@C`, `case@N.K.V`, and `goto@L` stay as written:
```csharp
namespace@N
{
    class@C<@T>
        where @T : class
    {
        ...
            return @x;
    }
}
```

After, C — `where@T` stays as written too (the input unchanged, apart from `return @x`).

Neighbours, the same under every option: a keyword followed by its own parenthesis keeps its gap (`typeof(@C)`, `nameof(@x)`, `checked(@x + 1)`), and the keywords that are already spaced stay spaced (`return @x`, `is @C`, `as @C`, `in @xs`, query `where @x`).

Why A: written without the `@`, every one of these pairs needs the space, and the `@` form still reads as keyword plus name, as `return @x` already does.

### Internal choices

_None yet._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2119

### Changed requirements

_None yet._ The full draft waits for the answer to the shape question below.

### Examples for the tests

_None yet._

### Examples checked

- Question input (`/tmp/sa/q2/input.cs`): `scripts/compile-fixture.sh` — compiles (the C# 14 instance `operator checked+=` included). `scripts/format.sh` on a copy at f747052 — unchanged (apart from the final newline), so *Before* is the input.
- Join probes at f747052: `operator checked⏎        +(…)` gives `operator checked+(…)`, and `explicit operator checked⏎        (int, int)(…)` gives `explicit operator checked(int, int)(…)` (FMT-BREAK-057 join).

### Output questions

**Formatter · the `checked` of a checked operator or conversion, and the token behind it** (shape question: operator tokens only, or whatever follows `checked`)

Input:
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

Before (`main`): unchanged.

After, A (recommended) — one space behind the `checked` of every operator and conversion operator head, whatever follows it:
```csharp
    public static C operator checked +(C a, C b)
    ...
    public static C operator checked -(C a)
    ...
    public void operator checked +=(C b)
    ...
    public static explicit operator checked (int, int)(C c)
    ...
    int M(int a)
    {
        return checked(a + 1);
    }
```

After, B — one space only in front of an operator token; the tuple type of a conversion keeps its gap:
```csharp
    public static C operator checked +(C a, C b)
    ...
    public static C operator checked -(C a)
    ...
    public void operator checked +=(C b)
    ...
    public static explicit operator checked(int, int)(C c)
```

After, C — everything stays as written (`checked+`, `checked-`, `checked+=`, `checked(int, int)`).

Neighbours, the same under every option: the unchecked forms already get the space (`operator +`, `operator +=`, `operator (int, int)`), a conversion to a named type already has it (`operator checked int`), and the `checked` expression keeps its parenthesis tight (`checked(a + 1)`).

Why A: the `checked` of an operator head reads as part of `operator checked`, so it is spaced like `operator` is; `checked(int, int)` without the space reads like a `checked` expression.

### Internal choices

_None yet._

### Follow-up candidates

_None._

## Whole run

Both questions are the run's first batch (`squad/lead.md`, section 5). On the answers, the full draft adds the FMT-SPACE requirements in `sdd/specs/formatter/horizontal-spacing.md`, one change doc covering both issues (same cause: keyword spacing the spacing phase does not decide, exposed by 1.7.0's joins), and checks the examples that show these constructs elsewhere in the specs.
