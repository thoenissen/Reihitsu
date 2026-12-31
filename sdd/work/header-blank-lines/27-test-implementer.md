Role: test implementer
Commit: d51e76ce (tests; spec as of ed8d3e5f, production code as of 1557d03f)
Verdict: tests written

Repair round 2, findings 2 and 3 of `25-auditor.md`. Its suggested changes were not used. Finding 2 takes its expected values from SHARED-HEADER-006 as `ed8d3e5f` states it and from the restated decision 20. Finding 3 takes them from the output of `main` (decisions 17 and 21).

- **`main`'s values:** the formatter of `main` (`368f1a38`), built in a worktree that is now removed, gives the expected text for all 36 inputs of finding 3 (24, 8, and 4 rows), under LF and CRLF, and the second pass keeps it.
- **The parser's reading:** a disposable program printed the tokens, skipped text, and errors behind the element for the main inputs of finding 2, in a file and in a file-scoped namespace. It is as the audit describes.

## Tests

The rows of the rule classes run under LF and CRLF, with documentation comments parsed and not parsed. `AssertRuleResult` runs both line endings and, where the output differs from the input, the second pass.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `HeaderBlockBlankLineTestsBase.TextSkippedBehindAnEmptyPartOfADeclarationSilencesTheRule` (new, 18 rows; RH5050, RH5051, RH5052) | SHARED-HEADER-006; FC-001 | `VerifyNotReported` | all 54 cases **fail**: reported |
| `HeaderBlockBlankLineTestsBase.MissingOperandOfTheNextElementChangesNothing` (new, 3 rows; the same three rules) | SHARED-HEADER-006, SHARED-HEADER-004; FC-003 | `VerifyFix` | passes |
| `HeaderElementBlankLineTestsBase.PartialAtTheStartOfTheNextElementChangesNothing` (new, 4 rows; all four rules) | SHARED-HEADER-006, SHARED-HEADER-004; FC-003 | `VerifyFix` | passes |
| `RH5050….PartialDeclarationOfANamespaceIsSeparatedFromTheDirective`, and the same in `RH5051…` (new, 7 rows each, both namespace forms) | SHARED-HEADER-006, SHARED-HEADER-004; FC-003 | `VerifyFix` | passes |
| `RH5053….PartialDeclarationBehindTheHeadIsSeparatedFromIt` (new, 6 rows) | SHARED-HEADER-006, SHARED-HEADER-004; FC-003 | `VerifyFix` | passes |
| `SkippedTextBlankLineTests.CommentBelowSkippedTextAndAboveADirectiveBetweenUsingDirectivesGetsTheBlankLine` (new, 24 rows) | FMT-BLANK-026, FMT-BLANK-011; FC-002, FC-017 | `AssertRuleResult` | all 24 **fail**: no blank line above the comment |
| `SkippedTextBlankLineTests.CommentBelowSkippedTextInFrontOfALaterUsingDirectiveGetsTheBlankLine` (new, 8 rows: both namespace forms, `global`, `static`, alias, the third directive, two such gaps, a directive in an active group) | FMT-BLANK-026, FMT-BLANK-011; FC-002 | `AssertRuleResult` | all 8 **fail** in the same way |
| `SkippedTextBlankLineTests.CommentBelowSkippedTextInFrontOfTheFirstUsingDirectiveGetsNoBlankLine` (new, 4 rows) | FMT-BLANK-026; FC-003 | `AssertRuleResult` | passes |
| `SkippedTextBlankLineTests.CommentBelowALineOfNothingButSkippedTextAndAboveADirectiveBetweenUsingDirectivesIsLeftAsWritten` (new, 4 rows) | none: characterization | `AssertRuleResult` | passes |

RH5050 to RH5053: 54 of 958 cases fail. `SkippedTextBlankLineTests`: 32 of 138 fail. Only the new tests marked above fail. `Reihitsu.ArchitectureTests` passes (375).

**One test pins an output that FMT-BLANK-011 does not ask for.** In the last row of the table, `)` stands alone on its line, the comment is below it, and a directive is below the comment. `main` writes no blank line there, although FMT-BLANK-011 asks for one. Decision 21 keeps this gap as on `main` in every shape, so the test holds that output, without a requirement tag. If the lead does not want it pinned, the test can go without loss to the others.

## Scenarios (bug fix)

_None._ Not a bug-fix lane.

## Not covered, and why

- **Finding 4, and the example `ed8d3e5f` adds to SHARED-DIAG-010** (RH5020 and RH8303 next to skipped text): not on this worklist, and no test was written. Whether an existing test pins the example was not checked.
- **RH5052 in a namespace:** a file attribute list cannot stand there.
- **`= 1;`, `:: x;`, and `++;` in a namespace:** the parser skips the whole line there and no element follows.
- **`where` / `async` / `: x` and `[ "a"`:** pinned by `SyntaxErrorOfTheNextElementPlacedBehindTheElementChangesNothing`.
- **Nothing below the comment between two using directives:** pinned by `SpecExampleCommentBelowSkippedTextBetweenUsingDirectivesGetsTheBlankLine`.
- **Two lines with a `)` between two using directives:** the formatter skips that file for a syntax error (run).
- **The full product of the axes of finding 3:** each value of each axis has a row, with six cross rows. `main` treated every combination of the product that was run alike, apart from `)` alone on its line.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~SkippedTextBlankLineTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH505"
scripts/test.sh --project architecture
```

## Follow-up candidates

One addition to the entry of `21-spec-author.md` in `00-lead.md`: between two using directives, a comment **below** a line that holds only skipped text gets no blank line either when a directive other than a region directive stands below the comment, also on `main` (run). No code damaged, no corpus file named. Mark: `register`, with that entry.
