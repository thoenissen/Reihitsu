Role: test implementer
Commit: 899ccdc1 — the tree the tests were written on; they are in the commit of this handover
Verdict: tests written

The Analyzer test project does not compile on this commit: the new classes name `RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzer` and `RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyCodeFixProvider`, the code owners of the spec, which do not exist yet. `Reihitsu.ArchitectureTests` references that project, so it does not compile either.

Every expected value comes from the spec or a maintainer answer. To watch the tests run, I used a throwaway clone outside the repository, since deleted, with two stand-ins for the rule:

- **Reports nothing:** 80 of the 205 tests in the filter below fail, each because an expected RH6028 is not reported; none fails on a compile error or unrelated layout.
- **A copy of RH6021 on the constraint clause that skips a missing colon:** all 205 pass, and `--project architecture` passes (375).
- **The same copy without the check for a missing colon:** the eight rows of `AColonThatIsNotWrittenIsNotReported` and both of `SpecExampleAWrittenColonWithoutAConstraintIsReportedAndFixed` fail, nothing else.

## Tests

"Fails" means: fails until the rule exists, because RH6028 is not reported. "Guard" means: asserts silence, so a rule that reports nothing passes it.

`A` is `tests/Reihitsu.Analyzer.Test/Formatting/RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzerTests.cs` (new, `BatchCodeFixTestsBase`), `F` is `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyFormatterTests.cs` (new, `FormatterTestsBase`).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A.`SpecExampleColonsOfEveryDeclarationAreReportedAndFixed` | RH6028-001, RH6028-003, RH6028-004; FC-016, FC-027 | `VerifyFixAllInOneIterationWithEndOfLine` | Fails |
| A.`SpecExampleColonsOfAUnionAndAnExtensionBlockAreReportedAndFixed` | RH6028-001, RH6028-004; FC-016 | `VerifyFixAllInOneIterationWithEndOfLine` | Fails |
| A.`ColonInFrontOfFurtherConstraintsIsReportedAndFixed` (4 rows: `new()`, `class?`, `default`, no body) | RH6028-001, RH6028-004; FC-027 | `Verify` | Fails |
| A.`AGapOtherThanOneSpaceIsReportedAndBecomesOneSpace` (14 rows) | RH6028-001, RH6028-003, RH6028-004; FC-003 | `VerifyCodeFixWithEndOfLine` | Fails |
| A.`ATabAnywhereInAGapIsReportedAndWithholdsTheFix` (6 rows) | RH6028-001, RH6028-004, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | Fails |
| A.`SpecExampleATabWithholdsTheFixUntilItIsReplaced` | RH6028-001, RH6028-004, SHARED-FIX-015 | both of the above | Fails |
| A.`SpecExampleOneSpaceALineBreakOrACommentOnEachSideIsNotReported` | RH6028-002 | `Verify` | Guard |
| A.`ColonsOfOtherConstructsAreNotReported` | RH6028-002 | `Verify` | Guard |
| A.`WhitespaceInFrontOfALineBreakIsNotReported` | RH6028-002; FC-003 | `Verify` | Guard |
| A.`AColonThatIsNotWrittenIsNotReported` (8 rows) | RH6028-002 | `Verify`, compiler diagnostics off | Guard |
| A.`SpecExampleAWrittenColonWithoutAConstraintIsReportedAndFixed` | RH6028-001, RH6028-002, RH6028-004 | `Verify`, compiler diagnostics off | Fails |
| A.`AWrittenColonWithoutATypeParameterIsReportedAndFixed` | RH6028-001, RH6028-004 | `Verify`, compiler diagnostics off | Fails |
| A.`SpecExampleTheFixPutsOneSpaceOnEachReportedSide` | RH6028-001, RH6028-003, RH6028-004; FC-007, FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | Fails |
| A.`SpecExampleACommentOrDirectiveOnAnotherLineKeepsTheFix` | RH6028-005, SHARED-SPACING-002, SHARED-GAP-001 | `VerifyFixAllInOneIterationWithEndOfLine` | Fails |
| A.`SpecExampleACommentOnTheLineOfTheColonWithholdsTheFix` | RH6028-001, RH6028-005, SHARED-SPACING-002, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | Fails |
| A.`TriviaInFrontOfAColonOnALaterLineIsKept` (9 rows) | RH6028-004, RH6028-005, SHARED-GAP-001; FC-004, FC-005, FC-019, FC-020, FC-021 | `VerifyCodeFixWithEndOfLine` | Fails |
| A.`TriviaOnALaterLineBehindTheColonIsKept` (9 rows) | the same as the row above | `VerifyCodeFixWithEndOfLine` | Fails |
| A.`ACommentAnywhereOnTheLineOfTheColonWithholdsTheFix` (7 rows) | RH6028-001, RH6028-005, SHARED-FIX-017; FC-021 | `VerifyNoCodeFixIsOffered` | Fails |
| A.`AClauseInDisabledTextIsKept` | RH6028-004, RH6028-005; FC-020 | `VerifyCodeFixWithEndOfLine` | Fails |
| A.`FixAllCorrectsEveryDiagnostic` (inherited; scenario: three constraint colons on one line) | SHARED-FIX-001, SHARED-FIX-002 (tags of the base); FC-008, FC-023, FC-026 | `GetFixAllScenario` | Fails |
| F.`VerifyFormatterWritesOneSpaceForEveryReportedGap` (7 rows) | RH6028-001, FMT-SPACE-009; FC-013 | `VerifyFormatter` | Fails |
| `SpacingRulesTogetherTests.FixesOfBothRulesSpaceABaseListColonAndConstraintColonsOnOneLine` (new) | RH6021-001, RH6021-004, RH6028-001, RH6028-002, RH6028-004; FC-026 | `VerifyFixes` | Fails |
| `SpacingNextToCommentsTests`: one RH6028 row in each of the four tests that hold RH6021 rows | SHARED-SPACING-001 (two tests), SHARED-SPACING-002 (two tests) | existing helpers | Fails |
| `RuleSeverityTests.EditorConfigReportsLayoutOrSpacingRuleAsWarning`: row RH6028 (`Reihitsu.SelfHosting.Test`) | none | existing helper | Fails until `.editorconfig` enables RH6028 |

Every test of `A` except `ColonInFrontOfFurtherConstraintsIsReportedAndFixed`, `ATabAnywhereInAGapIsReportedAndWithholdsTheFix`, `ColonsOfOtherConstructsAreNotReported`, `AWrittenColonWithoutATypeParameterIsReportedAndFixed`, and the inherited one runs under LF and CRLF, and so do `F` and both shared classes.

No existing test asserts an output this change alters, so none was rewritten.

## Scenarios (bug fix)

_N/A._ New rule.

## Not covered, and why

- The gap the formatter writes for this colon: pinned by `ConstraintClauseColonSpacingTests`.
- RH6021 reports and fix results, its silence on the constraint colon included: pinned by `RH6021ColonsMustBeSpacedCorrectlyAnalyzerTests`.
- Title, message, rule page heading, and README row: pinned by `AnalyzerPackageMetadataTests`; resources by `AnalyzerResourcesTests` and `CodeFixResourcesTests`.
- A comment next to the colon in every other form, with every kind of whitespace, and with documentation comments not parsed: the RH6028 rows of `SpacingNextToCommentsTests`.
- A top-level local function and a nested type: the same `TypeParameterConstraintClauseSyntax` of a local function and of a type as in the spec example; the spec decides by the clause, not by its owner.
- FC-006, FC-022, FC-024, FC-025, FC-036, FC-018: the fix writes whitespace only and changes no token. FC-029: no key/value pair. FC-030: the whole-text comparison of each fix test shows any edit outside the gap. FC-010 to FC-012, FC-028: no formatter change. FC-038 to FC-043: no unsupported shape. FC-045: no types are read. FC-046: one node, constant work.
- The matrices for removed tokens, documentation-comment ownership, built tokens, picking the last element, converted types, anchor tokens, and ordering fixes: their conditions do not hold.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH6028|FullyQualifiedName~RH6021|FullyQualifiedName~SpacingNextToCommentsTests|FullyQualifiedName~SpacingRulesTogetherTests"
scripts/test.sh --project selfhosting --filter "Name~EditorConfigReportsLayoutOrSpacingRuleAsWarning"
scripts/test.sh --project architecture
```

My filter left out RH6021, whose tests this commit does not touch. My runs took place in the clone and are not in the timing log.

## Follow-up candidates

_None._
