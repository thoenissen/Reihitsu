Role: test implementer
Commit: 91ce2527 (tests; spec as of 43bfc5a0)
Verdict: tests written

Repair round 1, decisions 17 and 18. Tests for existing behavior, so all are expected to pass, and all do. The expected values come from FMT-BLANK-026 and its two new examples, not from the code. The prompt said that the code already behaves as specified; the runs below check it.

## Tests

Both tests are in `SkippedTextBlankLineTests`. `AssertRuleResult` runs every case under LF and CRLF. In a row left unchanged, the second pass gets the same input as the first, so it is covered; the test with an expected output runs it.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentNextToSkippedTextInsideAHeaderBlockGetsNoBlankLine` (new, 8 rows: between two file attribute lists and between two extern alias directives, each with the comment below `) // note`, below `)`, above the skipped text, and below it with the author's blank line above the directive) | FMT-BLANK-026; FC-016, FC-021 | `AssertRuleResult` | passes |
| `SpecExampleCommentBelowSkippedTextBetweenUsingDirectivesGetsTheBlankLine` (new) | FMT-BLANK-026, FMT-BLANK-011; FC-003 | `AssertRuleResult` | passes |

The first row is the spec example between two file attribute lists. `SkippedTextBlankLineTests`: 98 of 98 cases pass, 9 of them new. `Reihitsu.ArchitectureTests` passes (375).

## Scenarios (bug fix)

_None._ Not a bug-fix lane.

## Not covered, and why

- **A comment above the skipped text between two using directives:** its output differs from FMT-BLANK-011 and is a follow-up candidate of `21-spec-author.md`, so no test pins it.
- **The other side, an unknown directive without skipped text:** pinned by `CommentAboveAnUnknownDirectiveWithoutSkippedTextGetsTheBlankLine` for the gap between two members; not run again for the gaps inside a header block.
- **The remaining variants of the line of the skipped text** (`/* note */`, a documentation comment): pinned by `WhatStandsNextToSkippedTextGivesTheCommentBelowNoBlankLine` behind a using directive.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~SkippedTextBlankLineTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
