Role: test implementer
Commit: 48da731 (unchanged production code; the tests are in the commit that carries this handover)
Verdict: tests written

One section, since thoenissen/Reihitsu#962, #1533, and #2111 share the code. No production code changed, and no test is red. The task text said all tests were expected green; the expected values come from the specs.

## The comparison helper

`SeparatedDocumentationComments` accepts two `///` comments directly below each other in the leading trivia of one token in these cases only:

- **Removed blank line, one gap:** both were successive comments of one gap of the source (as before).
- **Removed blank line, reorder:** a blank line stood directly below the first one in the source, and the token starts a using directive (item 1 of `37-implementer.md`).
- **Removed token:** only whitespace, line breaks, and tokens stood between them in the source, and the phase's tree holds correspondingly fewer tokens of that text in that kind of node (item 2). A token that only moved does not count.
- **Opening brace:** FMT-USING-010 writes no blank line there (as before).

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `PhaseTreeRoundTripTests.CommentsBetweenWhichAPhaseRemovedWhatTheSourceHadMayStayTwo` (3 rows) | FMT-PIPE-021 | `FindDifference`, with and without the source | green |
| `PhaseTreeRoundTripTests.OtherAdjacentCommentsAreNotTheSameTree`, 3 new rows: header without a blank line above a lead with one, reordered members below a blank line, reordered members behind a removed semicolon | FMT-PIPE-021, FMT-USING-010 | `FindDifference`, rejected | green |
| `UsingDirectiveAdjacentDocumentationCommentTests.LeadStandsDirectlyBelowAHeaderThatLosesItsBlankLine` (item 1) | FMT-USING-010, FMT-BLANK-010, FMT-PIPE-021 | `AssertRuleResult` | green |
| `DocumentationCommentBelowTheOneBehindABraceTests.CommentsAroundARemovedSemicolonStandDirectlyBelowEachOther` (item 2) | FMT-STRUCT-031, FMT-DOC-001, FMT-BLANK-012, FMT-PIPE-021 | `AssertRuleResult` | green |
| `…TwoCommentsThatLoseWhatStoodBetweenThemStayTwoInEveryPhase`, 2 new rows (items 1 and 2) | FMT-PIPE-021 | `ObservedPipeline` | green |
| `UsingDirectiveAdjacentDocumentationCommentTests.HeaderBehindADelimitedCommentAndLeadBecomeOneComment` (item 3) | FMT-USING-010, FMT-PIPE-021 | `AssertRuleResult` | green |
| `RH7207…AdjacentCommentTests.FixPlacesHeaderBehindADelimitedCommentAndLeadDirectlyBelowEachOther` (item 3) | FMT-USING-010, RH7207-004 | `Verify` | green |

All run under LF and CRLF. The renamed test was `TwoCommentsThatLoseTheBlankLineStayTwoInEveryPhase`; its rows and assertion are unchanged. No row of a rejection test was changed or removed.

## Not covered, and why

- An XML element split over the two comments: not pinned, as decision 30 and the task say.
- The fixes of RH7201 to RH7206: as in `36-test-implementer.md`, RH7207 stands for the seven.
- I did not run the new pins against the old helper; that it reports both inputs is `37-implementer.md`'s observation.

## Commands

Release build: no warning, no error. `scripts/format.sh` changes none of the touched files.

- `scripts/test.sh --no-build --project formatter --filter "FullyQualifiedName~UsingDirective|FullyQualifiedName~DocumentationComment|FullyQualifiedName~PhaseTreeRoundTrip|FullyQualifiedName~CommentBehindOpeningBrace|FullyQualifiedName~SeveralComments|FullyQualifiedName~Semicolon"`: 2877 passed.
- `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH7207"`: 201 passed.
- `scripts/test.sh --no-build --project architecture`: 368 passed.

## Follow-up candidates

_None._
