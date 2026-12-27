# Tabs in a region's name are replaced, and tabs in the text of other directives are left alone

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5601-001, RH5601-002, FMT-TAB-002, FMT-TAB-003, FMT-REGION-004, FMT-REGION-008, FMT-PIPE-019, SHARED-FIX-015; wording or examples only: RH5601-004, FMT-REGION-002, FMT-PIPE-002, SHARED-DIAG-003 |
| Depends on | [A tab in the code withholds every code fix but the one that removes it](tabs-withhold-fixes.md) |

## What

- **Region names.** The formatter replaces every tab in the text of a `#region` or `#endregion` with four spaces, as the RH5601 fix already does. RH5601 and its fix do not change there.
- **The text of every other directive.** RH5601 no longer reports a tab in a comment behind a directive, in the message of a `#warning` or `#error`, in a quoted string of a directive, or in text the compiler skips, such as that of a pragma it does not know. Its fix therefore no longer changes these texts. A tab between the words of a directive, or in front of such a text, is still reported and replaced. The formatter does not change here.
- **The other code fixes.** A tab RH5601 no longer reports no longer withholds the other code fixes of the file.

## Why

A tab in a region's name was reported by RH5601 and kept by the formatter, so a formatted file still raised RH5601. The name is only a heading in the source, so its tabs are layout like any other.

The text of the other directives is the author's: the compiler prints the message of a `#warning` and uses the file name of a `#line`, and a comment behind a directive is a comment like any other. The RH5601 fix changed all of them, while the formatter kept them. After this change, both treat the same tabs on a directive's line as layout.

## Visible output changes

`→` marks one tab. Each *before* was measured on `main`. The code of each *after* follows from the requirements and is not measured, because the change is not built yet.

### 1. The formatter · a tab in the text of a `#region` or `#endregion`

```csharp
class C
{
    #region Na→me

    int _a;

    #endregion // Na→me

    #region

    int _b;

    #endregion // La→bel

#if NEVER
    #region Di→sabled
    int _c;
    #endregion // Di→sabled
#endif
}
```

Before: the output is the input. RH5601 reports each of the five tabs, also in the formatted file.

After:

```csharp
class C
{
    #region Na    me

    int _a;

    #endregion // Na    me

    #region

    int _b;

    #endregion // La    bel

#if NEVER
    #region Di    sabled
    int _c;
    #endregion // Di    sabled
#endif
}
```

The RH5601 fix gives the same result, before and after. A tab at the end of such a text is removed, as before. `reihitsu-format --check` now counts a file whose only difference is such a tab as not formatted, and the Playground shows the same output as the formatter.

No other code fix formats a region's text: while the text holds a tab, every fix but the one of RH5601 is withheld, before and after.

### 2. RH5601 (Tab characters must not be used) · a tab in the text of any other directive

Before, all seven tabs are reported, and the fix writes four spaces for each:

```csharp
#pragma warning{|RH5601:→|}disable CS1591{|RH5601:→|}// a{|RH5601:→|}b

class C
{
#warning a{|RH5601:→|}b
#line 200 "a{|RH5601:→|}b.cs"
    int _a;
#pragma foo a{|RH5601:→|}b{|RH5601:→|}// c
}
```

After, two are reported:

```csharp
#pragma warning{|RH5601:→|}disable CS1591{|RH5601:→|}// a→b

class C
{
#warning a→b
#line 200 "a→b.cs"
    int _a;
#pragma foo a→b→// c
}
```

and the fix gives:

```csharp
#pragma warning    disable CS1591    // a→b

class C
{
#warning a→b
#line 200 "a→b.cs"
    int _a;
#pragma foo a→b→// c
}
```

The four kinds of text — a comment, the message of `#warning` or `#error`, a quoted string, and text the compiler skips — are the complete list. In a branch the build does not compile, the result is the same. The formatter's output for these inputs does not change.

A tab at the end of such a text follows the text it stands in:

```csharp
#pragma warning disable CS1591 // a→

class C
{
#warning a→
    int _a;
}
```

Before, RH5601 and RH5602 (Code must not contain trailing whitespace) report both tabs, and only the RH5601 fix is offered. After, only RH5602 reports them, and its fix, which is now offered, removes them:

```csharp
#pragma warning disable CS1591 // a

class C
{
#warning a
    int _a;
}
```

The formatter removes them, before and after.

### 3. Every rule with a code fix but RH5601 · a tab in the text of a directive

RH5103 (Code must not contain multiple statements on one line):

```csharp
class C
{
#pragma warning disable CS1591 // a→b
    int _a;

    void M(int a, int b)
    {
        a++; b++;
    }
}
```

Before: no code fix is offered. After, the fix is offered, and the tab stays:

```csharp
class C
{
#pragma warning disable CS1591 // a→b
    int _a;

    void M(int a, int b)
    {
        a++;
        b++;
    }
}
```

| The only tab in the file | Before | After |
|---|---|---|
| `#region Na→me`, or the text behind an `#endregion` | no fix | no fix |
| `#pragma warning→disable CS1591` | no fix | no fix |
| `#pragma warning disable CS1591 // a→b` | no fix | fix offered |
| `#warning a→b` | no fix | fix offered |
| `#line 200 "a→b.cs"` or `#pragma foo a→b` | no fix | fix offered |

### 4. The general notes of the rule documentation

The last sentence of "Files with tab characters" in `documentation/rules/general-notes.md` was:

```text
A tab inside a string or a comment does not matter, except on the line of a preprocessor directive such as `#region` or `#pragma`.
```

It becomes:

```text
A tab inside a string, a comment, or the text of a preprocessor directive, such as the message of `#warning`, does not matter, except in the name of a region.
```

## Decisions

### A tab in a region's name becomes four spaces

The maintainer decided this (section 1): RH5601 and its fix stay as they are, and the formatter writes the same four spaces. It covers every tab in the text of a `#region` or `#endregion`, also in a branch the build does not compile and behind the `#endregion` of a region without a name.

### RH5601 leaves the text of every other directive alone

The maintainer decided this, with the four kinds of text as the complete list (section 2). A tab at the end of a comment or a message follows the same decision; RH5602 reports it and the formatter removes it, as before.

A tab in front of a message or of skipped text, as in `#warning→a` and `#pragma→foo`, is still reported, and one in front of a `//` that stands behind skipped text is not: RH5601 reports what the formatter replaces, which is the reason the maintainer's decision rests on.

### A tab RH5601 no longer reports withholds no other fix

The maintainer decided this, with the text of the general notes (sections 3 and 4). It replaces the part of the earlier decision, recorded in [A tab in the code withholds every code fix but the one that removes it](tabs-withhold-fixes.md), that let a tab in a comment behind a directive withhold the other fixes because RH5601 reported it.

### SHARED-FIX-003 needs no exception

A fix may change the text its own rule reports, and the tab in a region's name is RH5601's own report.

## Alternatives considered

- **One space for a tab in a region's name** — rejected by the maintainer: a tab becomes four spaces everywhere else.
- **Keeping the tab in a region's name in the formatter** — rejected by the maintainer: a formatted file would still raise RH5601.
- **Leaving only the comment and the message of `#warning` and `#error` alone, and still replacing tabs in quoted strings and skipped text** — rejected by the maintainer: the fix would change the file name of a `#line`, and RH5601 would report tabs the formatter keeps.
- **Withholding the other fixes for every tab on a directive's line** — rejected by the maintainer: the user would have to remove a tab that no rule reports and no fix replaces.
