Role: implementer
Commit: c72c138 (production change; test tree as of `b5414b7`)
Verdict: tests pass

My prompt carried no intended fix or hoped-for verdict; rows 7 and 8 of *Decisions taken* are decided structure and are carried out.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/DocumentationCommentUtilities.cs` | Owner of the namespace decision (`IsInDefaultNamespace`, `IsInXmlNamespace`) and of what a `<summary>` is (`IsSummaryElement`). Inline names are compared exactly and count only outside a namespace; an overload of `IsInlineElement` takes the namespace result from a caller that already has it. `GetElementName` moved here from RH8205 | SHARED-DOC-023, FMT-DOC-008, FMT-DOC-017 |
| `src/Reihitsu.Formatter/Pipeline/DocumentationComments/Utilities/DocCommentElementNormalizer.cs` | `GetLaidOutElements` replaces `IsLaidOutElement` and `IsInsideCodeElement`: one walk from the outside to the inside that hands the default namespace down and does not enter `<code>`. The private `IsSummaryElement` is gone | FMT-DOC-008, FMT-DOC-017, FMT-DOC-018 |
| `src/Reihitsu.Formatter/Pipeline/DocumentationComments/DocumentationCommentFormattingPhase.cs` | `BuildChanges` takes the laid-out elements. `LayOutElement` (the fixes of RH8305 and RH8307) walks the whole comment and keeps the elements inside its element, so a namespace or `<code>` around the element counts | same, FMT-PIPE-032 |
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8205…Analyzer.cs` | Its private namespace test and name helpers are deleted; it calls the owner and still hands the result down | RH8205-003, SHARED-DOC-023 |
| `src/Reihitsu.Analyzer/Rules/Documentation/RH8305…Analyzer.cs` | Uses `IsSummaryElement` | RH8305-001, RH8305-002 |

RH8307 is unchanged; it follows through `IsInlineElement`.

## Policy owners
`rg` over `src/**/*.cs`, after the change:

- `"xmlns"`: only `DocumentationCommentUtilities`.
- `IsInXmlNamespace\(|IsSummaryElement\(`: defined only in `DocumentationCommentUtilities`; called by RH8205 (namespace), RH8305 (summary), and `DocCommentElementNormalizer` (both).
- `_inlineElementNames|IsInlineElement\(`: defined only in `DocumentationCommentUtilities`; called by RH8307 and `DocCommentElementNormalizer`.
- `"code"`: `DocCommentElementNormalizer.HasCodeName` (FMT-DOC-018) and `RH8205….HoldsSampleCode`, which is a different rule: it includes `c`. Also entries in the tag lists of RH8205 and `DirectDocumentationSyntaxChecker`.
- `"summary"`: also in RH8306, RH8030, RH8031, `DocumentationAnalysisUtilities`, and `XmlDocumentationElementOrderingUtilities`, which SHARED-DOC-023 does not bind (thoenissen/Reihitsu#1091).

`DocumentationCommentUtilities` stays a code owner of `formatter/documentation-comments.md` alone, because a type may be a code owner of at most one spec (`sdd/README.md`). No spec header or index row changes.

## Production diff size
5 files changed, 181 insertions(+), 91 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
Before the change, Debug: Formatter 17 failed / 71 passed, Analyzer 14 / 244, Core 2 / 74: the 33 red cases of `05-test-implementer.md`.

After it, all `--configuration Debug`:

| Command (`scripts/test.sh`) | Result |
|---|---|
| `--project formatter --filter "FullyQualifiedName~DocumentationComment\|FullyQualifiedName~DocumentationElement\|FullyQualifiedName~DocCommentElement"` | 2181 passed, 0 failed |
| `--project analyzer --filter "(FullyQualifiedName~RH8205\|FullyQualifiedName~RH8305\|FullyQualifiedName~RH8307)&TestCategory!=Cost"` | 258 passed, 0 failed |
| `--project core --filter "FullyQualifiedName~DocumentationCommentUtilitiesTests"` | 76 passed, 0 failed |
| `--project architecture` | 368 passed, 0 failed |
| `--project cost --filter "FullyQualifiedName~RH8205\|FullyQualifiedName~Documentation"`, run alone | Analyzer 32 passed, Formatter 2 passed, 0 failed |

- The skeptic's fixture with the real names put back: `scripts/format.sh` gives the skeptic's output for all five members, and `--check` finds it stable.
- Nested `<para>`, checked by adding two rows to `DeeplyNestedElementsAreReadAtLinearCost` in a throwaway worktree: ratio 0.9 outside a namespace and 0.8 inside (4000 nested in 6.2 ms and 4.9 ms). The quadratic cost in the *Follow-up candidates* of `00-lead.md` is gone for it. No committed test pins this.

## Disputed tests or scope
- No test is disputed.
- New public members of `DocumentationCommentUtilities`: `GetElementName`, `IsInDefaultNamespace`, `IsInXmlNamespace`, `IsSummaryElement`, and the second `IsInlineElement`. They have no direct test in `Reihitsu.Core.Test`; the formatter and analyzer tests cover them, except the null check of `IsSummaryElement`.
- An element named exactly `summary` still reads its ancestors for the namespace, so summaries nested in each other cost quadratic time in their depth, as before. Derived from the code, not measured apart. The existing tests call `RequiresNormalization` without a namespace argument, which is why the result is not handed down there.

## Architecture findings
_None._ The two of the skeptic (rows 7 and 8) are resolved.

## Follow-up candidates
_None._ The `register` entry for nested `<para>` in `00-lead.md` can be dropped.
