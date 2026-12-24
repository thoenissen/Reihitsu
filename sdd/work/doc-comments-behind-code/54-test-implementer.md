Role: test implementer
Commit: b2e1802 (unchanged production code; the tests are in the commit that carries this handover)
Verdict: tests written

One section, since thoenissen/Reihitsu#962, #1533, and #2111 share the code. Finding 13 of `51-auditor.md`, closed by its cause: every condition, skip, and branch of the five members was changed once. 49 mutants; 15 survived the tests of b2e1802, 2 survive now, and those two change no output. No new test is red on the head. One input outside the committed tests is red there: *Red on the head*.

## Tests

`AssertRuleResult` checks the exact output, the second run, the tree of every phase, and each phase alone on the output, under LF and CRLF. `AssertOrganizes` checks the output of the code-fix path under LF and CRLF; it has no second run, so I ran that separately, once, under LF: the output of every such test stays unchanged.

In `UsingDirectiveAdjacentDocumentationCommentTests`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `HeaderAndLeadWithACommonElementBecomeOneCommentInAnIndentedBlock`, 2 rows: nothing and `// c` above the header | FMT-USING-010, FMT-PIPE-021, FMT-DOC-004, FMT-PIPE-004; FC-003, FC-017 | `AssertRuleResult` | green |
| `LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneCommentInAnIndentedBlock` | FMT-USING-006, FMT-USING-010, FMT-PIPE-021, FMT-DOC-004, FMT-PIPE-004; FC-003, FC-017 | `AssertRuleResult` | green |
| `EndRegionBelowACommentInTheHeaderStaysTheEndOfItsRegion` | FMT-USING-012, FMT-PIPE-021; FC-003 | `AssertRuleResult` | green |
| `EndRegionAboveACommentInTheHeaderStaysTheEndOfItsRegion` | FMT-USING-012, FMT-PIPE-021; FC-003 | `AssertRuleResult` | green |

In `ReihitsuFormatterUsingDirectivesTests`, the path of the RH7201 to RH7207 fixes. Whole-document formatting repairs these five defects in a later phase, so only this path shows them:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentPlacedAboveADirectiveBelowABlankLineGetsOneBlankLine` | FMT-USING-006; FC-003 | `AssertOrganizes` | green |
| `CommentPlacedAboveADirectiveThatSharedItsLineStandsAtTheIndentationOfTheScope` | FMT-USING-006, FMT-USING-003, FMT-CLEAN-010; FC-003 | `AssertOrganizes` | green |
| `HeaderAndLeadThatBecomeOneCommentKeepTheirIndentation` | FMT-USING-010, FMT-USING-011; FC-003 | `AssertOrganizes` | green |
| `NoBlankLineIsWrittenBelowAnotherKindOfCommentBehindADirective`, 2 rows | FMT-USING-010; FC-003 | `AssertOrganizes` | green |
| `CommentsAroundABlockEndingWithWhitespaceAreSeparated` | FMT-USING-007, FMT-USING-010; FC-003 | `AssertOrganizes` | green |

## Mutants

A is `JoinOrSeparateDocumentationComments`, B `JoinDocumentationComments`, C `ContinuesDocumentationComment`, D `InsertDocumentationLines`, E `RequiresSeparatingLineBreak`. "Survived" is the result with the tests of b2e1802.

Each mutant was one build of `Reihitsu.Formatter` in a copy outside the repository. It ran first against the 349 formatter tests with `UsingDirective` in the name; one that failed there is killed and did not run further. The 23 that passed ran against all 2,227 formatter tests on using directives, documentation comments, and the round trip, and the 492 RH720x tests. The unchanged build passes all of them.

| Id | Change | Survived | Killed by |
|---|---|---|---|
| A1 | brace in front not special | no | RH7207 `FixWritesNoBlankLineBelowANamespaceBrace` |
| A2 | trivia in front of block never read | no | `CommentThatLeadsTheFirstDirectiveIsSeparatedFromTheOneBehindAnExternAlias` |
| A3 | call of the join removed | no | `HeaderAndLeadBecomeOneComment` and 8 more |
| A4 | never separate in front of a directive | no | `CommentThatLeadsADirectiveIsSeparatedFromTheOneBehindTheDirectiveInFront` and 1 more |
| A5 | always separate in front of a directive | no | `LineOfTabEndsTheHeader` and 289 more |
| A6 | never separate behind the block | no | `CommentThatLeadsANamespaceIsSeparatedFromTheOneBehindTheNewLastDirective` and 1 more |
| A7 | always separate behind the block | no | `LineOfTabEndsTheHeader` and 289 more |
| A8 | trivia in front not advanced | no | `CommentThatLeadsADirectiveIsSeparatedFromTheOneBehindTheDirectiveInFront` and 2 more |
| B1 | settled comments not restored | no | `LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneComment` and 2 more |
| B2 | whitespace between the comments not skipped | yes | new: `HeaderAndLeadWithACommonElementBecomeOneCommentInAnIndentedBlock`, `LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneCommentInAnIndentedBlock` |
| B3 | contentIndex >= 0 removed | no | `HeaderAndLeadBecomeOneComment` and 16 more |
| B4 | kind of the second comment not checked | yes | new: `EndRegionBelowACommentInTheHeaderStaysTheEndOfItsRegion` |
| B5 | kind of the first comment not checked | yes | new: `EndRegionAboveACommentInTheHeaderStaysTheEndOfItsRegion` |
| B6 | whitespace in front of the first comment not skipped | yes | new: `HeaderAndLeadWithACommonElementBecomeOneCommentInAnIndentedBlock`, `LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneCommentInAnIndentedBlock` |
| B7 | join also behind a comment on its line | no | `LeadOfTwoLinesBelowAHeaderBehindADelimitedCommentStandsInColumnZero ("/* a */ /// b")` and 11 more |
| B8 | join only with nothing in front | no | `LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneComment` and 2 more |
| B9 | only an end of line ends the line in front | no | `HeaderBelowAnotherLineAndLeadWithACommonElementBecomeOneComment ("#pragma warning disable CS1")` |
| B10 | only a trivia with its own line break ends the line in front | no | `LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneComment` and 1 more |
| B11 | every trivia in front must end its line | no | `HeaderBelowAnotherLineAndLeadWithACommonElementBecomeOneComment ("// c")` |
| B12 | first instead of last trivia in front | no | `HeaderBelowAnotherLineAndLeadWithACommonElementBecomeOneComment ("// c")` and 5 more |
| B13 | never join | no | `HeaderAndLeadBecomeOneComment` and 8 more |
| B14 | whitespace between the comments dropped in the join | yes | new: `HeaderAndLeadThatBecomeOneCommentKeepTheirIndentation` |
| C1 | whitespace behind the comment in front not skipped | yes | new: `CommentsAroundABlockEndingWithWhitespaceAreSeparated` |
| C2 | line break behind the comment in front not skipped | no | `CommentThatLeadsADirectiveIsSeparatedFromTheOneBehindTheDirectiveInFront` and 3 more |
| C3 | comment in front may be delimited | yes | new: `NoBlankLineIsWrittenBelowAnotherKindOfCommentBehindADirective`, row `/** l */` |
| C4 | comment in front may be ordinary | yes | new: `NoBlankLineIsWrittenBelowAnotherKindOfCommentBehindADirective`, row `// l` |
| C5 | whitespace in front of the leading comment not skipped | no | RH7207 `FixAllCorrectsEveryDiagnostic` |
| C6 | leading trivia not checked | no | `CommentsMoveWithTheDirectivesTheyTrail` and 17 more |
| D1 | lineStartIndex > 0 removed | no | `TextOfTheCommentPlacedAboveItsDirectiveIsNormalized` and 35 more |
| D2 | line start search never stops at a line end | no | `LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneComment` and 8 more |
| D3 | line start not searched | no | RH7207 `FixPutsACommentBelowALeadBehindADelimitedCommentInTheColumnOfItsDirective` |
| D4 | scope indentation ignored | yes | new: `CommentPlacedAboveADirectiveThatSharedItsLineStandsAtTheIndentationOfTheScope` |
| D5 | own indentation ignored | no | RH7207 `FixPutsACommentBelowALeadBehindADelimitedCommentInTheColumnOfItsDirective` |
| D6 | own indentation takes the whole line | yes | none, no output changes; see below |
| D7 | whitespace above counts as a lead | yes | new: `CommentPlacedAboveADirectiveBelowABlankLineGetsOneBlankLine` |
| D8 | blank line above counts as a lead | yes | new: `CommentPlacedAboveADirectiveBelowABlankLineGetsOneBlankLine` |
| D9a | inserted line always counts as the first lead | no | `LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneComment` and 9 more |
| D9b | inserted line never counts as the first lead | no | RH7207 `FixPlacesBothCommentsAroundAnOrdinaryCommentAboveTheirDirective` |
| D10 | no line break in front of the first line | yes | new: `CommentPlacedAboveADirectiveThatSharedItsLineStandsAtTheIndentationOfTheScope` |
| D11 | lines above dropped | no | `LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneComment` and 9 more |
| D12 | inserted line not indented | no | RH7207 `FixPutsACommentBelowALeadBehindADelimitedCommentInTheColumnOfItsDirective` |
| D13 | inserted line not ended | no | `TextOfTheCommentPlacedAboveItsDirectiveIsNormalized` and 44 more |
| D14 | directive's line not indented | no | RH7207 `FixPutsACommentBelowALeadBehindADelimitedCommentInTheColumnOfItsDirective` |
| D15 | directive's own whitespace kept as well | no | RH7207 `FixPutsACommentBelowALeadBehindADelimitedCommentInTheColumnOfItsDirective` |
| E1 | inserted line in front of the successor not read | yes | new: `CommentPlacedAboveADirectiveThatSharedItsLineStandsAtTheIndentationOfTheScope` |
| E2 | always a line break | no | `DirectiveBehindAMultiLineCommentStaysBehindIt` and 7 more |
| E3 | not-neighbours side removed | no | `LeadingCommentAfterTerminatingNewlineLessPredecessorStartsItsOwnLine` and 1 more |
| E4 | neighbours side removed | no | `CommentsMoveWithTheDirectivesTheyTrail` and 13 more |
| E5 | always a line break at the end | yes | none, no output changes; see below |

The two that still survive:

- **D6.** The indentation is read from the directive's own line only when the directive starts its line (`StartsItsLine`), and then nothing but whitespace stands in front of it there. Otherwise the caller passes the scope's indentation.
- **E5.** The last statement of `RequiresSeparatingLineBreak` can only return `true`. It returns `false` only for source neighbors where the successor's leading trivia spans a line although no line break stands in front of its first comment. A documentation comment on the directive's line was the one such case, and it is settled into the trailing trivia now. This is from reading the callers; 18 inputs built to reach it (delimited comments over several lines, skipped tokens, `#pragma`, with and without a namespace) give the same output with and without the change.

## Red on the head

Not committed, because the task asks for green tests; the lead decides. `··` are two spaces:

```csharp
using System.Linq; /// linq
using System.IO;··

namespace N;

class C
{
    int x;
}
```

- **Observed:** `UsingDirectiveOrderingPhase` and five later phases return a tree with the comment `/// linq`, while their text parses back to `/// linq··` (FMT-PIPE-021). The whitespace that ended the block goes behind the comment as trivia of its own (FMT-USING-007).
- **Expected:** a tree the text parses back to.
- **Visible output:** correct in the document formatter and in the fix. Only the trees between the phases differ, so `AssertRuleResult` fails and a user sees nothing.
- **On `origin/main`:** the same input with `///` passes there, because the comment does not move with its directive. With `// linq` and `/// n` in front of the namespace, `main` and the head both fail in the same way. So the cause is older, and this run extends it to `///` comments.
- **Line endings:** seen under LF; CRLF was not run.

`CommentsAroundABlockEndingWithWhitespaceAreSeparated` uses nearly the same input on the code-fix path, which compares text only.

## Not covered, and why

- **Block indented at the top of a file** (`51-auditor.md`, fourth member): its output differs from the head under B2, B6, and B14, as the namespace cases do. It reaches the same two skips, so it gets no test.
- **An inserted comment at the indentation of its own directive, and a leading comment in an indented block:** pinned by the RH7207 tests in the rows D3, D5, D12, D14, D15, and C5.

## Commands

`scripts/format.sh` changes nothing. Release build: no warning, no error.

- `scripts/test.sh --no-build --project formatter --filter "FullyQualifiedName~UsingDirectiveAdjacentDocumentationCommentTests|FullyQualifiedName~ReihitsuFormatterUsingDirectivesTests"`: 80 passed.
- `scripts/test.sh --no-build --project architecture`: 368 passed.

The runs against mutants are not in `timing.log`.

## Follow-up candidates

- The input under *Red on the head*, if the lead does not take it into this run. No user-visible effect found.
- E5: `wereSourceNeighbors` and the last condition of `RequiresSeparatingLineBreak` look dead since this run settles the comments. A cleanup, no defect.
