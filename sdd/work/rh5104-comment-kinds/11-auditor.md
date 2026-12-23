Role: auditor
Commit: 43b69235d3fff49c1835dafcb7db224ef983befe
Verdict: findings

## Scope

Full audit of `origin/main` (1787428759e21d75d77a30710c2475bdc3072d56) against 43b69235d3fff49c1835dafcb7db224ef983befe. The checkout is the head, `git ls-remote` gives the same main, main is merged (merge base = main), the tree was clean, and the diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: confirmed. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Probes, outside the repository, against the Release build of the head:

- **Random classes against the compiler.** 578 compiling sources under LF and CRLF, with `//`, `///` (one line and runs), `/** */` (one line and several), `/* */`, `/*** ***/`, and `#pragma` in random gaps of fields, methods, bodies, an enum, a property, a delegate, a nested namespace, attribute lists, and multi-line, nested interpolated strings: 10388 reports. The reported spans were equal in `None`, `Parse`, and `Diagnose`, and equal to an oracle built from the token lines, the string spans, and the compiler's documentation file. Each of the 6473 offered fixes compiled, kept every token and comment text, left the documentation file unchanged up to whitespace, and removed exactly one diagnostic; it was the same text in `Parse` and `Diagnose`. In the second part of the run (350 of the 650 generated sources), each of the 322 fixes withheld by RH5104-008 alone would have changed the documentation file. No deviation.
- **Changed shared helper.** `IsDocumentingComment` of the head against the version of `origin/main`, on 20000 random sources, half of them with tokens dropped or inserted, in `None` and `Parse`: 1771758 comments, no difference. This covers the open input of `06-implementer.md` (missing tokens) and decision 9 of `00-lead.md`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `RH5104CommentsMustBeOnTheirOwnLineAnalyzer.OnSyntaxTree`: the token walk with `descendIntoTrivia: true`, its filter `node is not StructuredTriviaSyntax or SkippedTokensTriviaSyntax`, and the comment above it | FC-031 | – | PR-introduced | The comment says that skipped tokens are visited "because the comments next to a syntax error belong to them". They do not: the parser takes the trivia off a token it skips and leaves it on the neighbouring token of the tree. The walk into trivia therefore never finds a comment, and the filter has no effect. No output is wrong | Implementer: `syntaxRoot.DescendantTokens()` without the filter and the comment; it does not enter directives or documentation comments either. No new test is needed |

Evidence for finding 1:

- In `M(); ) /* a */ ] /** b */ M(); // c`, `/* a */` belongs to the `;` in front and `/** b */` to the `M` behind, not to `)` or `]`. The head reports all three comments in `None` and `Parse`.
- In 40000 parses of random sources (20638 with a syntax error), none of the comments belonged to one of the 187535 skipped-token trivia.
- With `or SkippedTokensTriviaSyntax` removed, all 156 RH5104 tests pass. That is no missing test, because the arm decides nothing.

Class of finding 1, the kinds of structured trivia the filter decides: skipped tokens — hold no comment, the arm is dead; directives and documentation comments — must not be entered, and are not entered without `descendIntoTrivia` either.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Comment documents a declaration (`GetDocumentationStartIndex`) | the token's whole leading trivia, from its end back to the first separator in front of a documentation comment | `IsDocumentingComment`, which now calls it; the compiler | agree (both probes) | ok |
| Token starts a declaration (`GetDeclarationStartingWith`, by position) | ancestors that start at the token's full start | the former comparison with `GetFirstToken` | agree, also with missing tokens | ok |
| Comment inside a multi-line interpolated string | from the start of the string's first token to the end of its last, every enclosing string | `StartsInsideLiteralOrComment` in the fix, on the line start | different decisions; a comment behind the string is reported without a fix, one in front is moved, as RH5104-006 states | ok |
| Comment shares a line with code (`GetCodeLines`) | every line a token overlaps, first to last line of the comment | the former search per comment | agree | ok |
| Moved comment would document (`WouldDocumentDeclaration`) | first token of the comment's line, comment text | `GetDocumentationStartIndex` and the compiler, on the result | agree; no fix withheld without need, none offered that changes documentation | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which comment documents a declaration | `CommentPositionUtilities` only | ok |
| Which token starts a documentable declaration | `CommentPositionUtilities.GetDeclarationStartingWith` only, analyzer and fix | ok |
| One location per `///` line | `CommentPositionUtilities.GetCommentLocations` only | ok |
| What is a `/** */` comment | the parsed tree (RH5104 and its fix); `IsMultiLineDocumentationText` by text (the other rules) | differ on `/***`, justified by RH5104-009 and decision 5; already in the follow-up list |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The `…AreReported` and `…AreNotReported` tests | exact reported spans in each mode | a missing, extra, or shifted span | `Verify` with markup, LF and CRLF | ok |
| The `NoFixIsOffered…` tests, `ACommentBehindTheDocumentation…` | reported, no action registered | any registered action | `VerifyNoCodeFixIsOffered` in each mode, LF and CRLF | ok |
| The `…Moved…` tests | exact fixed text and exact remaining reports | any other text or report | `Verify`; `None` checks the diagnostics of both texts only, and the names and remarks say so | ok |
| `FixAllCorrectsEveryDiagnostic` | Fix All over a `///` and a `/** */` | a diagnostic left, other text | `BatchCodeFixTestsBase` | ok |
| The four cost tests | analysis grows linearly | ratio above 20 for 8 times the size | `LinearCostVerifier`; the input is parsed before the measurement, in `None` the analyzer's own second parse is measured too | ok |

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-004, FC-005, FC-007, FC-008, FC-020, FC-021, FC-022, FC-026, FC-027 — reached; traced and constructed (tests and the first probe), no defect.
- FC-006 — the fix moves text only; tokens unchanged and results compile in the probe.
- FC-009 — every offered fix changes the text.
- FC-010, FC-011, FC-012, FC-014, FC-028, FC-029, FC-030, FC-038 to FC-043 — no formatter phase, no formatter call, no declared shape in the diff.
- FC-013 — a comment behind code that the formatter keeps is reported as every `//` comment there is today; only the kinds of comments widen, which answer 3A decides.
- FC-015, FC-044 — see *Policy ownership*; the fix asks the compiler's lexer for the kind and checks the line's first token instead of modelling the documentation file.
- FC-016, FC-018, FC-019, FC-023, FC-024, FC-025, FC-036, FC-045 — no dispatch on node types, no joined token gap, no rename, no names, no types read.
- FC-031 — reached, finding 1; every other changed summary and inline comment describes the new code.
- FC-032 — the probes and tests ran on builds made after the last compiled change.
- FC-033, FC-034, FC-035 — the tests use the shapes of the spec examples, both line endings, and expected values from the spec; confirmed independently by the oracle.
- FC-037 — no text-only claim.
- FC-046 — one pass over the tokens instead of one search per comment; linear, pinned by the cost tests.

Check 10: every changed expected value is decided by answers 1A, 2A, 3A of batch 1, 1A, 2A of batch 2, or a requirement that follows them (RH5104-008 and -009, the change doc's `Decisions`). The top-level statement follows from the definition in SHARED-COMMENT-001 and is recorded as decision 6. The rule page is unchanged and holds.

Check 11: `WouldDocumentDeclaration` is a cheap check and is itself the refusal. Check 7: finding 1 only. Check 9: no edit outside the scope.

## Architecture findings

_None_ beyond decision 5 of `00-lead.md`.

## Hints

- In `None`, RH5104 now parses every document a second time, as RH8401 already does through `GetRootWithParsedDocumentation`; two rules pay it separately. No requirement or bound is broken.
- `squad/deferred/horizontal-whitespace-skip-copies.md` names two private helpers of the RH5104 fix, a file this run changes. The change does not touch those helpers, so an adjacent fix is the lead's choice.
- Decision 10 of `00-lead.md` (a sighting in the register) is not in the diff yet, nor are the two register entries of the follow-up candidates.

## Follow-up candidates

_None_ beyond the two that `00-lead.md` records.
