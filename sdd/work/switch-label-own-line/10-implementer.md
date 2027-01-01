Role: implementer
Commit: 3762bcb64de0e844bf8ef7ff7a4beb2d715a0c32
Verdict: tests pass

Repair round 1, finding 2 of `08-spec-checker.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` | The class summary and the summary of `GetMovedLabelIndentation` claim only the label that a fix moves onto a new line without laying out its `switch` statement. Comments only | RH5122-004 |

The other comments that `git diff origin/main...HEAD -- src tests` adds or changes were searched for RH5122-004, "every", "all fixes", "new line", and "fix that moves", and the matches read. None makes the claim: those in the fixes of RH5011, RH5122, and the brace base class speak of their own fix, and the one in `EmbeddedStatementRuleOrderTests` ("whichever of the fixes that move it runs first") of its own input, on which it runs RH5011, RH5122, and RH5405.

## Policy owners

Unchanged by this round; see `06-implementer.md`. `GetMovedLabelIndentation` stays the one owner of the column.

## Production diff size

Run: 15 files changed, 570 insertions(+), 32 deletions(-). This round: 1 file, 8 insertions, 8 deletions, no new type.

## Deleted special cases

_N/A._

## Tests run

Debug, on the committed code, which holds `main` at 0b87500:

- `scripts/build.sh --configuration Debug`: succeeded, 0 warnings, 0 errors.
- `scripts/verify-text-only.sh --base HEAD --head worktree`, before the commit: `TEXT-ONLY PROOF: PASS`, changed trivia: documentation.
- `scripts/test.sh --project analyzer`, filtered with `FullyQualifiedName~` to RH5122, RH5123, RH5011, RH5405, RH5406, RH5407, RH7303, NextToSkippedText, RH3201, EmbeddedStatementRuleOrder, FixAllProviderCreation, RH5120, RH5121, and RH5103: 1691 passed, 0 failed. RH7303, NextToSkippedText, and RH3201 cover what the merge of `main` changed: `ReihitsuCodeFixProviderBase`, the RH7303 fix, and their tests.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation|FullyQualifiedName~AnalyzerPackageMetadata"`: 13 passed, 0 failed.

`scripts/format.sh` changed nothing in the file. The cost tests were not run again, since this round changes no compiled code.

## Disputed tests or scope

_None._ For the lead: `origin/main` has moved on to 448730e (thoenissen/Reihitsu#2575, RH2112), which this branch does not hold. It changes `AnalyzerResources.resx` and `src/Reihitsu.Analyzer.Package/README.MD`, as this run does.

## Architecture findings

_None._

## Follow-up candidates

_None._
