Role: auditor
Commit: 7736b2cfcd8e2f016738e084b5a6c891fdd74969
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from thoenissen/Reihitsu#1606, `00-lead.md` (decisions 9–13), `09-auditor.md`, `10-spec-author.md` through `13-spec-checker.md`, the RH3201 spec, the change doc, and the repair diff.

## Scope

Repair round 1, delta audit against `1d68826171d72cef345c2d6069e1442f7a660eee`. Head `7736b2cfcd8e2f016738e084b5a6c891fdd74969` is checked out and the tree is clean. `origin/main` is `725726300134da0351f5ffe60769816387b2b7c8`, the SHA in my prompt, and it is merged into the branch (`git merge-base --is-ancestor`). `scripts/lane-check.sh behavior-change` reports `confirmed`.

The repair diff matches the handovers. It has three files. `RH3201CommentsMustContainTextCodeFixProvider.cs` changes by +5/-40. `RH3201.md` changes the RH3201-008 trailing condition in two places. The change doc's *What* changes in one sentence. Two other files appear in `1d68826..HEAD`, `RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider.cs` and `squad/notes/2026-12-10-rh5114-shared-doc-comment-test.md`. Both come from the merge of `main` (7257263) and are not in `git diff 7257263 HEAD`. The repair did not grow into another surface and changed no requirement ID. The spec change is the clarification decision 11 routed, so the scope did not grow.

Previous findings:

- **#1 — closed.** `ApplyCodeFixAsync` now computes `FormattingTextAnalysisUtilities.GetLeadingWhitespaceRunStart(text, commentTrivia.FullSpan.Start, line.Start)` once. The line-start branch tests `whitespaceRunStart == line.Start`. The `else` branch uses the same value as its removal start. `IsSpacesAndTabs` and the private walk-back loop are deleted. Parity holds by trace. The Core helper walks back over `' '` and `'\t'` and is bounded by `line.Start`, the same set and bound as both deleted copies. So the run reaches `line.Start` exactly when every character of `[line.Start, commentStart)` is a space or a tab, the empty range included. That is what `IsSpacesAndTabs` returned. In the `else` branch it is the position the old loop computed.
- **#2 — closed.** The `removalStart > line.Start` conjunct is gone. The `else` branch now reads `IsFollowedDirectlyByCode(...) ? commentStart : whitespaceRunStart`. The `else` branch runs only when `whitespaceRunStart != line.Start`, that is `> line.Start`, so the old conjunct was always true there. The new form gives the same span in both outcomes.
- **#3 — closed.** RH3201-008 now reads "something other than whitespace follows the comment" and "Where nothing but whitespace follows the comment on that line". The change doc's *What* matches. This agrees with the code. Branch 1 takes a prefix and a suffix that are both `IsNullOrWhiteSpace`. A prefix of only spaces and tabs is `IsNullOrWhiteSpace`, so branch 2 is reached exactly when the suffix holds a non-whitespace character, which is RH3201-008's condition. On the last line, `char.IsWhiteSpace` and C# whitespace agree: both include tab, `\v`, `\f`, and the Zs class. The line terminators `\u0085`, ` `, and ` ` end the `SourceText` line and never fall inside `[commentEnd, lastLine.End)`.

No new finding. No test was added or changed in this round. The deleted code is provably equivalent, and the existing RH3201 tests pin every branch. Branch 1 is pinned by `EmptySingleLineCommentIsReportedAndFixed` and `FixOfBlockCommentSpanningSeveralLinesLeavesNoEmptyLine`. Branch 2 is pinned by the 20 RH3201-008 tests. The `else` branch is pinned with whitespace behind the comment (`EmptyCommentAfterStatementIsReportedAndFixed`, `FixOfCommentWithWhitespaceOnBothSidesRemovesTheWhitespaceInFrontOfIt`) and with code directly behind it (`FixOfCommentDirectlyInFrontOfAnIdentifierKeepsTheWhitespaceInFrontOfIt` and its tab, operator, and multi-line siblings). The implementer reports RH3201 63/63, analyzer 14610/14610, and architecture 282/282. The cleaner reports 0 warnings. I trusted those results and re-ran nothing, because no finding turned on them.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| _None._ | | | | | | | |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Only indentation in front of the comment (branch 2) | `[line.Start, commentStart)` through Core `GetLeadingWhitespaceRunStart`, spaces and tabs | branch 1's `IsNullOrWhiteSpace` prefix; RH3201-008 "only spaces and tabs" | It is the same owner and the same set as RH8303's fix, `TrailingCommaCodeFixHelper`, RH6008, and RH6017, and the same set as RH3201-008's leading side. Form feed, vertical tab, and NBSP in the prefix stay in the `else` branch, as before (decision 6) | holds |
| Trailing side, RH3201-008 versus RH3201-005 | `[commentEnd, lastLine.End)`, `IsNullOrWhiteSpace` | RH3201-008 "something other than whitespace" / "nothing but whitespace" | agrees after the rewording (#3) | holds |
| Removal start when code precedes the comment (`else`) | the backward run from the Core helper, or the comment start when `IsFollowedDirectlyByCode` | RH3201-005 bullet 2, RH3201-007 | The same span as before the repair, for both outcomes of the ternary | holds |
| Forward skip in branch 2 | `SkipSpacesAndTabs(commentEnd, lastLine.End)`, unchanged | RH3201-008 "the spaces and tabs between it and what follows it" | unchanged by the repair; a form feed in that gap is left unstated (decision 13) | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Backward run of spaces and tabs in front of a position | `src/Reihitsu.Core/FormattingTextAnalysisUtilities.cs` `GetLeadingWhitespaceRunStart`, used by RH3201 (now), RH8303's fix, `TrailingCommaCodeFixHelper`, RH6008, and RH6017. RH3201 keeps no copy. Pre-existing private copies outside the run: RH5104 `SkipLeadingHorizontalWhitespace` and `src/Reihitsu.Analyzer/Core/SameLinePrecedingWhitespaceAnalysis.GetSpan`'s loop | single owner within the run (#1 closed). The outside copies are follow-up candidates. Search: `rg -n "GetLeadingWhitespaceRunStart\|is \(' ' or '\\\\t'\)\|== ' ' \|\| .*== '\\\\t'" src --glob '*.cs'` |
| Forward skip of spaces and tabs | No public Core owner. Private copies: RH3201 `SkipSpacesAndTabs`, RH5104 `SkipTrailingHorizontalWhitespace`, RH5107 `SkipHorizontalWhitespace`, RH3004 `SkipIndentation`, and Core's private `SyntaxIndentationUtilities.GetIndentationEnd` | No shared owner exists for RH3201's copy to drift from, so this is not a finding. It is already a follow-up candidate (decision 12), which gains two members (below) |

## Assertion adequacy
_N/A — the repair adds and changes no test. The tests the first audit judged adequate are byte-identical, and they pin every branch the repair touched (see Scope)._

## Failure classes dismissed
The first audit's dismissals still hold for the unchanged behavior. For the repair delta:

- FC-001, FC-002, FC-003: The guards inspect the same spans with the same character sets as before. See Guard scope. Both sides of `whitespaceRunStart == line.Start` remain pinned: column 0 and indentation take branch 2, and code in front takes the `else` branch.
- FC-004, FC-005, FC-019, FC-020, FC-021: The removal spans are unchanged, so no comment, directive, or disabled text is newly reached.
- FC-006, FC-007, FC-008, FC-009: The output, the convergence, and the Fix All provider are unchanged.
- FC-010 to FC-014, FC-028 to FC-030, FC-038 to FC-043: no formatter call and no unsupported shape.
- FC-015, FC-016: #1 is closed. The sibling copies outside the run are follow-up candidates.
- FC-017, FC-033 to FC-035: no test changed.
- FC-018, FC-022 to FC-027, FC-036, FC-040, FC-044, FC-045: not reached by a text-span refactor with the same spans.
- FC-031: The `ApplyCodeFixAsync` summary and both inline comments still describe the code. The `else` comment explains the ternary's true side, and the false side's behavior is unchanged and was uncommented before.
- FC-032: The implementer's test runs came after the compiled change. The `main` merge touched only RH5114.
- FC-037: no text-only claim.
- FC-046: one bounded backward scan per fix, as before.

## Architecture findings
_None._ Finding 1's structure is repaired by reusing the Core owner.

## Hints
- The change doc's *Why* still says the maintainer decided "that the whitespace between the comment and what follows it goes with the comment". RH3201-008 and the code remove only spaces and tabs there. For `        /**/\f x++;` the code keeps `\f `, a shape decision 13 leaves unstated. The 00-lead.md summary of answer 1A says "a space". This text is not in the repair delta and is not a requirement, and the input is rare. If the doc is touched again, "the spaces and tabs" would match RH3201-008.
- From the first audit and still open: `        /**/ /**/` alone on its line has no test. It is not required.

## Follow-up candidates
- Decision 12's candidate (forward skip of spaces and tabs, no public Core owner) has two more private copies: `RH3004UseLambdaSyntaxCodeFixProvider.SkipIndentation` and Core's private `SyntaxIndentationUtilities.GetIndentationEnd`. The structural cause is one decision with several private owners.
- The backward run of spaces and tabs has a Core owner, `GetLeadingWhitespaceRunStart`. Two pre-existing private copies sit outside the run: `RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider.SkipLeadingHorizontalWhitespace` and the loop in `src/Reihitsu.Analyzer/Core/SameLinePrecedingWhitespaceAnalysis.GetSpan`. The structural cause is a shared helper with private copies (FC-015). This can be filed together with decision 12's candidate.
