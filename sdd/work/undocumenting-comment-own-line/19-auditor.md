Role: auditor
Commit: f2c58f42f47f70e28d0d5bdcb870f1745d1d639d
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It points to the places where both sides of the merges meet, and `00-lead.md` to `IsDocumentingComment` in mode `None`; both were read as places to look at.

## Scope
Full audit, the first of the run. Head f2c58f42f47f70e28d0d5bdcb870f1745d1d639d, base `origin/main` 738d9ca30ce1f6895d64c9ce83a7cb6e6b42acad, which is the merge base, so it is merged. The diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`. `scripts/build.sh`: 0 warnings, 0 errors.

Read: the whole diff of `src/`, the changed text of every spec, the change doc, the rule page, and the changed expected values of the tests. The new class `DocumentationCommentThatDocumentsNothingOnItsOwnLineTests` was read in part, and the withheld-fix tests under RH51xx and RH71xx only through their helpers.

Executed outside the repository, because the change's claim ("such a comment is treated as its ordinary twin") is a universal property. A throwaway program put `///` and `/** */` comments, alone and in runs with blank lines, `//`, `/* */`, and `#pragma`, into random token gaps and compared each result with the same text holding ordinary comments:

| Check | Cases | Result |
|---|---|---|
| Whole-document formatting against the twin, and a second run | about 39,000, LF and CRLF, `src/` files included | 0 crashes, 0 unstable; differs only at an accessor's or accessor list's removable `}`, the exception FMT-DOC-014 states |
| Diagnostics of the rules against the twin | about 5,000 | differs in RH3201 (the program's twin of an empty comment has text), RH5204 (hint 1), and one RH8001 case in which the inserted comment documents the class |
| Diagnostics, mode `None` against `Diagnose` | about 5,300 | differs in RH0002 (by design), RH5204 (hint 1), RH5034 (hint 2) |
| Code fixes against the twin | about 5,600 documents, 122,000 applications | the withheld fixes of decisions 5 and 10 and of RH5104-008; otherwise RH3004, RH5403, RH5404, and RH5417 (hints 3 and 4). `main` differs in nine more rules, among them RH5002, RH5030, RH5203, RH5405, and RH3102; all agree now |
| RH3201 with runs of empty comments, twin made by blanking the third character | 2,756, and 5,530 for `None` against `Parse` | same diagnostics in every case; every fix sequence ends, keeps the tokens, every comment with text, and which comments document each declaration |

Rules without a parameterless constructor were not in the runs.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which trivia belong to the previous token's line: `CommentLineUtilities.CountLeadingTriviaOnPreviousLine` | The leading trivia up to the first line break, a directive, or the first documenting comment; in `None`, the later `///` lines up to a blank line or another comment | `KeptDocumentationComments`, which calls it; `TokenGapAnalysis.StartsLineAtLeadingTriviaIndex` (does this trivia start a line) | yes; a `/** */` that spans lines stays on the line it starts on, in both | holds |
| `GetPreviousLineEnd` | The last trivia of that part, or of the previous token's trailing trivia | The same count | yes; `null` when only a delimited comment holds the line break | holds |
| `HoldsDocumentationCommentOfPreviousLine` (RH3102, RH7004) | The same part, parsed comments only | The `///` twin in `None` (decision 13) | yes | holds |
| Text left as written: `DocumentationCommentUtilities.IsLeftAsWritten` | One comment, by its cause | The formatter phase and RH8301, RH8304, RH8305, RH8307 all call it | yes; RH8308 asks `IsDocumentationOfNothing` alone, as batch 2, answer 1 states | holds |
| Documents a declaration, behind code in `None`: `IsDocumentingNextDeclaration` | From the comment to the next token | `GetDocumentingCommentsStart` in the parsing modes | yes for RH5020, RH3201, and every rule on `IsOrdinaryComment`; RH5034 starts its search below it (hint 2) | holds |
| Blank line below: RH8302, `BlankLineTokenCleanupRewriter` | The comments from the first documenting one on | Each other | yes, no difference in any run | holds |
| `RH8303.IsFirstBehindOpeningBrace` | The token in front of the declaration | The brace rule of the blank-line phase | yes; lists other than braces hold no documenting comment | holds |
| RH5020's exemption for comments that follow a comment | The leading trivia below the previous line, documenting comments counted | RH8303 for documenting comments | yes, each comment is judged by exactly one of the two | holds |
| `RH5306.CanSafelyFormat` | In front of `[` below the previous line, the interior, and behind `]` on its line | RH5306-001 | yes | holds |
| `RH3201...DetachesDocumentationComment` | The leading trivia without empty ordinary comments, up to the start of the reported line | RH3201-009 | yes; the only difference against the ordinary twin was a withheld fix that RH3201-009 states | holds |
| `StatementBracesCodeFixProviderBase`, ends of the header's and the body's line | `GetPreviousLineEnd` on both sides | SHARED-BRACE-002, SHARED-BRACE-003 | yes, no difference in RH5405 to RH5407 | holds |
| `BlankLineCodeFixUtilities` and the statement blank-line fixes, insertion point | `CountLeadingTriviaOnPreviousLine`, or behind a directive | SHARED-STMT-004, SHARED-STMT-006, SHARED-AFTERBRACE-001 | yes | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which comment documents nothing | `DocumentingCommentUtilities` (`src/Reihitsu.Core`); every other use calls it | one owner |
| Which comment behind code belongs to that line | `CommentLineUtilities` (`src/Reihitsu.Core`), used by one formatter class, two analyzers, and six code-fix files | one owner |
| Which comment keeps its text | `DocumentationCommentUtilities.IsLeftAsWritten`; `IsKeptBehindSource` is gone | one owner |
| What an empty comment is, and its span | `CommentBlockLines.GetEmptyComments`, used by the RH3201 analyzer and fix | one owner |
| `TriviaListUtilities.IsOrdinaryComment` (formatter) and `DocumentingCommentUtilities.IsOrdinaryComment` | Two methods of one name, not in the diff. The first asks for the kind only and runs where `KeptDocumentationComments` has already replaced such comments | no divergence |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyCodeFixInEveryDocumentationMode` users (RH5002, RH5020, RH5030, RH5114, RH5203, RH5405 to RH5407, RH3201, RH3208) | Same diagnostics and same exact text in every mode, LF and CRLF, single fixes and one Fix All | Any other text, a missing diagnostic, a second Fix All | exact source and output | adequate |
| `VerifyNoCodeFixIsOffered...` users (RH3102, RH7004, RH5101 to RH5109, RH71xx) | The rule reports, no fix is offered | An offered action or a missing report | asserts the diagnostics first; decision 13's mode `None` has its own test | adequate |
| `RH3201DetachedDocumentationCommentTests` | No removal hands an older comment to the declaration | An action for the separator, or another order of applications | checks each Fix All application on its own | adequate |
| `DocumentationCommentOrdinaryTwinTests` | Same layout as the ordinary twin | A difference at any listed position | twin comparison, next to exact outputs in the class for comments on their own line | adequate |
| Tests with changed expected values (formatter, RH5205, RH5306, RH8303) | Batch 1, answers 1 to 4; batch 2, answers 2 to 4; decisions 14, 15, 18 | The old output | exact output, except `AttributeListStructuralFinalOutputTests` (order of parts, as before) and one RH5306 fix test (comment kept, as before) | adequate, each value decided |
| Removed `SyntaxNodeUtilitiesTests` case | Covered a helper the diff deletes | – | – | adequate |
| `RH5114...FixIsNotOfferedWhenDocumentationCommentLeadsTheMovedDirective` replaced | RH5114-003 | The missing fix | exact output | adequate, decision 1 |

The one changed rule page, `documentation/rules/RH5020.md`, states batch 1, answer 4.

## Failure classes dismissed
Traced or executed, holds: FC-001, FC-002, FC-003 (guard table), FC-004, FC-005, FC-019, FC-020, FC-021 (comments and `#pragma` in every gap; nothing lost), FC-007, FC-008, FC-009 (RH3201 sequences; Fix All tests), FC-010, FC-011, FC-012 (second runs), FC-013 (hint 1 is older than the change), FC-015, FC-016 (ownership table), FC-017, FC-031 (summaries of the changed methods read), FC-032 (the implementer ran all projects on the merged tree), FC-046 (up to 16,000 comments in one gap: RH5020 takes two to three times as long as on `main` and RH8303 half as long or less; both grew quadratically before; at most 1.3 s).
- FC-006, FC-030 — the changed fixes write whitespace or remove an empty comment; RH3201-006 and the token comparison cover joined tokens, and no fix formats a wider node than before.
- FC-014, FC-018, FC-023, FC-024, FC-025, FC-036, FC-045 — no new rule, no rename, no identifier, member-kind, or type decision.
- FC-022 — comments are read as trivia, never as text inside a literal.
- FC-026, FC-029, FC-039, FC-043 — no token looked up again after an edit, no key/value layout, no walk that stops at an outer match, no precheck call changed.
- FC-027, FC-028 — comments that span lines were in the runs; the node-level differences are hints 3 and 4.
- FC-033, FC-034, FC-035 — the tests use the shapes of `00-lead.md`'s intake check with outputs from the spec examples.
- FC-037 — the comment-only repair has a `TEXT-ONLY PROOF: PASS` in `18-implementer.md`.
- FC-038, FC-041, FC-042 — no unsupported shape or precheck is changed.
- FC-040 — retired; the formatter gets no tree in mode `None`.
- FC-044 — `IsDocumentingNextDeclaration` follows the compiler's rule through the same function as the parsing modes and models nothing of its own.

Check 9: no edit outside the run's scope. Check 11: no code found that only serves a rare class where a refusal would do; the rare classes are refused (decisions 5, 10, 16, 17).

## Architecture findings
_None._

## Hints
None of them is caused by the change. Hints 1, 3, and the ordinary form of 4 (with RH5404) were run on `main` with the same result; hint 2 lies in a file the change does not touch.

1. **RH5204, a run of `///` lines that documents nothing.** RH5204-006 calls every run one documentation comment with one diagnostic. In mode `None`, and for `//` lines, each line is reported. Two effects:
   - `a++; /// one` with `/// two` aligned below it, in front of `return a;`: the formatter keeps `/// two` there (SHARED-COMMENT-013, FMT-DOC-014), and in mode `None` RH5204 reports it. SHARED-COMMENT-013 covers only rules that name it, and RH5204 does not, so no requirement is broken, but the rule contradicts the formatter as RH5020 did before batch 2, answer 3.
   - `/// one` in the right column with `/// two` in a wrong one is not reported where documentation comments are parsed; the `//` twin is.
2. **RH5034 in mode `None`.** `int _a; /// b`, `/* n */`, `int M()` on three lines: `/* n */` is reported in the parsing modes and not in `None`, against SHARED-COMMENT-001. The analyzer looks for the documentation only in the declaration's leading trivia.
3. **RH5403.** In `a++; /** x */ if (_x > 0) { return; }` the fix puts the braces under `/** x */`; for `/* x */` it puts them under `if`. The node-level entry point measures the target from the trivia that holds the parsed comment.
4. **RH3004, RH5403, RH5404, RH5417 on code that starts in column 1 below its comments.** `class Z { // b`, `    // n`, `int _a; }` on three lines: the RH5404 fix puts `// n` in column 9 instead of 5. The comment lines behind `{ // b` or `} // b` get the token's shift on top of their own column when the comment in front is ordinary; with a `///` or `/** */` they are placed right, except by RH3004, whose misplaced comment is the register entry `rh3004-doc-comment-behind-opening-brace.md`. Only whitespace is affected.

## Follow-up candidates
1. RH5204 and later `///` lines, hint 1. Structural cause: one decision, how a `///` run is counted, stated apart in RH5204-006 and in SHARED-COMMENT-003 and SHARED-COMMENT-013. Damages no user code; no corpus hit in `src/`, `thoenissen/Scruffy` not searched. What RH5204 reports is an output question.
2. RH5034 in mode `None`, hint 2. Damages no user code; no corpus hit in `src/`, Scruffy not searched.
3. RH5403 with a `/** */` in front of the statement on its line, hint 3. Damages no user code; no corpus hit in `src/`, Scruffy not searched.
