Role: skeptic
Commit: 5efa390
Verdict: output question

The direction holds: proceed with the draft once the findings under *Findings on the draft* are worked in and the output questions are answered. `→` stands for one tab. "The copy" is a clone of the branch outside the repository in which I added the SHARED-FIX-015 check to `ReihitsuCodeFixProviderBase` and switched off the tab checks of the fixes; nothing of it is in the branch. "main" is this branch's unchanged code. Unless stated otherwise, everything was run with `scripts/apply-fix.sh`, with the same status under LF and CRLF.

## Premise

Real. A user reaches every fix through the IDE or `dotnet format`, and each fix decides on tabs itself: `StatementBracesCodeFixProviderBase` refuses, `TargetAttributePlacementCodeFixProviderBase` counts four columns, `BlankLineCodeFixUtilities` copies, `ConstructPartsCodeFixUtilities`, RH3004, RH5110, and RH7004 refuse, each under its own condition. The maintainer's answers 1A to 4A confirm outcomes 1 to 3 of the issue.

SHARED-FIX-015 has one natural owner, `ReihitsuCodeFixProviderBase.MayOfferFixesAsync`: every provider derives from that class. RH5601's analyzer and its fix use the same two checks, so every tab that withholds a fix can be removed by the RH5601 fix. The exception is a file SHARED-FIX-012 excludes from every fix.

### Findings on the draft

1. **A fix that answers 3A and question 1 newly offer changes the value of a raw string (blocking; escalation 2 if the run does not repair it).** The input class fails on `main` with spaces, too; there, tabs are protected today only by the tab check this run deletes. Input, RH5404:

   ```csharp
   namespace N;

   class E { string _s = """
   →→a
   →→  b
   →→"""; int _y; }
   ```

   `main`: no fix offered. The copy, and `main` itself with two spaces in place of the two tabs:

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

   The value was `a\n  b` and is now `a\nb` (both literals printed by a small program). This breaks SHARED-FIX-003. FMT-PIPE-035 (*A part that cannot keep its lines*) already demands the right output — the string laid out under its opening quotes, as the same class gets inside `namespace N { … }` —, so no output is in question.

   Mechanism: `KeptPartLayout.RecordRawStringLinesLeftOfTarget` compares the column after `LayoutModel.GetColumnAfterRawStringShift`, which is floored at 0, with the column of the target's line; where the target's line starts in column 0, a line that would land left of column 0 never counts as left of it, and the write cuts it off at 0. Comparing the unfloored column in the copy gave the right output for every failing member below.

   Class: a multi-line raw string in a kept part, target's line in column 0, the part moves left by more columns than a content line has in front of it.

   | Axis | Members | Result |
   |---|---|---|
   | Fix | RH5101, RH5102, RH5303, RH5305, RH5308 (statements of a top-level program), RH5404 (type in a file or a file-scoped namespace) | all fail |
   | Fix | RH5304, RH5306, RH5206, RH5107 to RH5109, RH3005 | not measured (same shared layout) |
   | Literal | plain, `$"""`, `"""u8` | all fail (RH5404) |
   | Indentation | tabs in the copy, spaces on `main` | both fail |
   | Content | a line deeper than the closing quotes; the same behind an empty or a whitespace-only line; a tab behind the stripped indentation (`→→→b` loses its tab) | all fail |
   | Boundary | target's line in column 4 (block-scoped namespace); eight columns in front of the content and a move by six | hold |

   A tab counts as one column, so a string indented with two tabs has only two columns and is hit by nearly every move to the left. I recommend the repair in this run, before the tab check goes, with tests in both whitespace forms.

2. **A fix that copies the start of a line writes a tab into the code, and the fix then blocks itself.** The class is wider than `02-spec-author.md`, question 4, names (RH5103, RH7004), and option A changes output that the change doc does not list: on `main`, applying the RH5103 fix to `int i = 0; i++; i--;` corrects both statements; in the copy the first application writes `→    i++; i--;`, and the second diagnostic no longer has a fix. With two diagnostics in a file, RH5402 and RH7004 lose the second fix in the same way. Fix All does too: `DocumentOrderFixAllProvider` registers each fix on the document the previous fix produced (read, not run). The class and the corrected question are question 2 below.

3. **SHARED-FIX-015 contradicts itself for a comment on a directive line.** Its fourth bullet says a tab in the text of a comment MUST NOT withhold a fix, "wherever it stands". RH5601-002 excepts a comment on a directive line, and RH5601 reports the tab in each of these today (run): `#pragma warning disable CS0168 // a→b`, `#endregion // A→B`, `#region A→B`, `#warning a→b`, `#line 1 "a→b.cs"`, `#pragma checksum "a→b.cs" …`. Answer 1A names a tab "inside a directive" as code, so these withhold; the bullet has to say "a tab RH5601 does not report" and nothing else. The change doc's "Any other tab withholds nothing. A tab in a string, a comment, …" and the general-notes text have the same error (question 4). The open thoenissen/Reihitsu#1083 will stop RH5601 from reporting messages and comments there; the withholding then follows by itself, because the requirement points at RH5601.

4. **`sdd/specs/formatter/using-directives.md` still states a fix that keeps tabs.** Lines 689, 697, and 795 (FMT-USING-011) say the RH7201 to RH7207 fixes keep a tab in front of a using directive, with an example of a tab-indented namespace. No fix is offered there any more, and the phase itself never sees a tab. `RH7203…AnalyzerTests` pins it (around line 3084). The draft misses all three lines.

5. **FMT-PIPE-035, wording.** The paragraph that replaces the old one keeps the sentence "It specifies the outcome only for the targets …", whose "It" now refers to "Such a tab"; it has to read "This requirement".

6. **Cost (FC-046).** Reusing RH5601's check per tab (`FindToken` plus `FindTrivia`) is quadratic in the trivia of one token. A class with 20,000 lines `//→x→y` in front of one member: RH5103 took 46 s in the copy and 21 s on `main`; the same file without tabs 21 s in both. The verdict is also computed again for every fix of a document-order Fix All, because each fix makes a new tree. The size is extreme, so this is a matrix cell to test, not a blocker.

## Mechanism and candidates

_N/A_ for the issue (behavior change). For the class of finding 2: a fix writes a line whose first whitespace is a copy of the whitespace at the start of a line of the text, and that line begins inside a comment or a string, where RH5601 does not report the tab; the copy is code, where RH5601 does. Candidates come from the callers of `FormattingTextAnalysisUtilities.GetLeadingWhitespace` and RH7004's private `GetIndentation`; see *Breaking inputs*.

## Breaking inputs

Classes that reach the change: FC-001, FC-003, FC-006, FC-007, FC-008, FC-015, FC-022, FC-020, FC-046. Matrices that apply: *Cost on the analyzer path*, *Trivia in a gap* (tab next to each member). The new check itself needs no parent matrix, because it asks the whole document.

**The new requirement**

| Input | Expected | Existing test |
|---|---|---|
| Tab in indentation, between tokens, at the end of a line, on a blank line, between the tokens of a directive, in an interpolation hole; elsewhere than the fixed line | no fix | none found |
| Tab in a region name, a `#warning` message, a comment on a directive line, a string of `#line` | no fix while RH5601 reports it | none found |
| Tab only in each literal kind, `//`, `/* */`, `/** */`, a later `///` line, disabled text | fix | partly: the RH3004, RH3005, and RH5110 tab tests |
| RH5601 off by pragma and by configuration; `[SuppressMessage]` | no fix | none found |
| RH5601's own fix, also in a file full of tabs | fix | RH5601 tests |
| Fix All of each provider kind: batch, document order, `CreateFixAllProvider`, casing, RH2001 solution-scoped; one file with and one without a tab | only the clean file's diagnostics corrected | none found |
| Rename from a clean file into a file with tabs, and the reverse | fix; no fix | none found |
| Two applications in a row where the first could write a tab | question 2 | none found |
| 20,000 comment lines with tabs in front of one token | time as on `main` | none found |

**Tests that change from a fix to none** (examples): `MovedStatementKeepsTabAndSpacesOfOpeningLineAndAddsFourSpaces` (RH5002), `TabIndentedBlockChainFixAllKeepsTabOfOpeningBraceLineAndAddsFourSpaces` (RH5103), `FixSeparatesAMethodWithTheTabThatIndentsTheLineWhereTheChainStarts` (RH3202), `VerifyFixOfChainBehindTabsCountsEachTabAsOneColumn` (RH5112), `FixKeepsATabBetweenTwoTokensOfAnArgumentOnOneLine` (RH5102), the RH5110 `VerifyATab…` tests, and the RH7203 test of finding 4.

**Class of finding 2** — every line-start copy, each run on both sides:

| Fix | Input | Tab written into code |
|---|---|---|
| RH5103; also behind the end of a raw string (`→→""" + F(() => {`) | `→b" + F(() => {` / `int i = 0; i++; i--;` | yes |
| RH5002, and by the shared helper the other statement blank-line fixes and RH3208 (not run) | `→*/ { a++; if (a > 0) { }` | yes |
| RH5011 | `→*/ { while (a > 0) { break; a++; }` | yes |
| RH5402 | `→*/ if (a > 0) {` | yes |
| RH5506, and by the shared base the other fixes that split an attribute list | `→*/ [A, B]` | yes |
| RH5410, and by the shared helper RH5409 and RH5411 (not run) | `→*/ int[] _x = {` / `1` / `, };` | yes |
| RH8303 | a `///` comment behind `int _x;`, its member behind `→*/` | yes |
| RH7004 | `→*/ using var s = …;` | withheld on `main`; yes once its tab check goes |
| RH5114, RH5104, RH5505, RH5412 | the same shape | no: they do not copy that line |
| The fixes that separate members (SHARED-FIX-007, *Shared line*) | — | no: the line has to begin with a member |

RH8401 (`/// a` / `→→/// b` becomes `//` lines) and RH8107 (deletes the first `///` line) make a tab of a later `///` line code without writing one. Their output is as today, and thoenissen/Reihitsu#1444 will make RH5601 report that tab from the start, so they need nothing here.

**Class of finding 1** — the table there. Existing tests: `FixLaysOutARawStringLiteralArgumentWhoseLinesWouldMoveLeftOfTheListAsTheFormatterDoes` (RH5102) and its RH5109 counterpart cover a move left of a target; none was found for a target in column 0.

**Checked and correct in the copy:** raw strings with a whitespace-only line shorter than the stripped indentation, a tab behind that indentation, and a nested raw string (RH5102, RH5110, RH3004, RH7004); a tab-indented `/** */` comment above a member (RH5404, same as `main`).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzers | Must stay. RH5601 may read a shared owner of "a tab it reports"; what it reports stays |
| Code fixes | Must change: the base class; the tab decisions in `ConstructPartsCodeFixUtilities`, RH3004, RH5110, RH7004, the attribute placement base; the brace fixes' comment |
| Fix All | Must change with the base; the casing Fix All needs its own call for the diagnostic's document (answer 4A) |
| `Reihitsu.Core` | Must change: the two `HoldsTab…` checks and `HoldsTabInFrontOfMovingLineAbove` go; `RawStringLiteralUtilities.HasTabInLeadingWhitespace` must stay (RH5202, formatter) |
| Formatter | Must change only for finding 1. Whole-document and CLI output stay |
| Rule docs | `general-notes.md` (question 4); no rule page |
| Tests | Must change |

## Refuse option

The issue is itself a refusal, and the cheapest one: one check in the base class replaces the per-fix conditions. Its cost is in answers 1A and 2A.

- **Finding 1.** Refusing means keeping the tab check, which leaves `main`'s damage with spaces. The repair is one comparison, with no new type or mechanism.
- **Finding 2.** Refusing (option C of question 2) needs "the copied line begins inside a comment or a string and holds a tab" in each of the seven fix families. Writing one space per tab needs one line in `GetLeadingWhitespace`, which all of them but RH7004 call, and RH7004's private copy replaced by that call. The class is rare.
- **Declaring a shape unsupported.** No option here: none of the fixes of finding 2 formats the copied line through the formatter, so SHARED-FIX-010 would not withhold them, and the declaration would delete none of these cases. The same holds for the nested raw string of RH5202-008.

Simpler options: _None._

## Output questions

These replace or amend the questions of `02-spec-author.md`; its question 2 (RH5202) stays as written. I checked its *Before*. That question needs one sentence more: its recommendation A departs from answer 3A as worded ("for every fix that withholds itself for such a tab today").

**1 · replaces question 1 of `02-spec-author.md` · RH5404 · Element must not be on a single line — a tab in front of a later line of a `///` comment**

Input, *Before*, *After* A and B: as in `02-spec-author.md`, question 1, first case.

The same option decides RH7004 (Using declarations should not be used) and RH3004 (Use lambda syntax) for `→→→/// y` inside the moved statements: none before; under A offered, and the line moves and keeps its tabs. The list is complete for the kind of tab: a later line of a `///` comment, in every fix that withholds itself for it today.

To add to the question: an open issue, thoenissen/Reihitsu#1444 (milestone 1.11.0), proposes that RH5601 reports exactly this tab. If it is carried out, no fix is offered here from then on, under A and B alike.

Recommendation: A, because until then it needs no tab check in any fix.

Already decided, so not to be asked: the other rows of that question — a later line of a `/* */` comment, disabled text, and `/*→*/ {`. The tab stays exactly as written there, and the reason of answer 3A ("the tab is the author's text") gives only one output, "offered". The lead can record them as an answered pattern. The `///` case is different, because the fix rewrites the tab.

**2 · replaces question 4 of `02-spec-author.md` · every fix that starts a new line with a copy of another line's indentation — that line begins inside a comment or a string, behind a tab**

Input, RH5103 (Code must not contain multiple statements on one line), with two diagnostics:

```csharp
    string _s = @"a
→b" + F(() => {
        int i = 0; i++; i--;
    });
```

Before (`main`): both are corrected:

```csharp
    string _s = @"a
→b" + F(() => {
        int i = 0;
→    i++;
→    i--;
    });
```

After, A: the first fix writes a tab into the code, so the second is no longer offered, one by one or with Fix All, until RH5601's fix has run:

```csharp
    string _s = @"a
→b" + F(() => {
        int i = 0;
→    i++; i--;
    });
```

After, B (recommended): both are corrected, and the copied tab is written as one space:

```csharp
    string _s = @"a
→b" + F(() => {
        int i = 0;
     i++;
     i--;
    });
```

After, C: no fix offered for such a line.

The other fixes, with a line that begins with `→*/` behind a `/* a` line:

| Input | Before (`main`) | A | B | C |
|---|---|---|---|---|
| RH7004 (Using declarations should not be used), `→*/ using var s = new MemoryStream();` | none | offered; `→{` and `→}` | offered; ` {` and ` }`, one space | none |
| RH5402 (Braces for multi-line statements must not share line), `→*/ if (a > 0) {` | offered; `→{` | as today | ` {` | none |
| RH5506 (Class attribute lists must use one attribute per list), `→*/ [A, B]` | offered; `→[B]` | as today | ` [B]` | none |
| RH5002 (If statements should be preceded by a blank line) and RH5011 (break-Statement should be followed by a blank line), a list that opens on `→*/ {` | offered; `→    if` | as today | five spaces, `if` | none |
| RH5410 (Final array initializer items must not have trailing commas), RH8303 (Element documentation header must be preceded by blank line) | offered; `→};`, `→/// <summary>` | as today | ` };`, ` /// <summary>` | none |

The rows are examples; the option covers every fix that copies the start of such a line. The other side of the boundary: with a space in place of the tab, every fix gives the output of B today, under all three options.

Why B: a fix never writes a tab and never blocks the next fix, the tab counts as one column as everywhere else in this change, and it is one line in a shared helper. This corrects `02-spec-author.md`: B with one space per tab needs no tab check in the fixes. Its four-space variant would treat this tab differently from every other unreported tab.

Requirements: SHARED-STMT-007, SHARED-ATTR-017, RH7004-007, and the change doc's section 7. Option A needs a new entry in the change doc for the lost second fix.

**3 · amends question 3 of `02-spec-author.md` · RH5110 — a tab-indented raw string elsewhere in the type**

Add to the question how far A reaches: the fix rewrites the indentation of every tab-indented multi-line raw string anywhere in the type, however far from the constraint. The options and the recommendation A stay: the value is kept, and RH5202 (Raw string literals should be formatted correctly) reports a string that is not under its opening quotes anyway.

**4 · replaces question 5 of `02-spec-author.md` · general notes of the rule documentation — a section about tabs**

Before (`main`): the page does not say why no fix is offered in a file with tabs.

After, A: the text of `02-spec-author.md`.

After, B (recommended):

```text
While a file contains a tab character in its code, no code fix is offered in it, except the one of RH5601, which replaces the tabs with spaces. Apply that fix to the whole file first; the other code fixes are then offered. This also applies when RH5601 is turned off: turn it on, or replace the tabs another way. A tab inside a string or a comment does not matter, except on the line of a preprocessor directive such as `#region` or `#pragma`.
```

After, C: the page stays as it is.

Why B: A tells a user with RH5601 turned off to apply a fix that is not offered to them, and says a tab in a comment does not matter, which is wrong for `#endregion // A→B`.

## Internal choices

- **Which tab code to delete.** Delete the decisions about tabs: `HoldsTabInFrontOfMovingLine`, `HoldsTabInFrontOfWrappedMovingLine`, `HoldsTabInFrontOfMovingLineAbove`, `HoldsTabInFrontOfALineOfAPart`, `HoldsTabOnFirstLineOfAPartThatSpansLines`, RH7004's check, and the four-column count of the attribute placement base. Leave the plain skips over `' '` and `'\t'` (RH3201, RH5104, RH5011, RH5103, the brace and trailing-comma fixes) as they are: they decide nothing, no output depends on them, and `squad/deferred/horizontal-whitespace-skip-copies.md` holds their cleanup. Alternative: narrow each to a space, a wider diff without an effect.
- **How the check finds a tab** (finding 6). Walk the tokens and trivia once and stop at the first reported tab, instead of asking `FindTrivia` per tab. Whatever is chosen, the definition stays the one RH5601 uses.

## Issue goals

- *"The change deletes the tab handling in every fix: about 19 files."* Change it: most of those places only skip whitespace, and the check of RH5202-008 stays if its question is answered A. The goal is that no fix decides about a tab in the code. No visible change.
- *"A document whose only tab is inside a verbatim string or a comment keeps all its fixes."* Holds, apart from RH5202-008 and a comment on a directive line. The second follows answer 1A.
- *"An open issue asks …; this rule answers that case with 'offered'."* Holds for damage-free output only after finding 1.

## Architecture findings

- **Two owners of "the whitespace a line starts with".** RH7004's private `GetIndentation` copies `FormattingTextAnalysisUtilities.GetLeadingWhitespace`. Under option B of question 2 the copy would keep writing tabs. Recommendation: remove it in this run.
- **"A tab RH5601 reports"** has two statements today (analyzer and fix) and would get a third. Already decided in `00-lead.md`, row 1; I agree.
- Finding 1 is not structural: the floor has one owner, and one caller reads the floored value where it needs the unfloored one.

## Follow-up candidates

- **RH7501 · Break statements should not be inside explicit switch case blocks — a comment in front of the block's closing brace.** Found on `main`, without tabs. The fix copies everything in front of the brace as if it were indentation:

  ```csharp
              case 1:
                  {
                      a++;
                      break;
                  /* a
   */ }
  ```

  becomes a section whose moved statement reads ` */ break;`, which does not compile (`apply-fix.sh`: `invalid-result`). With `/* a */ }` the comment is duplicated: `/* a */ break;`. After, A (recommended): no fix offered; B: the `break` takes the brace's indentation without the comment. Damages user code: yes, both forms. No corpus hit. No existing issue found under RH7501. Outside this run: RH7501's fix is not changed by it.
- **Finding 1, if the lead does not take it into the run.** Damages user code: yes, also with spaces on `main`. The corpus was not searched for it.
- For the lead's information, not new candidates: the RH5601 fix changes the file name in `#line 1 "a→b.cs"` and `#pragma checksum "a→b.cs"` (run on `main`). The title of the open thoenissen/Reihitsu#1083 covers it ("leave other directive text and comments alone").

Nothing in the prompt suggested a fix, a cause, or a verdict.
