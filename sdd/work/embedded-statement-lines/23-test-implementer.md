Role: test implementer
Commit: <see the commit carrying this handover; base 4045a59>
Verdict: tests written

Task: decision 23 in `00-lead.md` and `22-spec-author.md`. Renumber this run's FMT-BREAK-070 to FMT-BREAK-073 and its FMT-BREAK-071 to FMT-BREAK-074 in the test files, in tags and comments. No assertion changed. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Tests

No test added, removed, or changed in what it asserts. Renumbered occurrences (41 lines):

| Test file | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/EmbeddedStatementLineBreakTests.cs` (9 doc comments, 28 tags) | FMT-BREAK-073, FMT-BREAK-074 (was 070, 071) | unchanged | pass (passes) |
| `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ChainedContinuationKeywordTests.cs`, `UnbracedDoWhileBodyAndWhileStartTheirOwnLines` | FMT-BREAK-073, FMT-BREAK-074 (was 070, 071) | unchanged | pass (passes) |
| `tests/Reihitsu.Formatter.Test/Regression/Spacing/LabelColonSpacingTests.cs`, `SemicolonThatDoesNotFollowALabelsColonGetsNoSpace` | FMT-BREAK-073 (was 070), FMT-SPACE-004 unchanged | unchanged | pass (passes) |
| `tests/Reihitsu.Analyzer.Test/Formatting/RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests.cs`, `VerifyFixMovesTheEmbeddedStatementOfALoopInTheLambdaBlockOntoItsOwnLine` | FMT-BREAK-073 (was 070) | unchanged | pass (passes) |

Meaning check: `origin/main`'s copies of all four files contain no FMT-BREAK-07x, so every occurrence in them was this run's; each tag and comment I read sits on an embedded-statement or `do`-`while` test. `main`'s own FMT-BREAK-070..072 tags (in `HeadKeywordJoinTests`, `RangeOperandJoinTests`, `SpreadAndSliceJoinTests`, `ListElementInteriorJoinTests`, `RangeOperatorSpacingTests`, `UnsupportedTokenAloneGapCommentTests`, `RH5305...AnalyzerTests`, `CliTokenAloneGapEndToEndTests`) were not touched. Mechanical proof: each changed file equals its HEAD version with only the two substitutions applied (diff empty). `scripts/format.sh` changed none of the four files.

## Scenarios (bug fix)

_Not applicable (renumbering)._

## Not covered, and why

No new test: the requirement texts and examples are unchanged (22-spec-author.md), only the IDs.

## Results on this head (merged `main`)

- Architecture: 331 passed, 0 failed (`EveryRequirementOfAnEnforcedSpecIsCovered` now passes for 073/074).
- Formatter, three touched classes: 52 passed, 0 failed.
- Analyzer, `Formatting.RH5205*|RH5403*|RH3208*`: 352 passed, 0 failed.
- Analyzer, `Formatter.Formatting.RH5205*|RH5403*|RH3208*` (formatter-parity classes): 5 passed, 0 failed.

No failure from the merged `main`'s formatter changes in these classes.

## Commands

```shell
scripts/test.sh --no-install --project architecture
scripts/test.sh --no-install --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.EmbeddedStatementLineBreakTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.ChainedContinuationKeywordTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.Spacing.LabelColonSpacingTests"
scripts/test.sh --no-install --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5205|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5403|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH3208"
scripts/test.sh --no-install --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatter.Formatting.RH5205|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatter.Formatting.RH5403|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatter.Formatting.RH3208"
```

## Follow-up candidates

_None._ (The cleaner still has the four doc-comment references in `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakContainedBlockRewriter.cs`, per 22-spec-author.md; outside my job.)
