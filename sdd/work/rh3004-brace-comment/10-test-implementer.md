Role: test implementer
Commit: 9cba328 (base of this repair; tests and handover committed on top)
Verdict: tests written

Repair round 1, auditor finding #1 (`09-auditor.md`). My prompt carried the auditor's suggested change and called it a suggestion. I re-derived the cells from RH3004-003, answer A, and decision 5 in `00-lead.md`. It carried no suspected cause or hoped-for verdict.

## Derivation

RH3004-003 decides by token ownership: the closing brace's trailing trivia stands behind the lambda, and a block with no comment between its braces becomes an expression body. Which token owns a documentation-style comment written behind `}` depends on the documentation mode:

- **Mode None:** `/** c */` and `/// c` are the brace's trailing trivia, so this run's change applies to them. The output follows answer A (decision 5): `p = () => 1 /** c */;`, and `N(() => 1 /// c` with `);` unchanged. No test pinned either cell. Both tests fail on `main`'s code provider (`dc12bb4`) for the expected cause: the block body is kept, and the comment stands behind `}`.
- **Mode Parse** (the harness default): the comment is the next token's leading trivia. On `main`, any trailing comment on `}` kept a block body. Both Parse-mode tests pass on `main` with an expression body, which proves the comment is not the brace's trailing trivia there. These tests pin the boundary on the other side. The output text is the same as in mode None, so FC-040 holds: one outcome in both modes.

The existing Parse-mode `/** */` test kept its assertion. I renamed it and corrected its summary to the next-token boundary. I added the missing `///` cell in both modes.

## Tests

File: `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxBraceCommentTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ParsedDocumentationStyleCommentBehindTheClosingBraceBelongsToTheNextTokenAndStaysInFrontOfIt` (renamed from `DocumentationStyleCommentBehindTheClosingBraceStandsBehindTheExpressionBody`; summary corrected; assertion unchanged) | RH3004-003; FC-040, FC-003 (boundary) | `VerifyCodeFixWithEndOfLine` (Parse), LF + CRLF | pass (also passes on `main`) |
| `UnparsedDelimitedDocumentationStyleCommentBehindTheClosingBraceStandsBehindTheExpressionBody` (new) | RH3004-003; FC-033, FC-040, *Trivia in a gap* | `Verify` + `ApplyDocumentationModeNoneToTestProject`, `ConvertEndOfLine` LF + CRLF | pass on head; fails on `main` (block body kept) |
| `UnparsedSingleLineDocumentationStyleCommentBehindTheClosingBraceStandsBehindTheExpressionBody` (new) | RH3004-003; FC-033, FC-040, *Trivia in a gap* | same | pass on head; fails on `main` (block body kept) |
| `ParsedSingleLineDocumentationStyleCommentBehindTheClosingBraceBelongsToTheNextTokenAndStaysInFrontOfIt` (new) | RH3004-003; FC-040, FC-003 (boundary) | `VerifyCodeFixWithEndOfLine` (Parse), LF + CRLF | pass (also passes on `main`) |

The class runs 58 cases on the head, and all of them pass.

## Not covered, and why

- Mode Diagnose: in the lexer, it behaves like Parse for trivia ownership. Only `None` versus "not None" decides whether a `///` or `/** */` is lexed as a documentation comment. So Parse is the one test of the "not None" side.
- The mode-None cells do not use the raw-result `ApplyCodeFixAsync` check, because that helper has no documentation-mode parameter. The verifier still compares the exact text with LF and CRLF converted, and it re-analyzes the result. The raw-result line-ending path is the same code as the Parse-mode rows, which check it.
- Operand positions with `/** */` in either mode: their outputs are unchanged by this run, and `RH3004UseLambdaSyntaxOperandTests` pins them (`05-test-implementer.md`).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3004UseLambdaSyntaxBraceCommentTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3004UseLambdaSyntaxBraceCommentTests.Unparsed|FullyQualifiedName~RH3004UseLambdaSyntaxBraceCommentTests.Parsed"
```

## Follow-up candidates

_None._
