Role: test implementer
Commit: a85edda (unchanged production code; the tests are in the commit that carries this handover)
Verdict: tests written

The changes under test belong to code thoenissen/Reihitsu#962, #1533, and #2111 share, so this handover has one section. No production code changed.

## Whole run

53 test cases are red, all for a difference between the code and a requirement; every other test in the runs below passes. `Before` is the result on a85edda. Formatter tests use `AssertRuleResult(input, expected)`: first pass, second pass, each phase alone, the FMT-PIPE-021 comparison, LF and CRLF. Code-fix tests run under LF and CRLF.

### Tests

Finding 6 and gap 1 of `33-spec-checker.md`, in `Formatter.Test/Regression/DocumentationComments/DocumentationCommentBelowTheOneBehindABraceTests` (new):

| Test | Requirement / failure class | Before |
|---|---|---|
| `CommentBelowTheBlankLineIsPlacedAtTheColumnOfTheBlock` (the spec example) | FMT-DOC-003, FMT-BLANK-007, FMT-PIPE-021 | red |
| `CommentBelowTheBlankLineIsPlacedWithTheBlockInEveryPosition`, 19 positions, each with `/// y` in column 2 and 14 and one and two blank lines | FMT-DOC-003, FMT-DOC-014, FMT-BLANK-007 | 19 red |
| `CommentBelowTheBlankLineBehindTwoCommentsIsPlacedWithTheBlockInEveryPosition`, the same with `/** x */ /// x` | FMT-DOC-003, FMT-DOC-014, FMT-BLANK-007 | 19 red |
| `TwoCommentsThatLoseTheBlankLineStayTwoInEveryPhase`, *Behind the brace of a block* | FMT-PIPE-021 | red |
| `OrdinaryCommentBelowTheBlankLineIsPlacedInTheSameColumn`, the same 19 positions with `//` | FMT-BLANK-007 | green, control: it confirms the layout and column of every row on unchanged code |
| `LaterLineOfTheCommentBehindTheBraceKeepsItsColumn` | FMT-DOC-003 | green, control |
| `CommentBelowTheBlankLineBehindAStatementIsPlacedWithTheStatements` | FMT-DOC-003, FMT-DOC-014 | green, control |

`Analyzer.Test/Formatting/RH5205…AnalyzerTests.FixPlacesADocumentationCommentBelowTheOneBehindTheBraceWithTheCode` (FMT-DOC-003, FMT-DOC-014): 2 red.

Finding 7:

| Test | Requirement / failure class | Before |
|---|---|---|
| `RH7207…AdjacentCommentTests.FixWritesNoBlankLineBelowANamespaceBrace` | FMT-USING-010, FMT-BLANK-007, RH7207-004 | 2 red |
| `…ForACommentWrittenLeftOfItsPlace`, `…ForACommentWrittenRightOfItsPlace` | the same, FMT-USING-011 | 4 red |
| `TwoCommentsThatLoseTheBlankLineStayTwoInEveryPhase`, *Sorted below the brace of a namespace* | FMT-PIPE-021 | red |
| `UsingDirectiveAdjacentDocumentationCommentTests.CommentThatLeadsTheFirstDirectiveStandsDirectlyBelowTheOneBehindANamespaceBrace` | FMT-USING-010, FMT-BLANK-007, FMT-PIPE-021 | green: the formatter's text is right already |
| `…WrittenLeftOfItsPlace`, `…WrittenRightOfItsPlace` | the same, FMT-DOC-003 | green |
| `RH5022…FormatterTests` and `RH7207…FormatterTests`, `FormatterOutputWithSortedCommentsBelowANamespaceBraceIsNotReported` | FMT-USING-010, FMT-BLANK-007 | green: neither rule reports the expected text, which is also the expected text of the fix |

Finding 8:

| Test | Requirement / failure class | Before |
|---|---|---|
| `UsingDirectiveAdjacentDocumentationCommentTests.HeaderAndLeadBecomeOneComment` | FMT-USING-010, FMT-PIPE-021 | red |
| `…HeaderAndLeadBetweenWhichACommentTrailedADirectiveBecomeOneComment` | FMT-USING-010, FMT-PIPE-021 | red |
| `…HeaderAndLeadWithACommonElementBecomeOneComment` | FMT-USING-010, FMT-PIPE-021, FMT-DOC-004, FMT-PIPE-004 | red |
| `…HeaderAndLeadWithACommonElementBetweenWhichACommentTrailedADirectiveBecomeOneComment` | FMT-USING-010, FMT-PIPE-021, FMT-DOC-004, FMT-PIPE-004 | red |
| `RH7207…AdjacentCommentTests.FixPlacesHeaderAndLead…DirectlyBelowEachOther`, the same four inputs | FMT-USING-010, RH7207-004 | green: the fix leaves the text as written |
| `CommentsInFrontOfADeclarationStandDirectlyBelowEachOther`, enum, type, namespace | FMT-DOC-001, FMT-BLANK-007, FMT-PIPE-021 | green with the changed helper |
| `TwoCommentsThatLoseTheBlankLineStayTwoInEveryPhase`, enum, type, namespace | FMT-PIPE-021 | green |

Gap 2 of `33-spec-checker.md`, all green:

| Test | Requirement / failure class |
|---|---|
| `RH7207…AdjacentCommentTests.FixWritesNoBlankLineAboveADelimitedCommentThatLeadsADirective`, `…ADelimitedDocumentationComment…ADirective` | FMT-USING-010 |
| `…AboveADelimitedCommentThatLeadsANamespace`, `…ADelimitedDocumentationComment…ANamespace` | FMT-USING-007 |
| `…FixSeparatesTheCommentThatLeadsAnAttributeListFromTheOneBehindTheNewLastDirective` | FMT-USING-007, FMT-USING-010, RH7207-004 |
| `UsingDirectiveAdjacentDocumentationCommentTests.CommentThatLeadsAnAttributeListIsSeparatedFromTheOneBehindTheNewLastDirective` | FMT-USING-007, FMT-USING-010, FMT-PIPE-021 |

### The comparison helper

`PhaseTreeRoundTrip.FindDifference` takes the source tree as an optional argument; without it, the comparison is as strict as before. With it, the new `SeparatedDocumentationComments` reads two adjacent `///` trivia in the leading trivia of one token as one comment, with nothing but whitespace between them, in two cases only:

- both were successive comments of one gap of the source, which only a blank line can keep apart;
- both were comments of their own in the source, the first stands on the line of a `{`, and the token starts a using directive. This is the second cause FMT-PIPE-021 names (FMT-USING-010 behind an opening brace). The task text names the removed blank line only; the exception needs both for finding 7.

Comments are matched by their text without exteriors and whitespace, because the documentation-comment phase may lay them out anew.

| Test in `PhaseTreeRoundTripTests` | Requirement | Shows |
|---|---|---|
| `TwoCommentsThatLoseTheBlankLineBetweenThemMayStayTwo` (2 rows) | FMT-PIPE-021 | accepted with the source, rejected without it |
| `CommentTheReorderPutsBelowTheOneBehindABraceMayStayOnItsOwn` | FMT-PIPE-021, FMT-USING-010 | accepted |
| `OtherAdjacentCommentsAreNotTheSameTree` (6 rows) | FMT-PIPE-021, FMT-USING-010 | rejected: header and lead, header below a brace, behind a directive, one comment in the source (also behind a brace), reordered members |
| `OtherDifferenceNextToTwoCommentsThatMayStayTwoIsReported` (2 rows) | FMT-PIPE-021 | rejected: another difference in the same tree |
| `ThirdAdjacentCommentThatTheSourceDoesNotHoldIsReported` | FMT-PIPE-021 | rejected: a third comment |

All pass. `TwoCommentsThatLoseTheBlankLineStayTwoInEveryPhase` pins the other direction, since the helper alone would accept one joined comment.

### Existing tests changed

None. No assertion of an existing test contradicts the corrected requirements: a search for `{ ///` in both test projects finds no second comment below a blank line, the tests of decision 24 all stand behind a `;`, and every existing test of the filters below passes with the changed helper. Only `PhaseTreeRoundTrip` and its call in `FormatterPass` changed.

### Not covered, and why

- **Finding 9:** no test. `34-auditor.md` measured about a third more time at 20,000 comment lines and a difference within the noise at 5,000, on a formatter that is quadratic there on `main` too. The existing cost tests assert a growth ratio, which such a constant share does not move reliably.
- **Decision 30** (a split XML element behind the `{` of a type, an enum, or a namespace): not pinned, as asked.
- A directive between the two comments: `34-auditor.md` found it to hold; the two controls above stand for the members that hold.
- The fixes of RH7201 to RH7206: as in `30-test-implementer.md`, RH7207 stands for the seven.

### Commands

Release build: no warning, no error. `scripts/format.sh` was run on the touched files.

- `scripts/test.sh --no-build --project formatter --filter "FullyQualifiedName~UsingDirective|FullyQualifiedName~DocumentationComment|FullyQualifiedName~PhaseTreeRoundTrip|FullyQualifiedName~CommentBehindOpeningBrace|FullyQualifiedName~SeveralComments"`: 45 failed, 2,186 passed.
- `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH7207|FullyQualifiedName~RH5205|FullyQualifiedName~RH5022|FullyQualifiedName~RH7201|FullyQualifiedName~RH7203"`: 8 failed, 532 passed.
- `scripts/test.sh --no-build --project architecture`: 368 passed.

The first build of this step failed, so one round of the three runs in `timing.log` measured the binaries built before the change; its results are not used here.

### Follow-up candidates

_None._
