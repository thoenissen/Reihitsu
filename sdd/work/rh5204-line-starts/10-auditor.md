Role: auditor
Commit: 831f5ec757ae0d95b0f54977c8c6cd80c0a322d5
Verdict: pass, text cleanup

No suspected cause or intended verdict was in my prompt.

## Scope

Full audit of `git diff origin/main...HEAD`. Head `831f5ec7`, base `origin/main` `2c9067ff`, which is the merge base, so it is merged. Clean checkout. `scripts/lane-check.sh behavior-change`: confirmed.

What I ran, besides tracing:

- **Formatter output, `main` against head.** Both CLIs, on 1,062 files of `thoenissen/Scruffy`, 400 of `src/`, and 300 of `tests/Reihitsu.Formatter.Test`. Each line had a random indentation, except the lines of raw strings (which 06 left out), directives, and all lines of files that hold a verbatim string. The CLI formatted 944, 396, and 269 of them; all results are byte-identical.
- **SHARED-DIAG-010.** RH5204 on those 1,609 formatted files, LF and CRLF: 0 diagnostics, 0 analyzer failures.
- **Constructed inputs**, 11 files, `scripts/apply-fix.sh` in LF and CRLF, against RH5204-001 to RH5204-006. The fix was run on 8 of them; it converges, and each fixed line has the expected column. Of the 7 I also formatted, the 4 the formatter accepts are clean for RH5204; the other 3 it refuses as unsupported. Shapes: every statement kind, statements that start with `*`, `(`, a literal, `default`, `typeof`, `await`, or `base`; event accessors with attributes; a second member or statement wrapped behind code; labels on one line; comments in front of `else`, `catch`, `finally`, and an embedded body; top-level statements with an attributed local function; several file lists on one line; a statement lambda inside an interpolation hole; `delegate { }`; comments at the end of the file behind another comment, a directive, or a region, without a final line break, and in a file with no code.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `tests/Reihitsu.Analyzer.Test/Formatting/RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzerTests.cs`, lines 806 to 808, summary of `VerifyNoDiagnosticsForUnbracedWhileBody` | FC-031 | – | PR-introduced | The summary says that the body is a `return` "because `ShouldAnalyzeToken` only analyzes tokens whose immediate parent is a `StatementSyntax`, so an expression-statement body would not exercise the fix". This change removed `ShouldAnalyzeToken`, and an expression statement is now judged | Delete that sentence; the first sentence describes the test |

Why finding 1 is text only: it is confined to the `///` summary of a test method, so it cannot reach compiled behavior, diagnostics, or rule metadata. The class, a comment that still states the old rule: I searched `src/`, `tests/`, `sdd/`, `squad/`, and `documentation/` for the removed and moved names, and read the comments that name RH5204 or give a reason in its two older test classes. No other member was found.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `SyntaxIndentationUtilities.BeginsPartAtScopeLevel`: does the token begin a part placed by its scope | The token, and every ancestor whose full span starts with it, then the first ancestor that starts earlier (for its attribute lists) | `ContinuationLineContributor.FindContinuedConstruct`, which now calls it | Same parts as `main`'s formatter predicate, now shared. `FullSpan.Start` for `SpanStart` differs only for a node that starts with a token without text; I found no valid construct with one. Braces ask `IsIndentingScope`, which differs only when a brace is missing: a syntax error, where fixes that format are withheld (SHARED-FIX-011) | holds |
| `StandsAtScopeLevel` in the analyzer | The above, plus `[` of a list owned by the compilation unit | The formatter places that `[` at level 0 and calls no line inside the list a continuation | The difference is stated in RH5204-001 and in the predicate's summary | holds |
| `IsKeptSemicolonBehindClosingBrace` in the formatter | The `;` | RH5204-001 leaves the `;` unreported | The difference is decided in the change doc | holds |
| Block body of a lambda or an anonymous method | `ComputeBlockIndentation` returns at the block, so its tokens and the comments in front of them get no entry | RH5204-004 | Also inside a hole, an anonymous object, and an argument | holds |
| Comment at the end of the file | Leading trivia of the end-of-file token that starts its line; line `-1` keeps a comment on the last line in | Formatter `CommentIndentationContributor`, with the same `StartsLineAtLeadingTriviaIndex` | Both write column 0; a comment behind `}` on its line stays | holds |
| Skip of literal lines removed | — | RH5204-004, SHARED-DIAG-003 | Only a token first on its line, a comment that starts its line, or an active region gets an entry, and none of these starts inside literal text | holds |
| Early answer in `StartsLineAtLeadingTriviaIndex` | The trivia directly in front, whitespace skipped | The full walk (`AnalyzeTriviaList`) | An end-of-line trivia sets "line break seen, no content", so the walk also answers `true`, with and without a previous token | holds |
| `GetChildIndentLevel` without a scope range | The parent's range | `IsInsideScopeRange(…, null)` was `false` | Same result | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which token begins a part placed by its scope | `SyntaxIndentationUtilities.BeginsPartAtScopeLevel`; users are the analyzer and `ContinuationLineContributor`. The formatter's three private helpers are gone | one owner |
| Level of a node | `SyntaxIndentationUtilities.GetChildIndentLevel`, read by the analyzer and `LayoutComputer` | one owner, unchanged |
| Expected indentation by line | `BuildExpectedIndentationMap`, read by analyzer and code fix | one owner, unchanged |
| Whether a trivia starts its line | `TokenGapAnalysis.StartsLineAtLeadingTriviaIndex` | one owner |
| List of the parts in the specs | FMT-INDENT-034; RH5204-001 refers to it and names only what it lacks | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Tests of `…LineStartTests` that use `VerifyEveryLineIsFixed` | Exactly the marked spans are reported; one application per diagnostic and one Fix All give the exact text | A missing or extra diagnostic, a moved neighbour line, a second Fix All iteration | exact text, LF and CRLF | adequate |
| Tests that use `VerifyNothingIsReported` | Lines without a level are not reported | Any diagnostic; each input has wrong columns, so silence is not vacuous | LF and CRLF | adequate |
| `CommentAboveALineIndentedWithATabIsReported` | The comment is reported, the tab line not | A missing or extra diagnostic | LF and CRLF; no fix, because SHARED-FIX-015 withholds it | adequate |
| `CommentsAboveLinesThatStartWith…`, `EveryKindOfCommentAtTheEndOfTheFile…` | Same result whether or not documentation comments are parsed | A difference between the modes | `VerifyCodeFixInEveryDocumentationMode` | adequate |
| Three `VerifyFormatterFixes…` tests | Formatter output is clean and has the fix's columns | A diagnostic on the output, another text | `VerifyFormatter` | adequate |
| Three cost tests | Linear time in the chain, the lists, and the comment run | Ratio above 20 for eight times the input; 05 and 07 measured 38, 54, 61, and 62 on quadratic code | `AssertAnalysisGrowsLinearlyAsync` | adequate for `//` runs; see *Hints* 1 |
| Two `BeginsPartAtScopeLevel…` tests in Core | Later labels of a section count; the lists of the file do not | Mutations that 07 lists | direct call | adequate |
| Two `VerifyEmbeddedIf…` tests (changed) | RH5204-001 now covers `X();` | Another count or column | exact text | adequate; expected value follows from RH5204-001 |
| `GetNonFormattableLineIndices…` (changed) | Same expected lines through the remaining public caller | A missing or extra line | direct call | adequate |

**Visible output is decided** (check 10). Cases 1 and 2 of the change doc: the maintainer's decision on thoenissen/Reihitsu#1124 Q1. Cases 3 to 5: the three answers in `00-lead.md`. Case 6: on `main`, RH5204-001 demands the report for `private string _a = "a";`, RH5204-004 exempts only a line that starts inside a literal, and SHARED-DIAG-003 calls the code around a literal code. The attribute lists of a type and statements that start with an operator follow the reason of the first decision. No rule page changes; `documentation/rules/RH5204.md` stays correct.

**Issue goals** (check 1). Every input of thoenissen/Reihitsu#1157 and of its comment is in a test with both the report and the fix; the change doc exists; correct lines stay unreported.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-015, FC-016 — checked in the tables above; none fails.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the fix replaces only whitespace at the start of a line. Conditional code and `#pragma` between lists and declaration, and comments in every position above, were constructed: each line is judged alone.
- FC-006, FC-018, FC-023, FC-024, FC-025, FC-036, FC-045 — no token, name, or type is rewritten or read. Which member kind or name a line starts with does not matter to the predicate.
- FC-007, FC-008, FC-009 — each fix clears its own diagnostic and edits only its own line or `///` run; Fix All needs one iteration for 23 diagnostics. The later lines a fix leaves behind are what RH5204-006 demands.
- FC-010, FC-011, FC-012, FC-013, FC-014, FC-032 — formatter output identical to `main` on 1,609 files, and clean for RH5204.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*; expected values come from the spec examples (05).
- FC-022 — literal lines traced and constructed.
- FC-026 — the fix works on lines, not on re-resolved tokens.
- FC-027 — nesting in unbraced bodies, switch sections, extension blocks, local functions, and lambdas inside holes and anonymous objects constructed.
- FC-028, FC-029, FC-030 — no fix formats a node here; the only formatter change is the shared predicate, whose result is the same for a detached root.
- FC-031 (not dismissed) — changed summaries read against the code: they match. An unchanged test summary does not: finding 1.
- FC-037 — no text-only claim.
- FC-038 to FC-044 — no shape is declared, and no guard models a computed result.
- FC-046 — attribute lists, chains, and `//` runs are linear by the tests; the walk stops at the first ancestor that starts earlier, so nested parentheses cost a constant per token. One rare member remains, see *Hints* 1.
- Matrices for removed tokens, gaps, documentation ownership, built tokens, picked elements, converted types, anchor tokens, ordering moves, and tab width — the change has none of these decisions.

## Architecture findings
_None._ The finding of 03 is resolved: one predicate in `Reihitsu.Core`, and the two differences stay with their users.

## Hints

1. **A run of comments, each directly behind a `///` comment or a directive, still takes quadratic time** (FC-046). The early answer in `TokenGapAnalysis.StartsLineAtLeadingTriviaIndex` sees only an end-of-line trivia, and a `///` comment or a directive holds its own line break. 16,000 alternating lines `// c` and `/// d`: 32 s at the end of the file on the head, 60 s above a type on `main`, 4 s for an empty class (`apply-fix.sh --diagnostics-only`, Debug, both line endings, start-up included). It is no finding: the shape is a rare input class, `main` has the same cost above a token, and only the path at the end of the file is new. Handling it would add a case for a rare shape to a helper the formatter runs (`sdd/policy.md`, *Special cases do not grow the source*). The lead may still take it in, since it is a condition on the trivia kind.
2. **`squad/deferred/blank-lines-inside-interpolation-hole.md` names RH5204 as a user of the shared literal-line helper** and says its hole indentation waits on thoenissen/Reihitsu#951. RH5204 no longer reads that helper, and the issue is closed. The register is the lead's to correct.

## Follow-up candidates
_None._
