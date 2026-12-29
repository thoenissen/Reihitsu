Role: test implementer
Commit: 6d764a25333a0d92117fe3e9f80a2847a79b2a6a
Verdict: tests written (both issues)

The prompt carried no intended fix, cause, or hoped-for verdict.

## thoenissen/Reihitsu#1154

### Tests

`RS` is the new class `tests/Reihitsu.Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineRecordStructTests.cs`. "Fails" means: 0 diagnostics today where the test marks one or more; no failing test fails for another reason. Every test runs under LF and CRLF, except `GetFixAllScenario`, which runs once.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RS `ClausesOnTheHeaderLineAndInTheColumnOfTheDeclarationAreReportedAndFixed` | RH5110-001, RH5110-003 (example of -001) | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RS `SeveralClausesOnTheHeaderLineAreReportedOnceAndEachIsMoved` | RH5110-002, RH5110-003 (example of -003) | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RS `ColumnOfAClauseIsMeasuredFromTheFirstModifierOfANestedRecordStruct` | RH5110-001, RH5110-003 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RS `SecondClauseBehindACorrectlyPlacedFirstClauseIsReportedAndFixed` | RH5110-001, RH5110-002, RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails |
| RS `ClauseWithTheOpeningBraceOnItsLineIsReportedWithoutCodeFix` | RH5110-001, RH5110-003 (output change 3) | `VerifyNoCodeFixIsOffered` | fails |
| RS `ColumnOfAClauseIsJudgedBelowAnEndOfLineCommentAndADirective` | RH5110-001, RH5110-003 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RS `ClauseBehindACommentThatStartsItsLineIsJudgedByTheColumnOfTheComment` | RH5110-001, RH5110-003, SHARED-COMMENT-011 | `VerifyCodeFixWithEndOfLine` | fails |
| RS `ClauseBehindACommentOnTheHeaderLineIsReportedWithoutCodeFix` | RH5110-006, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| RS `RecordStructBehindAFieldOnItsLineIsReportedAndGetsALineOfItsOwn` | RH5110-003, RH5110-006, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| RS `GetFixAllScenario` (run by `FixAllCorrectsEveryDiagnostic`): a record struct, a record, and a struct | no tag; FC-008 | `BatchCodeFixTestsBase` | fails |
| RS `RecordStructDirectlyBehindCommentTextIsNotReported` (5 rows) | RH5110-006 | `Verify` | passes; guards the unreported side |
| `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineTextAroundTheSemicolonTests.CommentInFrontOfTheSemicolonStaysForEveryKindOfTypeWhenTheBodyIsLaidOut`: 2 new rows, `record struct K<T>` | RH5110-003, FMT-STRUCT-031 (existing tags) | `VerifyCodeFixWithEndOfLine` | new rows fail |
| `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineFormatterTests.VerifyFormatterFixesRecordStructViolations` | RH5110-001, FMT-BREAK-023, FMT-INDENT-017; FC-010, FC-013 | `VerifyFormatter` | fails |

Results on the unchanged code:

- `--project analyzer --filter "FullyQualifiedName~RH5110"`: 22 failed, 479 passed. The 22 are the rows marked "fails" above: 9 RS tests x 2, the Fix All scenario, 2 semicolon rows, 1 formatter test.
- `--project architecture`: 368 passed.
- Fixture check: temporary copies of RS and of the formatter test class with `record struct` written as `record` (`readonly` as `sealed`) all passed today, so the fixtures compile and their expected layouts are what the rule and the formatter already do for a record class. The copies are deleted. The expected values come from the requirements, not from that run.

### Not covered, and why

- **Existing tests that assert a changed output:** none. No test in the test projects asserts that RH5110 is silent on a record struct, so none was changed.
- **Formatter output for a record struct alone:** pinned by `ConstraintClauseWhereJoinTests` (row "Record struct") and `ConstraintClauseAlignmentTests`.
- **RH5110-004 and the label half of RH5110-006:** a type declaration cannot stand in an interpolation or behind a label.
- **Shapes the formatter refuses, tabs, kept code around the clauses, code that cannot keep its lines:** pinned for other kinds in the `CodeAroundTheClauses`, `AnotherBuild`, and `TextAroundTheSemicolon` classes. The code fix works from the clause and the common type base and does not change (`02-skeptic.md`, *Surfaces*); the semicolon rows add the record struct to the one list by kind.
- **Documentation-comment ownership, removed tokens, built tokens, ordering moves, converted type, cost, tab width, FC-038 to FC-043:** the change touches no rewrite, no type reading, no walk, and no unsupported shape.
- **Disabled text and a `/** */` comment in front of `where`:** the tests cover a `#pragma`, a `//`, and a `/* */` comment for the record struct; the analyzer judges the gap in `AnalyzeConstraintClauses`, which every existing handler calls and which does not read the kind.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110"
scripts/test.sh --project architecture
```

### Output questions

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1844

The same change as thoenissen/Reihitsu#1154, so its tests, results, exclusions, and commands above hold for it. Follow-up candidates: _None._
