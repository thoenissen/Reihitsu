# The empty-type fixes convert a declaration with trivia between its closing brace and the semicolon

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-EMPTY-005 (changed), SHARED-EMPTY-006 (new), SHARED-EMPTY-007 (new), SHARED-FIX-003 (changed: one exception to its documentation condition), FMT-STRUCT-018 and FMT-STRUCT-031 (restated; the formatter does not change), RH5110-005 and RH5404-004 (restated; their fixes do not change) |
| Depends on | [A semicolon behind a declaration's closing brace is removed](type-semicolon-removal.md) |

## What

The code fixes of RH5412 to RH5416 and RH5418 replace an empty brace body with a semicolon, and remove a semicolon that follows the closing brace (SHARED-EMPTY-005). Until now they were withheld when a comment, a directive, or disabled text lay between the closing brace and that semicolon; only formatting the document converted such a declaration.

Now the fixes are offered for that gap. The declaration is converted as without the gap, and what stood in the gap stays behind the new semicolon as written (SHARED-EMPTY-006):

- a comment behind the closing brace on its line follows the new semicolon on its line;
- the semicolon's text is removed as the formatter removes it (FMT-STRUCT-031): the whitespace and line breaks directly in front of it go, exactly one line break stays behind a comment or directive that ends its line, and what stood behind the semicolon follows behind it;
- every other comment, directive, and disabled text of the gap keeps its order, line, and column, with the blank lines in front of it; the fix writes no blank line and moves no comment to another line, where formatting the document writes a blank line above a comment on its own line (FMT-BLANK-011) and moves a documentation comment onto its own line in front of the next declaration.

The fixes stay withheld when the semicolon stands inside a conditional group that the gap opens (SHARED-EMPTY-007), and wherever they were withheld before for other reasons (SHARED-EMPTY-004, SHARED-FIX-010).

The RH5110 and RH5404 fixes, which are withheld for the same gap (RH5110-005, RH5404-004), do not change, and neither does the formatter.

## Why

The formatter converts such a declaration, so the rule's own fix was less capable than formatting for the rule's own construct (thoenissen/Reihitsu#2066). The earlier change recorded that whether the fixes follow the formatter here is a decision of its own; the maintainer took it in this change.

## Visible output changes

Each input below is reported by RH5412 today and gets no code fix. RH5413 to RH5416 and RH5418 change in the same way for their kinds. Rule pages do not change: they already say to replace the brace body with a semicolon.

A comment between the closing brace and the semicolon:

```csharp
class A
{
} // note
;

class B
{
}
// c
;

class C
{
} /* note */;

class E;
```

Before: no fix offered. After:

```csharp
class A; // note

class B;
// c

class C; /* note */

class E;
```

A comment behind the semicolon, behind a `//` comment of the gap:

```csharp
class I
{
} // note
; // tail
```

Before: no fix offered. After:

```csharp
class I; // note
// tail
```

Directives and disabled text, parsed without a symbol `X`:

```csharp
class P
{
}
#if X
#endif
;

class Q
{
}
#if X
class R;
#endif
;
```

Before: no fix offered. After:

```csharp
class P;
#if X
#endif

class Q;
#if X
class R;
#endif
```

Blank lines in the gap — the one in front of the comment stays, the one in front of the semicolon goes:

```csharp
class B
{
}

// c

;

class E;
```

Before: no fix offered. After:

```csharp
class B;

// c

class E;
```

A comment of the gap keeps its column:

```csharp
namespace N
{
    class B
    {
    }
    // c
    ;
}
```

Before: no fix offered. After:

```csharp
namespace N
{
    class B;
    // c
}
```

A declaration behind the semicolon on its line:

```csharp
class C
{
} /* note */; class E;
```

Before: no fix offered. After:

```csharp
class C; /* note */
class E;
```

A documentation comment between the closing brace and the semicolon, which documents no declaration in the input and documents `O` in the result:

```csharp
class M
{
} /** d */;
class O;
```

Before: no fix offered. After:

```csharp
class M; /** d */
class O;
```

A semicolon inside a conditional group, parsed without a symbol `X`, stays without a fix:

```csharp
class A
{
}
#if !X
;
#endif
```

Before and after: no fix offered.

## Decisions

### The empty-type fixes are offered for the gap; RH5110 and RH5404 are not part of this change (question 1)

The maintainer chose that the fixes of RH5412 to RH5416 and RH5418 are offered when a comment, a directive, or disabled text lies between the closing brace and the semicolon, converting `class A⏎{⏎} // note⏎;` to `class A; // note` and keeping the trivia. The issue names only these fixes; the RH5110 and RH5404 fixes, withheld for the same gap, stay as they are, and whether they follow is a question of its own.

### The fix leaves the gap as written (question 2)

The maintainer chose that the fix leaves what stood in the gap where it stands behind the converted declaration and adds no blank line and no relocation: `class B⏎{⏎}⏎// c⏎;` gives `class B;⏎// c`, `class I⏎{⏎} // note⏎; // tail` gives `class I; // note⏎// tail`, and `class M⏎{⏎} /** d */;⏎class O;` gives `class M; /** d */⏎class O;`, over the layout that formatting the document gives (`class B;⏎⏎// c`, `class I; // note⏎⏎// tail`, `class M;⏎⏎/** d */⏎class O;`). The neighbours on which both readings agree were shown with it: `} /* note */;` gives `class C; /* note */`, and a conditional directive pair stays behind `class P;`. The fix changes only the declaration and keeps the blank lines around it as the author wrote them (SHARED-FIX-006); a missing blank line above a comment is RH5020's to report, before and after the fix.

### A documentation comment of the gap documents the next declaration

This follows from the answer to question 2: a documentation comment between the closing brace and the semicolon documents no declaration, and once the semicolon is gone it stands in front of the next declaration, which it then documents — as it does once formatting the document has removed the semicolon (decision 11 of the earlier change). SHARED-FIX-003 forbids a fix to change which declarations a documentation comment documents; it states this case as an exception.

### No fix for a semicolon inside a conditional group

This is not a maintainer answer: it withholds a fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*). When the gap opens a conditional group that closes behind the semicolon, another branch of the group can hold a semicolon of its own, which a build compiling that branch would then read behind the semicolon declaration, where it does not compile. The fix decides this from where the directives stand, as SHARED-FIX-009 asks of every conditional directive that withholds a fix, so it is withheld for every semicolon inside a conditional group (SHARED-EMPTY-007), also where the other branches are empty. A group that opens and closes in the gap in front of the semicolon does not withhold the fix.

### The node-level formatter result stays undecided for the gap

FMT-STRUCT-031 does not decide the node-level result for a declaration that ends in its own semicolon with trivia in front of it; the visible result of the empty-type fixes for that input is SHARED-EMPTY-006's, whichever component carries it.

## Alternatives considered

- **Keep the fixes withheld for the gap** — rejected by the maintainer (question 1, option C): the diagnostic would stay without a fix where formatting the document converts the declaration.
- **Write the layout formatting the document gives** (`class B;⏎⏎// c`, the documentation comment moved in front of the next declaration) — rejected by the maintainer (question 2, option B): the fix would write layout outside the declaration it converts.
- **Offer the RH5110 and RH5404 fixes for the same gap** — not part of this change; it is a decision for rules the issue does not name.
- **Withhold the fix for a documentation comment in the gap** — not taken: the maintainer's answer to question 2 shows the documentation comment's output, and formatting the document hands the comment to the next declaration in the same way.
- **Withhold the fix only where another branch of the enclosing conditional group holds disabled text** — rejected: a further check of what the branches hold, for an input that is rare either way; where the directives stand decides.
