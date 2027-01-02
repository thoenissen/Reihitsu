Role: auditor
Commit: b7d55bbc01af6c808df2c7d429c27e9f9e91c1f1
Verdict: pass, text cleanup

The prompt carried no intended fix, no suspected cause, and no hoped-for verdict. It named the branch's head instead of a SHA; the audited SHA is the one above.

## Scope

Full audit. Head `b7d55bbc01af6c808df2c7d429c27e9f9e91c1f1`, base `origin/main` `c5c7e88dc13f3b114d14ecad8ff763617ea8f77d`. `git ls-remote origin refs/heads/main` gives the base, and the base is the merge base of both, so it is merged. Behind the merge commit 5caf1e0 only `00-lead.md` changed. The diff is what the handovers describe; `scripts/lane-check.sh behavior-change`: confirmed.

Both findings are confined to Markdown and cannot reach compiled behavior, diagnostics, or rule metadata:

- #1 changes *Non-goals* bullets of two specs, no requirement.
- #2 changes one sentence of a rule page below *How to fix it*. The output it describes is decided (RH5129-004, fourth clause of its first example), so only the sentence is wrong. The page's examples stay.

How it was checked, besides reading: 285 fixtures of my own in a temporary directory, under LF and CRLF, run on the built rules.

- Shapes: 23 kinds of line break, comment, and directive inside a constraint, each in 6 positions; what stands in front of and behind the clause, on its line and on other lines; no-break space, form feed, U+2028, U+0085, tabs in comments, blank lines; conditional groups that split a clause, `#nullable`, `#line`; local functions in lambdas and in verbatim, raw, and ordinary interpolations; several clauses and types on one line.
- `scripts/compile-fixture.sh`: 279 compile; the 6 others need an unsafe context (CS0214) and parse.
- `scripts/apply-fix.sh` per rule: 556 arms fixed, 112 without an offered fix, 1042 without a diagnostic; no `not-converged`, `no-progress`, `analyzer-failure`, `invalid-result`, or line-ending drift. Every arm took one iteration, except the one fixture that holds several reported clauses.
- No fix result differs from its input in a character other than whitespace. No rule still reports a fix result of its own. Another of the three rules reports only clauses the applied fix did not touch.
- Where whitespace, a conditional group, or what stands in front of the clause varies, the clause of the fix result equals the clause of the formatted input (no difference).
- Formatting all 285 fixtures: what the three rules still report stands only in files the formatter refuses (FC-013).

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `sdd/specs/analyzer/RH6028.md`, *Non-goals*, second bullet; `sdd/specs/analyzer/RH6002.md`, *Non-goals*, first bullet | FC-016 (stale sibling statements) | – | PR-introduced | The lists of which rule owns a line break were updated in RH5107, RH5110, and RH5125, but not in two siblings. RH6028, which came in with the merge of `main`, says that "a line break inside a clause" belongs to the formatter (FMT-BREAK-037); RH5128, RH5129, and RH5130 now report three of these line breaks. RH6002 names RH5107 and RH5125 for a comma that starts or ends a line and leaves out RH5130. Members checked and right: RH5107, RH5110, RH5125, the `Why` of FMT-BREAK-037, RH6021, RH5102 | Name RH5128 to RH5130 next to the formatter in RH6028, and RH5130 in RH6002 |
| 2 | low | `documentation/rules/RH5129.md`, *How to fix it* | – (documentation) | – | PR-introduced | "The code fix puts each constraint on its own line" is wrong for a clause whose only line breaks are ones that formatting joins inside a constraint. `where T : class, IEquatable<⏎T>` is reported, and the fix writes `where T : class, IEquatable<T>` (run; RH5129-004 states it). The page of RH5102 names this exception. The pages of RH5128 and RH5130 are right, because a line break behind the colon or in front of a comma always wraps the clause | Add the exception in the words of the RH5102 page |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5128: first constraint below the colon | The gap between the colon and the first token of the first constraint: a line break in it, and no comment, directive, or disabled text | `GenericConstraintLineBreakRewriter.PlaceOneConstraintPerLine`, `JoinGap` of the same two tokens, which refuses the same trivia | Same gap, same helpers of `SyntaxTriviaUtilities` | holds |
| RH5129: two neighbours share a line | Both gaps next to each comma | `PlaceOneConstraintPerLine`, which writes a line break behind each comma that has none | Same gaps; a break in front of the comma separates in both, because the formatter moves the comma up first | holds |
| RH5129: the constraints are multi-line | First token of the first through last token of the last constraint | `IsWrapped`, which also counts a break in front of and behind the colon, and judges after the joins | Differs on purpose: answers 2 and 4, FMT-BREAK-037 `Why`, P11; after formatting nothing is reported | holds |
| RH5130: comma on a later line | The gap between a constraint's last token and its comma | `JoinGap` in front of each comma; the precheck for a comment or a directive there (FMT-UNSUP-009) | Same gap; the refused shapes are reported without a fix (RH5130-002) | holds |
| All three: syntax error | The whole tree | `ReihitsuCodeFixProviderBase`, syntax-error verdict per tree | Same span | holds |
| Fix offered | `FindUnsupportedSyntax(clause)` | The precheck on the target of `FormatNodeInDocumentAsync`, the same clause node | Same node (SHARED-FIX-010, FC-043) | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Partly wrapped list, an element behind a multi-line one included | `SeparatedListLineUtilities` (RH5127, RH5129); `SyntaxNodeUtilities.IsPartlyWrapped` (RH5102, RH5109) | Two readings, each with its specs; both summaries name the difference. RH5127's private copy is gone, and its decision is unchanged: the same two checks on the same gaps, in the same order around the syntax-error verdict |
| Layout and withheld fix of a constraint clause | `ConstraintClauseLayoutCodeFixProviderBase`, one for the three fixes; stated once, in RH5129-004 and RH5129-005 | one owner |
| Layout around parts | `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` | reused |
| Line break in a gap; trivia no join crosses | `SyntaxTriviaUtilities.AreSeparatedByEndOfLine`, `WouldJoinAcrossUnjoinableTrivia` | reused |
| Syntax error in the file | `SyntaxTreeErrorVerdictCache` | reused |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `…AreReported`, `…IsReported`, `…NotReported` of the three classes, and the trivia matrices of RH5128 and RH5129 | Exactly the marked spans are reported, for each owner, LF and CRLF | A missing, extra, or shifted span | `Verify` | adequate |
| `…InEveryDocumentationMode` | The verdict does not depend on how `///` and `/** */` are parsed | A difference in one mode | `VerifyInEveryDocumentationMode` and its no-fix variant | adequate |
| `FixLaysOutTheClause`, `…MovesAConstraint…`, `EveryKindOfConstraint…`, `SharedLineAtEveryPosition…`, `CommaAtEveryPosition…`, `KeywordKeepsItsColumn` | The exact text, in one application, LF and CRLF | Any other character, or a second iteration | `VerifyCodeFixWithEndOfLine`, `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| `FixKeepsTheLineOfEveryKindOfTriviaInEveryGap` | Comment, directive, and disabled text keep their line; the result is the formatter's | Another text, or a second formatting that changes it | as above, and `AssertFormattingChangesNothing` | adequate |
| `FixMovesEveryKindOfTriviaInsideAConstraintWithTheConstraint` | The code of a constraint moves as one piece | Another text | `VerifyCodeFixWithEndOfLine` | adequate; formatting may change the result here (answer 5) |
| `FixIsWithheld…`, `CommentOnAChangedLine…`, `ReportedTabInTheFile…` | Reported, and no action | An offered action or a missing diagnostic | `VerifyNoCodeFixIsOffered` | adequate |
| `FixAllLeavesTheClausesWhoseFixIsWithheld`, `FixAllCorrectsEveryDiagnostic` | Fix All equals the single fixes and keeps the withheld clauses | A changed withheld clause | `Verify` with iteration counts, `BatchCodeFixTestsBase` | adequate |
| `VerifyFormatter…` of the three formatter classes | Formatted code raises nothing | A diagnostic on the formatter's output | `VerifyFormatter` | adequate |
| `…AnalyzedInLinearTime` (five), `ApplyingTheRH51…FixGrowsLinearly…` (three) | Cost grows with the list or the nesting, not with its square | A ratio above the limit | `AnalysisCostVerifier`, `LinearCostVerifier` | adequate for the input each summary names; the RH5130 fix input has one misplaced comma (first hint) |

Visible output (check 10): the expected values of these tests are examples of RH5128 to RH5130, follow from RH5129-004 or RH5129-005 and the formatter requirements they name, or are maintainer answers 1 to 6 of both batches. None is undecided.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-015 — checked above; no mismatch.
- FC-004, FC-005, FC-019, FC-020, FC-021 — matrices of the tests plus my fixtures; nothing dropped or relocated.
- FC-006, FC-022, FC-023 — only whitespace changes; a verbatim identifier and the tokens of each result were compared.
- FC-007, FC-008, FC-009, FC-010, FC-011, FC-012, FC-030 — one iteration, the clause is stable under formatting, and code outside the clause is unchanged.
- FC-013, FC-014 — formatted fixtures raise nothing; the line-break phase owns the layout (FMT-BREAK-037).
- FC-016 — RH5127 uses the same helper; the three rules share one fix base. Its documentation case is #1.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; the handovers state that no expected value came from a run.
- FC-018, FC-036, FC-045 — no rename and no type is read.
- FC-024, FC-025, FC-026, FC-029 — a partial type, an expression body, and two clauses on one line were run; the fix finds its clause by position on the current tree; no key/value layout.
- FC-027, FC-028 — every owner, a nested local function, a lambda, and interpolations; the fix formats in the document only.
- FC-031 — the changed summaries of RH5127's analyzer, `SyntaxNodeUtilities.IsPartlyWrapped`, and the cost class describe the code.
- FC-032 — the lead's Release build and focused runs are of the merged tree.
- FC-037 — no text-only claim.
- FC-038 to FC-042 — no phase and no declared shape changes. FC-043 — the query gets the formatted node.
- FC-044 — neither the analyzers nor the fixes model a result; the fix reads the formatter's.
- FC-046 — the three analyzers are linear; for the RH5130 fix see the first hint.

## Architecture findings

_None._

## Hints

- **The RH5130 fix on a clause whose commas all start a line costs quadratic time (FC-046).** The cause is pre-existing: `GenericConstraintLineBreakRewriter.PlaceOneConstraintPerLine` rebuilds the clause once per comma through `JoinGap`. Row 4 of *Decisions taken* decides it, and the measurements of `04-test-implementer.md` show it only from thousands of constraints, so it is no finding. By reading, a Fix All adds one formatting of the clause per reported comma (`DocumentOrderFixAllProvider`), as for RH5125.
- **Two shared requirements name the constructs or rules they cover and do not name this one.** FMT-PIPE-035, *The shape around the parts*, lists the constructs whose shape depends on a part and leaves out the constraint clause. The `Why` of SHARED-FIX-013 explains laying out the lines above a part only for a rule whose diagnostic judges a comment's column, which RH5129 does not. Neither statement demands another output: RH5129-004 and RH5129-005 state it, and SHARED-FIX-013 lets a rule's spec do so.

## Follow-up candidates

- The RH5127 page holds the same sentence as #2 ("The code fix puts each argument on its own line"). By reading only; pre-existing text, damages no user code, no corpus hit looked for. It fits an adjacent wording fix next to #2, if the lead wants it.
- The three candidates in `00-lead.md` stand; nothing else is new.
