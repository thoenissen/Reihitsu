Role: test implementer
Commit: e46c1732 and the commit of this handover (tests; production code unchanged)
Verdict: tests written

Decisions 33 and 34. The expected values come from decision 33 (skipped text in any trivia of any token of the block makes it unsafe), the RH7207 half of SHARED-USING-009 for an unsafe block, FMT-UNSUP-027, and, for the block that is still fixed, FMT-USING-009. The spec text of decision 33 was written at the same time; its uncommitted draft agrees with every value here.

**Check on a disposable copy** (removed afterwards), with the guard reading the first token's leading trivia too, and both checks of decision 34 throwing when they would answer: all tests below pass, and so do 5,214 formatter, 4,760 analyzer, and 91 core tests; nothing threw.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `UsingDirectiveOrderingSafetySkippedTextTests.SkippedTextInFrontOfTheFirstDirectiveIsUnsafe` (12, new: the text alone; below a header, a directive, a malformed `cref` in `///` and `/** */`, with and without a blank line or a comment; on the using directive's line, above a comment, above a blank line; `global using`) | SHARED-USING-009; FC-001, FC-003, FC-044 | direct call, LF and CRLF each | all fail |
| `....SkippedTextOfThePreviousTokenOrInsideADocumentationCommentIsSafe` (4, renamed; its two rows that pinned the exemption moved to the test above; new rows: text behind an extern alias, malformed `cref` in front of the block) | SHARED-USING-009; FC-003 | same | pass |
| RH7207 `...SkippedTextTests.SpecExampleBlockWithSkippedTextInFrontOfItsFirstDirectiveIsReportedWithoutCodeFix` (6; replaces `SpecExampleBlockBehindSkippedTextAtTheStartOfTheFileIsReportedAndFixed`, whose input is its first row) | RH7207-001, RH7207-004, SHARED-USING-009; FC-001 | `VerifyNoCodeFixIsOffered`, LF and CRLF each | all fail: a fix is offered |
| `....BlockInOrderWithSkippedTextIsNotReported` (4, renamed; two new rows with the text in front of the first directive: a missing blank line, a blank line inside a group) | RH7207-001, SHARED-USING-009; FC-013 | `Verify` | the two new rows fail: reported |
| `....BlockWithAMalformedReferenceInADocumentationCommentIsReportedAndFixed` (4; new rows: in front of the block, with and without a blank line behind it) | RH7207-001, RH7207-004, SHARED-USING-009; FC-003 | `VerifyCodeFixWithEndOfLine`, LF and CRLF each | pass |
| `UnsupportedSkippedTextTests.EveryTokenCanOwnTheText` (11; new rows: a switch label, a body without braces) | FMT-UNSUP-027; FC-042 | `AssertUnsupportedFor` | pass |

Failing now: 12 core, 8 analyzer. Nothing else fails in the classes of *Commands*.

**Neighbours that are still fixed, unchanged:** text that belongs to the token in front of the block (`namespace N;`, `{`, `extern alias`) stands in no token of the block: `BlockBehindSkippedTextIsReportedAndFixed` (RH7203, RH7207; only their summaries now name that token), `DirectiveWithSkippedTextInFrontOfTheBlockIsSafe`, and the Fix All scenario of the RH7207 class. A directive in front of the block without skipped text: `UsingDirectiveOrderingSafetyTests`.

## Decision 34: tests that pin a directive in trailing trivia

**There is none, so none is removed.** Neither `rg` over the tests of both rewriters and of FMT-SWITCH-010 nor the run on the copy found one: the two checks answered in no test, and in the formatter classes run there only `UnsupportedSkippedTextTests` hands the precheck an input with skipped text. No test on `main` is affected. The two new rows pin what replaces the checks: such an input is refused. The other side, a `#pragma foo )` behind a braced body without skipped text, is pinned by `OutputNextToADirectiveWithUnknownWordsIsNotUnsupported`.

## Not covered, and why

- **The new members for RH7201 to RH7206, each rule on its own.** `rg "CanOrganizeScopeUsings|CanSafelyReorder" src`: all seven fixes ask `UsingDirectiveOrderingSafety.CanSafelyReorder` through `UsingDirectiveCodeFixUtilities`. `BlockWithADirectiveNextToSkippedTextIsReportedWithoutCodeFix` pins the wiring once per rule.
- **The remaining members of finding 7 for RH7207:** they differ only in trivia the guard reads, and are rows of the core test.
- **Decision 35:** no output changes; the tests of RH5050 to RH5053 pin the silence.
- **The other failure classes:** as in `43-test-implementer.md`; the change is one condition of the same guard and two deletions.

## Commands

```shell
scripts/test.sh --project core --filter "FullyQualifiedName~UsingDirectiveOrderingSafety"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH720"
scripts/test.sh --project formatter --filter "FullyQualifiedName~SkippedText"
scripts/test.sh --project architecture
```

Architecture passes (375). The changed classes with skipped text have at most 504 lines, far below the limit of RH2111.

## Follow-up candidates

_None._
