Role: test implementer
Commit: 493eb9b
Verdict: tests written

The formatter tests are in the new class `SwitchSectionConditionalDirectiveTests` (`tests/Reihitsu.Formatter.Test/Regression/SwitchCaseBraces/`), the last one in `RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests`. `AssertRuleResult` runs the full pipeline under LF and CRLF, two passes each. No prompt text pointed at an intended fix.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ConditionalDirectiveInsideAStatementKeepsTheSectionUnbraced` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `GroupThatHoldsTheEndOfASectionKeepsTheSectionUnbraced` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `ConditionalDirectiveInsideALabelKeepsTheSectionUnbraced` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `IfDirectiveBehindASectionThatEndsInATryOrAnIfKeepsTheSectionUnbraced` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `IfDirectiveBehindASectionThatEndsInNeitherStatementDoesNotCount` | FMT-SWITCH-010 | `AssertRuleResult` | passes |
| `ElseDirectiveOfAGroupInFrontOfTheSectionDoesNotCount` | FMT-SWITCH-010 | `AssertRuleResult` | passes |
| `SectionWithALocalOrALabelStaysUnbracedNextToAConditionalDirectiveInTheSwitch` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `SectionWithALocalStaysUnbracedInFrontOfAConditionalGroupThatContinuesIt` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `PragmaInTheSwitchAndConditionalDirectivesAroundItDoNotKeepALocalUnbraced` | FMT-SWITCH-010 | `AssertRuleResult` | passes |
| `ConditionalDirectiveInALambdaAnInitializerOrAWhenClauseKeepsTheSectionUnbraced` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `NestedSwitchWithAConditionalDirectiveInOneSectionIsDecidedSectionBySection` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `LocalStaysUnbracedNextToAConditionalDirectiveInANestedSwitchOfAnotherSection` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `LocalOfANestedSwitchIsBracedNextToAConditionalDirectiveInTheOuterSwitchOnly` | FMT-SWITCH-010 | `AssertRuleResult` | passes |
| `IfDirectiveBehindATryWithAFinallyOrBehindACommentKeepsTheSectionUnbraced` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `IfDirectiveInFrontOfTheClosingBraceOfTheSwitchKeepsTheSectionUnbraced` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `OnlyAnIfDirectiveOfAGroupBehindTheSectionKeepsItUnbraced` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `PragmaBehindATryDoesNotKeepTheSectionUnbraced` | FMT-SWITCH-010 | `AssertRuleResult` | passes |
| `SectionWithALocalDeclarationStaysUnbracedNextToAConditionalDirective` | FMT-SWITCH-010, FMT-SWITCH-014 | `AssertRuleResult` | fails |
| `SectionWithAVariableDeclaredInAStatementExpressionStaysUnbracedNextToAConditionalDirective` | FMT-SWITCH-010, FMT-SWITCH-014 | `AssertRuleResult` | fails |
| `SectionWithAVariableDeclaredInAStatementHeaderStaysUnbracedNextToAConditionalDirective` | FMT-SWITCH-010, FMT-SWITCH-014 | `AssertRuleResult` | fails |
| `SectionWithAVariableOfALoopOrAUsingIsBracedNextToAConditionalDirective` | FMT-SWITCH-010, FMT-SWITCH-014 | `AssertRuleResult` | passes |
| `SectionWithADeclarationInAnInnerScopeIsBracedNextToAConditionalDirective` | FMT-SWITCH-010, FMT-SWITCH-014 | `AssertRuleResult` | passes |
| `LocalFunctionStaysUnbracedNextToAConditionalDirectiveInASectionInFrontOfIt` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `OutVariableStaysUnbracedNextToAConditionalDirectiveInABlockOfALaterSection` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `LocalStaysUnbracedNextToAConditionalDirectiveInFrontOfTheClosingBraceOfTheSwitch` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `ConditionalDirectiveInTheHeaderOfTheSwitchDoesNotKeepALocalUnbraced` | FMT-SWITCH-010 | `AssertRuleResult` | passes |
| `BracedSectionKeepsItsBracesNextToAConditionalDirective` | FMT-SWITCH-010, FMT-SWITCH-009 | `AssertRuleResult` | passes |
| `CompiledConditionalDirectivesInsideASectionKeepItUnbraced` | FMT-SWITCH-010, FMT-SWITCH-003 | `AssertRuleResult` | fails |
| `FinallyThatIsCompiledFromAGroupKeepsItsSectionUnbraced` | FMT-SWITCH-010 | `AssertRuleResult` | fails |
| `CompiledUsesOfALocalAndALabelInAGroupLeaveTheWholeSwitchUnbraced` | FMT-SWITCH-010, FMT-SWITCH-011, FMT-SWITCH-014 | `AssertRuleResult` | passes |
| `SectionThatDeclaresALocalInAYieldReturnStaysUnbracedNextToAConditionalDirective` | FMT-SWITCH-010, FMT-SWITCH-014 | `AssertRuleResult` | fails |
| `SectionThatDeclaresALocalInAReturnStaysUnbracedNextToAConditionalDirective` | FMT-SWITCH-010, FMT-SWITCH-014 | `AssertRuleResult` | fails |
| `VerifyFixLeavesASwitchSectionWithAConditionalDirectiveInTheLambdaBlockUnbraced` (LF, CRLF) | FMT-SWITCH-010 | `VerifyCodeFixWithEndOfLine` | fails |

Every failure is an output mismatch on the first pass: today's output braces a section the test expects unbraced (22 formatter tests, and the RH5205 test for LF and CRLF). No failure comes from a syntax error, an unsupported shape, or unrelated layout. The passing tests are the other sides of the conditions.

## How the expected values were derived

- The first nine formatter tests are the FMT-SWITCH-010 examples, input and output copied from the spec. The RH5205 test is input and after of change doc item 6.
- In the other tests, each braced section is today's output of the input, and each unbraced section is today's output of the same section in the same switch with a cross-section `goto` in front (FMT-SWITCH-011). The production code was not patched. The section left unbraced in the nested switch was written by hand.
- `scripts/compile-fixture.sh`: every input I wrote, and every expected output (the spec's included), compiles with no symbol and with `X`, `Y`, `X` and `Y`, and `DEBUG` defined.
- Each expected output, formatted again with that `goto` in front, did not change, except the hand-written nested section, which today's code braces.

## Existing tests

No existing test was changed. I scanned every raw string in `tests/` that holds a `switch`, a conditional directive, and a braced section (12, in `MemberGapDirectiveBlankLineTests`, `SwitchSectionDirectiveBlankLineTests`, `SwitchCaseBraceRequirementTests`, `BracedSwitchSectionCommentLayoutTests`, and the RH7501 and RH5010 analyzer tests): none asserts an output the change alters. The braces either stand in the input or belong to a section for which no condition holds. A string built by code is not covered by the scan.

## Not covered, and why

- First condition (a directive in front of a label or a statement): unchanged, pinned by `SectionWithDirectiveStaysUnbracedWhileTheOthersAreBraced` and `SectionWithActiveDirectiveStaysUnbracedWhileTheOthersAreBraced`.
- An `#if` behind a labeled `if` (`foo: if (b) ...`): the label meets the fourth condition too, so the output cannot tell the third one apart.
- A field with the name of the hidden local: the same input shape as the example of a later section, since the formatter reads no symbol.
- `using` or `lock` around the `if` or `try` that ends the section: the third condition refers to FMT-STRUCT-003, whose owners `EmbeddedStatementConditionalDirectiveTests` pins; here a `while` and an `else` are covered.
- Comments alone in the gaps: `BracedSwitchSectionCommentLayoutTests` pins that they do not keep a section unbraced.
- Other directives that are not conditional, such as `#nullable`: `#pragma` stands for them.
- Node-level entry points beyond RH5205: every token and directive a condition reads lies between the braces of the switch, so a target that holds the switch holds them all.
- Fix All: no provider changes; `GetFixAllScenario` of RH5205 stays.
- Classes that cannot apply: FC-038 to FC-043 (no shape is declared unsupported), FC-018 and FC-036 (no rename), FC-013 and FC-014 (no rule reports section braces).
- FC-046, a time-bounded test: none written. The third and fourth conditions add a check per section over the switch; the auditor judges their cost.

## Commands

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~SwitchCaseBrace"`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5205StatementLambda"`
- `scripts/test.sh --project architecture`

Results on this tree: formatter classes with switch directives 202 passed, 22 failed (all listed above); RH5205, RH7501, and RH5010 classes 297 passed, 2 failed (the RH5205 test); architecture 368 passed.

## Follow-up candidates

_None._
