Role: auditor
Commit: 7db82014ab662fbd39f0659afc164bb7532adb15
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head 7db82014ab662fbd39f0659afc164bb7532adb15 (checked out, clean tree). Base `origin/main` f487f27d9a2684c3c4de9d737c994c40810cfc2e, an ancestor of the head. Diff `git diff f487f27…HEAD`: change doc `sdd/changes/2026-12/blank-line-after-directives.md`, `sdd/specs/shared/statement-blank-lines.md` (SHARED-STMT-004 bullet, new SHARED-STMT-006, `Uses`), `requirement-ids.txt`, two production files (+10/-3), two test files (23 methods, 44 cases), and the handovers. This matches what 01–07 describe. `git diff 224bf54 75c3bec -- tests` and `git diff 75c3bec HEAD -- src tests` are empty: the implementer changed no test, and nothing changed the code after the implementer's test runs (FC-032 does not apply). `scripts/lane-check.sh behavior-change --base f487f27…`: confirmed.

Issue thoenissen/Reihitsu#1447 (`agent-filed`). Its goals are met, as adjusted by the maintainer's answers in `00-lead.md`. The statement fixes put the blank line behind the last directive when a directive opens the gap. They never put it directly in front of a directive: in a comment-opened gap it goes above that comment (answer 5B). The issue's "fix and formatter would undo each other" claim and its "one placement for every caller" proposal were dropped with reasons (decisions 2–3, change doc *Alternatives*). The issue names RH5011-002 under context. The RH5011 placement is outside the shared base and stays a follow-up candidate.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

### Check-by-check evidence

1. **Against the specs.** `StatementShouldBePrecededByABlankLineCodeFixProviderBase.ApplyCodeFixAsync` passes `SyntaxTriviaUtilities.IsFollowedByDirective(firstToken.LeadingTrivia)` as `behindLeadingDirectives`. In the line-break branch, `TryInsertBlankLineBefore` then inserts at `FindIndexAfterLeadingDirectives`, which is behind the last trivia with `IsDirective`; that trivia already holds the line's line break. Otherwise it inserts at index 0. This is SHARED-STMT-006's condition and placement, and the SHARED-STMT-004 bullet's comment side.
   - The move branch cannot see a directive: a directive starts its line, so a directive in the gap means a line break outside any comment.
   - "MUST NOT insert directly in front of a directive" holds in every branch. Behind the last directive, the next content is a comment, because SHARED-STMT-003 leaves the statement unreported otherwise. Index 0 sits in front of a comment, or there is no directive.
   - Spec examples 1–3 are in the tests verbatim, with the same markup.
   - I traced every skeptic cell (2–25 of `02-skeptic.md`, with cell 12's expected output now B) to a test or to the static argument in `04-test-implementer.md`.
2. **Failure classes.** See *Failure classes dismissed*. The classes that reach the change are FC-003, FC-004, FC-007, FC-008, FC-013, FC-016, FC-017, FC-019, FC-020, FC-021, FC-026, FC-033, FC-034 and FC-035. I traced or constructed each one, and none fails.
   - Fixtures under `/tmp/aud1447/` cover shapes no test pins:
     - a multi-line `/* x … y */` trailing the previous statement and spanning into the gap, then a directive;
     - a statement inside the `#else` branch behind `#if NEVER`/`#elif X`;
     - a two-line `/* a … b */ if` glued to the statement behind `#endif`;
     - `#line 20` and `#nullable enable`;
     - an indented `    #pragma`, and two comments behind `#endif`;
     - RH5006 `await foreach` behind `#if X`/`#endif`/`// c`;
     - comment-opened gaps whose opening comment is a `///` or a single-line `/* */`;
     - RH5029 in a comment-opened gap.
   - `scripts/compile-fixture.sh`: every fixture compiles. `scripts/apply-fix.sh RH5002`, `RH5006`, and `RH5029`, under LF and CRLF: each fix converges, keeps its line endings, and places the blank line as SHARED-STMT-006 and SHARED-STMT-004 state.
   - `scripts/format.sh` on copies of the inputs puts the formatter's blank line in the same place in every gap the fix edits. The only other differences come from requirements outside the run: the blank line after `}`, using order, and the final newline. So FC-013 holds on these cells too.
3. **Classes, not instances.** No defect was confirmed.
4. **Guard scope.** See the table.
5. **Policy ownership.** See the table.
6. **Assertion adequacy.** See the table.
7. **Code quality.** The change reuses two existing Core helpers and keeps the existing flag, so it adds no new owner, coupling, or type. Its cost is linear in the leading trivia, which it scans twice (FC-046 matrix: holds). The XML summary of `ApplyCodeFixAsync` and the `behindLeadingDirectives` parameter doc describe the new code. A pre-existing imprecision in the `TryInsertBlankLineBefore` summary is under *Hints*.
8. **Comments.** No `TODO`, no commented-out code, and no tracker number in the added source or test lines (`rg` over the added lines).
9. **Scope.** The lane check is confirmed. No path outside the issue's surface changed. RH5030, RH3208, RH5011, the formatter, and the rule pages are untouched.
10. **Visible output is decided.** Cases 1–4 of the change doc and the comment-opened side are decided by answers 1A–4A and 5B, recorded in `00-lead.md` *Maintainer answers* and in the change doc's *Decisions*. The other expected values follow the answered pattern, whose reason gives one output: the blank line goes behind the last directive whatever its kind, and the comments in front of it stay as written. These values are `#else`, `#nullable`, `#region`, an indented directive, three directives, an identical directive twice, a comment between two directives, `///` and `/** */` behind a directive, a switch section, a previous `}`, and the two-line `/* */` opening the gap. The change doc's *Decisions* records that pattern under *The boundary is the last directive trivia, of any kind*, next to the answers. No rule page changed. RH5002's page sentence ("When a comment sits directly above the statement, the blank line is placed above that comment") holds for both sides.
11. **Cost of special cases.** The production change is one cheap trivia check. It adds no guard for a rare class, and no clause that serves a shape `unsupported-syntax.md` declares. The `#region`-inside-member placement comes from the same code path, with no guard of its own.
12. **Structure.** See *Architecture findings*.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether the statement fix puts the blank line behind the last directive (SHARED-STMT-006) or at the start of the gap (SHARED-STMT-004) | `firstToken.LeadingTrivia`, first trivia that is neither whitespace nor end-of-line (`IsFollowedByDirective`) | Analyzer (`StatementShouldBePrecededByABlankLineAnalyzerBase.OnStatement`): `previousToken.TrailingTrivia ++ firstToken.LeadingTrivia`, last content trivia not a directive (`IsPrecededByDirective`) and blank-line count 0 | The fix's span is the suffix of the analyzer's gap behind the previous token's trailing trivia. That trailing trivia cannot hold a directive, so the directive content of both spans is identical. The spec states explicitly that a trailing `// t` or `/* */` does not open the gap (spec example 2 `N`, and my multi-line trailing `/* */` fixture). For every keyword-based `GetPreviousToken` override (RH5001–RH5019, RH5021, RH5029), the keyword's previous token is the first token's previous token, because a statement in a block or switch section that compiles has no attribute or label in front of its keyword. RH5005/RH5006 use `await` | holds |
| Same decision, formatter side | — | `BlankLineEditor.EnsureBlankLineUnlessPrecededByDirective`: always `FindIndexAfterLeadingDirectives`, after FMT-BLANK-011 has put a blank line above a comment that opens the gap (which then satisfies `HasBlankLineBeforeToken`) | The formatter's composite outcome equals the fix's condition in every cell checked: the two parity tests, plus `format.sh` on 9 extra fixtures, the comment-opened `///`, `/* */`, `//`, and two-line `/* */` included | holds |
| Insertion index | the whole leading trivia, last `IsDirective` | `FindIndexAfterLeadingDirectives`, shared with `BlankLineEditor` (two sites), RH5030, and RH3208 | one helper | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Index behind the last leading directive | `SyntaxTriviaUtilities.FindIndexAfterLeadingDirectives` (Core). Callers: `BlankLineCodeFixUtilities.TryInsertBlankLineBefore`, `BlankLineEditor.EnsureBlankLineAfterClosingBrace`, `BlankLineEditor.EnsureBlankLineUnlessPrecededByDirective` | one owner |
| "First content trivia is a directive" | `SyntaxTriviaUtilities.IsFollowedByDirective` (Core). Callers: `StatementShouldBeFollowedByABlankLineAnalyzerBase`, the statement fix base. `rg "\.IsDirective\b" src` finds no private copy of this decision | one owner |
| Blank line in front of a statement in a fix | `BlankLineCodeFixUtilities.TryInsertBlankLineBefore`. Callers: the statement base (20 providers, all constructor-only), RH5030, RH3208. RH5011 inserts below `break` with its own code: it is the only other blank-line inserter for a statement gap (`rg StatementShouldBeFollowedByABlankLineAnalyzerBase`), and a recorded follow-up candidate | one owner; RH5011 pre-existing and out of scope |
| Where the blank line goes in a gap with directives (stated in specs) | FMT-BLANK-016, SHARED-AFTERBRACE-001, SHARED-STMT-006 | Three statements. SHARED-STMT-006 differs on purpose: a comment-opened gap gets its blank line above that comment, which is answer 5B. Its `Why` names the formatter mechanism (FMT-BLANK-011 with FMT-BLANK-001) that gives the same outcome, and the code has one owner. The divergence from SHARED-AFTERBRACE-001 in a comment-opened gap behind `}` is the recorded RH5030 follow-up. Justified |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5002 `SpecExampleFixInsertsBlankLineBehindLastDirectiveThatOpensTheGap` | SHARED-STMT-006 example 1: behind `#endif` (inactive group), behind `#endif` closing the active `#else`, behind `#if !NEVER` | the blank line in any other position, a dropped or moved directive or disabled text, Fix All differing, wrong line endings after any single fix | `VerifyEachCodeFixWithEndOfLine`, LF+CRLF (exact text after each raw fix, verifier including Fix All and re-analysis) | adequate |
| RH5002 `SpecExampleBlankLineGoesAboveCommentThatOpensTheGapAndBehindDirectiveThatOpensIt` | both sides of the condition (FC-003, FC-021) | `M` behind `#pragma`, or `N` above `#pragma` | same | adequate |
| RH5002 `VerifyFixInsertsBlankLineAboveCommentThatOpensTheGapInFrontOfConditionalGroup`, `…AboveMultiLineBlockCommentThatOpensTheGapInFrontOfDirective` | comment-opened gap: above the first comment (5B) | the blank line behind `#endif`/`#pragma` | `VerifyCodeFixWithEndOfLine`, LF+CRLF (verifier plus exact raw text) | adequate |
| RH5002 directive-kind and position tests (`…BehindEndIfOfEmptyConditionalGroup`, `…WhenDisabledTextHoldsEmptyLine`, `…WhenCommentStandsInsideTheGroup`, `…BehindSecondOfTwoPragmaDirectives`, `…BehindLastOfThreeDirectives`, `…BehindSecondOfTwoIdenticalDirectives`, `…BehindElseDirective…`, `…BehindNullableDirective`, `…BehindRegionDirectiveInsideMember`, `…BehindIndentedEndIfDirective`) | behind the last directive, whatever its kind, count, or indentation (picking-the-last matrix, FC-026) | the blank line behind the first or middle directive, or in front of one | same | adequate |
| RH5002 comment-shape tests (`…AboveBlockCommentStartingStatementLine`, `…AboveMultiLineBlockComment`, `…AboveDocumentationComments`) | comments behind the directive stay below the blank line, glued and own-line, `///` and `/** */` | the blank line between comment and statement, or in front of the directive | `VerifyCodeFixWithEndOfLine` / `VerifyEachCodeFixWithEndOfLine`, LF+CRLF | adequate |
| RH5002 `…InsideSwitchSection`, `…WhenPreviousStatementEndsWithClosingBrace` | the parents block and switch section, and RH5030's placement for the same gap | the blank line in front of the directive | `VerifyCodeFixWithEndOfLine`, LF+CRLF | adequate. RH5030's side is pinned by its own tests |
| RH5002 `VerifyFixMatchesFormatterWhenDirectiveOpensTheGap`, `…WhenCommentOpensTheGapInFrontOfDirective` | fix output equals whole-document formatting (FC-013) | `Format(input)` differs from the fix result | `VerifyCodeFixMatchesFormatter`, LF only | adequate for parity. The CRLF placement of the same shapes is pinned exactly by the tests above |
| RH5008 `SpecExampleFixInsertsBlankLineBehindPragmaDirectiveThatOpensTheGap`, `VerifyFixInsertsBlankLineBehindEndIfOfInactiveConditionalGroup` | SHARED-STMT-006 example 3, change-doc case 4, a second rule over the shared base | the blank line in front of the directive | `VerifyCodeFixWithEndOfLine`, LF+CRLF | adequate |

These tests were written before the fix: 39 of 44 cases were red, all on blank-line placement only (FC-035). The other 18 rules are covered by the static argument in `04-test-implementer.md`: every provider is constructor-only and the placement has one call site. I re-ran `apply-fix.sh` for RH5006 (`await foreach`) and RH5029 and found no difference.

## Failure classes dismissed

- FC-001, FC-002: see *Guard scope*. "Opens the gap" is an explicit condition, and the spans agree.
- FC-005: the guard reads directives by `IsDirective`, not through a comment guard.
- FC-006, FC-022–FC-025, FC-036, FC-045: the fix inserts one line break into trivia. No token, literal, name, or type is touched.
- FC-009: the fix is offered only where the analyzer reports, and it always inserts in that case. The withholding path (`CanInsertBlankLineBefore`) is unchanged and unreachable with a directive in the gap.
- FC-010–FC-012, FC-038–FC-043: no formatter phase, precheck, or unsupported shape changed, and the fix does not call the formatter.
- FC-014: no new rule.
- FC-015, FC-016: one owner per policy (table above). The 20 sibling providers share the call site.
- FC-018: no rename.
- FC-027: the parents are block and switch section only (SHARED-STMT-002). The decision reads the first token's leading trivia only, so nesting and statement form do not reach it.
- FC-028: the fix does not format.
- FC-029: no key/value layout.
- FC-030: the fix edits only the reported statement's leading trivia.
- FC-031: the changed summary and parameter doc describe the new code (see *Hints* for an unchanged summary).
- FC-032: no code change after the test runs.
- FC-037: no text-only claim.
- FC-040: a `///` or `/** */` is not a directive in any documentation mode. The comment-opened index 0 is the same in both modes.
- FC-044: the guard models no computed result. It reads trivia kinds.
- FC-046: linear scans of one trivia list.

## Architecture findings

_None._ The placement has one Core owner, shared by the formatter and every fix. The condition is one cheap check on a Core helper. The fix's comment-opened outcome matches the formatter by spec decision, not by predicting a later phase.

## Hints

- `BlankLineCodeFixUtilities.TryInsertBlankLineBefore` has a summary that says "one line break is inserted into the token's leading trivia, so every comment in front of the token stays with it below the new blank line". With `behindLeadingDirectives: true` and a comment between two directives (`#pragma …` / `// x` / `#pragma …` / `// y` / `if`, which `VerifyFixInsertsBlankLineBehindLastOfThreeDirectives` pins), `// x` stays above the new blank line. The statement is pre-existing: it was already imprecise for RH5030 and RH3208, and the run changed only that method's parameter doc. It is comment-only, and the lead may take it as an adjacent text fix.

## Follow-up candidates

The two candidates in `00-lead.md` stand. I did not re-verify them.
- RH5011: a trailing comment on the `break` line with a directive below it (`01-spec-author.md`).
- RH5030: a comment-opened gap behind `}` (`02-skeptic.md`).

No new candidate.
