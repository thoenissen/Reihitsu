Role: implementer
Commit: the commit that adds this file, on top of 80ae02b
Verdict: tests pass

Repair round 1, findings 1 to 3 of handover 10 and decision 12. The prompt named the audit's suggested changes as suggestions only; the repair is derived from the specs. All failing cases of handover 12 pass.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `ReihitsuCodeFixProviderBase.cs` | `ChangesKeptDirectiveAsync` compares, in every changed document that keeps its inactive directives, their lines with those of the result, each line with the one in its place, indentation and line break included. It reads the solution after the code action's own processing, because the renamer's result still holds the lines as written (handover 12). `MayChangeKeptLineAsync` and `ChangesKeptLineAsync` add the comment lines of SHARED-FIX-017 for the casing Fix All. `KeepsInactiveDirectives` is the cached answer per tree, extracted from existing code | SHARED-FIX-018 |
| `CasingCodeFixProviderBase{T}.cs` | The rename registers only when its result changes no kept line; a Fix All candidate whose own rename changes one is withheld and still blocks its group; each rename of the Fix All is checked again on the solution the earlier ones gave. The registered action returns the rename that registration already computed, so `ApplyCodeFixAsync` is gone | SHARED-FIX-018, SHARED-CASING-010 |
| `RH2001…CodeFixProvider.cs` | The same check on the fix's whole result; the fix is applied for it only when a document that declares a part of the type keeps such lines. Its Fix All registers each fix again and so needs no change | SHARED-FIX-018 |
| `KeptParts.cs`, `KeptPart.cs`, `KeptLinesAbove.cs` | The kept values of a trivia gain the flag whether it is an inactive directive. A directive that is put back is parsed behind the directives it needs: an excluded branch when it was inactive, an open region or branch for `#endregion`, `#elif`, `#else`, and `#endif`, which the parser otherwise reads as misplaced. The latter repairs decision 12, for active and inactive `#endregion` lines | FMT-PIPE-035, FMT-PIPE-037, FMT-PIPE-044, FMT-PIPE-024 |
| `FormattingTextAnalysisUtilities.cs`, RH5601 analyzer and code fix | `GetReportedTabs` takes the document's answer as a `Lazy<bool>`; the code fix passes the cached one | RH5601-005 |

## Policy owners

- The lines a document keeps: `rg "KeepsDisabledText" src` — one search, `LineEndingUtilities.KeepsDisabledText`; the code fixes read it through `ReihitsuCodeFixProviderBase.KeepsInactiveDirectives`.
- An inactive directive: `rg "IsInactiveDirective" src` — `SyntaxTriviaUtilities.IsInactiveDirective`.
- Renames: `rg "Renamer\." src` — two callers, the casing base and RH2001; both ask the new check.
- Kept trivia put back: `rg "FromValues\(" src` — one owner, `KeptParts.FromValues`.
- Reported tabs: `rg "GetReportedTabs\(" src` — one owner.

## Production diff size

Round: 9 files changed, 287 insertions(+), 103 deletions(-); part of it moves two methods of the base below the more accessible ones. Run against `origin/main`: 26 files changed, 628 insertions(+), 237 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Debug, focused; the build has no warnings, and `scripts/format.sh` changes none of the files:

- analyzer, `Test.Naming`, `Test.Shared`, RH2001, RH5601: 1849 passed
- analyzer, the rules on the layout-only mode (RH3005, RH5101 to RH5111, RH530x, RH5403, RH5404, RH5417) and RH3004, RH3201, RH560x, RH730x, RH7310: 6800 passed
- formatter, filter on `KeptDirectiveLine`, `LayoutOnlyMode`, `ReihitsuFormatterNode`, `DetachedRoot`, `DisabledText`, `Directive`, `Tab`, `Pipeline`: 3777 passed
- core, `FormattingTextAnalysis`, `LineEnding`: 41 passed
- architecture: 368 passed
- cost, `KeptDirectiveLineCost`, `ReportedTab`, RH5601, casing and naming rules, run on its own: 16 passed

`ReihitsuCodeFixProviderBase` is the base of every provider. Not run: the rules outside the filters above, whose registration path is unchanged apart from the extracted helpers; the validator's default run covers them.

## Disputed tests or scope

1. `GetReportedTabs`, a public member of `Reihitsu.Core`, has a new parameter; its three callers are adapted.
2. The casing Fix All now reads every document of the solution once, to find whether one keeps such lines, also for the scope document. In a solution with such a document, it applies each rename once more on the starting solution. A single fix has neither cost: it looks only at the documents its rename changes. Neither was measured.

## Architecture findings

_None._

## Follow-up candidates

_None._
