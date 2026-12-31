Role: skeptic
Commit: 784a31c (code as on `main` at 27e63c0)
Verdict: output question

The change is worth making as drafted. Four output cases are open besides 10 to 13 of `02-spec-author.md` (14 to 17 below), question 11 lacks its most common shape, and the text of SHARED-HEADER-001 already decides three open questions against the recommendations.

The prompt carried no intended fix or hoped-for verdict.

## Premise

Real, and reached by the CLI on whole documents. `scripts/format.sh --force` today:

- `using System;` / `[assembly: CLSCompliant(true)]` / `class C;` — a blank line behind the using directive, none behind the list.
- `extern alias X;` / `using System;` / `class C;` — none behind the extern alias directive.
- `[assembly: System.CLSCompliant(true)]` / `#region R` / `class C;` / `#endregion // R` — already separated today, by the region blank lines.

The existing tests `TypeBehindAFileAttributeListGetsNoBlankLineAroundADirective` and `ExternAliasBehindHeadIsSeparated` pin today's output, so it is a behavior change, not a bug. The maintainer's nine answers confirm the goal.

**The central claim of the draft holds.** It says that the blank lines the rule asks for are those the formatter writes. I wrote the places SHARED-HEADER-001 names as a model outside the repository, with 10A, and compared it with the formatter for the two elements it separates today, `using System;` and `namespace N;`. The gaps were every sequence of up to three of: a comment, a documentation comment, `#pragma warning disable`, `#pragma warning restore`, an inactive group, an active empty group, `#region`, `#endregion`, a blank line (1,456 gaps). A second set put nine kinds of comment behind `using System;` on its line, in front of ten gaps and three kinds of next element (270 files).

- No blank line of the modeled fix is one the formatter does not write, and formatting the modeled fix result gives the same text as formatting the input, in all 1,456 gaps. So formatted code is not reported for a place the draft names.
- The formatter writes more than the modeled fix only in gaps that hold a region directive (questions 11 and 14).
- A second formatting pass changes nothing in either set.
- The new formatter gaps and the four rules are not built, so nothing here shows them directly.

**Other fixes.** The claim that no existing fix changes holds: no call of a formatter entry point in `Reihitsu.Analyzer.CodeFixes` passes a compilation unit or a namespace. RH7201 and RH7207 keep the blank line behind an extern alias directive and behind the head of a file-scoped namespace when they reorder the block (`scripts/apply-fix.sh`, LF and CRLF), so they do not create the new diagnostics there.

**Stale spec examples.** I scanned every C# block of the formatter specs for an extern alias directive or a file attribute list directly above another element. No formatter output is left without the new blank line.

## Mechanism and candidates

_N/A._

## Breaking inputs

Dispatch: `BlankLineMemberSpacingRewriter.VisitCompilationUnit`, `VisitNamespaceDeclaration`, and `VisitFileScopedNamespaceDeclaration`; the placement is `BlankLineEditor`. The elements are the lists `Externs`, `Usings`, `AttributeLists`, and `Members` of the first, and `Externs`, `Usings`, `Members` of the two namespace types (`BaseNamespaceDeclarationSyntax`).

Failure classes that can reach the change: FC-001, FC-002, FC-003, FC-005, FC-007, FC-008, FC-010, FC-013, FC-015, FC-019, FC-020, FC-021, FC-026, FC-027, FC-031, FC-044, FC-046. FC-014 does not: each rule has a formatter counterpart.

**Element × next element** (every cell that the grammar allows):

| Element | Next element | Existing formatter test |
|---|---|---|
| last extern alias | using, file attribute list, type, namespace, top-level statement; in a compilation unit, a namespace with a body, a file-scoped namespace (there: using, member) | none found; `ExternAliasBehindHeadIsSeparated` pins the opposite and changes |
| last using | file attribute list, type, namespace, top-level statement, in the three scopes | `HeaderBlankLineTests` |
| last file attribute list | type, namespace of both forms, delegate, top-level statement, a member with its own list | none found |
| head of a file-scoped namespace | extern alias, using, member | `HeaderBlankLineTests` |
| any | end of the file; `}` of a namespace | `HeaderBlankLineTests` for using only |

**Picking the last element**: one, two, and three directives or lists per block, and the same directive written twice. None found for the new gaps.

**Trivia in a gap** (LF and CRLF, per new gap and per rule): none; `// c`, `/* c */`, `/** c */`, `/// c` on the element's line and on a line of its own; `/* g */` glued in front of the next element; `#pragma warning disable` and `restore`; an inactive and an active group; `#region`; `#endregion`. For the gaps of today, `HeaderGapDirectiveBlankLineTests` and `SwitchingAndRestoringDirectiveBlankLineTests` pin the directives; for the new gaps, only `TypeBehindAFileAttributeListGetsNoBlankLineAroundADirective` exists, which pins today's output and changes.

Further candidates, each with none found unless named:

1. The last directive inside an active branch, so the gap starts with `#endif`, `#else`, or `#elif`. The formatter gives, for each, the blank line behind the `#endif`:
   ```csharp
   #if NEVER
   using System.Text;
   #else
   using System;
   #endif
   class C;
   ```
2. The next element inside an active group: `using System;` / `#if !NEVER` / `class C;` / `#endif` gets the blank line in front of the `#if`.
3. A comment that spans lines behind the element, followed by another comment on its last line; the formatter puts the blank line below both:
   ```csharp
   using System; /* a
   b */ // c
   class C;
   ```
4. A comment that spans lines on a line of its own with the code glued to it. The formatter refuses the file; SHARED-HEADER-001 reports it and SHARED-HEADER-004 offers the fix. RH5030 does the same for this shape (run):
   ```csharp
   using System;
   /* a
   b */ class C;
   ```
5. A `///` comment behind the element whose text continues on the next lines, in the documentation modes `Parse` and `None`: `using System; /// a` / `/// b` / (blank) / `[assembly: CLSCompliant(true)]`. In `None`, each line is a comment of its own, and `/// b` starts a line, so with 10A a rule that reads the gap line by line reports it only in `None`. SHARED-COMMENT-013 forbids the difference; `CommentLineUtilities.CountLeadingTriviaOnPreviousLine` owns that decision.
6. A `///` comment behind the element that documents nothing because an ordinary comment stands between it and the documentation: `using System; /// n` / `// c` / `/// <summary>` … / `class C;`. The formatter keeps it on the line and writes the blank line below it, so the fix is offered.
7. `using System; /** n */` / `/// <summary>` … / `class C;`: both document the class, so the fix is withheld.
8. Two diagnostics in directly adjacent gaps, and one per namespace, under Fix All; a gap with two missing blank lines under Fix All.
9. A block that the using phase reorders, with comments behind the directives, and an extern alias directive in front of it. Two formatting passes.
10. A header with several hundred directives, and namespaces nested deeply (FC-046).
11. A syntax error elsewhere in the file (question 15 shows it).

Tests whose expected output changes besides these two: the formatter tests of RH5114, RH5119, and RH5501 to RH5504, `HeaderElementLineStartTests`, `AttributeListStructuralFinalOutputTests`, and the using-directive tests that hold an extern alias directive.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, blank-line phase | must change: two new gaps in the three visitors |
| Other formatter phases, node-level entry points | must stay; no phase and no entry point predicts the new blank lines |
| Analyzer | must change: RH5050 to RH5053 |
| Code fixes, Fix All | must change: four new fixes; every existing fix must stay |
| `Reihitsu.Core` | must change: see *Architecture findings* |
| RH5020, RH5031, RH5032, RH8303, RH5114, RH5119, RH5501 to RH5504 | must stay |
| Rule pages | four new; see question 17 for four existing ones |
| CLI, Playground | output follows the formatter; code not involved |
| Resource files, `.editorconfig`, `Reihitsu.sln` | must change: entries of the new rules |

## Refuse option

- **Withhold the fix, or do not report, where the gap holds a directive.** It saves the shared owner below. It was refused in answer 7, and conditional using directives are not rare. Not recommended.
- **Leave the new gaps as written where they hold a directive.** It saves nothing in the formatter, because the placement for the using block already exists and serves both gaps unchanged. Not recommended.
- **Already refused locally:** documentation behind the element (SHARED-HEADER-005), a cheap check. Rare.
- **Declaring a shape unsupported:** no candidate. Code behind the last line of a comment that spans lines is already declared, which covers question 12. Documentation behind a header element would delete nothing in the formatter: FMT-DOC-001 moves such a comment behind every other token as well.
- **11B costs more than 11A:** the fix would also decide the blank line below a region directive, which has two owners today (`squad/deferred/region-blank-line-below-two-owners.md`).

## Output questions

**Questions 10 to 13 of `02-spec-author.md`.** I support each recommendation, with these additions.

- **10:** answer 6 (the region input) and answer 7 (input 2) already report an element whose only blank line stands below the line next to it; 10B would treat a comment differently from both. The draft itself reports a comment directly below the element without a blank line above it when a directive follows in the gap.
- **11:** its inputs show only `#region`. The common shape is a region around the using directives, so it belongs in the question as the neighbour. Before: RH5031 on the `#endregion` of input 4, RH5032 on that of input 5 (run).

  Input 4:
  ```csharp
  #region Usings

  using System;
  #endregion // Usings

  class C;
  ```
  Input 5:
  ```csharp
  #region Usings

  using System;

  #endregion // Usings
  class C;
  ```
  With 11A, `using System;` is reported in input 4 (as in answer 6; its fix writes the blank line above the `#endregion`) and not in input 5. With 11B, it is reported in both.
- **12:** RH5030 behaves as 12A says: it reports the shape and offers no fix (run).
- **13:** it lists two shapes of one cause; question 15 asks about the others.

**14 · RH5050 to RH5053 · a region directive below directives that stay with the element**

Input 1:
```csharp
using System;
#if NEVER
using System.Text;
#endif
#region R

class C;

#endregion // R
```
Input 2:
```csharp
using System;
#pragma warning restore CS0105
#region R

class C;

#endregion // R
```

Before (`main`): RH5031 (Region directives should be preceded by a blank line) reports `#region R`. The formatter writes the blank line above it.

After, A (recommended): `using System;` is reported as well, and the fix gives the formatter's output.
```csharp
using System;
#if NEVER
using System.Text;
#endif

#region R

class C;

#endregion // R
```
```csharp
using System;
#pragma warning restore CS0105

#region R

class C;

#endregion // R
```

After, B: only RH5031 reports.

The neighbours are the same in both: a `#region` directly below `using System;` is reported (answer 6), and so is `class C;` or a comment directly below the `#endif` or the restoring directive (answers 7 and 9). `#endregion` counts like `#region`.

Why A: the group and the restoring directive stay with the block, so the blank line behind the block is missing exactly as in these neighbours, and the result does not depend on RH5031 being turned on.

**15 · RH5050 to RH5053 · a syntax error behind the element or inside it**

Input 1, an extern alias directive in the wrong place, which the parser skips:
```csharp
using System;
extern alias X;
class C;
```
Input 2:
```csharp
using System;
}
class C;
```
Input 3:
```csharp
using System;
#endregion
class C;
```
Input 4:
```csharp
using ;
class C;
```
Input 5, the neighbour with an error elsewhere:
```csharp
using System;
class C
{
    int x
}
```

Before (`main`): the compiler reports the errors; no rule reports the gap. The formatter leaves all five unchanged.

After, A (recommended): inputs 1 to 4 are not reported, and neither is any other element with a syntax error in it or between it and the next element; that covers both inputs of question 13, a `[assembly: ]`, and an active `#error` in the gap. In input 5, `using System;` is reported, and its fix is offered.

After, B: `using System;` and `using ;` are reported in all five inputs, each with the fix; only the two shapes of question 13 are not.

Why A: it is the reason of question 13: the compiler already reports the error, what follows the element is not what the author will end up with, and the element is reported once the error is gone.

**16 · RH5050 to RH5053 · documentation of the next declaration on the element's line, with a blank line below it**

Input 1:
```csharp
using System; /// <summary>C</summary>

class C;
```
Input 2:
```csharp
using System; /// <summary>C</summary>
#pragma warning restore CS0105

class C;
```

Before (`main`): RH8303 (Element documentation header must be preceded by blank line) reports the comment. The formatter moves the comment below a blank line.

After, A (recommended): only RH8303 reports; the blank line in the gap counts.

After, B: `using System;` is reported as well, and no fix is offered.

The neighbour without the blank line is reported by both, without a fix.

Why A: the only thing wrong is the place of the comment, which RH8303 reports, and its fix gives the formatter's blank line above the comment.

**17 · Rule pages of RH5502, RH5504, RH6011, and RH6012 · examples without the blank line**

These four pages show, in both example blocks, code the new rules report. The list is complete apart from RH5501 and RH5503.

Before (`main`), RH5502, *Correction*:
```csharp
[assembly: First]
[assembly: Second]
internal class Example;
```
RH6011, *Correction*:
```csharp
using System.Collections.Generic;
internal class TestClass
{
    void Method()
    {
        _ = new List<int>();
    }
}
```

After, A (recommended): the blank line is added to the *Violation* and the *Correction* block of the four pages.
```csharp
[assembly: First]
[assembly: Second]

internal class Example;
```
```csharp
using System.Collections.Generic;

internal class TestClass
{
    void Method()
    {
        _ = new List<int>();
    }
}
```

After, B: the pages stay as they are.

RH5501 and RH5503 stay in both: their *Correction* is what their own fix writes for a list and a class on one line.

Why A: a reader who copies the corrected example should not get the next warning.

## Internal choices

- **The draft decides open questions, against its own handover.** `02-spec-author.md` says the spec decides none of questions 10 to 13. SHARED-HEADER-001 as written gives 10B ("missing when the gap holds none"), 12B (it requires a line break outside any comment), 13A for `using System`, 13B for `extern X;` (its `;` stands in the text), and 11A. The text needs a change with every answer that follows the recommendation of 10, 12, and 13. Recommended: amend after the batch, before the tests.
- **"When the formatter inserts no blank line into the gap" is too wide as an exemption.** Read literally, it exempts every gap of a file the formatter refuses or leaves unchanged: a syntax error elsewhere (question 15, input 5) or an unsupported shape anywhere. SHARED-DIAG-010 says that a refused shape is not one the formatter keeps. Recommended: state the exemption by the gap as written, that is, no place named by the two bullets misses its blank line.
- **The region clause is stated as one place, not by its cause.** "Directly below the element's line" leaves out the region directive below an `#endif` or a restoring directive (question 14). The cause, in the terms of FMT-BLANK-026: a region directive directly below a line that ends what stands above it. With 14A, that sentence replaces the clause.
- **The other boundaries are stated by their cause:** FMT-BLANK-026's extension to "a block of the header", SHARED-HEADER-002, SHARED-HEADER-005. The list of restoring directives is complete and unchanged.
- **The fix edits text and does not call the formatter.** The formatter returns a file with a syntax error unchanged, so a fix through it would be withheld or change nothing there. Recommended: insert the line breaks directly.

## Issue goals

- "Formatter output is not reported": kept; holds for every gap run above.
- The rules "where they are missing", the specs, tests, and pages: kept.
- Nothing to drop.

## Architecture findings

**The placement of the blank lines in a header gap has one owner, which the new rules cannot reach.** `BlankLineEditor` in `Reihitsu.Formatter` decides the separation points (`ReadGapLines`, `FindLinesMissingBlankLine`, `EndsWhatStandsAbove`, `IsCommentOrIf`, `IsRestoringDirective`, `IsNonConditionalDirective`, `FindLastEndIfLineIndex`, `FindFirstWholeGroupLineIndex`; about 230 lines with comments). It is `internal`, and `Reihitsu.Analyzer` references only `Reihitsu.Core`. Answer 7 makes the four analyzers and their fixes need the same decision, so a rule would hold a private copy or a prediction of a formatter phase (FC-015, FC-044). No helper in `Reihitsu.Core` makes this decision today: `TokenGapAnalysis` counts blank lines, `RegionDirectiveBlankLineUtilities` owns only the region sides, and `ConditionalGroupUnitUtilities` finds directives. The formatter reads trivia after its earlier phases, the rules read them as parsed, so an owner both use has to respect candidate 5. The class is common code, so refusing it is not enough. The decision itself does not change.

## Follow-up candidates

_None._ `using System; class C;`, which no rule reports, stays in the deferred register (`member-behind-header-element-rule.md`); answer 8 leaves it there.
