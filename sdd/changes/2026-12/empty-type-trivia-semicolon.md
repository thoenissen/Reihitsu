# The empty-type fixes convert a declaration with trivia between its closing brace and the semicolon

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-EMPTY-005 (changed), SHARED-EMPTY-006 (new), SHARED-EMPTY-007 (new), SHARED-EMPTY-008 (new), SHARED-EMPTY-009 (new), SHARED-EMPTY-010 (new), SHARED-EMPTY-011 (new), SHARED-EMPTY-012 (new), FMT-STRUCT-018 and FMT-STRUCT-031 (restated; the formatter does not change), RH5110-005 and RH5404-004 (restated; their fixes do not change) |
| Depends on | [A semicolon behind a declaration's closing brace is removed](type-semicolon-removal.md) |

## What

The code fixes of RH5412 to RH5416 and RH5418 replace an empty brace body with a semicolon, and remove a semicolon that follows the closing brace (SHARED-EMPTY-005). Until now they were withheld when a comment, a directive, or disabled text lay between the closing brace and that semicolon; only formatting the document converted such a declaration.

Now the fixes are offered for that gap. The declaration is converted as without the gap, and what stood in the gap stays behind the new semicolon as written (SHARED-EMPTY-006):

- a comment behind the closing brace on its line follows the new semicolon on its line;
- the semicolon's text is removed as the formatter removes it (FMT-STRUCT-031): the whitespace and line breaks directly in front of it go, exactly one line break stays behind a comment or directive that ends its line, and what stood behind the semicolon follows behind it;
- what stood behind the semicolon and now starts a line of its own starts in the converted declaration's column, as formatting the document starts it;
- every other comment, directive, and disabled text of the gap keeps its order, line, and column, with the blank lines in front of it; the fix writes no blank line and moves no comment to another line, where formatting the document writes a blank line above a comment on its own line (FMT-BLANK-011).

The fixes stay withheld when the gap holds disabled text or a conditional directive of a group that does not open and close in the gap (SHARED-EMPTY-007), when it holds a documentation comment (SHARED-EMPTY-008), when removing the semicolon would put the containing type's or namespace's closing brace at the start of a line (SHARED-EMPTY-009), when the gap holds a region directive (SHARED-EMPTY-010), when removing the semicolon would put code or a comment at the start of a line and the declaration's line does not begin with a member (SHARED-EMPTY-011), when a documentation comment stands behind the semicolon on its line (SHARED-EMPTY-012), and wherever they were withheld before for other reasons (SHARED-EMPTY-004, SHARED-FIX-010). The diagnostic stays reported in each case.

The RH5110 and RH5404 fixes, which are withheld for the same gap (RH5110-005, RH5404-004), do not change, and neither does the formatter. The shape is not declared unsupported.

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

Directives, parsed without a symbol `X` — a conditional group that opens and closes in the gap and holds no disabled text, and a `#pragma`:

```csharp
class P
{
}
#if X
#endif
;

class S
{
}
#pragma warning disable CS0168
;
```

Before: no fix offered. After:

```csharp
class P;
#if X
#endif

class S;
#pragma warning disable CS0168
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

Code behind the semicolon that the removal puts at the start of a line, behind a `//` comment, a delimited comment that ends its line, and a directive of the gap, and a comment behind the semicolon there:

```csharp
namespace N
{
    class B
    {
    } // note
    ; class E;

    class C
    {
    } /* note */
    ; class F;

    class D
    {
    }
#if X
#endif
    ; class G;

    class H
    {
    } // note
    ; // tail
}
```

Before: no fix offered. After:

```csharp
namespace N
{
    class B; // note
    class E;

    class C; /* note */
    class F;

    class D;
#if X
#endif
    class G;

    class H; // note
    // tail
}
```

A documentation comment, disabled text, a conditional directive of a group that reaches beyond the gap, a containing declaration's closing brace that the removal would put at the start of a line, a region directive in the gap, code behind the semicolon that the removal would put at the start of a line where the declaration's line does not begin with a member, and a documentation comment behind the semicolon stay without a fix, parsed without a symbol `X`:

```csharp
class M
{
} /** d */;
class O;

class A
{
}
#if !X
;
#endif

class Q
{
}
#if X
class R;
#endif
;

namespace N
{
    class T
    {
    } // note
    ; }

class U
{
}
#region R
#endregion
;

namespace V { class W
{
} // note
; class Z;
}

namespace X
{
    class Y
    {
    } // note
    ; /// x
}
```

Before and after: no fix offered.

## Decisions

### The empty-type fixes are offered for the gap; RH5110 and RH5404 are not part of this change (batch 1, question 1)

The maintainer chose that the fixes of RH5412 to RH5416 and RH5418 are offered when a comment, a directive, or disabled text lies between the closing brace and the semicolon, converting `class A⏎{⏎} // note⏎;` to `class A; // note` and keeping the trivia. The issue names only these fixes; the RH5110 and RH5404 fixes, withheld for the same gap, stay as they are, and whether they follow is a question of its own.

### The fix leaves the gap as written (batch 1, question 2)

The maintainer chose that the fix leaves what stood in the gap where it stands behind the converted declaration and adds no blank line and no relocation: `class B⏎{⏎}⏎// c⏎;` gives `class B;⏎// c`, and `class I⏎{⏎} // note⏎; // tail` gives `class I; // note⏎// tail`, over the layout that formatting the document gives (`class B;⏎⏎// c`, `class I; // note⏎⏎// tail`). The neighbours on which both readings agree were shown with it: `} /* note */;` gives `class C; /* note */`, and a conditional directive pair stays behind `class P;`. The fix changes only the declaration and keeps the blank lines around it as the author wrote them (SHARED-FIX-006); a missing blank line above a comment is RH5020's to report, before and after the fix. The output that answer showed for a documentation comment of the gap (`class M; /** d */⏎class O;`) is replaced by the next decision.

### No fix for a documentation comment of the gap (batch 2, question 1)

The maintainer chose that the fix is not offered when a documentation comment, `///` or `/** */`, lies between the closing brace and the semicolon; the diagnostic stays (SHARED-EMPTY-008). Such a comment documents no declaration there; once the semicolon is gone it would document the declaration that follows, or join the documentation written for it, and a `///` comment behind the new semicolon would be newly reported by RH8303. SHARED-FIX-003 therefore keeps its documentation condition without an exception. The comment is recognized by its text — three slashes, not four; `/**`, not `/**/` — so whether the fix is offered does not depend on the documentation mode.

### The shape is not declared unsupported (batch 2, question 2)

The maintainer chose not to declare a comment, a directive, or disabled text between a type's closing brace and the semicolon behind it unsupported, neither the whole gap nor only its conditional members: formatting stays as it is, the fix converts as decided above, and the conditional members are refused by the fix alone (SHARED-EMPTY-007).

### Code behind the semicolon starts in the declaration's column (batch 2, question 3)

The maintainer chose that code behind the semicolon which the removal puts at the start of a line, behind a comment or directive of the gap that ends its line, starts in the converted declaration's column, as formatting the document starts it: `    } // note⏎    ; class E;` gives `    class B; // note⏎    class E;`, and so behind a delimited comment that ends its line and behind a directive. A comment that stood behind the semicolon starts there in the same column; the fix still writes no blank line in front of it.

### No fix where a build can read the gap differently

This is not a maintainer answer: it withholds a fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*). When the gap holds disabled text, or a conditional directive whose group's `#if` or `#endif` stands outside the gap, another build compiles other code between the brace and the semicolon or reads the semicolon as the end of other code — a declaration in disabled text, a semicolon of another branch, or a branch that ends in front of the semicolon — and that build no longer compiles once the fix has removed the semicolon and the braces. The fix decides this from where the directives stand and whether disabled text is present, as SHARED-FIX-009 asks of every conditional directive that withholds a fix (SHARED-EMPTY-007). A group that opens and closes in the gap without disabled text, as in `class P` above, keeps the fix, as the maintainer's answer to batch 1, question 2 showed.

### No fix where the removal puts the containing declaration's closing brace at the start of a line

This is not a maintainer answer: it withholds a fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*). When the closing brace of the containing type or namespace stands behind the semicolon on its line, and the removal puts it at the start of a line behind a comment or directive of the gap, the column rule of the previous decision would indent that brace to the converted declaration's column, where formatting the document puts it one level out. Writing it there would make the fix lay out the containing declaration, outside the declaration it converts, so the fix is withheld for that input instead (SHARED-EMPTY-009): `    } // note⏎    ; }` stays reported without a fix. The previous decision's reason — the next member or comment starts where formatting starts it — does not reach a closing brace. A closing brace that already starts its own line behind the semicolon's line keeps the fix, and so does an ordinary comment between the semicolon and the closing brace on its line, which the removal puts at the start of the line in front of the brace. The fix decides this from the text between the semicolon and the next token, the same in every documentation mode. A documentation comment in that place is withheld instead (SHARED-EMPTY-012, below).

### No fix for a region directive in the gap

This is not a maintainer answer: it withholds a fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*). A `#region` or `#endregion` directive between the closing brace and the semicolon is leading trivia of the semicolon, a token of the declaration, so it stands inside a member, and formatting the document refuses the file (FMT-UNSUP-023). The fix is withheld for it, wherever the directive that pairs with it stands (SHARED-EMPTY-010), so it does not convert a declaration that formatting the document leaves unchanged; the output equals the one before this change. A region around the declaration and its semicolon keeps the fix.

### No fix where the declaration's line does not begin with a member

This is not a maintainer answer: it withholds a fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*). The column that code behind the semicolon gets at a new line start (batch 2, question 3) is the whitespace in front of the first token of the declaration's line. When that line begins with other code, as in `namespace N { class A⏎{⏎} // note⏎; class E;`, that whitespace is not a member's column, and the column formatting the document gives (`    class E;`) only the containing declaration's layout decides; the answer's reason gives no single output there. The fix is withheld when the removal puts code or a comment at the start of a line and the declaration's line does not begin with a member, as SHARED-FIX-007 decides it for the members it separates (SHARED-EMPTY-011). With nothing behind the semicolon on its line, or on a line that begins with the declaration's attribute list, the fix is offered.

### No fix for a documentation comment behind the semicolon

This is not a maintainer answer: it withholds a fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*). A documentation comment behind the semicolon on its line, `///` or `/** */`, is the semicolon's trailing trivia without documentation parsing and the next token's leading trivia with it — the containing declaration's closing brace, a member, or the end-of-file token. Keeping it in its place behind the converted declaration asks the fix to read one comment from different places in different modes; the result depended on the mode at the end of the file after it had already been made mode-independent in front of a closing brace, two findings of one class. The fix is therefore withheld, by that cause alone, when the gap holds a comment, a directive, or disabled text and a documentation comment, recognized by its text as for the gap (SHARED-EMPTY-008), stands between the semicolon and the next token on the semicolon's line (SHARED-EMPTY-012) — in every mode, whatever the next token is, and wherever the removal puts the comment: at the start of a line or on the converted declaration's line (`} /* note */; /// x` and `} /* note */; /** x */ class E;` are withheld too). The semicolon's line ends at the first line break outside a comment, so a line break inside a delimited comment does not end it: `} // note⏎; /* a⏎b */ /// x⏎class E;` is withheld too, in every mode, while a documentation comment on a line after the semicolon's line keeps the fix. This replaces an earlier reading of the run, not a maintainer answer, that offered `    } // note⏎    ; /** x */ }` and `    } // note⏎    ; /// x⏎}` with the comment in the declaration's column. An ordinary comment there keeps the fix, as `class H … ; // tail` above shows. A documentation comment behind the semicolon of a declaration whose gap holds only whitespace and line breaks stays SHARED-EMPTY-005's, unchanged by this change.

### The node-level formatter result stays undecided for the gap

FMT-STRUCT-031 does not decide the node-level result for a declaration that ends in its own semicolon with trivia in front of it; the visible result of the empty-type fixes for that input is SHARED-EMPTY-006's, whichever component carries it.

## Alternatives considered

- **Keep the fixes withheld for the gap** — rejected by the maintainer (batch 1, question 1, option C): the diagnostic would stay without a fix where formatting the document converts the declaration.
- **Write the layout formatting the document gives** (`class B;⏎⏎// c`) — rejected by the maintainer (batch 1, question 2, option B): the fix would write layout outside the declaration it converts.
- **Offer the RH5110 and RH5404 fixes for the same gap** — not part of this change; it is a decision for rules the issue does not name.
- **Offer the fix for a documentation comment of the gap**, leaving it in front of the next declaration (`class M; /** d */⏎class O;`) with an exception to SHARED-FIX-003 — rejected by the maintainer (batch 2, question 1, option A).
- **Declare the gap unsupported**, as a whole or only for a conditional directive or disabled text in it — rejected by the maintainer (batch 2, question 2, options B and C).
- **Withhold the fix where the removal puts code behind the semicolon at the start of a line** — rejected by the maintainer (batch 2, question 3, option B).
- **Indent the containing declaration's closing brace one level out** where the removal puts it at the start of a line — rejected: the fix would compute the containing scope's indentation for a rare input (`sdd/policy.md`, *Code-fix coverage*).
- **Ask the unsupported-syntax precheck about the declaration the fix formats**, after the gap has moved behind it, for a region directive in the gap — rejected: it would offer a fix that converts a declaration in a file formatting the document refuses, a visible change no answer covers.
- **Take the column of code behind the semicolon from the formatter's indentation** where the declaration's line begins with other code — rejected: the fix would compute the containing declaration's indentation for a rare input (`sdd/policy.md`, *Code-fix coverage*).
- **Read a documentation comment behind the semicolon from both trivia lists and start it in the declaration's column** — rejected: it repaired the mode dependence one position at a time (in front of a closing brace, then at the end of the file), and each repair left the next position to find; the comments are recognized by their text instead (SHARED-EMPTY-012).
- **Withhold only where the removal puts the documentation comment at the start of a line** — rejected: it keeps a second condition beside the cause, and leaves a documentation comment that the removal keeps on the declaration's line, or that SHARED-FIX-007's separation moves in front of the next member, to the same mode-dependent placement.
- **Withhold the fix only for a semicolon inside a conditional group that the gap opens** — rejected: a declaration in disabled text, or a branch that opens in front of the declaration and closes in the gap, breaks another build in the same way.
- **Withhold the fix for every conditional directive in the gap** — rejected: it would also withhold the fix for a group that opens and closes in the gap without disabled text, whose output the maintainer was shown and accepted.
