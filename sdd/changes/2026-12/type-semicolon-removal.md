# A semicolon behind a declaration's closing brace is removed

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-STRUCT-018, FMT-STRUCT-031, FMT-STRUCT-032, FMT-INDENT-039 |
| Depends on | [An empty type body followed by a semicolon is reported and converted](../2026-11/empty-type-stray-semicolon.md) |

## What

C# allows a semicolon behind the closing brace of a type declaration, an enum, an extension block, and a block-scoped namespace (`class C { int _x; };`). The compiler makes it the declaration's own semicolon token; it declares nothing. Today the formatter keeps it: on the brace's line it stays as written, and on a line of its own it is indented one level deeper than the brace, as a continuation line (FMT-INDENT-034), so it reads like an empty statement inside a nested block. With a comment, a directive, or disabled text between the brace and the semicolon, the comment and the semicolon are indented the same way.

Now:

- **FMT-STRUCT-031** — the structural-transform phase removes the semicolon, on the brace's line or on a line of its own. A comment behind the semicolon on its line stays on the line of the closing brace, behind it. The line breaks between the brace and the semicolon go with the semicolon; the blank lines behind the semicolon's line stay. Empty types that FMT-STRUCT-017 converts are unaffected: their semicolon already goes into the one semicolon the conversion writes.
- **FMT-STRUCT-032** — a comment, a directive, or disabled text between the closing brace and the semicolon keeps the semicolon, the same cheap check that FMT-STRUCT-018 makes for the braces of an empty type.
- **FMT-INDENT-039** — a semicolon kept so that starts its line takes the column of the closing brace in front of it, instead of one level deeper; a comment on its own line in front of it follows it (FMT-INDENT-006). The blank line that FMT-BLANK-011 puts above such a comment stays.
- **FMT-STRUCT-018** — its sentence "The semicolon then stays behind the closing brace" is narrowed: an empty type whose braces stay because of a comment or directive inside the body loses its semicolon under FMT-STRUCT-031; only trivia between the closing brace and the semicolon keeps it.

No analyzer rule reports the semicolon (P11): the formatter does more than the analyzers here, and no rule is added.

## Why

Issue thoenissen/Reihitsu#1960 reports the indented semicolon. An issue comment, which carries the agent footer and is therefore a proposal (`sdd/policy.md`, *Issue intake*), proposes removing the semicolon instead of moving it, and keeping it, unindented, where trivia lies between it and the brace.

The semicolon says nothing: the declaration ends at its closing brace. Joining it to the brace (`};`) would keep a token that a C# author rarely writes on purpose and that the formatter already drops for empty types (FMT-STRUCT-017); keeping it on its own line keeps the line that looks like an empty statement. Removing it follows the trailing-comma removals (FMT-STRUCT-019, FMT-STRUCT-020), which drop a separator the grammar allows and the code does not need.

A comment, directive, or disabled text between the brace and the semicolon would have to move, or a comment on its own line would come to lead the next declaration (FMT-STRUCT-024), once the semicolon goes. That input is rare; the cheap guard of FMT-STRUCT-018 keeps the semicolon. The kept semicolon then ends the declaration whose brace stands at the declaration's column, so it takes that column instead of the column of a nested block.

## Visible output changes

"Before" is today's output on `main` (`scripts/format.sh`). Every input is formatted with the newest C# version unless a case names another.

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

The blank line between `G` and `H` is the one the author wrote behind the semicolon's line. Without it, as in the issue comment's input, the output has none: the formatter inserts no blank line between two type declarations today (`class G⏎{⏎    int _x;⏎}⏎class H` stays so), and the removal inserts none either. The issue comment's example output shows a blank line there; see *Decisions*.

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

The issue names type declarations. An enum is one; the extension block and the block-scoped namespace are included because their semicolon is the same token, behind the same kind of closing brace, and is indented the same way today. A file-scoped namespace (`namespace N;`) has no closing brace and is not affected.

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

The blank line between the brace and the semicolon goes with the semicolon, as it does when FMT-STRUCT-017 converts an empty type (`class C⏎{⏎}⏎⏎;⏎class D` gives `class C;⏎class D` today); the blank line behind the semicolon's line stays in front of `class C`.

### Trivia between the closing brace and the semicolon keeps it, in the brace's column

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
```

After:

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
```

The blank line above `// c` stays (FMT-BLANK-011). `class D` is unchanged before and after. Inside a namespace the semicolon and the comment take the column of the nested type's brace:

```csharp
namespace N
{
    class A
    {
        int _x;
    }
    // c
    ;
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

        // c
        ;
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

    // c
    ;
}
```

### Code fixes that format a type declaration

The structural transforms apply through every entry point (FMT-STRUCT-016), so a code fix that formats a type declaration through the formatter removes its semicolon too, and that of every type nested in it.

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

The attribute placement and list-shape fixes of class, struct, interface, and enum attributes (RH5505 to RH5510, RH5521, RH5522) leave the semicolon of the declaration they fix as it stands today; their results do not change. The empty-type fixes (RH5412 to RH5416, RH5418) already write one semicolon (SHARED-EMPTY-005); their results do not change.

No rule page changes: no rule reports the semicolon, and no rule's fix changes what it is for.

## Decisions

### The issue comment's proposal is the draft

The issue comment proposes option C (remove the semicolon) and, for trivia between the brace and the semicolon, keeping the semicolon unindented with the blank line of FMT-BLANK-011 above an own-line comment. It is agent text; every visible output change above is the maintainer's to confirm.

### The removal inserts no blank line

The issue comment's example shows a blank line between `}` of `G` and `class H` where the input had none. The formatter does not insert a blank line between two type declarations anywhere else, and the conversion of FMT-STRUCT-017 inserts none when it drops a semicolon on its own line; the draft follows that, so the comment's example output differs from the draft's by that blank line.

## Alternatives considered

- **Join the semicolon to the brace (`};`)** — the issue's option A; rejected by the proposal: it keeps a token that declares nothing, and the formatter already drops it for empty types.
- **Keep the semicolon on its own line, not indented** — the issue's option B; rejected by the proposal: the line still reads as an empty statement.
- **Remove the semicolon also behind a comment that trails the closing brace on its line** (`} // c⏎;` becomes `} // c`, `} /* note */;` becomes `} /* note */`) — the comment would stay where it was written, next to the brace; rejected in the draft for one guard with FMT-STRUCT-018, whose check decides the same gap for empty types, so `class C⏎{⏎} // c⏎;` and `class D⏎{⏎    int _x;⏎} // c⏎;` keep their semicolons alike.
- **Remove the semicolon behind an own-line comment or a directive too** — rejected: the comment, or the directive's group, would then lead the next declaration (FMT-STRUCT-024).
- **An analyzer rule that reports the semicolon** — not part of this change (P11); a new rule is a separate decision.
