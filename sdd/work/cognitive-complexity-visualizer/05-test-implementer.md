Role: test implementer
Commit: d112572
Verdict: tests written

123 new test cases (counting data rows) in `tests/Reihitsu.Playground.Test`. All 123 fail on this commit with "The page must show one checkbox", because the feature does not exist. The other tests of the classes I ran (38) pass. No intended fix or suspected cause was handed to me.

Expected values come from the spec: `ComplexitySamples` holds the spec's code and note blocks, copied by a script. To check the test harness, I ran the whole Playground test project against a throwaway page outside the repository (removed): 302 of 302 passed, three times. With faults put into that page (margin styles, colours, order of the notes, the line about unknown types, a second download, a gap between the loading line and the notes), the tests for them failed. No expected value was taken from it, and its code is not a proposal.

## The markup the tests rely on

Stated in full in the summaries of `ComplexityPage` and `PlaygroundMarkup`. The implementer has to meet it:

- **Service**: the page gets the type information through the `HttpClient` of its service provider, with an address relative to its `BaseAddress`, and asks for that service only once the checkbox is ticked. `Home` must still render without any service (`FormattingRunsWithoutServicesOrJavaScriptInterop`). The type information is not kept in a static member.
- **Files**: `PlaygroundSite` answers from the build's own manifest, `Reihitsu.Playground.staticwebassets.runtime.json`, and from `wwwroot`. The number, names, and format of the files are free, but an ordinary build has to serve them, not only a publish.
- **Checkbox**: the only `input[type=checkbox]`, with a `change` event, directly beside the "Format" button. That button stays the first `button` of the page.
- **Margin**: one `.playground-notes` in the output's column, in front of `#playground-output` and outside it, present only when a line has a note. Its n-th child is the row of the output's n-th line, without text when there is no note. Each note is one `.playground-note`, with `, ` between them, and its text appears once.
- **Lines**: the text of an element with `role="status"`, which is missing or empty otherwise.

## Tests

"fails" means as above.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ComplexityCheckboxTests.CheckboxStandsNextToTheFormatButton`, `CheckboxChangesNothingButTheNotes` (3) | PLAY-016 | `ComplexityPage` | fails |
| `…SpecExampleTickingShowsTheNotesAndUntickingRemovesThem` | PLAY-016, PLAY-019 | `ComplexityPage` | fails |
| `…NotesFollowTheOutputAndNotTheInput` | PLAY-017 | `ComplexityPage` | fails |
| `…SpecExampleLineIsAStatusBelowTheButton`, `SpecExampleLineStandsBelowTheMessageBox`, `NotesAreReadableByAssistiveTechnology` | PLAY-025 | `ComplexityPage` | fails |
| `ComplexityMarginTests.SpecExampleShowsTheNotesLeftOfTheirLines` (LF, CRLF) | PLAY-017, PLAY-018 | `ComplexityPage` | fails |
| `…MarginStandsInFrontOfTheCodeAndIsNotSelected`, `WithoutNotesThereIsNoMargin`, `LongNotesAreCutOffWithAnEllipsis`, `LongNotesAreReachedByPointerTapAndKeyboard`, `OnlyTheCodeScrollsSideways` | PLAY-017 | `PlaygroundStyles` | fails |
| `ComplexityNoteTests.SpecExampleStructuresShowTheirIncrements` (2) | PLAY-017, PLAY-018 | `ComplexityPage` | fails |
| `…EveryKindOfStructureNamesItsToken`, `RecursionStandsAtTheNameOfTheFirstCall`, `NotesStandAtTheTokenAndNotAtTheStartOfTheStructure` | PLAY-018; FC-027 | `ComplexityPage` | fails |
| `…LongAndDeepSequencesHaveOneNote` | PLAY-018 | `ComplexityPage` | fails |
| `ComplexityTotalTests.SpecExampleMembersShowTheirTotal` (2), `SpecExampleTotalsNameTheirMembers`, `FurtherMembersAreNamedByTheirToken` | PLAY-019; FC-023, FC-024 | `ComplexityPage` | fails |
| `…MembersOnOneLineEachHaveATotal` | PLAY-017, PLAY-019 | `ComplexityPage` | fails |
| `…SpecExampleTotalsAboveTheLimit` (3), `PointsWithoutNestingInALambdaAreNotCalledNested`, `OnlyTheTotalOfAReportedMemberIsRed` (4) | PLAY-020; FC-003 (15 and 16) | `ComplexityPage`, `PlaygroundStyles` | fails |
| `…SpecExampleAnonymousMethodShowsTheNotesOfALambda`, `TotalAboveTheLimitStandsInFrontOfTheIncrementsOfItsLine` | PLAY-018, PLAY-020 | `ComplexityPage` | fails |
| `ComplexityJudgedCodeTests`, all methods | PLAY-021 | `ComplexityPage` | fails |
| `ComplexityCompilationTests.SpecExampleTypesOfTheCodeAndOfDotNetAreKnown`, `SpecExampleAmbiguousNameIsUnknown`, `OtherNamespacesNeedTheirDirective` (4) | PLAY-022, PLAY-024 | `ComplexityPage` | fails |
| `…SpecExampleImplicitUsingsCountAsPresent`, `EveryImplicitUsingCountsAsPresent` (7), `LocalFunctionOfTopLevelStatementsIsCounted` | PLAY-022 | `ComplexityPage` | fails |
| `…TotalsAreTheNumbersOfRH2009` (9, each LF and CRLF) | PLAY-019, PLAY-022; FC-015 | `ComplexityReference` | fails |
| `…TotalsOfLargerCodeAreTheNumbersOfRH2009` (2) | PLAY-022; FC-015 | `ComplexityReference` | fails |
| `…MembersAboveTheLimitAreThoseRH2009Reports` (3) | PLAY-020; FC-015 | `ComplexityReference` | fails |
| `ComplexityDownloadTests.TypeInformationIsDownloadedOnceAtTheFirstTick`, `SpecExamplePageStaysUsableDuringTheDownload`, `SpecExampleFailedDownloadIsStartedAgainByTheNextTick` (3) | PLAY-023 | `PlaygroundSite` | fails |
| `…DownloadThatEndsAfterUntickingShowsNothing` | PLAY-016, PLAY-023 | `PlaygroundSite` | fails |
| `…SpecExampleLinesWithoutTheTypeInformation` (6), `SpecExampleCodeWhoseMembersAreAllMarkedShowsTheDownloadFirst` | PLAY-021, PLAY-023 | `PlaygroundSite` | fails |
| `ComplexityUnknownTypeTests`, all methods but the last | PLAY-024; FC-002, FC-003 | `ComplexityPage` | fails |
| `…SpecExampleTotalThatDiffersWithoutAnUnknownNameShowsNoLine` (2) | PLAY-022, PLAY-024 | `ComplexityPage` | fails |

**Agreement with RH2009** (decision 6): RH2009 reports only nested members, so `ComplexityReference` adds a nested structure of known complexity to every block body, runs the real analyzer at limit 1, and subtracts it. This gives RH2009's number for members it never reports, without binding the tests to the signature of the shared counting. Expression bodies and initializers are covered by the literal examples only.

### Existing tests changed

No existing test asserts an output that the change doc changes. Some fixed the page's box structure more narrowly than their requirement, so a checkbox beside the button, or a margin beside the output, would have broken them. Each still passes on the unchanged page:

| Test | Change |
|---|---|
| `HomePageTests`: `PageShowsEditableInputAndReadOnlyOutputWithFormatButtonBelow` and three message tests; `MessageBoxTests`: four tests | "directly below the button" also accepts a row that holds the button (`GetFormatRow`, `AssertBelowFormatButton`) |
| `LayoutTests.PanesKeepTheirColumnWidthWhenTheirTextIsWider`, `NarrowScreenStacksTheColumnsAndAppliesItsPaneHeight` | the output pane is the box that scrolls the output, `#playground-output` or a box around it (`GetOutputPane`) |

`PlaygroundStyles.FindPlaygroundDirectory` is now internal, and the test project references `Reihitsu.Analyzer`.

## Not covered, and why

**Only a browser can check:**

- the margin is as wide as its widest line of notes and at most 40 % of the pane, also on a phone, and a shown note does not widen it;
- each row has the height of its code line, so a note stands beside its line down to the end of a long output;
- a cut note is really shown in full, and not covered or clipped, when it is pointed at, tapped, or focused; the tests see only a focus stop and a `:hover` and a `:focus` rule;
- the margin stays in place during a real sideways scroll; the tests see only the computed `position` and the boxes that scroll;
- the clipboard after "select all" and a drag over the output; the tests see `user-select: none`. Safari may need the `-webkit-` prefix, which no test checks;
- the production `HttpClient` registration in `Program`, the download from a static host under `/Reihitsu/`, the size of the download, and the published (trimmed) page;
- the loading line is painted before the first count blocks the page;
- a screen reader announces the lines.

**Pinned already:** what counts, and how much: `RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests` and `…InitializerTests`. They must stay green unchanged, because the walker has to change.

**Failure classes:** FC-016 and FC-044 are covered through the comparison with the analyzer and the `[GeneratedCode]` tests. FC-046: `LongAndDeepSequencesHaveOneNote` shows only that 400 operators in a row and 100 nested parentheses are counted; it has no time bound, so growth of the walker's cost is left to the auditor. The formatter, trivia, code-fix, and unsupported-shape classes cannot reach the change: nothing is rewritten.

**Not decided by the spec, so not tested:** an instance call on an unknown type inside a `static` method or a `struct`, which might never reach the member; what "Format" does after a failed download beyond the line it shows.

## Commands

```shell
scripts/test.sh --project playground --filter "FullyQualifiedName~Complexity"
scripts/test.sh --project playground --filter "FullyQualifiedName~HomePageTests|FullyQualifiedName~MessageBoxTests|FullyQualifiedName~LayoutTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2009"
scripts/test.sh --project architecture
```

The architecture tests pass: 368 of 368, `EveryRequirementOfAnEnforcedSpecIsCovered` included. I did not run the RH2009 analyzer tests, because no code they cover changed.

## Follow-up candidates

_None._
