Role: auditor
Commit: 3ceef1ce8fba660cf4dfab9ec934ad27760e1d2a
Verdict: pass

No prompt or handover carried an intended fix, a suspected cause, or a hoped-for verdict.

## Scope

Head `3ceef1ce8fba660cf4dfab9ec934ad27760e1d2a`, base `a28f32e819c3a01e88d4c496f328296c84ab5950` (`git ls-remote origin refs/heads/main` agrees, and it is the merge base). Full audit. The diff is what the handovers describe; `scripts/lane-check.sh behavior-change`: confirmed.

Traced: the whole diff, and the counterparts `RH5114` (analyzer and fix), `SyntaxTokenNavigationUtilities.GetPreviousToken`, `ReihitsuCodeFixProviderBase`, `FormattingTextAnalysisUtilities`, FMT-BREAK-064. Not re-run: the build and the focused tests of the implementer, the cleaner, and the spec checker.

Executed: `scripts/apply-fix.sh RH5119` over 10 fixtures under LF and CRLF, of which 2 parse and 8 are refused as `parse-error`; those shapes and further ones ran in a harness outside the repository against the Release assemblies the cleaner's and later runs left under `tests/Reihitsu.Analyzer.Test/bin` (the analyzer on 19 inputs with a syntax error or an unusual element in front, the fix on 8 of them). Wherever a fix was offered, it changed only the whitespace of the gap.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether a directive is reported: `StartsOnLineOfPreviousElement` | The nearest token with text in front of `extern`, its kind and parent, and the start lines of both tokens | RH5114's method of the same name; `MemberLineStartRewriter` through `EndsHeaderElement` | Same owner for the semicolon. RH5114 also accepts a using directive without its semicolon; RH5119-001 names the semicolon only (first hint). The `UsingDirectiveSyntax` member of `EndsHeaderElement` is not reached: the parser keeps no extern alias directive node behind a using directive, in a file and in a namespace (run) | ok |
| Whether the fix is offered: `TryGetEditablePreviousToken` | From the end of the previous token to the start of `extern`, the exact span the fix replaces | The analyzer's predicate, which it calls; RH5114's guard, which asks for any syntax error touching the gap | Guard span and edit span are equal. Wider than RH5119-004 only for comments, which SHARED-FIX-017 withholds as well | ok |
| Which line gives the indentation: `GetLineIndentation(Externs[0])` | The line of the scope's first extern alias directive, or of the comment it begins in | RH5114 with `Usings[0]`; `UsingDirectiveOrderingRewriter` | One helper; the logic is unchanged by the wider parameter type | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which token ends a header element | `SyntaxTokenPositionUtilities.EndsHeaderElement`; used by RH5114, RH5119, `TargetAttributePlacementAnalyzerBase`, `MemberLineStartRewriter` | one owner |
| Indentation of a split-off directive | `UsingDirectiveOrderingUtilities.GetLineIndentation`; stated once, in SHARED-USING-010. `DocCommentElementNormalizer.GetLineIndentation` decides about XML elements | one owner |
| Whether a gap is only whitespace | `FormattingTextAnalysisUtilities.IsWhitespaceOnly`, reused | no new copy |
| The gap edit | `ApplyCodeFixAsync` of RH5114 and of RH5119 are nearly equal; the decisions inside have one owner each, and the results agree | cleanup, already a register candidate in `00-lead.md` |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DirectiveBehindAnotherDirectiveIsReported`, the `NoDiagnostic…` tests | RH5119-001, RH5119-002 | A missing, extra, or shifted diagnostic | `Verify` with markup: exact set of ID and span; the line-break rows in two documentation modes | adequate |
| The tests on `VerifySingleFix` | RH5119-003, SHARED-USING-010 | Any other result text or line ending | Exact text under LF and CRLF, and a second comparison of the raw text of one application | adequate |
| `EveryDirectiveMovesOntoItsOwnLine`, `EveryDirectiveBehindFileScopedNamespaceHeadIsReportedAndMoved` | Single fixes and Fix All agree | A second Fix All iteration, or another text | `VerifyEachCodeFixWithEndOfLine`, one iteration | adequate |
| `FixAllCorrectsEveryDiagnostic` | Identical directives are told apart (FC-026) | One directive moved twice or not at all | Four diagnostics, message checked, one iteration | adequate |
| `CommentOnTheLineWithholdsTheFix`, `TabBetween…`, `SkippedText…` | SHARED-FIX-017, SHARED-FIX-015, RH5119-004, with both sides of the boundary | An offered action, or a withheld one in the neighboring gap | `VerifyNoCodeFixIsOffered`, `TryApplyCodeFixAtAsync` at a named directive | adequate |
| `DirectiveAtTheEndOfTheFile…`, `FileWithoutALineBreak…` | SHARED-FIX-008 | Another line ending | Exact text | adequate |
| The three formatter tests | FMT-BREAK-064, FC-013 | A diagnostic on the formatter's output, or a change in the second pass | `VerifyFormatter`, LF and CRLF | adequate |
| The three cost tests | FC-046 | A ratio above 20 for eight times the input (quadratic: 64) | `LinearCostVerifier`; asserts the number of actions; `05-test-implementer.md` records the regressions they detect (ratios 30 to 74) | adequate |

Visible output (check 10): every expected value follows an example of RH5119-001 to -004 or a recorded answer (batch 1: 1A, 2A, 3A; batch 2: 1A, 2A). The values without an example of their own — the comment clause and the wrapped namespace head — follow from SHARED-USING-010 and batch 2, 1A. The rule page repeats the decided title.

## Failure classes dismissed

- FC-001, FC-002, FC-003 — guard and edit spans are equal; both sides of each boundary are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the fix replaces whitespace only; a directive cannot stand in a gap on one line; every member of the trivia matrix is reported without a fix or not reported.
- FC-006, FC-009, FC-018, FC-022 to FC-025, FC-028 to FC-030, FC-036, FC-045 — no node is built, renamed, or formatted, no type is read, and an offered action always inserts a line break.
- FC-007 — one application silences the diagnostic; the moved line that RH5204 then reports behind an opening brace is decided (batch 1, 1A; batch 2, 1A).
- FC-008, FC-026 — edits are disjoint gaps, found by position; tested with identical directives.
- FC-010 to FC-012 — no formatter phase changes; FC-013, FC-014 — FMT-BREAK-064 owns the line start, and its output is tested against the rule.
- FC-015, FC-016 — see *Policy ownership*.
- FC-017 — see *Assertion adequacy*.
- FC-027 — file, block namespace, nested namespace, file-scoped namespace, and a directive over two lines are covered.
- FC-031 — every changed summary describes the code, the widened `GetLineIndentation` and `EndsHeaderElement` included.
- FC-032 — no compiled change after `085cde9`; the cleaner and the spec checker ran on the final code. FC-033, FC-034 — not a bug fix. FC-035 — `05-test-implementer.md` states that the values came from the spec and the answers. FC-037 — no comment-only claim.
- FC-038 to FC-043 — no shape is declared unsupported. FC-044 — the guard models no computed result.
- FC-046 — the previous token is found by position, the first directive by index, and the guard reads the gap only.

## Architecture findings

_None._

## Hints

- **Incomplete directives inside a namespace.** `03-skeptic.md` says a missing semicolon gives no directive node and lists it as not reachable. That holds in a file, not in a block or file-scoped namespace, where the parser keeps every `extern` as a directive node. Observed with the built analyzers:
  - `extern alias X extern alias Y;` in a namespace: nothing is reported for `Y`. For `using X = System.Int32 using Y = System.Int32;` there, RH5114 reports the second directive.
  - `namespace N; extern class C { }`, and `extern alias X; extern` while typing: `extern` is reported as an extern alias directive. The fix is offered and only breaks the line in front of it.

  Not a finding: the code does what RH5119-001 says (the token in front must be the semicolon), none of these inputs compiles, and no fix damages text. No spec sentence, no answer, and no test of the run names the shape; whether RH5119 should match RH5114 here is the lead's to decide.
- The change doc says no input was found where skipped text and any syntax error next to the gap differ. Two exist: `namespace ; extern alias X;`, and `extern alias ; extern alias Y;` in a namespace. The error touches the gap and nothing is skipped; the fix is offered, as RH5119-004 states, and the result is correct. The sentence reports what was found then, so it is not wrong.

## Follow-up candidates

_None._ The two candidates in `00-lead.md` are confirmed as cleanup and register entries; nothing to add.
