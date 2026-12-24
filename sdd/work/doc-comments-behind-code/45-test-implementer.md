Role: test implementer
Commit: 637d18a (unchanged production code; the tests are in the commit that carries this handover)
Verdict: tests written

One section, since thoenissen/Reihitsu#962, #1533, and #2111 share the code. No production code changed. The prompt named no fix, cause, or hoped-for verdict beyond decisions 32 and 33.

## Red tests

12 cases, all in `UsingDirectiveAdjacentDocumentationCommentTests`. All fail for the reason of finding 10, in the first run under LF:

- `CommentMovedBelowALeadBehindADelimitedCommentStandsInTheColumnOfTheBlock` (4 rows): `/// t` stays in column 2 or 6, expected 4
- `LeadOfTwoLinesBelowAHeaderBehindADelimitedCommentStandsInTheColumnOfTheBlock` (4 rows): `/// w` and `/// v` stay in column 2 or 6, expected 4
- `LeadOfTwoLinesBelowAHeaderBehindADelimitedCommentStandsInColumnZero` (2 rows): `/// v` stays in column 6, expected 0
- `CommentBelowOneBehindADelimitedCommentStaysOnItsOwnInEveryPhase` (2 rows): one comment in the tree of the using phase, expected two

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `…StandsInTheColumnOfTheBlock` for the moved comment, `/* l */` and `/** l */`, written in columns 2 and 6 | FMT-USING-006, FMT-USING-010, FMT-DOC-003, FMT-PIPE-021 | `AssertRuleResult` | red |
| `…StandsInTheColumnOfTheBlock` for the lead of two lines, `/** a */` and `/* a */`, columns 2 and 6 | FMT-USING-010, FMT-DOC-003, FMT-PIPE-021 | `AssertRuleResult` | red |
| `…StandsInColumnZero`, compilation unit | FMT-USING-010, FMT-DOC-003, FMT-PIPE-021 | `AssertRuleResult` | red |
| `CommentBelowOneBehindADelimitedCommentStaysOnItsOwnInEveryPhase` | FMT-USING-010, FMT-PIPE-021 | `ObservedPipeline` | red |
| `LeadStandsDirectlyBelowAHeaderBehindADelimitedComment`, renamed from `HeaderBehindADelimitedCommentAndLeadBecomeOneComment`; the text output is unchanged | FMT-USING-010, FMT-PIPE-021 | `AssertRuleResult` | green |
| `RH7207….FixPlacesHeaderBehindADelimitedCommentAndLeadDirectlyBelowEachOther`: only the summary said "one comment"; the name holds | FMT-USING-010, RH7207-004 | `Verify` | green |
| `RH7207….FixPutsACommentBelowALeadBehindADelimitedCommentInTheColumnOfItsDirective` | FMT-USING-006, FMT-USING-010, RH7207-004 | `Verify` | green, as finding 10 says of this fix |
| `PhaseTreeRoundTripTests.CommentsBetweenWhichAPhaseRemovedWhatTheSourceHadMayStayTwo`, 4 rows: the two trees the helper rejected, and the two lead shapes of finding 10 | FMT-PIPE-021 | `FindDifference`, accepted | green |
| `PhaseTreeRoundTripTests.OtherAdjacentCommentsAreNotTheSameTree`, 2 rows: the repeated text, and a comment behind `using B; /* l */` | FMT-PIPE-021, FMT-USING-010 | `FindDifference`, rejected | green |
| `TwoCommentsThatLoseWhatStoodBetweenThemStayTwoInEveryPhase`, 1 row: `class C { } /// x`, `;` | FMT-PIPE-021 | `ObservedPipeline` | green |

Formatter and fix tests run under LF and CRLF.

## The comparison helper

`SeparatedDocumentationComments` gives every `///` comment of a phase's tree its place among the comments of the source: the first free place with its text, so the n-th occurrence of a text is the n-th one of the source, and a joined comment takes the places of its parts. When a source comment is left without a place, no pair is accepted. The causes are then read at the places:

- **Removed blank line or token:** the places follow each other, and what stood between them is gone. A `;` may also end the code in front, as in `class C;`.
- **Kept blank line of a header:** the first is the header of a using block with a blank line below it.
- **Reorder:** the two lead a using directive, and the first stands behind `{`, or behind a comment on its line that trails no token.

With the old helper, the repeated text, both rejected trees, and the two lead shapes fail; the row behind `using B; /* l */` passes with both.

As a check that the helper does not stand in the way of the repair, I ran the using, documentation, semicolon, and round-trip tests in a throwaway worktree in which the using phase joins only where the first comment starts its line: 2859 passed, the red ones included. No expected value comes from it.

## Not covered, and why

- Two directives of one block whose comments have the same text and swap their order: the helper then exchanges the two places. Telling them apart needs the directive as well; no test has such an input.
- A header behind a comment in a file-scoped namespace, and a comment above the header: the same call as in the compilation unit.
- The fixes of RH7201 to RH7206: as in `36-test-implementer.md`, RH7207 stands for the seven.

## Commands

Release build: no warning, no error. `scripts/format.sh` changes none of the touched files.

- `scripts/test.sh --no-build --project formatter --filter "FullyQualifiedName~UsingDirective|FullyQualifiedName~DocumentationComment|FullyQualifiedName~PhaseTreeRoundTrip|FullyQualifiedName~CommentBehindOpeningBrace|FullyQualifiedName~SeveralComments|FullyQualifiedName~Semicolon"`: 2884 passed, the 12 above failed.
- `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH7207"`: 203 passed.
- `scripts/test.sh --no-build --project architecture`: 368 passed.

## Follow-up candidates

_None._
