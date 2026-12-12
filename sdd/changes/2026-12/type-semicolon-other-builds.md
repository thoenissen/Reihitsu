# A semicolon behind a closing brace that another build reads differently stays

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-STRUCT-031, FMT-STRUCT-017, FMT-STRUCT-018, FMT-INDENT-040 (new), FMT-STRUCT-032 and FMT-INDENT-039 (retired; their notes point to the new condition), SHARED-EMPTY-004 (example; the requirement does not change), RH5110-005 (wording; the requirement does not change), FMT-PIPE-024 (a new fact for the node-in-document entry points) |
| Depends on | [A semicolon behind a declaration's closing brace is removed](type-semicolon-removal.md) |

## What

FMT-STRUCT-031 removes the semicolon behind the closing brace of a type declaration, an enum, an extension block, or a block-scoped namespace, whatever comment, directive, or disabled text lies between the brace and the semicolon. FMT-STRUCT-017 then converts an empty type to a semicolon declaration. Where another build configuration reads that semicolon differently, both rewrites produce code that the other build no longer compiles. Issue thoenissen/Reihitsu#2239 reports it.

Now:

- **FMT-STRUCT-031** — the semicolon stays where another build can read the closing brace as the end of other code, compile other code between the closing brace and the semicolon, or compile other code in its place. It stays when a conditional directive (`#if`, `#elif`, `#else`, `#endif`) stands inside the declaration, in the trivia of a token behind its first token up to the closing brace, the closing brace's leading trivia included. Otherwise the gap between the brace and the semicolon (the brace's trailing trivia and the semicolon's leading trivia) decides. The semicolon stays when the gap holds disabled text, or an `#elif`, `#else`, or `#endif` whose `#if` stands in front of the gap, or the `#if` of a group that has an `#elif` or `#else` and whose `#endif` stands behind the semicolon. With no conditional directive inside the declaration, it is still removed for a group that opens and closes in the gap without disabled text, for a group of one branch that the gap opens, and for a directive of no group. These are the gaps that withhold the empty-type fixes (SHARED-EMPTY-007), except the group of one branch.
- **FMT-STRUCT-018** — an empty type keeps its braces where FMT-STRUCT-031 keeps the semicolon behind them, and where disabled text lies between the closing brace and the next token that stays. That token is the next token, or the token behind it when the next token is a semicolon that FMT-STRUCT-031 removes. At the node-level entry points that see the document, `FormatNodeInDocumentAsync` and `FormatNodeInDocumentWithContextAsync`, both cases are read also where that semicolon, token, or disabled text lies outside the formatted node. `FormatNode` keeps its contract: it reads nothing behind the node (FMT-PIPE-012).
- **FMT-PIPE-024** — the node-in-document entry points give the phases one more fact: whether disabled text lies in front of the token behind the root. `FormatNode` gets none.
- **FMT-STRUCT-017** — points to those two cases.
- **FMT-INDENT-040** (new) — a kept semicolon's line begins in the column of the closing brace's line, not one level deeper as a continuation line (FMT-INDENT-034).
- **Code fixes** — the empty-type fixes (RH5412 to RH5416, RH5418) are withheld where FMT-STRUCT-018 now keeps the braces, because SHARED-EMPTY-004 already ties them to it. The RH5110 and RH5404 fixes format through the formatter, so a nested type's kept semicolon stays in their results, and an empty type they format keeps its braces where FMT-STRUCT-018 keeps them, as formatting the whole document does.

## Why

Every output this change fixes compiled in the analyzed build and failed in the other one. That breaks FMT-PIPE-003, which says formatting does not change what the code compiles to in any configuration. FMT-STRUCT-031's own Why claimed the removal was safe "in any configuration". That holds only where every build that compiles the semicolon compiles it directly behind this closing brace and reads that brace as the end of this declaration, and where a build that skips it compiles nothing in its place. The new condition states that precondition by two causes, each a cheap check of where directives stand. The gap between the brace and the semicolon shows whether another build compiles other code there or in the semicolon's place. The declaration shows whether every build reads the brace as its end: without a conditional directive behind the declaration's first token, every build that compiles that token compiles the same tokens up to the closing brace, so the brace ends this declaration in each of them. A conditional group that opens or closes inside the declaration lets another build pair the brace with another opening brace — of an initializer, a lambda body, a member, or another type — and read the semicolon as the end of that code. Which brace that is, the formatter could know only by reconstructing the other build, so any conditional directive inside the declaration keeps the semicolon.

The formatter tells these gaps apart only by where the directives stand and whether disabled text is present. It does not evaluate conditions or read disabled text (`sdd/policy.md`, *Special cases do not grow the source*). So it also keeps a semicolon, or the braces of an empty type, where the other build would compile something harmless there, or would pair the braces as the analyzed build does. That class is rare, and it stays as written.

## Visible output changes

"Before" is today's output on `main` (`scripts/format.sh`, or `scripts/apply-fix.sh` for a code fix). Every input compiles with and without a symbol `X` (`scripts/compile-fixture.sh`, with the conditions flipped by hand) and is shown parsed without `X`, as `reihitsu-format` parses it.

### A semicolon that another build reads as the end of other code (bug fix)

Each "Before" output fails to compile in the build that defines `X`. `A` loses the semicolon that ends `class D`, and in the second block the `#endif` closes the branch that holds the brace, so the semicolon ends `class D` in the other build.

```csharp
class A
{
    int _x;
}
#if X
class D
#endif
;
```

```csharp
#if X
class D
#else
class A
{
    int _x;
}
#endif
;
```

Before:

```csharp
class A
{
    int _x;
}
#if X
class D
#endif
```

```csharp
#if X
class D
#else
class A
{
    int _x;
}
#endif
```

After: unchanged, both equal to the input.

### An empty type that another build reads a semicolon behind (bug fix)

```csharp
class A
{
}
#if X
;
#else
;
#endif

class B
{
}
#if X
class D
#endif
;

#if X
class F
#else
class E
{
}
#endif
;

class G
{
#if X
    int _x = 1
#else
    class H
    {
    }
#endif
    ;
}

class C
{
}
#if X
;
#endif
```

Before. The build that defines `X` reads `class A; ;`, `class D` without a semicolon, `class F` without one, `int _x = 1` without one, and `class C; ;`:

```csharp
class A;
#if X
;
#else
#endif

class B;
#if X
class D
#endif

#if X
class F
#else
class E;
#endif

class G
{
#if X
    int _x = 1
#else
    class H;
#endif
}

class C;
#if X
;
#endif
```

After: unchanged, equal to the input.

When a semicolon that FMT-STRUCT-031 still removes comes before disabled text, the braces stay:

```csharp
class B
{
}
#if !X
;
#endif
#if X
;
#endif
```

Before:

```csharp
class B;
#if !X
#endif
#if X
;
#endif
```

After:

```csharp
class B
{
}
#if !X
#endif
#if X
;
#endif
```

### A closing brace that another build reads as the end of other code (bug fix)

A conditional group that opens or closes inside the declaration lets the build that defines `X` read the closing brace as the end of a field initializer (`A`, and the empty `D`), of a lambda body (`B`), or of a lambda body in another class (`C`), each with the semicolon behind it. The `#endif` stands in the closing brace's leading trivia in `A` and `D`, in front of a member in `B`, and in front of the opening brace in `C`. Each "Before" output fails to compile in that build (CS1002, `; expected`); the gap between the brace and the semicolon holds only a line break.

```csharp
class A
{
    int _x;
#if X
    int[] _a =
    {
#endif
}
;
#if X
}
#endif

class B
{
#if X
    void M()
    {
        System.Action a = () =>
        {
#endif
    int _y;
}
;
#if X
    }
}
#endif

#if X
class Outer
{
    void M()
    {
        System.Action a = () =>
#else
class C
#endif
{
    int _y;
}
;
#if X
    }
}
#endif

class D
{
#if X
    int[] _a =
    {
#endif
}
;
#if X
}
#endif
```

Before:

```csharp
class A
{
    int _x;
#if X
    int[] _a =
    {
#endif
}
#if X
}
#endif

class B
{
#if X
    void M()
    {
        System.Action a = () =>
        {
#endif
    int _y;
}
#if X
    }
}
#endif

#if X
class Outer
{
    void M()
    {
        System.Action a = () =>
#else
class C
#endif
{
    int _y;
}
#if X
    }
}
#endif

class D
{
#if X
    int[] _a =
    {
#endif
}
#if X
}
#endif
```

After: unchanged, equal to the input. `D` keeps its braces, as it did before.

The other branch need not hold disabled text. Parsed without `X`, nothing below is disabled, and the build that defines `X` reads `A`'s closing brace as the end of the array initializer:

```csharp
class Outer
{
    int[] _a = new int[]
    {
#if !X
    };

    class A
    {
        int _y;
#endif
    }
    ;
}
```

Before (the initializer's braces are laid out as on `main`, which this change does not touch):

```csharp
class Outer
{
    int[] _a = new int[]
               {
#if !X
               };

    class A
    {
        int _y;
#endif
    }
}
```

After:

```csharp
class Outer
{
    int[] _a = new int[]
               {
#if !X
               };

    class A
    {
        int _y;
#endif
    }
    ;
}
```

### Rare shapes left as written (no build broke before)

The formatter does not read which code the other build compiles, so these change too, although "Before" compiles in both builds. They are left as written for a rare class (`squad/maintainer.md`, *What reaches the maintainer*). Before: `B`, `C`, and `D` lose their semicolon, `E` becomes `class E;`, and `G` becomes `class G;`. After, `D` and `G` keep their semicolon and braces, although `}⏎#if !X⏎;⏎#endif`, which every build reads as it reads `}⏎#if X⏎#else⏎;⏎#endif`, still loses it: the condition reads where the directives stand, and an `#if` whose group has an `#else` and closes behind the semicolon keeps it, whichever branch is empty.

```csharp
class B
{
    int _x;
}
#if X
;
#else
;
#endif

class C
{
    int _x;
}
#if !X
;
#else
;
#endif

class D
{
    int _x;
}
#if X
#else
;
#endif

class E
{
}
#if DEBUG
class F
{
    int _x;
}
#endif

class G
{
}
#if X
#else
;
#endif
```

Before:

```csharp
class B
{
    int _x;
}
#if X
;
#else
#endif

class C
{
    int _x;
}
#if !X
#else
;
#endif

class D
{
    int _x;
}
#if X
#else
#endif

class E;
#if DEBUG
class F
{
    int _x;
}
#endif

class G;
#if X
#else
#endif
```

After: unchanged, equal to the input.

A conditional directive inside the declaration keeps the semicolon whether or not another build pairs the braces differently, so these keep it too: every build pairs the braces of `A`, `E`, and `F` alike. `A` keeps it on the brace's line, `E` keeps it with braces that its body's group kept already, and `F`, whose group stands between its attribute lists, keeps its braces through the kept semicolon (FMT-STRUCT-018). A directive in front of the declaration's first token, or one of no conditional group such as `#pragma`, does not keep the semicolon.

```csharp
class A
{
#if DEBUG
    int _x;
#endif
};

class E
{
#if DEBUG
#endif
}
;

[System.Obsolete]
#if !X
[System.Serializable]
#endif
class F
{
}
;
```

Before:

```csharp
class A
{
#if DEBUG
    int _x;
#endif
}

class E
{
#if DEBUG
#endif
}

[System.Obsolete]
#if !X
[System.Serializable]
#endif
class F;
```

After: unchanged, equal to the input.

### The column of a kept semicolon (question 1)

A kept semicolon, and a comment in front of it on its line, begin their line in the column of the closing brace's line:

```csharp
namespace N
{
    class C
    {
#if X
        int _x = 1
#else
        class E
        {
            int _y;
        }
#endif
            ;
    }
}
```

Before (the semicolon removed; the build that defines `X` reads `int _x = 1` without one):

```csharp
namespace N
{
    class C
    {
#if X
        int _x = 1
#else
        class E
        {
            int _y;
        }
#endif
    }
}
```

After:

```csharp
namespace N
{
    class C
    {
#if X
        int _x = 1
#else
        class E
        {
            int _y;
        }
#endif
        ;
    }
}
```

Under the reading not chosen, the semicolon would stand one level deeper, in column 12, as a continuation line (FMT-INDENT-034).

### Code fixes

The empty-type fixes (RH5412 to RH5416, RH5418) are withheld where FMT-STRUCT-018 now keeps the braces (SHARED-EMPTY-004). The declaration stays reported. With a semicolon token behind the braces, SHARED-EMPTY-007 already withheld them; the cases that change have none:

```csharp
class E
{
}
#if X
;
#endif
```

Before (RH5412; the build that defines `X` reads `class E; ;`):

```csharp
class E;
#if X
;
#endif
```

After: no code fix is offered. `class E⏎{⏎}⏎#if DEBUG⏎class F⏎{⏎    int _x;⏎}⏎#endif` changes the same way. Before, it gave `class E;` and the group, which compiles. That is a rare class left as written.

RH5110 and RH5404 format the declaration through the formatter. Where they format an empty type itself and disabled text lies behind its closing brace, outside the declaration, they now keep its braces, as formatting the whole document does (question 2). RH5110:

```csharp
class C<T> where T : class
{
}
#if X
;
#endif
```

Before (the build that defines `X` reads `class C<T> where T : class; ;`):

```csharp
class C<T>
    where T : class;
#if X
;
#endif
```

After:

```csharp
class C<T>
    where T : class
{
}
#if X
;
#endif
```

RH5404, for `class E { }⏎#if X⏎;⏎#endif`: before, `class E;⏎#if X⏎;⏎#endif`. After, `class E⏎{⏎}⏎#if X⏎;⏎#endif`.

RH5110-005 and RH5404-004 already withhold them for a gap in front of the declaration's own semicolon. A nested type's kept semicolon now stays in their results. RH5110:

```csharp
class C<T> where T : class
{
    class A
    {
        int _x;
    }
#if X
    class D
#endif
    ;
}
```

Before:

```csharp
class C<T>
    where T : class
{
    class A
    {
        int _x;
    }
#if X
    class D
#endif
}
```

After:

```csharp
class C<T>
    where T : class
{
    class A
    {
        int _x;
    }
#if X
    class D
#endif
    ;
}
```

RH5404, for `class C { class A⏎    {⏎        int _x;⏎    }⏎#if X⏎    class D⏎#endif⏎    ;⏎}`: before, `class C⏎{⏎    class A⏎    {⏎        int _x;⏎    }⏎#if X⏎    class D⏎#endif⏎}`. After, the same with `    ;` kept in front of the last line.

A conditional directive inside a declaration keeps its semicolon in the fixes' results too. The empty-type fixes are withheld for an empty type whose header holds a conditional group and a semicolon follows its braces, since FMT-STRUCT-018 now keeps those braces: RH5412 on `[System.Obsolete]⏎#if !X⏎[System.Serializable]⏎#endif⏎class F⏎{⏎}⏎;` gave `[System.Obsolete]⏎#if !X⏎[System.Serializable]⏎#endif⏎class F;`; now no code fix is offered, and the declaration stays reported. RH5110, for a nested type whose body holds a group:

```csharp
class C<T> where T : class
{
    class A
    {
#if DEBUG
        int _x;
#endif
    }
    ;
}
```

Before:

```csharp
class C<T>
    where T : class
{
    class A
    {
#if DEBUG
        int _x;
#endif
    }
}
```

After:

```csharp
class C<T>
    where T : class
{
    class A
    {
#if DEBUG
        int _x;
#endif
    }
    ;
}
```

The same holds for the formatted declaration's own semicolon when only whitespace and line breaks stand between it and the brace: RH5110 on `class C<T> where T : class⏎{⏎#if DEBUG⏎    T _x;⏎#endif⏎};` gave `class C<T>⏎    where T : class⏎{⏎#if DEBUG⏎    T _x;⏎#endif⏎}`; now `};` stays on the brace's line. RH5404 on `class C { int _y;⏎#if DEBUG⏎    int _x;⏎#endif⏎};` gave `class C⏎{⏎    int _y;⏎#if DEBUG⏎    int _x;⏎#endif⏎}`; now `};` stays the same way.

## Decisions

### The column of a kept semicolon is the closing brace's (question 1)

The maintainer chose the column of the closing brace's line (answer "as recommended"), so the kept semicolon of the asked input stays where the author wrote it and the output equals the input. The alternative was one level deeper, as FMT-INDENT-034 places a continuation line. That line reads like an empty statement inside a block, which is the layout issue thoenissen/Reihitsu#1960 called wrong. FMT-INDENT-040 states the column.

### The RH5110 and RH5404 fixes keep an empty type's braces (question 2)

The maintainer chose that these fixes keep the braces of an empty type they format where disabled text lies behind its closing brace, outside the formatted declaration (answer "as recommended"). FMT-STRUCT-018 states that its cases are read at the node-level entry points that see the document too — the fixes format through `FormatNodeInDocumentAsync` —, so the fix gives the result whole-document formatting gives, and still corrects the constraint or the layout it was offered for. The alternative was to withhold the fix there, next to RH5110-005 and RH5404-004, and leave the diagnostic reported.

### A directive between a closing brace and its semicolon is not declared unsupported (question 3)

The maintainer chose not to declare the shape unsupported (answer "as recommended"). Declaring it would refuse whole files whose output the maintainer had already answered — `}⏎#if X⏎#endif⏎;` and `}⏎#if !X⏎;⏎#endif` lose the semicolon — while an empty type followed by disabled text with no semicolon token would still need FMT-STRUCT-018's guard. The keep is a cheap local check of where directives stand. Under the option not chosen, the CLI would leave every file holding a conditional directive or disabled text between a declaration's closing brace and its semicolon unchanged and report it, and the RH5110, RH5404, and empty-type fixes would not be offered on such a declaration (SHARED-FIX-010).

### The keep condition is decided by where directives stand

This is not a maintainer answer. Every output it restores broke a build (FMT-PIPE-003), and every other output it changes is a rare class left as written. The condition keeps every shape the maintainer answered as removed in [the change that introduced the removal](type-semicolon-removal.md) (question 9): `}⏎#if X⏎#endif⏎;` and `}⏎#if !X⏎;⏎#endif` still lose the semicolon.

### Disabled text keeps the semicolon of a type with members

This is not a maintainer answer either. To tell a disabled semicolon of another branch from disabled code that the semicolon ends, the formatter would have to read disabled text. FMT-PIPE-003 and *Special cases do not grow the source* exclude that, so every gap with disabled text keeps the semicolon.

### A conditional directive inside the declaration keeps the semicolon

This is not a maintainer answer. Reading only the gap misses a conditional group that ends inside the declaration, which lets another build read the closing brace as the end of other code, and removing the semicolon then breaks that build (FMT-PIPE-003). Telling which brace another build pairs it with would mean reconstructing that build, which *Special cases do not grow the source* excludes for a rare class, so the class is refused by its cause: a conditional directive in the trivia of a token of the declaration behind its first token, up to the closing brace, keeps the semicolon. A semicolon behind a type's closing brace is rare, and the refusal leaves it as written, nothing else; the rest of the file is formatted. The shape is not declared unsupported, for the reason of question 3: a cheap local check suffices, and declaring would refuse whole files.

## Alternatives considered

- **The empty-type fixes' condition (SHARED-EMPTY-007) for the formatter too, as the issue proposed** — rejected. It keeps the semicolon in `}⏎#if !X⏎;⏎#endif`, which the maintainer answered as removed (question 9 of the change this depends on). The formatter's condition is that one minus the group of one branch the gap opens.
- **Keep the semicolon one level deeper, as a continuation line** — rejected by the maintainer (question 1).
- **Read only the gap between the closing brace and the semicolon** — rejected: a conditional group that ends inside the declaration lets another build read the brace as the end of other code, which the gap does not show.
- **Find the brace that another build pairs the closing brace with, and keep the semicolon only where it differs** — rejected: it means reconstructing another build for a rare class (`sdd/policy.md`, *Special cases do not grow the source*).
- **Keep the semicolon only where the declaration holds disabled text** — rejected: a branch that only excludes the analyzed build's code (`#if !X`) holds no disabled text and still lets another build pair the brace differently.
- **Read disabled text to keep the semicolon or the braces only where another build reads a semicolon or a declaration there** — rejected: it means parsing disabled text for a rare class (`sdd/policy.md`, *Special cases do not grow the source*).
- **Declare a directive or disabled text between a declaration's closing brace and its semicolon unsupported** — rejected by the maintainer (question 3).
- **Withhold the RH5110 and RH5404 fixes for an empty type with disabled text behind it** — rejected by the maintainer (question 2).
