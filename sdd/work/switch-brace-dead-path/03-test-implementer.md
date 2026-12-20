Role: test implementer
Commit: bed169e
Verdict: tests written

The issue removes an unreachable path and corrects documentation; there is no observable bug to reproduce through any entry point (skeptic's probe, `01-skeptic.md`). The test side of the issue's goals is covered as follows:

- Goal "remove the path, the guard, and the three tests": the three `RemoveBraces*` tests in `SwitchCaseBraceRewriterTests` are deleted and replaced by one phase-level test that pins the state after the removal — the phase leaves a switch without a multi-line section unchanged, also when a section holds a single-line block (FC-031, FC-003 for the removed branch). It is red on this head for the right reason: the removal path strips `{ DoWork(); }` to `DoWork();`. It turns green once the implementer removes `RemoveBraces` and lets the no-multi-line branch keep the section as written.
- Goal "formatter output unchanged for every existing test input": covered by the existing suite, unchanged; the validator's full run checks it.
- Goal "rename the regression test to name the actual anchor": `SwitchExpressionArmsRemainAlignedWithSwitchKeyword` renamed to `SwitchExpressionArmsRemainAlignedWithGoverningExpression`, summary reworded to name the governing expression's first token; tags, input and expected unchanged. Green.
- FMT-SWITCH-008 and FMT-INDENT-027 unchanged: pinned by `SwitchCaseBraceRequirementTests.ExistingBlockIsKeptAndBracesTheOtherSections` and the renamed test; no new test.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Unit.SwitchCaseBraces.SwitchCaseBraceRewriterTests.LeavesSingleLineBlockUnchangedWhenNoSectionIsMultiLine` (new; replaces `RemoveBracesRemovesBracesWhenNoCommentsAtRisk`, `RemoveBracesPreservesStatementComment`, `RemoveBracesKeepsBracesWhenBraceCarriesComment`, all deleted) | FC-031, FC-003 (no requirement tag: the input is unreachable through the pipeline; it pins the brace-removal non-goal at phase level) | `ApplyPhase` (phase in isolation), `Assert.AreEqual(input, actual)` | Red: actual drops the braces (`case 1:\nDoWork();  break;`) |
| `Unit.SwitchCaseBraces.SwitchCaseBraceRewriterTests.PreservesMultiLineBlocksOfSingleStatementSections` (renamed from `RemovesBracesFromSingleLineSection`; body unchanged) | FC-031 (old name described the removed behavior; its summary and assertion already said braces are preserved) | `ApplyPhase` | Green |
| `Regression.Indentation.IndentationTests.SwitchExpressionArmsRemainAlignedWithGoverningExpression` (renamed; tags unchanged) | FMT-INDENT-027, FMT-INDENT-019 | `AssertRuleResult` | Green |

## Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Not applicable: removal of an unreachable path; the skeptic's probe showed no pipeline, code-fix, or CLI input reaches it | — | — | — | — |

## Not covered, and why
- One phase-level test instead of three: after the removal the no-multi-line branch holds no condition (the comment guard and the block check go away), so the comment-on-brace and comment-on-statement variants reach the same unconditional "keep as written" path. The guard and the helper it uses are deleted, so they have no sides left to test.
- Pipeline characterization tests for the skeptic's "none found" fixtures (comment after `{`, empty block, pre-C# 11 interpolation): lead decision 3, no output changes.
- CRLF variant, idempotency, combined pipeline, code fix, Fix All: the change adds no rewrite and changes no reachable output; the whole-pipeline outputs stay pinned by existing tests and the self-hosting run.
- Failure classes: FC-031 covered above; FC-037 (text-only proof of the `SwitchExpressionContributor` comment edit) is the implementer's `scripts/verify-text-only.sh` run, not a test; FC-032 is the validator's full run. No matrix of *Matrices for every change* applies (no token removed, no gap joined, no new node type), as the skeptic stated.
- Other tests asserting a changed output: none — `rg "RemoveBraces|BraceTokensCarryCommentsOrDirectives|SwitchExpressionArmsRemainAlignedWithSwitchKeyword" tests` finds no other reference.

## Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/switch-brace-dead-path/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.SwitchCaseBraces.SwitchCaseBraceRewriterTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.Indentation.IndentationTests.SwitchExpressionArmsRemainAlignedWithGoverningExpression"
scripts/test.sh --project architecture
```
On bed169e: formatter filter 21 passed, 1 failed (the new test, as intended); architecture 331 passed.

## Follow-up candidates
_None._
