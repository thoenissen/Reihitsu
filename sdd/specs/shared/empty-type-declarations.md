# Shared — Empty type declarations

| | |
|---|---|
| ID prefix | SHARED-EMPTY |
| Status | Active |
| Code owners | `EmptyTypeDeclarationShouldUseSemicolonAnalyzerBase`, `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`, `EmptyTypeDeclarationSemicolonAnalysisUtilities` |
| Uses | FMT-BLANK-011, FMT-STRUCT-017, FMT-STRUCT-018, FMT-STRUCT-031, SHARED-DIAG-008, SHARED-FIX-003, SHARED-FIX-006, SHARED-FIX-007, SHARED-FIX-009 |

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

class {|RH5412:B|} { } // note
```

```csharp
class A;

class B; // note
```

### SHARED-EMPTY-004 — The fix is withheld where the formatter keeps the braces

The code fix MUST NOT be offered for a declaration whose braces FMT-STRUCT-018 keeps. A declaration that SHARED-EMPTY-001 reports, such as one with a comment in those places, stays reported.

Why: The braces are the only place a comment there can stay. Removing them would delete the comment the author wrote; moving it would change what it describes, which the fix cannot decide for the author.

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

### SHARED-EMPTY-005 — A semicolon behind the braces becomes the one semicolon

When a semicolon follows the closing brace of a declaration that SHARED-EMPTY-001 reports, the code fix MUST remove the braces and that semicolon and write one semicolon directly after the declaration's header, as FMT-STRUCT-017 does; whitespace and line breaks between the closing brace and the semicolon go with them. A comment that followed that semicolon on its line MUST follow the new semicolon. When a comment, a directive, or disabled text lies between the closing brace and the semicolon, SHARED-EMPTY-006 states what becomes of it, and SHARED-EMPTY-007 when the fix is withheld for it.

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
}; // note
```

```csharp
class A;

class B;

class C;

class D; // note
```

### SHARED-EMPTY-006 — What lies between the closing brace and the semicolon stays behind the declaration

When a comment, a directive, or disabled text lies between the closing brace and the semicolon that SHARED-EMPTY-005 removes — in the closing brace's trailing trivia or in the semicolon's leading trivia —, the code fix MUST convert the declaration as SHARED-EMPTY-005 states, unless SHARED-EMPTY-004 or SHARED-EMPTY-007 withholds it, and MUST keep that trivia behind the new semicolon, as written:

- **On the brace's line.** What followed the closing brace on its line — a comment, and the whitespace in front of it — MUST follow the new semicolon on its line, as SHARED-EMPTY-003 states for a comment behind the closing brace without a semicolon.
- **The semicolon's text.** The semicolon's text MUST be removed as FMT-STRUCT-031 removes it: the whitespace and line breaks directly in front of the semicolon go with it, back to the comment, directive, or disabled text nearest in front of it; exactly one line break stays behind a comment or directive that ends before the semicolon's line; and what stood behind the semicolon on its line follows behind that line break, or, behind a delimited comment that ends on the semicolon's line, on that line.
- **Every other line of the gap.** Every comment, directive, and disabled text of the gap MUST keep its order, its line, and its column, and the blank lines in front of each of them MUST stay. The fix MUST NOT write a blank line in front of a comment of the gap, also where formatting the document writes one (FMT-BLANK-011), and MUST NOT move a comment of the gap onto another line, also a documentation comment that formatting the document moves onto a line of its own in front of the next declaration.

A documentation comment of the gap then stands in front of the declaration that follows, and the compiler attaches it to that declaration, as it does once formatting the document has removed the semicolon (FMT-STRUCT-031); SHARED-FIX-003 states this exception. The code behind the semicolon is the next member, not part of the gap: on a line that it shares with the converted declaration after the fix, SHARED-FIX-007 separates it. This requirement does not specify where that code starts when the gap ends with a comment or a directive that ends before the semicolon's line.

Why: The maintainer decided that the fix is offered for such a gap and that it changes only the declaration. Once the semicolon is gone, what stood between the brace and the semicolon stands behind the semicolon declaration, where formatting the document leaves it as well (FMT-STRUCT-031); the fix leaves it as the author wrote it, as it leaves the blank lines around the declaration (SHARED-FIX-006), instead of also writing the layout that formatting the document gives the code behind the declaration. The semicolon's text goes as FMT-STRUCT-031 removes it, so a `//` comment or a directive keeps the line break that ends it, and no code is joined onto its line.

Example — RH5412, a comment between the closing brace and the semicolon:

```csharp
class {|RH5412:A|}
{
} // note
;

class {|RH5412:B|}
{
}
// c
;

class {|RH5412:C|}
{
} /* note */;

class E;
```

```csharp
class A; // note

class B;
// c

class C; /* note */

class E;
```

Example — RH5412, a comment behind the semicolon follows on the next line behind a `//` comment of the gap:

```csharp
class {|RH5412:I|}
{
} // note
; // tail
```

```csharp
class I; // note
// tail
```

Example — RH5412, directives and disabled text, parsed without a symbol `X`:

```csharp
class {|RH5412:P|}
{
}
#if X
#endif
;

class {|RH5412:Q|}
{
}
#if X
class R;
#endif
;
```

```csharp
class P;
#if X
#endif

class Q;
#if X
class R;
#endif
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
} /* note */; class E;
```

```csharp
class C; /* note */
class E;
```

Example — RH5412, a documentation comment of the gap stays on its line and then documents `O`:

```csharp
class {|RH5412:M|}
{
} /** d */;
class O;
```

```csharp
class M; /** d */
class O;
```

### SHARED-EMPTY-007 — No fix for a semicolon inside a conditional group

The code fix MUST NOT be offered when the semicolon behind the closing brace stands inside a conditional group: its leading trivia holds an `#if`, `#elif`, or `#else` directive whose group no `#endif` in front of the semicolon closes. The declaration stays reported. A conditional group that the gap opens and closes in front of the semicolon does not withhold the fix (SHARED-EMPTY-006).

Why: Another branch of the group can hold code that a build compiling that branch reads behind the closing brace, such as a semicolon of its own, which no longer compiles once the fix has written the semicolon declaration. The fix decides this from where the directives stand, as it decides every conditional directive that withholds it (SHARED-FIX-009), not from what the other branches hold. The input is rare, and a reported diagnostic without a fix is a supported end state (SHARED-FIX-003).

Example — RH5412, parsed without a symbol `X`:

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
```

is reported, and no code fix is offered.
