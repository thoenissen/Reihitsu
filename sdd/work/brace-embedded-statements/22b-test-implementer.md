Role: test implementer
Commit: c1bc2f7 (tests and handover committed on top)
Verdict: tests written

Decisions 17 and 18 only. No build and no test ran, as the lead asked: the implementer works in the same tree. The prompt named the output (the one of an `if` body), which is decision 18, not a hoped-for verdict.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EmbeddedStatementBraceTests.BlankLineBetweenALoopBodyAndADirectiveMovesBehindTheDirective` (an `if` and a `while` next to each other) | FMT-STRUCT-003, FMT-BLANK-005 | `AssertRuleResult` | green (not run as a test) |

The expected value is decision 18. As a check, a copy of the Release CLI built before this pass, run on the input outside the repository, wrote exactly the expected text, for the `if` and for the `while`.

Removed from `ReihitsuFormatterNodeBraceTests` (decision 17), because they tested only the dropped fact:

- `WhileTargetKeepsItsSemicolonUnbracedBehindAStatementWithAConditionalDirective` (both rows)
- `WhileTargetGetsItsSemicolonBracedBehindAStatementWithoutAConditionalDirective`

Kept: `LoopTargetGetsItsBodyBracedInFrontOfAnIfDirectiveNestedInALaterBranch`, which tests the fact *Followed by an `#if`*. Its argument lines were rewrapped by the formatter, and the class summary now names only what stands behind the target.

## Not covered, and why

- Condition 4 inside the root's own tree: pinned by the `SemicolonOf…` tests of `EmbeddedStatementConditionalDirectiveTests`, unchanged.
- The blank line for the other owners: every visitor override calls `BraceBody` (`22-test-implementer.md`).

## Commands

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~EmbeddedStatementBraceTests|FullyQualifiedName~ReihitsuFormatterNodeBraceTests"`

Both files were formatted with that CLI copy instead of `scripts/format.sh`, which builds. The cleaner formats them again with the final build.

## Follow-up candidates

_None._
