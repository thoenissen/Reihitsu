Role: implementer
Commit: the commit that adds this file, on top of 2cecd94
Verdict: tests pass

All 109 failing cases of handover 05 pass, and so do the 55 others. One spec table needs a row (*Disputed tests or scope*, 1). The prompt carried no intended fix.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `Reihitsu.Core/LineEndingUtilities.cs` | `KeepsDisabledText`, the existing search for an opening, now decides the inactive directives too; `GetLineBreakTrivia` and `NormalizeLineEndings` take the answer and leave out the line breaks of inactive directives; `DetectEndOfLine` does not count them | FMT-PIPE-007, FMT-PIPE-044, FMT-EOL-002, RH5604-007 |
| `Reihitsu.Core/SyntaxTriviaUtilities.cs` | `StandsOnInactiveDirectiveLine`: the directive, or the whitespace in front of its `#` | FMT-PIPE-044 |
| `Reihitsu.Core/FormattingTextAnalysisUtilities.cs` | `GetReportedTabs` gives no tab on a kept line, which covers RH5601, its fix, and the check that withholds every other fix | RH5601-005, SHARED-FIX-015 |
| `Reihitsu.Core/SyntaxIndentationUtilities.cs` | `KeepsItsColumn` and `MovesWithWrappedCode` take the answer; an inactive region line keeps its column. `TryAppendShiftedLine` became `GetShiftedLine`, which returns the line, because an eighth parameter raises S107 | SHARED-FIX-007 |
| `Reihitsu.Formatter/Data/FormattingContext.cs`, `ReihitsuFormatter.cs` | New fact `IsRootInDocumentKeepingInactiveDirectives`, set by the two in-document entry points; `KeepsInactiveDirectives(root)`, which every phase asks: the fact, or an opening in the root | FMT-PIPE-044, *Every entry point* |
| `TabReplacementPhase`, `LineEndingNormalizationPhase`, `RegionFormattingPhase` with `RegionNamingRewriter`, `CleanupPhase`, `KeptPartLayout` with `KeptPartPlacement` | Skip the lines of inactive directives when the context keeps them | FMT-PIPE-035, FMT-PIPE-037, FMT-PIPE-044, FMT-TAB-001, FMT-TAB-002, FMT-EOL-002, FMT-REGION-006, FMT-CLEAN-011 |
| RH5602 analyzer | Reads the kept lines once per file and skips them | RH5602-005 |
| RH5604 analyzer and code fix | Pass the answer to the shared helpers | RH5604-007 |
| `ReihitsuCodeFixProviderBase` | Registers nothing for a diagnostic on a kept line; `CreateFixAllProvider` leaves such diagnostics out; the answer is cached per tree | SHARED-FIX-018, RH7301-006 |
| RH3004 and RH3005 code fixes | Pass `keepsInactiveDirectives: false`: both withhold for every directive in the code they move | none, signature only |

Three test files have changed calls only, for the new parameter (`false`); no assertion, input, or expected output changed: `LineEndingUtilitiesTests` (2 calls), `TabReplacementPhaseWholeFileTests` (3), `RegionNamingRewriterTests` (1).

## Policy owners

- The opening of a string that can span lines: `rg "_multiLineStringOpenings|KeepsDisabledText" src` — one owner, `LineEndingUtilities.KeepsDisabledText`; every use asks it.
- An inactive directive: `rg "IsInactiveDirective|IsActive" src` — owner `SyntaxTriviaUtilities.IsInactiveDirective`. Where a component already holds the directive's structure (`TabReplacementPhase`, `CleanupPhase`, `GetLineBreakTrivia`), it reads `IsActive` directly.
- The tabs RH5601 reports: `rg "GetReportedTabs" src` — one owner.
- The lines moved code keeps in their column: `rg "KeepsItsColumn" src` — one owner.
- Withheld fixes shared by all rules: `ReihitsuCodeFixProviderBase`.

## Production diff size

`git diff --shortstat -- src` before the commit: 19 files changed, 345 insertions(+), 138 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Debug, focused, after the last change:

- formatter, filter on `KeptDirectiveLine`, `LineEnding`, `Tab`, `Region`, `Cleanup`, `DisabledText`, `Directive`, `ReihitsuFormatterNode`, `KeptPart`, `PhaseColumn`: 3790 passed
- analyzer, filter on RH560x, RH730x, RH731x, RH710x, RH3004, RH3005, RH3201, RH5103, RH5404, RH7004: 4382 passed
- core: 1234 passed
- cli, `PipelineTrace`: 80 passed
- cost, `KeptDirectiveLineCost`, `ReportedTab`, `RH7004`, `SpacingAnalysis`, `Cleanup`: 19 passed, run on its own
- architecture: 368 passed

The Debug build has no warnings, and `scripts/format.sh` ran over the changed files. A first version of the RH5602 check, which looked up the trivia of every line, failed its cost test (ratio 59.6 between sizes 1000 and 8000); hence the one read per file.

## Disputed tests or scope

1. **FMT-PIPE-024 lacks the new fact.** It says the node-level entry points give the phases the facts in its table "and no other". FMT-PIPE-044 requires `FormatNodeInDocumentAsync` and `FormatNodeInDocumentWithContextAsync` to look for the opening in the whole document, and a phase sees only its root, so the answer has to be a fact. The table needs a row: whether some disabled text of the document holds an opening (a flag); `FormatNode` none, `FormatNodeInDocumentAsync` the document, `FormatNodeInDocumentWithContextAsync` the document. No output is in question.
2. Shared `Reihitsu.Core` members changed their signature (`GetLineBreakTrivia`, `NormalizeLineEndings`, `KeepsItsColumn`, `MovesWithWrappedCode`), and `StandsOnInactiveDirectiveLine` is a new public member. All callers are adapted.

## Architecture findings

_None._

## Follow-up candidates

_None._
