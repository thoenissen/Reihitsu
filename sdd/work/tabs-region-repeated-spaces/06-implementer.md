Role: implementer
Commit: 907d38b
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the decided architecture finding of `00-lead.md` (decision 4).

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/DocumentationCommentUtilities.cs` | New public `GetExteriorMarkers`: the marker of each line of a `///` comment, with the whitespace in front of it, whether the parser files it in front of or behind a token | RH5601-001, FMT-TAB-001 |
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | Its private copy of that enumeration reads the new owner; same behavior | — |
| `src/Reihitsu.Core/FormattingTextAnalysisUtilities.cs` | `GetReportedTabs` counts those markers as code, so the analyzer, its fix, and the withholding of the other fixes follow | RH5601-001, RH5601-002, SHARED-DIAG-003, SHARED-FIX-015 |
| `src/Reihitsu.Formatter/Pipeline/TabReplacement/TabReplacementPhase.cs` | Replaces the tabs in those markers; the comment's text keeps its tabs. Summaries corrected; `ReplaceWhitespaceTabs` is private, since nothing outside the phase uses it, and its summary no longer claims an outside caller | FMT-TAB-001, FMT-TAB-003, FMT-DOC-003, FMT-PIPE-019 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/DocumentationCommentCodeFixUtilities.cs` | The new line's copied indentation has a space for each tab; RH8304 is the only caller | RH8304-004, SHARED-FIX-016 |
| `src/Reihitsu.Core/AdjacentTokenSpacingUtilities.cs` | `DetermineLineBreakTolerantSpacing` judges the whole run of whitespace on each side. New `IsSpacedBehind`, `GetWhitespaceRunInFront`, `GetWhitespaceRunBehind` | RH6005-001, RH6005-002, RH6021-001, RH6021-002 |
| `src/Reihitsu.Analyzer/Rules/Spacing/RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzer.cs`, `src/Reihitsu.Analyzer.CodeFixes/Rules/Spacing/RH6005OperatorKeywordMustBeFollowedBySpaceCodeFixProvider.cs` | The analyzer reads `IsSpacedBehind`; the fix replaces the run. The summary has the new title | RH6005-001, RH6005-002, RH6005-004 |
| `src/Reihitsu.Analyzer/Rules/Spacing/RH6021ColonsMustBeSpacedCorrectlyAnalyzer.cs`, `src/Reihitsu.Analyzer.CodeFixes/Rules/Spacing/RH6021ColonsMustBeSpacedCorrectlyCodeFixProvider.cs` | Names and comment follow the helper; the fix rewrites the judged runs | RH6021-001, RH6021-004 |
| `src/Reihitsu.Analyzer/Rules/Spacing/RH6004PreprocessorKeywordsMustNotBePrecededBySpaceAnalyzer.cs` | A region directive is told by the kind of its keyword (decision 5). An `#endregion` that no `#region` opens is still exempt, because its keyword has the same kind | RH6004-001, RH6004-002 |
| `src/Reihitsu.Analyzer/Rules/Organization/RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer.cs` | Reads `RegionDirectiveUtilities.GetRegionDescription` instead of a fixed offset (decision 4) | RH7302-001, RH7302-002 |

The RH6005 and RH6021 fixes replace only the whitespace that touches the token, not everything up to the neighboring token. The two are the same on a judged side of code without syntax errors. Where the parser skipped a token in the gap, the fix no longer deletes that token; this rests on reading the code, no test covers it.

## Policy owners

- Which tab RH5601 reports: `rg -n "GetReportedTabs" src` — one definition, `FormattingTextAnalysisUtilities`; read by the RH5601 analyzer, the RH5601 fix, and `ReihitsuCodeFixProviderBase`.
- The markers of a `///` comment: `rg -n "GetExteriorMarkers|DocumentationCommentExteriorTrivia" src` — owner `DocumentationCommentUtilities.GetExteriorMarkers`. `GetContinuationExteriorMarkers` in the same class has its own, narrower enumeration (*Disputed tests or scope*). The RH8401 analyzer and fix only test the kind of one trivia.
- One space next to a token: `rg -n "DetermineLineBreakTolerantSpacing|IsSpacedBehind|IsOperatorGapViolation" src` — `AdjacentTokenSpacingUtilities` for RH6005 and RH6021. `IsOperatorGapViolation` belongs to the operator rules and treats other whitespace as no violation; unchanged.
- The description of a region: `rg -n "GetRegionDescription" src` — one definition, `RegionDirectiveUtilities`.

## Production diff size

14 files changed, 235 insertions(+), 110 deletions(-) for `src` against `origin/main`; 12 files, 232 insertions(+), 107 deletions(-) by this role. No new type.

## Deleted special cases

_N/A._

## Tests run

I did not run the handed-over tests on the unchanged code; their failing state is the test implementer's statement. All runs are Debug, `--no-build` after one build with 0 warnings.

- `--project analyzer`, filter RH5601, RH6004, RH6005, RH6021, RH7301, RH7302, RH7109, RH8304, RH8305, RH8307, RH5103, RH5404, RH5204, `SpacingNextToComments`, `SelfHosting`: 1558 passed, 0 failed
- `--project formatter`, filter `TabReplacement`, `PhaseColumnOwnership`, `PipelineInvariant`, `DocumentationComment`: 2182 passed, 0 failed
- `--project core`, filter `AdjacentTokenSpacing`, `DocumentationCommentUtilities`, `FormattingTextAnalysis`, `SyntaxIndentation`: 166 passed, 0 failed
- `--project architecture`: 368 passed, 0 failed
- `--project cost`, filter `ReportedTabCheck`: 5 passed, 0 failed. It ran before the RH8304 change and a rewrapped comment, neither of which it covers

## Disputed tests or scope

- No test is disputed.
- Growth: four new public members in `Reihitsu.Core` (`GetExteriorMarkers`, `IsSpacedBehind`, `GetWhitespaceRunInFront`, `GetWhitespaceRunBehind`), each used by this change; no new dependency.
- Adjacent-fix candidate, about five lines plus a test, visible in the formatter's output: `DocumentationCommentUtilities.GetContinuationExteriorMarkers` reads only markers in front of a token. The parser files a marker behind a token where an attribute value breaks at its first space, so the formatter does not align that line, against FMT-INDENT-008. Run with `scripts/format.sh` on this branch, spaces only:

  ```csharp
  class C
  {
      /// <param name="A
    /// B"
    /// /> x
      void M(int a)
      {
      }
  }
  ```

  The third marker moves to column 4; the second, in front of `B"`, stays in column 2. This run did not change that helper. Reading `GetExteriorMarkers` there would correct it. No user text is lost.

## Architecture findings

_None._ The decided finding (decision 4) is carried out.

## Follow-up candidates

- The adjacent-fix candidate above, if the lead does not take it: damages no user code (one comment line keeps a wrong column); no corpus hit in `src/`; `thoenissen/Scruffy` not searched.
