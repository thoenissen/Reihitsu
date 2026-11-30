Role: test implementer
Commit: c1b3294
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from RH0001-008, RH0001-009, SHARED-LIMIT-001, and the change doc's *Visible output changes*. None comes from patched code. Columns were counted on the fixture text. Spans of the new "appears more than once" diagnostics are asserted with `WithSpan` over the property name without its quotes, as `GetPropertyNameSpan` reports every other name diagnostic. For the escaped name, the span covers the escaped spelling as written: 33 characters.

All tests were run on the unchanged production code (c1b3294 plus these test files): 48 fail, and every failure is the spec's expected-versus-actual difference. The failure reasons are a missing repeat diagnostic (count mismatch), today's diagnostic inside a later occurrence (for example the unknown `maximumFileLines` at column 107, the range error on `0` at column 63, "must be a JSON object" at column 53), or the later value in effect (RH2008, RH2009, RH2111, RH4009). None of the failures is a compile error or an unrelated layout difference. The neighbour tests (unchanged output) pass on the unchanged code. `scripts/test.sh --project architecture` passes, 281 of 281. `EveryRequirementOfAnEnforcedSpecIsCovered`, which failed for RH0001-008 and RH0001-009 in `05-spec-author.md`, is now green.

Files:
- `tests/Reihitsu.Analyzer.Test/Analyzer/RH0001ConfigurationFileMustBeValidAnalyzerTests.cs`: new tests and a new helper overload `InvalidConfiguration(string message, int line, int column, int endColumn)` (`WithSpan`).
- `tests/Reihitsu.Analyzer.Test/Design/RH2008MethodsShouldNotExceedTheLineLimitAnalyzerTests.cs`
- `tests/Reihitsu.Analyzer.Test/Design/RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests.cs`
- `tests/Reihitsu.Analyzer.Test/Design/RH2111TypesShouldNotExceedTheLineLimitAnalyzerTests.cs`
- `tests/Reihitsu.Analyzer.Test/Naming/RH4009NamespaceNotAllowedAnalyzerTests.cs`: new tests and a helper `VerifyWithConfiguration(testCode, configuration)`.

The escaped fixture holds the six characters `e` inside a C# raw string literal. I checked the bytes with `rg -c 'u0065'` on the file, because the tool decoded it on the first write (FC-033).

## Tests

All tests are in `Reihitsu.Analyzer.Test`. "Fails now" means it fails on the unchanged code and must pass after the change. "Passes now" means a guard against over-reporting.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH0001…Tests.NamingSettingWrittenTwiceIsReportedOnSecondName | RH0001-008 | `Verify` (VerifyConfiguration) | fails now |
| RH0001…Tests.NamingSettingWrittenThreeTimesIsReportedOnEveryLaterName | RH0001-008; FC-026 | `Verify` | fails now |
| RH0001…Tests.SettingNameWrittenWithJsonEscapeIsRepeatedSetting | RH0001-008; FC-033, FC-022 | `Verify` | fails now |
| RH0001…Tests.DesignSettingWrittenTwiceIsReportedOnSecondName (5 rows, one per limit) | RH0001-008; FC-016 | `Verify` | fails now |
| RH0001…Tests.InvalidValueOfLaterSettingIsNotValidated | RH0001-008, RH0001-009 | `Verify` | fails now |
| RH0001…Tests.InvalidValueOfFirstSettingIsValidatedNextToLaterValidValue | RH0001-008, RH0001-009; FC-003 | `Verify` | fails now |
| RH0001…Tests.DesignSettingWrittenThreeTimesIsReportedOnEveryLaterName | RH0001-008; FC-026 | `Verify` | fails now |
| RH0001…Tests.CopyrightTextWrittenTwiceIsReportedOnSecondName | RH0001-008; FC-016 | `Verify` | fails now |
| RH0001…Tests.PlaceholderSettingWrittenTwiceIsReportedOnSecondName | RH0001-008; FC-016 | `Verify` | fails now |
| RH0001…Tests.NonAsciiCharacterBeforeRepeatedSettingDoesNotShiftLocation | RH0001-002, RH0001-008 | `Verify` | fails now |
| RH0001…Tests.InvalidFirstCopyrightTextLeavesSettingWithoutValue | RH0001-008, RH0001-009 | `Verify` | fails now |
| RH0001…Tests.InvalidFirstNamingSettingIsValidatedNextToLaterValidValue | RH0001-008, RH0001-009 | `Verify` | fails now |
| RH0001…Tests.DesignSectionWrittenTwiceIsReportedOnSecondName | RH0001-008; FC-016 | `Verify` | fails now |
| RH0001…Tests.NamingSectionWrittenTwiceIsReportedOnSecondName | RH0001-008; FC-016 | `Verify` | fails now |
| RH0001…Tests.CopyrightSectionWrittenTwiceIsReportedOnSecondName | RH0001-008; FC-016 | `Verify` | fails now |
| RH0001…Tests.LaterCopyrightSectionIsNotMergedIntoFirst | RH0001-008, RH0001-009 | `Verify` | fails now |
| RH0001…Tests.DesignSectionWrittenThreeTimesIsReportedOnEveryLaterName | RH0001-008; FC-026 | `Verify` | fails now |
| RH0001…Tests.UnknownSettingInLaterDesignSectionIsNotReported | RH0001-009 | `Verify` | fails now |
| RH0001…Tests.LaterDesignSectionThatIsNotObjectIsReportedOnlyAsRepeated | RH0001-009 | `Verify` | fails now |
| RH0001…Tests.SettingRepeatedInsideLaterSectionIsNotReported | RH0001-009 | `Verify` | fails now |
| RH0001…Tests.ProblemsInLaterNamingSectionAreNotReported | RH0001-009; FC-016 | `Verify` | fails now |
| RH0001…Tests.ProblemsInLaterCopyrightSectionAreNotReported | RH0001-009; FC-016 | `Verify` | fails now |
| RH0001…Tests.FirstSectionThatIsNotObjectIsReportedNextToLaterObject (`design`, `naming`, `copyright`) | RH0001-008, RH0001-009; FC-003 | `Verify` | fails now |
| RH0001…Tests.SettingRepeatedOnLaterLineIsReportedOnThatLine (LF, CRLF) | RH0001-008 | `Verify` | fails now |
| RH0001…Tests.SameNameInDifferentObjectsIsNotRepeated | RH0001-008; FC-002 ("in one section") | `Verify` | passes now |
| RH0001…Tests.UnknownSettingWrittenTwiceIsReportedOnlyAsUnknown (`naming`, `design`) | RH0001-008; FC-002 ("known") | `Verify` | passes now |
| RH0001…Tests.UnknownSectionWrittenTwiceIsReportedOnlyAsUnknown | RH0001-008; FC-002 | `Verify` | passes now |
| RH0001…Tests.SettingNameDifferingInCaseIsNotRepeated | RH0001-008; FC-002 ("case-sensitive") | `Verify` | passes now |
| RH0001…Tests.PlaceholderSettingsDifferingInCaseAreValid | RH0001-008; FC-002 | `Verify` | passes now |
| RH0001…Tests.RepeatedArrayEntryIsValid | RH0001-008 | `Verify` | passes now |
| RH0001…Tests.ReservedFileNameWrittenTwiceIsReportedOnlyAsReserved | RH0001-008 | `Verify` | passes now |
| RH0001…Tests.NameRepeatedInsideUnknownSectionIsNotReported | RH0001-008 | `Verify` | passes now |
| RH0001…Tests.NameRepeatedInsideWrongTypedValueIsNotReported | RH0001-008 | `Verify` | passes now |
| RH0001…Tests.NameRepeatedInsideArrayEntryIsNotReported | RH0001-008 | `Verify` | passes now |
| RH2008…Tests.FirstOccurrenceOfRepeatedSettingHoldsTheLimit (6 rows: `2,0`; `2,80`; `2,50,80`; section `2` then `80`; section `2` then `80` + unknown; three sections `2`/`50`/`80`) | SHARED-LIMIT-001, RH0001-009; FC-017, FC-026 | `Verify` (VerifyLines) | fails now |
| RH2008…Tests.LaterOccurrenceOfRepeatedSettingDoesNotTakeEffect (3 rows: `0,2`; `"design": 1` then section; `maximumTypeLines` section then `maximumMethodLines: 2`) | SHARED-LIMIT-001, RH0001-009; FC-017 | `Verify` | fails now |
| RH2009…Tests.FirstOccurrenceOfRepeatedComplexityLimitHoldsTheLimit | SHARED-LIMIT-001, RH0001-009; FC-017 | `Verify` (VerifyComplexity) | fails now |
| RH2111…Tests.LimitOfLaterDesignSectionDoesNotTakeEffect (2 rows) | SHARED-LIMIT-001, RH0001-009; FC-017 | `Verify` (VerifyLines) | fails now |
| RH2111…Tests.FirstOccurrenceOfRepeatedTypeLimitHoldsTheLimit | SHARED-LIMIT-001, RH0001-009; FC-017 | `Verify` | fails now |
| RH4009…Tests.FirstOfRepeatedAllowListsTakesEffect | RH0001-009; FC-017 | `Verify` (VerifyWithConfiguration) | fails now |
| RH4009…Tests.FirstOfThreeRepeatedAllowListsTakesEffect | RH0001-009; FC-026 | `Verify` | fails now |
| RH4009…Tests.AllowListOfFirstNamingSectionTakesEffect | RH0001-009 | `Verify` | fails now |
| RH4009…Tests.InvalidFirstAllowListLeavesRuleInactive | RH0001-009, RH4009-001 | `Verify` | fails now |

`RH0001…Tests` stands for `Reihitsu.Analyzer.Test.Analyzer.RH0001ConfigurationFileMustBeValidAnalyzerTests`. The others are `Reihitsu.Analyzer.Test.Design.RH2008MethodsShouldNotExceedTheLineLimitAnalyzerTests`, `…RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests`, `…RH2111TypesShouldNotExceedTheLineLimitAnalyzerTests`, and `Reihitsu.Analyzer.Test.Naming.RH4009NamespaceNotAllowedAnalyzerTests`.

Coverage of the skeptic's candidates (03-skeptic.md, *Candidate inputs*):
- 1 (seven cells, one per loop): naming setting, five design limits, `copyrightText`, `company`, and the sections `copyright`, `design`, and `naming`.
- 2 (three distinct values): settings `40/50/80` and `A/B/C`, sections `40/50/80`, and the RH2008/RH4009 value in effect.
- 3: the escaped name test.
- 4: the non-ASCII test.
- 5 and 6: covered in RH0001 and RH2008.
- 7: covered in RH0001 and RH4009.
- 8: `InvalidFirstCopyrightTextLeavesSettingWithoutValue`.
- 9: the four "later section not read" tests, one per section loop plus `"design": 1`.
- 10: `LaterCopyrightSectionIsNotMergedIntoFirst`.
- 11: the neighbour tests.
- 12: the RH4009 tests.
- 14: the RH2008 rows.
- 13 (RH8402): see below.

## Scenarios (bug fix)

_N/A_: behavior change.

## Not covered, and why

- **RH8402 silenced by a repeat (candidate 13; change doc entries for `company` A/B, the two `copyright` sections, and `design` `40, 80`).** No new test, under `coverage-first.md`. That any RH0001 problem silences RH8402 and its code fix is pinned by `RH8402…Tests.ConfigurationWithProblem` and `ConfigurationWithInvalidDesignSetting`. That a repeat is an RH0001 problem is pinned by the new RH0001 tests above (`PlaceholderSettingWrittenTwiceIsReportedOnSecondName`, `CopyrightSectionWrittenTwiceIsReportedOnSecondName`, `DesignSettingWrittenTwiceIsReportedOnSecondName`).
- **RH0001-009's `{ "design": { "maximumTypeLines": 1, "maximumTypeLines": 2 } }` as an RH0001 diagnostic**: covered by the `maximumTypeLines` row of `DesignSettingWrittenTwiceIsReportedOnSecondName` (values 40/80, the same loop and the same name). Its value in effect (1) is asserted by `RH2111…FirstOccurrenceOfRepeatedTypeLimitHoldsTheLimit`.
- **RH2009 and RH2111 for test-project limits (`maximumTestMethodLines`, `maximumTestTypeLines`)**: the repeat diagnostic for each is covered by the `DesignSettingWrittenTwice…` rows. The value in effect is read from the same design section object as the production limits, through `ConfiguredLimitUtilities`. One consumer test per section shape was judged enough. That is not a one-call-site proof. If the auditor wants the cell, it is one DataRow in RH2008/RH2111 with `build_property.IsTestProject = true`.
- **Failure classes that cannot reach the change**: FC-004 to FC-014, FC-018 to FC-021, FC-023 to FC-025, FC-027 to FC-030, FC-036, and FC-038 to FC-044. The input is JSON read by `ConfigurationManager`. There is no C# syntax, trivia, code fix (RH0001 has none; `VerifyNoCodeFixIsOffered` pins that), formatter phase, rename, or unsupported shape. FC-031 (stale XML documentation of the `Parse*` methods) concerns production code, so it is for the implementer and auditor. FC-032, FC-035, and FC-037 do not apply to tests written before the change.
- **Matrices**: only *Picking the last element* applies (first occurrence picked by position). Its cells: one occurrence is pinned by the existing valid-configuration tests (`ValidConfiguration`, `DesignSectionWithEverySettingIsValid`, …). Two and three occurrences with distinct values are covered for settings and sections. The "same element written twice" cell is `CopyrightSectionWrittenTwiceIsReportedOnSecondName` (equal sections). The other catalog matrices concern C# tokens, trivia, nodes, documentation comments, or `SyntaxFactory`. None applies.
- **Existing tests whose asserted output the change alters**: none. `rg -n -P '"(\w+)"\s*:.*"\1"\s*:' tests` finds only the new tests. The skeptic's multi-line `rg -U -P` over `tests/` found no repeated name before this run. No existing test was changed.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH0001ConfigurationFileMustBeValidAnalyzerTests|FullyQualifiedName~RH2008MethodsShouldNotExceedTheLineLimitAnalyzerTests|FullyQualifiedName~RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests|FullyQualifiedName~RH2111TypesShouldNotExceedTheLineLimitAnalyzerTests|FullyQualifiedName~RH4009NamespaceNotAllowedAnalyzerTests"
scripts/test.sh --project architecture
```

On the unchanged code, the first command reports 48 failed and 500 passed. The 48 are exactly the "fails now" rows. `UnknownSettingInLaterDesignSectionIsNotReported` is one of them.

## Follow-up candidates

_None new._ The lone-surrogate candidate is already in `00-lead.md`.
