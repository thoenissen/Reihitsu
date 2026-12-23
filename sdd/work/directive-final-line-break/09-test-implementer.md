Role: test implementer
Commit: b881c2f (the tree the repair was made on; repair round 1)
Verdict: tests written

No prompt text carried an intended fix.

## Finding 1: repaired

`[Requirement("FMT-PIPE-004")]` added to the seven tests of `tests/Reihitsu.Formatter.Test/Regression/Cleanup/FinalLineBreakTests.cs` that call `AssertRuleResult`. That helper formats the output a second time under LF and CRLF and compares it with the expected text. No assertion, input, or expected value changed.

## Tests

This table replaces the requirement column of `05-test-implementer.md` for these tests.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FileThatEndsInADirectiveEndsWithTheDirectivesLine` | FMT-CLEAN-005, FMT-CLEAN-007, FMT-PIPE-004 | `AssertRuleResult` | green |
| `FileOfDirectivesOnlyEndsWithTheLastDirectivesLine` | FMT-CLEAN-005, FMT-CLEAN-007, FMT-PIPE-004 | `AssertRuleResult` | green |
| `LineBreakInFrontOfTheLastLineStays` | FMT-CLEAN-006, FMT-CLEAN-007, FMT-PIPE-004 | `AssertRuleResult` | green |
| `FileThatEndsInADocumentationCommentEndsWithTheComment` | FMT-CLEAN-005, FMT-CLEAN-006, FMT-PIPE-004 | `AssertRuleResult` | green |
| `WhitespaceOnADocumentationLineWithoutContentFollowsTheDocumentationRule` | FMT-CLEAN-006, FMT-DOC-006, FMT-PIPE-004 | `AssertRuleResult` | green |
| `FileThatEndsInSeveralDirectivesAndCommentsEndsWithTheLastOne` | FMT-CLEAN-005, FMT-CLEAN-006, FMT-PIPE-004 | `AssertRuleResult` | green |
| `UnicodeLineSeparatorAtTheEndOfTheFileIsRemoved` | FMT-CLEAN-005, FMT-PIPE-004 | `AssertRuleResult` | green |

## Not covered, and why

- `FileWithASyntaxErrorKeepsItsFinalLineBreaks` and `FormattingAClassInItsDocumentKeepsTheFinalLineBreakOfTheFile` run no second pass, so they do not carry the tag.
- The FMT-STRUCT-031 example test also runs the second pass through `AssertRuleResult`, but keeps its tags: it existed before the run and its subject is the semicolon removal. The final line break its changed rows lose is the output the tests above tag.

## Commands

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~FinalLineBreakTests"`: 82 passed, 0 failed
- `scripts/test.sh --project architecture`: 367 passed, 0 failed

## Follow-up candidates

_None._
