Role: test implementer
Commit: 4c529d3
Verdict: reproduced

## Tests

Red tests fail on the missing description, not on layout or compilation. `F` is `tests/Reihitsu.Formatter.Test/Regression/Regions/RegionDescriptionCommentMarkerTests.cs` (new); every one of its tests runs under LF and CRLF, twice, and with the phase stability check. `A73xx` is the rule's test class in `tests/Reihitsu.Analyzer.Test/Formatting/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| F `DescriptionStartingWithSlashesIsKeptAndRepeated` (**the reproduction**, the issue's input) | FMT-REGION-002, -007, -008 | `AssertRuleResult` | red |
| F `DescriptionStartingWithSlashesInDisabledBranchIsKeptAndRepeated` | FMT-REGION-006, -007, -008 | same | red |
| F `PairInItsFinalFormIsLeftUnchanged` | FMT-REGION-002, -007, -008 | same | red |
| F `SlashesDirectlyBehindTheKeywordGetOneSpace` | FMT-REGION-002, -007, -008 | same | red |
| F `WhitespaceAroundTheDescriptionIsNormalized` | FMT-REGION-002, -007 | same | red |
| F `TabsAroundAndInsideTheDescriptionAreReplaced` | FMT-REGION-007, -008, FMT-TAB-002 | same | red |
| F `SlashesAloneAreADescription` | FMT-REGION-002, -008 | same | red |
| F `DescriptionWithAnotherCommentMarkerIsKeptAndRepeated` | FMT-REGION-002, -008; FC-003 | same | `//// Fields` and `/// <c>x</c>` red; `/* Fields */` and `/** Fields */` green |
| F `NestedDescriptionsStartingWithSlashesAreRepeatedByTheirOwnEndRegion` | FMT-REGION-002, -003, -008 | same | red |
| A7301 `PairThatAgreesOnADescriptionStartingWithSlashesIsNotReported` | SHARED-REGDESC-001, RH7301-002 | `Verify` | red |
| A7301 `PairThatDisagreesOnADescriptionStartingWithSlashesIsReportedAndFixed` (three pairs, one in `#if false`; Fix All in one pass) | SHARED-REGDESC-001, RH7301-001, -004; FC-007, FC-008 | `Verify` with fix | red |
| A7302 `LowerCaseLetterBehindSlashesOfTheDescriptionIsNotReported` | RH7302-002 | `Verify` | green |
| A7306 `TrailingWordOfADescriptionStartingWithSlashesIsReportedAndRemoved` | RH7306-001, -003 | `Verify` with fix | red |
| A7306 `NoCodeFixForADescriptionStartingWithSlashesWhenThePartnerIsTheWordAlone` | RH7306-001, -004 | `VerifyNoCodeFixIsOffered` | red |
| A7307 `ForbiddenWordBehindSlashesOfTheDescriptionIsNotReported` | RH7307-002 | `Verify` | green |
| A7308 `LabelBehindSlashesIsRecognized` | RH7308-001, -002 | `Verify` | red |
| A7311 `RepeatedDescriptionStartingWithSlashesIsReported` | RH7311-001 | `Verify` | red |
| `Formatter/Formatting/RH7301RegionsShouldMatchFormatterTests.VerifyFormatterRepeatsDescriptionStartingWithSlashes` | FMT-REGION-002; FC-013 | `VerifyFormatter` | red |
| Core `RegionDirectiveUtilitiesTests.GetRegionDescriptionReturnsTheTrimmedTextBehindTheKeyword` (7 rows) | SHARED-REGDESC-001; FC-003 | direct call | the 4 rows starting with `//` red; `Fields // more`, `/* Fields */`, whitespace only green |
| Core `RegionDirectiveUtilitiesTests.GetRegionDescriptionLeavesOutAByteOrderMarkInFrontOfTheText` | no requirement: characterization, untagged | direct call | green |

The last test pins the condition of the lead's decision 3 (`#region <U+FEFF>Name` keeps the description `Name`).

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Issue's input | LF | formatter test | reproduced | `#region`, `#endregion // Fields of the type`; expected `#region // Fields of the type`, `#endregion // // Fields of the type` |
| Issue's input | CRLF | `scripts/format.sh <dir> --force` (the test stops at its LF failure) | reproduced | the same |
| Issue's input in `#if false` | LF | formatter test | reproduced | the same |
| `#region // Fields` / `#endregion // // Fields` | LF | RH7301 | reproduced | reported; expected no diagnostic |
| `#region // Properties` / `#endregion` | LF | RH7301 | reproduced | not reported; expected a diagnostic and the fix |

## Not covered, and why

- `#region Fields // more` through the formatter: pinned by `TabReplacementTests.TabsInEveryFormOfRegionTextBecomeFourSpacesEach`, whose first region is `File Top // c d` with a bare `#endregion`; the Core row pins the reader.
- `#region // Fields` / bare `#endregion` through the formatter: covered by `WhitespaceAroundTheDescriptionIsNormalized` and the nested test, whose `#endregion` lines are bare.
- RH7309 and RH74## with `// B`: the result stays the same and depends on the whole description being compared; `RH7401OverrideMethodsShouldBeGroupedByBaseTypeRegionsAnalyzerTests` pins that a description that only contains the type name (`B // base`) does not match.
- CRLF for the RH7301 fix: `CodeFixKeepsIndentationAndCarriageReturnLineFeed` pins it; the fix writes the description string it is given.
- Documentation mode `None`: no test. The skeptic's trivia dump found the same trivia in `Parse` and `None`.
- Matrices for every change: none applies (no token removed, no gap joined, no element picked by position, no new walk).
- FC-010, FC-012: checked by every `AssertRuleResult` test. FC-028: not reached, the node-level entry points skip region lines. FC-006, FC-018, FC-022 to FC-025, FC-038 to FC-043, FC-046: no code token, name, literal, unsupported shape, or walk is involved.
- Existing tests with an output that changes: none. The only existing `#region` whose text starts with `//` is in `RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzerTests` (`#region /// <c>x</c>`), which asserts RH8401 only; left as is.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Regression.Regions|FullyQualifiedName~TabReplacementTests"
scripts/test.sh --project core --filter "FullyQualifiedName~RegionDirectiveUtilitiesTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7301RegionsShould|FullyQualifiedName~RH7302RegionsShould|FullyQualifiedName~RH7306RegionD|FullyQualifiedName~RH7307RegionD|FullyQualifiedName~RH7308Standard|FullyQualifiedName~RH7311RegionD"
scripts/test.sh --project architecture
```

Results on the unchanged production code: formatter 10 failed, 96 passed; core 4 failed, 17 passed; analyzer 7 failed, 285 passed; architecture 368 passed. Every failure is a red entry above.

## Follow-up candidates

_None._
