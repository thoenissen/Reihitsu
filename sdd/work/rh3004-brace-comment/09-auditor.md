Role: auditor
Commit: e6af4d4
Verdict: findings

My prompt named the run, the head, the base, and the handovers. It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head `e6af4d4d0c6a14c14cf2a0c11738fcb62b544801` on `claude/wizardly-davinci-e9rlmd`, checked out, working tree clean.
- Base `origin/main` = `dc12bb47fd8f7da771dcc70b43f6e20be6e02db9`: fetched, it matches the prompt and is an ancestor of the head.
- This is a full audit of the head.
- The diff is what the handovers describe:
  - production: one method (`GetExpressionBody`) in `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs`, with 5 insertions and 8 deletions;
  - one new test class, `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxBraceCommentTests.cs`;
  - the spec `sdd/specs/analyzer/RH3004.md` (RH3004-003 changed, RH3004-012 clarified, one non-goal);
  - the change doc `sdd/changes/2026-12/rh3004-brace-comment-behind-lambda.md`;
  - `sdd/work/`.
- `scripts/lane-check.sh behavior-change`: confirmed.
- Issue thoenissen/Reihitsu#2208 (`agent-filed`) has three "Done when" items, and all are met:
  - answer A was chosen (`00-lead.md`);
  - RH3004-003 states the choice by token ownership, so it covers every position;
  - each position has a test.
- Probes ran in a temporary detached worktree at the head under `/tmp`, which has since been removed. The probe was a throwaway test class, run with `scripts/test.sh --project analyzer --filter "FullyQualifiedName~AuditProbeRH3004Tests"`. It held three probes, and the results are cited below.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxBraceCommentTests.cs`, `DocumentationStyleCommentBehindTheClosingBraceStandsBehindTheExpressionBody`; no `///` cell | FC-033, FC-017, FC-040; matrix *Trivia in a gap*, `/** */` member | – | same requirement | **Cause.** The code-fix harness parses in `DocumentationMode.Parse`. In that mode, Roslyn's lexer never puts a documentation comment in trailing trivia. In `p = delegate () { return 1; } /** c */;`, the `/** c */` is the leading trivia of the `;`, not the `}`'s trailing trivia. **Effect on the test.** The test never reaches the decision this run changed, and it was already green on `main` (`05-test-implementer.md`, note on the `/** */` row). Its premise in `05-test-implementer.md` is wrong: "`/** */` behind `}` is trailing trivia … so the mode has no reader here". **Where the change does act.** The comment is the brace's trailing trivia only in `DocumentationMode.None`, which callers reach: RH3004 registers without a documentation-mode check, and RH0002 exists because projects run in mode None. In that mode, `main` kept a block body and the head writes `p = () => 1 /** c */;`. **Which cells hold.** My probe on the head ran `Verify` with `ApplyDocumentationModeNoneToTestProject`. These two cells hold: `p = delegate () { return 1; } /** c */;` gives `p = () => 1 /** c */;`, and `N(delegate () { return 1; } /// c` with `);` on the next line gives `N(() => 1 /// c` with `);` unchanged. No test pins either cell, so a regression in the only mode where the change applies to a documentation-style comment would stay green. | Add mode-None rows: `/** c */` and `/// c` behind `}`, each with the expected value above, through the existing `Verify(source, fixedSource, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject))`. Keep the existing Parse-mode test as the boundary where the comment belongs to the next token, and correct its summary to say that. |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The block becomes an expression body (`GetExpressionBody`) | `block.WithoutTrailingTrivia()` with its full trivia: the opening brace's leading trivia, the interior, and the closing brace's leading trivia, in every position | `ContainsDiscardedTrivia` refuses any comment or directive in `[parameterList.Span.End, block.Span.Start)`, which includes the opening brace's leading trivia. So the extra leading trivia the guard inspects never decides a fix that is offered | The effective span matches RH3004-003 ("from the trailing trivia of the opening brace through the leading trivia of the closing brace") | holds |
| Where the `}`'s trailing trivia is written | `CreateLambdaExpression` uses `WithTriviaFrom(anonymousMethodExpression)` off the parenthesized path. On that path, `CreateReplacementExpression` puts the trivia outside the pair | The same boundary as the decision above: leading trivia of `}` is inside, trailing trivia is behind | Agree. Probe: multi-line bodies (`a` / `+ b`, a collection initializer, `async … await t`) with `/* c */` or `// c` behind `}` give exactly the no-comment sibling's output plus the comment | holds |
| RH3004-008 `#`-line carriers, and directives (`WithholdsFixForLines`, `ContainsDirectiveOrDisabledText`) | `anonymousMethodExpression.Span`, which ends at `}` and excludes the `}`'s trailing trivia | Unchanged. The `}`'s trailing trivia can hold no directive, because it ends at the first line break | Consistent with the decision: the fix edits nothing behind the comment. `DelimitedCommentWithAHashLineBehindTheClosingBraceDoesNotWithholdTheFix` pins it | holds |
| Block-body-path gates (RH3004-006 tab, RH3004-008 second and third conditions) | Reached only when `GetExpressionBody` returns null | `GetExpressionBody` | The three inputs that become fixable are pinned by tests and listed in the change doc (decision 1) | holds |
| Boundary on both sides (FC-003) | — | — | Tested: a comment in front of `}` (negative spec example), behind `}` (positive), and on the next line, where it is the next token's leading trivia (`CommentOnTheLineAfterTheClosingBraceStaysWhereItStood`) | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A single-`return` block with no comment between its braces becomes an expression body, and the `}`'s trailing trivia is outside the block | `rg -n "ContainsCommentOrDirective\(" src`: in RH3004, only `GetExpressionBody` (`RH3004UseLambdaSyntaxCodeFixProvider.cs:80`) owns it. `rg -l "ReturnStatementSyntax \{ Expression: not null \}\|Statements.Count: 1" src` also finds `GetOnlyMemberExpressionBodyRewriteUtilities`, `JoinedGapUtilities`, and `SwitchCaseBraceRewriter`. Those decide accessor and switch-section constructs, not this one | one owner |
| Whether the lambda is parenthesized (`IsWrittenInParentheses`) | Declared at `:639`. Readers: `CreateLambdaExpression` and `CreateReplacementExpression`, both for trivia placement and parentheses only. `GetExpressionBody` no longer reads it | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Position tests: the spec example, arrow clause, field and property initializers, `+=` and `??=`, `yield return`, false branch, array and collection initializers, tuple, lambda body, switch arm, parenthesized binary operand, lambda-block return | The comment behind `}` stands behind the expression body, as written | A block body, or a moved or dropped comment | `VerifyCodeFixWithEndOfLine` / `VerifyEachCodeFixWithEndOfLine`: exact text, LF and CRLF, re-analysis, and the line ending of the raw result | adequate. They failed on unchanged code for the right cause (`05-test-implementer.md`) |
| `EndOfLineComment…ConditionalBranchKeepsTheNextLineWhereItStood`, and the `// g` part of the spec example | The `//` comment keeps its line break; the next line is unchanged | `: null;` or `);` moved or joined | same | adequate |
| `WhitespaceInFrontOfACommentBehindTheClosingBraceIsWrittenAsWritten` | The gap is kept byte-exact: four spaces, a tab, none | A normalized gap | `VerifyEachCodeFixWithEndOfLine` with whitespace markers | adequate |
| `TwoComments…`, `DelimitedCommentOverTwoLines…`, `DelimitedCommentWithAHashLine…` | Both comments kept in order; the later line keeps its column; no withholding | A dropped comment, a moved continuation line, `no-fix-offered` | `VerifyCodeFixWithEndOfLine` | adequate |
| `DocumentationStyleCommentBehindTheClosingBraceStandsBehindTheExpressionBody` | Claims: a `/** */` comment behind `}` stands behind the expression body | Green on `main` and on the head alike. In Parse mode, the comment is the `;`'s leading trivia | `VerifyCodeFixWithEndOfLine` (Parse mode) | **weak: finding #1** |
| `CommentOnTheLineAfterTheClosingBraceStaysWhereItStood`, and the negative spec example | The boundary on the other side stays as it is | A comment moved, or the block body lost | same | adequate |
| Three flip cells: tab, parameter-list carrier, interpolation hole | The fix is now offered, with the sibling's expression body plus the comment | `no-fix-offered`, or a different body | `VerifyCodeFixWithEndOfLine` | adequate |
| `FixWithheldWhereTheExpressionBodyBindsToAnExpressionTreeOverload…` | RH3004-013 still withholds the fix after the body flip | The fix is offered | `VerifyNoCodeFixIsOffered` (LF only; withholding does not read line endings) | adequate |
| `NestedAnonymousMethod…OuterFixStaysWithheld` | The inner method is fixed; the outer stays reported and unfixed | The outer is fixed, or the inner keeps a block body | `Verify` with `MarkupMode.Allow` (LF only) | adequate; see hints on CRLF |
| `FixAllWritesEveryComment…InOneIteration`, and the inherited `FixAllCorrectsEveryDiagnostic` | Two methods on one line are both fixed in one iteration, equal to the sequential result | A stale position, or a second iteration | `VerifyFixAllInOneIterationWithEndOfLine` | adequate (FC-008, FC-026) |

## Failure classes dismissed

- FC-001, FC-002, FC-003: checked under *Guard scope*. The qualifier "between its braces" is an explicit span, and both sides of the boundary are tested.
- FC-004, FC-019, FC-021: checked. No trivia is dropped or relocated in any cell, including `//` with the next line, a comment over several lines, and two comments.
- FC-005, FC-020: the `}`'s trailing trivia ends at the first line break, so it cannot hold a directive. Directives inside the method are unchanged, under RH3004-009 and the existing tests.
- FC-006: the expression text is the original return expression, and the result compiles in every test.
- FC-007: one-pass convergence is asserted by the verifier in every row.
- FC-009: no new registration path. Offered inputs are now fixed to the expression body.
- FC-010 to FC-014: no formatter code changed. The fix still formats only the lambda through `FormatNodeInDocumentAsync`.
- FC-015, FC-016: one owner (*Policy ownership*). The *Parents of the handled node* cells are covered by the position tests, and the operand parents stay pinned by `RH3004UseLambdaSyntaxOperandTests`.
- FC-018, FC-036: no rename.
- FC-022, FC-023: literals and identifiers are untouched, and the interpolation-hole cell is covered.
- FC-024, FC-025, FC-029: no member rewrite and no paired layout.
- FC-027: one-line and multi-line blocks, nesting, and the lambda-block parent are covered. My probe added multi-line return expressions, which hold.
- FC-028, FC-041, FC-043: `FindUnsupportedSyntax` runs on the same lambda, with the same trivia, that the formatter receives in the document. The trailing comment is inside that lambda on both sides, and no declared shape is a comment behind a lambda's last token.
- FC-030: the formatted node is the lambda, and the comment sits inside its trailing trivia. Probes and tests show the gap and the continuation lines kept.
- FC-031: the summary of `GetExpressionBody` describes the new span. The summaries of `CreateLambdaExpression`, `CreateReplacementExpression`, and `WithholdsFixForLines` remain accurate.
- FC-032: there is no project result older than the compiled change. The implementer ran the analyzer suite on `9363a88`, and the cleaner rebuilt.
- FC-034: the tests use the issue's own shapes.
- FC-035: the expected values come from the spec, the change doc, and answer A.
- FC-037: not a comment-only change.
- FC-038, FC-039, FC-042: no shape declared, and no formatter phase changed.
- FC-040: the outcome is now the same in both modes. In mode Parse, a documentation-style comment is the next token's trivia, and in mode None it is the `}`'s trailing trivia. Both give `() => 1 /** c */` (probe). The missing test for that is finding #1.
- FC-044, FC-045: the binding check reads the binder on the replacement it writes. No type reading changed.
- FC-046: a condition was removed, and no walk was added.

## Architecture findings

_None._

## Hints

- `NestedAnonymousMethod…OuterFixStaysWithheld` runs under LF only. Its inner fix takes the same path as `AnonymousMethodReturnedFromALambdaBlock…`, which runs under LF and CRLF, so I see no CRLF risk. It is noted against the matrix rule "under LF and under CRLF alike".
- Visible outputs (check 10): every expected value the new tests add is decided.
  - Answer A (`00-lead.md`, *Maintainer answers*) decides the positions, `//` with the next line unchanged, the comment in front of `}`, and the operand positions.
  - Decision 1 decides the three inputs that become fixable.
  - Decision 2 ("as written") decides the gap cells.
  - The cells with two comments, a comment over several lines, a hash line, a nested method, Fix All, and binding follow answer A's reason, the comment behind `}` stands behind the anonymous method, with exactly one output each.
  - The rule page is unchanged.
  - The mode-None values in finding #1 follow the same reason.

## Follow-up candidates

_None._
