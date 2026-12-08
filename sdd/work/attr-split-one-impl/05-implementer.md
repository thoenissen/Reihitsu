Role: implementer
Commit: 11ac2f8 (the head I worked on; the production change and this handover are committed on top of it)
Verdict: tests pass

The prompt carried no intended fix and no suspected cause. The shape of the change comes from the maintainer's answer C to escalation 4 and from decisions 2 and 4 in `00-lead.md`.

Step 1 does not apply as written. No handed-over test fails on this head, because the run changes no visible output (`04-test-implementer.md`, `01-test-implementer.md`). I ran them before the change and after it, and they passed both times.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/AttributeTargetUtilities.cs` | New public `CreateSplitAttributeLists(AttributeListSyntax attributeList, SyntaxTriviaList separator, bool keepsTriviaAroundTheAttributes)`. It is the one construction of what each created list holds. The original `[` keeps its leading trivia and the original `]` keeps its trailing trivia. Every list gets the specifier without its leading trivia. The trivia behind `[` and the commas with their trivia go. The separator goes up to and including its first line break behind each created `]`, and the rest goes in front of each created `[`. With `keepsTriviaAroundTheAttributes`, three pieces of trivia stay inside the lists: the first attribute's leading trivia behind a specifier, the last attribute's trailing trivia, and the last `]`'s leading trivia. That is the formatter's choice. Without the flag, a list holds only the specifier and the attribute. That is the code fix's choice. | SHARED-ATTR-017, FMT-STRUCT-028 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Utilities/AttributeListShapeUtilities.cs` | `BuildSplitAttributeLists` calls the Core construction with an empty separator and `keepsTriviaAroundTheAttributes: true`. The private `CreateSplitAttributeList` is deleted. `SplitAttributeLists` and `CanSplit` (which lists split) are unchanged, per decision 2. | FMT-STRUCT-028 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributeListShapeCodeFixProviderBase.cs` | `ApplySplitCodeFixAsync` no longer replaces text with `[{target}{attribute}]`. It builds the separator as trivia (the document's line ending, plus the copied line indentation when there is any), calls the Core construction with `keepsTriviaAroundTheAttributes: false`, and replaces only the reported list with `root.ReplaceNode(attributeList, createdLists)`. The withholdings are unchanged (SHARED-ATTR-019/022/023, the inline auto-property accessor). | SHARED-ATTR-017, SHARED-FIX-008 |

I rewrote the XML summaries of all three changed methods to describe the new code (FC-031).

Output equivalence for the code fix: the old text replacement kept the specifier's leading trivia (`ToFullString`) and the first attribute's leading trivia behind a specifier. The new construction drops both. Both are empty on every input where the fix is offered: a line break there is withheld by SHARED-ATTR-023, and a comment or directive is withheld by SHARED-ATTR-019. The clarified SHARED-ATTR-017 sentence also states the dropped form ("from the target name", "from its first token").

## Policy owners
- `rg -n "SingletonSeparatedList\(attribute|CreateSplitAttributeLists|\[\{target" src` now finds one construction only, `AttributeTargetUtilities.CreateSplitAttributeLists`, and its two callers: the formatter's `BuildSplitAttributeLists` and the code fix's `ApplySplitCodeFixAsync`. Before the change it found two: the code fix's interpolation and the formatter's `CreateSplitAttributeList`.
- The interior check stays with its one owner, `SyntaxNodeUtilities.InteriorContainsCommentOrDirective`.
- `AttributeTargetUtilities` is already named under *Code owners* of `sdd/specs/shared/attribute-targets.md`, so no new type and no spec-index change.
- `sdd/formatter-architecture.md` names `AttributeListShapeUtilities.SplitAttributeLists`, which still exists. No change is needed there.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` before this commit: empty (earlier commits touched only tests and docs). This change: `3 files changed, 90 insertions(+), 61 deletions(-)`. No new type. One new public member in `Reihitsu.Core` with two consumers (see *Disputed tests or scope*).

## Deleted special cases
_N/A._ No shape is declared unsupported (escalation 10, answer C1).

## Tests run
Build: `scripts/build.sh --configuration Debug`: `0 Warning(s)`, `0 Error(s)`.
Formatting: `scripts/format.sh` on the three changed files: `Formatted 0 of 3 file(s).`

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~AttributeListsMustFollowShapeRules"
#   Passed! - Failed: 0, Passed: 420
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Attribute"
#   Passed! - Failed: 0, Passed: 408
scripts/test.sh --configuration Debug --project analyzer
#   Passed! - Failed: 0, Passed: 14019
scripts/test.sh --configuration Debug --project formatter
#   Passed! - Failed: 0, Passed: 9095
scripts/test.sh --configuration Debug --project core
#   Passed! - Failed: 0, Passed: 1003
scripts/test.sh --configuration Debug --project architecture
#   Passed! - Failed: 0, Passed: 282
scripts/test.sh --configuration Debug --project cli
#   Passed! - Failed: 0, Passed: 482, Skipped: 1 (a skip already present in the project, not touched by this change)
```

The focused analyzer run covers every handed-over test in the RH5514 and RH5506 classes, plus the other RH55xx shape-rule classes. The focused formatter run covers `AttributeListStructuralFinalOutputTests` and the other attribute test classes.

## Disputed tests or scope
- **New public member in `Reihitsu.Core` with two consumers.** `AttributeTargetUtilities.CreateSplitAttributeLists` is the shared helper that decision 4 places next to `MergeAttributeListGroup`. I report it here because `findings.md`, *Scope*, lists a new public member. It is within the decision.
- **The member takes a `bool` that selects the trivia mode.** The two callers deliberately differ on trivia in front of `]` and around the attributes (`02-skeptic.md`, *Internal choices* 2). An alternative is an enum next to `AttributeListMergeSeparators`, but that would be a new type. The lead decides.
- **No direct `Reihitsu.Core.Test` test for the new member.** It is covered through both callers by the handed-over tests.

## Architecture findings
_None._ This change resolves the finding the skeptic recorded (FC-015, `02-skeptic.md`). Which lists split stays with each caller, per decision 2.

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
