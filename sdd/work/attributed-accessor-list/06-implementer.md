Role: implementer
Commit: 1a8102d
Verdict: #1552: tests pass; #2059: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the inputs named (decision 8 of `00-lead.md` is a lead decision recorded in the files, not a hint, and binds the structure). No test was changed.

## thoenissen/Reihitsu#1552

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxNodeUtilities.cs` | `IsSingleLineExcludingAttributeLists` ends the measured span at the accessor list's closing brace (the declaration's end when it has no accessor list), so the initializer and `;` do not count; summary rewritten. Name kept, so the existing Core tests stay as written | FMT-BREAK-024, SHARED-ATTR-006, SHARED-ATTR-014 |
| `src/Reihitsu.Core/AttributeTargetUtilities.cs` | Summary of `IsAttributeListOnSingleLinePropertyAccessor` states that the initializer does not count (code unchanged) | SHARED-ATTR-006 |

The one statement reaches every consumer: RH5527/RH5528/RH5530/RH5531 analyzers and fixes (through `AttributeTargetUtilities`), the formatter's layout and placement (below), and `CaptureRootConstruct` (through `StandsInOneLineProperty`).

### Policy owners
`rg -n "IsSingleLineExcludingAttributeLists|StandsInOneLineProperty|IsAttributeListOnSingleLinePropertyAccessor|IsAttributeListOnInlineAutoPropertyAccessor" src`: the only computation is `SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists`; callers are `AttributeTargetUtilities` (2), `AccessorListLayout.ApplyToAttributedAccessorList`, `AttributeTargetFormattingRewriter.StandsInOneLineProperty`, and through them RH5530/RH5531 analyzers and fixes, `TargetAttributePlacementAnalyzerBase`, `TargetAttributeListShapeAnalyzerBase`, both fix bases, `ReihitsuFormatterHelpers.CaptureRootConstruct`. No private copy.

### Disputed tests or scope
_None._

### Architecture findings
_None_ beyond the whole-run section.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2059

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AccessorListLayout.cs` | `Apply` (called by `PropertyLayoutLineBreakRewriter` and `DeclarationBraceLineBreakRewriter`) no longer decides an auto-accessor list with an attributed accessor; it leaves it as written. New public `ApplyToAttributedAccessorList` takes that decision (single-line through `}` → stays; otherwise laid out). The shared brace layout moved into private `LayOutOverSeveralLines`. Summaries and remarks rewritten | FMT-BREAK-024 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/AttributeTargetFormattingRewriter.cs` | Second constructor taking an `AccessorListLayout`. With it, the instance is the *accessor pass*: it lays out an attributed accessor list in `VisitPropertyDeclaration`/`VisitIndexerDeclaration` before the accessors are visited, then shapes and places only accessor attribute lists on that result. Without it (the existing constructor, also used by `LineBreakListRewriter`'s prediction), it formats every owner except accessors. Class summary updated | FMT-BREAK-024, FMT-BREAK-032 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/LineBreakPhase.cs` | The accessor pass is appended as the last rewriter, after `ChainLineBreakRewriter`, `TernaryLineBreakRewriter`, `SwitchCaseWhenLineBreakRewriter`, `ArrayInitializerBraceLineBreakRewriter` | FMT-BREAK-024 |

How decision 8 is met: the decision "attributed accessor list stays on the declaration's line" is now taken in one place (`AccessorListLayout.ApplyToAttributedAccessorList`), on the input tree of the phase's last rewriter, i.e. after every head join of the phase (FMT-BREAK-011/-027/-056/-058, FMT-BREAK-019/-061). It recognizes no wrap and predicts no rewriter: it reads the lines the earlier rewriters produced. The accessor placement and shape then run in the same pass on the layout's result, so `StandsInOneLineProperty` reads the same lines the layout decided on (no "neither single-line nor laid out" list, FC-012/FC-010). The non-accessor placement (including the FMT-BREAK-027 parameter-attribute join) stays where it was.

### Policy owners
`rg -n "AccessorListLayout|HasAttributedAccessor" src`: `AccessorListLayout` is constructed once in `LineBreakPhase.CreateRewriters` and shared by `PropertyLayoutLineBreakRewriter`, `DeclarationBraceLineBreakRewriter`, and now the accessor pass. `HasAttributedAccessor` other users: RH5408 analyzer and `PrecheckPhase.AccessorListGap` (FMT-UNSUP-025), unchanged. The remarks in `LineBreakDetection.ShouldNormalizeAccessorListBraces` and `LineBreakBlockRewriter.VisitAccessorList` ("`AccessorListLayout` decides whether … collapses, stays as written, or is laid out") stay true of the class.

### Disputed tests or scope
_None._ Scope notes for the lead: one new public member (`AccessorListLayout.ApplyToAttributedAccessorList`) and one new constructor overload on an internal rewriter; no new type. The `LineBreakListRewriter` prediction instance (`_attributeFormatter`) now skips accessor owners; a list element (argument, parameter, attribute argument) cannot contain an accessor, so its prediction is unchanged.

### Architecture findings
_None_ beyond the whole-run section.

### Follow-up candidates
_None._

## Whole run

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 5 files changed, 128 insertions(+), 43 deletions(-). Of these, 48 added and 18 removed lines are code (non-blank, non-comment); the rest is XML documentation. No new type. Escalation 9 threshold (~100 production lines, new type) not reached.

### Deleted special cases
_N/A._ No shape declared unsupported.

### Tests run
Debug, all with the timing log:
- `scripts/build.sh --configuration Debug`: 0 errors, 0 warnings (after moving the private instance method behind the private statics for RH7103).
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~AttributedAccessorListInitializerTests|FullyQualifiedName~AutoAccessorListLayoutTests|FullyQualifiedName~AttributeListStructuralFinalOutputTests.AccessorExampleOfTheRequirement|FullyQualifiedName~AttributedAccessorListJoinedDeclarationTests"`: Passed 60, Failed 0.
- `scripts/test.sh --configuration Debug --project formatter`: Passed 10312, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 16741, Failed 0 (includes the RH5527/28/30/31 and RH5111 tests of 05-test-implementer.md).
- `scripts/test.sh --configuration Debug --project core`: Passed 1007, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 302, Failed 0.
- `scripts/test.sh --configuration Debug --project cli`: Passed 509, Skipped 1, Failed 0.
- `scripts/format.sh` over the 5 changed source files: formatted 0 of 5.

### Disputed tests or scope
_None._

### Architecture findings
_None open._ The finding of 03-skeptic.md (*Whole run*) is resolved as decision 8 asks: one owner of the decision, taken after the head joins, no prediction (see #2059 *Changes*). Cost note for the auditor (FC-046): the accessor pass is one additional rewriter visit of the tree per line-break phase run; its work per node is the existing attribute-list check, plus a line-span check for each property/indexer with an attributed auto-accessor list.

### Follow-up candidates
_None._
