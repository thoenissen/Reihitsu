Role: test implementer
Commit: 377b508
Verdict: #2117: tests written; #2118: nothing to do

Repair round 2, auditor finding 1 (`16-auditor.md`), decision 21 of `00-lead.md`. The prompt named the guard the lead decided to restore (row 21); that is an intended fix, and these tests do not depend on it: they assert outputs only. The production code is unchanged between 377b508 and 3c0fa32 (the spec author's f63399b and the lead's 3c0fa32 touch only `sdd/`); the spec example test below was written against f63399b's FMT-BREAK-066.

## thoenissen/Reihitsu#2117

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RefTypeKeywordGapTriviaTests.SpecExampleRefTypeOutsideADeclarationsTypeKeepsTheGapBehindTriviaAndJoinsItWithout` | FMT-BREAK-066 | `AssertRuleResult` (exact, two passes, LF and CRLF, phase stability) | fail (LineBreakPhase output does not parse back: `using R = ref // c int;`) |
| `RefTypeKeywordGapTriviaTests.KeywordsOfARefTypeOutsideADeclarationsTypeJoinWithoutTriviaInTheGap` | FMT-BREAK-066 | `AssertRuleResult` | pass (the side of the trivia condition with no trivia, FC-003; also a one-line `/* */` that stays) |
| `RefTypeKeywordGapTriviaTests.TriviaBehindTheKeywordsOfARefTypeIn<Position>KeepsTheGapAsWritten`, 14 tests, `<Position>` = `UsingAlias`, `GlobalUsingAlias`, `TypeArgument`, `TypeofExpression`, `DefaultExpression`, `SizeofExpression`, `CastExpression`, `AsExpression`, `StackallocArrayCreation`, `TupleElementOfAnArrayCreation`, `CatchDeclarationWithoutAName`, `BaseType`, `TypeConstraint`, `TypeofInAnAttributeArgument` | FMT-BREAK-066 | `AssertRuleResult(input)`: the input is `main`'s output and must stay unchanged | fail, all 14 (LineBreakPhase output does not parse back, FMT-PIPE-021: the join pulls the type into the comment or onto the directive line) |
| `RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.VerifyFixKeepsACommentBehindTheRefOfARefTypeInTheOperand` (LF, CRLF) | FMT-BREAK-066 | `Verify` with `FixedState.MarkupHandling = MarkupMode.Allow` (for the CS1073 markup), then `ApplyCodeFixAsync` exact | fail (fix result `typeof(ref // c int) == null`) |
| `RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.VerifyFixKeepsADirectiveBehindTheRefOfARefTypeInTheOperand` (LF, CRLF) | FMT-BREAK-066 | as above | fail (fix result `typeof(ref #if X`) |

Each of the 14 position tests holds 10 cells: trivia {end-of-line `//`, end-of-line `/* */`, `#if X` with disabled text, `#if X` without, `#pragma warning disable`} × keyword {behind `ref`, behind the `readonly` of `ref readonly`}. That is the auditor's enumerated class (positions × `//`, `#if` with and without disabled text, `#pragma`, behind `ref` and behind `readonly`) plus the end-of-line `/* */` member of *Trivia in a gap*, which the branch also joins (no code lost there, but the new FMT-BREAK-066 sentence refuses the join across any comment, and `main` keeps it).

How the expected values were obtained (FC-035): fixtures generated per position (`/tmp/ti17/fx`), formatted with `scripts/format.sh --force` from a worktree of `origin/main` at 9e8e845; a second `main` pass changed 0 of 14 files. The tests' inputs are those `main` outputs verbatim. The new test class and the two RH5302 tests were then run in that `main` worktree: the 14 position tests and both RH5302 tests (4 cases) **pass on `main`**. The no-trivia join test fails on `main`, as it should (the join is the run's change). On the branch (377b508), all 14 position tests, the spec example, and the 4 RH5302 cases fail for the reason the finding states. `scripts/compile-fixture.sh` on the fixtures: only compiler errors (CS1073, CS9130, and semantic errors such as CS0509, CS0077, CS1575), no parse error; the CLI formats every fixture on both trees.

Members that already hold (not given a new test):

- every FMT-UNSUP-024 owner (declaration type, parameter, lambda return type, conversion operator, function pointer): refused; pinned by `UnsupportedDeclarationKeywordAndDesignationCommentTests…OtherShapesKeepTheirReason` and the FMT-UNSUP-024 tests.
- `scoped`: no non-owner position parses a `ScopedTypeSyntax` (auditor, measured).
- a `/* */` on one line with both tokens: no line break, nothing to join; pinned in `KeywordsOfARefTypeOutsideADeclarationsTypeJoinWithoutTriviaInTheGap`.
- an own-line `/* */` (`typeof(ref⏎/* c */⏎int)`): branch output equals `main`'s (`ref⏎⏎/* c */⏎int`, a blank line added). Measured, not pinned: the added blank line is `main`'s pre-existing behavior (auditor's hint), and pinning it would assert a disputed output.
- `#region` inside a member: FMT-UNSUP-023 refuses.
- positions with a syntax error (`is ref int`, a recursive pattern's type, a switch arm): skipped as syntax errors.

### Not covered, and why

- End-of-line `/** */` behind `ref` in a non-owner type (`typeof(ref /** c */⏎int)`): `main` relocates the comment to a line of its own and adds a blank line (`ref⏎⏎/** c */⏎int`); the branch keeps `ref /** c */⏎int` as written. No code is lost on either tree, the two outputs differ, and the new FMT-BREAK-066 text ("the comment … keep[s] [its] line") matches the branch, not `main`. Not pinned: neither the task's "as on `main`" nor the requirement decides the documentation-comment phase's relocation here. Reported to the lead as an observation.
- Node-level entry points (`FormatNode`, `FormatNodeInDocumentAsync`) for these types: the code-fix path through RH5302 covers the formatter's node-level path for this gap; the join decision is the same `ContinuationJoinRewriter`/`JoinedGapUtilities.GetGap` arm for every entry point (FC-028 not reachable separately by this gap).
- Other code fixes than RH5302: one representative of the code-fix path; the finding's cause is in the shared line-break phase, which every formatting fix reaches through `ReihitsuFormatter`.
- Failure classes: FC-004, FC-005, FC-019, FC-020, FC-021 covered by the trivia axis; FC-003 by the no-trivia test; FC-010/FC-017 by `AssertRuleResult` (two passes, both endings, phase stability); FC-016/FC-027 by the position axis (each parent of a non-owner `RefTypeSyntax` the auditor measured); FC-033 (code-fix path, CRLF) covered; FC-034: the positions use the auditor's counterexample shapes. The rest (renames, literals, ordering, cost, unsupported-shape classes) cannot reach a refused join in this gap: no rename, literal, move, or new shape is involved.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~RefTypeKeywordGapTriviaTests"
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.VerifyFixKeeps"
scripts/test.sh --project architecture
```

Results on 377b508: formatter class 1 passed, 15 failed; RH5302 4 failed, in Debug and in Release (the Release build of the test project reports no analyzer error); architecture 302 passed.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2118

Nothing to do: the auditor's verdict for #2118 is pass, and finding 1 concerns #2117 alone.

## Whole run

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/RefTypeKeywordGapTriviaTests.cs`; tests appended to `tests/Reihitsu.Analyzer.Test/Formatting/RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.cs` (adds `using Microsoft.CodeAnalysis.Testing;`). Both formatted with `scripts/format.sh`. No existing test was changed: the repair returns these outputs to `main`'s, and no existing test asserts a joined `ref` type gap with trivia outside an owner (`rg` for `typeof(ref`, `<ref`, `using … = ref`, `sizeof(ref`, `default(ref` in `tests/`).
