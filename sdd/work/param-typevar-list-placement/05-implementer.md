Role: implementer
Commit: e1918f6
Verdict: #1557: test disputed (every handed-over test passes except 9 formatter tests and 2 analyzer tests whose expected values are defective, below); #1131: nothing to implement (spec references only)

The prompt carried no intended fix, suspected cause, or hoped-for verdict; the maintainer statements quoted as background agree with answers 1A–4A in `00-lead.md`. The change was derived from the change doc, the spec diff, and the test handover.

## thoenissen/Reihitsu#1557

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/AttributeTargetUtilities.cs` | `TryResolveLayoutTarget`: a list whose specifier resolves to the parameter or type-parameter target now resolves a layout target only when the list is attached to a `ParameterSyntax` or `TypeParameterSyntax`; on any other node it returns `false`. Summary rewritten | FMT-BREAK-027, FMT-BREAK-032, FMT-STRUCT-028, FMT-STRUCT-029, SHARED-ATTR-028, RH5523-001, RH5524-001, RH5529-001 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AttributeTargetFormattingShared.cs` | Summary of `UsesParameterLayout` only (body unchanged; it follows the new layout target: owner decides) | FC-031 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Utilities/AttributeListShapeUtilities.cs` | Summary of `UsesMergedListShape` only | FC-031 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/AttributeListSplitTransform.cs`, `AttributeListMergeTransform.cs` | Class summaries only (no longer "a `param:`/`typevar:` list on any owner") | FC-031 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/AttributeTargetFormattingRewriter.cs` | Summary of `ShapeAccessorAttributeLists` only | FC-031 |

How the one change reaches every surface: `TryResolveLayoutTarget` is the single owner of "which target's layout rules govern a list". The formatter's `UsesParameterLayout` (placement mode, list-shape mode, and through `UsesMergedListShape` the structural split/merge and the multi-line accessor shaping) falls back to `Parent is ParameterSyntax or TypeParameterSyntax` when no layout target resolves, so a `param:`/`typevar:` list on a declaration now gets `SeparateLine`/`SplitLists`, like a `return:` list. The analyzer bases (`TargetAttributePlacementAnalyzerBase`, `TargetAttributeListShapeAnalyzerBase`) and code-fix bases (`TargetAttributePlacementCodeFixProviderBase`, `TargetAttributeListShapeCodeFixProviderBase`) return early when no layout target resolves, so no attribute-target rule checks such a list (SHARED-ATTR-028), RH5530/RH5531 included. The single-line accessor merge (FMT-BREAK-032, `keepAccessorListsSingleLine`) and `HaveSameTarget` use `TryResolveTarget`, which is unchanged, so `int P { get; [param: A] [param: B] set; }` still merges. Lambda lists are decided by `IsLambdaAttributeList` before the layout target in both the formatter and the analyzer base, so they are unchanged. Crossed specifiers on a parameter or type parameter still resolve (decision 12).

### Policy owners

- `rg -n "TryResolveLayoutTarget" src` — the one owner `AttributeTargetUtilities.TryResolveLayoutTarget`; consumers: `AttributeTargetFormattingShared.UsesParameterLayout`, `TargetAttributePlacementAnalyzerBase`, `TargetAttributeListShapeAnalyzerBase`, `TargetAttributePlacementCodeFixProviderBase`, `TargetAttributeListShapeCodeFixProviderBase`, and doc references in `AttributeTargetRuleAnalyzerBase`. No private copy.
- `rg -n "is ParameterSyntax or TypeParameterSyntax|ParameterSyntax => AttributeTargets|IsLambdaAttributeList\(" src` — `AttributeTargetUtilities` (the layout target, the implicit target, the lambda test), `AttributeTargetFormattingShared.UsesParameterLayout` (fallback for an unrecognized specifier on a parameter, pre-existing), `AttributeTargetRuleAnalyzerBase.IsAttributeListInScope` (lambda exemption, pre-existing). No new copy.

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 6 files changed, 18 insertions(+), 12 deletions(-). Production logic: one line in `TryResolveLayoutTarget` (`return true;` → `return attributeList.Parent is ParameterSyntax or TypeParameterSyntax;`); the rest is XML documentation. No new type, no new public member.

### Deleted special cases

_N/A._ (no shape is declared unsupported). The special case this run removes — a `param:`/`typevar:` specifier giving the parameter layout on every owner — was a single branch, now narrowed to its owner.

### Tests run

- Focused formatter filter of `04-test-implementer.md`: `Failed: 9, Passed: 163, Total: 172` — the 9 are the disputed tests below.
- Focused analyzer filter of `04-test-implementer.md`: `Failed: 4, Passed: 499, Total: 503` — the 4 are the 2 disputed tests below × LF/CRLF.
- Full Debug runs (`--no-build` after a Debug build, 0 warnings):
  - formatter: `Failed: 9, Passed: 10400, Total: 10409` (same 9).
  - analyzer: `Failed: 4, Passed: 16862, Total: 16866` (same 4).
  - core: `Passed: 1007`.
  - architecture: `Passed: 302`.
- `scripts/format.sh` on the 6 changed files: 0 of 6 changed.
- One background run (build + formatter + analyzer + core + architecture in one command) was stopped by its 10-minute limit after the formatter run; analyzer, core, and architecture were re-run in a second command, whose results are above. The stopped run may have left an incomplete line in `timing.log`.

### Disputed tests or scope

**1. Formatter: 9 expected values indent the line behind the list by one space too few.** File `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AttributedAccessorListInsideJoinTests.cs`, tests `LineBreakBehindAParamListOfTheSetterLaysTheListOut`, `LineBreakBetweenTwoParamListsOfTheSetterLaysTheListOut`, `LineBreakBehindTwoParamListsOfTheSetterLaysTheListOut`, `LineBreakBehindAParamListNextToAnotherAttributedAccessorLaysTheListOut`, `LineBreakBehindAParamListLaysTheListOutInFrontOfAnInitializer`, `LineBreakBehindAParamListOfAnIndexerSetterLaysTheListOut`, `LineBreakBehindAParamListOfAnInitAccessorLaysTheListOut`, `LineBreakBehindATypevarListOfTheSetterLaysTheListOut`, `LineBreakBehindAParamListOfTheGetterLaysTheListOut`.
- What they assert: each line behind the first accessor list in the layout — the accessor keyword (`set;`, `init;`, `get;`) and, where there are two lists, the second `[param: B]` — at 7 spaces, while the first list is at 8. Example: expected `"...        get;\n        [param: A]\n       set;\n    }\n}"`, actual `"...        get;\n        [param: A]\n        set;\n    }\n}"`. The only difference in all 9 is that one missing space.
- What the spec says: FMT-BREAK-024's new example and FMT-BREAK-032's example put `[param: A]⏎set;` (and `[param: A]⏎[param: B]⏎set;`) at the accessor's indentation, so the list and the accessor share a column, as every other accessor list does (the indentation phase is unchanged). The tests' own `[param: A]` line, and `get;`, sit at 8 spaces.
- Why they disagree: the raw-string literal lines behind the list are written one column left of the others. On unchanged code these tests failed on the placement anyway, so the column was never checked.

**2. Analyzer: two tests assert two fixes from one fix application.** `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyParamListOfAClassStaysWhereItStandsAfterTheFix` and `RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests.VerifyParamListOfAMethodStaysWhereItStandsAfterTheFix`, both LF and CRLF.
- What they assert: they mark two diagnostics (`D`/`E`, or `M`/`N`) and call `VerifyCodeFixWithEndOfLine`. That helper's last step, `ApplyCodeFixAsync(plainSource)`, applies the fix to the first diagnostic only and expects the text with both fixed.
- What happens: the markup verification (`Verify`, the full fix loop) passes. The failing assertion is the single application: `D`/`M` is fixed, and `E`/`N` stays `class E { int x; }` / `void N() { return; }`, because no fix ran on it.
- What the spec says: the change doc section 5 output, `[param: A, B] [param: A] class E⏎{⏎    int x;⏎}`. `scripts/apply-fix.sh RH5404` produces it for `E` alone and for `D` and `E` together (2 iterations), LF and CRLF.
- Why they disagree: the helper. The base names `VerifyEachCodeFixWithEndOfLine` for a source that marks several diagnostics. The expected texts themselves match the spec.

No scope growth.

### Architecture findings

_None._

### Follow-up candidates

_None_ beyond those in `00-lead.md`.

## thoenissen/Reihitsu#1131

Nothing to implement: the issue changes only spec `Uses` references, which the architecture run checks (302 passed).

## Whole run

- Debug build: succeeded, 0 warnings, 0 errors.
- Test results: see #1557 *Tests run* (formatter, analyzer, core, architecture).
