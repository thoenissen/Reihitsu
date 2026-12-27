Role: test implementer
Commit: e9200b76
Verdict: tests written

Repair round 2, on row 11 of `Decisions taken`. The behavior exists, so every test passes on the production code of e9200b76. Test files, both under `tests/Reihitsu.Analyzer.Test/`: `Analyzer/RH0001ConfigurationFileMustBeValidAnalyzerTests.cs` (RH0001) and `Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.cs` (RH8402).

The existing RH0001 test `PlaceholderWhoseNameHoldsASpaceIsFilledIn` became `PlaceholderWhoseNameNeedsNoSettingIsFilledInWithOne`: its input is the row "Space" with the same expected diagnostic, next to four new rows. No other existing test changed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH0001 `PlaceholderWhoseNameNeedsASettingIsReportedWithoutOne` (4: `{my_key}`, `{_1}`, `{Z9}`, `{{my_key}}`) | RH0001-006 | `VerifyConfiguration`, exact message and position | pass |
| RH0001 `PlaceholderWhoseNameNeedsNoSettingIsValidWithoutOne` (7: `{my key}`, `{company-name}`, `{2026}`, `{é}`, `{aé}`, `{a\u0661}`, `{}`) | RH0001-006 | same, no diagnostic | pass |
| RH0001 `PlaceholderWhoseNameNeedsNoSettingIsFilledInWithOne` (5: the five names of the example) | RH0001-006, RH8402-010 | same, value `X\nY` | pass |
| RH8402 `PlaceholderWhoseNameNeedsNoSettingStaysAsWrittenWithoutOne` (5: the same five names) | RH8402-010, RH0001-006 | `VerifyHeaderInAnyOrderOfTheSettings`: diagnostic, header the fix writes, no second report, LF and CRLF | pass |

`{Z9}`, `{aé}`, and `{a\u0661}` are no examples of the spec; they follow from its sentence on ASCII letters and digits.

## Each test can fail

The 21 rows were run in three copies of the tree outside the repository, each with one kind of change in `CopyrightHeaderTemplateResolver`. The production code here is untouched.

| Change in the copy | Rows that fail |
|---|---|
| `_placeholderPattern` takes every name without a brace | the 7 of `…IsValidWithoutOne` and the 5 of RH8402 |
| `_placeholderPattern` takes lower-case letters only; `_fillablePlaceholderPattern` takes only names that need a setting | the 4 of `…IsReportedWithoutOne` and the 5 of `…IsFilledInWithOne` |
| A placeholder without a setting is removed from the header | the 5 of RH8402, by the header written |

## Not covered, and why

- A name of lower- and upper-case letters without a setting: RH0001 `MissingPlaceholderSetting` pins it.
- `{fileName}`, which needs no setting: RH0001 `ValidCopyrightConfiguration`.
- `"// {my_key}"` without a setting, where RH8402 reports nothing: RH8402 `ConfigurationWithProblem` pins it with `{owner}`. RH8402 asks only whether the configuration has a problem, not which one.
- A placeholder in a value that has no setting: RH0001 `HeaderThatIsACommentOnceThePlaceholdersInsideItsValuesAreFilledInIsValid` and RH8402 `PlaceholderInsideItsOwnValueOrWithoutASettingStaysAsWritten`, both with `{c}`, the name that would need a setting in `copyrightText`. Other names in a value reach the same call: `FillInPlaceholders` reads `copyrightText` and every value, and `GetPlaceholders` has one caller (`rg GetPlaceholders src`), which passes `copyrightText` only.
- RH8402 `PlaceholderWhoseNameNeedsNoSetting…` with a setting: `NameOfAPlaceholderHoldsNoBrace`, row "Setting named my key".
- RH8402-002 gained only a reference, so its tests stay as they are.
- FC-003 is what the rows cover. The other classes and the matrices are dismissed in `11-test-implementer.md`; this round changes no code.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH0001ConfigurationFile|FullyQualifiedName~RH8402FileMust"`: 552 passed, 0 failed
- `scripts/test.sh --project architecture`: 368 passed, 0 failed

## Follow-up candidates

_None._
