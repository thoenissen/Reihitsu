Role: skeptic
Commit: d1a80b0
Verdict: output question

The change is right as the answers 1A to 4A shape it. Before tests are written, the three open questions of `02-spec-author.md` need asking, two of them reworded (below), and the draft needs the amendments under *Internal choices*. No fourth question was found.

Real outputs: `scripts/apply-fix.sh RH3201 <dir>`, also with `--diagnostics-only`, LF and CRLF alike, on `main`'s analyzer (`src/` is unchanged on the branch). "After" values are read from the draft, not built.

## Premise

- Real, and reached: the analyzer runs on any document. The issue's inputs gave the outputs of the intake check again: the `//` below `/* First. */`, the `/* */` between two `//` lines, and the `//` above `/// Second.` are reported and removed; the `//` of `int _c; //` between two `//` lines is not reported.
- The cause is in `RH3201CommentsMustContainTextAnalyzer`: `IsBlankLineInsideSingleLineCommentBlock` accepts only `SingleLineCommentTrivia` and reads the neighbours as text (`//` but not `///`). It never looks at the rest of the comment's own line, nor at whether the neighbour's text is a comment.
- The issue's text after its arrows contradicts its own reasons; answers 1A to 4A settle all of it.
- Corpus, searched by text: `src/` holds one empty comment (`HorizontalSpacingRewriter.cs:215`, not between comment lines of another kind), `thoenissen/Scruffy` one (`Scruffy.ManualTesting/Program.cs:27`, an empty `//` line). Neither holds an empty `/* */` or an empty `//` behind code. The severity is low.

## Mechanism and candidates

_N/A._ (behavior change)

## Breaking inputs

Classes that reach the change: FC-002, FC-003, FC-005, FC-007, FC-008, FC-015, FC-017, FC-020, FC-022, FC-027, FC-031, FC-046. The neighbour decision dispatches on the trivia kinds of `SyntaxTriviaUtilities.IsCommentTrivia` (`//`, `/* */`, `///`, `/** */`), directives, tokens, and blank lines.

Neighbour matrix: every cell once as the line above and once as the line below, with an empty `//` and an empty `/* */`.

| Neighbour | After | Existing test |
|---|---|---|
| `// text` | not reported | `EmptyLineInsideBlocksOfSlashCommentsOnMembersIsNotReported` (`//` only) |
| `//// text` | not reported | same test (`//` only) |
| `/* text */` | not reported | `EmptyCommentsNextToBlockCommentLinesAreReportedAndRemoved` pins the old value |
| `/* */` spanning several lines, no code on its lines | not reported | none found |
| `///`, `/** */` that documents nothing: in front of a statement, behind the last member | not reported | `EmptyLineAboveTripleSlashCommentInMethodBodyIsReportedAndRemoved` pins the old value |
| `///` that documents nothing because an ordinary comment and a later `///` follow it (input 1) | not reported | none found |
| `///`, `/** */` that documents a declaration, also with ordinary comments behind it (input 2) | reported | `EmptyLineNextToADocumentationCommentIsReported` (`///` below only) |
| line with several comments and no code | not reported | none found |
| another empty comment, `//`, `/* */`, or multi-line | see *runs* | none found |
| code; comment with code behind it; code with a comment behind it | reported | none found |
| multi-line comment with code behind its last line | reported | none found |
| multi-line comment with code in front of its first line | question 1 | none found |
| directive, also `#pragma ... // text`, `#region`, `#endif` | reported | none found |
| blank line; first and last line of the file | reported | none found |
| last line of a verbatim string whose text starts with `//` | reported | none found |

Own line of the empty comment, between two `//` lines: alone; behind code; in front of code; behind `/* a */`; in front of `// text`; behind `#pragma ...`, `#if X`, `#endif`; next to another empty comment (question 2); multi-line. `TrailingEmptyCommentBetweenCommentLinesIsNotReported` pins the old value for "behind code", `EmptySingleLineCommentInsideCommentBlockIsNotReported` pins "alone" for `//`; none found for the rest.

Further inputs:

1. Today the `//` is reported; after, not, because `/// Old.` documents nothing (SHARED-COMMENT-001):

   ```csharp
   class C
   {
       /// <summary>Old.</summary>
       //
       // Note.
       /// <summary>New.</summary>
       int _a;
   }
   ```

2. Reported today and after, because an ordinary comment behind the `///` does not detach it:

   ```csharp
   class C
   {
       /// <summary>First.</summary>
       //
       // Second.
       int _b;
   }
   ```

3. A neighbour whose text starts with `//` inside a `/* */` comment. Today neither is reported, since the line is read as text. After, `_a` is reported (2A: the comment shares its last line with code), and `_c` is reported under 1A of the open question 1:

   ```csharp
   class C
   {
       /* x
       // y */ int _a;
       //
       // Second.
       int _b;

       int _c; /* x
       // y */
       //
       // Second.
       int _d;
   }
   ```

4. Runs of empty comments at the edge of a block. Today:

   | Input, in front of `int _a;` | Reported today | Fix All steps today until nothing is reported | Reported after |
   |---|---|---|---|
   | `//` three times behind `{` | first, third | two: the middle one is reported once the others are gone | unchanged |
   | `/* */` three times behind `{` | all | one | first, third |
   | `// First.`, `//`, `//` | second empty one | two | unchanged |
   | `// First.`, `/* */`, `/* */` | both | one | second empty one |
   | `{`, `/*` line break `*/`, `//`, `// Second.` | both | one | the multi-line one |

   After, a second application is needed in the last, fourth, and second rows too, as it is for `//` today. SHARED-FIX-002 holds, because the comment left over is not reported on the starting code. 1A, 2A, and decision 2 of `00-lead.md` decide the outputs. Test them until convergence, not for one pass. All five rows were run on `main` with single fixes and end without an empty comment; the Fix All step counts are read from the reported diagnostics and `DocumentOrderFixAllProvider`, not run.

5. Documentation mode `None`: every `///` and `/** */` cell once more. SHARED-COMMENT-001 demands the same verdict, and `apply-fix.sh` cannot set the mode; `ApplyDocumentationModeNoneToTestProject` can. No RH3201 test covers a `///` or `/** */` neighbour in this mode.
6. Places, one each: in an argument list, in front of `}`, between enum members, in front of the first `using`, at the end of the file. Today the `/* */` between two `//` lines is reported in all five; after, in none.
7. Cost (FC-046): a long run of `/// a` / `//` pairs in front of one declaration. `CommentPositionUtilities.IsDocumentingComment` searches the trivia list from its start on every call, so one call per neighbour grows quadratically with that list (read, not measured).

*Trivia in a gap* is covered by the neighbour matrix. The other matrices for every change do not apply: no token is removed, no node type is handled, nothing is moved.

Counterparts: `scripts/format.sh` on these inputs is stable on the second pass and puts no blank line between comments of different kinds, so formatting does not turn a paragraph break into a reported comment, except in the case under question 1. RH8401 turns `///` without XML into `//`, which is a break under the same rule.

## Surfaces
| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH3201 | must change |
| Code fix and Fix All of RH3201 | must stay; the fix now also runs on an empty `//` behind code, a comment, or a directive between two `//` lines, which RH3201-005 covers |
| Formatter, CLI | not involved |
| `Reihitsu.Core` | must stay |
| `CommentPositionUtilities` (`IsOrdinaryComment`, `IsDocumentingComment`) | must stay; it already implements SHARED-COMMENT-001, mode `None` included |
| Rule page | must change (question 3) |
| Tests | three stale tests, as `02-spec-author.md` names them; one tag (*Internal choices* 5) |

## Refuse option

Leaving the exception to `//` lines was option 1B and is answered. No fix is withheld and no shape needs declaring unsupported: the change is in analysis code, which `sdd/policy.md`, *Special cases do not grow the source*, excepts, and `CommentPositionUtilities.IsOrdinaryComment` already makes the ordinary-comment decision, so no new type or helper is needed for it.

## Output questions

The three questions of `02-spec-author.md`, checked against unchanged requirements and recorded answers:

| Question | Decided already? |
|---|---|
| 1, `_a` | No, ask. The text of 2A ("unless it shares its last line with code") gives B, its reason and the question's recommendation give A. |
| 1, `_b` | Yes, by 2A: `/* More, continued. */` shares its last line with code, so the line does not count. Reported, as today. It should not be tied to `_a` in one option, since B would contradict 2A here. |
| 2 | No, ask. The text of 4A ("behind another comment is reported") and the boundary of 1A ("not alone on one line") give B, their reason gives A, and B breaks SHARED-FIX-002: after one single fix the other comment is no longer reported, while Fix All removes both. Neither answer showed this input. Keep the question as written; A is the right recommendation. |
| 3 | No, ask. An answer about the diagnostic does not decide the page's text. |

Reworded questions 1 and 3; `{|RH3201:…|}` marks a reported comment.

### 1 · RH3201 · Comments must contain text — an empty line below a comment that starts behind code

Input:

```csharp
class C
{
    int _a; /* First,
               continued. */
    //
    // Second.
    int _b;
}
```

Before (`main`): reported, and the fix removes its line.

```csharp
class C
{
    int _a; /* First,
               continued. */
    {|RH3201://|}
    // Second.
    int _b;
}
```

After, A (recommended): unchanged from today; reported.

After, B: not reported; the code stays as the input shows it.

The other side of the boundary, under A and B alike:

```csharp
class C
{
    int _a; // First.
    {|RH3201://|}
    // Second.
    int _b;

    // First.
    {|RH3201://|}
    /* Second. */ /* More,
                     continued. */ int _c;

    /* First,
       continued. */
    //
    // Second.
    int _d;
}
```

Why A: the comment is a remark on the code in front of it, and the formatter already separates it from the comment below with a blank line, after which the `//` would be reported anyway.

_For the lead, not part of the question:_ the formatter's output was run: `scripts/format.sh` writes a blank line between `continued. */` and `//`, and RH5020 reports the missing one. Under B, RH3201 is therefore silent before formatting and reports afterwards.

### 3 · Rule page of RH3201 — last sentence of the description

Before (`main`):

```text
An empty `//` line between two other `//` lines is a paragraph break and is not reported.
```

After, A (recommended):

```text
An empty comment line between two other comment lines is a paragraph break and is not reported, unless one of the two belongs to the documentation comment of a declaration.
```

After, B:

```text
An empty comment line between two other comment lines is a paragraph break and is not reported.
```

After, C: the sentence stays as it is.

Why A: the shorter sentence promises that an empty line next to a `/// <summary>` line is not reported, but it is.

## Internal choices

Recommended amendments of the draft; none changes an output.

1. **RH3201-001 lists shapes where one cause decides.** Its fourth bullet (starts the line below, spans several lines, is the only comment there, has code behind it) and the comment-behind-code case of question 1 share one cause: *a comment on the line above or below shares one of its lines with code*. RH3201-002 already says so ("has code on any of its lines"). The list leaves out `_a` and `_b` of the old question 1. Under A, that cause replaces the bullet; under B, it becomes "shares its last line with code".
2. **The boundary is stated twice**, as conditions in RH3201-001 and as their negation in RH3201-002, so the two can drift. After the answers, state it once: RH3201-001 reports every empty comment except those RH3201-002 exempts. Alternative: keep both lists; every later edit then has two places.
3. **A gap between the two.** "A comment that has text" in RH3201-001 leaves out an empty `///` or `/** */` on the same line, as in `/* */ /** */` or `/* */ ///` between two `//` lines: the draft calls these comments neither empty nor comments with text. Both `/* */` are reported today, and 1A's boundary ("not alone on one line") keeps them reported. Suggested wording: anything on the line other than whitespace, or other than whitespace and further empty comments if question 2 is answered A.
4. **`Uses SHARED-COMMENT-001` demands more than is meant.** It tells a rule to treat every kind of ordinary comment alike, so an empty `/** */` or `///` that documents nothing would have to be reported. Today it is not, and the unchanged *Non-goals* exclude it, which decides the output. RH3201-001 or RH3201-002 should say that RH3201 uses the shared requirement only for what the neighbouring lines hold.
5. **A tag moves.** `EmptyLineNextToADocumentationCommentIsReported` carries `RH3201-002`; the draft moves that statement to RH3201-001.
6. **The change doc misses visible changes.** It lists several empty lines only inside a block; the runs of input 4 (rows 2, 4, 5) and the neighbours of input 3 change too. 1A, 2A, decision 2, and the open question 1 decide them, so each needs an entry, not a question. The statement in question 1 of `02-spec-author.md` that A is "unchanged from today" does not hold for `_c` of input 3.

The author's own choices, checked: a line with several comments follows 1A; an empty `//` behind a directive follows the reason of 4A, and RH3201 does not use SHARED-COMMENT-002, which would forbid it; the string line follows the unchanged RH3201-001; a multi-line empty comment counts as a neighbour by 2A. All four are decided and need no question.

## Issue goals

- All three expected outputs of the issue's text are dropped: the maintainer's answers 1A, 3A, and 4A replace them, and each changes visible output as answered.
- "Done when: each input behaves as stated and has a regression test" becomes: as answered, with a test. The issue's stated reasons are all met, so `Closes` fits, with the difference named in the PR.
- "Blocked by" thoenissen/Reihitsu#1139 and thoenissen/Reihitsu#1161: both are closed.

## Architecture findings

_None._ The analyzer's text-based check of a comment line is a private, weaker form of the decision `CommentPositionUtilities.IsOrdinaryComment` owns; the change needs that owner anyway and makes the private form unnecessary.

## Follow-up candidates

- **The RH3201 fix joins a detached `///` comment to a member's documentation** (`01-spec-author.md`). Now confirmed with the compiler (`csc -doc`): for `/// <summary>Old.</summary>` / `//` / `/// <summary>New.</summary>` in front of a public field, the XML file holds only `New.` before the fix, with CS1587 on the first line, and both summaries after it. With `/* */` as the empty line, the fix gives the same text. Filter facts: the fix drops no text and the result compiles, but it changes which comment documents the member; no corpus hit in `src/` or `thoenissen/Scruffy`. This run changes neither the diagnostic nor the fix for this input.
