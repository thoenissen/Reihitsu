Role: auditor
Commit: e831446dae5dcb41f1803455186beb430746f266
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This audit covers the repair delta from b5d1349 (`10-auditor.md`) to head e831446. `origin/main` is 7257263 (`git ls-remote` confirms 725726300134…). It is merged: `git merge-base --is-ancestor` is true. The checkout is the head, and the tree is clean. `scripts/lane-check.sh behavior-change`: confirmed.

The repair diff matches handovers 11–16:
- one production file, the RH7501 code fix. It uses `SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines` and adds the `///` withholding through the new `GetTriviaBehindTokenOnItsLine`. `SpansSeveralLines` and `HoldsConsecutiveDocumentationCommentLines` are deleted.
- the `…BlankLineTests` class.
- RH7501-004.
- the change doc.
- `sdd/work/`.

The scope did not grow: same component, no new type, a smaller production delta (+30/−59).

Evidence I ran: `scripts/apply-fix.sh RH7501` on fixtures in `/tmp/aud17/in` and `/tmp/aud17/in2`, at the head, in Parse mode (the runner's default), under LF and CRLF. LF and CRLF gave the same status and output shape everywhere. I relied on the cleaner's build and test results (118/118) and ran no test.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| #1 | closed | Every member it listed now has a no-fix test under Parse and None, LF and CRLF. (a) is `NoCodeFixWhenDocumentationCommentLinesStandInsideTheBreakStatement`. (b) and (d) are `NoCodeFixWhenDocumentationCommentLinesFollowTheBreakStatement`. (c) is `NoCodeFixWhenADocumentationCommentStandsAtTheBreak` `case 4`. The class comes back in a member #1 did not name; see #4. |
| #2 | closed | `SpansSeveralLines` is deleted. `CanMoveBreak` calls `GetStringsAndCommentsSpanningLines(breakStatement, movingSpan)`. The span runs from the first moving trivia, or the keyword, to `breakStatement.FullSpan.End`, the same span the private copy inspected. Staying trivia ends before the blank-line run, so it does not overlap. |
| #3 | closed | The mode-None `///` grouping emulation and the line-end trimming are deleted. Every `///` at the `break` is refused by kind or text (decision 11). |
| Hint (change doc cites #1437 for the answers) | closed | The change doc now says the answers were given in the session chat (lines 28, 359, 363). |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | high | `RH7501…CodeFixProvider.CanMoveBreak` (the `IsDocumentationCommentLine` check over `GetTriviaBehindTokenOnItsLine(previousToken)` and `GetTriviaBehindTokenOnItsLine(lastBreakToken)`) and `ApplyCodeFixAsync` | FC-004, FC-040, FC-044, FC-016 | #1 | same requirement | **Mechanism:** in Parse mode the lexer leaves a documentation comment of either form (`///` or `/** */`) out of a token's trailing trivia, so it becomes the leading trivia of the next token. The round 2 refusal names the comment by its `///` text, so a `/** */` documentation comment behind code reaches the trivia split as the `///` members of #1 did. **Fails (Parse mode, LF and CRLF, `apply-fix.sh` "fixed"):** (a) `break; /** done */`: `/** done */` stays in the block at column 0, and the moved `break;` keeps no line end, so it joins the next token: `break;         }`. That breaks "a comment behind it on its line MUST move with it" and relocates the comment (SHARED-FIX-003). (b) `A(); /** about A */` / `break;`: the result is `A();                 }` with `/** about A */` and `break;` below the brace. The comment of the token in front moves away from it, which breaks "a comment that starts on that token's line belongs to that token and stays behind it", and `}` joins `A();`'s line. (c) `{ /** note */` / `break;` (the only statement): the result is `{                 }`, and the comment moves, same as (b). (d) `break; /** a` / `b */` (multi-line behind `;`): `/** a` goes to column 0 in the block, `b */` keeps its column, and `break;         }` is joined. The multi-line check misses it because the comment is the leading trivia of `}`, outside `breakStatement.FullSpan`. (e) `A(); /** about` / `A */` / `break;`: the fix is withheld in Parse mode (the comment lands in the moving trivia). RH7501-004 says the comment stays with `A();` and the fix is offered, which is what happens in None mode, so the two modes disagree (FC-040). This direction is safe. **Holds:** `A(); /** about A */`, blank line, `break;` (the comment stays behind `A();`); `break /** x */;`; `/** y */ break;`; `/** z */` on its own line above `break;`; `break; /*** done */` (the parser does not read it as documentation); every `/** */` member in None mode by trace (there it is ordinary trailing trivia, as the existing `/* */` tests pin); every `///` member of #1 and of decision 14 (tests). Each failing member is a rare input class: a `/** */` comment behind code in a method body. RH8401 does not report it (RH8401 non-goals). | Refuse the class by its cause, not by comment text. Withhold the fix when the trailing trivia of the token in front of the `break`, or of the `break`'s last token, ends no line. That is where the parser put a documentation comment, and it is the parser's computed result, not a model of it (FC-044). Or decide "is a documentation comment in every mode" through the existing owner `CommentPositionUtilities.IsDocumentationComment` (`///` and `/** */`), not through the `///`-only private predicate. Either way, RH7501-004's fourth condition names `/** */` too, and (e) becomes a stated withholding. Add no-fix tests for (a)–(d) under both modes. |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A comment that moves spans several lines | `GetStringsAndCommentsSpanningLines(breakStatement, [first moving trivia or keyword, statement FullSpan end))` | What `ApplyCodeFixAsync` moves: the moving trivia and the whole statement | Spans equal. A comment the parser put into `}`'s leading trivia on the `break`'s line is outside both, but the fix leaves it in place | ok for this decision; member (d) of #4 is the placement decision below |
| A `///` comment at the `break` | Token in front: its trailing trivia, plus the first line of the `break`'s leading trivia when the trailing trivia end no line; the moving trivia; the statement's trivia behind the keyword; the `;` trailing trivia, plus the first line of `}`'s leading trivia | Where the parser places a documentation comment behind code (next token's leading trivia), for `///` and `/** */` alike | Span agrees; the kind filter is narrower than the parser's rule (`///` only) | #4 |
| Comment behind the token in front stays / comment behind `break;` moves | Trailing trivia of the token (what stays or moves) | Parser placement of documentation comments | Disagree for `/** */` in Parse mode | #4 |
| Directive or excluded code | unchanged from round 1 | unchanged | ok | ok |
| Blank line / line end | unchanged (`TokenGapAnalysis.IsBlankLine`, `SyntaxTriviaUtilities.EndsLine`) | Core owners | same | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A comment that spans lines withholds a line-moving fix | `SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines` (Core). Used by RH3004, `SyntaxIndentationUtilities`, and now RH7501 | one owner (#2 closed) |
| A trivia is a documentation comment in every documentation mode | `CommentPositionUtilities.IsDocumentationComment` (Analyzer/Core: `///` by kind or text, `/** */` by kind or text); `RH7501…IsDocumentationCommentLine` (`///` only, by kind or text) | Two owners. The RH7501 copy is the narrower one, and #4 escapes there. The RH7501-004 text restricts the decision to `///`, so code and spec agree, but the spec's restriction is the gap |
| How `///` lines group in mode None | `DocumentationAnalysisUtilities.GetRootWithParsedDocumentation` only | one owner (#3 closed) |
| A `///` line read as text | `DocumentationAnalysisUtilities.IsDocumentationLine`, reused | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `NoCodeFixWhenADocumentationCommentStandsAtTheBreak`, `…BelowABlankLineWouldMoveWithTheBreak`, `…BehindTheStatementInFrontOfABlankLineAndTheBreak`, `…BehindTheOpeningBraceOfABlockThatHoldsOnlyTheBreak`, `NoCodeFixWhenDocumentationCommentLinesStandInsideTheBreakStatement`, `…FollowTheBreakStatement`, `NoCodeFixWhenTwoDocumentationCommentLinesWouldMoveWithTheBreak` (LF/CRLF × Parse/None) | The fix is withheld for every marked diagnostic, and the diagnostic is still reported | An action is registered for any marked diagnostic | `VerifyNoCodeFixIsOffered(…, mode)`, which checks each diagnostic (the round 2 red failures named each one) | adequate; no `/** */` member (#4) |
| `VerifyCodeFixKeepsDocumentationCommentAndMultiLineCommentThatStayInTheBlock` | Exact RH7501-004 output for the staying `///` and `/* */` | Any byte differs under LF or CRLF; Fix All differs | `VerifyEachCodeFixWithEndOfLine` | adequate |
| `VerifyCodeFixKeepsDocumentationCommentAboveABlankLineInTheBlock`, `VerifyCodeFixMovesACommentOfFourSlashesWithTheBreak` (both modes) | The staying `///` and `////` do not withhold; exact output (FC-003 boundary) | Fix withheld, or output differs | `VerifyCodeFixWithDocumentationMode` (markup `Verify` with Fix All and re-analysis, parse-options transform) | adequate |
| `NoCodeFixWhenACommentThatSpansSeveralLinesWouldMoveWithTheBreak` (two-`///` case removed) and the other multi-line no-fix tests | Withheld for multi-line `/* */` and `/** */` that move | Action registered | `VerifyNoCodeFixIsOffered` | adequate; the outputs pin the helper switch of #2 |

## Failure classes dismissed

Only the delta is assessed. Round 1 dismissals stand where the code is byte-identical (`10-auditor.md`).
- FC-001, FC-002: the new guard's span is in the Guard scope table. Its only gap is the kind filter (#4).
- FC-003: `////` and staying `///` are the boundaries next to the withholding. Both have tests.
- FC-005, FC-019, FC-020: the directive guard is unchanged.
- FC-006, FC-022–FC-026, FC-029, FC-036, FC-045: no token is built or typed.
- FC-007, FC-008: the fix still converges in one pass, and Fix All is unchanged (tests).
- FC-009: every offered action moves the `break`.
- FC-010–FC-014, FC-028, FC-038–FC-043: the fix does not call the formatter.
- FC-015: covered in Policy ownership (#2 closed; the second owner of the documentation-comment predicate is part of #4).
- FC-017, FC-033–FC-035: the new tests assert exact output or per-diagnostic withholding under LF, CRLF, and both modes. The red run (`12-test-implementer.md`) and the old-provider fail check (`14-test-implementer.md`) show the tests can fail.
- FC-018, FC-030: not a naming fix; whole-document exact comparison.
- FC-021: end-of-line comments behind the token in front and behind `break;` are the subject of #4. `//` and `/* */` hold (tests).
- FC-027: the handled node and its parents are unchanged.
- FC-031: the summaries of `CanMoveBreak`, `GetTriviaBehindTokenOnItsLine`, `IsDocumentationCommentLine`, and `UpdateLeadingTriviaIndentation` describe the new code. I found no `TODO` and no tracker number in the source diff.
- FC-032: no earlier project result is reused.
- FC-037: no text-only claim.
- FC-046: `GetTriviaBehindTokenOnItsLine` and `DescendantTrivia(span)` are linear walks over one statement's trivia.

## Architecture findings

#4 repeats #1's class. The decision is which trivia stand behind a token on its line, and so whether a comment stays with the token in front or moves with the `break`. It fails between the RH7501 fix's trivia split and the C# lexer's placement of documentation comments, which in Parse mode puts `///` and `/** */` behind code into the next token's leading trivia. Round 2 refused the class by a list of comment texts (`///`). That list misses the other documentation-comment form, so it is a refusal by cells, not by cause (`findings.md`, *Refuse by the cause, not by the cells*; FC-044). The places that show it are members (a)–(e) of #4. The cheap cause check reads the parser's result: the trailing trivia of the token in front, or of the `break`'s last token, ends no line. The shared predicate `CommentPositionUtilities.IsDocumentationComment` already decides both forms in every mode.

## Hints

_None._

## Follow-up candidates

_None._ Members (a)–(d) of #4 share the cause of #1 and are reported there, not as pre-existing finds. I did not run them on `main`.
