Role: implementer
Commit: 5226d25 (base); production change and this handover in the commit that adds this file
Verdict: tests pass

Read: `00-lead.md` (maintainer answers, decisions 1–8, row 5 in particular), `03-skeptic.md`, `04-spec-author.md`, `05-test-implementer.md`, the change doc `sdd/changes/2026-12/deconstruction-local-declaration.md`, and `git diff origin/main -- sdd/specs`. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's decision row 5, which is a recorded decision, not a hint; nothing to ignore.

Tests failed before the change as `05-test-implementer.md` states (its counts on 1bc4b39; the run's test commit 739750b is the tree I started from).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/BlankLineSpacingPolicy.cs` | New public `IsLocalDeclaration(StatementSyntax)`: a local declaration statement, or an expression statement whose simple assignment has a declaration expression on its left side, directly or as an element of a (nested) tuple expression; a labeled statement is not one. Private `HoldsDeclarationExpression` walks nested left-side tuples with an explicit stack (no call depth). `RequiresBlankLineForStatementKind` now takes the previous **statement** instead of its `SyntaxKind` and decides "local declaration" for both statements through `IsLocalDeclaration` (the yield rule reads `previousStatement is not YieldStatementSyntax`, unchanged in effect). `RequiresBlankLineBetweenStatements` passes the statement. Class and method summaries updated. | SHARED-BLANK-009, FMT-BLANK-002, FMT-BREAK-006 (through `RequiresBlankLineBetweenStatements`, which `LineBreakBlockRewriter` already calls unchanged) |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineStatementSpacingRewriter.cs` | Passes the previous statement instead of its kind; param doc and remarks updated. | FMT-BLANK-002, SHARED-BLANK-009 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.cs` | Generic base typed to `StatementSyntax`, registers `LocalDeclarationStatement` and `ExpressionStatement`; `IsRelevant` = `IsLocalDeclaration(statement)` and previous statement exists and `RequiresBlankLineForStatementKind(statement, previous, false)`. Location stays the first token (`(` for a tuple left side). | RH5029-001, RH5029-002, SHARED-BLANK-009 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5021LocalDeclarationsShouldBeFollowedByABlankLineAnalyzer.cs` | `IsRelevant` = not `IsLocalDeclaration(statement)` and previous statement exists and `RequiresBlankLineForStatementKind(statement, previous, false)`; the private copy of the assignment exemption and of the `LocalDeclarationStatementSyntax` test is gone. | RH5021-001, RH5021-002, SHARED-BLANK-009 |

## Policy owners
- `rg -n "LocalDeclarationStatement" src` (filtered to blank-line code): before the change, three statements of the rule — `BlankLineSpacingPolicy.RequiresBlankLineForStatementKind` (lines 82, 109), `RH5029…Analyzer` (registration + `IsRelevant`), `RH5021…Analyzer.IsRelevant`. After: the only one is `BlankLineSpacingPolicy.IsLocalDeclaration`; RH5029's remaining `SyntaxKind.LocalDeclarationStatement` is only its node registration (with `ExpressionStatement`), and relevance is the policy's. The other hits (`JoinedGapUtilities`, `SwitchCaseBraceRewriter`, `PrecheckPhase`, RH5041, RH7004) decide other things (gaps, scoping, precheck, comments, `using` conversion).
- `rg -n "DeclarationExpressionSyntax" src/Reihitsu.Core` before the change: none; no existing Core helper for the left-side decision. `DeconstructionVariableUtilities` (analyzer-only) decides a different question (skeptic, *Refuse option*).
- Consumers of the one decision: `BlankLineStatementSpacingRewriter` (blank-line phase), `LineBreakBlockRewriter` via `RequiresBlankLineBetweenStatements` (line-break phase), RH5029, RH5021.

## Production diff size
`git diff --shortstat origin/main -- src` (staged): 4 files changed, 105 insertions(+), 25 deletions(-). No new type; one new public member (`BlankLineSpacingPolicy.IsLocalDeclaration`) and one public signature change (below).

## Deleted special cases
_N/A._

## Tests run
Debug build: `scripts/build.sh --configuration Debug` — 0 warnings, 0 errors. (This one build was run without the `SQUAD_ROLE`/`REIHITSU_TIMING_LOG` prefix by mistake, so it is missing from `timing.log`; an earlier attempt that showed two RH8201 warnings, since fixed, was also unprefixed. Every test run below was prefixed.)

With the one-token test-helper adaptation described under *Disputed tests or scope* applied **locally and not committed**:
- `scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.BlankLineSpacingPolicyTests"` — Passed 126, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5029|FullyQualifiedName~RH5021"` — Passed 120, Failed 0 (both existing and new deconstruction classes, formatter-parity classes).
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~DeconstructionDeclarationBlankLineTests|…~DeclarationTypeNameJoinTests|…~HorizontalSpacingRequirementTests|…~BlankLineRequirementTests|…~RequiredBlankLineBehindDirectiveTests|…~StatementBehindMultiLineCommentTests|…~EmptyStatementLineBreakTests|…~LineBreakRequirementTests|…~SwitchSectionSharedLocalTests|…~PrefixKeywordSpacingTests|…~ArgumentListSpacingTests|…~BlankLine"` — Passed 1238, Failed 0.
- `scripts/test.sh --project architecture` — Passed 331, Failed 0.
- `scripts/format.sh` over the four changed files — formatted 0 of 4.

## Disputed tests or scope
- **Public signature change breaks one existing test call (not an assertion).** `BlankLineSpacingPolicy.RequiresBlankLineForStatementKind(StatementSyntax statement, SyntaxKind previousKind, bool)` became `(StatementSyntax statement, StatementSyntax previousStatement, bool)`, as decision row 5 requires (a `SyntaxKind` cannot tell `var (b, c) = t;` from `a++;`). The private helper `RequiresBlankLineForStatementKind(string, string, bool)` in `tests/Reihitsu.Core.Test/BlankLineSpacingPolicyTests.cs` line 636 calls `BlankLineSpacingPolicy.RequiresBlankLineForStatementKind(statements[1], statements[0].Kind(), isTerminalDirectSwitchSectionBreak)`; it must become `statements[0]` instead of `statements[0].Kind()`. No expected value changes. As instructed I did not commit that edit, so **the Core test project does not compile on this commit** until it is routed; with the edit, all 126 tests of the class pass (above).
- Scope: one new public member in a shared helper (`IsLocalDeclaration`), as decision row 5 prescribes; within the production paths the handovers name.

## Architecture findings
_None._ The FC-015 finding of `03-skeptic.md` is resolved by this change per decision row 5: one predicate in `BlankLineSpacingPolicy`, read by both analyzers and both formatter phases.

## Follow-up candidates
_None._
