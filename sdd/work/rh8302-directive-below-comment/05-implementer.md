Role: implementer
Commit: d583950
Verdict: tests pass

The handed-over tests failed first as the handover says (35 failed, 48 passed). `02-skeptic.md` (*Internal choices*, 4) names two ways for the provider to take the guard. The choice below rests on the code: the base class already holds the text removal the provider had as a private copy.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineCodeFixProvider.cs` | Derives from `BlankLineSpanRemovalCodeFixProviderBase` (`removesRun: false`, so it still deletes exactly the reported span) instead of its own copy of the removal, and overrides `CanOfferFix` with `FormattingTextAnalysisUtilities.IsBlankLineRequiredForDirective`, as the RH5022 provider does | RH8302-004, SHARED-BLANK-011, SHARED-FIX-003 |

Title, equivalence key (the type name), and batch Fix All are unchanged. The base class also checks that the reported span is whitespace-only; RH8302 reports only runs of lines that `IsBlankLine` accepts by the same test (`string.IsNullOrWhiteSpace`), so the check withholds nothing new.

## Policy owners
- `rg -n "IsBlankLineRequiredForDirective" src -g '*.cs'`: one owner, `TokenGapAnalysis.IsBlankLineRequiredForDirective`, with the position-based entry `FormattingTextAnalysisUtilities.IsBlankLineRequiredForDirective`. Readers: the RH5022 provider, now the RH8302 provider, `RegionDirectiveBlankLineUtilities`, `BlankLineTokenCleanupRewriter`, `KeptDocumentationComments`. Not changed.
- `rg -l "SpanRemovalCodeFixProviderBase" src -g '*.cs'`: the removal of a reported whitespace span is owned by `WhitespaceSpanRemovalCodeFixProviderBase` and `BlankLineSpanRemovalCodeFixProviderBase`. The private copy in the RH8302 provider is gone.

## Production diff size
` 1 file changed, 12 insertions(+), 42 deletions(-)`. No new type, no new public helper.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8302|FullyQualifiedName~RH5022"`: 188 passed, 0 failed
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed
- `scripts/apply-fix.sh RH8302` on the comments of the issue, LF and CRLF: `no-fix-offered` with `#pragma` below the run, `fixed` with the declaration directly below it

## Disputed tests or scope
No test is disputed. One internal point for the lead: `sdd/specs/shared/whitespace-removal-fixes.md` says each rule that uses that spec names the requirements its fix follows. The RH8302 fix now runs on that spec's code owner, and RH8302-004 states the same deletion in its own words without naming SHARED-WS-001. The behavior agrees with both; adding the reference is optional and belongs to the spec author.

## Architecture findings
_None._

## Follow-up candidates
_None._
