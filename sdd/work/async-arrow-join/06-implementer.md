Role: implementer
Commit: 5f8a90f
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict; there was nothing to ignore.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/PropertyLayoutLineBreakRewriter.cs` | New visits for methods, local functions, constructors, finalizers, operators, and conversion operators with an expression body. `CollapseExpressionBody` (both gaps joined) is kept under its name and signature, which `PropertyLayoutLineBreakRewriterTests` reaches by reflection; its second half is now `JoinExpressionToArrowLine`. New `LayOutExpressionBodyArrow` and `StartArrowOnOwnLine`: behind a constraint clause (method, local function) or a constructor initializer, the gap in front of the `=>` is made exactly one line break — left alone when it already holds one, otherwise joined first when it holds several (blank line) and then given a line break — and the expression joins the arrow. The decision is a cheap node-kind check (`ConstraintClauses.Count > 0`, `Initializer != null`), because the clause or initializer always ends the head directly in front of the `=>`. The constructor takes the end-of-line string, and the class summary names every member kind | FMT-BREAK-026 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/LineBreakPhase.cs` | Passes `context.EndOfLine` to the rewriter | FMT-BREAK-026 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider.cs` | `GetParts`: for a method or local function with an expression body, the part behind the last clause starts behind the `=>`, so the arrow is one of the target's own tokens and the formatter lays out both gaps at it | RH5110-003 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Utilities/ExpressionBodiedTransformUtilities.cs` | `RequiresExpressionBodyPreservation` also keeps the expression body when its expression, not the whole arrow clause, is the outermost node of a kept part. Without this the RH5110 fix turned every kept expression body into a block body, because the arrow clause was no longer inside the part | RH5110-003 (FMT-PIPE-035: a part keeps its code) |

The indentation of an arrow that starts a line, one level deeper than the member, needed no change (FMT-INDENT-034 already places it, as `LaidOutArrowsOfKeptMembersStay` shows). For the lead's open output question (RH5110, a lone `=>` followed by a multi-line expression), the code gives what the tests expect: `2);` keeps its offset to `Foo`, so it lands in column 15. That comes from the generic kept-part shift with the expression as the part's first token. Offset to the `=>` (column 12) would need a different part boundary.

## Policy owners
- Member-arrow layout: `rg -n "ArrowToken" src --glob '*.cs' -l` lists the structural transforms (conversion to a block), the precheck (FMT-UNSUP-012/013), the RH5401/RH5419/RH5040 analyzers, `ExpressionBodyRewriteUtilities`, the expression-body code fixes, and `PropertyLayoutLineBreakRewriter`. Only `PropertyLayoutLineBreakRewriter` lays out the line breaks at an arrow. No other line-break rewriter writes or joins a gap at a member's `=>`, so I added no copy.
- Kept expression bodies: `rg -n "KeptParts.IsKeptNode\(" src --glob '*.cs'` finds `ExpressionBodiedTransformUtilities.RequiresExpressionBodyPreservation` (the one owner, which every expression-bodied transform consults), the attribute-list and field-split transforms, and `KeptPartSkippingRewriter`. I extended the one owner.
- Line break in front of a token: `LineBreakTriviaUtilities.MoveTokenToNewLine` / `CollapseTokenToSameLine` are reused, with no new trivia helper.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 4 files changed, 220 insertions(+), 20 deletions(-). No new type. No new public member: the rewriter's constructor is internal.

## Deleted special cases
_N/A._ Nothing is declared unsupported (answer 5A).

## Tests run
- `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=… scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.MemberArrowJoinTests"` gives `Passed! - Failed: 0, Passed: 31` (before the change: 29 failed, 2 passed).
- `… scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"` gives `Passed! - Failed: 0, Passed: 302` (before: 13 failed).
- Formatter neighbours: 150 test classes whose fixtures hold a `=>` at a line edge or that touch expression bodies, kept parts, the layout-only mode, or `FormatNodeInDocument`. Among them are `PropertyLayoutLineBreakRewriterTests`, `AccessorArrowJoinTests`, `AsyncUnknownTaskTypeExpressionBodyTests`, `ExpressionBodied*`, `ReihitsuFormatterLayoutOnlyMode*`, `ConstructorInitializerColonJoinTests`, `NonVerbatimInterpolationLineBreakTests`, `Unsupported*`, and `IdempotencyTests`. Result: `Passed! - Failed: 0, Passed: 6374`.
- Analyzer neighbours, `FullyQualifiedName~` for RH5110, RH3202, RH3203, RH3205–RH3208, RH5401, RH5419, RH5404, RH5417, RH5403, RH5111, RH5303, and RH5040: `Passed! - Failed: 0, Passed: 2290`.
- `scripts/test.sh --configuration Debug --project cli` gives `Passed! - Failed: 0, Passed: 639, Skipped: 1`.
- `scripts/test.sh --project architecture` gives `Passed! - Failed: 0, Passed: 331`.
- `scripts/build.sh` (Release) gives 0 warnings and 0 errors. `scripts/format.sh` on the four files formatted 0 of them.

## Disputed tests or scope
- **Shared helper widened.** `ExpressionBodiedTransformUtilities.RequiresExpressionBodyPreservation` is shared by every expression-bodied structural transform. It now also keeps a body whose expression alone, without the arrow, is a kept part. Today only the RH5110 fix passes such a part. `rg` found no other code-fix `GetParts` that splits an arrow clause, and the analyzer neighbours above pass. A future fix whose part starts at an expression's first token would now keep that expression body instead of converting it. That matches FMT-PIPE-035 (a part keeps its code), but the lead may want the spec checker to confirm that FMT-PIPE-035 or FMT-STRUCT-004/005 cover this wording.
- **Type name.** `PropertyLayoutLineBreakRewriter` now lays out the arrow of every member, not only of properties. I kept the name because it is the spec's code owner (FMT-BREAK, `sdd/specs/README.md`) and because `PropertyLayoutLineBreakRewriterTests` reaches its private `CollapseExpressionBody` by reflection. A rename is a cleanup the lead may route or leave.

## Architecture findings
_None._

## Follow-up candidates
_None._
