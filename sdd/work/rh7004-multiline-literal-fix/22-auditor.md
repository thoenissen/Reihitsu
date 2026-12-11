Role: auditor
Commit: 2bea75ba5a39d9610809de8cebabc3bade0f8d67
Verdict: findings

## Scope

This audits the repair delta of round 2: head `2bea75b` against `03a9918`, the commit `16-auditor.md` audited. The base is `origin/main` `962b685`. It matches `git fetch` and the prompt, and it is an ancestor of the head, so it is merged. The checkout is the head, and the working tree is clean.

The delta is what handovers 17–21 describe:
- `StringInterpolationUtilities.IsInsideInterpolation` is new.
- The RH7004 refusal is in `TryCreateChanges`.
- The RH3004 refusal is condition 3 in `WithholdsFixForLines`.
- The blank-line predicate in `SyntaxIndentationUtilities.TryAppendShiftedLine` changed.
- Summaries were updated, including the RH7004 re-wrap.
- 17 test methods were added in the two `MovedStringsAndComments` classes.
- RH3004, RH7004, SHARED-FIX-007, and the change doc were amended.

The repair did not grow into an unrelated surface, so this is a delta audit. `scripts/lane-check.sh behavior-change` reports `confirmed`.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Fixtures are under `/tmp/aud22/`. I ran them with `scripts/apply-fix.sh` on the head and on a temporary worktree of `962b685`, which I have since removed. Every run covered LF and CRLF and gave the same result under both.

### Previous findings

- **#1 — closed.** Every member it listed as failing is now withheld by the cause and pinned by a test:
  - RH7004 in a `$"` hole: `SpecExampleUsingDeclarationInAnInterpolationWithStatementsBehindItOffersNoFix`.
  - RH7004 in a `$@"` hole, plus `@$"`.
  - RH7004 in a `$"""` hole opened on a kept line.
  - RH3004 in a `$@"` hole with the first statement on the brace line.

  The listed holding members (the one-line block, the expression-body path, and a declaration that is the last statement) keep the fix and are pinned. The walk bound stays in the decision-14 follow-up.
- **#2 — closed.** Both listed members, whitespace above and below the closing quotes' prefix, now move with the literal, for RH7004 and RH3004. Fixtures on the head add three more members that hold:
  - `$$"""` (the test markup cannot express it; 22 spaces become 26, 20 become 24).
  - A whitespace-only first content line of a `$"""` nested in a hole of a moving `$"""` (20 spaces become 24).
  - The RH3004 left shift: 64 spaces become 44, keeping 6 spaces of content; and 5 spaces, fewer than the shift, become empty with the value unchanged.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | medium | `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs`, `WithholdsFixForLines` (condition 3, `IsInsideInterpolation(...) && open/close brace on different lines`, plus the round-1 first-statement guard below it). Also `sdd/changes/2026-12/moved-strings-and-comments.md` line 315 and the RH3004-008 `Why:` | FC-002 (the guard's scope is not its cause), FC-009 inverted: a working fix is withdrawn | – (see note) | PR-introduced | **Counterexample.** `main` fixes this correctly, and the head withholds it. The input is an anonymous method in a hole whose block spans lines, with its braces already in the column where the lambda starts, which is the column the RH3004 block-body fix itself writes. So the shift is 0 and no line moves. Input (C# 11+): `return $"x{Run(delegate ()` / `{` / `var t = "y";` / `return t;` / `})}z";`, with the braces and statements aligned under `delegate` (column 23 and +4). On `main` the result is `fixed`, LF and CRLF: only `delegate ()` becomes `() =>`, and every other line is untouched. On the head it is `no-fix-offered`.<br><br>**Members** (enclosing string × shift):<br>- `$"` hole, shift 0: main `fixed`, head withheld. **Fails.** Already withheld at `03a9918` by the round-1 first-statement guard, because a statement line in a non-raw hole "keeps its column".<br>- `$@"` hole, shift 0: same. **Fails.**<br>- `$"""` hole, shift 0 (`x{Run(delegate ()` with the braces under `delegate`): main `fixed`, head withheld. **Fails.** Introduced by condition 3 this round. By trace, `03a9918` let it through, because a line in a raw hole follows the raw literal's opening line, which moves.<br>- Every shape with a nonzero shift: main `no-progress`, head withheld. Holds, and these are the cases the new tests pin.<br>- RH7004: always shifts +4. Holds.<br><br>**What is wrong.** The change doc says main "was offered a fix that changed nothing" for "an anonymous method whose block spans lines in such a hole". The RH3004-008 `Why:` says those lines "would not follow the braces". Lead decisions 17 and 21 rest on the same premise ("on main the fix was not offered or made no progress"; "keeping main's working fixes (nothing moves …)"). For shift 0 these statements are false: nothing moves, and main's output is correct. No test pins the shift-0 cell, so its new output is listed nowhere. | The lead decides between two options:<br><br>(a) Keep the refusal, since the class is rare. Correct the change doc's *Visible output changes* entry and the RH3004-008 `Why:` to say that main's correct fix is withdrawn when the braces already stand in the lambda's column, in every `$` form. Add a `VerifyNoCodeFixIsOffered` test for that cell.<br><br>(b) Narrow both guards, condition 3 and the first-statement guard, to a nonzero shift of the block's lines. This is a cheap check, because the provider already computes the column delta. It keeps main's output, with a `VerifyCodeFixWithEndOfLine` test.<br><br>`sdd/policy.md`, *Code-fix coverage*: an imprecise guard is worth narrowing while the narrowing stays cheap. |
| 4 | low | `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs`, summary of `WithholdsFixForLines`, line 437 (154 columns; its neighbours run 117–126) | FC-031 (form only) | – | PR-introduced | The round-2 insertion left a ragged wrap of the kind decision 20 had the cleaner fix in the RH7004 summary. It is confined to an XML doc comment and cannot reach compiled behavior, diagnostics, or rule metadata. | The cleaner re-wraps the summary. The words stay unchanged. |

Note on `Repeats` for #3: it is not the decision of #1. #1 was about which string classifies a moved line, decided in `MovesWithWrappedCode` and `KeptPartLayout`. #3 is about whether the fix is offered, decided in the RH3004 refusal guards and the provider's shift. #3 does come from the repair of #1, and from the round-1 first-statement guard, along a shift axis that #1's enumeration did not span. The lead decides whether it counts as a repeat.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH7004 refusal (`movedSpan.IsEmpty == false && IsInsideInterpolation(usingDeclaration)`) | Ancestors of the declaration; whether a statement follows it | The cause: a moved line whose `MovesWithWrappedCode` walk reaches a string around the moved code. Every moved line lies in the declaration's parent block, so such a string exists exactly when an `InterpolationSyntax` is an ancestor. A non-interpolated literal cannot hold code, and no member declaration lies between a hole and a statement. The RH7004 shift is always +4. | Agree | Holds |
| RH3004 condition 3 (`IsInsideInterpolation(anonymousMethod)` and braces on different lines; block-body path only, after the expression-body return) | Ancestors of the anonymous method; the lines of the braces | The cause: lines that move (a nonzero column delta in `MoveStatementsAsync`) and start inside the enclosing string | Disagree at shift 0: nothing moves, but the guard withholds | #3 |
| RH3004 first-statement guard (round 1, unchanged) | The first statement's line, through `MovesWithWrappedCode` | As above | Disagree at shift 0 for `$"`, `$@"`, and `@$"` (the statement line is classified as "keeps"; with a zero delta that is harmless) | #3 |
| Blank line of code versus whitespace-only raw content (`FindToken(line.Start).Span.Contains(line.Start) == false`) | The token at the line start | Whether the line start is literal content | Agree. The old predicate (`SpanStart >= line.Start`) differs only where a token of nonzero length starts exactly at a whitespace-only line's start. That is only the `InterpolatedStringTextToken` of a first content line of an interpolated raw literal, any `$` count. A non-raw interpolated text line keeps its column and never reaches the branch. The other side, a line start in a token's trailing trivia, is reachable only inside a multi-line comment (that line keeps its column) or in disabled text (the line is refused). The ordering path (`spanningContent != null`) takes the earlier operand, so SHARED-ORDER-010 and SHARED-FIX-013 are unchanged. A line in a hole is trivia, so it is still written empty, which is pinned. | Holds |
| `MovesWithWrappedCode` for that first content line | `node.SpanStart >= lineStart` skips the text node starting at the line start; the walk then reaches the raw `InterpolatedStringExpression` and recurses to its opening line | The new blank-line predicate | Agree: the line moves with the literal and is not written empty | Holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A node lies inside an interpolation of any interpolated string | `StringInterpolationUtilities.IsInsideInterpolation`, used by RH7004 `TryCreateChanges` and RH3004 `WithholdsFixForLines`. The other matches answer different questions: `IsInsideSingleLineInterpolation` (non-verbatim, C# 10 and earlier), `ControlFlowBraceTransform.IsInSingleLineInterpolationWithDocumentationComment`, `SingleLineInterpolationUtilities.Annotate`, and `FormattingTextAnalysisUtilities:347`. | One owner |
| A whitespace-only line of moved code is written empty, or moves as literal content | `SyntaxIndentationUtilities.TryAppendShiftedLine` only. `HoldsTabInFrontOfLine` skips whitespace-only lines. Other `SpanStart >= line.Start` predicates (`KeepsItsColumn:377`, `RegionDirectiveBlankLineUtilities:292`, `UsingDirectiveOrderingUtilities:285`, `BlankLineCodeFixUtilities:513`) decide comments, regions, and directives, not this. | One owner |
| The innermost raw literal decides, and where the walk stops | `MovesWithWrappedCode` and `KeptPartLayout.GetEnclosingInterpolatedString` | Unchanged since `16-auditor.md`. The bound difference is now unreachable through the fixes (row 1 of *Guard scope*). It stays in the decision-14 follow-up. |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| 6 RH7004 `…InAnInterpolation…OffersNoFix` (`$"`, `$@"`, `@$"`, `$"""` on its own line, `$"""` on a kept line, nested `if` block) | The diagnostic is reported, and no fix is offered, LF and CRLF | A fix is offered | `VerifyNoCodeFixIsOffered` | Adequate |
| `SpecExampleUsingDeclarationInAnInterpolationThatMovesNothingIsFixed` | Exact output when nothing moves (the other side of RH7004-007) | Any byte differs | `VerifyCodeFixWithEndOfLine` | Adequate. The output equals `main`'s (spec author 17). |
| RH7004 `SpecExampleWhitespaceOnlyFirstContentLine…`, `ShortWhitespaceOnlyFirstContentLine…`; RH3004 `FixMovesAWhitespaceOnlyFirstContentLine…` | The first content line moves by the shift, keeping the value | The line is written empty or misshifted | `VerifyCodeFixWithEndOfLine` (exact, iterated) | Adequate. They failed before the fix for exactly this line (18, 19). The left-shift branch is shared with later lines (`FixWritesAWhitespaceOnlyContentLineOfARawStringLiteralThatIsShorterThanALeftShiftEmpty`), and I confirmed it by fixture. |
| 7 RH3004 `…InAHoleOf…WithholdsTheFix` (`$@"` brace line, `$"""`, `$"`, `$@"`, `@$"`, `$@"` under C# 10, nested lambda) | The block-body fix is withheld | A fix is offered | `VerifyNoCodeFixIsOffered` | Adequate for nonzero shifts. No test covers the shift-0 cell (#3), which is where this guard and its cause disagree. |
| `SpecExampleReturnOnlyBlockOverSeveralLinesInAHole…IsFixedAsAnExpressionBody` | The expression-body path keeps the fix | A fix is withheld, or the output differs | `VerifyCodeFixWithEndOfLine` | Adequate |

## Failure classes dismissed

Delta only. The classes dismissed in `16-auditor.md` hold unchanged for the parts the repair did not move.

- FC-005, FC-019, FC-020, FC-021: the repair adds two refusals and narrows one predicate. It joins, removes, and reorders nothing. A directive in a hole cannot compile (CS1056, decision 22).
- FC-006, FC-022: every fixture output compiles (`apply-fix.sh`: no `invalid-result`). The literal values are kept in every first-content-line member listed under *Previous findings*.
- FC-008: Fix All is unchanged. The refusals act per diagnostic in the shared `TryCreateChanges` / `WithholdsFixForLines`, which registration and application both call.
- FC-010, FC-011, FC-012, FC-028: the formatter is not changed.
- FC-013, FC-014, FC-045: no diagnostic changes.
- FC-015, FC-016: see *Policy ownership*.
- FC-017, FC-035: expected values come from spec examples and decisions 17, 18, and 21. The withheld cells were `no-fix-offered` or `no-progress` on `main` for the tested (nonzero-shift) shapes.
- FC-018, FC-023 to FC-026, FC-029, FC-036: no renames, identifiers, or declaration kinds.
- FC-030: unchanged.
- FC-031: the changed summaries (`TryAppendShiftedLine`, `IsInsideInterpolation`, `TryCreateChanges`, `WithholdsFixForLines`) describe the new code. The wording is right; the form is #4.
- FC-032: the Release build of the head is green (prompt). The cleaner reports 0 warnings.
- FC-033: every new test runs under LF and CRLF.
- FC-034: the round's spec examples are tests.
- FC-037: the cleaner's text-only claim is proven by `verify-text-only.sh` (`20-cleaner.md`).
- FC-038 to FC-043: no shape is declared. Escalation 10 for decision 17 is still open for the pre-publish batch.
- FC-044: neither refusal models a compiler or another component. Both are ancestor and line checks.

## Architecture findings

_None._ #3 is a guard-scope defect in one provider: two local guards that are broader than their cause. It is not a decision split between components.

## Hints

- The XML summary of `StringInterpolationUtilities.IsInsideInterpolation` says "Every line of such a node after the interpolation's first starts inside the interpolated string around it". "The interpolation's first" leaves "line" implied. This is cosmetic.
- There is no Core unit test for `IsInsideInterpolation`. The analyzer tests cover every `$` form through both callers, and the neighbouring `IsInsideSingleLineInterpolation` has no Core unit test either. This is not a finding.

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
