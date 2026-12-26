Role: test implementer
Commit: this commit (tests and handover)
Verdict: tests written

Correction: row 20 of `Decisions taken`, the disputed test of `29-implementer.md`. The dispute was right: `28-test-implementer.md` missed it because its search covered `\r`, not `U+2029`.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzerTests.BlockWithParagraphSeparatorBehindDirectiveIsReportedWithoutCodeFix` (replaces `ReorderKeepsDelimitedDocumentationCommentBeforeParagraphSeparatorOnItsLine`, same input) | RH7207-004, SHARED-USING-012, SHARED-FIX-008 | `VerifyNoCodeFixIsOffered` | pass |
| `UsingDirectiveOrderingRewriterTests.ReorderKeepsDelimitedDocumentationCommentBeforeParagraphSeparatorOnItsLine` (formatter, new; input and expected text of the replaced test) | SHARED-USING-012 | `ApplyPhase` | pass |

The replaced test passed before `462ce48`, so the fix was offered for this input there and the new expectation fails on that code (derived, not run again).

The formatter test is new because no formatter test pinned the value: the rows with `U+2028` and `U+0085` keep a block that is already in order, and the reorder next to them ends every line in `\n`.

## Scenarios (bug fix)
Not a bug fix.

## Search for further fixtures
Searched for escapes (`\r`, `\n`, `\u....`, `\x..`, character casts), `Replace` calls, `NewLine`, and raw `\r`, `U+0085`, `U+2028`, and `U+2029` characters in the files of every test class that names a fix provider of RH7201 to RH7207, and in `UsingDirectiveCodeFixUtilitiesTests`, the RH7207 formatter tests, and the RH5114 tests, which use the same utilities.

- No further fixture that expects one of the seven fixes holds a foreign or lone line break in its using block.
- The only fixtures that mix line endings are the ones `28-test-implementer.md` added.
- The other fixtures write one line ending: `\n` in the source, or the whole text converted to `\r\n`.
- No test file under `tests/Reihitsu.Analyzer.Test` holds one of the four characters raw.

## Not covered, and why
- `U+0085` and `U+2028` with the fix: the check asks `LineEndingUtilities.HoldsOtherLineBreak` for any line break; the `U+2029` test and the lone `\r` rows of `28-test-implementer.md` stand for them.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH720|FullyQualifiedName~UsingDirectiveCodeFixUtilitiesTests"`: 624 of 624 pass.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~UsingDirectiveOrderingRewriterTests"`: 50 of 50 pass.
- `scripts/test.sh --project architecture`: 368 of 368 pass.

The maintainer's messages copied into the prompt as background were not used.

## Follow-up candidates
_None._
