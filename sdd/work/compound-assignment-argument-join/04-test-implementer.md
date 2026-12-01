Role: test implementer
Commit: 7380ba1
Verdict: tests written

This run covers existing behavior (tests lane, no production change), so every test passes on the unchanged tree at 7380ba1 (spec at 22f2799). My prompt held no intended fix, suspected cause, or hoped-for verdict. Expected values come from FMT-BREAK-047's examples and prose and from the rows in `02-skeptic.md` / `03-spec-author.md`. I wrote them before running the tests, and the formatter matched every one. To check that the assertions have teeth, I changed one expected value to the issue's option B (`M(x -= 1,⏎  y);`) and the test failed on `Assert.AreEqual` as it should. I then restored the value.

New file: `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AssignmentInsideArgumentListTests.cs`. It has 26 tests, all full-pipeline. `AssertRuleResult` runs LF and CRLF, a second pass, and the phase-stability check for each one.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleJoinedAssignmentLeavesItsListOnOneLine | FMT-BREAK-047 (example 1; issue shape, FC-034) | AssertRuleResult | pass |
| SpecExampleRemainingLineBreakKeepsListOneArgumentPerLine | FMT-BREAK-047 (example 2; FC-003, FC-019/020/021) | AssertRuleResult | pass |
| SpecExampleEveryArgumentListOwnerIsJudgedOnceTheJoinIsMade | FMT-BREAK-047 (example 3; FC-027 parents) | AssertRuleResult | pass |
| ThisConstructorInitializerWithJoinedAssignmentIsOneLine | FMT-BREAK-047 (FC-027) | AssertRuleResult | pass |
| ElementAccessWithJoinedAssignmentIsOneLine | FMT-BREAK-047 (FC-027) | AssertRuleResult | pass |
| SubtractionAssignmentWrappedInFrontOfOperatorLeavesListOnOneLine | FMT-BREAK-047 | AssertRuleResult | pass |
| ShiftAssignmentWrappedBehindOperatorLeavesListOnOneLine | FMT-BREAK-047 | AssertRuleResult | pass |
| CoalescingAssignmentWrappedInFrontOfOperatorLeavesListOnOneLine | FMT-BREAK-047 | AssertRuleResult | pass |
| SimpleAssignmentWrappedInFrontOfOperatorLeavesListOnOneLine | FMT-BREAK-047 | AssertRuleResult | pass |
| AssignmentWrappedInMiddleArgumentLeavesListOnOneLine | FMT-BREAK-047 (three elements) | AssertRuleResult | pass |
| TwoAssignmentsWrappedInOneListLeaveListOnOneLine | FMT-BREAK-047 | AssertRuleResult | pass |
| LineBreakBehindOpeningParenthesisAndJoinedAssignmentLeaveListOnOneLine | FMT-BREAK-047 (FC-003) | AssertRuleResult | pass |
| LineBreakInFrontOfClosingParenthesisStaysWhileArgumentsStayOnOneLine | FMT-BREAK-047 (FC-003) | AssertRuleResult | pass |
| AssignmentWrappedInsideParenthesesLeavesListOnOneLine | FMT-BREAK-047 (FC-027) | AssertRuleResult | pass |
| AssignmentWrappedInLambdaBodyLeavesListOnOneLine | FMT-BREAK-047 (FC-027) | AssertRuleResult | pass |
| AssignmentWrappedInConditionalBranchLeavesListOnOneLine | FMT-BREAK-047 (FC-027) | AssertRuleResult | pass |
| AssignmentWrappedInInterpolationHoleLeavesListOnOneLine | FMT-BREAK-047 (FC-027, FC-022) | AssertRuleResult | pass |
| AssignmentWrappedNextToNamedOrRefArgumentLeavesListOnOneLine | FMT-BREAK-047 | AssertRuleResult | pass |
| AssignmentWithCollectionExpressionValueLeavesListOnOneLine | FMT-BREAK-047 | AssertRuleResult | pass |
| BlockCommentOnTargetLineKeepsListOneArgumentPerLine | FMT-BREAK-047 (FC-019, FC-021) | AssertRuleResult | pass |
| BlockCommentOnOperatorLineKeepsListOneArgumentPerLine | FMT-BREAK-047 (FC-019, FC-021) | AssertRuleResult | pass |
| DocumentationBlockCommentOnTargetLineKeepsListOneArgumentPerLine | FMT-BREAK-047 (FC-019) | AssertRuleResult | pass |
| PragmaDirectiveInFrontOfOperatorKeepsListOneArgumentPerLine | FMT-BREAK-047 (FC-020) | AssertRuleResult | pass |
| DisabledTextInFrontOfOperatorKeepsListOneArgumentPerLine | FMT-BREAK-047 (FC-020) | AssertRuleResult | pass |
| WrappedBinaryOperatorInAssignedValueKeepsListOneArgumentPerLine | FMT-BREAK-047 (scope sentence on FMT-BREAK-017; FC-003) | AssertRuleResult | pass |
| SwitchExpressionAroundAssignmentKeepsListOneArgumentPerLine | FMT-BREAK-047 (nested-construct boundary; FC-027) | AssertRuleResult | pass |

The collection-expression boundary (`M([x⏎+= 1, y], y)`) and the `#if DEBUG⏎#endif` directive cell are in the example-2 test. The `//` comment inside an element access is in the example-3 test.

## Scenarios (bug fix)
_N/A._ This is existing behavior, not a bug fix.

## Not covered, and why
- **Existing tests whose output changes:** none. The spec diff changes no output. `CompoundAssignmentLayoutTests.CompoundAssignmentInsideArgumentIsJoined` (single argument) stays as it is, tagged FMT-BREAK-016. It does not pin the multi-argument list layout, so it does not replace these tests.
- **Per-operator dimension:** one call site (`LineBreakAssignmentRewriter.VisitAssignmentExpression` handles every `AssignmentExpressionSyntax` kind; skeptic's matrix). `CompoundAssignmentLayoutTests` already pins the per-operator join outside lists. Here `=`, `+=`, `-=`, `*=`, `<<=`, and `??=` are sampled, not exhausted.
- **Gap behind the operator with trivia:** FMT-UNSUP-020 refuses it. That is not this run's decision.
- **RH5111 code-fix and analyzer counterpart:** not involved (`02-skeptic.md` Surfaces). RH5111 does not report compound operators, and for `=` the skeptic showed with `scripts/apply-fix.sh` that the fix gives the formatter's output. No code fix changes, so I wrote no fix test.
- **Node-level entry points (FC-028):** not involved. The decision is made inside `LineBreakPhase` for any tree, and no entry point changes.
- **Not applicable from the catalog:**
  - FC-006 and FC-023 to FC-026: no token rewrite and no identifiers involved.
  - FC-011 and FC-012: no new loop or phase.
  - FC-013 and FC-014: no new rule.
  - FC-038 to FC-043: nothing is declared unsupported (escalation 10 was answered A).
  - Code-fix, naming, and documentation-ownership matrices: no fix, no rename, and no declaration moved.
  - The *Picking the last element* matrix does not apply: no element is picked by position. Even so, a three-argument fixture covers the middle position.
- **Tab width:** no width or column computation changes.

## Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.AssignmentInsideArgumentListTests"
scripts/test.sh --project architecture
```
Results: formatter 26/26 passed. Architecture 282/282 passed, so `EveryRequirementOfAnEnforcedSpecIsCovered` now finds FMT-BREAK-047 covered.

## Follow-up candidates
_None new._ The two candidates in `00-lead.md` (member-access join, collection expression judged as written) stand unchanged. The test of example 2 pins today's collection-expression output. If that candidate is answered with reading A, this test changes with the spec.
