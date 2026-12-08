Role: implementer
Commit: 60529760
Verdict: test disputed

The handed-over tests now pass, apart from 20 analyzer results that I dispute below. Each disputed test either contradicts its own assertion or contradicts a rule spec. My prompt carried no intended fix, suspected cause, or hoped-for verdict. It did carry two things: the batch-5 rule (00-lead.md) and the instruction to read 09-spec-author.md, which I did.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | New public overload `FormatNodeInDocumentAsync(Document, SyntaxNode, IReadOnlyList<TextSpan> parts, CancellationToken)`. The old overload delegates to it with no parts. The overload marks the parts and runs the pipeline. A part that cannot keep its lines is dropped and the run repeats without it. The marks are removed at the end. | FMT-PIPE-035 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` (new) | Holds the parts of one run. It marks them with token and node annotations and records, as plain values, each token's original column, whether it starts its line, and the kind and text of the trivia between part tokens. It puts that trivia back after each phase and after each line-break rewriter. Joins are kept removed. A line break moved across an operator or comma is reverted. The blank lines between two adjacent parts are kept. It also records failed parts. | FMT-PIPE-035, FMT-PIPE-024 |
| `src/Reihitsu.Formatter/Pipeline/Core/Rewriter/KeptPartSkippingRewriter.cs` (new) | Base class for the structural-transform and switch-case-brace rewriters. It does not visit a node of a kept part. | FMT-PIPE-035 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/*.cs`, `SwitchCaseBraces/Rewriter/SwitchCaseBraceRewriter.cs` | Now derive from `KeptPartSkippingRewriter`. The attribute-list split and merge and the field split also skip kept nodes in their own guards. | FMT-PIPE-035 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/KeptPartLayout.cs` (new) | Places the later lines of each part. The first token is placed by the layout. A later line moves by the delta of the line it hangs from. A line that a join moved has its own delta. Comment, directive and disabled-text lines are handled through `KeepsItsColumn`. A part is recorded as failed when a moving line would land left of `RootLineStartColumn`; that covers lines moved by the shift and lines moved with a joined token (decision 13). | FMT-PIPE-035 (later lines, joined-token bullet, cannot-keep bullet) |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/LayoutComputer.cs` | Calls `KeptPartLayout.Place` after each alignment sweep, and after the comment pass with failure recording on. | FMT-PIPE-035 |
| `src/Reihitsu.Formatter/Pipeline/FormattingPipeline.cs` | `ExecutePhase` keeps the parts per phase: it snapshots after the line-ending normalization, keeps the blank lines between parts after the blank-line phase, and restores after every other phase that changes trivia. | FMT-PIPE-035 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/SingleLineInterpolationUtilities.cs`, `Pipeline/LineBreaks/LineBreakPhase.cs` | The parts are kept after each line-break rewriter. | FMT-PIPE-035 |
| `src/Reihitsu.Formatter/Data/FormattingContext.cs` | New `KeptParts` property and `WithKeptParts`. | FMT-PIPE-035 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs` (new) | `FormatAroundPartsAsync`; `HoldsTabInFrontOfALineOfAPart`, which reuses `SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLine`; the shared initializer and statement parts. | SHARED-FIX-013 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5101…, RH5102…, RH5303…–RH5308…, RH5403…, RH5404…, RH5417…CodeFixProvider.cs` | Each provider names its construct and parts. It applies the fix through `FormatAroundPartsAsync` and withholds it when a tab stands in front of a line of a multi-line part. RH5101, RH5102, RH5403 and RH5404 switch from `BatchFixer` to `DocumentOrderFixAllProvider`, so nested reported constructs are fixed in one Fix All. | RH5101-003, RH5102-003, RH5303-005, RH5304-004, RH5305-004, RH5306, RH5307, RH5308-004, RH5403-003, RH5404-003, RH5417-003, SHARED-FIX-013, SHARED-FIX-002 |
| `sdd/specs/formatter/pipeline.md`, `sdd/specs/shared/code-fixes.md`, `sdd/specs/README.md` | New types named as code owners: `KeptParts`, `KeptPartSkippingRewriter` and `KeptPartLayout` under FMT-PIPE; `ConstructPartsCodeFixUtilities` under SHARED-FIX. | role step 5 |

## Policy owners

- `rg -n "HoldsTabInFrontOfMovingLine\(" src`
  - `src/Reihitsu.Core/SyntaxIndentationUtilities.cs:378` is the owner.
  - It is used by `ConstructPartsCodeFixUtilities.cs:65` (new use), `RH3004…CodeFixProvider.cs:416` and `RH7004…CodeFixProvider.cs:143`.
  - No private copy (decision 9).
- `rg -n "KeepsItsColumn\(" src`
  - `src/Reihitsu.Core/SyntaxIndentationUtilities.cs:339` is the owner.
  - It is used by `KeptPartLayout.cs:178` (new use), `SyntaxIndentationUtilities.cs:304,389` and `RH3004…CodeFixProvider.cs:295,322`.
- `rg -n "TryShiftMovedLines\(" src`
  - The owner is `SyntaxIndentationUtilities.cs:276`. It is used by `OrderingMoveSafety.cs:151`, `RH7004…:144` and `RH3004…:212`.
  - It is not used by this change: the move happens inside the indentation phase (decision 10), not as a text shift after the pipeline.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 38 files changed, 1506 insertions(+), 63 deletions(-).

New types: `KeptParts`, which has the nested `Part`; `KeptPartSkippingRewriter`; `KeptPartLayout`; and `ConstructPartsCodeFixUtilities`.

## Deleted special cases

_N/A._

## Tests run

- `scripts/test.sh --configuration Debug --project analyzer`: Failed: 20, Passed: 14059. These are the 20 disputed results below.
- `scripts/test.sh --configuration Debug --project formatter`: Failed: 0, Passed: 9091.
- `scripts/test.sh --configuration Debug --project architecture`: Failed: 0, Passed: 282.
- `scripts/test.sh --configuration Debug --project cli`: Failed: 0, Passed: 482, Skipped: 1.
- `scripts/test.sh --configuration Debug --project core`: Failed: 0, Passed: 1003.
- `scripts/lane-check.sh behavior-change`: confirmed.

## Disputed tests or scope

### Disputed tests

These are 20 results, none of them changed.

**(a) A single fix applied after asserting the fixed-by-outer output.** These tests first assert `fixedByOuter`, the output after the outer construct's fix. They then call `VerifyCodeFixWithEndOfLine`, which applies one fix and expects the fully fixed output. The nested construct stays reported after the outer fix: that is what the tests' own `fixedByOuter` assertion says, and what RH5303-005, RH5403-003 and RH5404-003 say about a nested reported construct. So one application cannot reach the expected output. The verifier needs `VerifyEachCodeFixWithEndOfLine`, or a second iteration. Affected tests, LF and CRLF unless noted:

- RH5303 `FixOfTheOuterObjectCreationKeepsANestedReportedObjectCreationInAnElement`
- RH5403 `FixOfTheOuterBlockKeepsANestedReportedBlock`
- RH5404 `VerifyNestedEmptyTypeFollowedByASemicolonConvergesToSemicolonDeclaration`
- RH5404 `VerifyFixKeepsTheSemicolonBehindANestedClassWithMembers`
- RH5404 `VerifyClassWhoseOpeningBraceSharesItsLineWithAnExtensionBlockIsFixed`
- RH5404 `VerifyNestedTypeAndItsContainerOnOneClosingLineAreBothReportedAndFixed`
- RH5404 `FixOfTheOuterTypeKeepsANestedReportedType` (LF)

**(b) CRLF variant of a one-line input.** The input document holds no line break, so the line ending FMT-PIPE-007 detects is LF, and the fix cannot write CRLF. The CRLF expectation contradicts FMT-PIPE-007 and SHARED-FIX-008. The input needs a line break, or the CRLF variant has to go. Affected CRLF variants:

- RH5404 `FixKeepsTheCodeOfMembersOnTheLineOfTheBraces`
- RH5404 `FixKeepsAFieldWithSeveralDeclaratorsAsOneDeclaration`
- RH5404 `FixKeepsTheCodeOfEnumMembers`
- RH5404 `FixOfTheOuterTypeKeepsANestedReportedType`

**(c) Older expectations that contradict the new rule specs.**

- RH5404 `VerifyIssueIsDetectedAndFixed` and `VerifyFixPlacesEveryMemberOnItsOwnLine` expect `public void Foo() { }` to be expanded into a multi-line body. RH5404-003 says each member is a part and keeps its code. The fix now keeps `public void Foo() { }` on its line.
- RH5417 `VerifySingleLineBlockAccessorsAreFixedOntoSeparateLines` expects a blank line inserted between `var a = _x;` and `return a;`. RH5417-003 says the blank lines between statements stay as written, which is none here.

### Scope

**1. The anchor of a later line is approximated by written columns.** FMT-PIPE-035 (09, batch 5) says a later line hangs from "the token the indentation phase lays it out from, its anchor (FMT-INDENT-030)".

- The layout model (`LayoutModel`/`TokenLayout`) records only a column and a debug source per line, not the token a contributor laid the line out from. So the spec's anchor cannot be read after the phase.
- `KeptPartLayout` instead uses the nearest earlier line of the part, as written, that starts at or left of the line's own column; otherwise the part's first line.
- This matches every example in FMT-PIPE-035, RH5101-003 and RH5404-003: the operator line four columns right, `"b"` under `"a"` or one column right of it, the chain, and the lambda with its block.
- It differs when a line is written left of its anchor. With `Inner(⏎"a",⏎"b")` and `"b"` written one column left of `"a"`, the spec keeps `"b"` one column left of `"a"` (column 26 in the RH5101 example). The implementation moves `"b"` by the part's shift, to column 24. I checked this with the layout-only entry point.
- Exactness needs the contributors to record each line's anchor token in the model. That touches every alignment contributor, so I did not build it. See *Architecture findings*.
- No test covers this case.

**2. New public member.** `ReihitsuFormatter.FormatNodeInDocumentAsync(Document, SyntaxNode, IReadOnlyList<TextSpan>, CancellationToken)`.

- The parts are `TextSpan`s, not nodes, because the RH5303 head (`new` through the token before `{`) is a token range, not a node. FMT-PIPE-035 speaks of parts as nodes. The lead may want the spec wording to say spans or token ranges.
- The overload makes the cref `ReihitsuFormatter.FormatNodeInDocumentAsync` ambiguous: CS0419 in about 25 existing test files under `tests/Reihitsu.Formatter.Test`. These warnings are for the cleaner. I disambiguated the crefs in `FormattingContext.cs` only.

**3. The context carries mutable state.** `FormattingContext.KeptParts` is a mutable, per-run object: the failed parts and the joined gaps.

- It holds no node, token or trivia. The trivia is kept as kind and text, as FMT-PIPE-024 allows, and `FormattingContextFactsHoldOnlyPlainValues` passes.
- Structured trivia (directives, documentation comments) inside a part is rebuilt from its text with `SyntaxFactory.ParseLeadingTrivia`. The text is kept, but a directive's branch-taken flags are those of a standalone parse.

**4. Fix All provider switch.** RH5101, RH5102, RH5403 and RH5404 now use `DocumentOrderFixAllProvider`. `BatchFixer` could not merge the fixes of nested reported constructs (SHARED-FIX-002).

**5. Four new types.** See *Production diff size*.

**6. Warnings left for the cleaner:**

- RH2008 on the new overload (65 lines);
- RH2009 on `KeptParts.Restore` and `KeepAfterLineBreakRewriter`;
- RH2101 on the nested `KeptParts.Part`;
- S2365 on `KeptParts.Spans`;
- S6966 and RH5025 in `ReihitsuFormatter.cs`.

## Architecture findings

The indentation contributors and `KeptPartLayout` share one decision: which token a line is laid out from. The contributors make it and `KeptPartLayout` needs it. The decision is not recorded in `LayoutModel`, so `KeptPartLayout` approximates it from written columns; see scope item 1. The `"b"`-one-column-left-of-`"a"` input shows the divergence.

## Follow-up candidates

- Record the anchor token per placed line in `LayoutModel`, so the layout-only mode reads the spec's anchor instead of approximating it.
- Disambiguate the CS0419 crefs in the formatter test files.

## Notes

The call site that the test handover asked for, per trivia arm:

1. `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`
2. `ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, parts, ct)`
