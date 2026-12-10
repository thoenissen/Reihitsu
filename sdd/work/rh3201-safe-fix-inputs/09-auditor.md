Role: auditor
Commit: 1d68826171d72cef345c2d6069e1442f7a660eee
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from thoenissen/Reihitsu#1606, `00-lead.md` through `08-spec-checker.md`, the specs RH3201, RH3001, RH3005, RH3101, RH3105 and `shared/code-fixes.md`, the change doc, and the diff.

## Scope

Full audit. Head `1d68826171d72cef345c2d6069e1442f7a660eee` is checked out and the tree is clean. `origin/main` is `1cff47b916ac26b2b22b072d46e87634cba61e63`, the SHA in my prompt, and it is the merge base. The diff matches the handovers: one production file (`RH3201CommentsMustContainTextCodeFixProvider.cs`, +48/-2), five test classes, five specs, the ledger, the change doc, and the work files. `scripts/lane-check.sh behavior-change` reports `confirmed`.

Probe: `scripts/apply-fix.sh RH3201` over `/tmp/aud3201/f`, three fixtures, under LF and CRLF. All six runs were `fixed` and compiled:

- `        /**/\f` (a form feed behind the comment): the whole line was removed.
- `        /**/ /**/` alone on its line: the line was removed in 2 iterations.
- `        /**/x++; /**/`: became `        x++;`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3201CommentsMustContainTextCodeFixProvider.cs`, `IsSpacesAndTabs` and the new `else if` in `ApplyCodeFixAsync` | FC-015 | – | PR-introduced | The new branch needs to know whether only spaces and tabs stand between the line start and the comment. It answers that with a new private scan, `IsSpacesAndTabs`. `Reihitsu.Core.FormattingTextAnalysisUtilities.GetLeadingWhitespaceRunStart(sourceText, position, lowerBound)` already owns this decision. `RH8303ElementDocumentationHeaderMustBePrecededByBlankLineCodeFixProvider` makes the same line-start check with it (`GetLeadingWhitespaceRunStart(sourceText, diagnosticSpan.Start, line.Start)`), and so do `TrailingCommaCodeFixHelper`, RH6008, and RH6017. The class has two members in this method. The new `IsSpacesAndTabs` is introduced by this PR. The `else` branch's backward walk-back loop is pre-existing and implements the same backward run. `06-implementer.md`, *Policy owners*, states that no shared text-level helper exists, which is not accurate. The forward scan `SkipSpacesAndTabs` has no Core owner (see Hints), so it is not part of this finding. | Compute `GetLeadingWhitespaceRunStart(text, commentTrivia.FullSpan.Start, line.Start)` once. Take the new branch when it equals `line.Start`, and use it as `removalStart` in the `else` branch, replacing the private loop. This also closes #2. |
| 2 | low | same file, `else` branch of `ApplyCodeFixAsync`: `if (removalStart > line.Start && IsFollowedDirectlyByCode(...))` | dead branch | – | PR-introduced | The `else` branch now runs only when the text in front of the comment holds a character other than a space or a tab. The walk-back stops behind that character, so `removalStart > line.Start` always holds there, and the first conjunct can no longer be false. The `while` loop's bound `removalStart > line.Start` likewise never ends the loop any more. Before this PR, the conjunct was false for a comment with only indentation in front of it, and that is the case the new branch now takes. | Drop the conjunct. The fix for #1 does this on the way. The inline comment above the `if` ("Where code precedes the comment …") stays accurate. |
| 3 | low | `sdd/specs/analyzer/RH3201.md`, RH3201-008 first sentence and last sentence | FC-002 | – | same requirement | RH3201-008 applies when "something other than spaces and tabs follows the comment" on its last line. The code decides that side with `string.IsNullOrWhiteSpace`, as RH3201-005 bullet 1 ("the only thing on it") also reads. Input `        /**/\f` followed by a line break, inside a method: by its wording, RH3201-008 requires `        \f` with the indentation kept. RH3201-005 and the code remove the whole line (`apply-fix.sh`: line removed, LF and CRLF). The two requirements give different outputs for one input. The input is rare. The code's output is the one RH3201-005 gives, and nothing user-written is lost. This is confined to spec text and reaches no compiled behavior. | Word the trailing side of RH3201-008 as "something other than whitespace follows the comment" and the last sentence as "nothing but whitespace", which matches the code and RH3201-005. Alternatively, state that whitespace other than spaces and tabs stays undecided on both sides, as decision 6 does for the indentation. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A comment alone on its lines (branch 1, unchanged) | `[line.Start, comment start)` and `[comment end, lastLine.End)`, `IsNullOrWhiteSpace` on both | RH3201-005 bullet 1; RH3201-008's "nothing but spaces and tabs" | Prefix: agrees for spaces and tabs; other whitespace is undecided by decision 6. Suffix: the code accepts any whitespace, while RH3201-008's text names only spaces and tabs | #3 |
| Only indentation in front of the comment (new branch) | `[line.Start, comment start)` on the comment's first line, spaces and tabs only | Core `GetLeadingWhitespaceRunStart` (same decision); branch 1's prefix test | Same character set and span as the Core helper, but implemented as a private copy. It is a subset of branch 1's prefix set; form feed, vertical tab, and NBSP fall to branch 3, which keeps them (decision 6) | #1 |
| What the new branch removes | `[comment start, first non-space/tab at or before lastLine.End)` | `IsFollowedDirectlyByCode` / the walk-back in branch 3, which use the same `' '`/`'\t'` set | Agrees. The skip never crosses the line break. Because branch 1 failed, the suffix holds a non-whitespace character, so the skip stops at it | holds |
| Code in front (branch 3) | walk-back over spaces and tabs; `removalStart > line.Start` | the new branch | They no longer overlap; the conjunct is always true | #2 |
| Fix offered (`KeepsTheTokensApart`, unchanged) | the trivia between the previous token and the next token | the new branch's removal | For a line-start comment, the line break and indentation in front of it stay in both the check and the removal, so the check returns true and the removal joins nothing | holds |
| Fix All (`DocumentOrderFixAllProvider`) | each fix registered on the code the earlier fixes produced | SHARED-FIX-002 | Agrees. Cells 12–15 are tested. `        /**/ /**/` alone on its line was traced: the first fix leaves `        /**/`, and the second, registered on that code, removes the line (apply-fix agrees). Spans never overlap a later diagnostic: the new branch's skip ends at the next comment's start, and `MapSpan` shifts it | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Backward run of spaces and tabs in front of a position (does the line start with only indentation?) | `src/Reihitsu.Core/FormattingTextAnalysisUtilities.cs` `GetLeadingWhitespaceRunStart` (used by RH8303's fix, `TrailingCommaCodeFixHelper`, RH6008, RH6017); private copies in RH3201's provider: the new `IsSpacesAndTabs` and the pre-existing walk-back loop; RH5104's `SkipLeadingHorizontalWhitespace` (pre-existing) | #1 (`rg -n "GetLeadingWhitespaceRunStart\|is \(' ' or '\\\\t'\)" src`) |
| Forward skip of spaces and tabs | private only: RH3201 `SkipSpacesAndTabs` (new), RH5104 `SkipTrailingHorizontalWhitespace`, RH5107 `SkipHorizontalWhitespace` (pre-existing); no Core owner | No shared owner exists for the RH3201 copy to drift from, so this is not a finding; see Hints |
| Fix All one fix after another in document order | `src/Reihitsu.Analyzer.CodeFixes/Core/DocumentOrderFixAllProvider.cs`, reused through `Create`; `FixAllProviderCreationTests` keeps `FixAllProvider.Create` calls with it and the provider base | single owner |
| Generic-name parse decision (RH3001-007, RH3005-008, RH3101-005, RH3105-005) | `RewriteParseUtilities.ParsesAsWritten`, called by each guard; the spec paragraphs now name forms as examples only (decision 5) | single owner; the prose does not restate the rule |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| 14 RH3201-008 single-fix tests (`FixOf…KeepsTheIndentation`, `…KeepsTheTabs`, `FixOfCommentInColumnZero…`, the renamed `FixOfCommentInFrontOfAMemberKeepsTheIndentation`) | Exact fixed text, the diagnostic reported where marked, nothing reported after the fix | Code in column 0 or 1, a lost tab, a lost follower comment, a changed line ending, or a residual diagnostic | `VerifyCodeFixUnderBothLineEndings` → `VerifyCodeFixWithEndOfLine`: markup verify with re-analysis, plus `Assert.AreEqual` on the raw fix output, under LF and CRLF | adequate |
| 6 RH3201-008 Fix All tests (four-method block, cells 12–15) | One Fix All iteration in document, project, and solution equals the single fixes applied in order, with exact text | Batch conflict, an empty line left behind (cell 14 failed this before the provider change), or a second iteration needed | `VerifyFixAllInOneIterationUnderBothLineEndings` → `VerifyEachCodeFixWithEndOfLine` with `NumberOfFixAllIterations = 1`, which also checks the line ending of every intermediate result | adequate |
| `FixOfSecondComment…CountsTheFirstCommentAsCode` (2, RH3201-005/-007) | The second comment's fix alone gives the exact text | The space in front of the second comment is removed, or no fix is offered (`null` fails the equality) | `AssertFixOfSecondCommentUnderBothLineEndings` (`TryApplyCodeFixAtAsync`, which also checks warning waves), LF and CRLF | adequate. Reporting of `/**/` is pinned elsewhere |
| `FixOfCommentTouchingANumberAndAnOperatorRemovesTheCommentAlone`, `AdjacentCommentsDirectlyInFrontOfAnIdentifierKeepTheWhitespaceInFrontOfThem` | RH3201-005 and RH3201-007 clarifications, single fix and Fix All | `return 1 +a;` or `returna` | as above | adequate |
| 10 generic-name safe-side tests (RH3001, RH3005, RH3101, RH3105) | The fix is offered and writes the exact named form; nothing is reported afterwards | Fix withheld, or different text | `Verify` (markup, LF). The rewrite touches no line break, so CRLF cannot differ | adequate |

## Failure classes dismissed
- FC-001: The new branch inspects exactly the span whose content it keeps (the indentation). See the Guard scope table.
- FC-003: Both sides of the new boundary are pinned: column 0 (`FixOfCommentInColumnZeroLeavesTheCodeInColumnZero`), code in front (`FixOfCommentDirectlyInFrontOfAnIdentifierKeepsTheWhitespaceInFrontOfIt` and its siblings), the comment alone on its line, and a multi-line comment alone on its lines.
- FC-004, FC-019, FC-021 (matrix *Trivia in a gap*): The removal covers only the reported comment and the spaces and tabs behind it. Follower comments `//`, `/* */`, `///`, and `/** */` are kept and tested. A multi-line comment's line breaks are its own text.
- FC-005, FC-020: A directive cannot follow a comment on its line and stay a directive. Disabled text holds no comment trivia. The removal starts at the comment, so a directive on an earlier line is untouched.
- FC-006: The line break and indentation between the previous token and the next token stay. `KeepsTheTokensApart` is unchanged. Every apply-fix result compiled.
- FC-007: Every `Verify`-based test re-analyzes the fixed code. Apply-fix converged on all probes.
- FC-008: `DocumentOrderFixAllProvider` replaced `BatchFixer`. Cells 12–15 are tested. `/**/ /**/` + EOL was traced and probed.
- FC-009: The new branch always removes at least the comment.
- FC-010, FC-011, FC-012, FC-014, FC-028, FC-029, FC-030: The RH3201 fix edits text and calls no formatter entry point.
- FC-013: RH3201 is a content rule. The formatter keeps empty comments, which SHARED-DIAG-010 permits.
- FC-016: Siblings are covered: tab, tab-indented, and mixed indentation; the multi-line form with and without a gap; code, `//`, `/* */`, and documentation-comment followers; class body, method body, and a continuation line. Probe: `/**/x++; /**/` gives `x++;` at the line's indentation.
- FC-017: See the Assertion adequacy table.
- FC-018, FC-036: There is no rename.
- FC-022: A comment cannot stand inside a literal. A prefix of only spaces and tabs cannot be the last line of a multi-line literal, because its closing quote stands on that line.
- FC-023, FC-024, FC-025, FC-045: No identifier, member kind, or type is read.
- FC-026: Fix All remaps the spans of later diagnostics through each change. Identical `/**/` comments on one line are tested (cells 12 and 13).
- FC-027: The multi-line form is tested. The fix has no node dispatch, so the *Parents of the handled node* matrix does not apply.
- FC-031: The summary of `ApplyCodeFixAsync` names the new case. The new inline comment and the helper summaries describe the code. The `else` branch's comment stays accurate.
- FC-032: No formatter change. The implementer's analyzer run came after the compiled change.
- FC-033, FC-034: The tests apply the fix to raw LF and CRLF text. The issue's `/**/+1;` does not compile (CS0201), and `x++;` is the same shape.
- FC-035: The 19 RH3201-008 tests failed on the unchanged production code (`05-test-implementer.md`). The expected values come from answer 1A and SHARED-FIX-002.
- FC-037: No text-only claim is made.
- FC-038 to FC-043: No unsupported shape is declared or touched.
- FC-040 (*Documentation-comment ownership*): In leading trivia, Roslyn lexes `///` and `/** */` as documentation comments whatever stands in front of them on the line, so `_a` is documented before and after the fix. The fix moves no declaration and no first token.
- FC-044: The guard reads text and models no computed result.
- FC-046: Fix All registers each fix on the current code. `ParsesAsWritten` compares locally, and each fix costs one text replace. The total is O(diagnostics × document), the same order as `BatchFixer`, which registers and applies every fix on the whole document too.

## Architecture findings
#1: a shared helper and a private copy own the same decision. `Reihitsu.Core.FormattingTextAnalysisUtilities.GetLeadingWhitespaceRunStart` and RH3201's new `IsSpacesAndTabs` (with the pre-existing walk-back loop in the same method) both decide the run of spaces and tabs in front of a position. The places that show it are `ApplyCodeFixAsync`'s new `else if` and its `else` loop, next to `RH8303ElementDocumentationHeaderMustBePrecededByBlankLineCodeFixProvider`, which makes the same line-start test through the Core helper. No input shows the copies disagreeing today: both use `' '` and `'\t'`. The defect is the second owner.

## Hints
- Decision 3 names `/**/ // note` as the comment follower that follows answer 1A's pattern ("the code or comment keeps the line's indentation"). The tests also pin `/**/ /* note */ x++;`, `/**/ /// <summary>A</summary>`, and `/**/ /** <summary>A</summary> */` under the same pattern, and the change doc's What section covers "code or another comment". I read them as decided by the recorded pattern. The PR's Review notes should list them next to the three shapes decision 3 names.
- `        /**/ /**/` alone on its line (an empty comment followed by a second empty `/* */` comment) has no test. Cell 14 is the `//` member of the same class. Apply-fix removes the line in 2 iterations, and `DocumentOrderFixAllProvider` reproduces the single fixes by construction.
- The forward skip of spaces and tabs has three private copies and no Core owner: RH3201 `SkipSpacesAndTabs`, RH5104 `SkipTrailingHorizontalWhitespace`, and RH5107 `SkipHorizontalWhitespace`. Core owns only the backward run. This is not a finding of this run.

## Follow-up candidates
_None._
