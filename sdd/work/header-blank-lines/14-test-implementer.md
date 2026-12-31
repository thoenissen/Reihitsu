Role: test implementer
Commit: a92af7e7 (tests; spec as of 377d1b8f, production code as audited at 83c41619)
Verdict: tests written

Repair round 1, decision 13. The expected values come from FMT-BLANK-021, FMT-BLANK-023 to FMT-BLANK-028, and SHARED-HEADER-006. A disposable program outside the repository printed, for each candidate input, the parser's errors and the skipped text of the gap. It decided only which inputs hold skipped text without an error, not what is expected.

## Tests

`AssertRuleResult` runs every formatter row under LF and CRLF. A row left unchanged by its first pass is stable on the second; the other tests run the second pass. The rows of `HeaderElementBlankLineTestsBase` run in all four rule classes, under LF and CRLF, with documentation comments parsed and not parsed.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SkippedTextBlankLineTests.GapBehindFileAttributeListsIsLeftAsWritten` (new, 5 rows) | FMT-BLANK-026, FMT-BLANK-027; FC-010 | `AssertRuleResult` | all fail |
| `SkippedTextBlankLineTests.GapBehindExternAliasDirectivesIsLeftAsWritten` (new, 8 rows) | FMT-BLANK-026, FMT-BLANK-028; FC-010 | `AssertRuleResult` | all fail |
| `SkippedTextBlankLineTests.GapBehindUsingBlockIsLeftAsWritten` (new, 8 rows) | FMT-BLANK-026, FMT-BLANK-023; FC-010 | `AssertRuleResult` | all fail |
| `SkippedTextBlankLineTests.GapBehindFileScopedNamespaceHeadIsLeftAsWritten` (new, 4 rows) | FMT-BLANK-026, FMT-BLANK-024; FC-010 | `AssertRuleResult` | all fail |
| `SkippedTextBlankLineTests.GapBetweenMembersIsLeftAsWritten` (new, 7 rows) | FMT-BLANK-026, FMT-BLANK-021; FC-010 | `AssertRuleResult` | all fail |
| `SkippedTextBlankLineTests.GapInFrontOfSwitchSectionIsLeftAsWritten` (new, 3 rows) | FMT-BLANK-026, FMT-BLANK-025; FC-010 | `AssertRuleResult` | all fail |
| `SkippedTextBlankLineTests.SkippedTextAnywhereInTheGapDecidesForTheWholeGap` (new, 12 rows) | FMT-BLANK-026, FMT-BLANK-023; FC-001, FC-019, FC-020 | `AssertRuleResult` | 11 fail; the row with the author's blank line directly above the class passes |
| `SkippedTextBlankLineTests.GapNextToOneWithSkippedTextGetsItsBlankLine` (new) | FMT-BLANK-026, FMT-BLANK-021; FC-001 | `AssertRuleResult` | fails |
| `SkippedTextBlankLineTests.RegionDirectiveBelowSkippedTextGetsItsBlankLines` (new) | FMT-BLANK-026, FMT-BLANK-013 | `AssertRuleResult` | passes |
| `SkippedTextBlankLineTests.SpecExampleUnknownDirectiveWithoutSkippedTextGetsTheBlankLine` (new) | FMT-BLANK-026, FMT-BLANK-021; FC-003 | `AssertRuleResult` | passes |
| `SkippedTextBlankLineTests.SpecExampleMalformedReferenceInsideACommentKeepsTheBlankLine` (new) | FMT-BLANK-026, FMT-BLANK-023; FC-003 | `AssertRuleResult` | passes |
| `SkippedTextBlankLineTests.DisabledTextIsNotSkippedText` (new) | FMT-BLANK-026, FMT-BLANK-023; FC-003 | `AssertRuleResult` | passes |
| `HeaderElementBlankLineTestsBase.SkippedTextWithoutASyntaxErrorSilencesTheRule` (14 rows; replaces the 3 rows with a `)` of `SkippedTextWithoutASyntaxErrorChangesNothing`, which pinned decision 11) | SHARED-HEADER-006; FC-001, FC-019, FC-020 | `VerifyNotReported` | all 14 fail in each of the four classes (56) |
| `HeaderElementBlankLineTestsBase.TextOfADirectiveOrACommentIsNotSkippedText` (2 rows: the kept row `#pragma foo` / `class C;`, and a malformed `cref`) | SHARED-HEADER-006, SHARED-HEADER-004; FC-003 | `VerifyFix` | passes in all four classes |
| `RH5050….SkippedTextSilencesTheRuleForItsOwnGapOnly` (new) | SHARED-HEADER-006, SHARED-HEADER-004; FC-001 | `VerifyFix` | fails |
| `RH3202….VerifyFixLeavesGapWithSkippedTextInFrontOfSwitchSectionAsWritten` (new, 4 rows: the label on its own line and on the line of the `)`, each under LF and CRLF) | SHARED-BODY-003, FMT-BLANK-025, FMT-BLANK-026; FC-032 | `Verify` | all fail |

`SkippedTextBlankLineTests`: 47 of 52 cases fail. RH5050 to RH5053 and RH3202: 81 of 1142 fail, 61 of them new here and 20 the rows of finding 1 (`11-test-implementer.md`), which stay as they are. No changed requirement contradicts them. `Reihitsu.ArchitectureTests` passes (375).

Every new failure is the one the requirement excludes: the formatter or the fix writes an empty line, or a line break in its place where the code behind stands on the line of the `)`, or a rule reports the element.

## Scenarios (bug fix)

_None._ Not a bug-fix lane.

## Not covered, and why

- **Skipped text between two members of a type body:** in every shape tried, the parser reports CS1519 for the stray token there, also below `#pragma foo`, so the formatter returns the file unchanged (FMT-PIPE-005).
- **An ordinary comment on its own line in such a gap, in the formatter:** FMT-BLANK-026 inserts no blank line, but whether FMT-BLANK-011 asks for one is the open candidate of `13-spec-author.md`, so no test pins an output. For the rules, SHARED-HEADER-006 decides, and rows with a comment above and below the skipped text pin it.
- **A lambda as an argument in the RH3202 test** (`Run(() => { … })`): there the `)` ends the argument list, so it is not skipped text. The fixture returns the lambda, as SHARED-BODY-003's fix and visible output change 15 describe.
- **Formatter-parity helper for the rules:** pinned from both sides: `SkippedTextBlankLineTests` pins that the text stays as it is, and `SkippedTextWithoutASyntaxErrorSilencesTheRule` pins that nothing is reported on the same text.
- **Existing tests that assert a changed output:** a search of the test projects for a `#pragma` other than `warning` or `checksum`, and for `#warning`, found none with skipped text in one of these gaps, apart from the three rows replaced above.
- **Cost (FC-046):** no test; the spec states a check per gap, and the existing cost tests cover long headers.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~SkippedTextBlankLineTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH505|FullyQualifiedName~Formatting.RH3202"
scripts/test.sh --project architecture
```

## Follow-up candidates

One addition to the FMT-BLANK-011 candidate of `13-spec-author.md`: a comment on its own line *above* the skipped text gets no blank line either: `using System;` / `// c` / `#pragma foo` / `)` / `class C;` (observed today). The CLI reaches it; it damages no user code; no corpus hit. Mark: `register`, with that entry.
