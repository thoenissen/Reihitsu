Role: spec author
Commit: 2c64a37e3c955ccf7841fa20df02722b53be2b43
Verdict: shape question

No spec, change doc, or rule page is written yet: the answers below decide the shape of the requirements.

## Changed requirements

_None yet._ Expected on the recommended answers: RH5601-001, RH5601-002, FMT-TAB-002, FMT-TAB-003, FMT-REGION-002, FMT-REGION-004, FMT-REGION-008, FMT-PIPE-002, FMT-PIPE-019, SHARED-FIX-015, SHARED-DIAG-003; plus the sentence about directive lines in `documentation/rules/general-notes.md` and a change doc.

## Examples for the tests

_None yet._

## Facts established

Run on the commit above; `→` marks a tab. Fixtures lay outside the repository, and all of them compile (`scripts/compile-fixture.sh`).

| Tab in | RH5601 and its fix today (`scripts/apply-fix.sh RH5601`) | Formatter today (`scripts/format.sh`) |
|---|---|---|
| region name, in `#region` and `#endregion`, also in a branch the build does not compile, also behind a `//` in the name | reported, four spaces | kept |
| text behind the `#endregion` of a `#region` without a name | reported, four spaces | kept |
| message of `#warning` and `#error` | reported, four spaces | kept |
| comment behind `#define`, `#if`, `#elif`, `#else`, `#endif`, `#nullable`, `#pragma warning` | reported, four spaces | kept |
| quoted string of `#line` and `#pragma checksum` | reported, four spaces | kept |
| text of a pragma the compiler does not know, between its words as well | reported, four spaces | kept |
| whitespace between a directive's own words, and in front of the comment behind it | reported, four spaces | four spaces (one space behind `#region` and `#endregion`) |

- RH5103 gets no fix while the file holds a tab in a region name, a comment behind `#pragma`, the message of `#warning`, or the quoted string of `#line` (`scripts/apply-fix.sh RH5103`: `no-fix-offered` for each).
- The issue calls its outcome a maintainer decision of 2026-10-18. The comments that report it, on thoenissen/Reihitsu#1083 and thoenissen/Reihitsu#1038, carry the agent footer, and no change doc records it. The path `squad/decisions/`, which the issue comment names, does not exist.
- A later, recorded maintainer decision depends on the present behavior: `sdd/changes/2026-12/tabs-withhold-fixes.md` (section 1 and section 11) withholds every other fix for a tab in a comment behind a directive because RH5601 reports it, and its general-notes text says so to the user. The issue does not mention this.
- SHARED-DIAG-003 states without exception that nothing inside a `//` comment or a string literal is reported; RH5601-002 excepts a comment on a directive line. The two disagree today.
- The issue names FMT-CLEAN-003, which is retired; FMT-TAB-002 owns the rule.

## Examples checked

The inputs and *Before* outputs of the questions below: run with the commands above, and they compile. The *After* outputs are not built yet.

## Output questions

In all questions, `→` marks a tab.

**1 · RH5601 · Tab characters must not be used, and the formatter — a tab in a region name**

Input:

```csharp
class C
{
    #region Na→me

    int _a;

    #endregion // Na→me

    #region

    int _b;

    #endregion // La→bel
}
```

Before (`main`): RH5601 reports all three tabs, and its fix writes four spaces for each. The formatter keeps all three, so a formatted file still raises RH5601.

After, A (recommended): RH5601 is unchanged, and the formatter writes the same as its fix:

```csharp
class C
{
    #region Na    me

    int _a;

    #endregion // Na    me

    #region

    int _b;

    #endregion // La    bel
}
```

After, B: RH5601 still reports all three tabs, but its fix and the formatter write one space for each:

```csharp
class C
{
    #region Na me

    int _a;

    #endregion // Na me

    #region

    int _b;

    #endregion // La bel
}
```

After, C: unchanged from today; the formatter keeps the tabs.

The option covers every tab in the text of a `#region` or `#endregion`, also in a branch the build does not compile; that is the complete list.

Why A: four spaces is what a tab becomes everywhere else, and the formatter then leaves no RH5601 behind.

**2 · RH5601 · Tab characters must not be used — a tab in the text of any other directive**

Input:

```csharp
#pragma warning→disable CS1591→// a→b

class C
{
#warning a→b
#line 200 "a→b.cs"
    int _a;
#pragma foo a→b
}
```

Before (`main`): all six tabs are reported, and the fix writes four spaces for each. It changes the comment, the message the compiler prints, and the file name in `#line`:

```csharp
#pragma warning{|RH5601:→|}disable CS1591{|RH5601:→|}// a{|RH5601:→|}b

class C
{
#warning a{|RH5601:→|}b
#line 200 "a{|RH5601:→|}b.cs"
    int _a;
#pragma foo a{|RH5601:→|}b
}
```

After, A (recommended): only the two tabs between the directive's own words and in front of the comment are reported:

```csharp
#pragma warning{|RH5601:→|}disable CS1591{|RH5601:→|}// a→b

class C
{
#warning a→b
#line 200 "a→b.cs"
    int _a;
#pragma foo a→b
}
```

After, B: only the comment and the message of `#warning` and `#error` are left alone; the quoted string and the text of an unknown pragma are still reported and changed:

```csharp
#pragma warning{|RH5601:→|}disable CS1591{|RH5601:→|}// a→b

class C
{
#warning a→b
#line 200 "a{|RH5601:→|}b.cs"
    int _a;
#pragma foo a{|RH5601:→|}b
}
```

After, C: unchanged from today; all six are reported.

The four kinds of text — a comment, the message of `#warning` or `#error`, a quoted string, and text the compiler skips — are the complete list. The formatter's output is the same under every option: it keeps these four tabs and replaces the other two, as today.

Why A: this text is the author's, a changed `#line` file name or message changes what the compiler reports, and RH5601 then reports exactly the tabs the formatter replaces.

**3 · Every rule with a code fix but RH5601 — is a fix offered while such a tab is in the file**

This applies when 2A or 2B is chosen. You decided earlier that no other fix is offered while the file holds a tab RH5601 reports, and the general notes name directive lines as part of that. Shown for RH5103 · Code must not contain multiple statements on one line.

Input:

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

Before (`main`): `b++;` is reported, and no fix is offered.

After, A (recommended): the fix is offered, and the tab stays:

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

After, B: no fix is offered, although RH5601 reports nothing in the file.

The other places of the only tab in the file:

| Only tab in the file | Before (`main`) | After, A | After, B |
|---|---|---|---|
| `#region Na→me` | no fix | no fix | no fix |
| `#pragma warning→disable CS1591` | no fix | no fix | no fix |
| `#pragma warning disable CS1591 // a→b` | no fix | fix offered | no fix |
| `#warning a→b` | no fix | fix offered | no fix |
| `#line 200 "a→b.cs"` or `#pragma foo a→b` | no fix | fix offered with 2A, no fix with 2B | no fix |

The last sentence of "Files with tab characters" in the general notes reads today:

```text
A tab inside a string or a comment does not matter, except on the line of a preprocessor directive such as `#region` or `#pragma`.
```

With A (together with 2A), it becomes the following; with B, it stays:

```text
A tab inside a string, a comment, or the text of a preprocessor directive, such as the message of `#warning`, does not matter, except in the name of a region.
```

Why A: with B, the user would have to remove a tab that no rule reports and no fix replaces.

## Internal choices

- The boundary is stated by the directive that holds the text, not by a list of shapes: on a `#region` or `#endregion` line every tab counts; on every other directive line, only a tab in the whitespace between the directive's tokens or in front of its comment. Alternative: list the comment and message shapes the issue names, which misses strings and skipped text.
- The text behind the `#endregion` of a region without a name is treated like a region name (question 1 shows it). Alternative: leave it as a label of its own, which would keep a tab RH5601 reports.
- A tab at the end of a comment or message on a directive line follows question 2: RH5601 no longer reports it under 2A or 2B, RH5602 still does (RH5602-001), and the formatter still removes it (FMT-CLEAN-011).
- SHARED-FIX-003 gets no exception: a fix may change text its own rule reports. This agrees with the issue comment and was checked against the requirement.
- The rule page of RH5601 stays unchanged: the normal case it describes does not change.

## Follow-up candidates

_None._

## Prompt

The prompt carried no intended fix or suspected cause.
