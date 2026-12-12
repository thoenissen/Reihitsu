Role: auditor
Commit: 3b64728add5673b41deddf39f96156685a6cb800
Verdict: findings

My prompt named no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, handovers 01 to 08, the change doc `sdd/changes/2026-12/chained-members-fix-order.md`, the spec diff, and the diff.

## Scope

Full audit. Head `3b64728` (checked out, clean). Base `origin/main` = `3f39893`, which matches the prompt's `ls-remote` SHA. HEAD contains it (`git merge-base --is-ancestor`). The diff matches the handovers: two production files (`BlankLineCodeFixUtilities.cs`, `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs`), the specs and change doc that 02/04 name, and the tests that 05 lists. `scripts/lane-check.sh behavior-change` reports `confirmed`.

How I checked: static tracing of `TryGetMemberColumn`, `FormatMemberOnLinesOfItsOwnAsync`, `BreakGaps`, the empty-type base, and `EmptyTypeDeclarationSemicolonAnalysisUtilities.BuildTriviaBehindRemovedSemicolon`, `IndentLineStart`, and `PutsWhatFollowsSemicolonAtLineStart` (not in the diff). I also ran `scripts/apply-fix.sh`, under LF and CRLF, on fixtures in `/tmp/aud/` (since deleted), both at head and in a temporary `origin/main` worktree (since removed).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Analyzer.CodeFixes/Base/EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs`, `ApplyCodeFixAsync` (line 77, null passed on to `RemoveSemicolonBehindClosingBrace` at line 79) and the `memberColumn` param doc (lines 182-186) | FC-001, FC-002 | – | PR-introduced | When the chain's line does not begin with a member, `memberColumn` is now `null`. `BuildTriviaBehindRemovedSemicolon` then skips `IndentLineStart`, which removes the whitespace behind the semicolon. The guard (`PutsWhatFollowsSemicolonAtLineStart`) does not cover exactly that branch: it returns false when only whitespace stands behind the semicolon and the next token is end-of-file. So the fix is offered there, and the whitespace is no longer removed. Counterexample (RH5412, the file ends behind `;   ` with no line break): `using System; class A` / `{` / `} // note` / `;   `. On `main` the result is `using System; class A; // note` + line break. At head it is `using System; class A; // note` + line break + `   ` (a line holding only whitespace, no final newline). Same with `/* x` / ` */ class A` / `{` / `} // note` / `;   `. Both verified with `apply-fix.sh RH5412` at head and on `main`, LF and CRLF. The class: a gap whose last trivia ends its line (`//`, an own-line `/* */`, a `#pragma` or `#nullable` directive), followed by whitespace-only trivia behind the semicolon and end-of-file. The chain's line does not begin with a member: a `using` directive, a comment tail, or `namespace N;` on that line. Every member goes through the same null branch; I constructed two and traced the rest. Holds: every non-EOF cell, because there the guard withholds the fix (or SHARED-EMPTY-009 does), and every chain whose line begins with a member, because the column is non-null there. The input already violates RH5602, so it is rare. But the change doc lists no such output change, and 06-implementer.md says "no reachable output differs", which is false. The param doc's "nothing needs the column" is wrong for the same reason. | Restore `main`'s behavior for this cell, without adding new reasoning: give `RemoveSemicolonBehindClosingBrace` a non-null column when the chain's line does not begin with a member (for example `memberColumn ?? string.Empty`; `IndentLineStart` then removes the whitespace and writes nothing at end-of-file). Correct the param doc. Add one RH5412 test cell for whitespace behind the semicolon at end-of-file with a chain that does not begin with a member. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Follow the chain to an earlier line (SHARED-FIX-007, *The line begins with a member*) | The first token that starts on the line (`GetLineStartToken`). It must start the line behind whitespace and same-line comments only (`StartsLineBehindComments`) and be the first token of a member whose `Parent` is the changed member's parent. Otherwise its nearest ancestor member with that parent is followed while `SpanStart < line.Start` | The spec's "line's first token" is the token that reaches into the line | The two differ only when a multi-line token reaches in. That token's member ends in `;` or `}`, so the next token belongs to the same member. Enum members are the exception (followed by a `,` the enum owns), but no caller separates enum members. Traced for verbatim, raw, interpolated raw, and interpolated with a multi-line hole. An `apply-fix.sh RH3202` probe (`@"…"` and `$"""` with a hole spanning lines) separated as the spec states | holds |
| Stop condition, "starts on an earlier line" | `enclosingMember.SpanStart >= line.Start` | Spec wording | Equivalent. The loop moves to a strictly earlier line on each step, so it terminates. On the first line, a comment tail in front of the changed member's own token stops it (W11) | holds |
| Separate, and in which column (`FormatMemberOnLinesOfItsOwnAsync`) | One `TryGetMemberColumn` call | `BreakGaps` (`IsGapToSiblingMember` uses the same `Parent == member.Parent` list test) | Same call, same list predicate | holds |
| SHARED-EMPTY-011 guard against the SHARED-EMPTY-006 column | `PutsWhatFollowsSemicolonAtLineStart` && `TryGetMemberColumn == false` | `BuildTriviaBehindRemovedSemicolon` enters `IndentLineStart` when `endsAtLineBreak`, the first non-whitespace trivia behind the semicolon is not a line break, and the column is non-null | They differ in one cell: only whitespace behind the semicolon, then end-of-file | finding #1 |
| The chain read before against after the semicolon removal (empty-type base reads it twice) | The original root before the removal; the edited document in `FormatMemberOnLinesOfItsOwnAsync` | – | The removal only edits text behind the closing brace. The walk only reads the declaration's start line and earlier lines, so both reads give the same line | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The line where a separated member's chain starts, and the column it gives (SHARED-FIX-007, SHARED-EMPTY-006, SHARED-EMPTY-011) | `BlankLineCodeFixUtilities.TryGetMemberColumn` only. Callers: `FormatMemberOnLinesOfItsOwnAsync`, plus the guard and `ApplyCodeFixAsync` in `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`. `rg LineBeginsWithMember src` finds nothing. No other `FormatMemberOnLinesOfItsOwnAsync` caller (RH2001, RH3202, RH3203, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5417, RH5419, and the three bases) reads `GetLineFromPosition` or `GetLeadingWhitespace` itself | one owner; the skeptic's architecture finding is resolved |
| Column of a member that the attribute-placement fixes separate | `TargetAttributePlacementCodeFixProviderBase` → `SeparateMemberAsync`, with the nesting-depth column | A separate requirement (SHARED-ATTR-026), unchanged; the change doc excludes it | justified |
| Column of a statement moved below a blank line | `TryGetIndentation` / `TryGetListIndentation` (SHARED-STMT-004) | A different decision (statement lists), unchanged | not this policy |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH3202 `VerifySpecificationExampleOfEveryOrderOfTheSingleFixesOfChainedMethods` (6 orders × LF/CRLF) | Every order gives the Fix All text | Any order leaves a member behind or in another column | `ApplyCodeFixesAtInOrderAsync` (picks each diagnostic by its own location, which equals the analyzer's `=>` span; fails when a fix is not offered), exact text, then `Verify(actual)` (no diagnostic left) | adequate |
| RH3209, RH5408, RH5113, RH5412 `EveryOrderOf…` | Same, one per path, plus O3 | Same | Same. The locations (arrow, property, semicolon, identifier) match each analyzer's location | adequate |
| `VerifySpecificationExampleOfTheFixOnTheMiddleChainedMethodAppliedFirst` | The fix on Q alone separates Q and R, in the column of P's line | Q left behind P, or column 8 | Exact raw text | adequate |
| W1 to W17 cells in `RH3202…ChainedMemberTests`, plus the flipped RH3202 and RH5417 tests | Separation, and the column of the chain's line | Wrong column, or no separation | `VerifyCodeFixWithEndOfLine` / `Verify` (exact output, re-analysis, LF and CRLF). The columns of the member's own line and the chain's line differ wherever the shape allows (W3 0 vs 4, W15 12 vs 4, W17 `[` col 4 vs type col 6, W16 tab) | adequate |
| RH5412 E1 `…TakesTheColumnOfTheSiblingsLine` | Both the declaration and `class E;` take column 8 (chain's line), not 25 | A change that reaches only one of the two reads | Exact output | adequate |
| RH5412 E2 and namespace-header side | Fix withheld | Fix offered | `VerifyNoCodeFixIsOffered` | adequate |
| RH5110 `VerifyFixGivesAMethodBehindTheContinuationOfASiblingsInitializerLinesOfItsOwn` | Separated, and not reported again by RH5110-001 | `where` misplaced | `VerifyCodeFixWithEndOfLine` (re-analysis) | adequate |
| `ChainedMemberFixCostTests.ApplyingTheFixGrowsLinearlyWithTheLengthOfTheChain` | The walk is linear in chain length | A quadratic walk gives a ratio of about 64 | Ratio ≤ 16 for 8×, min of alternating samples, CPU and wall time. At 2000 members a quadratic walk (~4M token lookups) would far exceed the linear per-application cost (text and formatter), so parsing cannot hide it | adequate |
| No test for the finding #1 cell | – | – | – | missing (part of #1) |

## Failure classes dismissed
- FC-005, FC-019, FC-020, FC-021: no directive or `//` comment can stand in a gap on one line. A directive inside a sibling, `/* */`, and `/** */` in both documentation modes are covered by tests. The walk reads tokens, not trivia.
- FC-006, FC-022, FC-023, FC-024, FC-025: the change builds no tokens; literals are only passed over by the walk (traced above).
- FC-008, FC-009: `DocumentOrderFixAllProvider` is unchanged. Offering changed only in the empty-type guard, which is checked above.
- FC-010 to FC-012, FC-028, FC-038 to FC-043: no formatter phase, unsupported shape, or precheck call changed.
- FC-013, FC-014: no rule added. The fix's column for analyzer-clean code is the member column, as before.
- FC-015, FC-016: see *Policy ownership*. The sibling paths (four, covering all 22 fixes) go through one helper.
- FC-018, FC-036: no rename.
- FC-026: no token is re-resolved after an earlier edit. The walk runs on the unchanged root.
- FC-027 (parents): type body, block namespace, file-scoped namespace, compilation unit with a global statement, extension block, and nested type are all tested or traced. A changed member in a nested type behind an outer sibling's continuation stops at the nested type's header, which is correct.
- FC-029, FC-045: no key/value layout and no type reading.
- FC-031: summaries of `FormatMemberOnLinesOfItsOwnAsync`, `TryGetMemberColumn`, `ApplyCodeFixAsync`, and `PutsWhatFollowsSemicolonAtLineStartOutsideMemberColumn` describe the new code. The one wrong sentence is the `memberColumn` param doc, part of #1.
- FC-032, FC-035, FC-037: tests were written on the unchanged tree (05). No text-only claim.
- FC-044: the walk reads tokens and ancestors, and models no computed result.
- FC-046: see the cost test. Fix All over a chain that is not separated walks L steps per fix, which is the same order as the formatter call per fix that it already makes.
- FC-007: extra `apply-fix.sh` probes at head (RH3202 accessor list / attribute / constraint / literal siblings, RH5408, RH2001, RH5404 behind a wrapped initializer) all converged with no invalid result.

Matrices: *Trivia in a gap*, *Parents of the handled node*, *Documentation-comment ownership*, and *Cost on the analyzer path* were checked as above. The others do not apply, for the reason 03-skeptic.md gives.

Check 10: every changed or added expected value is decided. It is either in the change doc's *Visible output changes* (maintainer answers 1B, batch 2 Q1 A and Q2 A), demanded by the changed SHARED-FIX-007 text (tab, attribute `[`, whitespace in front of a comment), or covered by the answered pattern recorded as decision 3 in `00-lead.md`. No rule page changed. Check 11: the walk is the maintainer-decided behavior, with no rare-class machinery. Check 9: no edit outside the run's scope; `sdd/work/` is deleted before publishing.

## Architecture findings
_None._ The duplicate column read that 03-skeptic.md found is gone (decision 2). Finding #1 is a local guard-to-branch mismatch, not a second owner.

## Hints
- `sdd/specs/shared/get-only-expression-bodies.md`, SHARED-GETONLY-008: "where the line where the member's chain starts begins with a member" reads awkwardly ("where the line where"). This is wording only.

## Follow-up candidates
_None._
