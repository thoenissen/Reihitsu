# Directive lines that can be text of a string in another build are left alone

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-PIPE-044, RH5601-005, RH5602-005, RH5604-007, RH7301-006, SHARED-FIX-018 (added), FMT-PIPE-002, FMT-PIPE-007, FMT-PIPE-019, FMT-PIPE-020, FMT-PIPE-024, FMT-PIPE-028, FMT-PIPE-035, FMT-PIPE-037, FMT-TAB-001, FMT-TAB-002, FMT-EOL-002, FMT-CLEAN-011, FMT-REGION-006, FMT-INDENT-010, FMT-INDENT-011, RH5601-001, RH5602-001, RH5604-001, RH5604-005, SHARED-CASING-010, SHARED-FIX-003, SHARED-FIX-007, SHARED-FIX-008, SHARED-FIX-013, SHARED-FIX-015; wording only: FMT-PIPE-003, FMT-PIPE-033, FMT-PIPE-043 |
| Depends on | [Tabs in a region's name are replaced, and tabs in the text of other directives are left alone](region-name-tabs.md), [The end of a line in a comment and in disabled text is not content](comment-line-ends.md) |

## What

A file can hold the opening of a string that can span lines — `@"`, `@$"`, or `"""` — in code the build does not compile. In such a file:

- **The formatter** leaves every directive line in uncompiled code as written, from the start of the line through its line break: `#region` and `#endregion` as well as every other directive. The `#if`, `#elif`, `#else`, and `#endif` that open, divide, and close the uncompiled branch itself are formatted as before.
- **The code fixes** that format the code around such a line leave it as written as well, wherever in the file the opening stands, and so do the fixes that move the code around it without formatting it.
- **RH5601, RH5602, and RH5604** do not report these lines.
- **No code fix changes such a line.** RH3201, RH7301, RH7302, RH7303, RH7306, and RH7310 still report the directives there and offer no fix for them. A fix whose diagnostic stands elsewhere is withheld when its result would change such a line, also one in another document, as a rename can.
- **The file's line ending** is detected without the line breaks of these lines.

In a file without such an opening, directive lines are formatted, moved, reported, and fixed as before, with one correction: a fix that lays out a construct around parts that keep their code now moves an `#endregion` line with its part and keeps the whitespace at its end, as it already did for the `#region` line (section 12).

## Why

In a branch the build does not compile, a line that starts with `#region` reads as a directive, also where the build that compiles the branch reads it as text of a string. The formatter rewrote such a line, and so changed the value of the string in the other build. The same held for the whitespace, the tabs, and the line break of every other directive's line.

Whether a line is text of a string can only be found by reading the uncompiled code as a compiler would. The formatter already leaves the line ends of disabled text alone in a file whose disabled text holds one of the three openings (FMT-PIPE-043); this change applies the same condition to the directive lines among that text.

## Visible output changes

`···` stands for three spaces at the end of a line, `→` for a tab, and `␍` for a `\r` in front of the line break. Each *before* was measured on `main`, apart from those of RH5604 and of the code fixes in section 4, which follow from their requirements, that of section 11, which was measured on a longer example of the same shape, and that of section 12, which names its source. The *after* follows from the requirements; it was written before the change was built and is not measured, apart from that of section 12. `--check` no longer counts a file whose only difference is on such a line as not formatted, and the Playground shows the same output as the formatter.

### 1. The formatter · region lines that are text of a string in another build

```csharp
class C
{
#if NEVER
    string _s = @"
#region   Na me
x
#endregion
";
#endif
    int _a;
}
```

Before:

```csharp
class C
{
#if NEVER
    string _s = @"
#region Na me
x
#endregion // Na me
";
#endif
    int _a;
}
```

After: the input unchanged, a tab in the name included.

### 2. The formatter · ordinary regions in the uncompiled code of such a file

```csharp
class C
{
#if NEVER
    #region   Fields
    string _s = @"C:\temp";
    #endregion
#endif

    #region   Methods

    void M()
    {
    }

    #endregion
}
```

Before:

```csharp
class C
{
#if NEVER
    #region Fields
    string _s = @"C:\temp";
    #endregion // Fields
#endif

    #region Methods

    void M()
    {
    }

    #endregion // Methods
}
```

After:

```csharp
class C
{
#if NEVER
    #region   Fields
    string _s = @"C:\temp";
    #endregion
#endif

    #region Methods

    void M()
    {
    }

    #endregion // Methods
}
```

With `"C"` in place of `@"C:\temp"`, the file has no opening, and both regions are formatted, before and after.

### 3. The formatter · every other directive line in uncompiled code of such a file

```csharp
class C
{
#if NEVER
    string _s = @"
#pragma warning disable X···
#if→FOO
→#nullable enable
#endif
";
#endif···
    int _a;
}
```

Before:

```csharp
class C
{
#if NEVER
    string _s = @"
#pragma warning disable X
#if    FOO
    #nullable enable
#endif
";
#endif
    int _a;
}
```

After:

```csharp
class C
{
#if NEVER
    string _s = @"
#pragma warning disable X···
#if→FOO
→#nullable enable
#endif
";
#endif
    int _a;
}
```

A line break of another kind than the file's at the end of such a line was rewritten and now stays.

### 4. The file's line ending

Five line breaks of this file are `\n`; those behind the `@"` and of the six directive lines in the string are `\r\n`:

```csharp
class C
{
#if NEVER
    string _s = @"␍
#pragma warning disable X␍
#pragma warning restore X␍
#nullable enable␍
#nullable disable␍
#region A␍
#endregion // A␍
";
#endif
    int _a;
}
```

Before, the six directive lines count, `\r\n` is the more frequent line ending, and the formatter writes it into the five other lines:

```csharp
class C␍
{␍
#if NEVER␍
    string _s = @"␍
#pragma warning disable X␍
#pragma warning restore X␍
#nullable enable␍
#nullable disable␍
#region A␍
#endregion // A␍
";
#endif␍
    int _a;␍
}
```

After: the input unchanged, because the six do not count.

| | Before | After |
|---|---|---|
| RH5604 (Code must not contain mixed line endings) on this file | reports the five lines that end in `\n` | reports nothing |
| A line break a code fix writes into this file | `\r\n` | `\n` |
| A fix that moves whole lines ending in `\n` in this file, such as RH7004 (SHARED-FIX-008) | no fix offered, because their line ending is not the file's | offered |

The complete list of line breaks that do not count is now: those inside string literals, those of disabled text in a file with an opening, and those of the directive lines the formatter keeps there.

On the other side, a file without an opening, the directive lines count, before and after:

```csharp
class C
{
#if NEVER
    string _s = "a";␍
#pragma warning disable X␍
#pragma warning restore X␍
#nullable enable␍
#nullable disable␍
#region A␍
#endregion // A␍
#endif
    int _a;
}
```

becomes, before and after:

```csharp
class C␍
{␍
#if NEVER␍
    string _s = "a";␍
#pragma warning disable X␍
#pragma warning restore X␍
#nullable enable␍
#nullable disable␍
#region A␍
#endregion // A␍
#endif␍
    int _a;␍
}
```

### 5. Code fixes that format the code around such a line

RH5404 (Element must not be on a single line) is one of the fixes that format a whole construct:

```csharp
class C { int _a;
              void M()
              {
#if NEVER
                  var s = @"
          #region   Na me···
          #nullable enable···
          #endregion
          ";
#endif
                  M();
              }
}
```

Before, the region lines lose their indentation and the `#nullable` line the spaces at its end:

```csharp
class C
{
    int _a;
    void M()
    {
#if NEVER
                  var s = @"
#region   Na me···
          #nullable enable
#endregion
          ";
#endif
        M();
    }
}
```

After:

```csharp
class C
{
    int _a;
    void M()
    {
#if NEVER
                  var s = @"
          #region   Na me···
          #nullable enable···
          #endregion
          ";
#endif
        M();
    }
}
```

The same holds for every code fix that formats a node which holds such a line. An opening elsewhere in the file counts as well.

### 6. RH5601 (tabs), RH5602 (trailing whitespace), RH5604 (mixed line endings) · the lines the formatter keeps

```csharp
class C
{
#if NEVER
    string _s = @"
#region Na{|RH5601:→|}me
x
#endregion // Name
#pragma warning disable X{|RH5602:···|}
";
#endif
    int _a;
}
```

Before, both are reported. The RH5601 fix changes the string, and so does the RH5602 fix, which is offered once no tab is left (SHARED-FIX-015). RH5604 reports such a line when its line break is not the file's, and its fix rewrites it. After, none of the three rules reports such a line, and the RH5604 fix, applied to another line of the file, leaves its line break as written. The three rules are the complete list.

### 7. RH7301 (`#region` and `#endregion` descriptions should match) · the lines the formatter keeps

```csharp
class C
{
#if NEVER
    string _s = @"
#region Na me
x
{|RH7301:#endregion|}
";
#endif
    int _a;
}
```

Before: reported; the fix writes `#endregion // Na me`. After: reported, no fix offered. The same holds for an ordinary region in the uncompiled code of such a file.

### 8. Every rule with a code fix but RH5601 · a tab on a line the formatter keeps

A tab RH5601 does not report withholds no code fix (SHARED-FIX-015). A fix that would change a kept line is the exception: it is withheld with or without a tab, whether its diagnostic stands on the line (sections 7 and 10) or elsewhere (section 11). RH5103 (Code must not contain multiple statements on one line):

```csharp
class C
{
#if NEVER
    string _s = @"
#region A→B
#endregion // A→B
";
#endif

    void M(int a, int b)
    {
        a++; b++;
    }
}
```

Before: no code fix is offered, because RH5601 reports the tabs. After, the fix is offered, and the tabs stay:

```csharp
class C
{
#if NEVER
    string _s = @"
#region A→B
#endregion // A→B
";
#endif

    void M(int a, int b)
    {
        a++;
        b++;
    }
}
```

### 9. RH7004 (using declarations), RH7107 (order of property accessors), RH7108 (order of event accessors) · the column of a region line in code the fix moves

These fixes move code without formatting it. They moved the `#region` and `#endregion` lines with it, those in uncompiled code included; every other directive line kept its column. RH7004:

```csharp
using System.IO;

class C
{
#if NEVER
    string _s = @"C:\temp";
#endif

    void M()
    {
        using var s = new MemoryStream();
#if NEVER
        #region   Later
        #endregion
#endif
        s.Flush();
    }
}
```

Before:

```csharp
using System.IO;

class C
{
#if NEVER
    string _s = @"C:\temp";
#endif

    void M()
    {
        using (var s = new MemoryStream())
        {
#if NEVER
            #region   Later
            #endregion
#endif
            s.Flush();
        }
    }
}
```

After:

```csharp
using System.IO;

class C
{
#if NEVER
    string _s = @"C:\temp";
#endif

    void M()
    {
        using (var s = new MemoryStream())
        {
#if NEVER
        #region   Later
        #endregion
#endif
            s.Flush();
        }
    }
}
```

With `"C"` in place of `@"C:\temp"`, the file has no opening, and the region lines move with the statements, before and after.

RH7107, with an accessor that moves four columns to the left:

```csharp
class C
{
#if NEVER
    string _s = @"C:\temp";
#endif

    int _a;

    public int A
    {
        set
        {
            _a = value;
        }
            get
            {
#if NEVER
                #region   Later
                #endregion
#endif
                return _a;
            }
    }
}
```

Before:

```csharp
class C
{
#if NEVER
    string _s = @"C:\temp";
#endif

    int _a;

    public int A
    {
        get
        {
#if NEVER
            #region   Later
            #endregion
#endif
            return _a;
        }
        set
        {
            _a = value;
        }
    }
}
```

After:

```csharp
class C
{
#if NEVER
    string _s = @"C:\temp";
#endif

    int _a;

    public int A
    {
        get
        {
#if NEVER
                #region   Later
                #endregion
#endif
            return _a;
        }
        set
        {
            _a = value;
        }
    }
}
```

The RH7108 fix does the same with an `add` accessor that it moves in front of `remove`.

### 10. RH3201, RH7302, RH7303, RH7306, RH7310 · no fix on the lines the formatter keeps

```csharp
class C
{
#if NEVER
    {|RH7302:#region fields|}
    string _s = @"C:\temp";
    #endregion // fields

    {|RH7306:#region Members implementation|}
    int _b;
    {|RH7306:#endregion // Members implementation|}

    {|RH7310:#region Empty|}
    #endregion // Empty

#pragma warning disable X {|RH3201://|}
#endif

    int _a;
}
```

```csharp
class C
{
    void M()
    {
#if NEVER
        {|RH7303:#region Names|}
        var s = @"C:\temp";
        {|RH7303:#endregion // Names|}
#endif
        M();
    }
}
```

The diagnostics stay. The code fixes:

| Rule | Before | After |
|---|---|---|
| RH3201 (Comments must contain text) | removes the empty comment behind the `#pragma` | no fix offered |
| RH7302 (`#region` description should start with an uppercase letter) | writes `Fields` into both lines of the region | no fix offered |
| RH7303 (Do not place regions within elements) | removes both lines of the region | no fix offered |
| RH7306 (Region descriptions should not end with implementation) | writes `Members` into both lines of the region | no fix offered |
| RH7310 (Empty regions should be removed) | removes both lines of the region | no fix offered |

With RH7301 (section 7), these are the rules with a code fix that were found to report such a line; the requirement covers every other one as well. In a file without an opening, and on a directive in compiled code, the fixes are offered, before and after. RH7302 on both kinds of region in one file:

```csharp
class C
{
#if NEVER
    #region fields
    string _s = @"C:\temp";
    #endregion // fields
#endif

    #region more
    int _a;
    #endregion // more
}
```

Before, Fix All corrects both:

```csharp
class C
{
#if NEVER
    #region Fields
    string _s = @"C:\temp";
    #endregion // Fields
#endif

    #region More
    int _a;
    #endregion // More
}
```

After, it corrects the one in compiled code:

```csharp
class C
{
#if NEVER
    #region fields
    string _s = @"C:\temp";
    #endregion // fields
#endif

    #region More
    int _a;
    #endregion // More
}
```

### 11. Code fixes that rename, such as RH4002 (Class names should be in PascalCase) · no fix where the rename changes a kept line

Where the new name alone would refer to another symbol, the rename qualifies the reference. It then lays out the reference and the directive lines in front of it:

```csharp
class C
{
    class Order
    {
    }
#if NEVER
    string _s = @"
  #pragma warning disable X
";
#endif
    order _value;
}

class {|RH4002:order|}
{
}
```

Before, the fix is offered and changes the string:

```csharp
class C
{
    class Order
    {
    }
#if NEVER
    string _s = @"
#pragma warning disable X
";
#endif
    global::Order _value;
}

class Order
{
}
```

After: reported, no fix offered. The same holds when the kept line stands in another document of the solution that the rename changes. With a tab that RH5601 reported on the kept line in the document of the diagnostic, no fix was offered before either.

Without the nested class `Order`, the rename only replaces the name and leaves the `#pragma` line as written. The fix is offered, before and after:

```csharp
class C
{
#if NEVER
    string _s = @"
  #pragma warning disable X
";
#endif
    Order _value;
}

class Order
{
}
```

RH2001 (Private auto-implemented properties should not be used), RH4002, RH4103, RH4106, RH4111, and RH4114 were found to change a kept line in this way; the requirement covers every other fix as well. A Fix All of a naming rule corrects the other names; where two names would get the same new name and conflict, it still skips both, also when the fix of only one is withheld here (SHARED-CASING-010).

### 12. Code fixes that lay out a construct around parts that keep their code, such as RH5404 · an `#endregion` line in a part

This is the one change in a file without an opening. In such a fix, a part keeps its code and moves as one piece with its first token, its region lines included (FMT-PIPE-035), and the whitespace at the end of a region line stays (FMT-CLEAN-011). An `#endregion` line did neither where the formatter would change the blank lines around it or rewrite a documentation comment next to it. Here the formatter lays out `C` with the class `D` as its part, and `D` moves two columns to the right:

```csharp
class C {
  class D
  {
      int  _a;
#if NEVER
    string s = "a";
  #region  name···
  #pragma warning disable X···
 #endregion···
#endif
      void M()
      {
      }
  }
}
```

Before, the `#region` line moves, and the `#endregion` line keeps its column and loses the spaces at its end:

```csharp
class C
{
    class D
    {
        int  _a;
#if NEVER
    string s = "a";
    #region  name···
  #pragma warning disable X
 #endregion
#endif
        void M()
        {
        }
    }
}
```

After, both move, and both keep the spaces:

```csharp
class C
{
    class D
    {
        int  _a;
#if NEVER
    string s = "a";
    #region  name···
  #pragma warning disable X
   #endregion···
#endif
        void M()
        {
        }
    }
}
```

With one blank line above the `#if` and one below the `#endif`, the formatter has no blank line to change, no documentation comment stands there, and the result was already the *after*. An `#endregion` line in compiled code stayed behind in the same way and now moves with its part, also in a file with an opening; one in uncompiled code of such a file stays as written (section 5). The formatter on a whole file is not affected.

The *after* is the output that `DirectiveLinesInsideAPartAreLaidOutNextToARegularString` in `ReihitsuFormatterLayoutOnlyModeKeptDirectiveLineTests` pins. The *before* is that test's failure on the code before the correction.

## Decisions

### Region lines in uncompiled code of a file with an opening stay as written

The maintainer decided this (sections 1 and 2), with the reason that what cannot be evaluated is not touched. It covers ordinary regions in the uncompiled code of such a file too. It replaces the part of the earlier decision, recorded in [Tabs in a region's name are replaced, and tabs in the text of other directives are left alone](region-name-tabs.md), that made a region line inside such a string no exception.

### So do the lines of every other directive there

The maintainer decided this (sections 3 and 5), from the start of the line through its line break, also when a code fix formats the code around it. The `#if`, `#elif`, `#else`, and `#endif` of the uncompiled branch itself are formatted as before.

### The rule stops at files with an opening

The maintainer confirmed this boundary: in a file without `@"`, `@$"`, or `"""` in uncompiled code, directive lines in uncompiled code are formatted as before. The correction of section 12 does not move the boundary: it applies requirements that already held.

### RH5601, RH5602, and RH5604 are silent on the kept lines, and RH7301 reports without a fix

The maintainer decided this (sections 6 and 7). A layout report on a line the formatter keeps would stay for good. A missing region name in ordinary uncompiled code is still worth telling the author, who can write it by hand.

### The kept line breaks do not count for the file's line ending

The maintainer decided this (section 4), for the formatter, RH5604, and the code fixes. The complete list of line breaks that do not count is: those inside string literals, those of disabled text in a file with an opening, and those of the kept directive lines there. It replaces the list recorded in [The end of a line in a comment and in disabled text is not content](comment-line-ends.md), which was complete before these directive lines were kept. In a file without an opening, directive lines count as before.

### The tabs on the kept lines withhold no fix

This follows from a requirement this change leaves in place (section 8): SHARED-FIX-015 lets only a tab that RH5601 reports withhold a fix.

### A kept region line keeps its column in code a fix moves

This follows from the maintainer's answers about the region lines and the other directives (section 9): what cannot be evaluated is not touched, from the start of the line, also by a code fix. It holds for every fix that moves code without formatting it (SHARED-FIX-007); every other directive line already kept its column there.

### No fix changes a kept line

A change to such a line can change the value of a string in another build, which SHARED-FIX-003 forbids (section 10). It is stated once, for every fix, in SHARED-FIX-018, by the line and not by the rule: without it, section 8 would newly offer five of these fixes on lines with a tab. The diagnostics stay, as the maintainer decided for RH7301.

The result of the fix decides, not the place of its diagnostic: a rename whose diagnostic stands elsewhere can change such a line, also in another document (section 11). Only a rename that does so is withheld.

### The opening is searched in the whole document, also for a code fix

A string can open in front of the code a fix formats, so looking only at that code would miss it. The formatter's phases see only that code, so the entry points a code fix calls give them the answer as one more fact (FMT-PIPE-024). `/*` is no opening, as in FMT-PIPE-043: a changed comment does not change what the other build compiles to.

### An `#endregion` line moves with its part, also without an opening

This follows from two requirements whose rule for such a line this change leaves as it was (section 12): FMT-PIPE-035 moves a part as one piece, and FMT-CLEAN-011 leaves the whitespace at the end of a region line alone when a code fix formats the code around it. The code did not follow them where it put back the lines of a part, the same place that changed the kept lines there.

## Alternatives considered

- **Formatting the region lines as before and recording a gap** — rejected by the maintainer: the value of the string in the other build changes.
- **Keeping only the region lines** — rejected by the maintainer: the changes to the other directive lines alter the string in the same way.
- **Reporting the kept lines as before** — rejected by the maintainer: the fixes would change the string.
- **Counting the kept line breaks for the file's line ending** — rejected by the maintainer: lines the formatter never changes would decide how every other line of the file ends.
- **Moving a kept region line with the code a fix moves** — rejected: it changes the start of a line that can be text of a string.
- **Withholding only the RH7301 fix on the kept lines** — rejected: five other fixes change the string in the same way.
- **Withholding every rename that changes a document with such lines** — rejected: most renames only replace the name and leave the lines as written.
- **RH7301 silent on the kept lines** — rejected by the maintainer: the author would not learn of a missing name in ordinary uncompiled code.
- **Keeping only the directives behind the first opening** — rejected: it would split a `#region` in front of an ordinary verbatim string from its `#endregion` behind it.
- **Keeping every directive line in uncompiled code, with or without an opening** — rejected by the maintainer, who confirmed the boundary at files with an opening.
- **Declaring the shape unsupported** — not chosen: it would delete no special case, because FMT-PIPE-043 needs its check for strings without directive lines as well.
