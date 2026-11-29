Role: implementer
Commit: 5e508e3
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` (its *Decisions taken*), `01-spec-author.md`, `02-skeptic.md`, `03-test-implementer.md`, the spec diff and change doc of 81353a7, the tests of 1d61757, and the six issues read through `issue_read`. Before any change, the two failing classes ran as the test implementer's handover says: `LineBreakResidueWhitespaceTests|ListElementInteriorJoinOwnershipTests` gave Failed 29, Passed 14 (13 #1517, 6 #1654, 10 #1989).

## thoenissen/Reihitsu#1517

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/TokenGapNormalizer.cs` | `PlaceTokenOnOwnLine` lost its `trimPreviousWhitespace` parameter and never rewrites the previous token's trailing trivia. `NormalizeGapBeforeOwnedTokenPreservingPreviousTrivia` is deleted, because it became identical to `NormalizeGapBeforeOwnedToken`. XML summaries and remarks now say that the whitespace stays for the cleanup phase. | FMT-BREAK-029 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs` | `CleanupTrailingWhitespaceBeforeToken` and its 10 calls are deleted, and those returns now return the node. The callers of the deleted normalizer variant now call `NormalizeGapBeforeOwnedToken`. | FMT-BREAK-029 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/BracePlacer.cs` | Its callers were renamed the same way. The stale `EnsureFirstContentOnNewLine` summary ("Also strips trailing whitespace", which the code never did) and the `NormalizeOwnedBraces` remark (now "either brace") were corrected (FC-031). | FMT-BREAK-029 |

### Policy owners
`rg -n "RemoveTrailingWhitespace\(" src/Reihitsu.Formatter/Pipeline/LineBreaks` returns these hits:
- `LineBreakTriviaUtilities` lines 227 and 384–386: the join helper `CreateJoinedTrailingTrivia` and the wrapper. A joined gap is FMT-BREAK-031's.
- `TernaryLineBreakRewriter` lines 156 and 194: both on the join path.
- `ArrayInitializerBraceLineBreakRewriter` line 118 and `ChainLineBreakRewriter` line 200: both act on leading trivia, which is whitespace that starts a line and is undecided by FMT-BREAK-029.

None of these removes whitespace in front of a line break the gap keeps. The cleanup phase (`CleanupPhase` / `EndOfLineWhitespace`) is unchanged and is now the only remover in the phase.

### Disputed tests or scope
_None._

## thoenissen/Reihitsu#1519

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakBlockRewriter.cs` | `VisitAccessorList` now reads, before the rewrite, whether the list's parent is a property or an indexer. If it is, the visit leaves the list alone, so `AccessorListLayout` (called from `PropertyLayoutLineBreakRewriter` and `DeclarationBraceLineBreakRewriter`) is the one owner. For an event list, the visit places only the tokens inside the list: the first accessor, the later accessors, and the closing brace. `VisitEventDeclaration` places only the list's opening brace, whose gap starts outside the list. So each gap of an event accessor list now has one placement; before, `NormalizeOwnedBraces` and `EnsureAccessorsStartOnSeparateLines` ran a second time from the declaration (decision 5). The class summary and both members' remarks were updated. | FMT-BREAK-024, FMT-BREAK-025, FMT-BREAK-002 |

Why I did not delete `VisitAccessorList` outright: I tried that first. Every property, indexer, and event test still passed, but the existing `ReihitsuFormatterNodeBraceTests.EventAccessorListTargetGetsItsBracesPlaced` failed. A node-level event accessor-list target has no declaration, so the list's interior must stay placeable from the list. The issue names `LineBreakBlockRewriter` as the owner of event accessor-list braces, which keeps that case.

### Policy owners
`rg -n "NormalizeOwnedBraces\(|EnsureAccessorsStartOnSeparateLines\(|VisitAccessorList|_accessorListLayout.Apply" src/Reihitsu.Formatter/Pipeline/LineBreaks` returns these hits:
- Property and indexer lists: only `AccessorListLayout.Apply` (lines 79 and 83), called from `PropertyLayoutLineBreakRewriter` line 112 and `DeclarationBraceLineBreakRewriter` line 179.
- Event lists: only `LineBreakBlockRewriter.VisitAccessorList` and `VisitEventDeclaration`, each for disjoint gaps.
- The other `NormalizeOwnedBraces` hits are member bodies and local functions, which this run does not touch.

### Disputed tests or scope
_None._

## thoenissen/Reihitsu#1654

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ListElementInteriorJoinRewriter.cs` | `IsOwnedGap` now excludes the gap behind the `=` of an equals-value clause (`previousToken` is `=` and its parent is an `EqualsValueClauseSyntax`). `LineBreakAssignmentRewriter.VisitEqualsValueClause` is the gap's one owner, whatever the value. The gap in front of a parameter's default `=` is still joined here. The class remarks now list the exclusion. | FMT-BREAK-016, FMT-BREAK-015 |

### Policy owners
`rg -n "EqualsValueClauseSyntax" src/Reihitsu.Formatter/Pipeline/LineBreaks`: `LineBreakAssignmentRewriter` (lines 196, 221, and 382, the owner) and the new exclusion in `ListElementInteriorJoinRewriter` line 183.

### Disputed tests or scope
- The exclusion covers every equals-value clause, not only a parameter's default. Inside a list element, outside an owning construct (`IsOwningConstruct` — a lambda block, for example), only a parameter's default reaches it. The owner's own reach is every equals-value clause. Lambda and primary-constructor defaults are among the test rows. No test asserts a difference.

## thoenissen/Reihitsu#862

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxNodeUtilities.cs` | New `public static bool IsAccessorWithoutBody(AccessorDeclarationSyntax)` (the single-accessor test, moved here) and `public static bool IsAutoPropertyAccessorList(AccessorListSyntax)` (`Accessors.All(IsAccessorWithoutBody)`). The second is the one owner of the accessor-list test. The caller keeps any owner restriction (the issue's first question; 02-skeptic's recommendation). | RH5047-001, RH5408-001, SHARED-ATTR-006, FMT-BREAK-024 (unchanged) |
| `src/Reihitsu.Core/ConditionalGroupUnitUtilities.cs` | `IsWithoutBody` deleted (moved, see above); summary updated | – |
| `src/Reihitsu.Core/OrderingDeclarationUtilities.cs` | Calls `SyntaxNodeUtilities.IsAccessorWithoutBody` | – |
| `src/Reihitsu.Core/AttributeTargetUtilities.cs` | `IsAttributeListOnInlineAutoPropertyAccessor` calls the owner; summary updated (FC-031) | SHARED-ATTR-006 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5047…Analyzer.cs` | The private wrapper keeps the property/indexer restriction (FC-002) and calls the owner. XML note updated, `using Reihitsu.Core` added. | RH5047-001 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5408…Analyzer.cs` | Private copy deleted; calls the owner | RH5408-001 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5408…CodeFixProvider.cs` | The inline fifth copy calls the owner (decision 6) | RH5408-001 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/LineBreakDetection.cs` | `IsAutoPropertyAccessorList` now forwards to the owner; summary updated | FMT-BREAK-024 |

### Policy owners
`rg -n "Body == null && .*ExpressionBody == null|Body != null \|\| .*ExpressionBody != null" src` returns one hit: `src/Reihitsu.Core/SyntaxNodeUtilities.cs:262`. That covers both polarities and the single-accessor form.

### Disputed tests or scope
- New public API in `Reihitsu.Core`: `SyntaxNodeUtilities.IsAccessorWithoutBody` and `SyntaxNodeUtilities.IsAutoPropertyAccessorList`. They are public because the analyzer and code-fix assemblies cannot see Core internals (02-skeptic). The moved `IsWithoutBody` has one more consumer, `OrderingDeclarationUtilities.HasBackingField` (with `Any`). I moved it so that the issue's `rg` finds exactly one implementation. Its behavior is unchanged.
- `LineBreakDetection.IsAutoPropertyAccessorList` stays as a one-line forwarder rather than being deleted. `LineBreakDetectionTests.IsAutoPropertyAccessorListReturnsTrueForAutoProperty` and `…ReturnsFalseWhenAccessorHasBody` call it, and I do not change tests. It holds no copy of the predicate.

## thoenissen/Reihitsu#1937

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/LayoutComputer.cs` | New `internal static void AlignDelimitedList<TElement>(open, close, elements, source, model)`. It is the one implementation of the FMT-INDENT-025 placement: same-line delimiters are left alone, elements start one level deeper than the opener, and the closer goes in the opener's column. | FMT-INDENT-025 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/CollectionExpressionContributor.cs`, `ListPatternContributor.cs`, `RecursivePatternContributor.cs` | Each calls `AlignDelimitedList`. Each keeps its own debug label. `RecursivePatternContributor.ContributePositionalClause` is deleted. | FMT-INDENT-025 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs` | New private `LayOutDelimitedList<TNode, TElement>`, the one implementation of FMT-BREAK-022 for the three constructs: collapse separators, multi-line check, one element per line, first content on a new line, closer on its own line. `VisitCollectionExpression`, `VisitListPattern`, and `LayOutPositionalClause` call it. The positional clause keeps its own FMT-BREAK-043 join of the type-to-`(` gap and calls the helper on the clause. | FMT-BREAK-022, FMT-BREAK-038 |

Scope follows decision 8: only the issue's three constructs. Decision 9: the closing-delimiter list was already met; no change.

### Policy owners
- `rg -n "AlignDelimitedList|LayOutDelimitedList\(" src/Reihitsu.Formatter` finds one definition each, called from the three constructs in each phase.
- `rg -n "IndentSize" src/Reihitsu.Formatter/Pipeline/Indentation/Contributors` finds no remaining element-per-line copy for these three constructs. The other hits are other constructs: property pattern clause, object initializer, switch expression, and so on.

### Disputed tests or scope
- For the spec checker: `LayoutComputer` now implements FMT-INDENT-025 for these constructs. No new type was added. Whether the indentation spec's *Code owners* row already names `LayoutComputer` is the spec author's to check (01-spec-author, *Internal choices*).

## thoenissen/Reihitsu#1989

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ListElementInteriorJoinRewriter.cs` | `IsOwnedGap` now excludes every gap that `JoinedGapUtilities.GetGap` classifies, except `JoinedGap.ParameterModifier`, which stays FMT-BREAK-015's. Those gaps belong to FMT-BREAK-041 (`ContinuationJoinRewriter`), to FMT-BREAK-022 where it starts a pattern on its own line, to FMT-BREAK-017 (combinators), or to FMT-BREAK-016 (anonymous-member and `let` `=`). This reads the existing one statement of the gap list and adds no new list. Comments updated: the class summary's `x =>⏎x + 1` example became `f:⏎(x) => x`, the remarks list the exclusion, and the parameter-list `(` comment notes the modifier case (FC-031). | FMT-BREAK-015, FMT-BREAK-041 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | Remark states it is the one owner of the FMT-BREAK-041 gaps, also inside a list element | FMT-BREAK-041 |

### Policy owners
`rg -n "JoinedGapUtilities\.GetGap\(" src` finds three callers of the one gap list: `PrecheckPhase` line 633, `ContinuationJoinRewriter` line 125, and the new exclusion in `ListElementInteriorJoinRewriter` line 175.

### Disputed tests or scope
_None._

## Whole run

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 18 files changed, 210 insertions(+), 295 deletions(-). No new type. New members:
- `SyntaxNodeUtilities.IsAccessorWithoutBody` (public);
- `SyntaxNodeUtilities.IsAutoPropertyAccessorList` (public);
- `LayoutComputer.AlignDelimitedList` (internal);
- `LineBreakInitializerRewriter.LayOutDelimitedList` (private).

Deleted members:
- `TokenGapNormalizer.NormalizeGapBeforeOwnedTokenPreservingPreviousTrivia`;
- `LineBreakInitializerRewriter.CleanupTrailingWhitespaceBeforeToken`;
- `ConditionalGroupUnitUtilities.IsWithoutBody`;
- `RH5408…Analyzer.IsAutoPropertyAccessorList`;
- `RecursivePatternContributor.ContributePositionalClause`.

The 18 files stay within the components the handovers name, plus the Core consumer `OrderingDeclarationUtilities`, which is not more than double.

### Deleted special cases
_N/A._ No shape is declared unsupported in this run.

### Tests run
All Debug, on the tree of 5e508e3:
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~LineBreakResidueWhitespaceTests"` (after #1517): Passed 21, Failed 0.
- `scripts/test.sh --configuration Debug --project formatter` (after all six): Passed 7749, Failed 0.
- `scripts/test.sh --configuration Debug --project core`: Passed 937, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 12574, Failed 0.
- `scripts/test.sh --configuration Debug --project cli`: Passed 473, Skipped 1, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 281, Failed 0.
- `scripts/format.sh` on the 18 changed source files: "Formatted 0 of 18 file(s)."
- `scripts/lane-check.sh behavior-change`: "LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change".

No test assertion, input, or expected output was changed.

### Architecture findings
_None_ beyond the six issues themselves, which each remove a second owner. The narrow change of each needed no prediction or copy of another component.

### Follow-up candidates
_None_ new. The skeptic's candidates in `00-lead.md` stand unchanged.
