Role: skeptic
Commit: c685db2f
Verdict: proceed

One finding needs the lead's decision before the tests (*Internal choices*, 1), and the change doc misses one direction of the RH3201 change (*Breaking inputs*, 2). No output question.

"Main" below is this branch's production code, which equals `main`. "Clone" is a scratch clone outside the repository in which `DocumentingCommentUtilities.IsMultiLineDocumentationText` also refuses text that starts with `/***` (one more condition, nothing else). It only measures the effect; it is not a source of expected values.

## Premise

Real, and reached by an ordinary caller: an analyzer in the editor (mode `Parse`) or in a build (`None`), and the RH3201, RH7501, and empty-type fixes. The issue is wrong on one point, as the spec author found: the text decides in every mode, not only when documentation comments are not parsed.

The compiler's reading was checked with `csc -doc`, not only with the parser:

| In front of a public field | Documentation in the XML file |
|---|---|
| `/// A`, `/*** T ***/` | `A` |
| `/// A`, `/*** T ***/`, `/// B` | `B`; CS1587 on `A` |
| `/*** <summary>T</summary> ***/` | none; CS1591 |

This confirms the new text of SHARED-COMMENT-001: such a comment documents nothing, does not detach the documentation in front of it from the declaration, and detaches an earlier documentation comment from a later one.

## Mechanism and candidates

`IsMultiLineDocumentationText` takes every `MultiLineCommentTrivia` whose text starts with `/**`, except `/**/`, for documentation, although the compiler never does so when a `*` follows.

Readers of that helper, from `rg` over `src/`: `CommentPositionAnalyzerBase` (RH5033, RH5034, RH5036, RH5037, RH5040 to RH5042, RH5045, RH5049, and through `CommentRegionAnalyzerBase` the region rules), RH5048, `CommentBlockLines` (RH3201), the RH7501 fix, the empty-type fix base, and `CommentTouchUtilities`, which already excludes `/***`. The formatter reads the trivia kind.

Settled by running `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF, mode `Parse`:

- **Every gap between two tokens** of a class that holds each construct of RH5033 to RH5049 (177 gaps, 7 comment blocks per gap: on one line, on its own line, on several lines, with `///` and empty comments around it), for RH3201, RH5033 to RH5049, RH5104, and RH6025. Main and clone differ only for RH3201 and RH5034. In the clone, `/*** T ***/` gives the same diagnostics at the same positions as an ordinary comment of the same length for all 20 rules.
- **Every sequence of 2 to 5 lines** of `///`, `/** */`, `//`, `// o`, `/*** T ***/` in front of a member that holds a `/***`, for RH3201 and RH5034: the clone gives the same diagnostics as with an ordinary comment in its place.
- **56 fixtures for RH7501 and 56 for RH5412** with the fix: the clone gives the same result, or withholds the fix, exactly as for an ordinary comment. No non-converged, invalid, or drifting result.

So the list of affected rules in the change doc is complete. The full core, formatter, and analyzer test projects ran against the clone (1151, 14292, and 20939 passed): the only failures are the 4 rows of `NoCodeFixWhenADelimitedCommentThatStartsWithThreeStarsStandsAtTheBreak`.

The three cases the lead read as decided (rows 2 to 4 of *Decisions taken*) hold. Row 4 follows from unchanged RH3201-002 and from the compiler: the first row of the table above shows that the `///` in front of the `/***` documents the member.

## Breaking inputs

Failure classes that reach the change: FC-003 (both sides of the boundary: `/** x */` and `/**/` next to `/***`), FC-015, FC-016, FC-019, FC-021, FC-031 (summaries), FC-007 (row 6).

1. **The RH3201 fix hands a detached comment to the member — newly reached.** Input:

   ```csharp
   class C
   {
       /// <summary>A</summary>
       //
       /// <summary>B</summary>
       // o
       /*** T ***/
       int _a;
   }
   ```

   Main: `no-diagnostic`. Clone, `scripts/apply-fix.sh RH3201`: `fixed (1 action(s), 1 iteration(s))`; the `//` is removed. By `csc -doc` on a public field, the member's documentation is `B` before the fix and `A` and `B` after it, which SHARED-FIX-003 forbids (*change which declarations a documentation comment documents*). With `/* T */` in the place of the `/***` comment, the fix does this on main today. Members: any documentation comment, one or more empty comments, a documentation comment, then an ordinary comment and a `/***` comment, with `///` and `/** */` alike. Without the ordinary comment in front of the `/***`, the empty comment is reported on main already, with the same defect; that is the deferred entry `rh3201-fix-joins-detached-doc-comment.md`. Decision: *Internal choices*, 1.
2. **RH3201 goes silent in front of a comment that a `/***` detaches — missing in the change doc.** Input:

   ```csharp
   class C
   {
       // o
       //
       /// <summary>A</summary>
       /*** T ***/
       /// <summary>B</summary>
       int _a;
   }
   ```

   Main: the `//` is reported. Clone: `no-diagnostic`. The same holds for `/// A`, `//`, `/*** T ***/`, `/// B`. It follows answer 2A and SHARED-COMMENT-001: `/// A` documents nothing (table above), so the empty comment is a paragraph break between two remarks. The change doc must list every visible change (`sdd/README.md`), so the case belongs there, and into `Decisions taken`.

Candidate inputs for the tests, in the modes `Parse` and `None`:

| # | Input | Expected | Existing test |
|---|---|---|---|
| 1 | The examples the diff adds, for each requirement it names | as the examples state | none found; RH7501: the test named above, whose expected result changes |
| 2 | RH3201: input 2 above, both shapes | not reported | none found |
| 3 | RH3201: input 1 above | by the lead's decision | none found |
| 4 | RH5034: `/// A`, `/*** T ***/`, `/// B`, declaration | none reported | none found |
| 5 | RH5034 and RH7501 with `/***/` and `/****/` | ordinary comment | none found (RH6025 and the formatter's spacing cover their own surface) |
| 6 | RH5104, then RH5034: `void N() { } /*** second ***/` below a `///` comment | the RH5104 fix puts the comment between the two, unchanged; RH5034 now reports it there, as it does for `/* */` on main | the RH5104 result without documentation: `CommentsThatStartWithThreeStarsAreReportedAndMoved`; no new test needed |
| 7 | RH7501: `/*** x ***/` in front of the `break` on its line, inside the statement, behind the token in front of the `break` | fix offered | none found |
| 8 | RH7501: a `/***` comment on several lines above, in front of, behind, or inside the `break` | fix withheld, by the condition on comments that span lines | none found |
| 9 | RH7501: a `/***` comment on several lines behind the previous token, behind the closing brace, or staying above a blank line | fix offered; comment text unchanged | none found |
| 10 | RH7501: `/***` together with a `///` or `/** */` that moves or shares the line | fix withheld | none found |
| 11 | RH5412: `/***` on its own line in the gap, in front of a type on the semicolon's line, in front of a `///` on the next line, on several lines, at the end of the file | fix offered; the next type's documentation unchanged | none found |
| 12 | RH5412: `; /*** T ***/ /** d */` behind a gap comment | fix withheld | none found |

For 7 to 12, one data-driven test per rule next to the existing `/* */` cases is enough. RH5413 to RH5416 and RH5418 share the fix base and need no copies.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core` | Must change: the text test in `DocumentingCommentUtilities`; `CommentTouchUtilities.IsReadAsDocumentation` then has no reason to exist |
| Analyzers | RH5034 and RH3201 change through the helper; no analyzer code of their own. Every other rule must stay |
| Code fixes | RH7501 and the empty-type base change through the helper; RH3201 by the lead's decision |
| Fix All | Must stay |
| Formatter | Not involved: reads trivia kinds |
| CLI, Playground | Not involved, apart from the Playground showing the changed diagnostics |
| Rule pages | Must stay; none states the text definition (checked RH3201, RH5034, RH5104, RH5412, RH6025, RH7501) |
| Summaries | Must change where they state the old text: `IsMultiLineDocumentationText`, `CommentTouchUtilities.IsCountedComment` |
| Tests | One existing test changes its expected result |

## Refuse option

Keeping the text rule costs nothing in code and keeps five statements of one definition that disagree. The requested change is about one condition in one helper and deletes a private exception, so it is smaller than what it replaces. The input is rare: `rg` finds no such comment in `src/` or `thoenissen/Scruffy`. Declaring a shape unsupported is no option: the formatter needs no special case for it. No simpler option.

## Output questions

_None._

## Internal choices

1. **The RH3201 fix in *Breaking inputs*, 1.** The run turns "not reported" into "reported, with a fix that breaks SHARED-FIX-003", so an auditor may block on it as a defect the change exposes.
   - **A (recommended): withhold the fix in this run**, by the cause: removing the empty comments in front of a declaration would change which comments document it. This is a rare class, and SHARED-FIX-003 is an unchanged requirement, so nothing visible is in question. `DocumentingCommentUtilities.GetFirstDocumentingIndex` already answers this for "the trivia a rewrite would leave in front of" a declaration, so the check is a few lines without a new type. All empty comments there must be left out at once, or two in a row and Fix All slip through. It also covers the deferred shape. It needs a requirement in RH3201's spec and a line in the change doc. `EmptyLineNextToACommentThatDocumentsADeclarationIsReported` pins only the report, which stays.
   - **B: leave it.** Add a sighting to the deferred entry and correct its input list. Cheaper, but the run then ships a newly reached violation of SHARED-FIX-003.
2. **RH5104-009 and the SHARED-TOUCH-001 bullet**: keep them with a reference, as decided (row 5). They no longer hold a definition, so they cannot drift.
3. **Boundaries stated as lists**: none left. SHARED-COMMENT-001 states the cause and its text form, and the other requirements refer to it.

## Issue goals

- "Lane: docs": wrong; production code and visible output change.
- "Decide which reading the spec states": done by the maintainer's answers.
- "Check … FMT-STRUCT-030": nothing to change. It reads the leading trivia through SHARED-DOC-004 and quotes no text rule.
- "A test with a `/***` comment covers the verdict": keep, for the rules in the change doc.

No goal is dropped, and none of this changes visible output.

## Architecture findings

`CommentTouchUtilities.IsReadAsDocumentation` is a second owner of the verdict, with the exception that the shared helper lacks. The change makes it redundant; remove it in this run as part of the change. That completes the cleanup `documentation-comment-text-rule-copies.md`.

## Follow-up candidates

_None_ beyond the deferred entry named above, if the lead chooses B: it changes which declaration a comment documents, drops no text, and has no corpus hit.
