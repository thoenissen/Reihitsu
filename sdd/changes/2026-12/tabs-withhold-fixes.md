# A tab in the code withholds every code fix but the one that removes it

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-015 (new), SHARED-FIX-007, SHARED-FIX-013, SHARED-STMT-007, SHARED-BRACE-003, SHARED-ATTR-009, SHARED-ATTR-017, SHARED-ATTR-021, SHARED-ATTR-026, RH3004-006, RH3005-009, RH5110-003, RH7004-007, FMT-PIPE-035, FMT-PIPE-037; wording or examples only: SHARED-ATTR-008, SHARED-OPSPACE-004, RH3201-005, RH3201-007, RH3201-008, RH5011-006, RH5103-004, RH5104-004, RH5202-009, RH5602-004, and the fix examples of RH6003, RH6004, RH6006 to RH6008, RH6011 to RH6015, RH6017 to RH6022 |

## What

- **A tab RH5601 reports withholds every fix.** While a file holds a tab that RH5601 (Tab characters must not be used) reports, no code fix is offered in it, except the fix of RH5601. The tab may stand anywhere in the file. The list of exceptions is complete: a rename and a fix that only deletes whitespace are withheld as well. The diagnostics stay reported (SHARED-FIX-015).
- **RH5601 turned off changes nothing.** A tab counts wherever RH5601 would report it if it were on.
- **Only the file of the diagnostic counts.** A tab in another file that a fix changes withholds nothing.
- **Any other tab withholds nothing.** A tab in a string, a comment, or disabled text no longer withholds a fix, also where a line behind it moves. It counts as one column, as every character does. The one exception is the RH5202 fix for a raw string literal that holds a tab-indented one in an interpolation hole (RH5202-008), which is not changed.
- **The tab conditions of the single fixes go.** No requirement of a fix states any longer how it counts, copies, or refuses a tab in the code.

The formatter's output, the diagnostics, and the CLI do not change.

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

The rows are examples; the change covers every rule with a code fix.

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

The RH5110 fix (Generic type constraints should be on their own line with proper indentation) keeps the body of the type. A raw string literal in it does not move, and its indentation is still written as spaces, because the formatter that lays out the declaration writes it so:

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
| RH5513 (Method attributes must be on their own line) and the other separate-line attribute rules, a tab in a comment in front of the enclosing `{` on its line (`→*/ {`) | the tab counts as four columns when the fix checks the brace's depth | it counts as one, so the fix is offered or withheld where the number of characters matches the depth or does not |

### 7. The RH7004 fix · a using declaration behind the end of a comment whose last line starts with a tab

```csharp
        /* a
→*/ using var s = new MemoryStream();
        s.Flush();
```

Before: no code fix is offered. After, the braces repeat the whitespace at the start of the declaration's line:

```csharp
        /* a
→*/ using (var s = new MemoryStream())
→{
            s.Flush();
→}
```

The tabs in front of the braces are then code, which RH5601 reports.

### 8. The general notes of the rule documentation

`documentation/rules/general-notes.md` gets a section in front of "Turning a rule off":

```text
## Files with tab characters

While a file contains a tab character in its code, no code fix is offered in it, except the one of RH5601, which replaces the tabs with spaces. Apply that fix to the whole file first; the other code fixes are then offered. This also applies when RH5601 is turned off. A tab inside a string or a comment does not matter.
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

### This change replaces earlier decisions about tabs

The moved statement that repeats a tab (SHARED-STMT-007), the refusal for a tab in front of a line of a kept part (SHARED-FIX-013) and in front of kept code (RH5110-003), and the attribute fixes that kept or counted a tab were decided in earlier changes. In the code, those tabs now withhold the fix as a whole; in strings and comments, they withhold nothing.

## Alternatives considered

- **Withholding only the fixes that write a line break or an indentation** — rejected by the maintainer: it needs a boundary between fixes.
- **Withholding a fix only for a tab on a line it changes** — rejected by the maintainer: each fix would have to find the lines it changes, and every fix would keep its tab handling next to other lines.
- **Counting only the tabs RH5601 reports with the project's configuration** — rejected by the maintainer: the fixes would have to keep handling tabs where the rule is off.
- **Withholding a fix for a tab in any file it changes** — rejected by the maintainer.
