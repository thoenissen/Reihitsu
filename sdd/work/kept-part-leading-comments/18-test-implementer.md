Role: test implementer
Commit: merge of 851157a (origin/main) into the branch, in progress in the working tree (merge base dc12bb4); not committed
Verdict: tests written

Merge resolution of the test files, per `00-lead.md` (merge in progress, next step after `17-spec-author.md`). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Conflict resolved

`tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs`, one hunk, both sides kept:

- `main`'s two new tests `VerifySpecificationExampleOfAnAttributeListBehindAnEnumCommaIsFixed` and `VerifyFixPutsEachEnumMemberOnItsOwnLineAndKeepsTheCommentBehindTheComma` (RH5404-003, FMT-BREAK-065), unchanged.
- This run's `<summary>` of `FixInsertsNoBlankLineInFrontOfADocumentationCommentBetweenTwoMembers` ("keeps its text"), which matches this run's expectation (`/// <summary>e</summary>` kept on one line, FMT-PIPE-037). `main` did not change that test's body or summary; the conflict was only the adjacent insertion.

No duplicate test method names in the file. The other test files merged without conflict.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| VerifySpecificationExampleOfAnAttributeListBehindAnEnumCommaIsFixed (main's) | RH5404-003 | VerifyCodeFixWithEndOfLine | must pass after the merge |
| VerifyFixPutsEachEnumMemberOnItsOwnLineAndKeepsTheCommentBehindTheComma (main's) | RH5404-003 | VerifyCodeFixWithEndOfLine | must pass after the merge |
| FixInsertsNoBlankLineInFrontOfADocumentationCommentBetweenTwoMembers (this run's) | FMT-PIPE-035, FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine | must pass after the merge |

## This run's tests against main's merged specs

- **FMT-BREAK-065 (enum members per line).** The only enum input among this run's tests is `FixMovesACommentAboveAnEnumMemberWithTheEnumMember` (`RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests`): `enum E { A,⏎// c⏎B }`. `B` already starts its own line behind `// c`, so FMT-BREAK-065 inserts nothing ("a member whose gap already holds such a line break keeps its line"), and the blank line above `// c` that the expected value holds is not FMT-BREAK-065's (it writes none, and blank lines stay as written). The merged specs decide no expected value of this run differently. No input of this run puts two enum members on one line, and none has a comment or `///` behind an enum comma (`rg ', *///|, */\*'` over this run's test files finds only main's new test).
- **Moved-statement column (SHARED-STMT-007).** It covers the statement blank-line fixes, RH3208, RH5103, RH5011; its change doc names RH5402, RH5403, RH5417 as not covered. This run's tests cover RH5303, RH5304, RH5305, RH5403, RH5404, RH5417 only; none of them names a covered rule (`rg 'RH5001|RH5002|RH5103|RH3208|RH5011|RH5029'` over this run's test files: no hit). No expected value of this run changes.
- **main's deletion of `SyntaxIndentationUtilitiesTests` (198 lines)** goes with main's change to `src/Reihitsu.Core/SyntaxIndentationUtilities.cs`; this run added no test there.

## What must be checked once `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` is resolved

Nothing could be run: the solution does not build while that file holds conflict markers (and `scripts/format.sh` needs the build, so the resolved file was not reformatted; it is a splice of two already formatted sides).

1. `scripts/format.sh tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs` leaves it unchanged.
2. The RH5404 classes, in particular `main`'s enum tests above and this run's `FixMovesACommentAboveAnEnumMemberWithTheEnumMember` (the kept-lines-above logic now runs together with FMT-BREAK-065's new member line breaks in `MemberLineStartRewriter`/`TokenGapNormalizer`).
3. RH5403/RH5303/RH5304/RH5305/RH5417 classes of this run, and main's statement blank-line, RH3208, RH5103, RH5011 classes (main's moved-statement column and this run's lines-above both touch `SyntaxIndentationUtilities` / the code-fix layout path).
4. `scripts/test.sh --project formatter` (main's `EnumMemberLineStartTests`) and `--project architecture` (the merged `Uses` rows, `17-spec-author.md`).
5. Then the full `scripts/test.sh`.

## Not covered, and why
No new test: the merge adds no behavior of this run; main's behavior comes with main's tests.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5404"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5403|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH530|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5417"
scripts/test.sh --project formatter
scripts/test.sh --project architecture
scripts/test.sh
```

## Follow-up candidates
_None._
