Role: implementer
Commit: d7144ad
Verdict: test disputed

Every handed-over test passes except two cost tests, whose helper never runs the analyzers they measure (*Disputed tests or scope*).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `Reihitsu.Core/TightTokenUtilities.cs` | new `TouchesRangeOperatorWithDot`, moved from the formatter's range rule (decision 7) | FMT-SPACE-040, RH6027-002 |
| `Reihitsu.Core/AdjacentTokenSpacingUtilities.cs` | new `IsSpacedInFront` (taken out of `DetermineLineBreakTolerantSpacing`), `DetermineRangeBoundSpacing`, `DetermineMissingOpeningBraceSpaces`; each is read by an analyzer and its fix | RH6026-001, RH6026-002, RH6027-001, RH6027-002, RH6009-001, RH6009-005, RH6009-006 |
| `RH6001...Analyzer` | `when` added to the keywords; its token kind exists only in the three clauses | RH6001-001, RH6001-002 |
| `RH6006...Analyzer`, `RH6007...Analyzer` | report the run in front of the bracket when the shared predicates say it belongs to what it follows | RH6006-002 to -006, RH6007-002 to -005 |
| `Reihitsu.Analyzer/Core/SameLinePrecedingWhitespaceAnalysis.cs` | new `GetSpanBehindPreviousToken`: no run for a token that starts its line, also behind a form feed | RH6006-004, RH6007-004 |
| `RH6009...Analyzer`, `...CodeFixProvider` | both sides; Fix All applies the fixes in document order, because adjacent braces share a gap | RH6009-001, RH6009-003 to -006 |
| `RH6016...Analyzer`, `...CodeFixProvider` | `::` added; the private copy of the member-access predicate is deleted (decision 6) | RH6016-001, RH6016-004 |
| `CommentSafeSpanReplacementCodeFixProviderBase.cs` | new protected `TryGetAdjacentGapRemoval`, taken out of the RH6016 fix, used by RH6016 and RH6027 | RH6016-004, RH6027-004 |
| `RH6026...`, `RH6027...` (analyzer and fix) | new rules | RH6026-001 to -004, RH6027-001 to -004 |
| `OpeningBraceSpacingRule.cs` (was `InitializerBraceSpacingRule.cs`), `SpacingPolicy.cs` | every opening brace but an interpolation's; renamed because it no longer concerns initializers only | FMT-SPACE-037 |
| `RangeOperatorSpacingRule.cs` | reads the shared dot predicate | FMT-SPACE-040 |
| `horizontal-spacing.md`, `sdd/specs/README.md` | the renamed code owner only | - |
| resources, `CodeFixResources.cs`, package README, `Reihitsu.sln`, `.editorconfig` | RH6026 and RH6027, in `.editorconfig` as warnings like the other spacing rules | - |

## Policy owners
`rg -n "IsMemberAccess(Dot|Symbol)|ColonColonToken|DotDotToken|EndsWith\(\"\.\"" src --glob '*.cs'`, `rg -n "TightTokenUtilities\.|AttachedPartGapUtilities\." src`

- Which bracket or symbol is tight: `TightTokenUtilities` and `AttachedPartGapUtilities`. RH6006, RH6007, and RH6016 read them. RH6006 excludes `__makeref`, `__reftype`, and `__refvalue` by name (RH6006-006); RH6007 reads only the predicates that do not cover `new[]` and `?[` (RH6007-005).
- A dot next to a range's `..`: `TightTokenUtilities.TouchesRangeOperatorWithDot` alone.
- `JoinedGapUtilities` (line-break joins) names `::` and `..` too, for another decision: which gap is joined.

## Production diff size
 23 files changed, 551 insertions(+), 146 deletions(-). New types: the two analyzers and two fixes of the new rules; `OpeningBraceSpacingRule` is a rename.

## Deleted special cases
_N/A._

## Tests run
Debug, on the production changes. Before them, the formatter filter of `05-test-implementer.md` failed in 39 of 275 tests, as the handover says. The Analyzer tests could not be run before the change: they name the missing types (`05-test-implementer.md`).

- `--project analyzer --filter` RH60, Shared.Spacing, RH3202, RemoveWhitespaceRun: 1474 passed
- `--project formatter --filter` Spacing, NonVerbatim: 1072 passed
- `--project architecture`: 375 passed
- `--project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 16 passed; AnalyzerPackageMetadata, RuleDocumentation, AnalyzerResources: 17 passed
- `--project core --filter` Spacing, TightToken, CommentTouch: 206 passed; this run and the 17 metadata tests ran before the last refactoring of `DetermineRangeBoundSpacing` and `GetSpanBehindPreviousToken`, which changed no behavior they cover
- `--project cost --filter "FullyQualifiedName~SpacingAnalysisCost"`, alone: 10 passed, 2 failed (below)
- After the last commit, which only moves one method: RH600 and SpacingRulesTogether passed; the Debug build has no warning.

## Disputed tests or scope

**Cost tests of RH6026 and RH6027** (`Shared/SpacingAnalysisCostTests.cs`). `ManyKeywordsWithACommentInFrontAreAnalyzedInLinearTime` and `ManyRangeOperatorsWithCommentsAreAnalyzedInLinearTime` expect one diagnostic and get none.

- Cause: the class's `AnalyzeAsync` calls `GetAnalyzerSyntaxDiagnosticsAsync`, which runs syntax-tree actions only. Both rules register syntax-node actions, because a closed set of node kinds owns their tokens, as RH6005, RH6021, and RH6024 do. No spec states how a rule registers.
- `ChainedKeywordsAreAnalyzedInLinearTime` has the same cause but passes: it expects no diagnostic, so it measures an analyzer that never runs.
- Checked in a throwaway worktree, removed again: with `GetAnalyzerDiagnosticsAsync` in `AnalyzeAsync` and `AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync` in the chained test, all 12 cost tests pass, so the two analyzers are linear on these inputs.

**Scope.**

- New public members in `Reihitsu.Core`: the four named in *Changes*.
- `RuleSeverityTests` (project `Reihitsu.SelfHosting.Test`, not run locally) lists the spacing rules as data rows up to RH6025. I added the `.editorconfig` entries; rows for RH6026 and RH6027 are the test implementer's.

## Architecture findings
_None._ Decisions 6 and 7 are carried out.

## Follow-up candidates
_None._
