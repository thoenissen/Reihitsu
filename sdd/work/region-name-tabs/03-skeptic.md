Role: skeptic
Commit: 7b95ccf1c469a9b83c48985cbe3aac561fe25ddf
Verdict: output question

The change is right on the answers 1A, 2A, 3A and should proceed. Two output questions are open (the spec author's, corrected, and one new), and the spec draft needs five wording repairs (*Internal choices* 1 to 5) before tests are derived from it. `→` marks a tab throughout.

## Premise

Real, and reachable: the CLI and whole-document formatting run `TabReplacementPhase`; the IDE and `dotnet format` run the RH5601 analyzer and its fix; every other fix asks `HoldsReportedTab` in `ReihitsuCodeFixProviderBase`.

- `TabReplacementPhase.ReplaceDirectiveTriviaTabs` changes only whitespace trivia of a directive's own tokens. `FormattingTextAnalysisUtilities.GetReportedTabs` takes every trivia that is no comment and no disabled text, so a directive as a whole, text included. The two differ exactly in a directive's text.
- `scripts/format.sh` on section 1 of the change doc: output equals the input, all five tabs kept. `scripts/apply-fix.sh RH5601` on the same file: five diagnostics, `fixed`, four spaces each, LF and CRLF, equal to the *after* of the change doc.
- `scripts/apply-fix.sh RH5103` with the only tab in `#pragma warning disable CS1591 // a→b`, `#nullable enable // a→b`, `#warning a→b`, `#line 200 "a→b.cs"`, `#pragma foo a→b`, or at the end of such a text: `no-fix-offered` for all nine fixtures, LF and CRLF.
- Origin of the goals: the issue and its comment are agent text. The answers in `00-lead.md` are what the change rests on.

No conflict with another spec's behavior. The change removes an FC-013 case; no new analyzer/formatter disagreement appears except the open question 1.

## Mechanism and candidates

_N/A._ as a bug. The boundary, in the terms the code decides it by: **on the line of a directive other than `#region` and `#endregion`, a tab is layout exactly when it is whitespace the compiler reads next to a token of the directive; every other tab on the line is text.** On `#region` and `#endregion`, every tab is layout.

Dispatch type: `DirectiveTriviaSyntax` and its subclasses. Whole set checked with one active and one inactive fixture (both compile; `format.sh` twice, second pass changes nothing). The formatter's replaced tabs are exactly those the draft of RH5601-001 reports, for every kind but the two open ones:

| Directive | Text whose tabs the formatter keeps | Draft agrees |
|---|---|---|
| `#define`, `#undef`, `#if`, `#elif`, `#else`, `#endif` | the `//` comment | yes |
| `#nullable`, `#pragma warning` | the comment; skipped text (`#nullable foo→bar`, `#pragma warning foo→bar`, `#pragma warning disable CS0168 foo→bar→// x`) | yes |
| `#pragma` with an unknown name | everything from the name on, the tab in front of a `//` included | yes |
| `#pragma checksum`, `#line` (number, span form, `hidden`, `default`) | the quoted strings, the comment, skipped text (`#line bogus→a`) | yes |
| `#warning`, `#error` | the message, a quote and a `//` in it included | yes |
| `#r`, `#load` (compile in an inactive branch only) | the quoted string, the comment | yes, by "a quoted string" |
| `#region`, `#endregion` | the whole text today; changes under 1A | yes |
| `#:`, `#!` | the text, **but not a tab directly behind `#:` or `#!`** | open: question 1 |

An unknown directive (`#bogus`), and text behind the last token of `#if`, `#else`, `#endif`, `#define`, does not compile even in an inactive branch, so no fixture is needed.

## Breaking inputs

Failure classes that reach the change: FC-002 (the qualifier "other than region"), FC-003, FC-010 (LF and CRLF), FC-013, FC-015, FC-016, FC-020, FC-046, FC-031 (the summaries of `TabReplacementPhase`, its `ReplaceDirectiveTriviaTabs`, and `GetReportedTabs` describe the old behavior). Matrices whose condition holds: *Cost on the analyzer path* only. No token is removed, no gap is joined, no node or list element is picked, no column is measured from a tab in a directive.

Class matrix, axes: directive kind (table above) × place of the tab (between tokens; in front of the text; in the text; at the end of the line) × branch (compiled; not compiled) × surface (RH5601, its fix, formatter, another fix).

| # | Candidate | Expected | Existing test |
|---|---|---|---|
| 1 | tab in a `#region` description, repeated in `#endregion` | formatter: four spaces | `TabReplacementTests.TabInsideRegionDescriptionIsKeptInBothDirectives` and `TabsInsideRegionDescriptionAndWarningMessageAreKept` pin the old output: update; the `#warning` half of the second stays |
| 2 | the same through the phase alone, with `#warning keep→this` | region four spaces, message kept | `TabReplacementPhaseTests` (input at line 95) pins the old output: update |
| 3 | the same at node level, `#region→bar→baz` / `#endregion // bar→baz` | `#region    bar    baz` / `#endregion // bar    baz` | `ReihitsuFormatterNodeRegionTests` (lines 539 to 553) pins the old output: update. No caller reaches it: such a tab withholds every fix but RH5601's |
| 4 | tab in the text behind the `#endregion` of an unnamed region, with `//`, as a bare word, and beside a `/* */` | formatter: four spaces | none found |
| 5 | quote or `//` inside a region name (`"x→y"→// c`), several tabs in a row | four spaces each | none found |
| 6 | region name in a branch that is not compiled; nested regions; a region at file level | four spaces | none found |
| 7 | tab at the end of a region's text, `#region Na→` | RH5601 reports it, the formatter removes it; RH5602's fix stays withheld (`no-fix-offered` today) | none found for RH5601 |
| 8 | comment, message, quoted string, skipped text; active and not compiled | RH5601 silent | none found in `RH5601UseTabsCorrectlyAnalyzerTests` |
| 9 | tab in front of each of those texts, and between tokens of each directive kind | RH5601 reports | lines 232, 264, 739, 747 pin `#pragma→warning` and `#define→` only |
| 10 | tab in front of a `//` behind skipped text, `#pragma foo a→// b` | silent, kept | none found |
| 11 | tab at the end of a comment, a message, and skipped text | RH5601 silent, RH5602 reports, RH5602's fix offered | RH5602's report and the formatter: `RH5602CodeMustNotContainTrailingWhitespaceFormatterTests`, `DirectiveLineEndWhitespaceTests`; the fix: none found |
| 12 | tab behind a directive's last token, `#endif→` | RH5601 and RH5602 both report; other fixes withheld | `RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests` line 189 |
| 13 | other fixes with the only tab in a directive's text | fix offered, tab kept | the same class, lines 185 (`#pragma ... // a→b`), 187 (`#warning a→b`), 188 (`#line 5 "a→b"`) pin "withheld" and must move to "offered"; 183, 184, 186, 189, 234, 254 stay |
| 14 | many directives, each with tabs in its comment, in front of one token | RH5601 and the withholding check linear in their number | `ReportedTabCheckCostTests` covers comments and `///` lines, none found for directives |
| 15 | the `#:` and `#!` cells | question 1 | none found |

Rows 4 to 6 reproduce with this file (compiles; today the formatter keeps every tab in a name or label, and RH5601 reports each):

```csharp
#region→File→Top→// c→d
class C
{
→#region→Na→→me→
    int _a;
→#endregion→//→Old→name→

    #region→
    int _b;
    #endregion→La→bel /* x→y */→

    #region "a→b"
    int _c;
    #endregion
    #region Out→er
    #region In→ner
    int _d;
    #endregion
    #endregion
}
#endregion
```

The `[DataRow]` rows of RH7303, RH7309, and RH7310 with a tab in a region name or in the `#endregion` text (SHARED-FIX-015) stay as they are.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `FormattingTextAnalysisUtilities.GetReportedTabs` (`Reihitsu.Core`) | must change; the analyzer, the RH5601 fix, and the withholding of every other fix read it |
| RH5601 analyzer and fix classes | not involved; they follow the helper. Fix All stays |
| `TabReplacementPhase` | must change (region text) |
| `RegionFormattingPhase`, `CleanupPhase` | must stay; they receive the region text without tabs |
| `ReihitsuCodeFixProviderBase` and every other fix | must stay; outcome follows the helper |
| RH5602 | must stay; its fix becomes available for row 11 |
| RH7301, RH7302, RH7308, RH7309 | must stay; a region's words split at spaces as at tabs |
| Resources, `documentation/rules/RH5601.md` | not involved: no sentence of the page becomes wrong |
| `documentation/rules/general-notes.md` | changed as answered in 3A |
| CLI, Playground | not involved in code; they show the formatter's output |

## Refuse option

- **Formatter keeps the tab in a region name** (1C) — refused by the maintainer; a formatted file keeps its RH5601. Its cost would be zero lines, the requested change's is a small extension of an existing per-directive rewrite, no new type.
- **RH5601 stops reporting inside region names** — would also end the disagreement, but contradicts 1A.
- The class is rare: no file under `src/` holds a tab on a directive's line. The change is still a cheap syntactic check of the directive's kind, so *Special cases do not grow the source* does not refuse it. A check that a trivia is a region directive exists: `SyntaxTriviaUtilities.IsRegionDirective`.
- Declaring a shape unsupported: not an option. It would delete no special case.
- Option C of question 1 would need a parser of the text behind `#:` in both the formatter and the helper; the policy rules that machinery out for a rare input.

## Output questions

**1 · RH5601 · Tab characters must not be used — a tab behind `#:` or `#!`**

This replaces question 1 of `02-spec-author.md`. That one says the formatter keeps every tab behind `#:` and `#!`; it does replace one directly behind them, so the boundary has a second side that the maintainer must see.

Input:

```csharp
class C
{
#if NEVER
#!/usr/bin/env→dotnet
#:→package Foo
#:package→Foo
#:property A=1→2
    int _b;
#endif
    int _a;
}
```

Before (`main`): RH5601 reports all four tabs, and its fix writes four spaces for each, so it changes the value of the property. The formatter replaces only the one directly behind `#:`:

```csharp
class C
{
#if NEVER
#!/usr/bin/env→dotnet
#:    package Foo
#:package→Foo
#:property A=1→2
    int _b;
#endif
    int _a;
}
```

After, A (recommended): only the tab directly behind `#:` is reported, and the fix writes the same as the formatter, which is unchanged. The other three are neither reported nor changed, and withhold no other fix:

```csharp
class C
{
#if NEVER
#!/usr/bin/env→dotnet
#:{|RH5601:→|}package Foo
#:package→Foo
#:property A=1→2
    int _b;
#endif
    int _a;
}
```

After, B: unchanged from today; all four are reported and withhold the other fixes, and the formatter still keeps three of them:

```csharp
class C
{
#if NEVER
#!/usr/bin/env{|RH5601:→|}dotnet
#:{|RH5601:→|}package Foo
#:package{|RH5601:→|}Foo
#:property A=1{|RH5601:→|}2
    int _b;
#endif
    int _a;
}
```

After, C: the tab behind the first word of a `#:` line is reported as well, and RH5601's fix and the formatter both write four spaces for it. The other two are left alone:

```csharp
class C
{
#if NEVER
#!/usr/bin/env→dotnet
#:{|RH5601:→|}package Foo
#:package{|RH5601:→|}Foo
#:property A=1→2
    int _b;
#endif
    int _a;
}
```

`#:` and `#!` are the complete list; a tab directly behind `#!` is treated like the one directly behind `#:`. The option also covers these lines at the top of a file-based program, where the formatter skips the whole file, as today.

Why A: the text configures how the program is built and started, like the file name of a `#line`, and RH5601 then reports exactly the tabs the formatter replaces.

**2 · Formatter — a tab in a region name, on a line that is text of a string in another build**

In a branch the build does not compile, the formatter reads a line that starts with `#region` as a region, also where the build that compiles the branch reads it as part of a string.

Input:

```csharp
class C
{
#if NEVER
    string _s = @"
#region Na→me
text
#endregion
";
#endif
    int _a;
}
```

Before (`main`): RH5601 reports the tab, and its fix writes four spaces. The formatter already changes this string in one place, the text behind `#endregion`, and keeps the tab:

```csharp
class C
{
#if NEVER
    string _s = @"
#region Na→me
text
#endregion // Na→me
";
#endif
    int _a;
}
```

After, A (recommended): the formatter treats the line like every other region line:

```csharp
class C
{
#if NEVER
    string _s = @"
#region Na    me
text
#endregion // Na    me
";
#endif
    int _a;
}
```

After, B: in a file whose uncompiled code holds the opening of a string that can span lines (`@"`, `@$"`, or `"""`; complete list), the formatter keeps the tabs in the region names of uncompiled branches, so the output is the one of today, and RH5601 still reports the tab.

The neighbour is the same under both options, because its uncompiled code holds no such opening:

```csharp
class C
{
#if NEVER
    #region Na→me
    int _b;
    #endregion
#endif
    int _a;
}
```

```csharp
class C
{
#if NEVER
    #region Na    me
    int _b;
    #endregion // Na    me
#endif
    int _a;
}
```

RH5601 and its fix are the same under both options, as you decided for region names.

Why A: the formatter already rewrites these lines as region lines, so keeping only the tab would not protect the string.

For the lead, not part of the question: the wording of 1A ("every tab in that text, also in a branch the build does not compile") covers the line. It is asked because the string was not shown, the output alters a literal of another build (escalation 2), and the recorded decision behind FMT-PIPE-043 went the other way for the line ends of such text. With A, the change doc records the case under *Decisions*; the class as a whole is the follow-up candidate below.

## Internal choices

1. **`tab-replacement.md`, the paragraph under the header table, lost a word.** It now reads "every tab in the whitespace of the code between the tokens of a directive, and in the text of ...", which drops the code's own whitespace and contradicts FMT-TAB-001. Recommendation: "in the whitespace of the code, between the tokens of a directive, and in the text of ...", as `cleanup.md` and `formatter-architecture.md` have it.
2. **A tab at the end of a region's text is stated two ways.** FMT-TAB-002 (every tab in the text) and FMT-PIPE-019 (no later phase receives one) say it is replaced. FMT-TAB-003 ("A tab at the end of a directive's line ... is not replaced either"), the non-goal of `cleanup.md` on replacing tabs, and FMT-CLEAN-011 ("keeps a tab at the end of a message") say it is kept, and the first two of these say that the cleanup phase removes it, while FMT-CLEAN-011 leaves region lines to the region phase. The final output is the same (`#region Na→` gives `#region Na`), but a test of the preparation phase needs one answer. Recommendation: replaced, as FMT-TAB-002 and FMT-PIPE-019 say; except region directives in the other three.
3. **RH5601-002 states the boundary as a list of four kinds** and says it specifies nothing beyond them. The cause its members share is the one under *Mechanism and candidates*. The cause covers `#:` and `#!`, which the list leaves out, and decides them as option A of question 1. Recommendation: with answer A, state the cause as the rule in RH5601-001, RH5601-002, and FMT-TAB-002, with the four kinds and the text behind `#:` and `#!` as its members, and drop the sentence that limits the outcome to four kinds. With B or C, `#:` and `#!` are an exception that has to be named; with B, the new sentence of the general notes ("... or the text of a preprocessor directive ... does not matter, except in the name of a region") is wrong for them and has to change too.
4. **The status note of the retired RH5111-007** says a tab "in a comment that is not on the line of a preprocessor directive" withholds nothing. True, but it now implies the opposite for a directive's comment. Recommendation: "in a literal, a comment, or the text of a directive other than `#region` and `#endregion`".
5. **The change doc** lists RH5601-001 and the other requirements but not RH5111 and FMT-CLEAN-011; add them as wording only when 2 and 4 are applied.
6. **Decision 4 of `00-lead.md`** (`#pragma→foo` reported, `#pragma foo a→// b` not) agrees with the formatter's output on both sides; confirmed by `format.sh`.
7. **Where the decision lives.** After the change, the analyzer path and the formatter each decide which tab on a directive's line is layout. One owner in `Reihitsu.Core` for "which spans of a directive are layout", read by both, avoids a second drift like the one this issue reports; two copies pinned by a shared table of cases is the alternative. No visible difference. Recommendation: one owner when it needs no new type.

## Issue goals

- "FMT-CLEAN-003 changes": stale, the ID is retired; FMT-TAB-002 owns the rule. Nothing visible.
- "SHARED-FIX-003 gets an exception": drop, as the issue's comment and decision 1 say. Nothing visible.
- "Replaced in one application by the RH5601 fix": read it as Fix All. One action replaces one tab (RH5601-004), so a name with its `#endregion` takes two actions, as every other tab does. Nothing visible changes.
- "The other two shapes": too narrow; answer 2A covers four kinds.
- Not in the issue, decided in 3A: the other fixes are now offered. The PR has to say so.

## Architecture findings

_None._ The disagreement between RH5601 and the formatter is an ordinary finding by `findings.md`; its structural side is internal choice 7.

## Follow-up candidates

**The formatter rewrites a region line that is text of a string in another build.** Caller: the CLI and whole-document formatting. Damages user code: yes, it changes the value of a string literal in the build that compiles the branch. No corpus hit under `src/`; `thoenissen/Scruffy` not searched. Exists on `main`, independent of tabs:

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

Today, `scripts/format.sh` gives:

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

With `#define NEVER` at the top of the file, the same lines stay as written. After, A (recommended): in a file whose uncompiled code holds `@"`, `@$"`, or `"""`, region lines in uncompiled branches stay as written, tabs included, as the line ends of such code already do (FMT-PIPE-043). After, B: as today. Requirements involved: FMT-REGION-002, FMT-REGION-004, FMT-REGION-007. The end of any other directive's line in such a string falls under FMT-CLEAN-011 in the same way (read, not run).

## Prompt

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It relayed a wish for shorter waits, which changed no check.
