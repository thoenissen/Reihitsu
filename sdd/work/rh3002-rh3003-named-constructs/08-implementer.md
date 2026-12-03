Role: implementer
Commit: see the commit that adds this file (production change and handover in one commit)
Verdict: test disputed

One issue, thoenissen/Reihitsu#1278 (behavior change). The prompt carried no intended fix, suspected cause, or hoped-for verdict. The change follows `sdd/specs/analyzer/RH3002.md`, `RH3003.md`, and the accepted change doc `sdd/changes/2026-12/rh3002-rh3003-named-constructs.md`.

Of the 412 RH3002 and RH3003 tests, 406 pass. The other 6 are 3 test methods × 2 line endings. They cannot pass with any implementation, because the test helper applies only one fix (see *Disputed tests or scope*). In each of the 6, the `Verify` part passes: every diagnostic is reported, and the Fix All and incremental fixed states match. Only the helper's second assertion fails.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | `IsUnnecessary`'s parent switch is split into two helpers. `IsWholeExpressionPosition` holds the old whole-expression arms plus the attribute argument; the condition of `if`, `while`, `do`, and `for`; the expression of `switch`, `lock`, and `yield return`; the `foreach` collection (`CommonForEachStatementSyntax`, which covers the deconstructing form and `await foreach`); the lambda expression body; the switch-expression arm; `WhenClauseSyntax`; and `CatchFilterClauseSyntax`. `IsOperandOrReceiverPosition` holds the old member-access, invocation, element-access, and `await` arms plus the conditional-access receiver; both operands of a binary operator; only the left operand of `is`/`as` (as `BinaryExpressionSyntax` and as `IsPatternExpressionSyntax`); and the prefix `! - + ~ ++ --` | RH3002-001, RH3002-002 |
| same | `IsSafeChainExpression` content list gains anonymous object creation, interpolated string, `typeof`, `default(T)`, `sizeof`, `checked`/`unchecked`. The summary now says "receiver or operand" | RH3002-002 |
| same | New `KeepsNegatedLiteralALong`: the operand of a prefix `-` whose content, through pairs, is a numeric literal with value `uint` 2147483648 and no `u`/`U`/`l`/`L` suffix is not reported. A `0x…`, `0b…`, or digit-separated literal has a `uint` value too, so all notations are covered | RH3002-012 |
| same | Directive conditions need no code of their own. `!`, `&&`, `||`, `==`, and `!=` in a directive are `PrefixUnary`/`BinaryExpressionSyntax`, so the operand arm reports a pair whose content is a name or `true`/`false`. The pair of the whole condition has an `If`/`ElifDirectiveTriviaSyntax` parent, which neither helper lists. No fix is offered there, because the provider's `FindNode` does not look into trivia, the same as for `#if ((A))` before this change | RH3002-011 |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3003UseStringEmptyForEmptyStringsAnalyzer.cs` | `ShouldSkip` skips a `CasePatternSwitchLabelSyntax` ancestor only when the literal is outside its `WhenClause`. A literal in a pattern inside the `when` is still skipped by the `ConstantPatternSyntax` ancestor. The summary is updated | RH3003-001, RH3003-002 |

## Policy owners

- Primary-expression list for receivers and operands: `rg -n "is IdentifierNameSyntax\s*$" src`. The only owner found is `IsSafeChainExpression` in the RH3002 analyzer, which I extended.
- The new operand positions reuse the existing guards and the parse check (`ParsesAsWrittenWithoutParentheses`). The generic-name readings in the GR/AMB tests come out of those guards and that check; I added nothing for them.
- `rg -ln CasePatternSwitchLabelSyntax src`: the RH3003 analyzer is the only owner of the RH3003 skip policy. The other hits are formatter layout code and cognitive complexity, which have unrelated policies.

## Production diff size

`git diff --shortstat -- src` before the commit: 2 files changed, 107 insertions(+), 13 deletions(-). It adds three private static helpers to the RH3002 analyzer and no new type.

## Deleted special cases

_N/A._

## Tests run

- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002|FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3003"`: `Failed: 6, Passed: 406, Total: 412` (baseline on 1c4fbe7: `Failed: 61, Passed: 351`)
- `scripts/test.sh --configuration Debug --project analyzer`: `Failed: 6, Passed: 13233, Total: 13239`. The failures are the same 6.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed: 282, Total: 282`
- `scripts/test.sh --configuration Debug --project selfhosting --filter "Name~RH3002|Name~RH3003"`: `Passed: 47, Total: 47`

## Disputed tests or scope

**Three test methods use a helper that applies only one fix, but they mark several diagnostics.** No implementation can pass them while their own `Verify` part passes:

- `RH3002StatementMustNotUseUnnecessaryParenthesesOperandTests.FixSeparatesTheContentFromAKeywordWrittenDirectlyBehindTheParentheses` (`\n`, `\r\n`): 6 diagnostics
- `RH3002StatementMustNotUseUnnecessaryParenthesesOperandTests.FixKeepsTheDirectivesInFrontOfTheParenthesesOfAnOperand` (`\n`, `\r\n`): 2 diagnostics
- `RH3002StatementMustNotUseUnnecessaryParenthesesWholeExpressionPositionTests.FixSeparatesTheContentFromAKeywordWrittenDirectlyInFrontOfTheParentheses` (`\n`, `\r\n`): 4 diagnostics

**What they assert.** Each calls `VerifyCodeFixWithEndOfLine`, which does two things:
- It runs `Verify(source, fixed)`. This passes now: every diagnostic is reported and the fixed state matches.
- It asserts `fixed == ApplyCodeFixAsync(plainSource)` (`AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs:132`). `ApplyCodeFixAsync` applies the first offered action for the *first* fixable diagnostic only (`TryApplyCodeFixAsync`, line 239 ff.). The result therefore still contains every pair but one. For example, actual is `var r2 = (o)as string; var r3 = (a)+(b); … return!(c);` where `o as string; … a+b; … return!c;` is expected.

**What the spec says.** RH3002-008 requires one fix per pair to remove that pair and keep the trivia and spacing. The code meets it, as the `Verify` part shows. The defect is in the test: the single-fix assertion compares one fix against the end state of all of them.

**What would correct it** (the test implementer's call): split each input so that every `VerifyCodeFixWithEndOfLine` call carries exactly one diagnostic, as the existing callers do, or use a helper that verifies the line endings over Fix All. The code needs no change for either.

No scope dispute.

## Architecture findings

_None._

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
