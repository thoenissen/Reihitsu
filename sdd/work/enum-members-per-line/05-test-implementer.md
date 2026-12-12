Role: test implementer
Commit: a5ff9a0
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the spec examples of FMT-BREAK-065, FMT-BREAK-038 and RH5404-003, from the change doc's RH5110 example, and, for the parts of a fixture that this change does not touch (braces, indentation, the blank lines around `#region`, documentation-comment relocation), from today's output of `scripts/format.sh` on the unchanged production code (`/tmp/ti/orig`, `/tmp/ti/g`). Each such fixture differs from today's output only in the member line starts the specs add. No expected value was taken from patched code.

## Tests

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/EnumMemberLineStartTests.cs` (helper `AssertRuleResult`: LF and CRLF, second pass, and the stability check of each phase run alone):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RequirementExampleEveryEnumMemberStartsItsOwnLine` | FMT-BREAK-065 | `AssertRuleResult` | fail |
| `RequirementExampleValuesAttributeListsAndCommentsAroundCommas` | FMT-BREAK-065, FMT-BREAK-027 | `AssertRuleResult` | fail |
| `RequirementExampleLineBreakInsideAMultiLineCommentDoesNotCount` | FMT-BREAK-065 | `AssertRuleResult` | fail |
| `RequirementExampleDocumentationCommentBehindTheCommaKeepsItsBlankLine` (Parse, Diagnose) | FMT-BREAK-065; FC-040 | `AssertRuleResult` | pass (the other side) |
| `RequirementExampleMembersOfAnInactiveBranchStayAsWritten` | FMT-BREAK-065; FC-020 | `AssertRuleResult` | fail |
| `MembersOfAnActiveBranchStartTheirOwnLines` | FMT-BREAK-065; FC-020 | `AssertRuleResult` | fail |
| `MembersBetweenPragmaDirectivesStartTheirOwnLines` | FMT-BREAK-065; FC-020 | `AssertRuleResult` | fail |
| `MembersAroundARegionStartTheirOwnLines` | FMT-BREAK-065; FC-020 | `AssertRuleResult` | fail |
| `EndOfLineCommentBehindTheLastMemberMovesWithIt` | FMT-BREAK-065; FC-021 | `AssertRuleResult` | fail |
| `LastMemberWithARemovedTrailingCommaStartsItsOwnLine` | FMT-BREAK-065; FC-004 | `AssertRuleResult` | fail |
| `AttributeListsOfAMemberBehindACommaStartTheirOwnLines` | FMT-BREAK-065, FMT-BREAK-027 | `AssertRuleResult` | fail |
| `OneAndTwoMembersStartTheirOwnLines` (one member, two members) | FMT-BREAK-065; *Picking the last element* | `AssertRuleResult` | one: pass (boundary); two: fail |
| `MembersStartTheirOwnLinesInEveryParent` (top-level statements, block namespace, file-scoped namespace, struct, record, record struct, interface, underlying type with operator values) | FMT-BREAK-065; FC-016, FC-027, FC-026 | `AssertRuleResult` | fail |
| `DelimitedCommentBehindTheCommaTrailsItInDocumentationModeNone` | FMT-BREAK-065; FC-040 | `AssertRuleResult` | fail |
| `DocumentationCommentInFrontOfAnAttributeListBehindTheCommaKeepsDocumentingItsMember` (Parse, Diagnose) | FMT-BREAK-065; *Documentation-comment ownership* | `AssertRuleResult` | fail |
| `DelimitedCommentInFrontOfAnAttributeListTrailsTheCommaInDocumentationModeNone` | FMT-BREAK-065, FMT-BREAK-027; FC-040 | `AssertRuleResult` | fail |
| `SingleLineDocumentationCommentBehindTheCommaLeadsTheMemberBelowIt` (Parse, Diagnose) | FMT-BREAK-065; *Documentation-comment ownership* | `AssertRuleResult` | pass (the other side) |
| `SingleLineDocumentationSyntaxBehindTheCommaStaysInDocumentationModeNone` | FMT-BREAK-065; FC-040 | `AssertRuleResult` (unchanged) | pass (the other side) |
| `RequirementExampleLeadingCommasBetweenEnumMembersEndTheMembersLine` | FMT-BREAK-038, FMT-BREAK-065 | `AssertRuleResult` | fail |
| `DocumentationCommentBehindALeadingEnumCommaLeadsTheMember` (Parse, Diagnose) | FMT-BREAK-038; FC-040 | `AssertRuleResult` | fail |
| `DelimitedCommentBehindALeadingEnumCommaMovesWithItInDocumentationModeNone` | FMT-BREAK-038, FMT-BREAK-065; FC-040 | `AssertRuleResult` | fail |
| `LeadingTrailingCommaKeptInFrontOfAConditionalDirectiveMovesBehindTheLastMember` | FMT-BREAK-038; FC-020 | `AssertRuleResult` | fail |
| `LeadingTrailingCommaWithoutADirectiveIsRemoved` | FMT-BREAK-038 | `AssertRuleResult` | fail |

New tests in existing files:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LongExpressionCostTests.EnumMembersOnOneLineGrowLinearly` (also asserts that all 500 members start their own line, LF and CRLF) | FC-046 | `AssertCostGrowsLinearly` | fail (layout assertion) |
| `LongExpressionCostTests.EnumMembersWithLeadingCommasGrowLinearly` | FC-046 | `AssertLeadingCommasMoveAtLinearCost` | fail (499 commas start a line) |
| `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifySpecificationExampleOfAnAttributeListBehindAnEnumCommaIsFixed` (LF, CRLF) | RH5404-003 | `VerifyCodeFixWithEndOfLine` | fail |
| `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyFixPutsEachEnumMemberOnItsOwnLineAndKeepsTheCommentBehindTheComma` (LF, CRLF) | RH5404-003; FC-004, FC-007 | `VerifyCodeFixWithEndOfLine` | fail |
| `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.VerifyFixPutsEachMemberOfANestedEnumOnItsOwnLine` (LF, CRLF) | RH5110-003, FMT-BREAK-065; FC-032 | `VerifyCodeFixWithEndOfLine` | fail |

Existing tests whose asserted output the change doc or the spec diff changes, rewritten to the new output:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `OneLineClassBodyMembersFullPipelineTests.KeepsEnumMembersOnSharedLine`, renamed `PutsEachEnumMemberOnItsOwnLine` and newly tagged | FMT-BREAK-065 | `AssertRuleResult` | fail |
| `LongExpressionLayoutTests.EnumMembersWithCommentAndBlankLinesAreNormalized` (`V2, V3` → two lines; summary updated) | (no tag, as before) | `AssertRuleResult` | fail |
| `DeclarationClosingBraceSemicolonRemovalTests.SemicolonsBehindOneLineBodiesAreRemoved` | FMT-STRUCT-031 (existing tag) | `AssertRuleResult` | fail |
| `RH5404…AnalyzerTests.VerifyFixLaysOutTypeDeclarations` and `…WithCarriageReturnLineFeed` (summaries updated) | RH5404-003 (existing tag) | `Verify` | fail |
| `RH5404…AnalyzerTests.VerifyFixRemovesTheSemicolonBehindAOneLineEnum` | RH5404-003, FMT-STRUCT-031 (existing tags) | `VerifyCodeFixWithEndOfLine` | fail |
| `RH5404…AnalyzerTests.VerifySpecificationExampleOfCommentBehindTheSemicolonOfAnEnumIsFixed` | RH5404-003, RH5404-004, FMT-STRUCT-031 (existing tags) | `VerifyCodeFixWithEndOfLine` | fail |
| `RH5404…AnalyzerTests.VerifyFixAllRemovesTheSemicolonBehindOneLineEnums` | RH5404-003, FMT-STRUCT-031 (existing tags); FC-008 | `Verify` (Fix All, two diagnostics) | fail |
| `RH5404…AnalyzerTests.VerifySpecificationExampleOfBracesOnDifferentLinesIsFixed` | RH5404-003, RH5404-005 (existing tags) | `VerifyEachCodeFixWithEndOfLine` | fail |
| `RH5404…AnalyzerTests.VerifyEveryKindWhoseFirstMemberSharesTheOpeningBraceLineIsReportedAndFixed` | RH5404-003, RH5404-005 (existing tags) | `VerifyEachCodeFixWithEndOfLine` | fail |
| `RH5404…AnalyzerTests.VerifyEnumTrailingCommaOnTheClosingBraceLineIsReportedAndFixed` | RH5404-003, RH5404-005 (existing tags) | `VerifyCodeFixWithEndOfLine` | fail |
| `RH5404…AnalyzerTests.FixKeepsTheCodeOfEnumMembers` (`A=1, B` → `A=1,` / `B`; summary updated) | RH5404-003, SHARED-FIX-013 (existing tags) | `VerifyCodeFixWithEndOfLine` | fail |
| `RH5404ElementMustNotBeOnSingleLineFormatterTests.VerifyFormatterFixesBracesThatShareTheirLineWithTheBody` | (no tag, as before); FC-013 | `VerifyFormatter` | fail |

Observed on head `a5ff9a0` (unchanged production code): formatter run 34 failed, 7 passed of 41 selected; the 7 passing are the other-side tests marked "pass" above plus the existing `EnumMembersGrowLinearly`. Analyzer run 23 failed of 200 selected, exactly the 23 data rows of the tests marked "fail" above. Every failure is an output mismatch in the enum member line starts only (`A, B` on one line, `A, [Obsolete] B`, comma-first commas left at the line start, `y */ B`). There is no compile error, no refusal, and no diagnostic mismatch. `scripts/test.sh --project architecture`: 295 passed; `EveryRequirementOfAnEnforcedSpecIsCovered` now finds FMT-BREAK-065. `RuleDocumentationExampleTests`: 2 passed.

Existing tests checked and left unchanged, because they assert no output the change alters:
- `RH5404…AnalyzerTests.VerifySpecificationExampleOfBracesThatShareNoLineWithTheBodyIsNotReported` (`enum G { A, B }`) is an analyzer-only report check (RH5404-005, the rule's non-goal).
- `RH5517FieldAttributesMustFollowPlacementRulesAnalyzerTests` (`A, [X]` / `B, C`, line 341): the RH5517 fix does not call the formatter (`02-skeptic.md`).
- `RH5111AssignmentsMustHaveProperLineBreaksLaterLineTests.VerifyEnumMemberBehindAnotherEnumMemberAndSeveralSpacesKeepsTheWrappedOperatorUnderTheValue` and `…OneSpaceBehindAnotherEnumMember…` keep their outputs: the target keeps its line and column (FMT-PIPE-017, wording change only).
- `ReihitsuFormatterNodeColumnTests` (enum targets): every member already starts its own line there.
- `UnsupportedListSeparatorCommentTests` (enum rows): refused by FMT-UNSUP-009.
- `TrailingCommaCommentOwnerTests`, `CommentBelowMultiLineTrailingBlockCommentTests`, `BlankLinePhaseDocumentationCommentTests`, `DelimitedDocumentationRelocationPhaseTests`, `DelimitedDocumentationRelocationTests`, `EndOfLineWhitespaceOwnerTests`, `EnumMemberValueLayoutTests`, `LongListPrecheckCostTests`: no enum members share a line in their expected outputs, or they run a single phase.

How I searched: `rg` over every test file that mentions `enum`, for expected-output lines with two members on one line, and for enums written on one line, raw strings and escaped `DataRow` strings alike.

## Scenarios (bug fix)

_N/A_ (behavior change).

## Not covered, and why

- **FC-028 / FC-041:** no caller passes an enum to `FormatNode` (`02-skeptic.md`). The RH5111 node-level path is pinned by the two RH5111 later-line tests named above.
- **Comma in front of a comment on a later line** (`A /* x⏎y */, B`, `A // c⏎, B`): refused by FMT-UNSUP-009, pinned by `UnsupportedListSeparatorCommentTests`.
- **Members already on their own lines stay** (stable valid code): pinned by `EnumMemberValueLayoutTests.OneLineEnumMemberStays`, by `/* c */ C` in the third requirement example, and by the many enum fixtures written one member per line. Empty enum: `StructuralTransformRequirementTests.EmptyEnumKeepsItsBraces`.
- **A comment on a line of its own between members:** pinned by `LongExpressionLayoutTests.EnumMembersWithCommentAndBlankLinesAreNormalized`. A multi-line comment behind a comma with the next member on its own line is pinned by `CommentBelowMultiLineTrailingBlockCommentTests.InsertsBlankLineBelowTwoLineTrailingBlockCommentBehindEnumMember`.
- **A `///` comment in front of an attribute list behind a comma:** a `///` comment ends its line, so the gap between the comma and the member's first token already holds a line break, and FMT-BREAK-065 inserts nothing there. A comment between two attribute lists documents nothing (CS1587).
- **A conditional-expression value as the multi-line form:** the gap FMT-BREAK-065 decides is the one between the comma and the next member's first token, whatever the value holds. The binary-operator value of the second example covers a member that ends on a later line than it starts.
- **Same element written twice (FC-026):** two enum members with the same name do not compile (CS0102). Repeated tokens on one line are covered by the `Underlying type and values` row (`C = A | B` behind `A` and `B`).
- **Not reached by the change:** FC-006, FC-018, FC-036 (no rename, no `SyntaxFactory`-built tokens, no fix code changes); FC-022 and FC-023 (literals and identifier kinds do not reach a member-start decision); FC-045 (no type reading); FC-038 to FC-043 (no shape declared unsupported).
- **FC-012:** covered by the phase-stability check inside `AssertRuleResult`.
- **FC-014:** the missing analyzer rule is follow-up candidate 2 of `00-lead.md`, not this run's work.
- **Cost on the analyzer path:** RH5404 and RH5110 reach the same pipeline through `ReihitsuFormatter`, so the formatter cost tests stand for them. No separate analyzer cost test was written.
- **The RH5404 fix's blank line in front of a delimited documentation comment** (`03-spec-author.md`, follow-up 1): an open output question, deliberately not pinned.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~EnumMemberLineStartTests|FullyQualifiedName~OneLineClassBodyMembersFullPipelineTests.PutsEachEnumMemberOnItsOwnLine|FullyQualifiedName~LongExpressionLayoutTests.EnumMembersWithCommentAndBlankLinesAreNormalized|FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests.SemicolonsBehindOneLineBodiesAreRemoved|FullyQualifiedName~LongExpressionCostTests.EnumMembers"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5404ElementMustNotBeOnSingleLine|FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.VerifyFixPutsEachMemberOfANestedEnumOnItsOwnLine"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksLaterLineTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._ The open candidates are in `00-lead.md`.
