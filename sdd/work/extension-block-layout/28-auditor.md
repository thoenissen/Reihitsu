Role: auditor
Commit: 2114feb7d91bb209616de13d0de60da798746988
Verdict: #1785: pass; #1636: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I audited against the specs, the change doc, and the handovers, and read `00-lead.md` decisions 11 to 18 as the lead's record, not as the expected result.

## Scope

- Head `2114feb` (checked out, clean tree) on `claude/sharp-ptolemy-emr8ah`. `origin/main` is `2cd52bd` (`git ls-remote` now). It is the claim commit's parent and an ancestor of the head, so it is merged.
- This is the delta of the architecture round against `c114f0d`, the commit of `19-auditor.md`. The delta matches the handovers:
  - Production, analyzer: `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.cs`, where `IsDirectlyBehindCommentOrOwnLabel` and `TryGetCommentDecision` replace the `TryGetLineStartComment` guard (`24-implementer.md`).
  - Production, comment only: the `MemberLineStartRewriter.cs` remark (`26-cleaner.md`, finding 3).
  - Tests: 41 new or moved analyzer tests and 6 formatter tests in the two RH5110 classes (`21`, `23`, `25`).
  - Spec and change doc: RH5110-006 is restated, RH5110-001 gets a new pointer sentence and a wider `Uses` row, and the change doc's *Decisions* section is updated (`20`, `22`).
- The scope did not grow. The production code stays in RH5110's analyzer. No formatter or code-fix code changed, and the RH5110 code fix is unchanged since `main`.
- `scripts/lane-check.sh behavior-change`: confirmed.
- My fixtures are under `/tmp/claude-0/-home-user-Reihitsu/6944096b-d9bc-531f-b1a8-5464fb1a32e4/scratchpad/au28/`. Every one compiled with `scripts/compile-fixture.sh`, except `more/b1_toplabel.cs`, which holds top-level statements and so gives CS8805 as a library. `apply-fix.sh` runs it as a console application.

## thoenissen/Reihitsu#1785

Nothing in this round reaches #1785. Its formatter and RH5404 half is unchanged since `13-auditor.md`, which passed it. The `MemberLineStartRewriter` remark is now true: `LineBreakPhase` runs `DeclarationBraceLineBreakRewriter` before `MemberLineStartRewriter`, and `EnsureMembersStartOnSeparateLines` skips a member whose gap already holds a line break. Verdict: pass.

## thoenissen/Reihitsu#1636

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Closed in `19-auditor.md`. Its fixtures still give `no-diagnostic`. |
| 2 | closed | I re-ran every fixture of #2 with `apply-fix.sh RH5110` under LF and CRLF, copied to `au28/prev/`. Every failing member now gives `no-diagnostic`, on the input and on the formatter's output: member (a) for the extension block, the method, and the class (`fx2/ext_trailml.cs`, `fx/c_trailml.cs`, `fx2/class_trailml.cs`, and their `fx2f`/`fmt` outputs), and member (b), the label (`fx/a_label.cs`, `fx2/label_formatted.cs`, `fmt/a_label.cs`). Tests pin each owner kind for (a), and both branches with formatter-closure tests. The members #2 named as holding still hold. |
| 3 | closed | Text-only proof PASS (`26-cleaner.md`). The new remark matches the code (see #1785 above). |

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | medium | `sdd/specs/analyzer/RH5110.md`, RH5110-006, first bullet of "On the other side of the condition" ("…an opening brace, or a `case` label, …; the fix's result follows SHARED-FIX-007"). The counterpart is the unchanged RH5110 code fix, which formats the declaration in place (RH5110-003, FMT-PIPE-017) | FC-028, FC-016 (SHARED-FIX-007) | – (see below) | PR-introduced (the spec sentence is this round's) | The sentence says that for every token directly in front of the first token other than its own label's colon, the fix's result follows SHARED-FIX-007. SHARED-FIX-007 means formatting the result changes nothing in that code. That holds only where the token in front ends another member, because the *Shared line* bullet splits the line there. For every other such token, the fix keeps the declaration on its line and lays out the clause and body from the first token's column, and formatting the document then puts the declaration on a line of its own and moves them. **Failing members** (`au28/rep`, `au28/more`, `apply-fix.sh` LF and CRLF, `fixed (1 iteration)`; the formatted fix results are in `au28/fixresf`): **statement** `var x = 1; int F<T>() where T : class { … }` gives `var x = 1; int F<T>()` ⏎ `where` at column 23, and `format.sh` turns that into `var x = 1;` ⏎ `int F<T>()` ⏎ `where` at column 12 (`a3_stmt`). **Using directive** `using System; internal class C<T> where T : class` gives `where` at column 18, and formatting gives `using System;` ⏎ `internal class C<T>` (`a4_using`). **File-scoped namespace header**, the same shape (`a11_filens`). **Opening brace** of a type: `static class E { extension<T>(T value) where …` (`a5_extbrace`, the one member that is new in this run), and the method cell named in `22-spec-author.md`. **Block or lambda `{`** (`b8_ifblock`, `b7_lambdaline`). **`case` and `default` labels** (`a6_case`, `b6_casepattern`, `b2_default`). Lead decision 17 accepted the `{` and `case` members as they are. Decision 17 does not name the statement, using-directive, namespace-header, and `default` members. **Holding members** (fix splits the line, and formatting changes nothing): the end of a member, namely a field `;` (`a15_extfield`, example 2), a type's `}` (`a1_typeclose`), an extension block's `}` (`a2_extclose`), a method's `}` (`a9_method`), a constructor's `}` (`b9_ctorinit`), and a delegate's `;` (`a14_delegate`). Nothing loops: neither the fix's result nor the formatter's output is reported (`au28/fmt`: `no-diagnostic` for all 19). The rule's own *Why* only claims the split "where the token in front ends another member", so the normative bullet and the *Why* disagree. Apart from the extension-block `{` cell, the code behavior predates the run: the RH5110 code fix is unchanged since `main`. All members are rare inputs | Under decision 17, restate the bullet so the SHARED-FIX-007 result is claimed only where the token in front ends another member. Record the in-place result for the other tokens as a decision in RH5110's spec (`sdd/policy.md`, *Code-fix coverage*). If the lead reopens decision 17 instead: refuse the class by its cause, which means withholding the fix while keeping the diagnostic when the first token does not start its line and the token directly in front does not end a member |
| 5 | low | `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.TryGetCommentDecision`, its `<summary>` and the `&& SyntaxTriviaUtilities.EndsLine(trivia) == false` condition | FC-031 | – | PR-introduced | The summary says "a comment decides `true`". The code decides `false` for a comment that ends its line, which is a `///` line. That branch is also unreachable from the only caller. A `///` comment at the end of the first token's leading trivia makes `StartsLine(firstToken)` true, and the caller returns before this method runs. In trailing trivia, Roslyn never lexes `///` as a documentation comment, and the end-of-line trivia behind it again makes the token start its line. The summary and the code disagree on a dead branch | Make the summary name the exclusion: a comment that ends its line decides `false`. Alternatively, drop the condition. Either way the change is confined to this method |

`Repeats` for #4: the shared decision is whether the reported declaration starts its line. It fails between the RH5110 fix's in-place node formatting and the line-break phase of whole-document formatting. #1 and #2 failed on a different decision: the column of a `where` line, between RH5110's analyzer anchor and FMT-INDENT-017. So #4 does not repeat an earlier audit finding's class under `findings.md`. It is the class that `21-test-implementer.md` (*Observation*) and `22-spec-author.md` (*Follow-up candidates*) raised, and that decisions 16 and 17 handled in part.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The first token does not start its line (`SyntaxTokenPositionUtilities.StartsLine`) | The trailing trivia of the previous token and the first token's leading trivia (`TokenGapAnalysis.StartsLineAtLeadingTriviaIndex`). A line break inside comment text does not count | SHARED-BLANK-008 and SHARED-COMMENT-012, as RH5110-006 cites them; the formatter's line start for FMT-INDENT-017 | Agree. With no previous token, a comment at the start of the file makes the token not start its line, so it is refused (`VerifyClassBehindABlockCommentOnItsLineIsNotReported`) | holds |
| Comment text directly in front (`TryGetCommentDecision`, first over the first token's leading trivia, then over the previous token's trailing trivia) | The last non-whitespace trivia of the first list that holds any. A comment that does not end its line refuses. Any other trivia reports | RH5110-006: "the nearest code or comment text in front of it, with only whitespace between", whichever token owns it | Agree. When the token in front is on the same line, every trivia between the two tokens is in its trailing trivia, so an empty leading list leaves the decision to the trailing list. `IsCommentTrivia` covers `/* */`, `/** */`, and the documentation kinds, so DocumentationMode Parse and None answer alike (FC-040, `VerifyMethodBehindAFieldAndADelimitedDocumentationCommentOnItsLineIsNotReported`). The `EndsLine` exclusion is dead (#5) | holds |
| The declaration's own label (`Parent is LabeledStatementSyntax` and `Statement == declaration` and `previousToken == ColonToken`) | The parent node and the token directly in front | The formatter keeps a labeled statement's statement on the label's line: FMT-BREAK-006 does not start it on a line of its own | Agree, checked on the formatter's output with `apply-fix.sh`, which gives `no-diagnostic`: top-level (`b1`), nested labels `L1: L2:` (`b3`), an attribute after the label (`b4`; the formatter moves `void` below the attribute, and `[` stays behind the label), `static` (`b5`), and `case 1: L:` (test). A `case` or `default` label's colon is not the own label, so it is reported, and the formatter breaks it away (`a6`, `b2`, `b6`) | holds |
| Reported side: a token directly in front that is not the own label's colon | Same span | Whole-document formatting breaks every such token away from the declaration, so the formatter's output is never reported (FC-013) | Agree for every token kind that can stand directly in front of a declaration's first token: `;` of a member, statement, using directive, or namespace header; `}`; `{` of a type, block, or lambda; `case`/`default`; `]` of an assembly attribute (`20-spec-author.md`); and a lambda block inside an interpolation hole (`interp/i1`, `i2`). Every formatted output gives `no-diagnostic` under LF and CRLF (`au28/fmt`, `interpf`). The fix's result for these tokens is #4 | holds for the analyzer; #4 for the spec's claim about the fix |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Comment text directly in front of a token on its line, whichever token owns it | `rg -n "StartsLineBehindComments\|IsDirectlyBehind\|IsPrecededByComment\|TryGetLineStartComment" src` finds only the new private `IsDirectlyBehindCommentOrOwnLabel`/`TryGetCommentDecision` for this decision. `BlankLineCodeFixUtilities.StartsLineBehindComments`, `RH5020`/`RH8303 IsPrecededByCommentOrDirective`, and `CommentPositionUtilities.TryGetLineStartComment` decide other things: a line start behind comments, or what is above a comment | One owner. It reuses `StartsLine`, `IsCommentTrivia`, and `EndsLine` and copies none |
| Column of a `where` line | RH5110 `AnalyzeConstraintClauses`, anchored at the first token, and the indentation phase, FMT-INDENT-017, anchored at the line start | Still two anchors, as decision 12 accepts. They agree when the first token starts its line. Every cell where they disagree is now either refused or broken away by the formatter (*Guard scope*, last row), so no disagreement reaches a user |
| Whether a declaration gets its own line behind the token in front, in the RH5110 fix | `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`, the SHARED-FIX-007 *Shared line*, which splits only behind a member, and the formatter's line-break phase (FMT-BREAK-002/006/007/035) | Predates the run. It is only the spec's claim in #4 that the run adds |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The not-reported analyzer tests for branch (a): `…BehindTheLastLineOfAMultiLineComment…`, one per owner kind (LF and CRLF), and `…BehindAFieldAndABlockComment…`, `…AnOpeningBraceAndABlockComment…`, `…ACaseLabelAndABlockComment…`, `…AStatementAndABlockComment…`, `…AUsingDirectiveAndABlockComment…`, `…ADelimitedDocumentationComment…` | RH5110-006 (a) refuses comment text directly in front, for every owner kind and every owner of the comment | Any diagnostic | `Verify(source)`, exact diagnostic set | adequate. The clause sits on the header line, so a diagnostic would be certain without the guard. The `…OneLevelDeeperThanTheLine` variants pin the formatter's column |
| The not-reported analyzer tests for branch (b): `…BehindItsLabel…`, `…BehindItsLabelBehindACaseLabel…`, `…ItsLabelAndTheLastLineOfAMultiLineComment…`, `…ItsLabelAndABlockComment…`, `…ItsLabelBehindABlockComment…` | RH5110-006 (b) | Any diagnostic | `Verify(source)` | adequate |
| The reported side: `VerifyMethodBehindAFieldOnTheLastLineOfAMultiLineCommentIsReported`, `…ACaseLabelIsReported`, `…AStatementOnItsLineIsReported`, `…BehindAStatementBehindABlockComment…`, `…AnOpeningBraceBehindABlockComment…`, `…ExtensionBlockBehindAnOpeningBraceOnItsLineIsReported`, `…ACaseLabelBehindABlockComment…` | The boundary of (a) and (b) (FC-003): a token directly in front keeps the report, also with a comment earlier on the line | A missing diagnostic | `Verify(source)` with markup | adequate for the diagnostic. They do not assert a fix result, by design (decision 17). The spec's claim about that result is #4 |
| `VerifyExtensionBlockBehindAFieldOnItsLineIsReportedAndFixed`, `…BehindAFieldBehindABlockComment…ReportedAndFixed`, `VerifyLocalFunctionBelowItsLabelIsReportedAndFixed`, example 2 (LF and CRLF) | SHARED-FIX-007 shared line after a member; RH5110-003 | A different fix text, or a second iteration | `VerifyCodeFixWithEndOfLine` / `Verify(source, fixed)` | adequate |
| The 6 formatter tests: three `VerifyFormatted…BehindTheLastLineOfAMultiLineComment…`, three `VerifyFormatterOutputOfALocalFunctionBehindItsLabel…` | FC-013 closure: the formatter's output for (a) and (b) is not reported, and a second pass, and each phase run alone, leaves it unchanged | A diagnostic on the input or on either pass, or a changed output | `VerifyFormatter`, which checks the input diagnostics, the first and second pass against the expected text, the analyzer on both outputs, and `PhaseStabilityCheck`, under LF and CRLF | adequate. The class test's fixture now has a member, so FMT-STRUCT-017 does not rewrite it (`25-test-implementer.md`). The expected layouts follow from the unchanged FMT-BREAK-023 and FMT-INDENT-017 |

### Visible output (check 10)

- The not-reported expectations narrow RH5110 for a rare input class. Decisions 12 and 16 record why nothing visible is in question, and the change doc's *Decisions* section states the narrowing.
- The reported-side fix results follow unchanged requirements: SHARED-FIX-007 *Shared line*, RH5110-003, and FMT-INDENT-017, plus answer 4A for the extension block.
- The formatter-closure outputs follow the unchanged FMT-BREAK-023 and FMT-INDENT-017. The run changes no formatter code for them.
- No `undecided output`.

### Scope, comments, cost (checks 7 to 9, 11)

- No edit outside the run.
- The added lines hold no `TODO` and no tracker number: `git diff c114f0d HEAD -- src tests | rg '^\+.*(TODO|#[0-9]{2,})'` finds nothing.
- The summaries of `IsDirectlyBehindCommentOrOwnLabel` and `AnalyzeConstraintClauses` describe the new code. The `TryGetCommentDecision` summary is #5.
- The guard is the refusal itself: two private static methods and a syntactic check, with no new type and no prediction of a phase (FC-044). Nothing in it serves only a narrower rare class.

### Failure classes dismissed

- FC-001, FC-002: the inspected spans match the spec's "directly in front, only whitespace between" and "own label" (*Guard scope*).
- FC-003: both sides of each branch are pinned. The comment is directly in front in one test and earlier on the line in another. The own label is tested against `case`, against a statement, and with the label on the line above.
- FC-004 to FC-006, FC-018 to FC-027, FC-029, FC-036: the round rewrites nothing. It only narrows a report.
- FC-005, *Trivia in a gap*: a directive or a `//` comment cannot stand in front of a token on its line. With one above, the token starts its line and is reported (`VerifyClassBelowADirectiveIsReportedAndFixed`). I checked `/* */`, `/** */`, and a multi-line `/* */` in both trivia owners.
- FC-007, FC-009: a refused declaration gets no diagnostic and no fix. Every reported probe was fixed in one iteration under LF and CRLF.
- FC-008, FC-030: Fix All and the scope of the fix are unchanged.
- FC-010 to FC-012, FC-038 to FC-043: the round changes no formatter code (the remark aside) and declares no shape.
- FC-013: closure verified (*Guard scope*, last row).
- FC-014: there is no new rule.
- FC-015: one owner (*Policy ownership*).
- FC-016, *Parents of the handled node*, for the local function: the parents probed are a block, a switch section (`case`, `default`, pattern `case`), a labeled statement (also nested), a global statement, a lambda block, an if block, and a lambda inside an interpolation hole. The analyzer holds in every one. The fix result is #4.
- FC-017: see *Assertion adequacy*.
- FC-028: the RH5110 fix's in-place result and document formatting disagree on whether the declaration starts its line. That is #4.
- FC-031: #5. The other changed summaries are current.
- FC-032 to FC-035, FC-037: the expected values come from the spec text and unchanged requirements. The cleaner's comment-only edit has a `verify-text-only.sh` proof.
- FC-040: covered by `IsCommentTrivia` (*Guard scope*).
- FC-044: the check reads trivia and node kinds only.
- The other matrices (*Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*, *Tab width*) do not apply: the round removes, moves, builds, picks, and measures nothing.

### Architecture findings

_None._ #4's mechanism is that the RH5110 fix formats in place and splits a shared line only behind a member, while document formatting breaks every other token away. That mechanism predates the run. The run's only own cell of it, the extension block behind `{`, is already decided (decision 17). The finding is the spec's claim, not a new shared decision.

### Hints

- The `MemberLineStartRewriter` remark wraps raggedly after "The inserted break carries". This is cosmetic only. Formatting does not reflow comments.

### Follow-up candidates

- Only if the lead keeps #4's members as they are and wants them tracked: the RH5110 fix does not give a declaration its own line when the token directly in front ends a statement, a using directive, or a namespace header, or is an opening brace or a `case`/`default` label. Formatting the document then moves it (SHARED-FIX-007). The structural cause is that the fix's shared-line handling covers only a member in front. This predates the run, except for the extension block behind `{`, which decision 17 covers.

## Whole run

### Commands run

- `scripts/compile-fixture.sh`: `au28/rep`, `au28/more`.
- `scripts/apply-fix.sh RH5110`, LF and CRLF: `au28/rep`, `more`, `fmt`, `interp`, `interpf`, `prev`. `prev` holds copies of `19-auditor.md`'s `fx`, `fx2`, `fmt`, `fx2f`, `gap`, and `gapf`.
- `scripts/format.sh`: `au28/fmt` (19 files), `interpf`, `fixresf`.
- `scripts/lane-check.sh behavior-change`: confirmed.
- I re-ran no test. I took the implementer's, test implementer's, and cleaner's results as reported (189 of 189 RH5110 tests, architecture 282 of 282, Release build with 0 warnings).
