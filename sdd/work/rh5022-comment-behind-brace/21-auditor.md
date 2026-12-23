Role: auditor
Commit: 0db2e379cf2487cd38e6c11ae4aa19e5609a2bbd
Verdict: pass, text cleanup

Repair round 1. No prompt or handover carried an intended fix, a suspected cause, or a hoped-for verdict that I used.

## Scope

Repair delta: `git diff 413e0bc84396eaf3578bbd71fc4c83a883b50827 0db2e379cf2487cd38e6c11ae4aa19e5609a2bbd`. The checkout is the head SHA, `git ls-remote origin refs/heads/main` returns `1787428759e21d75d77a30710c2475bdc3072d56`, and it is merged. The scope did not grow: the repair touches the owner the run built, its readers, and the RH5022 fix. SHARED-BLANK-011 is new and serves finding 1 alone.

Runs on the head, outside the tests:

- `scripts/format.sh --force`, twice, on 14872 files, half LF and half CRLF: 22 places (behind a brace of eight kinds, on a line of its own, behind code, between members, fields, and switch sections, at the start and the end of the file) x 13 comment shapes x 13 kinds of content below x 1 and 2 blank lines. The second pass changes nothing and reports no syntax error, so no output holds CS1040. 572 files have a region inside a member and are refused as unsupported. LF and CRLF outputs are equal.
- `scripts/apply-fix.sh`, LF and CRLF, on smaller sets of these shapes: RH5022 on 704 fixtures (1408 runs: 576 fixed in one application, 480 without a fix, 352 without a diagnostic), RH7303 on 270 and RH7310 on 441 fixtures, all fixed. `invalid-result`, `not-converged`, and `parse-error` are 0 everywhere. The larger first sets ran out of memory and were replaced by these; the results they printed agree.
- For RH5022, the state of all 1408 runs was compared with an expected state derived from SHARED-BLANK-011: no mismatch.
- RH5022 on the formatter's output of 168 of these inputs: only the lines SHARED-BLANK-011 keeps, and files the formatter refuses.

### Findings of the first audit

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every listed member (RH5022 fix, formatter, RH7310 fix, RH7303 fix) keeps a blank line and gives a valid result; the members that held still lose the line. The report by RH5022 stays, as decision 11 states |
| 2 | closed | `GetOpeningBraceLineEndIndices` decides each brace at the next token of its one walk, without a search from the root; three `Cost` tests pass (`15-cleaner.md`) |
| 3 | closed | A missing brace is skipped; `VerifyBlankLineBelowMissingBraceIsNotReported` covers the inputs of the finding |

The candidate of the first audit (`/* b */ /// c` in front of a directive, no brace) is repaired as decision 14 states.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | low | `WhitespaceSpanRemovalCodeFixProviderBase`, summary, second paragraph; `RemoveWhitespaceRunCodeFixProviderBase`, summary, second paragraph | FC-031 | – | PR-introduced | Both summaries say to choose `WhitespaceSpanRemovalCodeFixProviderBase` when the fix must stay offered for every input the analyzer reports, and the other base when the fix has to refuse because of a comment or a directive in the surrounding gap. Since the repair, the first base has `CanOfferFix`, and RH5022 derives from it and refuses because of exactly such comments and directives, so the guidance contradicts the code and the sentence the repair added above it | Say in both summaries that the first base refuses only through `CanOfferFix`, for a rule that has to refuse a narrower class than any comment or directive in the gap |

Finding 4 is confined to XML documentation comments and cannot reach compiled behavior, diagnostics, or rule metadata.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Does a run keep a blank line (`TokenGapAnalysis.IsBlankLineRequiredForDirective`) | the leading trivia of one token: the `///` comment directly in front of the run, back over white space and documentation comments to an ordinary delimited comment, and the first content behind the run | the compiler's rule for a directive: a delimited ordinary comment in the leading trivia ends the state, a line break of its own restores it, a documentation comment does neither | agree in every shape run; a `//` comment always has its own line break behind it, and a comment in the brace's trailing trivia is not in the list | ok |
| The same over text positions (`FormattingTextAnalysisUtilities`) | the token that owns the start of the run; both positions are line starts | the trivia form | the same function; a position behind the last trivia means the token follows | ok |
| Withhold the RH5022 fix (`CanOfferFix`) | the reported line, the first of the run | `RemoveBlankLinesBelowOpeningBrace` | agree, except above a comment glued to a token, as SHARED-BLANK-011 states | ok |
| Start-of-body removal (`IsBlankLineLeftOverByRemoval`) | the run of blank and removed lines, content searched behind its last line | the result's text | agree; doubled blank lines still leave the first one, and in front of a closing brace no directive follows | ok |
| Removal below a documentation comment | the run behind that comment | RH8302 fix | the RH8302 fix lacks the check: known, F5, on `main` as well | ok for the run |
| Which brace ends its line (`GetOpeningBraceLineEndIndices`) | the brace and the next token that has text or trivia, or the end of the file | the formatter's previous token | agree | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Blank line that a directive needs | `TokenGapAnalysis.IsBlankLineRequiredForDirective`; its position form in `FormattingTextAnalysisUtilities`; readers: RH5022 fix, `RemoveDirectiveLines`, two removals in `BlankLineTokenCleanupRewriter` | one owner |
| Line directly below an opening brace | `TokenGapAnalysis.TryFindOpeningBraceLineEnd` and its line form | one owner, unchanged |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `…KeptBlankLineTests`: reported without a fix (directives, comments, run, glued comment, mode `Diagnose`) | the line is reported once and no fix is offered | an offered fix, or a missing diagnostic | `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate |
| `…KeptBlankLineTests`: fix deletes (six shapes outside the class, four contents directly in front of a token) | the other side of both conditions | a withheld fix, another text | `VerifyCodeFixWithEndOfLine` | adequate |
| `…KeptBlankLineTests.GetFixAllScenario` | Fix All skips the withheld line and fixes its neighbours in one iteration | a changed withheld line, a second iteration | `BatchCodeFixTestsBase` | adequate |
| `…AnalysisCostTests` | time in proportion to the size along the three shapes of finding 2 | a ratio above 20; the old code gave 53 to 58, `main` at most 6.8 (`13-test-implementer.md`) | `LinearCostVerifier` | adequate |
| `VerifyBlankLineBelowMissingBraceIsNotReported` | no report below a missing brace | a diagnostic | `Verify`, LF and CRLF | adequate |
| RH7303 and RH7310 tests (kept with four shapes, removed in front of code) | one blank line stays where needed, none in front of code | another text | exact text, LF and CRLF | adequate |
| `BlankLineThatDirectiveNeedsTests` | formatter output on both sides, one and two blank lines | another text, or a change in the second pass | `AssertRuleResult` | adequate |
| `VerifyFormatterKeepsReportedBlankLineThatDirectiveNeeds` | the formatter keeps the line RH5022 reports | a changed text, a missing report | `VerifyFormatterKeepsReportedShape` | adequate |

Changed expected values of a visible surface: the kept lines and the withheld fix are a refusal for a rare class (`sdd/policy.md`, *Code-fix coverage*; decisions 11, 15 to 17); the removals directly in front of a token follow answer 1; the removal above a glued comment is `main`'s output. Below a missing brace, nothing is reported because RH5022-001 speaks of a line that ends with an opening brace, on `main` as well. No rule page changed.

## Failure classes dismissed

- FC-001 to FC-003, FC-005, FC-016, FC-019 to FC-021: both sides of each condition are in the runs under `Scope`; no counterexample.
- FC-004, FC-006: no comment, directive, or disabled text is dropped; every result parses, and every fix result compiles.
- FC-007 to FC-009: one application each, or one per region; the RH5022 fix is offered only where it changes the text.
- FC-010 to FC-012: the second pass is a no-op under LF and CRLF, also where the region rewriter requires a blank line; no loop added.
- FC-013: the kept line is reported by decision, and SHARED-DIAG-010 names the exception.
- FC-015: one owner (`Policy ownership`).
- FC-017, FC-033 to FC-035: exact texts taken from the spec examples; the shape of finding 1 itself is tested.
- FC-028, FC-030: the check reads the visited token's trivia alone; the RH5022 fix still edits only the run.
- FC-032: only a handover changed since the last Release build and the focused runs of `19-cleaner.md`.
- FC-044: the check reads the trivia around the line and models no directive's outcome.
- FC-046: finding 2 is closed; the new check costs one token search per diagnostic and one pass over that token's trivia.
- FC-014, FC-018, FC-022 to FC-027, FC-029, FC-036, FC-037 to FC-043, FC-045: no literal, identifier, member kind, rename, type, new rule, or unsupported shape is involved in the repair.

Checks 7, 9, and 11: no finding. No edit outside the run's scope, no tracker number, no `TODO`. The rare class is refused with one cheap check, not handled.

## Architecture findings

_None._

## Hints

- `main` reports the blank line in `class C`, three line breaks, `int x; }`; the head does not. The change doc does not list it (`11-spec-author.md` and `16-spec-checker.md` say so as well). The unchanged RH5022-001 decides it, so nothing is in question; the PR can name it under `Review notes`.

## Follow-up candidates

_None_ beyond F5.
