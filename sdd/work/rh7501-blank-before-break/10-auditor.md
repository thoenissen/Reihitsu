Role: auditor
Commit: b5d1349a4b581c36f63259ca5e1489b23d11faff
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of head b5d1349 against `origin/main` 7257263 (`git ls-remote` confirms 725726300134…; merged, `git merge-base --is-ancestor` true). The checkout is the head and the tree is clean. The diff matches the handovers: one production file (the RH7501 code fix), the removed characterization test, the new `…BlankLineTests` class, RH7501-004, the change doc, the rule page, and `sdd/work/`. `scripts/lane-check.sh behavior-change`: confirmed. Issue thoenissen/Reihitsu#1437: its one goal (no blank line between `}` and the moved `break`) is met as refined by the maintainer answers in `00-lead.md`.

Evidence I ran:
- `scripts/apply-fix.sh RH7501` on fixtures in `/tmp/aud1437/in` and `/tmp/aud1437/in2`, on the head and on a scratch worktree of `main`.
- Four probe tests in a scratch worktree of the head under `/tmp`, run with `scripts/test.sh --project analyzer --filter …Audit`. I removed the worktree afterwards. The repository checkout is unchanged.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH7501…CodeFixProvider.CanMoveBreak` (`HoldsConsecutiveDocumentationCommentLines(movingTrivia)`, line 117–118) and `ApplyCodeFixAsync` | FC-001, FC-040, FC-004 | – | same requirement | RH7501-004 and the change doc say a comment that moves with the `break` and spans several lines withholds the fix. They count comments on the `break`'s own line and inside the statement, and they treat two or more `///` lines as one such comment "whatever the documentation mode". Where a `///` comment stands behind a token of the `break` statement, this fails. **Fails:** (a) `DocumentationMode.None`: `break /// x` / `/// y` / `;`. The fix is offered (probe `VerifyNoCodeFixIsOffered(…, None)` failed: "No code fix may be offered … [146..151)"). In Parse mode the same input is withheld (probe passed), so the two modes disagree. (b) `None`: `break; /// x` / `/// y` / `}`. The fix is offered and splits the comment: `/// y` stays in the block, and `break; /// x` moves below `}`. A probe `Verify` with a None-mode transform pinned exactly that output. (c) Parse mode, the default of `apply-fix.sh`: `break; /// done` behind the `break`. Roslyn never puts `///` into trailing trivia, so `/// done` is the leading trivia of `}`. The fix leaves `/// done` in the block at column 0. The moved `break;` keeps a trailing trivia with no line end, so the next token joins its line: `break;         }`. When a blank line stood before the next `case`, it is used up as that line's end. (d) Parse mode, `break; /// x` / `/// y`: same as (c). That violates the new withholding as well. (c) and (d) are pre-existing on `main`, apart from the blank line used up in (c). Both break the unchanged clause "a comment behind it on its line MUST move with it". **Holds:** `///` lines in front of the `break` keyword in both modes (one line moves, two are withheld, pinned by tests); `///` inside the statement in Parse mode; one `///` behind `break;` in None mode. | Refuse the class by its cause, in every documentation mode: withhold the fix when a `///` comment stands behind the `break` keyword, inside the statement or behind its `;` on the `break`'s line. The check is cheap: a `///` trivia or `///` text in the statement's trivia behind its first token, or a trailing trivia of the last `break` token that ends no line. Every member is rare: RH8401 reports a `///` comment without XML behind code. Add a no-fix test per member under both modes. |
| 2 | medium | `RH7501…CodeFixProvider.SpansSeveralLines` vs. `Reihitsu.Core.SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines` | FC-015 | – | new mechanism | The Core helper says it is "the one decision of which strings and comments withhold a fix that moves or rewrites lines because their lines cannot move without changing their content" (RH3004-008, RH7004-007, SHARED-ORDER-010). RH7501-004 withholds for exactly that reason ("cannot all move with the `break` without changing the comment's text, as SHARED-FIX-007 states"), but the diff adds a private copy for `/* */` and `/** */`. The two agree today: both count the same five line terminators. No input diverges, so this is a second owner without corruption. The implementer's owner list (`05-implementer.md`) does not name the Core helper. | Decide `/* */` and `/** */` through `GetStringsAndCommentsSpanningLines` over the span that moves (the first moving trivia through the end of the statement). Keep only the `///` part that is RH7501's own, or drop it under #3. |
| 3 | medium | `RH7501…CodeFixProvider.HoldsConsecutiveDocumentationCommentLines`, `IsDocumentationCommentLine`, and the line-end trimming in `SpansSeveralLines` | Check 11 (cost of special cases), FC-044 | – | new mechanism | This code exists only to keep offering the fix for one moving `///` line while refusing two. In mode None it imitates, from text, how the parser groups `///` lines. The repository already reads that grouping where an API computes it (`DocumentationAnalysisUtilities.GetRootWithParsedDocumentation`). The class it serves is a `///` comment directly at a `break` inside a method body, which is rare (RH8401 reports it when it holds no XML). #1 shows that the imitation already misses members. | Refuse the class: withhold the fix whenever a `///` comment would move with the `break`. Use the same cheap cause check as #1, which closes #1 too. Delete the consecutive-line check and the trimming. The single-`///` cases of `VerifyCodeFixLinesUpBreakBehindDocumentationCommentAndKeepsMultiLineCommentThatStays` (`case 1`, `case 2`) and `VerifyCodeFixMovesADocumentationCommentLineWithoutDocumentationParsing` would become no-fix tests. A `///` that stays above a blank line keeps the fix. This withholds a fix for a rare class, so no output is in question. |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Where the `break`'s leading trivia is cut (last blank line; the run that ends there) | Lines of the `break` keyword's leading trivia in front of its own line (`SplitLeadingTrivia`) | The same `SplitLeadingTrivia`, called from both `CanMoveBreak` and `ApplyCodeFixAsync` | One owner, same span | ok |
| A comment that moves spans several lines (`/* */`, `/** */`, structured `///`) | Moving trivia + every trivia of the `break` statement except its keyword's leading trivia | What `ApplyCodeFixAsync` moves: the moving trivia + the whole statement | Spans equal | ok, but second owner (#2) |
| Two `///` lines in a row (mode None) | Moving trivia only | The multi-line check above (moving + statement trivia), and the parser's grouping in Parse mode | Narrower span: misses `///` inside or behind the statement | #1 |
| A comment behind the `break` on its line moves with it | `;`'s trailing trivia (what moves) | Where Parse mode puts a `///` behind `;`: the leading trivia of `}` | Disagree for `///` | #1 (members c, d, pre-existing) |
| Directive or excluded code | `previousToken.TrailingTrivia` + statement trivia + `}` leading (unchanged) | The staying lines now go in front of `}`. They come from the `break`'s leading trivia, which is inside the inspected span | Covers the new placement | ok |
| Line end | `SyntaxTriviaUtilities.EndsLine` in `SplitIntoLines` and in `UpdateLeadingTriviaIndentation` | Core owner | Same predicate | ok |
| Blank line | `TokenGapAnalysis.IsBlankLine` per trivia line | SHARED-FIX-007 definition (only whitespace, outside a comment) | Trivia-based, so an empty line inside a comment is not blank (`NoCodeFixWhenACommentWithAnEmptyLineInsideItWouldMoveWithTheBreak`) | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A trivia ends its line | `SyntaxTriviaUtilities.EndsLine` (Core), reused | one owner |
| A trivia line is blank | `TokenGapAnalysis.IsBlankLine(IReadOnlyList<SyntaxTrivia>)` (Core), reused; `FormattingTextAnalysisUtilities.IsBlankLine(SourceText, int)` is the text form and is not used | one owner for trivia |
| A line is a `///` line read as text | `DocumentationAnalysisUtilities.IsDocumentationLine`, reused | one owner |
| A comment that spans lines withholds a line-moving fix | `SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines` (Core; RH3004, `SyntaxIndentationUtilities` for RH7004 and ordering); `RH7501…SpansSeveralLines` (new, private) | two owners: #2 |
| How `///` lines group when documentation is not parsed | `DocumentationAnalysisUtilities.GetRootWithParsedDocumentation` (re-parse); `RH7501…HoldsConsecutiveDocumentationCommentLines` (text emulation) | two owners: #3 |
| Splitting trivia into lines | `RH7501…SplitIntoLines`; loop in `BlankLineCollapser.CollapseBlankLinesInTrivia` | Only the iteration repeats, both on `EndsLine`; lead decision 9 | ok |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| 19 fix-result tests of `…BlankLineTests` (blank runs, only statement, comment split, `///`, whitespace lines, comment on the `break`'s line, trailing comments, multi-line comment of the token in front, staying multi-line comment, labeled `break`, nested sections, None-mode single `///`) | Exact RH7501-004 output | Any byte differs, under LF or CRLF; Fix All result differs; RH7501 left after one pass | `VerifyCodeFixWithEndOfLine` / `VerifyEachCodeFixWithEndOfLine`: markup run with Fix All and re-analysis, plus the raw single fix compared exactly, line endings included; the None test uses `Verify` with a parse-options transform per line ending | adequate |
| 6 no-fix tests (multi-line comment moving, empty line inside a moving comment, multi-line comment inside the statement, multi-line `/** */`, `#pragma` after a blank, two `///` in mode None) | Fix withheld, diagnostic reported | An action is registered, or the diagnostic disappears | `VerifyNoCodeFixIsOffered` (analyzer markup + registration check in the stated documentation mode) | adequate. No test for the members of #1 |
| `FixAllCorrectsEveryDiagnostic` (`GetFixAllScenario` with blank lines) | One Fix All removes both blank runs | Second iteration needed, or different text | `BatchCodeFixTestsBase` | adequate |
| `RuleDocumentationExampleTests` (rule page) | The Correction equals the fix output for the new Violation | `CodeFixOutputDiffers` | existing | adequate |

## Failure classes dismissed

- FC-002: "last blank line" and "the run that ends with it" are explicit loops in `SplitLeadingTrivia`.
- FC-003: both sides are tested: no blank / blank; a comment directly above / above a blank; a staying / moving multi-line comment.
- FC-005, FC-019, FC-020: the directive guard is unchanged and covers the staying lines (Guard scope). `NoCodeFixWhenAPragmaPairFollowsABlankLineInFrontOfTheBreak` covers it next to a blank line.
- FC-006, FC-022–FC-026, FC-029, FC-036, FC-045: no token is built, renamed, or typed. A `break` holds no literal. Choosing the `break` (`TryGetFixableNodes`) is unchanged.
- FC-007: the moved comment is reported by RH5020 under `}`. That output was shown to and answered by the maintainer (lead decisions 1, 5). The fix converges in one pass (tests).
- FC-008: Fix All is tested with blank lines, including nested sections.
- FC-009: every offered action moves the `break`, so it always changes the document.
- FC-010–FC-014, FC-028, FC-038–FC-043: the fix does not call the formatter, and the formatter output does not change.
- FC-016: the sibling shapes are enumerated in #1.
- FC-017, FC-033, FC-034, FC-035: the assertions are exact under LF and CRLF. The tests were committed before the implementation (0896ce1 before 43dc7ff), from the spec examples.
- FC-018: not a naming fix.
- FC-021: end-of-line comments of the token in front (`}` and `{`) are tested.
- FC-027: a nested switch is tested. The handled node, `break`, has only the block parent that `TryGetFixableNodes` requires.
- FC-030: whole-document exact comparison.
- FC-031: the summaries of `ApplyCodeFixAsync`, `CanMoveBreak`, `UpdateLeadingTriviaIndentation`, and the new methods describe the new code. I found no `TODO` and no tracker number in source.
- FC-032: no compiled change affects other results.
- FC-037: no text-only claim.
- FC-046: each guard is a linear walk over one trivia list. No per-node recursion.

## Architecture findings

#2 is one: the decision of which comments that span lines withhold a line-moving fix has a shared owner in Core (`SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines`) and a private copy added by this diff (`RH7501…SpansSeveralLines`). Parity holds today: both count the same line terminators. #3 is the same pattern for the grouping of `///` lines in mode None: `DocumentationAnalysisUtilities.GetRootWithParsedDocumentation` and the RH7501 text emulation. The emulation is where #1's members (a) and (b) fail.

## Hints

- The change doc cites the maintainer's answers as given "(thoenissen/Reihitsu#1437, option A …)" and says "The maintainer chose both outputs (thoenissen/Reihitsu#1437)". The answers were given in the session, as recorded in `00-lead.md`, not on the issue, whose text is agent text. A reader who looks on #1437 finds no answer there. This is text only.

## Follow-up candidates

_None._ The pre-existing Parse-mode members (c) and (d) share #1's cause and are reported there.
