# Shared — Empty type declarations

| | |
|---|---|
| ID prefix | SHARED-EMPTY |
| Status | Active |
| Code owners | `EmptyTypeDeclarationShouldUseSemicolonAnalyzerBase`, `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`, `EmptyTypeDeclarationSemicolonAnalysisUtilities` |
| Uses | FMT-BLANK-011, FMT-STRUCT-017, FMT-STRUCT-018, FMT-STRUCT-031, FMT-UNSUP-023, SHARED-COMMENT-001, SHARED-DIAG-008, SHARED-FIX-003, SHARED-FIX-006, SHARED-FIX-007, SHARED-FIX-009, SHARED-FIX-017 |

This spec covers the rules that report a type declaration with an empty brace body: which declarations are reported, what the code fix produces, and when it is withheld. Each rule that uses this spec names the kind of type it checks and the C# version from which that kind has a semicolon declaration. The formatter's counterparts are FMT-STRUCT-017 and FMT-STRUCT-018.

## Non-goals

- Which kind of type a rule checks and from which C# version — each rule's spec: RH5412 for classes, RH5413 for structs, RH5414 for interfaces, RH5415 for records, RH5416 for record structs, RH5418 for unions.
- Empty enums. An enum has no semicolon declaration, and no rule reports its empty body.
- Whether the type is needed at all.
- How the formatter converts an empty type in a document — FMT-STRUCT-017 and FMT-STRUCT-018.

## Requirements

### SHARED-EMPTY-001 — A brace body without members is reported

A rule that uses this spec MUST report a declaration of its kind whose braces enclose no member that the analyzed build compiles — nothing but whitespace, line breaks, comments, preprocessor directives, and code that a conditional directive excludes — when the project's C# version is at least the version the rule names. It MUST report one diagnostic per declaration, located on the declaration's name. A comment after the declaration's header, around the opening brace, or before the closing brace MUST NOT keep the declaration from being reported, and neither MUST a directive or excluded code in the body: the rule judges the members the analyzed build compiles (SHARED-DIAG-008). A semicolon behind the closing brace MUST NOT keep the declaration from being reported either: the declaration still has its brace body, and SHARED-EMPTY-005 decides what the fix does with the semicolon.

Why: A type without members says everything on its declaration line. The two braces add lines but no information, and the semicolon declaration states "no members" directly. A semicolon behind the closing brace changes none of that: the compiler accepts it as the declaration's end, but the body is still there. A comment does not make the type less empty; SHARED-EMPTY-004 decides what it means for the fix.

Example — RH5412, for classes:

```csharp
class {|RH5412:A|}
{
}

class {|RH5412:B|} { }

class C
{
    class {|RH5412:D|}
    {
    }
}

class {|RH5412:E|}
{
    // reserved
}

class {|RH5412:F|}
{
};

class {|RH5412:G|} { };
```

`C` has the member `D` and is not reported.

Example — RH5412, in a build that does not define `DEBUG`:

```csharp
class {|RH5412:A|}
{
#if DEBUG
    int _x;
#endif
}

class {|RH5412:B|}
{
    #region R
    #endregion
}
```

is reported, and no code fix is offered (SHARED-EMPTY-004). In a build that defines `DEBUG`, `A` has the member `_x` and is not reported.

### SHARED-EMPTY-002 — A declaration with members or a semicolon is not reported

A rule that uses this spec MUST NOT report a declaration of its kind that has a member, nor a declaration that already ends with a semicolon instead of a brace body.

Why: A type with members needs its braces, and a semicolon declaration is already the form the rule asks for.

Example — RH5412:

```csharp
class A
{
    int _x;
}

class B;

class C
{
    int _x;
};
```

is not reported.

### SHARED-EMPTY-003 — The fix writes the semicolon declaration

The code fix MUST replace the braces with a semicolon directly after the declaration's header, as FMT-STRUCT-017 does. When no semicolon follows the closing brace, a comment that followed the closing brace on its line MUST follow the semicolon; when one does, SHARED-EMPTY-005 decides.

Why: The semicolon declaration is the form the diagnostic asks for, and it declares the same type. A comment behind the closing brace describes the whole declaration and stays at its end.

Example — RH5412:

```csharp
class {|RH5412:A|}
{
}

class {|RH5412:B|} { }
```

```csharp
class A;

class B;
```

A comment behind the closing brace shares its line with the code the fix removes:

```csharp
class {|RH5412:B|} { } // note
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

### SHARED-EMPTY-004 — The fix is withheld where the formatter keeps the braces

The code fix MUST NOT be offered for a declaration whose braces FMT-STRUCT-018 keeps. A declaration that SHARED-EMPTY-001 reports, such as one with a comment in those places, stays reported.

Why: The braces are the only place a comment there can stay. Removing them would delete the comment the author wrote; moving it would change what it describes, which the fix cannot decide for the author. Where FMT-STRUCT-018 keeps the braces because another build configuration can read a semicolon behind the closing brace, converting the declaration would give that build a second semicolon behind it, which does not compile.

Example — RH5412:

```csharp
class {|RH5412:A|} // note
{
}

class {|RH5412:B|}
// note
{
}

class {|RH5412:C|}
{
    // reserved
}
```

is reported, and no code fix is offered.

Example — RH5412, parsed without a symbol `X`: disabled text behind the closing brace, with no semicolon token behind it, keeps the braces (FMT-STRUCT-018):

```csharp
class {|RH5412:E|}
{
}
#if X
;
#endif
```

is reported, and no code fix is offered.

### SHARED-EMPTY-005 — A semicolon behind the braces becomes the one semicolon

When a semicolon follows the closing brace of a declaration that SHARED-EMPTY-001 reports, the code fix MUST remove the braces and that semicolon and write one semicolon directly after the declaration's header, as FMT-STRUCT-017 does; whitespace and line breaks between the closing brace and the semicolon go with them. A comment that followed that semicolon on its line MUST follow the new semicolon. When a comment, a directive, or disabled text lies between the closing brace and the semicolon, SHARED-EMPTY-006 states what becomes of it, and SHARED-EMPTY-007 to SHARED-EMPTY-012 when the fix is withheld for it.

Why: The semicolon behind the braces declares nothing, and behind a semicolon declaration a second one would not compile, so the declaration keeps exactly one semicolon. A comment behind it describes the whole declaration and stays at its end, as a comment behind the closing brace does (SHARED-EMPTY-003).

Example — RH5412:

```csharp
class {|RH5412:A|}
{
};

class {|RH5412:B|} { };

class {|RH5412:C|}
{
}
;

class {|RH5412:D|}
{
};
```

```csharp
class A;

class B;

class C;

class D;
```

### SHARED-EMPTY-006 — What lies between the closing brace and the semicolon stays behind the declaration

When a comment, a directive, or disabled text lies between the closing brace and the semicolon that SHARED-EMPTY-005 removes — in the closing brace's trailing trivia or in the semicolon's leading trivia —, the code fix MUST convert the declaration as SHARED-EMPTY-005 states, unless SHARED-EMPTY-004 or one of SHARED-EMPTY-007 to SHARED-EMPTY-012 withholds it, and MUST keep that trivia behind the new semicolon, as written:

- **On the brace's line.** What followed the closing brace on its line — a comment, and the whitespace in front of it — MUST follow the new semicolon on its line, as SHARED-EMPTY-003 states for a comment behind the closing brace without a semicolon.
- **The semicolon's text.** The semicolon's text MUST be removed as FMT-STRUCT-031 removes it: the whitespace and line breaks directly in front of the semicolon go with it, back to the comment, directive, or disabled text nearest in front of it; exactly one line break stays behind a comment or directive that ends before the semicolon's line; and what stood behind the semicolon on its line follows behind that line break, or, behind a delimited comment that ends on the semicolon's line, on that line.
- **Behind the semicolon.** What stood behind the semicolon on its line — the next member, or a comment — is not part of the gap. When the semicolon's text removal puts it at the start of a line, behind a comment or directive of the gap that ends its line, it MUST start with the indentation of the line where the converted declaration's chain starts (SHARED-FIX-007, *The line begins with a member*) — the whitespace in front of that line's first token —, so that it starts in the converted declaration's column, as formatting the document starts it. Otherwise it stays behind what precedes it on its line, and a next member that then shares its line with the converted declaration is separated as SHARED-FIX-007 (*Shared line*) states; so is the closing brace of the type or namespace that contains the declaration where it then shares that line, behind a comment of the gap or behind nothing but whitespace (SHARED-FIX-007, *The closing brace of the list*). What stood behind the semicolon on its line is read from the text, the same in every documentation mode, whether the parse makes a comment there the semicolon's trailing trivia or the next token's leading trivia; where it holds a documentation comment, `///` or `/** */`, SHARED-EMPTY-012 withholds the fix. When what the removal would put at the start of a line is the closing brace of the type or namespace that contains the declaration, SHARED-EMPTY-009 withholds the fix, and when the line where the converted declaration's chain starts does not begin with a member, SHARED-EMPTY-011.
- **Every other line of the gap.** Every comment, directive, and disabled text of the gap MUST keep its order, its line, and its column, and the blank lines in front of each of them MUST stay. The fix MUST NOT write a blank line in front of a comment of the gap, also where formatting the document writes one (FMT-BLANK-011), and MUST NOT move a comment of the gap onto another line.

Why: The maintainer decided that the fix is offered for such a gap and that it changes only the declaration. Once the semicolon is gone, what stood between the brace and the semicolon stands behind the semicolon declaration, where formatting the document leaves it as well (FMT-STRUCT-031); the fix leaves it as the author wrote it, as it leaves the blank lines around the declaration (SHARED-FIX-006), instead of also writing the layout that formatting the document gives the code behind the declaration. The semicolon's text goes as FMT-STRUCT-031 removes it, so a `//` comment or a directive keeps the line break that ends it, and no code is joined onto its line. What stood behind the semicolon then starts a line of its own; the maintainer decided that it starts there in the column of the converted declaration, as formatting the document starts it, since the fix put it at the start of that line and the column it had behind the semicolon says nothing about its new line.

Example — RH5412, a comment between the closing brace and the semicolon:

```csharp
class {|RH5412:A|}
{
}
// note
;

class {|RH5412:B|}
{
}
// c
;

class {|RH5412:C|}
{
}
/* note */
;

class E;
```

```csharp
class A;
// note

class B;
// c

class C;
/* note */

class E;
```

Example — RH5412, a comment behind the semicolon, on its line:

```csharp
class {|RH5412:I|}
{
} // note
; // tail
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

Example — RH5412, directives, parsed without a symbol `X`: a conditional group that opens and closes in the gap and holds no disabled text, and a directive that opens no group:

```csharp
class {|RH5412:P|}
{
}
#if X
#endif
;

class {|RH5412:S|}
{
}
#pragma warning disable CS0168
;
```

```csharp
class P;
#if X
#endif

class S;
#pragma warning disable CS0168
```

Example — RH5412, a blank line in front of a comment of the gap stays, and the one in front of the semicolon goes with it:

```csharp
class {|RH5412:B|}
{
}

// c

;

class E;
```

```csharp
class B;

// c

class E;
```

Example — RH5412, a comment of the gap keeps its column:

```csharp
namespace N
{
    class {|RH5412:B|}
    {
    }
    // c
    ;
}
```

```csharp
namespace N
{
    class B;
    // c
}
```

Example — RH5412, a declaration behind the semicolon on its line is separated (SHARED-FIX-007):

```csharp
class {|RH5412:C|}
{
}
/* note */
; class E;
```

```csharp
class C;
/* note */
class E;
```

Example — RH5412, the containing namespace's closing brace behind the semicolon on its line, with a comment of the gap on that line:

```csharp
namespace N
{
    class {|RH5412:A|}
    {
    } /* note */; }
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

Example — RH5412, code behind the semicolon that the removal puts at the start of a line starts in the converted declaration's column, behind a `//` comment, a delimited comment that ends its line, and a directive of the gap:

```csharp
namespace N
{
    class {|RH5412:B|}
    {
    }
    // note
    ; class E;

    class {|RH5412:C|}
    {
    }
    /* note */
    ; class F;

    class {|RH5412:D|}
    {
    }
#if X
#endif
    ; class G;
}
```

```csharp
namespace N
{
    class B;
    // note
    class E;

    class C;
    /* note */
    class F;

    class D;
#if X
#endif
    class G;
}
```

### SHARED-EMPTY-007 — No fix where a build can read the gap differently

The code fix MUST NOT be offered when the gap between the closing brace and the semicolon — the closing brace's trailing trivia and the semicolon's leading trivia — holds disabled text, or a conditional directive (`#if`, `#elif`, `#else`, `#endif`) whose conditional group does not open and close in the gap: its `#if` or its `#endif` stands outside the gap, in front of the declaration or behind the semicolon. The declaration stays reported. A conditional group whose `#if` and `#endif` both stand in the gap, and which holds no disabled text, does not withhold the fix, and neither does a directive that belongs to no conditional group, such as `#pragma`; SHARED-EMPTY-006 states the fix for both.

Why: Where the gap holds disabled text, or a directive of a group that reaches beyond it, another build compiles other code between the closing brace and the semicolon, or reads the semicolon as part of other code: a declaration in disabled text that the semicolon terminates, a semicolon of its own in another branch, or a branch that ends in front of the semicolon. Once the fix has removed the semicolon and the braces, that build no longer compiles, although the analyzed build does. The fix decides this from where the directives stand and whether disabled text is present, as it decides every conditional directive that withholds it (SHARED-FIX-009), not from what the other branches hold. The input is rare, and a reported diagnostic without a fix is a supported end state (SHARED-FIX-003).

Example — RH5412, parsed without a symbol `X`: the semicolon inside a group that the gap opens, disabled text in a group that opens and closes in the gap, and an `#endif` in the gap whose `#if` stands in front of the declaration:

```csharp
class {|RH5412:A|}
{
}
#if !X
;
#endif

class {|RH5412:B|}
{
}
#if X
#else
;
#endif

class {|RH5412:Q|}
{
}
#if X
class R;
#endif
;

#if X
class D
#else
class {|RH5412:H|}
{
}
#endif
;
```

is reported, and no code fix is offered.

### SHARED-EMPTY-008 — No fix for a documentation comment between the closing brace and the semicolon

The code fix MUST NOT be offered when the gap between the closing brace and the semicolon — the closing brace's trailing trivia and the semicolon's leading trivia — holds a documentation comment, `///` or `/** */`, as SHARED-COMMENT-001 decides which comment is one. This holds in every documentation mode, whether or not the comment documents a declaration, and whatever follows the semicolon. The declaration stays reported. Every other comment, such as one that starts with four or more slashes or with `/***`, and the comment `/**/`, is a `//` or `/* */` comment and does not withhold the fix (SHARED-EMPTY-006).

Why: The maintainer decided that the fix is not offered for such a comment. Between the brace and the semicolon, it documents no declaration; once the semicolon is gone it stands in front of the declaration that follows and documents it, or joins the documentation written for it, which SHARED-FIX-003 forbids a fix to change. The compiler reads no other comment as documentation, so none can come to document the next declaration. SHARED-COMMENT-001 gives one verdict for every documentation mode, so whether the fix is offered does not depend on the mode a project parses with. Formatting the document still converts the declaration (FMT-STRUCT-031).

Example — RH5412, a documentation comment behind the closing brace, on the semicolon's line, and on a line of its own:

```csharp
class {|RH5412:M|}
{
} /** d */;
class O;

class {|RH5412:K|}
{
} /// d
;

class {|RH5412:L|}
{
}
/// d
;
/// <summary>P</summary>
class P;
```

is reported, and no code fix is offered.

Example — RH5412, comments that are not documentation comments:

```csharp
class {|RH5412:K|}
{
}
//// note
;

class {|RH5412:L|}
{
}
/**/
;

class {|RH5412:N|}
{
}
/*** d ***/
;
```

```csharp
class K;
//// note

class L;
/**/

class N;
/*** d ***/
```

### SHARED-EMPTY-009 — No fix where the removal puts the containing declaration's closing brace at the start of a line

The code fix MUST NOT be offered when the token behind the semicolon on the semicolon's line is the closing brace of the type or namespace that contains the declaration, and the semicolon's text removal (SHARED-EMPTY-006, *The semicolon's text*) puts that closing brace at the start of a line — behind a comment or directive of the gap that ends its line. The token behind the semicolon on its line is that closing brace only where nothing but whitespace stands between the two. A comment between them stays in front of the brace and is the comment that the removal puts at the start of a line; where it is an ordinary comment, SHARED-EMPTY-006 states the fix, and where it is a documentation comment, `///` or `/** */`, SHARED-EMPTY-012 withholds it. This is decided from the text between the semicolon and the next token, the same in every documentation mode, whether the parse makes such a comment the semicolon's trailing trivia or the closing brace's leading trivia. The declaration stays reported. A closing brace that already starts a line of its own behind the semicolon's line does not withhold the fix, because the removal does not move it; neither does a member or a comment that the removal puts at the start of a line, nor a closing brace that the removal leaves on the converted declaration's line, which SHARED-FIX-007 (*The closing brace of the list*) separates. SHARED-EMPTY-006 states the fix for each.

Why: SHARED-EMPTY-006 starts what the removal puts at the start of a line in the converted declaration's column, the column in which formatting the document starts the next member or comment. A closing brace of the containing declaration belongs one level out, in the column of the declaration it closes. SHARED-FIX-007 (*The closing brace of the list*) states where the fix writes that brace only where the brace shares its line with the converted declaration's end; it decides the shared line, and the RH5412 to RH5416 and RH5418 fixes follow it as every fix it applies to does, so a brace that the removal leaves on that line gets a line of its own in its own column (SHARED-EMPTY-006). A brace that the removal puts at the start of a line shares no line with the converted declaration: no rule gives it its column there, and the column SHARED-EMPTY-006 gives what the removal puts at the start of a line is the converted declaration's, one level too deep. The input is rare — a closing brace written on the line of a semicolon that a comment or directive separates from the type's own braces — and a reported diagnostic without a fix is a supported end state (SHARED-FIX-003). Formatting the document still converts the declaration and puts the closing brace in its own column (FMT-STRUCT-031).

Example — RH5412, parsed without a symbol `X`: the containing declaration's closing brace on the semicolon's line, behind a `//` comment, a delimited comment that ends its line, and a directive of the gap:

```csharp
namespace N
{
    class {|RH5412:A|}
    {
    } // note
    ; }

class O
{
    class {|RH5412:B|}
    {
    } /* note */
    ; }

class T
{
    class {|RH5412:C|}
    {
    }
#if X
#endif
    ; }
```

is reported, and no code fix is offered.

Example — RH5412, the containing declaration's closing brace already on a line of its own:

```csharp
namespace N
{
    class {|RH5412:A|}
    {
    }
    // note
    ;
}
```

```csharp
namespace N
{
    class A;
    // note
}
```

Example — RH5412, in every documentation mode: an ordinary comment between the semicolon and the containing declaration's closing brace, on the semicolon's line:

```csharp
namespace N
{
    class {|RH5412:A|}
    {
    } // note
    ; /* x */ }
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

A documentation comment in that place is SHARED-EMPTY-012's.

### SHARED-EMPTY-010 — No fix for a region directive between the closing brace and the semicolon

The code fix MUST NOT be offered when the gap between the closing brace and the semicolon — the closing brace's trailing trivia and the semicolon's leading trivia — holds a `#region` or an `#endregion` directive, wherever the directive that pairs with it stands: in the gap, behind the semicolon, or in front of the declaration. The declaration stays reported. A region directive outside the gap, in front of the declaration or behind the semicolon, does not withhold the fix; SHARED-EMPTY-005 and SHARED-EMPTY-006 state the fix.

Why: A directive in the gap is leading trivia of the semicolon, a token of the declaration, so a region directive there stands inside a member, which the formatter refuses (FMT-UNSUP-023): formatting the document leaves the file unchanged and reports it. The fix would move the directive out of the declaration and convert a declaration that formatting the document does not convert. The fix decides this from the kind of the directives in the gap, not from the node it hands to the formatter, which no longer holds the gap. The input is rare — formatting refuses every file that holds it — and a reported diagnostic without a fix is a supported end state (SHARED-FIX-003).

Example — RH5412, a region that opens and closes in the gap, a `#region` in the gap whose `#endregion` stands behind the semicolon, and an `#endregion` in the gap whose `#region` stands in front of the declaration:

```csharp
class {|RH5412:A|}
{
}
#region R
#endregion
;

class {|RH5412:B|}
{
}
#region R
;
#endregion

#region R
class {|RH5412:C|}
{
}
#endregion
;
```

is reported, and no code fix is offered.

Example — RH5412, a region around the declaration and its semicolon:

```csharp
#region R
class {|RH5412:D|}
{
}
// note
;
#endregion
```

```csharp
#region R
class D;
// note
#endregion
```

### SHARED-EMPTY-011 — No fix where the declaration's chain starts on a line that does not begin with a member

The code fix MUST NOT be offered when the semicolon's text removal (SHARED-EMPTY-006, *The semicolon's text*) puts what stood behind the semicolon on its line — a member or a comment — at the start of a line, and the line where the converted declaration's chain starts does not begin with a member. Both the line where the chain starts and whether it begins with a member are as SHARED-FIX-007 (*The line begins with a member*) defines them, with the converted declaration as the changed member; this requirement does not restate them. The declaration stays reported. A declaration whose chain starts on a line that begins with a member keeps the fix, also where the declaration starts behind the closing brace of a sibling on the sibling's last line, and so does one whose removal puts nothing at the start of a line because nothing but whitespace stood behind the semicolon on its line; SHARED-EMPTY-006 states the fix for both.

Why: SHARED-EMPTY-006 starts what the removal puts at the start of a line in the converted declaration's column, as formatting the document starts it, and takes that column from the whitespace in front of the first token of the line where the declaration's chain starts, as SHARED-FIX-007 takes the column of the members it separates. A declaration that starts behind the end of a sibling, on the sibling's last line, stands where the sibling stands, and the line on which the sibling starts gives the column that formatting the document gives both, so the fix is offered there; the maintainer decided this, so that the empty-type fixes separate where every other member fix separates. When the line where the chain starts begins with other code, such as the header and opening brace of a namespace or a type written on the same line, that whitespace is the column of the other code, not the column of a member: in `namespace N { class A`, the line's whitespace gives column 0, the converted declaration stands in column 14, and formatting the document starts the next member in column 4. Finding that column would repeat the formatter's indentation in the fix, which SHARED-FIX-007 declines to do for the members it separates on such a line. The input is rare — a declaration written behind other code on its line, with a comment or directive between its closing brace and its semicolon — and a reported diagnostic without a fix is a supported end state (SHARED-FIX-003). Formatting the document still converts the declaration (FMT-STRUCT-031).

Example — RH5412, a declaration behind a namespace's opening brace on its line, with a member and a comment behind the semicolon:

```csharp
namespace N { class {|RH5412:A|}
{
} // note
; class E;
}

namespace O { class {|RH5412:B|}
{
} // note
; // tail
}
```

is reported, and no code fix is offered.

Example — RH5412, nothing behind the semicolon on its line, and a line that begins with the declaration's attribute list:

```csharp
using System;

namespace N { class {|RH5412:A|}
{
}
// note
;
}

namespace O
{
    [Serializable] class {|RH5412:B|}
    {
    }
    // note
    ; class E;
}
```

```csharp
using System;

namespace N { class A;
// note
}

namespace O
{
    [Serializable]
    class B;
    // note
    class E;
}
```

Example — RH5412, declarations behind the closing brace of a sibling on its last line, with a member behind the semicolon and without a semicolon; the chain starts on the line of the sibling, which begins with a member:

```csharp
namespace N
{
    class B
    {
        int _x;
    } class {|RH5412:A|}
    {
    }
    // note
    ; class E;

    class F
    {
        int _y;
    } class {|RH5412:G|}
    {
    }
}
```

```csharp
namespace N
{
    class B
    {
        int _x;
    }
    class A;
    // note
    class E;

    class F
    {
        int _y;
    }
    class G;
}
```

Example — RH5412, a declaration behind the continuation of a sibling's wrapped initializer, where the chain starts on a line that stands in another column than the declaration's own line:

```csharp
namespace N
{
    class B
    {
        static int Compute(int a, int b) => a;

        int _a = Compute(1,
                         2); class {|RH5412:A|}
        {
        }
        // note
        ; class E;
    }
}
```

```csharp
namespace N
{
    class B
    {
        static int Compute(int a, int b) => a;

        int _a = Compute(1,
                         2);
        class A;
        // note
        class E;
    }
}
```

The line on which `A` starts begins with the continuation of `_a`'s initializer, and the line of `_a` begins with a member, so the chain starts there: `A` and `class E;` start in the column of `int _a` (SHARED-EMPTY-006), not in the column of `2);`.

Example — RH5412, the other side: the declaration starts behind the closing brace of a sibling whose chain starts on a namespace's header:

```csharp
namespace N { class B
    {
        int _x;
    } class {|RH5412:A|}
    {
    } // note
    ; class E;
}
```

is reported, and no code fix is offered.

### SHARED-EMPTY-012 — No fix for a documentation comment behind the semicolon

When a comment, a directive, or disabled text lies between the closing brace and the semicolon (SHARED-EMPTY-006), the code fix MUST NOT be offered when a documentation comment stands between the semicolon and the next token on the semicolon's line — in the semicolon's trailing trivia or in the next token's leading trivia, whichever the documentation mode makes it. The semicolon's line ends at the first line break that stands between two trivia, outside a comment: a line break inside a delimited comment does not end it, so a documentation comment that follows a delimited comment spanning lines behind the semicolon, on the line where that comment ends, still stands on the semicolon's line and withholds the fix. A documentation comment behind a line break that ends the semicolon's line — on a line of its own, or in front of a member on its line — does not withhold the fix; SHARED-EMPTY-006 states the fix for it. Which comment is a documentation comment, `///` or `/** */`, is decided as SHARED-COMMENT-001 states. This holds in every documentation mode, wherever the semicolon's text removal puts the comment — at the start of a line or on the converted declaration's line —, and whatever the next token is: a member, the closing brace of the type or namespace that contains the declaration, or the end of the file. The declaration stays reported. An ordinary comment behind the semicolon — `//`, `////`, `/* */`, `/**/`, or one that starts with `/***` — does not withhold the fix; SHARED-EMPTY-006 states the fix for it. A documentation comment behind the semicolon of a declaration with nothing but whitespace and line breaks between its closing brace and its semicolon is SHARED-EMPTY-005's, not this requirement's.

Why: Where a documentation comment behind a semicolon stands in the syntax tree depends on the documentation mode the project parses with: without documentation parsing it is the semicolon's trailing trivia, with it the leading trivia of the next token, which at the end of the file is the end-of-file token. Keeping such a comment in its place behind the converted declaration (SHARED-EMPTY-006) therefore asks the fix to read one comment from different places in different modes, and a fix that reads it from one of them gives a result that depends on the mode. The fix decides by the verdict of SHARED-COMMENT-001 instead, which is the same in every mode and also withholds it for a documentation comment of the gap (SHARED-EMPTY-008), so whether it is offered depends neither on the mode, nor on where the removal puts the comment, nor on what follows. The input is rare — a documentation comment written behind the semicolon of an empty type whose gap holds a comment or directive — and a reported diagnostic without a fix is a supported end state (SHARED-FIX-003). Formatting the document still converts the declaration (FMT-STRUCT-031).

Example — RH5412, in every documentation mode: a documentation comment behind the semicolon in front of the containing declaration's closing brace on the semicolon's line, in front of the closing brace on the next line, in front of a member, and — behind a delimited comment of the gap that ends on the semicolon's line — on the converted declaration's line:

```csharp
namespace O
{
    class {|RH5412:B|}
    {
    } // note
    ; /** x */ }

namespace P
{
    class {|RH5412:C|}
    {
    } // note
    ; /// x
}

namespace R
{
    class {|RH5412:G|}
    {
    } // note
    ; /** x */ class E;
}

namespace S
{
    class {|RH5412:K|}
    {
    } /* note */; /// x

    class {|RH5412:L|}
    {
    } /* note */; /** x */ class E;
}
```

is reported, and no code fix is offered.

Example — RH5412, in every documentation mode: a documentation comment behind a delimited comment that spans lines behind the semicolon, on the line where that comment ends; the line break inside the comment does not end the semicolon's line:

```csharp
namespace U
{
    class {|RH5412:B|}
    {
    } // note
    ; /* a
    b */ /// x
    class E;
}
```

is reported, and no code fix is offered.

Example — RH5412, in every documentation mode: a documentation comment on the line after the semicolon's line, which a line break outside a comment ends, does not withhold the fix:

```csharp
namespace V
{
    class {|RH5412:C|}
    {
    }
    // note
    ;
    /// <summary>x</summary>
    class E;
}
```

```csharp
namespace V
{
    class C;
    // note
    /// <summary>x</summary>
    class E;
}
```

Example — RH5412, in every documentation mode: a documentation comment behind the semicolon at the end of the file, written as `///` and as `/** */`; each of the two files is reported, and no code fix is offered:

```csharp
    class {|RH5412:D|}
    {
    } // note
    ; /// x
```

```csharp
    class {|RH5412:F|}
    {
    } // note
    ; /** x */
```

Example — RH5412, in every documentation mode: an ordinary comment behind the semicolon, with the containing declaration's closing brace on the next line; an ordinary comment in front of the containing declaration's closing brace on the semicolon's line is SHARED-EMPTY-009's example:

```csharp
namespace T
{
    class {|RH5412:H|}
    {
    } // note
    ; // tail
}
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

Example — RH5412, in every documentation mode: an ordinary comment behind the semicolon at the end of the file:

```csharp
    class {|RH5412:D|}
    {
    } // note
    ; // x
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

Example — RH5412, in every documentation mode: a comment behind the semicolon that starts with `/***`:

```csharp
class {|RH5412:L|}
{
} // note
; /*** e ***/
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).
