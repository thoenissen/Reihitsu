# A tab in the code withholds every code fix but the one that removes it

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-015 (new), SHARED-FIX-016 (new), SHARED-FIX-007, SHARED-FIX-013, SHARED-STMT-007, SHARED-BRACE-003, SHARED-ATTR-009, SHARED-ATTR-017, SHARED-ATTR-021, SHARED-ATTR-026, RH3004-006, RH3005-009, RH5110-003, RH5111-007 (retired), RH5402-003, RH7004-004, RH7004-007, RH8303-006, SHARED-TRAIL-003, FMT-PIPE-035, FMT-PIPE-037, FMT-STRUCT-018, FMT-STRUCT-031, FMT-INDENT-040; wording or examples only: FMT-PIPE-017, RH5111-006, RH6025-004, FMT-USING-011, RH5404-004, RH5202-008, SHARED-ATTR-008, SHARED-OPSPACE-004, RH3201-005, RH3201-007, RH3201-008, RH5011-006, RH5103-004, RH5104-004, RH5202-009, RH5602-004, and the fix examples of RH6003, RH6004, RH6006 to RH6008, RH6011 to RH6015, RH6017 to RH6022 |

## What

- **A tab RH5601 reports withholds every fix.** While a file holds a tab that RH5601 (Tab characters must not be used) reports, no code fix is offered in it, except the fix of RH5601. The tab may stand anywhere in the file. The list of exceptions is complete: a rename and a fix that only deletes whitespace are withheld as well. The diagnostics stay reported (SHARED-FIX-015).
- **RH5601 turned off changes nothing.** A tab counts wherever RH5601 would report it if it were on.
- **Only the file of the diagnostic counts.** A tab in another file that a fix changes withholds nothing.
- **Any other tab withholds nothing.** A tab that RH5601 does not report — in a string, in disabled text, or in a comment that is not on the line of a preprocessor directive — no longer withholds a fix, also where a line behind it moves. It counts as one column, as every character does. The one exception is the RH5202 fix for a raw string literal that holds a tab-indented one in an interpolation hole (RH5202-008), which is not changed.
- **A copied line start brings no tab into the code.** A fix that starts a new line with a copy of the whitespace of a line that begins inside a comment or a string writes one space for each tab in it, so it writes no tab into the code (SHARED-FIX-016). A tab copied in front of a later line of a `///` comment, where RH5601 does not report it, stays a tab.
- **The tab conditions of the single fixes go.** No requirement of a fix states any longer how it counts, copies, or refuses a tab in the code. The RH5111 fix (Assignments must have proper line breaks), which was withheld for a tab inside a line in front of an assignment behind a `?.` and offered for every other tab in the code, is withheld for each of them (RH5111-007, retired).
- **A code fix keeps a type's semicolon behind a comment or a directive.** Where a code fix lays out a whole type declaration and a comment, a directive, or disabled text stands between the type's closing brace and the semicolon behind it, the semicolon and that text stay (FMT-STRUCT-031). Only the RH5110 fix reaches such a declaration.

The formatter's output for a whole document, the diagnostics, and the CLI do not change.

## Why

The width of a tab depends on the reader's editor. Each fix that writes a line break or an indentation decided on its own how to treat a tab next to it: some counted it as one column, one as four, some copied it, and some withheld the fix, each under conditions of its own. The question came back with every fix. RH5601 already reports each such tab, and its fix replaces it, so one rule for every fix — replace the tabs first — makes the handling in the single fixes unnecessary.

## Visible output changes

`→` marks one tab. In every example, each *before* is the output of `main` and each *after* was checked on the change applied to a copy of the repository outside the branch, unless it says otherwise.

### 1. Every rule with a code fix but RH5601 · a tab in the code

RH5103 (Code must not contain multiple statements on one line); the tabs stand on a line the fix does not touch:

```csharp
class C
{
    void M(int a, int b)
    {
        a++; a += 2;
→→b++;
    }
}
```

Before, the fix is offered:

```csharp
class C
{
    void M(int a, int b)
    {
        a++;
        a += 2;
→→b++;
    }
}
```

After: no code fix is offered, and the diagnostic stays. The RH5601 fix is offered; after it, the RH5103 fix is offered again.

The same holds for the other fixes and the other places of a tab:

| Input | Before | After |
|---|---|---|
| RH5103, `→→a++; b++;` | offered | none |
| RH5103, `→int _x;`, `int→_x;`, a tab at the end of a line, on a blank line, or in `#define→FEATURE`, in another place of the file | offered | none |
| RH4115 (Local variable names should be in camelCase), `→→int Local = a;` | offered: `→→int local = a;` | none |
| RH6003 (Semicolons must be spaced correctly), `a++→;` | offered: `a++;` | none |
| RH5602 (Code must not contain trailing whitespace), `a++;→` | offered: `a++;` | none |
| RH5103, tabs only in `"a→b"`, in `// a→b`, in disabled text, or in front of a later line of a `///` comment | offered | offered, the same result |
| RH5103, a tab in `#endregion // A→B`, `#region A→B`, or `#pragma warning disable CS0168 // a→b` | offered | none, because RH5601 reports a tab on the line of a directive |

The rows are examples; the change covers every rule with a code fix.

RH5111 (Assignments must have proper line breaks) has the largest difference in code indented with tabs, because its fix stated which tabs withhold it. An assignment behind a `?.`:

```csharp
class A
{
    public A B;
    public int C;
}

class D
{
→void M(A a)
→{
→→a?.B
→→  .C =
→→→5;
→}
}
```

Before, the fix is offered, and the assignment becomes:

```csharp
→→a?.B
   .C = 5;
```

After: no code fix is offered, and the diagnostic stays.

The other places of a tab for this rule, and two other rules:

| Input | Before | After |
|---|---|---|
| RH5111, a tab in the assignment itself: `a?.C`, below it `=→5;` | offered: `a?.C = 5;` | none |
| RH5111, a tab inside a line in front of the assignment: `(a +→a)?.B`, below it `.C =`, below it `5;` | none | none |
| RH5111, a tab in a comment in front of the assignment: `a /* x→y */ ?.B`, below it `.C =`, below it `5;` | offered | offered, the same result |
| RH5308 (Conditional expressions should be formatted correctly), a `?` alone on its line, below it a branch on one line that is indented with tabs, `→→→→→1` | offered: `? 1` | none |
| RH5308, the same with a branch that spans lines | none | none |
| RH6025 (Comments must not touch code), `return a→/* c */+ b;` | offered: `return a→/* c */ + b;` | none |
| RH6025, `return a/* c→d */ + b;` | offered: `return a /* c→d */ + b;` | offered, the same result |

### 2. Every rule with a code fix but RH5601 · RH5601 turned off

RH5103:

```csharp
#pragma warning disable RH5601
class C
{
→int _x;
#pragma warning restore RH5601

    void M(int a, int b)
    {
        a++; b++;
    }
}
```

Before: the fix is offered. After: no code fix is offered.

### 3. RH4109 and every other fix that changes several files · a tab in another file

RH4109 (Public field names should be in PascalCase) with the diagnostic in the first file and a use in the second:

```csharp
class A
{
    public int count;
}
```

```csharp
class B
{
→int M(A a)
→{
→→return a.count;
→}
}
```

Before and after: the fix is offered, renames the field to `Count` in both files, and keeps the tabs of the second. With a tab in the code of the first file, the fix was offered and is no longer. The *before* was measured with a project of two files; the *after* is stated, not measured.

### 4. Every fix that withheld itself for it · a tab in front of a later line of a string

RH5102 (Arguments should either all be on one line or each on its own line):

```csharp
class C
{
    void N(int a, string s, int b)
    {
    }

    void M()
    {
        N(1, @"x
→y",
                     3);
    }
}
```

Before: no code fix is offered. After, the call becomes:

```csharp
        N(1,
          @"x
→y",
          3);
```

The same call with a raw string literal:

```csharp
        N(1, """
→→x
→→""",
                     3);
```

Before: no code fix is offered. After, the literal's indentation is written as spaces and its value stays `x`:

```csharp
        N(1,
          """
          x
          """,
          3);
```

RH7004 (Using declarations should not be used) and RH3004 (Use lambda syntax) move the lines of a raw string literal by the shift of the statements and keep its tabs behind it. RH7004:

```csharp
        using var s = new MemoryStream();
        var t = """
→→a
→→""";
```

Before: no code fix is offered. After:

```csharp
        using (var s = new MemoryStream())
        {
            var t = """
    →→a
    →→""";
        }
```

### 5. The fixes that lay out a construct around its parts · a raw string literal the fix does not move

The RH5110 fix (Generic type constraints should be on their own line with proper indentation), like the other fixes that lay out a construct around code they keep, such as RH5404, writes the indentation of every tab-indented raw string literal in the construct as spaces, one for each tab, however far from the diagnostic it stands. RH5110 keeps the body of the type. A raw string literal in it does not move, and its indentation is still written as spaces, because the formatter that lays out the declaration writes it so:

```csharp
class E<T> where T : class
{
    string _s = """
→→a
→→""";
}
```

Before: no code fix is offered. After; the value stays `a`:

```csharp
class E<T>
    where T : class
{
    string _s = """
  a
  """;
}
```

### 6. Every fix that withheld itself for it · a tab in a comment or in disabled text

RH5404 (Element must not be on a single line); a tab in front of a later line of a `///` comment:

```csharp
class K { int _a;
 /// <summary>
→/// x
 /// </summary>
 int _b; }
```

Before: no code fix is offered. After:

```csharp
class K
{
    int _a;
    /// <summary>
    /// x
    /// </summary>
    int _b;
}
```

RH5110; a tab inside a comment in front of the body's brace, and one in front of a later line of a comment in the body:

```csharp
class C
{
    void D<T>() where T : class
    /*→*/ {
        M();
        /* a
→b */
    }

    void M() { }
}
```

Before: no code fix is offered. After, both comments stay as written:

```csharp
class C
{
    void D<T>()
        where T : class
    /*→*/ {
        M();
        /* a
→b */
    }

    void M() { }
}
```

The other cases:

| Input | Before | After |
|---|---|---|
| RH5404, a later line of a `/* */` comment or a line of disabled text inside a member, with a tab in front of it | none | offered; the line stays as written |
| RH7004 and RH3004, a later line of a `///` comment inside the moved statements, with a tab in front of its marker | none | offered; the line moves with the statements and keeps its tab |

### 7. RH5513 and the other separate-line attribute rules · a tab in front of the enclosing brace, in a comment

RH5513 (Method attributes must be on their own line); the list stands in a block whose `{` belongs in column 4, and the brace's line begins inside a comment:

```csharp
class C
{
    void M()
    /* a
   →*/ {
        [A] void L()
        {
        }
    }
}
```

The fix is offered where the brace's line is indented by the column of its depth. The tab counted as four columns and now counts as one:

| Whitespace in front of `*/ {` | Before | After |
|---|---|---|
| one tab | offered | none |
| three spaces and a tab, as in the example | none | offered: `[A]` and `void L()` each on a line of its own, in column 8 |
| four spaces | offered | offered |
| one space | none | none |

### 8. Every fix that starts a line with a copy of another line's indentation · that line begins inside a comment or a string, behind a tab

RH5103, with two diagnostics; the block opens on a line that begins inside a verbatim string:

```csharp
    string _s = @"a
→b" + F(() => {
        int i = 0; i++; i--;
    });
```

Before:

```csharp
    string _s = @"a
→b" + F(() => {
        int i = 0;
→    i++;
→    i--;
    });
```

After, the copied tab is written as one space:

```csharp
    string _s = @"a
→b" + F(() => {
        int i = 0;
     i++;
     i--;
    });
```

RH7004, with a declaration behind the end of a comment:

```csharp
        /* a
→*/ using var s = new MemoryStream();
        s.Flush();
```

Before: no code fix is offered. After:

```csharp
        /* a
→*/ using (var s = new MemoryStream())
 {
            s.Flush();
 }
```

The other cases, each with a line that begins with `→*/` behind a line `/* a`:

| Input | Before | After |
|---|---|---|
| RH5402 (Braces for multi-line statements must not share line), `→*/ if (a > 0) {` | `→{` | one space, `{` |
| RH5506 (Class attribute lists must use one attribute per list) and the other rules of that kind, `→*/ [A, B]` | `→[B]` | one space, `[B]` |
| RH5002 (If statements should be preceded by a blank line), the other statement blank-line rules, and RH5011 (break-Statement should be followed by a blank line), a list that opens on `→*/ {` | `→    if` | five spaces, `if` |
| RH5410 (Final array initializer items must not have trailing commas), and RH5409 and RH5411 for the other lists, a list that opens on `→*/ int[] _x = {` | `→};` | one space, `};` |
| RH8303 (Element documentation header must be preceded by blank line), a comment behind `int _x;` whose member starts on `→*/ int _y;` | `→/// <summary>` | one space, `/// <summary>` |

The rows are examples; the change covers every fix that copies the start of such a line into code. With a space in place of the tab, each fix gave the output of the last column before, and still does.

A new `///` line that a fix writes below another line of the same comment is not code, and RH5601 reports no tab in front of it. There the copied tab stays a tab, and nothing changes. RH8304 (XML documentation elements must be on separate lines):

```csharp
class C
{
    /// <summary>
→/// Stops</summary><remarks>Remarks</remarks>
    void N()
    {
    }
}
```

Before and after:

```csharp
class C
{
    /// <summary>
→/// Stops</summary>
→/// <remarks>Remarks</remarks>
    void N()
    {
    }
}
```

The same holds for RH8305 (Summary element must span at least three lines) and RH8307 (Content after opening XML tag must be on same line as closing tag), whose fixes write such lines as well.

### 9. RH5404 and the other fixes that lay out a construct around its parts · a raw string literal in a construct whose line starts in column 0

This brings the code back to FMT-PIPE-035, whose decision does not change. It is listed because the fixes that section 4 newly offers reach it.

```csharp
namespace N;

class E { string _s = """
  a
    b
  """; int _y; }
```

Before, the literal lost columns of its content, and its value changed from `a⏎  b` to `a⏎b`:

```csharp
namespace N;

class E
{
    string _s = """
a
b
""";
    int _y;
}
```

After, the value stays:

```csharp
namespace N;

class E
{
    string _s = """
                a
                  b
                """;
    int _y;
}
```

With tabs in place of the two spaces, no code fix was offered before; after, the result is the same.

### 10. RH5110 · a comment or a directive between a type's closing brace and its semicolon

The RH5110 fix keeps the body of a type, unless one of its later lines would start left of the declaration's line; it then lays out the whole declaration. The fixes that section 4 newly offers reach this place with a tab-indented raw string literal:

```csharp
class C
{
    class K<T> where T : class
    {
        const string S = """
→→a
→→""";
    } /* c */;
}
```

Before: no code fix is offered. After, the comment and the semicolon stay:

```csharp
class C
{
    class K<T>
        where T : class
    {
        const string S = """
                         a
                         """;
    } /* c */;
}
```

With a wrapped line of code in place of the literal, the fix was offered and deleted the text together with the semicolon; parsed without a symbol `X`:

```csharp
class C
{
    class K<T> where T : class
    {
        int _x = 1 +
  2;
    }
    // c
    ;

    class L<T> where T : class
    {
        int _x = 1 +
  2;
    }
#if !X
    ;
#endif
}
```

Before, the comment is gone, and so is the `#if`, so the result does not compile:

```text
class C
{
    class K<T>
        where T : class
    {
        int _x = 1
                 + 2;
    }

    class L<T>
        where T : class
    {
        int _x = 1
                 + 2;
    }
#endif
}
```

After:

```csharp
class C
{
    class K<T>
        where T : class
    {
        int _x = 1
                 + 2;
    }

    // c
    ;

    class L<T>
        where T : class
    {
        int _x = 1
                 + 2;
    }
#if !X
    ;
#endif
}
```

The other cases, each with a body that does not keep its lines:

| Behind the closing brace | Before | After |
|---|---|---|
| `// c`, with `;` on the next line | `// c` and `;` deleted | both stay, `;` in the column of the brace |
| `#pragma warning disable CS0169`, with `;` on the next line | the directive and `;` deleted | both stay |
| disabled text in front of `;` | both stay | both stay |
| `/* c */;` behind an empty body | the comment deleted, `class K<T>` ends in `;` | the braces, the comment, and `;` stay |
| only whitespace in front of `;` | `;` removed | `;` removed |
| `/* c */;` behind a type nested in the body | `;` removed, the comment stays | the same |

A body that keeps its lines keeps its semicolon and the text in front of it, as before. The results of the other fixes that format a type declaration do not change:

| Rule | Text in front of the semicolon |
|---|---|
| RH5404 (Element must not be on a single line) | no code fix is offered |
| RH5412 to RH5416 and RH5418 (empty types should use a semicolon declaration) | the fix removes the semicolon, writes the semicolon declaration, and keeps the text behind it, or is withheld, as SHARED-EMPTY-006 to SHARED-EMPTY-012 state |

### 11. The general notes of the rule documentation

`documentation/rules/general-notes.md` gets a section in front of "Turning a rule off":

```text
## Files with tab characters

While a file contains a tab character in its code, no code fix is offered in it, except the one of RH5601, which replaces the tabs with spaces. Apply that fix to the whole file first; the other code fixes are then offered. This also applies when RH5601 is turned off: turn it on, or replace the tabs another way. A tab inside a string or a comment does not matter, except on the line of a preprocessor directive such as `#region` or `#pragma`.
```

## Decisions

### No fix but RH5601's is offered while the file holds a tab RH5601 reports

The maintainer decided this, with the list of exceptions as complete (section 1). It is one rule without a list of the fixes it covers, and the only one of the options that lets every fix ignore tabs. In a project indented with tabs, no other fix is offered until the tabs are replaced, renames included.

### A tab counts also where RH5601 is turned off

The maintainer decided this (section 2). A fix that has to work where RH5601 is off would still need to handle tabs. A project that uses tabs on purpose loses the other fixes.

### A tab in front of a later line of a verbatim or a raw string withholds nothing

The maintainer decided this (section 4), for every fix that withheld itself for such a tab. The tab is the author's text or is stripped by the compiler, and the fix keeps the string's value.

### Only the file of the diagnostic counts

The maintainer decided this (section 3). A rename only replaces a name in the other file, and the user would not see which file withholds the fix.

### A tab in a comment or in disabled text withholds nothing

The maintainer decided this for a tab in front of a later line of a `///` comment (section 6), for every fix that withheld itself for it. A later line of a `/* */` comment, disabled text, and a comment in front of a brace follow from the decision about strings: the tab is the author's text, and the fix leaves it as written.

### RH5202 keeps its condition for a nested raw string literal

The maintainer decided that the outer fix of RH5202 (Raw string literals should be formatted correctly) stays withheld while a raw string literal in one of its holes is indented with tabs (RH5202-008), as an exception to the decision about strings. The way out is the inner literal's own fix, the shape is rare, and offering the outer fix would need extra code to find the inner literal's indentation.

### The indentation of a raw string literal is written as spaces wherever it stands in the construct

The maintainer decided this (section 5). One treatment for literals that move and literals that do not needs no special case in the formatter, and the value stays.

### A fix writes a copied tab as one space

The maintainer decided this (section 8), for every fix that copies the tab to a place where RH5601 would report it. The fix then writes no tab that RH5601 reports, so it never withholds the next fix, and the tab counts as one column as everywhere else in this change.

### A tab copied in front of a later line of a `///` comment stays a tab

The maintainer decided this (section 8) for RH8304, RH8305, and RH8307; the list of rules is complete. RH5601 does not report a tab there, so the copy withholds no other fix, and the new line lines up with the line above it.

### The attribute rules count a tab in front of the enclosing brace as one column

The maintainer decided this (section 7).

### A raw string literal in a construct whose line starts in column 0 keeps its value

FMT-PIPE-035 (*The later lines of a part*) already decides this output (section 9), and this change does not alter that decision: every line of the literal moves by the same number of columns, so the content keeps its columns behind the closing quotes and the value stays. The code removed columns of the content instead. It is repaired in this change, because the fixes that section 4 newly offers reach the same place with tabs, and the fix would damage the string.

### A code fix leaves a type's semicolon where text stands in front of it

Decided by the lead as a rare shape (section 10; `sdd/policy.md`, *Special cases do not grow the source*). A code fix formats only its declaration. Removing the semicolon there puts the comment, the directive, or the disabled text in front of it outside the formatted code, so the fix deleted it, or left an `#endif` without its `#if`. Keeping it without the semicolon would need the fix to predict the layout formatting the document gives outside the declaration: the column and the blank line of an own-line comment, and of what stood behind the semicolon. The semicolon declares nothing and stays as written, and formatting the document removes it as before. A kept semicolon is laid out as one that another build configuration reads differently already is (FMT-INDENT-040).

The maintainer's earlier decision, that the semicolon goes whatever comment or directive stands in front of it, is about formatting a document and is not changed. Neither is the decision that RH5404 offers no fix for such a declaration.

### The general notes name the directive lines and the way out where RH5601 is off

The maintainer decided the text in section 11.

### This change replaces earlier decisions about tabs

The moved statement that repeats a tab as written (SHARED-STMT-007), the refusal for a tab in front of a line of a kept part (SHARED-FIX-013) and in front of kept code (RH5110-003), the attribute fixes that kept or counted a tab, and the RH5111 fix that was withheld for a tab inside a line in front of an assignment behind a `?.` and kept for tabs that only indent lines (RH5111-007, decided in [Comments must not touch code](comment-touches-code.md)) were decided in earlier changes. In the code, those tabs now withhold the fix as a whole; in strings and comments, they withhold nothing.

## Alternatives considered

- **Withholding only the fixes that write a line break or an indentation** — rejected by the maintainer: it needs a boundary between fixes.
- **Withholding a fix only for a tab on a line it changes** — rejected by the maintainer: each fix would have to find the lines it changes, and every fix would keep its tab handling next to other lines.
- **Counting only the tabs RH5601 reports with the project's configuration** — rejected by the maintainer: the fixes would have to keep handling tabs where the rule is off.
- **Withholding a fix for a tab in any file it changes** — rejected by the maintainer.
- **Withholding a fix for a tab in front of a later line of a `///` comment** — rejected by the maintainer: it would keep the tab checks in the single fixes.
- **Copying a tab at the start of a line as written** — rejected by the maintainer: the first fix would write a tab that RH5601 reports, and the next one would not be offered.
- **Withholding a fix that copies such a line start** — rejected by the maintainer: it keeps a tab check in every such fix.
- **Writing a tab copied in front of a later line of a `///` comment as one space too** — rejected by the maintainer: the new line would no longer line up with the line above it, and no rule reports the tab.
- **Writing four spaces for a copied tab** — rejected: it counts this tab differently from every other tab RH5601 does not report.
- **Leaving a raw string literal that does not move as written, or withholding the fix for it** — rejected by the maintainer: the first needs a special case in the formatter, and the second a tab check in the fixes.
- **Removing the semicolon in the RH5110 fix and keeping the text in front of it** — rejected: the fix would have to predict the layout of the text outside the declaration it formats, for a rare shape.
- **Withholding the RH5110 fix where text stands in front of a type's semicolon** — rejected: it would take the fix from every declaration whose body keeps its lines, where the text and the semicolon already stay as written.
