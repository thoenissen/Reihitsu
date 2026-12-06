Role: implementer
Commit: d8cd350 (base); the commit that holds this handover holds the change
Verdict: #2115: tests pass; #2119: test disputed (2 code-fix tests, see *Disputed tests or scope*)

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from the handovers, the accepted change doc, and the spec diff.

## thoenissen/Reihitsu#2115

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/VerbatimIdentifierKeywordSpacingRule.cs` (new) | New `ISpacingRule` with a token-kind check: `SyntaxFacts.IsKeywordKind(left.Kind())`, `right` is an `IdentifierToken`, and `right.IsVerbatimIdentifier()` give 1. Everything else gives `null`. | FMT-SPACE-031 |
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Utilities/SpacingPolicy.cs` | Rule added at the end of `_rules`, after `QueryKeywordSpacingRule`. The `<summary>` of the order is extended. | FMT-SPACE-002, FMT-SPACE-031 |
| `sdd/specs/formatter/horizontal-spacing.md`, `sdd/specs/README.md` | `VerbatimIdentifierKeywordSpacingRule` added to `Code owners` and to the spec index row. Only the owner list changed. | (metadata; see *Disputed tests or scope*) |

The `var` of a `var` pattern is a `VarKeyword` token and is covered by the kind check. The `var` of a declaration is an `IdentifierToken` and stays FMT-SPACE-021's.

## thoenissen/Reihitsu#2119

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/CheckedOperatorSpacingRule.cs` (new) | New `ISpacingRule`: `left` is the `CheckedKeyword` of its parent `OperatorDeclarationSyntax` or `ConversionOperatorDeclarationSyntax` (checked by identity against `.CheckedKeyword`) gives 1, whatever `right` is. Otherwise it gives `null`. | FMT-SPACE-032 |
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Utilities/SpacingPolicy.cs` | Rule added last, after `VerbatimIdentifierKeywordSpacingRule`, as FMT-SPACE-002's order states. | FMT-SPACE-002, FMT-SPACE-032 |
| `sdd/specs/formatter/horizontal-spacing.md`, `sdd/specs/README.md` | `CheckedOperatorSpacingRule` added to `Code owners` and the index row. | (metadata) |

## Policy owners

- `rg -n "StartsWith\(\"@\"|StartsWith\('@'|IsVerbatimIdentifier|IsKeywordKind|CheckedKeyword" src` found:
  - `JoinedGapUtilities.cs:182`, which classifies `operator`/`checked` of an operator head as the joined gap `DeclarationHeadKeyword`. That owner decides whether the line-break phase joins the gap (FMT-BREAK-057), not how many spaces it gets, so it is not a spacing owner. No spacing rule used it for `checked`.
  - `PlaygroundHighlighter.cs:383`, which is highlighting only.
  - `RH3001…CodeFixProvider.cs:157`, which checks a token before RH3001's own rewrite and is unrelated.
  - No private copy of either spacing decision existed.
- Spacing policy has one owner, `SpacingPolicy`, through its `ISpacingRule` list. Both decisions are new rules in it, so there is no parallel path.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 3 files changed, 69 insertions(+), 2 deletions(-). New types: `VerbatimIdentifierKeywordSpacingRule` and `CheckedOperatorSpacingRule`, both `internal sealed`, one per requirement, like the existing rules.

## Deleted special cases

_N/A._

## Tests run

All in Debug.

- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~VerbatimIdentifierKeywordSpacingTests|FullyQualifiedName~CheckedOperatorSpacingTests|FullyQualifiedName~ConstraintClauseWhereJoinTests|FullyQualifiedName~DeclarationHeadKeywordJoinTests"`. Before the change: `Failed: 42, Passed: 54`, as the test handover says. After: `Passed! - Failed: 0, Passed: 96`.
- `scripts/test.sh --configuration Debug --project formatter`: `Passed! - Failed: 0, Passed: 8837`.
- `scripts/test.sh --configuration Debug --project analyzer --filter "…VerifyFixSpacesTheWhereInFrontOfAVerbatimTypeParameter|…VerifyFixSpacesTheCheckedOfTheOperatorHead|…VerifyFixSpacesTheCheckedInFrontOfATupleType"`: `Failed: 2, Passed: 1`. RH5110 passes; RH3205 and RH3206 fail, and both are disputed below.
- `scripts/test.sh --configuration Debug --project analyzer`: `Failed: 2, Passed: 13908`. The 2 are the disputed tests.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 282`, including `EveryCodeOwnerNamesAnExistingType`.
- `scripts/test.sh --configuration Debug --project cli`: `Passed! - Failed: 0, Passed: 482, Skipped: 1`.
- `scripts/build.sh` (Release): `Build succeeded.`, no warnings in the output.

## Disputed tests or scope

### Disputed tests (#2119): the RH3205 and RH3206 fix tests contradict SHARED-BODY-003

- **The tests.**
  - `RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests.VerifyFixSpacesTheCheckedOfTheOperatorHead` expects `public static C operator checked+(C a, C b) => a;` to become `public static C operator checked +(C a, C b)` with a block body.
  - `RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzerTests.VerifyFixSpacesTheCheckedInFrontOfATupleType` expects `explicit operator checked(int, int)(C c) => default;` to become `explicit operator checked (int, int)(C c)`.
- **What they get.** The block body as expected, with the head kept as written: `operator checked+(C a, C b)` and `operator checked(int, int)(C c)`.
- **What the spec says.** SHARED-BODY-003 (`sdd/specs/shared/expression-body-conversion.md`, line 157):
  - "The rest of the member MUST stay as written (SHARED-FIX-006): everything in front of `=>`, such as … its modifiers, its signature, … with the whitespace and comments between their tokens."
  - "The fix does not format the member, as formatting the whole document would."
- **What the code does.** `ExpressionBodyCodeFixUtilities.ReplaceBodyAsync` implements this. It takes only the body and the gap in front of it from the formatter's result. The signature tokens stay those of the member as written.
- **Where the claim comes from.** The change doc's *Code fixes* section, lines 362–363, states that RH3205/RH3206 give the spaced head. The same is in `02-spec-author.md` lines 91–92 and `03-skeptic.md` row 9. The change doc also says "Every other fix that formats a member … the expression-body fixes among them — writes the space in the same way." That is false for the expression-body fixes, by SHARED-BODY-003.
- **Why I did not make them pass.** Making the tests pass would mean the fix formats the signature. That breaks SHARED-BODY-003 and its own spec's examples, so I did not change the fix.
- **Options for the lead.**
  - (a) The fix keeps the head as written, per SHARED-BODY-003. The two tests are corrected to expect `checked+` / `checked(int, int)`, or dropped. The change doc's RH3205/RH3206 bullets and the sentence about the expression-body fixes are corrected.
  - (b) Change SHARED-BODY-003 so that the fix spaces the head. This is a fix-output change outside the run's issues, and the maintainer would have to decide it.
- **RH5110.** Its test (`VerifyFixSpacesTheWhereInFrontOfAVerbatimTypeParameter`) passes. That fix formats the declaration through the formatter.

### Scope: spec `Code owners` edit

`02-spec-author.md`, *Internal choices*, notes that a new rule type has to be added to `Code owners` and to `sdd/specs/README.md`. I added the two type names to both lists and changed nothing else in either file. The lead may route this edit to the spec author instead if the spec files have to stay the spec author's.

## Architecture findings

_None._

## Follow-up candidates

_None._
