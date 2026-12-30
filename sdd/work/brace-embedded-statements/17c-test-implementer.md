Role: test implementer
Commit: a98364d (tests and handover committed on top)
Verdict: tests written

Repair round 1, decision 11 in `00-lead.md`. Both RH5403 shapes are pinned and green on the branch.

## Tests

All in the new class `Reihitsu.Analyzer.Test.Formatting.RH5403StatementMustNotBeOnSingleLineDisabledTextTests`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixKeepsTheBodiesInFrontOfACompiledBranchWithAnUncompiledElseBehindItUnbraced` (LF, CRLF) | FMT-STRUCT-003, disabled text behind a compiled branch; batch 3, 1A (FC-028) | `VerifyCodeFixWithEndOfLine` | green |
| `FixBracesTheBodiesOfAStatementInOneBranchOfAGroupThatStartsInFrontOfIt` (LF, CRLF) | FMT-STRUCT-003, later branch of a group in front of the body does not count; batch 4, 1A (FC-003, FC-028) | `VerifyCodeFixWithEndOfLine` | green |
| `FixAllCorrectsEveryDiagnostic` (inherited), both shapes in one document | SHARED-FIX-001, SHARED-FIX-002 | `GetFixAllScenario` | green |

- **Expected values** were written by hand from FMT-STRUCT-003 and the two answers, before the first run; none was adjusted to the output.
- **They tell the two facts apart.** In a scratch worktree, now removed, the brace transform read `IsRootFollowedByDisabledText` instead of the new flag: these five cases failed and the other 277 RH5403 tests passed.
- **Why a new class:** two more tests in `RH5403StatementMustNotBeOnSingleLineAnalyzerTests` exceed the limit of 3000 lines (RH2111). `FixKeepsTheBodiesInFrontOfDisabledTextBehindTheStatementUnbraced` stays there unchanged.

## Not covered, and why

- `FormatNodeInDocumentWithContextAsync` computes the same flag for its context node. No test here reaches it; I did not check whether a code fix does with such a shape.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine"`: 282 passed.
- `scripts/test.sh --project architecture`: 368 passed.

## Follow-up candidates

_None._
