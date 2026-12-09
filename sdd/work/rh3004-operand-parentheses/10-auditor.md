Role: auditor
Commit: 3d294b593b001863168044f49a26b7e8dff4b1ba
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This is a full audit of head 3d294b5 against base `origin/main` 2e9d7afdbb64ab0aeb10f1073c9c1ab786c5ce45.

State checks:

- The checkout is 3d294b5 and the tree is clean.
- `git fetch origin main` gives 2e9d7af, and that commit is an ancestor of HEAD.
- `scripts/lane-check.sh behavior-change` confirms the claimed lane.
- The diff matches the handovers 01 to 09:
  - one production file, `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs`;
  - two test files;
  - `sdd/specs/analyzer/RH3004.md`, `sdd/specs/requirement-ids.txt`, and the change doc `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`;
  - the run's `sdd/work/`.

Evidence was run in `/tmp/aud` (`scripts/compile-fixture.sh`, `scripts/apply-fix.sh RH3004`, LF and CRLF) and in `/tmp/audrun` (a `dotnet run` console project, `<Nullable>enable</Nullable>`). I trust the cleaner's Release build and the roles' focused test runs, and I re-ran no test.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH3004UseLambdaSyntaxCodeFixProvider.IsOperandOfUserDefinedOperatorAsync` (provider line 572: `anonymousMethodExpression.Parent is not BinaryExpressionSyntax`); RH3004-012, second and third paragraphs | FC-001, FC-002, FC-016, FC-006 | – | same requirement (the `!` members are PR-introduced) | See *Finding 1 in detail* below the table: the guard checks only the direct parent, so an operand behind `!` or inside parentheses changes which user-defined operator binds | Refuse the class by its cause. Before the guard reads the bound operator, it steps up from the anonymous method through every `ParenthesizedExpressionSyntax` and null-forgiving parent. It withholds the fix where the node it reaches is an operand of a binary expression whose bound operator, or candidate, is user-defined. RH3004-012's clause is widened to say so. Add tests for the `!` member (left and right) and for the parenthesized member. The parenthesized member gets no fix after that change, although `main` offers one there. This withholds a fix for a rare class, so no visible output is in question (`maintainer.md`). |
| 2 | low | `IsOperandOfUserDefinedOperatorAsync` XML summary (provider lines 560–569) | FC-031 | – | PR-introduced | The summary says the method checks the operator "the compiler bound". The code also withholds in two other cases: when a user-defined operator is only among `CandidateSymbols` (the binary expression did not bind, `00-lead.md` decision 8), and when the semantic model is `null`. No test pins the candidate branch, so deleting it would go unnoticed. | Name both cases in the summary. Optionally, pin the candidate branch with a test on an ambiguous user-defined operator. |
| 3 | medium | Registration, provider line 631: `ReihitsuFormatter.FindUnsupportedSyntax(CreateReplacementExpression(anonymousMethodExpression, null))` | FC-043 | – | PR-introduced | See *Finding 3 in detail* below the table: in a pair position, the node the fix asks about is wider than the node the formatter receives | Ask `FindUnsupportedSyntax` about the node the formatter receives. In a pair position that is the lambda without trivia; elsewhere it is the lambda with the anonymous method's trivia. One way is to split the wrap out of `CreateReplacementExpression` and ask about the inner lambda. |

### Finding 1 in detail

The user-defined-operator guard reads the bound operator only when the anonymous method's direct parent is a binary expression. Two other parents also pass the operand through to the operator:

- the null-forgiving `!`, which is a pair position this run adds;
- parentheses, which RH3004-012 now explicitly rewrites without a pair.

Behind either one, the lambda converts to an expression tree and binds another user-defined operator. The program changes at run time without any diagnostic, which violates SHARED-FIX-003.

The fixture has `operator +(D, Delegate)` and `operator +(D, Expression<Func<int>>)`. `apply-fix.sh` reports `fixed` under LF and CRLF:

- `d + delegate () { return 1; }!` becomes `d + (() => 1)!`.
- `d + (delegate () { return 1; })` becomes `d + (() => 1)`.
- `d + (delegate () { return 1; }!)` becomes `d + ((() => 1)!)`.

A second fixture has `operator +(Delegate, D)` and `operator +(Expression<Func<int>>, D)`:

- `delegate () { return 1; }! + d` becomes `(() => 1)! + d`.

I ran each before/after pair with `dotnet run`. The bound operator changes from `Delegate` to `Expression` for all five members: `!` right, `!` left, `( )`, `( )!`, and `( ! )`.

On `main`, the two `!` members gave code that did not compile:

- `d + () => 1!` does not parse.
- `() => 1! + d` has no operator `int + D`.

So the silent rebinding is new in this PR. The parenthesized members rebind on `main` too, and RH3004-012 now states that output.

With the candidates `(D, Func<int>)` and `(D, Expression<Func<int>>)`, the result is CS9342 instead, by the same mechanism (traced, as in `02-skeptic.md`).

Members that hold:

- a direct binary parent, left or right — withheld;
- an operand behind a cast inside a user-defined operand, `d + (Func<int>)delegate …` — the cast fixes the type;
- the built-in delegate `+` and `-`, and `??`;
- a cast with a user-defined conversion — `(W)delegate () { return 1; }` does not compile (CS1660), so no caller reaches it.

Members outside the run, same cause, already a follow-up candidate: an argument, a compound assignment, and a conditional branch inside an operand (see *Follow-up candidates*).

### Finding 3 in detail

In a pair position, the registration asks about the pair of parentheses with the anonymous method's leading and trailing trivia on it. `ApplyCodeFixAsync` hands `FormatNodeInDocumentAsync` only the annotated lambda inside the pair, which has no trivia.

SHARED-FIX-010 requires the question to be about exactly the node the formatter receives. Its own *Why* says that a wider node withholds fixes the formatter would carry out.

Today both answers agree on every input. No FMT-UNSUP shape reads a parenthesized expression's tokens, or the trivia in front of the input's first token or behind its last token:

- `JoinedGapUtilities` names only a cast's `)` among parentheses;
- FMT-UNSUP-023 exempts the trivia in front of the input's first token.

So no counterexample exists today. The question and the formatted node still differ, and the class FC-043 names is the drift that follows such a difference.

Before this change, the asked node and the formatted node were the same: the lambda carrying the anonymous method's trivia.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The lambda gets a pair (`IsWrittenInParentheses`) | The direct parent's kind: cast, binary, or `SuppressNullableWarningExpression` | RH3004-012's parent set, and the skeptic's table of every compiling parent (`02-skeptic.md`) | Agree. The `as`/`is` operands and other non-compiling parents are not reached. A cast with a user-defined conversion does not compile (CS1660, `/tmp/aud/cast`). | holds |
| Expression body in a pair position (`GetExpressionBody`) | The block without the trailing trivia of its closing brace | `CreateReplacementExpression` puts the anonymous method's trailing trivia, which is the closing brace's trailing trivia, behind `)` through `WithTriviaFrom` | Agree on the same token boundary. A comment in the leading trivia of `}`, or behind the `;` of `return`, is still inside the checked span. | holds |
| Block body withholds the moved-lines cases (`WithholdsFixForLines`, `keepsBlockBody`) | `GetExpressionBody(...) == null` | `ApplyCodeFixAsync` chooses `MoveStatementsAsync` by the same `GetExpressionBody` | Agree: one owner, called on the same node | holds |
| A user-defined operator withholds the fix (`IsOperandOfUserDefinedOperatorAsync`) | The direct parent only, when it is a `BinaryExpressionSyntax` | The operator resolution the anonymous method's conversion takes part in, which reaches through `( )` and `!` | Disagree: the guard's span is narrower than the decision | finding #1 |
| The formatter refuses (`FindUnsupportedSyntax` at registration) | The pair, with the anonymous method's outer trivia | `FormatNodeInDocumentAsync` target: the bare annotated lambda in a pair position | The question is wider than the target. Every current shape gives the same answer. | finding #3 |
| Discarded trivia and directives (`ContainsDiscardedTrivia`, `ContainsDirectiveOrDisabledText`) | Unchanged: inside `anonymousMethodExpression.Span` | Trivia outside the span moves onto the pair verbatim through `WithTriviaFrom` | Agree. The directive tests in front of and behind the operand pass. | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which parent makes a lambda need parentheses | `rg -n "Parent is CastExpressionSyntax or BinaryExpressionSyntax\|SuppressNullableWarningExpression" src/Reihitsu.Analyzer.CodeFixes` finds only `RH3004UseLambdaSyntaxCodeFixProvider.IsWrittenInParentheses`. RH3002's `ParsesAsWrittenWithoutParentheses` decides the reverse question, removal, and its lambda handling (lines 615 and 687) follows RH3002-003. | one owner |
| A user-defined operator withholds a fix | `rg -n "UserDefinedOperator" src` finds only `IsOperandOfUserDefinedOperatorAsync` | one owner |
| Expression body or block body | `GetExpressionBody`, which registration, `WithholdsFixForLines`, `CreateReplacementExpression`, and `ApplyCodeFixAsync` all call | one owner |
| Parenthesizing in other fixes | `rg -n "ParenthesizedExpression\(" src/Reihitsu.Analyzer.CodeFixes` finds RH3001, RH3006, and RH3004. They are different decisions: precedence and negation. | no shared policy |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExample*` (cast, binary, `??`, block behind a cast, comment behind the operand, `!`, comment behind `}`) | The exact fixed text, convergence, and Fix All. Whole-document formatting is stable on the result. | Any other text, an extra iteration, or a formatter change | `Verify` (iterative and batch), plus `AssertFormattingChangesNothing` in four tests | adequate |
| `*WithCarriageReturnLineFeed` (five tests) | CRLF is kept, and so is the exact text | An LF, or other text | `VerifyCodeFixWithEndOfLine` / `VerifyEachCodeFixWithEndOfLine` | adequate (FC-017) |
| `SpecExampleNullForgivingOperandKeepsTheBangOnTheLambda`, `ParenthesizedBinaryAndNullForgivingOperandsGetNoAddedPair`, `CommentBehindTheClosingBraceOfARightOperandAndANullForgivingOperandThatOnlyReturnAValue` | The `!` stays on the function, and the CS8603 warning stays | `() => s!`, or the warning disappears | `Verify`, with CS8603 marked under `MarkupMode.Allow` | adequate |
| `*UserDefinedOperator*IsReportedWithoutACodeFix` (three tests) | The diagnostic is reported and no action is offered | An action is offered | `VerifyNoCodeFixIsOffered` | adequate for a direct parent; the `!` and parenthesized members are untested (finding #1) |
| `UserDefinedOperatorOfAnOuterBinaryExpressionKeepsTheFix` | Only the parent's operator decides | No fix for `p + delegate … + d` | `Verify` | adequate (FC-002 boundary) |
| Trivia tests (`EndOfLineComment*`, `TriviaBehind*`, `DelimitedComment*`, `CommentsOnALineOfTheirOwn*`, `Directives*`, `CommentInFrontOfTheNullForgivingOperator*`) | Each comment or directive keeps its place in front of `(` or behind `)` | Trivia is moved inside the pair or dropped | `Verify` | adequate. The matrix cells for a `/** */` on the same line in front and a `/* */` on its own line behind are omitted as the same gap (`04-test-implementer.md`). |
| `OperandWithoutSpacesKeepsTheOperatorAndCastSpacingAsWritten` | No space is added at `h+(` or removed at `(Func<int>) (` | Any spacing change | `Verify` | adequate (FC-030) |
| Nesting and Fix All tests (`OperandInside*`, `FixAllWrites*`, `FixAllCorrectsEveryDiagnostic`) | Every level gets its own pair; results are in document order | A missing pair, or a stale position | `Verify`, plus the batch base | adequate (FC-008) |
| `OperandWhoseLambdaTheFormatterRefusesIsReportedWithoutACodeFix` | SHARED-FIX-010 for a body the formatter refuses | An action is offered | `VerifyNoCodeFixIsOffered` | adequate. It cannot see finding #3, because the two answers agree today. |
| The 8 rewritten tests and 2 retagged tests in `RH3004UseLambdaSyntaxAnalyzerTests` | The exact fixed text under RH3004-012 | The old withholding, or other text | `Verify` | adequate |
| The `CandidateSymbols` branch of `IsOperandOfUserDefinedOperatorAsync` | — | — | none | untested (finding #2) |

Check 10: every added or changed expected value is decided.

- RH3004-012 examples: maintainer answers 1A, 2A, 3A, recorded in the change doc's *Decisions* and in `00-lead.md`.
- Comment behind `}`: the answered pattern, Decision 7, recorded in the change doc.
- Operator and cast spacing, the operator's line, and directives outside the operand: RH3004-012's trivia sentence, and its non-goal that the cast and the operator stay as written.
- Withheld cases: rare-class withholding that keeps `main`'s output.

`documentation/rules/RH3004.md` is unchanged.

## Failure classes dismissed

- **FC-003:** checked in place. The boundaries are pinned: parenthesized versus unparenthesized, a comment in front of `}` versus behind it, and an outer versus a direct user-defined operator.
- **FC-004, FC-005, FC-019, FC-020, FC-021:** checked. Outer trivia moves verbatim onto `(` and `)`. Inner trivia keeps the old guards. The tests cover `/* */`, `/** */`, `//`, `#if` with disabled text, and `#pragma`, on both sides and on both kinds of line.
- **FC-007:** RH3002-003 never reports parentheses around a lambda. The skeptic's `--diagnostics-only` sweep over 17 rules found nothing.
- **FC-008:** Fix All goes through `RegisterCodeFixesAsync` (`DocumentOrderFixAllProvider` line 191), so every guard runs again.
- **FC-009:** no action can be a no-op. The pair always changes the text.
- **FC-010, FC-011, FC-012, FC-013, FC-014:** the formatter is unchanged and the analyzer is unchanged.
- **FC-015:** see *Policy ownership*.
- **FC-017:** CRLF variants exist, and `Verify` checks convergence.
- **FC-018, FC-023, FC-036:** no rename.
- **FC-022:** the expression body is reused through `ToString()`, unchanged from `main`.
- **FC-024, FC-025:** `async` and `static async` inside the pair are tested. Other member kinds are not involved.
- **FC-026:** `ReplaceNode` works on nodes, so no token is re-resolved.
- **FC-027:** parents follow the skeptic's full table. Nesting in an expression body and in a block is tested. The multi-line form is tested.
- **FC-028:** only `FormatNodeInDocumentAsync` is used, as before.
- **FC-029:** no paired key/value layout.
- **FC-030:** the formatting annotation is on the inner lambda only, and the spacing test pins it.
- **FC-031:** finding #2. Every other changed summary matches its code.
- **FC-032:** no project result was reused across the compiled change.
- **FC-033, FC-034:** the operand shapes are the issue's own.
- **FC-035:** expected values come from the spec, `04-test-implementer.md`.
- **FC-037:** not a text-only change.
- **FC-038 to FC-042:** no shape is declared, and the precheck is unchanged.
- **FC-044:** the user-defined clause reads the bound symbol and does not model it. Its gap is span, not modelling (finding #1).
- **FC-045:** no converted-type read.
- **FC-046:** each binary-parent diagnostic makes one `GetSymbolInfo` call on a cached semantic model, with no walk or recursion.
- **Matrices:**
  - *Picking the last element*, *Converted type*, *Documentation-comment ownership*, *Cost*, *Anchor token*, *Directive in an ordering span*, and *Tab width*: not applicable.
  - *Tokens that touch*: the pair is punctuation (`h+(`, `)!`), and `(T)(` is still parsed as a cast.

## Architecture findings

_None._ Finding #1 is a guard whose span is narrower than its decision, inside one component. No second owner, no prediction, and no rule stated twice.

## Hints

- The spec checker's finding 1 is still open: `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`, section *Unchanged*, has three consecutive blank lines. It is text only, and the lead routes it with any spec-author repair.
- The answered-pattern output for a comment behind `}` now depends on the position. An operand position gets an expression body; an argument or assignment keeps a block. This is the follow-up candidate already in `00-lead.md` (from `05-spec-author.md`). It is not a defect of this run.

## Follow-up candidates

- One more member for the existing candidate "RH3004's fix changes overload resolution where a lambda's conversion to an expression tree changes the bound candidate" (argument and compound assignment, in `00-lead.md`): a conditional branch inside a user-defined operand.
  - Input: `d + (b ? delegate () { return 1; } : null)` with `operator +(D, Delegate)` and `operator +(D, Expression<Func<int>>)`.
  - The original compiles. The fix writes `d + (b ? () => 1 : null)`, which reports CS9342 and CS0173 (`dotnet build`, `/tmp/audrun`).
  - This is pre-existing on `main`: the parent is a conditional expression. Structural cause: the fix refuses by the syntactic parent instead of by the conversion the operand takes part in.
