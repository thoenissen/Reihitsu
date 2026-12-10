Role: skeptic
Commit: bd9c80a
Verdict: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue text is agent text (`agent-filed`), and so are the #912 / #1305 comments it cites. I worked from the maintainer answers in `00-lead.md`, the spec diff and change doc of 8e0099b, the RH7501 code fix, and its tests.

## Premise

The issue is real, and a caller reaches it:
- The caller is the RH7501 code fix, offered in the IDE and through Fix All, on any `break` that RH7501 reports and `CanMoveBreak` accepts. The CLI does not run code fixes, and the formatter leaves a `break` inside an existing section block alone (`BracedSwitchSectionBlankLineTests.BreakInsideExplicitCaseBlockIsLeftToRH7501`).
- The input is common: RH5010 asks for the blank line in front of a `break` that follows another statement inside a block. SHARED-BLANK-004 exempts only a terminal `break` that the section owns directly.
- The lead's intake reproduced today's output (`}`, blank line, `break;`) on `main`. `VerifyCodeFixMovesBlankLineInFrontOfBreakWithIt` pins it as a characterization test with no `[Requirement]`.
- The mechanism: `ApplyCodeFixAsync` moves the `break`'s whole leading trivia, blank lines and comments included, through `UpdateLeadingTriviaIndentation`.

The issue claims "condition 1 of RH7501-004 excludes the input today". That is not accurate. The old RH7501-004 left the case undecided, and the fix is offered. This changes no output.

The spec does not look wrong. The requested output contradicts no requirement:
- SHARED-FIX-006 lets a fix change blank lines "the code its diagnostic is about", and RH7501-004 now names these blank lines as such.
- SHARED-FIX-004 holds. The RH5020 fix on the result inserts a blank line behind `}` and does not restore the `break` into the block.
- No sibling construct shares the decision. RH7501 moves only a `break`, and RH7501-002 excludes the other jump statements.

## Mechanism and candidates

_N/A._ This is a behavior change. The decision lives in `ApplyCodeFixAsync`, in the handling of the `break`'s leading trivia (`BreakStatementSyntax.GetLeadingTrivia()`) and of `block.CloseBraceToken`'s leading trivia, which the lines that stay in the block join. The guard (`TryGetFixableNodes` / `CanMoveBreak`) does not change.

## Breaking inputs

Failure classes that reach the change:
- FC-002 (the "last blank line" and "run that ends with it" qualifiers)
- FC-003 (no blank vs. one blank; a comment directly above the `break` vs. above a blank line)
- FC-004 / FC-021 (comments that move or stay, and their order)
- FC-008 (Fix All, nested sections)
- FC-033 (CRLF; documentation mode)
- FC-040 (`///` parsed as structured trivia)
- FC-007: one cell, under *Internal choices*
- FC-001: a text-line check would read a blank line inside a comment

Matrices applied:
- *Both sides of a removed token*: the fix removes the `break` statement's tokens from the block.
- *Trivia in a gap*: the gap between the token in front of the `break` and the `break`, which the change now splits.
- *Picking the last element*: the token in front of the `break` is the `{` or the last token of the statement in front.

The directive members of both trivia matrices are refused by the unchanged `CanMoveBreak` guard. Existing tests pin them: `NoCodeFixWhenARegionEnclosesTheBreak`, `NoCodeFixWhenAPragmaPairEnclosesTheBreak`, `NoCodeFixWhenANullableDirectiveStandsInFrontOfTheBreak`, `NoCodeFixWhenExcludedCodeLiesInFrontOfTheBreak`, `NoCodeFixWhenCodeOfAnotherBuildConfigurationFollowsTheBreak`. A blank line next to the directive does not change that guard. My fixture `pragma.cs` gave `no-fix-offered` under LF and CRLF: `A();`, blank, `#pragma warning disable CS0162`, `break;`, `#pragma warning restore CS0162`, run through `scripts/apply-fix.sh RH7501 /tmp/skeptic-rh7501/in`. No new test is needed for these.

Candidate inputs for the test implementer. Each is a section block `{ … }` of a `switch`, laid out as in the spec examples, and expected values come from RH7501-004 as changed. "Spec example" means the new RH7501-004 example pairs; each becomes a test and needs no extra cell.

| # | Input in front of / around the `break` | Expected (RH7501-004) | Existing test |
|---|---|---|---|
| 1 | `A();`, one blank, `break;` | `A();` `}` `break;` | spec example (blank lines, `case 1`); rule page via `RuleDocumentationExampleTests`; `VerifyCodeFixMovesBlankLineInFrontOfBreakWithIt` pins the old output and must be replaced, not kept |
| 2 | two blanks | blank run removed | spec example (`case 2`) |
| 3 | `{`, blank, `break;` (only statement) | `{` `}` `break;` | spec example (only statement) |
| 4 | blank, `// c`, `break;` / `// c`, blank, `break;` / blank, `// first`, blank, `// second`, `break; // done` | as the comments example | spec example (comments, `case 1`–`3`); `case 3` also catches re-indenting the lines that stay (`// first` must keep column 20) |
| 5 | A blank line holding only whitespace, tabs included (`"    \t  "`) | counts as blank, removed | none found |
| 6 | A blank line that stays in the block holding only whitespace, e.g. blank-with-spaces, `// first`, blank, `break;` | stays byte-for-byte as written | none found |
| 7 | blank, `/* exit */ break;` (comment in front of the `break` on its line) | blank removed, `/* exit */ break;` directly under `}` | none found (`VerifyCodeFixMovesCommentInFrontOfBreakOnItsLine` has no blank) |
| 8 | `A();`, `/* a`, *(empty line)*, `   b */`, `break;` (a blank line inside a multi-line comment) | no blank line in the trivia: the comment moves whole with the `break`, as today; nothing is removed | none found |
| 9 | `A();`, blank, `/// note`, `break;` and `A();`, `/// note`, blank, `break;`, parsed with `DocumentationMode.Parse` (the test helper's mode, `AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs` line 296) | first: `/// note` + `break;` move directly under `}`, with `break` at `}`'s column; second: `/// note` stays in the block, the blank is removed | none found; see *Architecture findings* |
| 10 | `{`, blank, `// c`, `break;` (only statement, the comment moves) and `{`, `// c`, blank, `break;` (only statement, the comment stays) | `{` `}` `// c` `break;` / `{` `// c` `}` `break;` | none found |
| 11 | `A();`, `// about A`, blank, `break;`, `// after`, `}` (a staying comment and a comment between `break` and `}`) | `A();` `// about A` `// after` `}` `break;`: the order of the two comments is kept | none found (`VerifyCodeFixKeepsCommentBetweenBreakAndClosingBraceInsideBlock` has no staying comment) |
| 12 | `A();`, blank, `break;`, blank, `}` (a blank line behind the `break` too) | `A();` blank `}` `break;`: only the run in front of the `break` goes, `}`'s leading trivia stays | none found |
| 13 | `A();`, blank, `B();`, blank, `break;` (three elements) | the blank between `A();` and `B();` stays; only the run in front of the `break` goes | none found |
| 14 | `A(); // a`, blank, `break;` and `{ // open`, blank, `break;` (comment in the trailing trivia of the token in front) | the trailing comment stays on its line; the blank goes | none found |
| 15 | #1 under CRLF | as #1, CRLF kept | none found (`VerifyCodeFixKeepsCarriageReturnLineFeedLineEndings` has no blank) |
| 16 | Fix All: the `GetFixAllScenario` shape, and the nested-switch shape of `VerifyFixAllMovesBreaksOfNestedSwitchSections`, each with the blank lines RH5010 / RH5030 ask for (inner `A();`, blank, `break;`; outer inner-switch `}`, blank, `break;`) | every blank run in front of a moved `break` removed, converged in one Fix All | none found (both existing tests have no blank line) |
| 17 | `{|RH7501:break|} outer;` after a blank line | as #1 | none found; optional, since `VerifyLabeledBreakEndingSectionBlockIsMovedBehindTheBlock` pins the labeled path |

Today's outputs that the cells start from (`scripts/apply-fix.sh RH7501 /tmp/skeptic-rh7501/in`, identical under LF and CRLF, all `fixed` or `no-fix-offered`, 0 invalid-result):

- Cell 8, fixture `mlcomment.cs` `case 1`:
  ```csharp
              case 1:
                  {
                      A();
                      /* a

                         b */
                      break;
                  }
  ```
  becomes
  ```csharp
              case 1:
                  {
                      A();
                  }
                  /* a

                         b */
                  break;
  ```
  - The comment's inner lines keep their columns. SHARED-FIX-003 counts the whitespace inside a comment as content.
  - A check that reads blank lines from the source text, such as `FormattingTextAnalysisUtilities.IsBlankLine(SourceText, int)`, finds a blank line inside this comment. RH7501-004's definition reads it the same way (see *Internal choices*).
- Cell 9, fixture `doc.cs` `case 3` (`A();`, `/// note`, `break;`, no blank) shows a defect that exists today:
  ```csharp
              case 3:
                  {
                      A();
                  }
                  /// note
                      break;
  ```
  - The `break` stays in column 20, while `}` stands in column 16. RH7501-004 already requires the `break` to be indented with the whitespace in front of `}`.
  - The same fixture's `case 2` (`/// note`, blank, `break;`) today moves `/// note`, the blank line, and `break;` under `}`.
- Cell 5, fixture `wsblank.cs` (`A();`, a line `"    \t  "`, `break;`): today the blank line moves, and its whitespace is rewritten to the closing brace's 16 spaces.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer (`RH7501…Analyzer`) | Must stay: reporting and location are unchanged |
| Code fix (`RH7501…CodeFixProvider`, `ApplyCodeFixAsync`) | Must change: split the `break`'s leading trivia; the staying lines join `}`'s leading trivia, in front of it |
| Code fix guard (`TryGetFixableNodes`, `CanMoveBreak`) | Must stay: the change offers the fix on the same inputs as today |
| Fix All (`WellKnownFixAllProviders.BatchFixer`) | Must stay; cell 16 covers it |
| Formatter | Not involved: the fix does not call it, and `BreakInsideExplicitCaseBlockIsLeftToRH7501` stays |
| `Reihitsu.Core` | Not involved as a change. It has helpers the fix can use (see *Refuse option*) |
| Rule page `documentation/rules/RH7501.md` | Changed by the spec author; `RuleDocumentationExampleTests` fails until the fix follows RH7501-004 |
| Spec `sdd/specs/analyzer/RH7501.md`, change doc | Changed by the spec author; two wording points under *Internal choices* |
| Tests | `VerifyCodeFixMovesBlankLineInFrontOfBreakWithIt` must change (it pins the replaced output); new tests per the table above |

## Refuse option

- **Withhold the fix when a blank line stands in front of the `break`.**
  - This refuses the common case: every RH5010-compliant section that RH7501 reports has that blank line.
  - It is not a rare class, so it is not covered by *Code-fix coverage*. It would also be a visible regression, since the fix is offered there today.
  - Not recommended.
- **No change (keep today's output).** The maintainer answered Q1 = A, so this option is closed.
- **Declare a shape unsupported.**
  - No shape in this change is one the formatter refuses. The input is common code, and the fix does not use the formatter, so a declaration would delete no special case.
  - The only rare shape here is `///` inside a method body. A declaration for it would refuse whole files to delete, at most, one line-end check in one fix.
  - Not an option worth escalating.
- **Cost of the requested change:** a trivia split in one method of one code fix. That is a few dozen production lines, no new type, and no new mechanism.
- **Simpler option inside the change:** reuse the existing Core helpers instead of a private line scanner.
  - `SyntaxTriviaUtilities.EndsLine(SyntaxTrivia)` (`src/Reihitsu.Core/SyntaxTriviaUtilities.cs` line 48) treats the line break inside a `///` comment as a line end.
  - `TokenGapAnalysis.IsBlankLine(IReadOnlyList<SyntaxTrivia>)` (`src/Reihitsu.Core/TokenGapAnalysis.cs` line 177) decides a blank line on trivia. That makes cell 8 right by construction.
  - The text-based `FormattingTextAnalysisUtilities.IsBlankLine(SourceText, int)` reads a blank line inside a comment as blank, so the fix must not use it here.

## Output questions

_None._ RH7501-004 as changed decides every cell above, and the maintainer's answers in `00-lead.md` decide the shapes the spec examples show.

## Internal choices

- **RH5020 on the fix's result (FC-007). The lead decided no re-ask (decision 1). I agree it is not an output question, and recommend one addition.**
  - Facts:
    - `scripts/apply-fix.sh --diagnostics-only RH5020 /tmp/rh7501/ex/out` reports `comments.cs(11,17)` and `(27,17)`: the moved `// leave the section` and `// second`, directly under `}`. Their inputs are RH5020-clean.
    - `(17,21)`, `// about A`, was already reported in its input.
    - RH5010, RH5011, RH5023, RH5024, and RH5030 report nothing on any of the three expected-output fixtures.
    - `scripts/format.sh` on a copy of `comments.cs`, run twice, inserts a blank line behind `}` in front of `// leave the section` and `// second`, and in front of `// about A`. For `case 1`, the formatted result is exactly today's fix output.
  - Why it is decided: the maintainer's answer explicitly says `// second` and `break;` move "directly under `}`". The code-fix spec puts another rule's leftover diagnostic outside its scope (`sdd/specs/shared/code-fixes.md`, Non-goals).
  - Why it should still be visible: the Q2 options all gave the same output for `case 1`, and the question did not show the RH5020 consequence.
  - Recommendation: the PR's `Review notes` state, in one line, that the fix result for a comment moving with the `break` is reported by RH5020 and that formatting adds the blank line back. The maintainer then sees it in review. No re-ask.
- **The blank-line definition in RH7501-004.**
  - "A blank line among them is a line that holds nothing but whitespace" also matches the empty line inside `/* a`, *(empty)*, `b */` (cell 8). The trivia reading is the only one that does not split a comment.
  - SHARED-FIX-007 (*Moved code*) already defines a blank line as "a line that holds only whitespace, outside a string literal, a comment, and disabled text".
  - Recommendation: the spec author adds "outside a comment" or points to that definition. The sentence "The lines between that token's line and the `break` keyword's line belong to the `break`'s leading trivia" is also not exact when the token in front ends its line with a multi-line comment, which Roslyn puts in that token's trailing trivia. Stating the rule on the `break`'s leading trivia directly avoids that.
  - No visible output differs between the sensible readings.
- **The `Why:` of RH7501-004 and the change doc's *Why* attribute too much to SHARED-FIX-003.**
  - RH7501-004 says a comment that a blank line separates from the `break` "describes the code above it … as SHARED-FIX-003 draws the line". SHARED-FIX-003 (*Comments and directives in place*) ties a line comment only to the code that follows it with no blank line between, and says explicitly that "a comment that a blank line separates from the code below it … [is] not decided by it". It does not say the comment stands with the code above.
  - Recommendation: reword to "SHARED-FIX-003 ties a comment to the code below it only when no blank line separates them, so the `break` does not take it along". This is internal wording.
- **Rule page sentence.**
  - "it lines the moved `break` up with the brace, directly below it, with no blank line in between" is not exact when a comment moves with the `break`: the comment stands between.
  - Acceptable as a simplification of the common case. An alternative is "with no blank line between the brace and what moves".

## Issue goals

thoenissen/Reihitsu#1437 is `agent-filed`.

- **Goal "RH7501-004 condition 1 is widened … this blank line is removed: after the fix, `break` directly follows the closing brace".** The maintainer's Q2 answer refines it: a comment that moves with the `break` stands between `}` and `break`, and a comment above a blank line stays in the block. The spec follows the answer. No departure remains to report beyond what `00-lead.md` records.
- **The claim that the maintainer decided this on #912 / #1305 is agent text.** It is superseded by the answers recorded in `00-lead.md`. The PR should cite those answers, not the issue's claim.
- **"Condition 1 excludes the input today" is stale.** The fix is offered today, and the old requirement left the case undecided. This changes no visible output.

## Architecture findings

One finding, a pre-existing defect that the change newly depends on (`findings.md`, *Architecture findings*):
- **Components:** `RH7501…CodeFixProvider.UpdateLeadingTriviaIndentation` and the shared `SyntaxTriviaUtilities.EndsLine` in `Reihitsu.Core`.
- **Shared decision:** where a line of trivia ends.
- **The disagreement:** the private copy treats only `EndOfLineTrivia` as a line end. Roslyn files the line break of a `///` comment, parsed as structured trivia, inside the comment's own trivia, and `EndsLine` handles that.
- **What shows it:** cell 9. Today the `break` behind `/// note` keeps column 20 under a `}` in column 16, contrary to RH7501-004's indentation clause. The new split has to find line ends and blank lines in the same trivia, so a second private scanner would repeat the defect: with `/// note`, blank, `break;`, the blank line follows the comment's embedded line break and would not be seen as a line.
- **Class:**
  - Comment kinds: `//`, `/* */`, `/** */`, and `///` in `Parse`/`Diagnose` mode (structured) or `None` mode (lexed as `//`).
  - Positions: on its own line in front of the `break`, behind or in front of the last blank line.
  - Failing members: only `///` parsed as structured trivia, in every position. Its line end is not seen, so the following line is not re-indented (today), and a blank line behind it is not found (under a private scanner).
  - Members that hold: `//`, `/* */`, `/** */` (`mlcomment.cs` `case 5`, `trailing.cs`), and `///` in `None` mode.
- **Rarity and reach:** `///` inside a method body is a rare input, but the RH7501 fix reaches it.
- **Options, all with no visible output in question, since RH7501-004 already demands the column:**
  - (a) Fix narrowly: read line ends through `SyntaxTriviaUtilities.EndsLine` in both the indentation update and the new split. A few lines in a component the run already changes, with a test (cell 9). This is also the structural fix, because it removes the private copy's divergent decision.
  - (b) Refuse the class: withhold the fix when the `break`'s leading trivia holds a `SingleLineDocumentationCommentTrivia`.
- **Recommendation:** (a).

## Follow-up candidates

- **A multi-line `/* */` comment that moves with the `break` keeps the columns of its inner lines while its first line is re-indented.** This is a code-fix result, so a visible output.
  - Fixture `mlcomment.cs` `case 2`: `A();`, blank, `/* a`, `   b */`, `break;`. Today the `/* a` line moves from column 20 to 16 and `   b */` stays in column 23.
  - It holds today and does not depend on this change, which only removes the blank line in front of it.
  - SHARED-FIX-007 (*Moved code*) withholds such a move for the fixes it names, and RH7501 is not among them.
  - Rare: a multi-line comment directly above a `break`.
  - The follow-up would carry the question whether RH7501 withholds its fix there, or moves the comment as it does today, as an output question in the form of `sdd/asking-the-maintainer.md`:

    **RH7501 · Break statements should not be inside explicit switch case blocks — multi-line comment in front of the `break`**

    Input:
    ```csharp
                case 1:
                    {
                        A();
                        /* a
                           b */
                        break;
                    }
    ```
    Before (`main`; `scripts/apply-fix.sh RH7501` on this input inside the class of the other fixtures, `fixed` under LF and CRLF):
    ```csharp
                case 1:
                    {
                        A();
                    }
                    /* a
                           b */
                    break;
    ```
    After, A (recommended): no fix offered; the diagnostic stays.
    After, B: as Before.
    Why A: the comment's lines cannot move together without changing its text, as for the other fixes that move lines.
