Role: implementer
Commit: d6641f9
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8310…Analyzer.cs` (new) | One action per `///` comment: walks the laid-out elements once, keeps the nested half-wrapped ones, and asks once whether the comment is left as written | RH8310-001 to RH8310-004; decision 3 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8310…CodeFixProvider.cs` (new) | Same shape as the RH8307 provider; uses `CanLayOutElement`, `LayOutElementAsync`, and `DocumentOrderFixAllProvider` unchanged | RH8310-005, RH8310-006 |
| `src/Reihitsu.Core/DocumentationCommentUtilities.cs` | `GetLaidOutElements` with its private `PushElements` and `HasCodeName` moved here from the formatter, logic unchanged | RH8310-003; decision 2 |
| `DocCommentElementNormalizer.cs`, `DocumentationCommentFormattingPhase.cs` | The moved methods are gone; the two callers use `Core` | decision 2 |
| `src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs` | `IsContentHalfWrapped`: the shape both rules judge | RH8310-001, RH8310-002 |
| `RH8307…Analyzer.cs` | Its private `ViolatesRule` is replaced by `IsContentHalfWrapped`; same reports | none (FC-015) |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs` | Texts of RH8310, compared with section 7 of the change doc: title and message "Content after opening tag of nested XML element must be on same line as closing tag", fix title "Normalize nested XML documentation element text layout" | change doc, section 7 |
| `.editorconfig`, `Reihitsu.sln` | Severity line and rule page entry | none |
| `sdd/formatter-architecture.md` | The phase's row names the shared decision `GetLaidOutElements` | none |

## Policy owners
- Which elements are laid out: `rg -n "GetLaidOutElements|HasCodeName" src` — one owner, `DocumentationCommentUtilities`; users are the formatter phase and RH8310. RH8205 keeps its own walk (decision 2).
- Content starts beside the start tag and ends below it: `rg -n "GetContentSpan|IsContentHalfWrapped" src` — `DocumentationAnalysisUtilities.IsContentHalfWrapped`, used by RH8307 and RH8310. `DocCommentElementNormalizer.NeedsLineAlignmentNormalization` is a different, wider condition of the formatter (FMT-DOC-016, FMT-DOC-009) and stays.
- Comment left as written: `rg -n "IsLeftAsWritten" src` — `DocumentationCommentUtilities.IsLeftAsWritten`, reused.

## Production diff size
 11 files changed, 257 insertions(+), 95 deletions(-). New types: the analyzer and the code fix provider.

## Deleted special cases
_N/A._

## Tests run
All in Debug. Before the change, `--project analyzer --filter "FullyQualifiedName~RH8310"` did not compile because the RH8310 types were missing, as the handover says.

| Command (`scripts/test.sh --configuration Debug`) | Result |
|---|---|
| `--project analyzer`, RH8310, RH8307, `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests` | 192 passed, 0 failed |
| `--project analyzer`, `Reihitsu.Analyzer.Test.SelfHosting`, RH8310, RH8307 (final tree) | 196 passed, 0 failed |
| `--project cost --filter "FullyQualifiedName~RH8310"` | 2 passed, 0 failed |
| `--project formatter --filter "FullyQualifiedName~Documentation"` | 2429 passed, 0 failed |
| `--project core --filter "FullyQualifiedName~DocumentationCommentUtilities"` | 107 passed, 0 failed |
| `--project architecture` | 368 passed, 0 failed |

The formatter, core, and first analyzer run came before a last edit of one XML `returns` text and of `sdd/formatter-architecture.md`; no code changed after them.

## Disputed tests or scope
- **Test gap, for the test implementer: `RH8310…AnalysisCostTests.NestedElementsAreAnalyzedInLinearTime` does not use the input it describes.** Its summary and `05-test-implementer.md` (*Size of the cost tests*) say the outermost element declares a default namespace and the nested elements are `<b>`. The committed input is `<para>` inside a plain `<remarks>`. By that handover, the inline check stops at the name `para` and never asks for the namespace, so the test would not notice an analyzer that reads all ancestors for the namespace. I did not change it. With the described input (`<b>` inside `<remarks xmlns="urn:x">`) put in temporarily and reverted, both cost tests pass with this implementation.
- **New public member:** `DocumentationCommentUtilities.GetLaidOutElements` in `Reihitsu.Core`, as decision 2 asks. No Core test calls it directly; the formatter and RH8310 tests cover it.
- **RH8307 was touched** only to share the shape check. It is still quadratic; the register candidate in `00-lead.md` stays.
- **Stale register path:** `squad/deferred/documentation-element-stack-walk-copies.md` names `DocCommentElementNormalizer.cs` for `GetLaidOutElements` and `PushElements`; they are now in `src/Reihitsu.Core/DocumentationCommentUtilities.cs`. Not edited, since the entry is the lead's.

## Architecture findings
_None._

## Follow-up candidates
_None._
