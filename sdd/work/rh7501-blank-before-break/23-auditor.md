Role: auditor
Commit: 91e4b7e6a35165ff3745f4fca90c9dd58e2477de
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This audit covers the architecture refusal of lead decisions 15 and 16 (`00-lead.md`). It is the delta from e831446 (`17-auditor.md`) to head 91e4b7e.

State checks:
- The checkout is the head, and the tree is clean.
- `git ls-remote origin refs/heads/main` gives 725726300134…, and `git merge-base --is-ancestor` confirms it is merged.
- `scripts/lane-check.sh behavior-change`: confirmed.

The delta matches handovers 18–22:
- the RH7501 code fix (+7/−22): `CanMoveBreak` calls `CommentPositionUtilities.IsDocumentationComment`, the private `IsDocumentationCommentLine` is deleted, and two summaries are updated;
- the `…BlankLineTests` class;
- RH7501-004;
- the change doc;
- `sdd/work/`.

The scope did not grow: same component, no new type, a smaller production delta.

Evidence I ran:
- `scripts/apply-fix.sh RH7501` at the head on fixtures in `/tmp/aud23/in` and `/tmp/aud23/in2`, in Parse mode (the runner's default), under LF and CRLF.
- The same fixtures on `origin/main` (725726300134) in a temporary worktree, which I have since removed.
- LF and CRLF gave the same status and output shape in every arm.

I relied on the implementer's and the cleaner's build and test results and ran no test.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| #4 | closed for every member it listed | (a) `break; /** done */` is negative `case 6`. (b) `A(); /** about A */` is `case 2`. (c) `{ /** nothing to do */` is `case 3`. (d) is `case 8`. (e) is `case 7`, now a stated withholding. Each runs under Parse and None, LF and CRLF, through `VerifyNoCodeFixIsOffered(…, mode)`, which asserts on every marked diagnostic. The one predicate is now the shared owner, and the `///`-only copy is gone. The class comes back at a place #4 did not name; see #5. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | high | `RH7501…CodeFixProvider.CanMoveBreak`: no condition reads what follows the block's closing brace on its line. `ApplyCodeFixAsync` inserts the `break` behind the block and leaves `block.CloseBraceToken.TrailingTrivia` as it is. | FC-004, FC-040, FC-044, FC-016 | #4 | same requirement | **Mechanism:** #4's mechanism at a fifth place. In Parse mode the lexer keeps a documentation comment out of a token's trailing trivia, so a comment behind the block's `}` becomes the leading trivia of the next token, and `}`'s trailing trivia ends no line. The fix assumes the `}` ends its line, and the refusal names four places around the `break` but not this one. **Fails** (`apply-fix.sh`, Parse mode, LF and CRLF, status "fixed"): (a) `} /** after the block */`, followed by a blank line and `case 2:`. The result is `}                 break;` on one line, then `/** after the block */` at column 0 on the next line. The `break` is not "on a line of its own" (RH7501-004), and the comment moves from behind `}` to below the `break` (SHARED-FIX-003). (b) `} /// after the block`: the same result. (c) `} /** after` / `the block */`, a comment over several lines: the same, and the comment's first line goes to column 0. (d) `} case 2:` has no comment and shows the same cause: the result is `}                 break;`, then `case 2:` at column 0. (e) `} }`, where the switch's closing brace shares the line, fails the same way by trace. **Mode disagreement (FC-040):** in None mode, (a)–(c) are ordinary trailing trivia of `}` that end its line, so the fix is correct there. **Holds:** `}` alone on its line; `} // after the block` (run); `} /* x */` behind `}` (trace: its trailing trivia end the line); every member under None mode (trace); a documentation comment on its own line in front of `}`, or in front of `}` on its line, which stays in the block. **Pre-existing:** `origin/main` gives byte-identical output for (a), (c), and (d) (run), and the run does not change these outputs. It belongs to the run because it is the class decision 15 set out to refuse by its cause. The refusal lists places around the `break` (cells), not the cause, so this place escapes (`findings.md`, *Refuse by the cause, not by the cells*). Every member is rare: a documentation comment or code behind a block's `}` in a switch section. | Refuse the class by its cause. Withhold the fix when the block's closing brace is not the last token on its line, or a documentation comment stands behind it on its line. For example, `GetTriviaBehindTokenOnItsLine(closeBraceToken)` holds `CommentPositionUtilities.IsDocumentationComment`, or `closeBraceToken`'s trailing trivia end no line. The doc-comment half keeps both modes in agreement. State it in RH7501-004's first condition, next to "the block's closing brace is the first token on its line". Add no-fix tests for (a)–(d) under both modes, and keep `} // …` fixable as the boundary. If the lead judges the place outside the run, this finding becomes a follow-up candidate with this cause. |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A documentation comment at the `break` withholds the fix | Token in front of the `break` (its trailing trivia, plus the `break`'s first leading line when those end no line); the moving trivia; the statement's trivia behind the keyword; the `;` (trailing trivia plus `}`'s first leading line) | `CommentPositionUtilities.IsDocumentationComment` (kind, or text in mode None; `/**/` excluded; `/***` included) and the lexer's placement of documentation comments | Spans and kind agree for every place around the `break` (tests, both modes). The `/***` text rule over-refuses in Parse mode, where the parser reads it as an ordinary comment. Decision 16 states that and the test pins it | ok |
| The `break` lands on a line of its own behind the block | `}` must be the first token on its line, and nothing more | Where the lexer puts a documentation comment behind `}`; code behind `}` | Disagree: the end of `}`'s line is never inspected | #5 |
| A comment that moves spans several lines | unchanged since e831446 | unchanged | ok | ok |
| Directive or excluded code; blank line; line end | unchanged | Core owners | same | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A trivia is a documentation comment in every documentation mode | `rg -n "bool IsDocumentationComment\w*\(" src` finds `CommentPositionUtilities.IsDocumentationComment` (Analyzer/Core), which RH7501 now uses. It builds on `SyntaxTriviaUtilities.IsDocumentationCommentTrivia` (Core, kind only) and `DocumentationAnalysisUtilities.IsDocumentationLine` (`///` text). The private RH7501 copy is deleted. | one owner (#4's second-owner part closed) |
| A comment that spans lines withholds a line-moving fix | `SyntaxNodeUtilities.GetStringsAndCommentsSpanningLines` | one owner, unchanged |
| Line end / blank line | `SyntaxTriviaUtilities.EndsLine`, `TokenGapAnalysis.IsBlankLine` | unchanged |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `NoCodeFixWhenADelimitedDocumentationCommentStandsAtTheBreak` (cases 1–8; LF/CRLF × Parse/None) | The fix is withheld for every marked diagnostic, and the diagnostic stays | Any marked diagnostic gets an action | `VerifyNoCodeFixIsOffered(…, mode)`, which asserts per diagnostic. The 12 red rows of `19-test-implementer.md` show it failing. | adequate |
| `NoCodeFixWhenADelimitedCommentThatStartsWithThreeStarsStandsAtTheBreak` | `/***` counts as a documentation comment in both modes | Action offered in either mode | same | adequate |
| `NoCodeFixWhenADocumentationCommentStandsBehindTheStatementInFrontOfABlankLineAndTheBreak` (+ cases 3–4) | `A(); /** about A */` withholds the fix even when a blank line follows | Action offered | same | adequate |
| `VerifyCodeFixMovesBreakAtAnEmptyDelimitedComment` | `/**/` is not a documentation comment: it moves behind `break;` and stays behind `A();` (FC-003 boundary) | Fix withheld, or output differs | `VerifyCodeFixWithDocumentationMode` (exact output, Fix All, re-analysis) | adequate |
| `VerifyCodeFixKeepsDocumentationCommentAndMultiLineCommentThatStayInTheBlock` (+ case 3, now both modes) | A staying `/** */` above a blank line does not withhold the fix; exact output | Withheld, or a byte differs | same | adequate |
| `VerifyCodeFixMovesOneLineCommentsWhetherOrNotAMultiLineCommentStaysAboveThem` (`/** */` → `/* */` in case 1) | A one-line delimited comment moves with the `break` | Output differs | `VerifyEachCodeFixWithEndOfLine` | adequate. The input change keeps the test's subject, and the `/** */` variant is pinned as no-fix by case 1 of the negative test |
| none | A documentation comment or code behind the block's `}` | — | — | missing (#5) |

Visible output (check 10): the new withholdings, including the `/** */` cases that used to be fixed correctly, are withholdings for a rare input class (`maintainer.md`, *What reaches the maintainer*; decisions 15 and 16). The positive outputs follow RH7501-004 and the maintainer's Q1-A and Q2-A answers: the staying `case 3`, the `/**/` cases, and the `/* */` case 1. The rule page is unchanged by the delta. Nothing is undecided.

## Failure classes dismissed

Only the delta is assessed. The dismissals of `10-auditor.md` and `17-auditor.md` still stand where the code is byte-identical.
- FC-001, FC-002: covered in Guard scope. The only gap is #5.
- FC-003: `/**/` and `////` are the boundaries on the non-documentation side; a staying `///` and `/** */` above a blank line are the boundaries on the staying side. All have tests.
- FC-005, FC-019, FC-020: the directive guard is unchanged.
- FC-006, FC-022–FC-026, FC-029, FC-036, FC-045: no token is built or typed.
- FC-007, FC-008: the fix still converges in one pass, and Fix All is unchanged.
- FC-009: every offered action moves the `break`.
- FC-010–FC-014, FC-028, FC-038–FC-043: the fix does not call the formatter.
- FC-015: covered in Policy ownership; there is one owner now.
- FC-017, FC-033–FC-035: the tests assert exact output, or withholding per diagnostic, under LF, CRLF, and both modes. The red run in `19-test-implementer.md` shows the new tests can fail. The expected values come from the spec, not from patched code.
- FC-018, FC-030: this is not a naming fix, and the tests compare the whole document exactly.
- FC-021: end-of-line comments behind the token in front and behind `break;` have tests. Behind `}`, the class fails (#5).
- FC-027: the handled node and its parents are unchanged.
- FC-031: the summaries of `CanMoveBreak` and `GetTriviaBehindTokenOnItsLine` describe the new code. No `TODO` and no tracker number appears in the source or test diff.
- FC-032: no earlier project result is reused.
- FC-037: there is no text-only claim.
- FC-046: one more predicate call per trivia, over the same linear walk.

## Architecture findings

#5 repeats #4's class. The decision is which trivia stand behind a token on its line. It fails between the RH7501 fix and the C# lexer, which in Parse mode puts a `///` or `/** */` comment behind code into the next token's leading trivia.

Decision 15 fixed the comment *kind*: one shared predicate covers both forms. But it kept the *places* as a list of four positions around the `break`. The block's closing brace, behind which the fix inserts the `break`, is a fifth position that the list misses, so the refusal is still by cells (`findings.md`, *Refuse by the cause, not by the cells*). The places that show it are members (a)–(c) of #5.

Member (d) shows that the deeper cause needs no comment at all: the fix assumes that the block's `}` ends its line. One cheap check on `}`'s line covers every member.

## Hints

- `/***` counts as a documentation comment by SHARED-COMMENT-001's text rule, which the shared owner implements, while the Parse-mode lexer reads it as an ordinary comment. For RH7501 this only over-refuses a rare shape (decision 16). Whether SHARED-COMMENT-001's text rule should follow the lexer for `/***` is outside the run, and I did not check it against the rules that own it.

## Follow-up candidates

_None_ beyond #5, which carries its own cause. If the lead decides #5 is outside the run, it becomes the follow-up: "RH7501 fix: the `break` is inserted on the block's `}` line when `}` is not the last token on its line, or when a documentation comment follows it (Parse mode); pre-existing on main; refuse by checking the end of `}`'s line".
