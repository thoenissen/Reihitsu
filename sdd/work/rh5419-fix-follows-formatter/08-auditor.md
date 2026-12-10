Role: auditor
Commit: 06696bf8301775bb4d8d111bd0930544c11bd8e9
Verdict: pass, text cleanup

My prompt named the issue, the slug, the lane, the base and head SHAs, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head `06696bf8301775bb4d8d111bd0930544c11bd8e9`, the checked-out `HEAD`. Base `origin/main` `725726300134da0351f5ffe60769816387b2b7c8`. `git ls-remote origin refs/heads/main` returns that SHA, and it is an ancestor of the head, so it is merged.

The diff matches the handovers:
- one production file, the RH5419 code-fix provider (+20/−110);
- two test files;
- the RH5419, line-breaks, and diagnostics specs;
- the change doc `sdd/changes/2026-12/rh5419-fix-follows-formatter.md`;
- `sdd/work/`.

`scripts/lane-check.sh behavior-change` reports `confirmed`. I trusted the cleaner's build result and the roles' focused test results, and ran no test.

Issue: thoenissen/Reihitsu#2141 (`agent-filed`). Its input (`int this[int a,⏎int b = 1 +⏎2] => a;`) is the first indexer of the RH5419-004 spanning-parameter example and of `VerifySpecificationExampleOfParametersThatSpanLinesWithholdTheFix`. Goal A is met: the fix keeps no join of its own and is withheld where the formatter keeps the list split. Goal B was dropped (decision #6).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `sdd/specs/formatter/line-breaks.md`, FMT-BREAK-058 `Why:`, the sentences "RH5419's fix joins the list through this requirement alone (RH5419-003) …" and "Such a list is rare: RH5035 reports a comment inside a parameter list." | FC-031 (text describing the mechanism inexactly) | – | PR-introduced | (a) The decided comment class (Q2 A) contradicts "through this requirement alone". `int this[⏎int a, /* c */ int b] => a;` is put on one line by the fix, but FMT-BREAK-058 declines to join that list (`CanSafelyCollapseInteriorList` → `InteriorContainsCommentOrDirective`). The line breaks go through FMT-BREAK-012, -013, -015, and -019, as RH5419-004 itself states. (b) The reworded sentence before it makes "Such a list" refer to "every list the formatter leaves on several lines". That includes a list with a spanning parameter, which RH5035 does not report, so the rarity reason no longer fits its antecedent. The text is a non-normative `Why:`. No code, test, or diagnostic depends on it. | Say that the fix formats the list through the formatter alone, which joins it here or removes its line breaks by FMT-BREAK-012/013/015/019. Tie the RH5035 sentence to the comment case, or state rarity for both causes. |

Verdict reason: finding #1 is confined to spec prose (`Why:`). It cannot reach compiled behavior, diagnostics, or rule metadata.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Fix offered: the formatted indexer stands on one line (`FormatsOnOneLineKeepingBlankLines`, changed) | `ReihitsuFormatter.FormatNode(indexer)` output, measured by `AttributeListCodeFixUtilities.StandsOnOneLineKeepingBlankLines` from the first token behind the attribute lists through `;`, plus the gap behind each attribute list | The apply path: `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` → `FormatNodeInDocumentAsync` on the same indexer. Both entry points use `CodeFixDisabledStructuralTransforms` (ReihitsuFormatter.cs lines 142, 248), and FMT-BREAK-058's decision (`LineBreakListRewriter.VisitBracketedParameterList`, `CanSafelyCollapseInteriorList`, `IsMultiLineAfterLaterJoins`) reads no column or width | Agree. The measure reads the formatter's result instead of predicting it. Checked on 4 offered fixtures (f07, f12, f23, f24 below): the `apply-fix.sh` result equals the `format.sh --force` output byte for byte | holds |
| Old guard `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList` (deleted) | was: trivia from `[` through `]` except the leading trivia of `[` and the trailing trivia of `]`, on a wrapped list | Formatter: `SyntaxNodeUtilities.InteriorContainsCommentOrDirective(list)`, plus FMT-BREAK-001 keeping a line break in a gap with a comment | No longer two predicates. Every input the guard covered now gets the formatter's outcome. A directive or disabled text needs its own line, so it stays withheld. Block comments follow Q2 A | holds |
| Unchanged guards: `FindUnsupportedSyntax(indexer)`, `AnyHoldsBlankLineDirectiveDisabledTextOrOwnLineCommentBetweenBrackets` | not touched by the diff | — | — | not in scope |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Joining an indexer's bracketed parameter list | `rg JoinGaps src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Analyzer` finds none. `rg -l BracketedParameterListSyntax src` finds `LineBreakListRewriter` (the join), `ArgumentAlignmentContributor` (alignment only), and `RH5035…Analyzer` (reporting). The fix's `JoinParameterList` is deleted | one owner: `LineBreakListRewriter.VisitBracketedParameterList` |
| Comment/directive refusal inside the list | `InteriorContainsCommentOrDirective` (formatter, shared with the other interior-list collapses). The fix's private copy is deleted. `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` keeps other consumers (RH5111, attribute placement, `FluentChain*`, `SyntaxNodeUtilities`) | one owner |
| One-line measure of a formatted member behind its attribute lists | `AttributeListCodeFixUtilities.StandsOnOneLineKeepingBlankLines` (shared with RH5401), unchanged | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| A `VerifySpecificationExampleOfParametersThatSpanLinesWithholdTheFix`, `…InEveryPositionOfTheList`, `…ThroughOtherLineBreaksTheFormatterKeeps` | Diagnostic reported, no action registered (Q1 A) | Any registered action | `VerifyNoCodeFixIsOffered`: exact diagnostics plus an empty action list, `DocumentationMode.Parse`, LF and CRLF | adequate |
| A `VerifySpecificationExampleLineBreakInsideAParameterThatTheFormatterJoinsDoesNotWithholdTheFix`, `VerifyFixJoinsFurtherLineBreaksInsideAParameterThatTheFormatterJoins` | The fix gives the formatter's one-line output in one application per diagnostic and keeps the EOL | Different text, residual diagnostic, a second iteration, or EOL drift | `VerifyEachCodeFixWithEndOfLine`: `Verify` (diagnostics, fixed state, Fix All) plus sequential single applications compared exactly, with an EOL check after each | adequate |
| A `VerifySpecificationExampleBlockCommentInsideAListTheFormatterPutsOnOneLineDoesNotWithholdTheFix`, `VerifyFixIsOfferedForABlockCommentInsideAWrappedListWhoseLineBreaksTheFormatterAllRemoves` | Q2 A cells d1, d8, e1, c6, d3, e4, d5, e3: offered, the comment between the same tokens, exact output | Not offered, comment moved, or text differs | `VerifyEachCodeFixWithEndOfLine` | adequate |
| A `VerifyFixIsOfferedForADocumentationCommentInsideAWrappedListTheFormatterPutsOnOneLine` | `/** c */` as trailing trivia, offered (decision #8). Trailing trivia is never structured, so the documentation mode cannot change it | Not offered, or text differs | `VerifyCodeFixWithEndOfLine`: `Verify` plus one exact application | adequate |
| A `VerifyFixIsWithheldForADocumentationCommentInsideAWrappedListTheFormatterKeepsOnSeveralLines`, `VerifySpecificationExampleBlockCommentNextToALineBreakTheFormatterKeepsWithholdsTheFix` | The withheld side of the comment boundary (FC-003) | Any registered action | `VerifyNoCodeFixIsOffered` | adequate |
| A `VerifyFixAllLeavesTheIndexersWithAParameterThatSpansLines` | Fix All fixes the offered three in one iteration and leaves the two spanning ones reported and byte-identical | Spanning indexer joined, extra iteration, or residual diagnostic on a fixed one | `Verify` with `MarkupMode.Allow` on the fixed and batch-fixed states and `NumberOfFixAllIterations = 1` | adequate |
| F `VerifyFormatterPutsAWrappedParameterListWithABlockCommentOnOneLineWhereItRemovesEveryLineBreak` | The formatter's output equals the fix's expected text, clears RH5419, and is stable (FC-013, FC-028 across surfaces) | Different output, a residual diagnostic, or a change on the second pass | `FormatterTestsBase.VerifyFormatter`: exact output, a stability pass, LF and CRLF | adequate |

Check 10 (visible output is decided):
- The withheld spanning cells follow Q1 A.
- The offered comment cells follow Q2 A; every cell is named in the answered question.
- The trailing `/** */` cell follows decision #8, the answered pattern of Q2, recorded in `00-lead.md`.
- The offered neighbours (`byte⏎.MaxValue`, `uint⏎a`, `=⏎1`, `[A]⏎[B]`, `in⏎int`), the withheld `/** */` cell, and the block-comment withheld example are unchanged outputs. They equal the formatter's output, which RH5419-003 demands under Q1 A.
- The formatter test pins unchanged formatter output.
- No expected value is undecided. The rule page is unchanged.

## Failure classes dismissed
- FC-001, FC-002: there is no narrowed guard. The deleted guard's decision now reads the formatter result (see *Guard scope*).
- FC-005, FC-020: a directive or disabled text in the list needs its own line, so the formatted indexer spans lines and the fix is withheld. `VerifyFixIsWithheldForADirectiveOrDisabledTextInsideTheParameterList` and `VerifySpecificationExampleOfWithheldFixes` pin this.
- FC-004, FC-019, FC-021: the fix removes no line break of its own. I swept comment placement for a moved or reordered comment. Fixtures in `/tmp/aud2141/fx` (24 shapes) and `/tmp/aud2141/doc` (7 `/** */` shapes); commands `scripts/apply-fix.sh RH5419` (LF and CRLF) and `scripts/format.sh --force`. The comment sat in the comma gap (leading and trailing), in the gaps behind `[` and in front of `]`, between type and name, in a qualified-name gap, in a generic argument list, behind `?` and `[]`, around a parameter attribute list, behind `in`, and around a `/** */` in leading and trailing trivia. Results: 6 offered (f07 `byte a /* c */ = byte⏎.MaxValue`, f12 `Dictionary<int, /* c */ int> a⏎]`, f23 `int? /* c */ a⏎]`, f24 `int[] /* c */ a⏎]`, g07 `[⏎int a /** c */, int b]`, plus CRLF twins). Each comment stayed between the same two tokens. The other 25 were withheld because a line break stays. Each offered result equals the CLI output.
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-036, FC-045: no token is built, renamed, or retyped, and the indexer is the only member kind. The existing explicit-interface and literal tests pin the rest.
- FC-007, FC-009: an action is registered only where the formatter's result is one line, so one application clears RH5419. A withheld cell registers no action.
- FC-008: `VerifyFixAllLeavesTheIndexersWithAParameterThatSpansLines` covers it.
- FC-010, FC-011, FC-012, FC-014, FC-038 to FC-043: no formatter change, no unsupported shape declared, and the `FindUnsupportedSyntax` call is unchanged.
- FC-013: SHARED-DIAG-010's existing RH5419 exception is unchanged in substance.
- FC-015, FC-016: see *Policy ownership*. The skeptic swept sibling spanning kinds (29 shapes); the tests pin one per formatter decision.
- FC-026: no token is re-resolved after an edit.
- FC-027 (*Parents of the handled node*): the parent is not read. The existing struct, interface, nested-type, and explicit-interface tests pin the parents.
- FC-028: see *Guard scope*. There is no width or column input, and the structural transforms are the same.
- FC-030: unchanged. Only the indexer is formatted.
- FC-031: all three rewritten comments describe the new code. Finding #1 is the one prose inaccuracy, in the spec.
- FC-032: no earlier project result is reused.
- FC-033: every analyzer test runs under LF and CRLF. The `/** */` cells are trailing trivia, which no documentation mode structures.
- FC-034: the issue's exact input is tested.
- FC-035: the expected values come from spec examples or the unchanged formatter's output at 002f585, which is a different component from the fix.
- FC-037: not a text-only change.
- FC-044: the fix reads the computed formatter result instead of modelling it, which is the remedy the class asks for.
- FC-046: a walk is removed and none added.
- Matrices *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*, *Converted type*, *Cost on the analyzer path*, *What stands in front of an anchor token*, *A directive in the span an ordering fix moves*, and *Tab width*: no token is removed, moved, built, picked, or typed, and no column is computed.

## Architecture findings
_None._ The skeptic's two-owner finding (fix join vs FMT-BREAK-058) is resolved by the diff: one owner remains.

## Hints
- `using Microsoft.CodeAnalysis.CSharp;` in the RH5419 provider appears unused (`LanguageNames` is in `Microsoft.CodeAnalysis`). It predates the run, and the Release build reports no warning.
- The CLI formats `int this[int a⏎/** c */] => a;` as `int this[int a⏎⏎/** c */] => a;`, inserting a blank line. The same holds for `int⏎/** c */ a` and `int a,⏎/** c */ int b` (`/tmp/aud2141/docfmt`). I did not check whether FMT-DOC-001 decides that blank line. The fix is withheld for all three, so the run is not affected.
- `ApplyCodeFixAsync` is now a one-line forwarder. Keeping it holds the `RH5419-003` summary next to the call, so this is not a finding.

## Follow-up candidates
_None._

Fixtures under `/tmp/aud2141/` are outside the repository.
