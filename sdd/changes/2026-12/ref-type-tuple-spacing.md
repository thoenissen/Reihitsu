# One space behind the `ref` and `readonly` of a declaration's `ref` type

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-SPACE-024, FMT-SPACE-038 |

## What

FMT-SPACE-024 already puts one space behind the `ref` and the `readonly` of a lambda's `ref` return type. It now does the same for every `ref` type, wherever the type stands. That includes the type of a declaration: a local, a `scoped` local, a `foreach` variable, a field, a property, an indexer, and the return type of a method, a local function, or a delegate. In front of the `(` of a tuple type, the gap was kept as the author wrote it (`ref(int, int) r = ref t;`). It now becomes one space (`ref (int, int) r = ref t;`, `ref readonly (int, int) M()`, `ref (int, int) F;`). The tuple type can also be the start of an array type (`ref (int, int)[] A;`).

The decision is made by the token on the left of the gap: the `ref` keyword or the `readonly` keyword of a `ref` type. Where the line-break phase joins a line break behind that keyword (FMT-BREAK-066), the joined gap gets the same space. So `ref⏎(int, int) w = ref t;`, which the join currently turns into `ref(int, int) w = ref t;`, now becomes `ref (int, int) w = ref t;`.

FMT-SPACE-038 changes only in wording. Its statement that a declaration's `ref(int, int)` keeps its gap now points to FMT-SPACE-024's space.

## Why

The space behind `ref` and `readonly` was decided for a parameter's modifier, an argument, a ref expression, a lambda's return type, and a function pointer's parameter. It was left undecided for the same keywords in front of a declaration's type. The same `ref (int, int)` therefore read differently depending on where it stood: `void M(ref (int, int) p)` was spaced, while the local `ref(int, int) r` kept whatever the author wrote. In the syntax, `ref` belongs to the type, but a reader sees it as a modifier of the type behind it, as with a parameter. A `ref` in front of a word, as in `ref int r`, already needs a space to stay two tokens. Only a following `(` left the gap open.

The maintainer chose reading B of thoenissen/Reihitsu#1550: one space, as for a parameter. The maintainer also chose to join a wrapped `ref` like the same wrap inside an argument. The join was delivered earlier (FMT-BREAK-066) and writes the minimal separator. With this change, it gives `ref (int, int)`.

## Visible output changes

### Formatter — `ref` and `ref readonly` in front of a declaration's tuple type (FMT-SPACE-024)

```csharp
using System;

ref struct S
{
    static (int, int) s_t;
    static (int, int)[] s_a = new (int, int)[1];

    ref(int, int) _f;
    ref readonly(int, int) _g;
    ref(int, int)[] _h;

    ref(int, int) P => ref s_t;

    ref readonly(int, int) this[int i] => ref s_t;

    ref readonly(int, int) M()
    {
        ref(int, int) r = ref s_t;
        scoped ref(int, int) q = ref r;
        ref
            (int, int) w = ref s_t;

        foreach (ref(int, int) e in new Span<(int, int)>(s_a))
        {
        }

        static ref(int, int) L()
        {
            return ref s_t;
        }

        return ref r;
    }
}

delegate ref(int, int) D();
```

Before: the input is kept unchanged, except that the wrapped `ref` of `w` is joined without a space:

```csharp
        ref(int, int) w = ref s_t;
```

After:

```csharp
using System;

ref struct S
{
    static (int, int) s_t;
    static (int, int)[] s_a = new (int, int)[1];

    ref (int, int) _f;
    ref readonly (int, int) _g;
    ref (int, int)[] _h;

    ref (int, int) P => ref s_t;

    ref readonly (int, int) this[int i] => ref s_t;

    ref readonly (int, int) M()
    {
        ref (int, int) r = ref s_t;
        scoped ref (int, int) q = ref r;
        ref (int, int) w = ref s_t;

        foreach (ref (int, int) e in new Span<(int, int)>(s_a))
        {
        }

        static ref (int, int) L()
        {
            return ref s_t;
        }

        return ref r;
    }
}

delegate ref (int, int) D();
```

A `ref` type in front of a word does not change (`ref int r`, `ref readonly int M()`). Neither does a parameter's `ref`, which already gets the space.

### Code fixes

A code fix writes the space only in the code it lays out as the formatter lays it out (SHARED-FIX-007). Code a fix keeps as written keeps the gap as written. RH3202 shows both: it keeps the method's signature, its return type included, as written, and it lays out the block body it writes (SHARED-BODY-003):

```csharp
using System;

class C
{
    static (int, int) s_t;

    ref(int, int) M() => ref Get(() => { ref(int, int) r = ref s_t; });

    ref (int, int) Get(Action a)
    {
        return ref s_t;
    }
}
```

Before:

```csharp
using System;

class C
{
    static (int, int) s_t;

    ref(int, int) M()
    {
        return ref Get(() =>
                       {
                           ref(int, int) r = ref s_t;
                       });
    }

    ref (int, int) Get(Action a)
    {
        return ref s_t;
    }
}
```

After:

```csharp
using System;

class C
{
    static (int, int) s_t;

    ref(int, int) M()
    {
        return ref Get(() =>
                       {
                           ref (int, int) r = ref s_t;
                       });
    }

    ref (int, int) Get(Action a)
    {
        return ref s_t;
    }
}
```

The return type `ref(int, int)` of `M` keeps its gap, because the fix does not format the member's signature (SHARED-BODY-003). A fix that keeps the parts of a construct as written (SHARED-FIX-013) keeps the gap inside a part in the same way.

No rule page changes. The formatter is not described on rule pages, and no analyzer reports either gap: RH6001, RH6003, RH6006, and RH6021 report nothing on the output above.

## Decisions

### One space, as for a parameter

The maintainer chose reading B of thoenissen/Reihitsu#1550 (question 6, row c, answer A of the 1.9.0 question round): one space behind `ref` and `ref readonly` in front of a declaration's tuple type, as for a parameter.

### A wrapped `ref` is joined with the space

The maintainer chose to join `ref⏎(int, int) r2 = ref t;` like the same wrap inside an argument (question 7, row i, answer A), which gives `ref (int, int) r2 = ref t;`. The join itself (FMT-BREAK-066) does not change. The space comes from this change.

### Stated by the keyword of the `ref` type

The requirement is stated by the token on the left of the gap, the `ref` or `readonly` keyword of a `ref` type, and not as a list of the declarations that hold one. So every place where a `ref` type stands is decided alike, including places the issue does not name, such as a `scoped` local and a `ref` type that only code the compiler rejects holds. The `ref` of a lambda's return type was already decided this way, and it is now one case of the bullet. The bullet stays in FMT-SPACE-024, the requirement for modifier and prefix keywords, and not in FMT-SPACE-038: that requirement is about the modifiers of a declaration, and the `ref` of a type is not one of them.

## Alternatives considered

- **Keep the gap as the author wrote it (`ref(int, int) _f;`)** — rejected by the maintainer (reading A of the issue).
- **Leave a wrapped `ref` on its line** — rejected by the maintainer. The join was already delivered, and with the space it gives what the author would write on one line.
