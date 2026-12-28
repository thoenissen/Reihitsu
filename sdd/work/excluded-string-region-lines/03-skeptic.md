Role: skeptic
Commit: 32a0a5c
Verdict: output question

One output question (change doc section 4). Everything else can proceed, with one more spec amendment for finding 1, finding 2, and decision 3. The prompt carried no intended fix.

## Premise

Real. The CLI and whole-document formatting reach it. Run with `format.sh` on an inactive branch with `@"`: region names, `#endregion` comments, `  # region  odd` → `  #region odd`, tabs, and line-end whitespace on inactive directives all change, which changes the string where the branch is compiled. The blank lines and columns around them, `#pragma   warning`, and `#if FOO//z` stay as written.

Code fixes reach it too (`apply-fix.sh`, below).

"The branch's own `#if`, `#elif`, `#else`, `#endif` are active where their group stands in compiled code" holds: a Roslyn 5.13.0 parse of `#if !NEVER` / `#elif FOO` / `#else` / `#endif` and of an `#if NEVER` nested in a compiled branch gives `IsActive` true for all of them, and false for the `#region` and `#pragma` lines in the uncompiled parts.

No corpus hit: `src/` has no `#if`; four Scruffy files have one, none with a region or an opening in the branch.

## What decides each output

| Item | Decided? | By |
|---|---|---|
| Section 1, region lines in the string | yes | answer 1A |
| Section 2, ordinary regions in such a file | yes | answer 1A, whose question showed this input |
| Section 3, other directive lines | yes | answer 2A |
| Section 4 / decision 4, line breaks of kept lines do not count | **no** | See the output question. FMT-PIPE-007 on `main` gives two outputs: "line breaks that always stay as written MUST NOT count", against "at the end of a directive" counts and "the list of them is complete" (literals and kept disabled text). The draft changes the requirement, so it is not an unchanged one. The maintainer answer behind it (`comment-line-ends.md`, decision 6) also calls the list complete; `asking-the-maintainer.md`, *Complete lists*, says nobody extends such a list. Answers 2A and 3A do not mention counting |
| Section 5, code fixes that format around the line | yes | answer 2A, last table row |
| Section 6, RH5601, RH5602, RH5604 silent | yes | answer 3A. That the RH5604 fix on another line leaves the kept line break: answer 2A ("through its line break", also for code fixes) |
| Section 7, RH7301 without a fix | yes | answer 3A |
| Section 8 / decision 4, a tab there withholds no fix | yes, for fixes that do not touch a kept line | SHARED-FIX-015: a tab RH5601 does not report "MUST NOT withhold a fix, wherever it stands". The draft only adds an ID to it. For the fixes of finding 1, SHARED-FIX-003 decides: withheld |
| Decision 3, column of a kept region line in moved code | yes | answered pattern of 2A (from the start of the line, also in a code fix). Withholding instead is ruled out by unchanged requirements that keep the fix offered: RH7004-007 (a directive does not withhold) and SHARED-ORDER-006 (a balanced conditional pair keeps an accessor move). Exactly one output is left. Record it in the change doc's `Decisions` with its own output section, and see finding 2 for its scope |

## Mechanism and candidates

_N/A as a bug._ The cause the draft uses is sound: a line starting with `#` can only be string text in another build if a string opened on an earlier line that does not start with `#`. If that line is in uncompiled code, it is disabled text. If it is in compiled code, it is FMT-PIPE-033's decided gap.

## Findings

**1. RH7301-006 states one member of a class of six, and section 8 newly exposes the other five.** The cause is: the fix's diagnostic stands on a directive line FMT-PIPE-044 keeps, and the fix rewrites or deletes that line. Every member changes a literal in another build, which SHARED-FIX-003 (*Build configurations*, unchanged) forbids.

How the class was found: all 236 fixable rule IDs were run with `apply-fix.sh` over three fixtures with such lines (class level, method body, opening elsewhere). Rules that changed a kept line: RH5602 and RH7301 (decided by 3A), RH7302, RH7303, RH7306, RH7310, and **RH3201, which handover 02 does not list**. RH5601 and RH5604 need a tab or mixed endings and are decided by 3A.

Newly exposed, run on `main`. T1, with `→` for a tab:

```csharp
class C
{
#if NEVER
    string _s = @"
#region na→me Implementation
x
#endregion // na→me Implementation
#region Empty→one
#endregion // Empty→one
#pragma warning→disable X //
";
#endif
    int _a;
}
```

T2, for RH7303, in a method body:

```csharp
class C
{
    void M()
    {
        N();
#if NEVER
        var s = @"
#region Na→me
x
#endregion // Na→me
";
#endif
        N();
    }

    void N()
    {
    }
}
```

| Rule | With the tabs, today | With a space for each tab, today |
|---|---|---|
| RH7302 (T1) | no fix offered | `#region Na me Implementation`, and its `#endregion` |
| RH7306 (T1) | no fix offered | `Implementation` removed from both lines |
| RH7310 (T1) | no fix offered | both `Empty one` lines deleted |
| RH3201 (T1) | no fix offered | ` //` removed from the `#pragma` line |
| RH7303 (T2) | no fix offered | both region lines deleted |

After section 8 the tab withholds nothing, so these fixes would be offered on the tab inputs and change the string. That is an output this run changes that alters a literal (`maintainer.md`, escalation 2), so it is not only a follow-up. Withholding the five fixes in this run repairs it. This puts nothing in question: SHARED-FIX-003 demands it, the class is rare, and the diagnostics stay. State it once, by the cause, in `shared/code-fixes.md`, with RH7301-006 as an instance. All six rules report on the directive line itself, so one check on the diagnostic's position covers them. Section 8 ("Every rule with a code fix but RH5601") must except them.

**2. Decision 3 is not only about RH7004.** The RH7107 and RH7108 fixes also move inactive region lines, through the same helper (`SyntaxIndentationUtilities.KeepsItsColumn`). Run on:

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

RH7107 today moves both region lines four columns left with the accessor. By decision 3 they keep column 16. RH7108 does the same on an event with `remove` in front of an indented `add`.

The set, from the callers of the shift helpers:

- reached: RH7004, RH7107, RH7108, and the layout-only formatting (section 5);
- not reached: RH7102 and RH7103, run, no fix offered; RH7109 and RH7309, read, same refusal (SHARED-ORDER-008 refuses every conditional directive); RH3005, run, no fix offered; RH3004, read (RH3004-009 withholds for every directive).

Write the exception into SHARED-FIX-007 (*Moved code*) by its cause, not under RH7004.

## Breaking inputs

Failure classes: FC-001, FC-002, FC-003, FC-005, FC-010, FC-013, FC-015, FC-016, FC-020, FC-022, FC-028, FC-046. Run each cell under LF and CRLF; formatter cells twice.

| Input | Existing test |
|---|---|
| Region lines, a tab in the name, in a `@"` string | `RH5601UseTabsCorrectlyFormatterTests.VerifyFormatterFixesTabsInRegionLinesThatArePartOfAStringInAnotherBuild` pins the old output; update it |
| Opening: `@"`, `@$"`, `$@"`, `"""`, `$"""`; other side `"a"` and `/*` | none found for directive lines; `DisabledTextLineEndTests` pins the openings for disabled text |
| Opening in front of the directive, behind it, in another conditional group; other side: only in compiled code, only in a comment, only on a directive's line | none found |
| Directive kinds: `#region` with and without name, `# region`, `#endregion//x`, `#pragma`, `#nullable`, `#define`, nested `#if`/`#elif`/`#else`/`#endif` | other side pinned by `DirectiveLineEndWhitespaceTests.WhitespaceAtTheEndOfEveryInactiveDirectiveIsRemoved` and `DisabledRegionLayoutTests` |
| The branch's own `#elif` and `#else`, and an `#if` nested in a compiled branch, in a file with an opening: still formatted | none found |
| Place on the line: tab in front of `#`, behind `#`, between words, in the name; whitespace at the end; the line break | none found |
| Entry points: whole document; `FormatNodeInDocumentAsync` and the context variant with the opening inside the node, in front of it, behind it; layout-only with the line inside a part and above a part | none found; other side in `ReihitsuFormatterNodeRegionTests` |
| Moved code: RH7004, RH7107, RH7108, with an opening elsewhere; other side without one | none found |
| RH7301, RH7302, RH7303, RH7306, RH7310, RH3201: reported, no fix; Fix All with one diagnostic on a kept line and one in compiled code fixes only the second | none found |
| RH5601, RH5602, RH5604 both sides; the RH5604 fix applied to another line | other side pinned by `VerifyWhitespaceAtTheEndOfAnInactiveDirectiveLineIsDetectedAndFixed` |
| Line-ending count, once the question is answered: the section 4 file; the same with `"a"` | `RH5604…AnalyzerTests` pins the count for disabled text only |
| Cost (FC-046): many inactive directives in one large file, one analyzer run of each of the four rules | none found; the search for the opening must not run once per directive or line |

Cells no input reaches: a directive in an interpolation hole (`$"""` and `$@"`: CS1056, does not compile), and `# Title` or `#foo` in an uncompiled branch (CS1024).

*Trivia in a gap* and *Both sides of a removed token* do not apply: no token is removed and no gap joined. The directive cells of *A directive in the span an ordering fix moves* change only for the accessor fixes above.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Preparation (tabs, line endings), region, cleanup phases | must change |
| Indentation phase | layout-only mode must change; the rest must stay |
| Horizontal spacing, blank lines, line breaks, precheck | must stay; they change no inactive directive line today |
| `Reihitsu.Core` | must change: reported tabs, line-ending rewrite and (by the answer) count, moved lines |
| Analyzers | RH5601, RH5602, RH5604 must change; RH7301, RH7302, RH7303, RH7306, RH7310, RH3201 must stay |
| Code fixes | RH7301, RH7302, RH7303, RH7306, RH7310, RH3201 withheld; RH7004, RH7107, RH7108 moved lines; every formatting fix through the formatter |
| Fix All | must follow each fix |
| Rule pages, `general-notes.md` | must stay |
| CLI, Playground | output follows the formatter; no code of their own |

RH5601, RH5602, RH5604 is the complete list of layout rules with a fix that report such a line: confirmed by the sweep.

## Refuse option

The requested change is the refuse option: the lines are left as written on a cheap check, the opening search FMT-PIPE-043 already has (`LineEndingUtilities.KeepsDisabledText`) plus `SyntaxTriviaUtilities.IsInactiveDirective`. Both helpers exist in `Reihitsu.Core`; no new type is needed. The class is rare (no corpus hit).

Declaring the shape unsupported: not an option, which confirms decision 1. The shape would be the whole document that holds an opening in disabled text and an inactive directive. It would refuse files with an ordinary `@"C:\temp"` next to a region, deletes no existing special case, and contradicts answer 1A, whose example formats the rest of such a file.

Smaller option: none that keeps the answers.

## Output questions

`␍` marks a line that ends in `\r\n`; every other line ends in `\n`.

**1 · Formatter, RH5604 (Code must not contain mixed line endings), and code fixes · do the directive lines the formatter keeps count for the file's line ending?**

Input: five lines outside the string end in `\n`, the six directive lines in it in `\r\n`.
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

Before (`main`, formatter run): the six lines count, so `\r\n` wins and the other five lines are rewritten.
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

After, A (recommended): the six lines do not count; the input is unchanged.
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

After, B: the six lines count, although the formatter never changes them; the output is as before.

| | Before (`main`) | A | B |
|---|---|---|---|
| RH5604 on this file | reports the five `\n` lines | reports nothing | reports the five `\n` lines |
| A line break a code fix writes in this file | `\r\n` | `\n` | `\r\n` |
| The same file with `"a"` in place of the string, so no opening | the directive lines count | as before | as before |

With A, the complete list of line breaks that do not count is: those in string literals, those in uncompiled text of a file with an opening, and those of the directive lines the formatter keeps there.

Why A: you decided earlier that line breaks which always stay as written do not count; that list was called complete before these lines were kept.

The "Before" of RH5604 and of the code fix is read from their requirements, not run, because `apply-fix.sh` rewrites the line endings of its fixtures.

## Internal choices

- Where finding 1 is stated: once in `shared/code-fixes.md` (recommended), or six rule requirements. Six copies drift, and the next rule about directives misses it.
- `FormatNode` looks for the opening in its node only: keep. Its two callers write nothing of its result.
- `documentation/rules/general-notes.md` says a tab in a region's name withholds other fixes, which stops being true on the kept lines. Leave it: rare case, and the advice stays harmless.
- The fixes that refuse a moved span with another line ending (SHARED-FIX-008) also refuse one on a kept directive line. Leave it: they already refuse one inside a literal.
- Entry points: FMT-PIPE-044 makes no phase predict another's result; it reads facts of the input. No prediction found.

## Issue goals

- "Done when": keep.
- "Its cost: RH5601 would still report a tab in such a region name": superseded by answer 3A.
- *Also check*: confirmed by running and covered by 2A.

## Architecture findings

Finding 1: the rule "a fix does not rewrite a line that can be string text in another build" would stand in RH7301-006 alone, while five other fixes make the same decision without it. Stating it once, for the diagnostic's position, removes the class. No other.

## Follow-up candidates

_None._ The candidate in `00-lead.md` (RH7302, RH7303, RH7306, RH7310) becomes part of this run by finding 1, with RH3201 added.
