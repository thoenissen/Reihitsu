# A semicolon behind a declaration's closing brace is removed

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-STRUCT-031 (new), FMT-STRUCT-017, FMT-STRUCT-018, FMT-STRUCT-032 (issued and retired in this change), FMT-INDENT-039 (issued and retired in this change), SHARED-EMPTY-005 (restated; the code fix does not change), RH5110-005 (new), RH5404-004 (new) |
| Depends on | [An empty type body followed by a semicolon is reported and converted](../2026-11/empty-type-stray-semicolon.md) |

## What

C# allows a semicolon behind the closing brace of a type declaration, an enum, an extension block, and a block-scoped namespace (`class C { int _x; };`). The compiler makes it the declaration's own semicolon token; it declares nothing. Today the formatter keeps it: on the brace's line it stays as written, and on a line of its own it is indented one level deeper than the brace, as a continuation line (FMT-INDENT-034), so it reads like an empty statement inside a nested block. With a comment, a directive, or disabled text between the brace and the semicolon, the comment and the semicolon are indented the same way.

Now:

- **FMT-STRUCT-031** — the structural-transform phase removes the semicolon, on the brace's line or on a line of its own, whatever lies between the brace and the semicolon. The output is the output of the same code without the semicolon: the whitespace and line breaks directly in front of the semicolon go with it, back to the brace or to the comment, directive, or disabled text nearest in front of it; what stood behind the semicolon on its line follows — on the next line behind a comment or directive that ends before the semicolon's line, so exactly one line break stays behind it: always behind a `//` or `///` comment and a directive, and behind a `/* */` or `/** */` comment when the semicolon stands on a later line; on its line behind a delimited comment that ends on the semicolon's line. The blank lines behind the semicolon's line stay. Whether the file ends with a line break stays FMT-CLEAN-005's and FMT-CLEAN-007's. Every comment, directive, and disabled text between the brace and the semicolon stays where it was written; a conditional group that held only the semicolon stays, empty. A semicolon that the tree's preprocessor symbols exclude is disabled text and stays.
- **FMT-STRUCT-018** — trivia between the closing brace and the semicolon of an empty type no longer keeps its braces: the semicolon goes, and FMT-STRUCT-017 converts the declaration as it converts it without the semicolon. Trivia inside the body or around the header still keeps the braces; such a type loses its semicolon and keeps its braces.
- **FMT-STRUCT-017** — restated on FMT-STRUCT-031: a semicolon behind the braces of an empty type is removed by FMT-STRUCT-031, and the declaration is converted as it is without it. Its output for the inputs it covered does not change.
- **SHARED-EMPTY-005** — restated so it no longer depends on FMT-STRUCT-018's dropped clause: the empty-type code fixes stay withheld where a comment, directive, or disabled text lies between the closing brace and the semicolon. Nothing the fixes do changes.
- **RH5110-005, RH5404-004** — the RH5110 and RH5404 fixes, which format a type declaration through the formatter and so remove its semicolon, are withheld where a comment, a directive, or disabled text lies between the closing brace and the semicolon of the declaration they format, the same gap that withholds the empty-type fixes. FMT-STRUCT-031 states that no caller passes such a node to a node-level entry point, so it does not decide that case there. Whole-document formatting is not affected.

No analyzer rule reports the semicolon (P11): the formatter does more than the analyzers here, and no rule is added.

## Why

Issue thoenissen/Reihitsu#1960 reports the indented semicolon. The maintainer decided to remove it (question 1), behind every declaration that owns one (question 2), and whatever stands between the brace and the semicolon (question 9); an empty type that loses it is converted as the same code without it (question 10); a comment on a line of its own keeps its line, whatever its kind (question 12). See *Decisions*.

The semicolon says nothing: the declaration ends at its closing brace. Joining it to the brace (`};`) would keep a token that a C# author rarely writes on purpose and that the formatter already drops for empty types (FMT-STRUCT-017); keeping it on its own line keeps the line that looks like an empty statement. Removing it follows the trailing-comma removals (FMT-STRUCT-019, FMT-STRUCT-020), which drop a separator the grammar allows and the code does not need. It is safe in every build configuration: directives keep their lines and order, disabled text is not touched, and only the declaration's own token goes.

## Visible output changes

"Before" is today's output on `main` (`scripts/format.sh`). "After" equals today's output for the same input with the semicolon removed as FMT-STRUCT-031 says. Every input is formatted with the newest C# version unless a case names another.

### A semicolon on a line of its own behind a type with members

```csharp
class G
{
    int _x;
}
;

class H
{
    int _y;
}
```

Before:

```csharp
class G
{
    int _x;
}
    ;

class H
{
    int _y;
}
```

After:

```csharp
class G
{
    int _x;
}

class H
{
    int _y;
}
```

The blank line between `G` and `H` is the one the author wrote behind the semicolon's line. Without it the output has none: the formatter inserts no blank line between two type declarations today (`class G⏎{⏎    int _x;⏎}⏎class H` stays so), and the removal inserts none either (question 3).

### A semicolon on the closing brace's line

```csharp
class H
{
    int _y;
};
```

Before: unchanged.

After:

```csharp
class H
{
    int _y;
}
```

### A comment behind the semicolon

```csharp
class D
{
    int _x;
}; // note

class F
{
    int _x;
}
; // note
```

Before:

```csharp
class D
{
    int _x;
}; // note

class F
{
    int _x;
}
    ; // note
```

After:

```csharp
class D
{
    int _x;
} // note

class F
{
    int _x;
} // note
```

### A nested type, an enum, an extension block, and a namespace

```csharp
namespace N
{
    enum E
    {
        A
    }
    ;

    static class X
    {
        struct S
        {
            int _x;
        };

        extension(int i)
        {
            public int P => i;
        };
    }
}
;
```

Before:

```csharp
namespace N
{
    enum E
    {
        A
    }
        ;

    static class X
    {
        struct S
        {
            int _x;
        };

        extension(int i)
        {
            public int P => i;
        };
    }
}
    ;
```

After:

```csharp
namespace N
{
    enum E
    {
        A
    }

    static class X
    {
        struct S
        {
            int _x;
        }

        extension(int i)
        {
            public int P => i;
        }
    }
}
```

A file-scoped namespace (`namespace N;`) has no closing brace and is not affected.

### Empty types the conversion leaves braced

FMT-STRUCT-017 does not convert an empty enum, an empty type under a C# version without its semicolon form, or an empty type whose body holds a comment or a directive (FMT-STRUCT-018). Their semicolon is now removed like any other:

```csharp
enum Empty
{
};

class Inside
{
    // reserved
};
```

Before: unchanged.

After:

```csharp
enum Empty
{
}

class Inside
{
    // reserved
}
```

Under C# 11, `class C⏎{⏎};` becomes `class C⏎{⏎}` (before: unchanged).

### Blank lines around a semicolon on its own line

```csharp
class A
{
    int _x;
}

;
class B
{
    int _x;
}
;

class C
{
    int _x;
}
```

Before:

```csharp
class A
{
    int _x;
}

    ;
class B
{
    int _x;
}
    ;

class C
{
    int _x;
}
```

After:

```csharp
class A
{
    int _x;
}
class B
{
    int _x;
}

class C
{
    int _x;
}
```

The blank line between the brace and the semicolon goes with the semicolon, as it does when FMT-STRUCT-017 converts an empty type (`class C⏎{⏎}⏎⏎;⏎class D` gives `class C;⏎class D` today); the blank line behind the semicolon's line stays in front of `class C` (question 4).

### A comment, a directive, or disabled text between the closing brace and the semicolon

```csharp
class A
{
    int _x;
}
// c
;

class B
{
    int _x;
} // c
;

class C
{
    int _x;
}
#if X
#endif
;

class D
{
    int _x;
} /* note */;

class E
{
    int _x;
}
#if !X
;
#endif

class F
{
    int _x;
}
// about G
;
class G
{
    int _x;
}
```

Before:

```csharp
class A
{
    int _x;
}

    // c
    ;

class B
{
    int _x;
} // c
    ;

class C
{
    int _x;
}
#if X
#endif
    ;

class D
{
    int _x;
} /* note */;

class E
{
    int _x;
}
#if !X
    ;
#endif

class F
{
    int _x;
}

    // about G
    ;
class G
{
    int _x;
}
```

After:

```csharp
class A
{
    int _x;
}

// c

class B
{
    int _x;
} // c

class C
{
    int _x;
}
#if X
#endif

class D
{
    int _x;
} /* note */

class E
{
    int _x;
}
#if !X
#endif

class F
{
    int _x;
}

// about G
class G
{
    int _x;
}
```

The blank line above an own-line comment is FMT-BLANK-011's and stays. `E`'s group stays, empty: parsed without a symbol `X`, as `reihitsu-format` parses, the semicolon is a token; behind `#if X` it would be disabled text, which stays as written. `F` shows the shape in which a comment changes what it stands in front of: `// about G`, written between `F`'s brace and its semicolon, stands directly in front of `class G` once the semicolon is gone, as it would had the author not written the semicolon.

A documentation comment in that gap does the same, and then documents the declaration behind it, as it would without the semicolon; in front of the semicolon it documented nothing:

```csharp
class C
{
    int _x;
} /** c */;
class D
{
    int _y;
}
```

Before: unchanged.

After:

```csharp
class C
{
    int _x;
}

/** c */
class D
{
    int _y;
}
```

Inside a namespace, with the comment in front of the semicolon on its line:

```csharp
namespace N
{
    class A
    {
        int _x;
    }
    /* c */ ;
}
```

Before:

```csharp
namespace N
{
    class A
    {
        int _x;
    }
        /* c */ ;
}
```

After:

```csharp
namespace N
{
    class A
    {
        int _x;
    }

    /* c */
}
```

### A delimited comment on a line of its own, with code behind the semicolon

```csharp
class D
{
    int _x;
}
/* g */
; class E
{
    int _x;
}
```

Before:

```csharp
class D
{
    int _x;
}

    /* g */
    ;
class E
{
    int _x;
}
```

After:

```csharp
class D
{
    int _x;
}

/* g */
class E
{
    int _x;
}
```

The comment keeps its own line, as a `//` comment does, and the blank line above it is FMT-BLANK-011's: the output of the same code without the semicolon. The same holds for `/** g */`, for a comment on several lines, for a `//` comment behind the semicolon (`/* g */⏎; // h` gives `⏎/* g */⏎// h`), for an empty type in front (`class C⏎{⏎}⏎/* g */⏎; class E⏎{⏎}` gives `class C;⏎⏎/* g */⏎class E;`), and inside a namespace. A comment behind the closing brace (`} /* g */⏎; class E`) keeps its line the same way. A comment on the semicolon's line keeps what stood behind the semicolon on its line: `/* g */ ; class E` gives `/* g */ class E`.

### An empty type with trivia between the closing brace and the semicolon

The semicolon goes, and the type is converted as the same code without the semicolon is converted today:

```csharp
class A
{
}
// c
;

class B
{
} // c
;

class C
{
} /* note */;

class D
{
}
#if X
#endif
;
```

Before:

```csharp
class A
{
}

    // c
    ;

class B
{
} // c
    ;

class C
{
} /* note */;

class D
{
}
#if X
#endif
    ;
```

After:

```csharp
class A;

// c

class B; // c

class C; /* note */

class D;
#if X
#endif
```

RH5412 to RH5416 and RH5418 still report these declarations and still offer no code fix (SHARED-EMPTY-005), so only formatting clears the diagnostic, as it does today for the braces it keeps.

### Code fixes that format a type declaration

The structural transforms apply through every entry point (FMT-STRUCT-016), so a code fix that formats a type declaration through the formatter removes its semicolon too, and that of every type nested in it. Its result is the one whole-document formatting gives the declaration. Where a comment, a directive, or disabled text lies between the closing brace and the semicolon of the declaration the fix formats, the fix is withheld (RH5110-005, RH5404-004): once the semicolon is gone, that trivia lies outside the formatted declaration.

RH5110 (Generic type constraints should be on their own line):

```csharp
class C<T> where T : class
{
    T _x;
}
;
```

Before:

```csharp
class C<T>
    where T : class
{
    T _x;
}
    ;
```

After:

```csharp
class C<T>
    where T : class
{
    T _x;
}
```

`class C<T> where T : class { T _x; };` gives the same result; before, it ended with `};`.

RH5110 with a comment between the closing brace and the semicolon:

```csharp
namespace N
{
    class C<T> where T : class
    {
        T _x;
    }
    // c
    ;
}

class D<T> where T : class
{
    T _x;
} // c
;
```

Before (both diagnostics fixed):

```csharp
namespace N
{
    class C<T>
        where T : class
    {
        T _x;
    }

        // c
        ;
}

class D<T>
    where T : class
{
    T _x;
} // c
    ;
```

After: both classes are still reported, and no code fix is offered for either (RH5110-005). The same holds for `} /* c */;` and for a directive between the brace and the semicolon. Formatting the document removes both semicolons and lays out the constraint clauses:

```csharp
namespace N
{
    class C<T>
        where T : class
    {
        T _x;
    }

    // c
}

class D<T>
    where T : class
{
    T _x;
} // c
```

A comment behind the semicolon, or in front of the semicolon of a type nested inside the formatted declaration, does not withhold the fix: `class D<T> where T : class⏎{⏎    T _x;⏎}; // c` gives `class D<T>⏎    where T : class⏎{⏎    T _x;⏎} // c` (before: `}; // c`).

RH5404 (Element must not be on a single line), on the outer type of `class H { class I { int _x; }; }`:

Before:

```csharp
class H
{
    class I
    {
        int _x;
    };
}
```

After:

```csharp
class H
{
    class I
    {
        int _x;
    }
}
```

RH5404 on an enum that owns its semicolon — the analyzer reports `E` here, since it skips only type declarations that have a semicolon:

```csharp
class C
{
    enum E { A, B };
}

class D
{
    enum E { A, B }; // note
}
```

Before:

```csharp
class C
{
    enum E
    {
        A, B
    };
}

class D
{
    enum E
    {
        A, B
    }; // note
}
```

After:

```csharp
class C
{
    enum E
    {
        A, B
    }
}

class D
{
    enum E
    {
        A, B
    } // note
}
```

RH5404 on an enum with a comment between its closing brace and its semicolon:

```csharp
enum E { A, B } /* c */;
```

Before:

```csharp
enum E
{
    A, B
} /* c */;
```

After: the enum is still reported, and no code fix is offered (RH5404-004). Formatting the document gives `enum E⏎{⏎    A, B⏎} /* c */`.

The attribute placement and list-shape fixes of class, struct, interface, and enum attributes (RH5505 to RH5510, RH5521, RH5522) leave the semicolon of the declaration they fix as it stands today; their results do not change. The empty-type fixes (RH5412 to RH5416, RH5418) already write one semicolon (SHARED-EMPTY-005) and stay withheld where trivia lies between the closing brace and the semicolon; their results do not change.

No rule page changes: no rule reports the semicolon, and no rule's fix changes what it is for.

## Decisions

The maintainer answered twelve output questions in four batches; the numbers are those of the run.

### The semicolon is removed (question 1)

The maintainer chose removal over joining it to the brace (`};`) and over keeping it on its own line unindented, for the own-line semicolon and for `};` alike, including empty types the conversion leaves braced, nested types, and the results of the RH5110 and RH5404 fixes.

### Extension blocks and block-scoped namespaces too (question 2)

The semicolon behind an extension block and behind a block-scoped namespace is the same token behind the same kind of brace, indented the same way today; the maintainer included both.

### No blank line is inserted (questions 3 and 4)

The removal writes no blank line: `}⏎;⏎class H` gives `}⏎class H`, and a blank line between the brace and an own-line semicolon goes with the semicolon, as it goes when FMT-STRUCT-017 converts an empty type. The maintainer would rather separate two type declarations by a blank line in general; that is a change of its own for every pair of types, not of this removal, and is left to a follow-up.

### The semicolon goes whatever lies between it and the brace (questions 5, 6, 7, 9)

First asked case by case — a comment trailing the brace (`} // c⏎;`, `} /* note */;`, question 5), the blank line above an own-line comment (question 6), a comment in front of the semicolon on its line (question 7) — the maintainer answered each with removal and then confirmed the general rule (question 9): the semicolon is always removed, whatever stands between the brace and the semicolon — a comment, a directive, or disabled text. Shown outputs: `}⏎// c⏎;` gives `}⏎⏎// c`; `}⏎#if X⏎#endif⏎;` gives `}⏎#if X⏎#endif`; `}⏎    /* c */ ;` in a namespace gives `}⏎⏎    /* c */`; and `}⏎#if !X⏎;⏎#endif` gives `}⏎#if !X⏎#endif`, the empty group staying. The directive case is safe in every configuration: the directives keep their lines and order, disabled text is never touched, and only the declaration's own token goes. The blank line above an own-line comment stays (FMT-BLANK-011, question 6).

With no case left in which the semicolon stays, the drafted guard (FMT-STRUCT-032) and the column of a kept semicolon (FMT-INDENT-039) were retired before they shipped, and question 8 — declaring trivia between the brace and the semicolon unsupported — fell away: nothing is left to declare.

### An empty type is converted as without the semicolon (question 10)

An empty type with trivia between `}` and `;` loses the semicolon and is then converted as the same code without the semicolon: `class C⏎{⏎}⏎// c⏎;` gives `class C;⏎⏎// c`, and `class C⏎{⏎} // c⏎;` gives `class C; // c`. That drops FMT-STRUCT-018's clause that kept the braces for trivia in that gap. The empty-type code fixes keep withholding there (SHARED-EMPTY-005): the maintainer's answer covers the formatter's output, and whether the fixes follow it is a decision of its own.

### A documentation comment in the gap documents the next declaration (question 11)

With the semicolon gone, a documentation comment between the closing brace and the semicolon stands in front of the declaration behind it and documents it, as it would without the semicolon: `} /** c */;⏎class D` gives `}⏎⏎/** c */⏎class D`, which is the output for the same code without the semicolon. The maintainer chose this over keeping the semicolon for a documentation comment; no exception is made for documentation comments.

### A comment on a line of its own keeps its line (question 12)

A `/* */` or `/** */` comment, on one line or several, that stands on a line of its own in front of the semicolon, with code or a comment behind the semicolon on its line, keeps its line: `}⏎/* g */⏎; class E` gives `}⏎⏎/* g */⏎class E`, the output of the same code without the semicolon, as for a `//` comment. The maintainer chose this over joining what stood behind the semicolon onto the comment's line (`}⏎/* g */ class E`), for an empty type in front and inside a namespace too. So the rule is stated by its cause: exactly one line break stays behind the comment or directive nearest in front of the semicolon whenever that comment or directive ends before the semicolon's line, whatever its kind.

### The fixes that format such a declaration are withheld

This is not a maintainer answer: it withholds a fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*). A code fix formats only its declaration (FMT-PIPE-010). Once the declaration's own semicolon is removed, a comment, a directive, or disabled text that stood between its closing brace and the semicolon lies behind the declaration, outside the code the fix formats, and only whole-document formatting decides its layout, such as the blank line above a comment on its own line (FMT-BLANK-011). Laying out that gap for one declaration would predict what later phases do outside it. So the RH5110 and RH5404 fixes are withheld for that input (RH5110-005, RH5404-004), as the empty-type fixes already are (SHARED-EMPTY-005), and FMT-STRUCT-031 leaves the node-level result for it undecided, since no caller passes such a node. Whole-document formatting does not change.

## Alternatives considered

- **Join the semicolon to the brace (`};`)** — rejected by the maintainer (question 1): it keeps a token that declares nothing, and the formatter already drops it for empty types.
- **Keep the semicolon on its own line, not indented** — rejected by the maintainer (question 1): the line still reads as an empty statement.
- **Keep the semicolon where a comment, a directive, or disabled text lies between it and the brace, in the brace's column** — the first draft, after the issue comment's proposal; rejected by the maintainer (questions 5 and 9).
- **Join what stood behind the semicolon onto the line of a delimited comment in front of it (`}⏎/* g */ class E`)** — rejected by the maintainer (question 12): the comment the author wrote on a line of its own would take the next declaration onto its line, unlike a `//` comment and unlike the same code without the semicolon.
- **Declare trivia between the brace and the semicolon unsupported** — moot once every such semicolon is removed (question 8).
- **Insert a blank line between the two types when the semicolon goes** — rejected for this change (questions 3 and 4); a blank line between type declarations is a general rule of its own.
- **Offer the empty-type fixes where trivia lies between the closing brace and the semicolon** — not part of this change; the fixes' results stay as they are.
- **Let the RH5110 and RH5404 fixes remove the semicolon where a comment, a directive, or disabled text lies in front of it** — rejected: the fix would either leave that trivia without the layout whole-document formatting gives it, such as the blank line above an own-line comment, or have to predict that layout for code outside the declaration it formats; the input is rare, and the fixes are withheld for it.
- **An analyzer rule that reports the semicolon** — not part of this change (P11); a new rule is a separate decision.
