# Tabs in front of later `///` lines, repeated spaces, and region directives with a space behind `#`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5601-001, RH5601-002, RH6004-002, RH6005-001, RH6005-002, RH6005-004, RH6021-001, RH6021-004, RH7302-001, RH7302-002, SHARED-DIAG-003, SHARED-FIX-015, SHARED-FIX-016, SHARED-FIX-013, SHARED-FIX-007, RH8304-004, FMT-TAB-001, FMT-TAB-003, FMT-DOC-003, FMT-PIPE-019, FMT-PIPE-037; wording or examples only: RH5601-004, RH6004-001, RH6021-002, RH7302-004, RH7302-005, SHARED-REGDESC-001, SHARED-GAP-001 |
| Depends on | [A tab in the code withholds every code fix but the one that removes it](tabs-withhold-fixes.md) |

## What

- **RH5601 (Tab characters must not be used) reports a tab in front of a later line of a `///` comment**, as it reports one in front of the first line, wherever the comment stands, whether or not it documents a declaration, and whether or not the project parses documentation comments. Its fix writes four spaces. Such a tab then withholds every other fix in the file, as every tab RH5601 reports does, also where RH5601 is turned off.
- **The formatter writes four spaces for such a tab** also where it kept it so far: in front of a later line of a `///` comment that starts behind code and documents nothing.
- **RH6005 reports every gap behind `operator` that is not exactly one space**: no space, as before, and now also more than one space or other whitespace, such as a tab. Its fix leaves one space, and its title and message become "Operator keyword must be followed by exactly one space".
- **RH6021 (Colons must be spaced correctly) does the same on each side of a base-list or constructor-initializer colon.** Before, it looked only at the character next to the colon.
- **RH6004 (Preprocessor keywords must not be preceded by space) treats `# region` and `# endregion` as region directives**, so it does not report them.
- **RH7302 (#region description should start with an uppercase letter) reads the description behind the keyword** also where whitespace stands behind the `#`.

A tab inside a comment's text stays unreported and withholds nothing, also at the start of a later line of a `/* */` or `/** */` comment. For RH6005 and RH6021, a gap with a line break, and one with a comment next to the keyword or the colon, stay unreported. Nothing else in the formatter's output changes.

## Why

Each rule left out inputs that its rule page names and that the formatter corrects: RH5601's page forbids every tab in indentation, RH6005's and RH6021's ask for exactly one space, RH6004's exempts region directives, and RH7302 is about the region's name, which a space behind the `#` does not change. For `# region`, RH6004 moved the directive to column 0, and RH7302 reported every such region, also one with a correct name, without a fix that ended the report. A tab in front of a later `///` line was reported or not depending on whether the project parses documentation comments, and the formatter left one behind where the comment starts behind code and documents nothing, so formatted code could hold a tab that RH5601 reports.

## Visible output changes

`→` marks one tab. Each *before* is the output of `main`; each *after* is stated, not measured, unless it is the input of a fix that already exists.

### 1. RH5601 · a tab in front of a later line of a `///` comment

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

Before: RH5601 does not report the tab. The RH8304 fix (XML documentation elements must be on separate lines) is offered and copies it:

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

After: RH5601 reports the tab, and no other code fix is offered in the file. The RH5601 fix gives:

```csharp
class C
{
    /// <summary>
    /// Stops</summary><remarks>Remarks</remarks>
    void N()
    {
    }
}
```

The RH8304 fix is then offered and gives:

```csharp
class C
{
    /// <summary>
    /// Stops</summary>
    /// <remarks>Remarks</remarks>
    void N()
    {
    }
}
```

The other fixes and places:

| Input with a tab in front of a later `///` line | Before | After |
|---|---|---|
| any rule's fix, the tab in another place of the file, such as RH5103 (Code must not contain multiple statements on one line) with the tab above another member | offered | none |
| the same with RH5601 turned off | offered | none |
| RH8305 (Summary element must span at least three lines) and RH8307 (Content after opening XML tag must be on same line as closing tag) | offered; the new lines repeat the tab | none |
| RH5404 (Element must not be on a single line), the comment above a member | offered; the comment's lines are lined up | none |
| RH7004 (Using declarations should not be used) and RH3004 (Use lambda syntax), the comment inside the moved statements | offered; the line keeps its tab | none |
| the comment starts behind code and documents the declaration below it, as in `int _a; /// <summary>S</summary>`, below it `→/// <remarks>R</remarks>` | the tab is not reported | the tab is reported |
| the comment starts behind code and documents nothing, as in `a++; /// one`, below it `→/// two` (section 9) | the tab is not reported; every fix is offered | the tab is reported; no other fix is offered |
| any of these in a project that does not parse documentation comments | the tab is reported and withholds the other fixes | the same |
| a tab in the text of the comment, `/// a→b`, or at the start of a later line of a `/* */` or `/** */` comment | not reported; every fix is offered | the same |

### 2. RH8304 · a new line below one that begins inside a `/* */` comment, behind a tab

```csharp
class C
{
    /* a
→*/ /// <summary>S</summary><remarks>R</remarks>
    void N()
    {
    }
}
```

Before:

```csharp
class C
{
    /* a
→*/ /// <summary>S</summary>
→/// <remarks>R</remarks>
    void N()
    {
    }
}
```

After, the copied tab is one space, because RH5601 would now report it in the copy:

```csharp
class C
{
    /* a
→*/ /// <summary>S</summary>
 /// <remarks>R</remarks>
    void N()
    {
    }
}
```

### 3. RH6005 · more than one space, or a tab, behind `operator`

```csharp
class C
{
    public static C operator  +(C a, C b) => a;

    public static implicit operator  int(C c) => 0;
}
```

Before: not reported. After: both keywords are reported, and the fix gives:

```csharp
class C
{
    public static C operator +(C a, C b) => a;

    public static implicit operator int(C c) => 0;
}
```

A tab:

```csharp
class C
{
    public static C operator→-(C a, C b) => a;
}
```

Before: RH5601 reports the tab, RH6005 nothing. After: both report it; the RH6005 fix is offered once the RH5601 fix has replaced the tab, and gives:

```csharp
class C
{
    public static C operator -(C a, C b) => a;
}
```

`operator -`, a line break behind `operator`, and a comment behind it (`operator  /* c */ -`) are not reported, before and after. A gap of one other whitespace character, such as a form feed or a no-break space, is not reported before; after, it is reported and becomes one space.

### 4. RH6021 · more than one space, or a tab that does not stand next to the colon

```csharp
class B
{
}

class E  :  B
{
}

class F→ : B
{
}

class G
    :  B
{
}
```

Before: not reported. After: the three colons are reported. No fix is offered in this file until the RH5601 fix has replaced the tab; the result is then:

```csharp
class B
{
}

class E : B
{
}

class F : B
{
}

class G
    : B
{
}
```

A side with a line break, such as the one in front of the colon of `G`, and a side with a comment next to the colon are neither reported nor changed, before and after. A gap in front of the colon that holds another whitespace character and then a space, such as a no-break space and a space, is not reported before; after, it is reported and becomes one space.

### 5. RH6004 · `# region` and `# endregion`

```csharp
class C
{
    # region Fields
    int _x;
    # endregion
}
```

Before: both directives are reported, and the fix moves them to column 0:

```csharp
class C
{
# region Fields
    int _x;
# endregion
}
```

After: not reported. Every other directive with whitespace behind the `#`, such as an indented `# pragma`, stays reported.

### 6. RH7302 · `# region`

```csharp
class C
{
    # region members

    int _a;

    # endregion // members

    # region Fields

    int _b;

    # endregion // Fields
}
```

Before: both regions are reported. The fix of the first gives `# region Members` and `# endregion // Members`, which is reported again without a fix; the second has no fix. `# region 1st fields` and `# region` without a description are reported without a fix as well.

After: only the first is reported, and the fix, whose result is not reported, gives:

```csharp
class C
{
    # region Members

    int _a;

    # endregion // Members

    # region Fields

    int _b;

    # endregion // Fields
}
```

`# region 1st fields` and `# region` without a description are not reported.

### 7. RH6005 · the title and the message

For every report, also of a missing space, on the rule page's heading and in the rule list of the package's README. Before:

```text
Operator keyword must be followed by space
```

After:

```text
Operator keyword must be followed by exactly one space
```

The text of RH6021, `Colons must be spaced correctly`, stays.

### 8. The rule page of RH6005

Section *How to fix it* of `documentation/rules/RH6005.md`. Before:

```text
Insert a space between the `operator` keyword and the operator symbol. The code fix applies this change automatically.
```

After:

```text
Leave exactly one space between the `operator` keyword and the operator symbol. The code fix applies this change automatically.
```

### 9. Formatter · a tab in front of a later line of a `///` comment that starts behind code and documents nothing

```csharp
class C
{
    void M(int a)
    {
        a++; /// one
→/// two
        a--;
    }
}
```

Before: the formatter leaves the input unchanged. After, each tab is four spaces, as the RH5601 fix writes it too:

```csharp
class C
{
    void M(int a)
    {
        a++; /// one
    /// two
        a--;
    }
}
```

A comment stands behind code and documents nothing also in front of a declaration, where an ordinary comment detaches it:

```csharp
class C
{
    int _a; /// one
→/// two

    // x
    /// <summary>
    /// S
    /// </summary>
    int _b;
}
```

Before: unchanged. After:

```csharp
class C
{
    int _a; /// one
    /// two

    // x
    /// <summary>
    /// S
    /// </summary>
    int _b;
}
```

The formatter already writes spaces in front of the later lines of every other `///` comment: one that starts its line, and one behind code that documents the declaration below it. A tab in the text of the comment stays.

No code fix writes a different result because of this: every fix that lays out code through the formatter is withheld while the tab stands in the file (section 1), and the RH5601 fix does not use the formatter.

## Decisions

### A tab in front of a later `///` line is reported and withholds the other fixes

The maintainer decided this (section 1). The tab is indentation, as in front of the first line, and one meaning of "a tab RH5601 reports" keeps a fix from writing a tab that is reported at once. This replaces two decisions of [the earlier change](tabs-withhold-fixes.md), which rested on RH5601 not reporting the tab: that a tab in front of a later `///` line withholds no fix, and that RH8304, RH8305, and RH8307 copy it as a tab. The maintainer also decided that this holds for a comment that starts behind code and documents nothing (section 1), in every documentation mode, so one rule covers every `///` line. The decisions of the earlier change about strings, disabled text, and the later lines of `/* */` comments stand.

### The formatter writes four spaces for the tab wherever the comment stands

The maintainer decided this (section 9). The formatter keeps the columns of the later lines of a comment that starts behind code and documents nothing, so it kept a tab in front of them; formatted code must not hold a tab that RH5601 reports. The tab is replaced with the other tabs of the code, before anything is laid out.

### RH8304 writes a copied tab as one space also in front of a `///` line

SHARED-FIX-016 already decides this output (section 2): a fix writes one space for each copied tab that RH5601 would report in the copy. The maintainer decided that rule in the earlier change; only what RH5601 reports has changed. RH8305 and RH8307 offer no fix for such a comment.

### RH6005 reports more than one space and a tab

The maintainer decided this (section 3). The rule page asks for exactly one space, so a gap of any other whitespace is reported too.

### RH6021 judges the whole gap on each side

The maintainer decided this (section 4). The rule page asks for one space on each side, and the formatter writes it, so a gap of any other whitespace is reported too.

### RH6005 says "exactly one space"

The maintainer decided the title and message (section 7) and the sentence on the rule page (section 8). For a repeated space, "must be followed by space" names no fault, and "insert a space" is the wrong advice. One text serves every report.

### Whitespace behind the `#` leaves a region directive a region directive

The maintainer decided this for RH6004 (section 5) and RH7302 (section 6). The RH7302 fix keeps the gap behind the `#`: it changes the name only.

## Alternatives considered

- **Reporting the tab in front of a later `///` line without withholding the other fixes** — rejected by the maintainer: the RH8304 fix would write a second reported tab, and a tab RH5601 reports would have two meanings.
- **Leaving the tab in front of a later `///` line unreported** — rejected by the maintainer: the verdict would keep depending on the project's documentation setting.
- **Not reporting the tab where the comment starts behind code and documents nothing** — rejected by the maintainer: a project that does not parse documentation comments gets the report already.
- **Reporting that tab and letting the formatter keep it** — rejected by the maintainer: formatted code would raise RH5601.
- **Reporting only repeated spaces with RH6005 and leaving the tab to RH5601** — rejected by the maintainer: the RH5601 fix writes four spaces, which RH6005 then reports.
- **Keeping the title, the message, and the page of RH6005** — rejected by the maintainer.
- **Leaving RH6021, RH6004, or RH7302 unchanged** — rejected by the maintainer.
- **Removing the gap behind the `#` in the RH7302 fix** — rejected: the diagnostic is about the first letter of the name.
