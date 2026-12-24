Role: test implementer
Commit: 309f7f4 (unchanged production code; the tests are in the commit that carries this handover)
Verdict: tests written

Finding 14 of `55-auditor.md`, all three members, in `ReihitsuFormatterUsingDirectivesTests`. One section, since thoenissen/Reihitsu#962, #1533, and #2111 share the code.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `BlankLineAboveALeadingCommentIsKeptWhenADocumentationCommentIsPlacedBelowIt` | FMT-USING-006 (its own example), FMT-USING-010; FC-003, FC-017 | `AssertOrganizes` | green |
| `NoBlankLineIsWrittenAboveALeadingCommentWhenADocumentationCommentIsPlacedBelowIt` | FMT-USING-006, FMT-USING-010; FC-003, FC-017 | `AssertOrganizes` | green |
| `CommentPlacedAboveADirectiveStandsAtTheIndentationOfThatDirective` | FMT-USING-006; FC-003, FC-017 | `AssertOrganizes` | green |

`AssertOrganizes` runs each under LF and CRLF.

## Proof

Each change was made alone in `LeadLastDirectiveWithItsDocumentationComments`, in a copy outside the repository, and the whole class ran against it. Each run had exactly one red test of 49.

| Change | Red test | Output |
|---|---|---|
| `directivesWithBlankLineAboveComment.Contains(last)` removed from the condition | `BlankLineAboveALeadingCommentIsKeptWhenADocumentationCommentIsPlacedBelowIt` | the blank line is lost |
| condition always true | `NoBlankLineIsWrittenAboveALeadingCommentWhenADocumentationCommentIsPlacedBelowIt` | a blank line is added |
| `directivesStartingTheirLine.Add(ledDirective)` without effect: it adds `last`, already in the set, because an empty block does not build | `CommentPlacedAboveADirectiveStandsAtTheIndentationOfThatDirective` | the comment stands in the column of the block's first directive |

## Not covered, and why

The variants the auditor names for the first member (a `/// m` lead in a namespace, a lead below a file header) reach the same condition, so they get no test. A second run is not checked here: `AssertOrganizes` has none.

## Commands

`scripts/format.sh` changes nothing. Release build: no warning, no error.

- `scripts/test.sh --no-build --project formatter --filter "FullyQualifiedName~ReihitsuFormatterUsingDirectivesTests"`: 49 passed.
- `scripts/test.sh --no-build --project architecture`: 368 passed.

The runs in the copy are not in `timing.log`.

## Follow-up candidates

_None._
