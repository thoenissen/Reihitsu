Role: test implementer
Commit: the merge of ffdb18c (origin/main when the merge started) into 57b5eff, which carries this handover
Verdict: tests written; no red test

The changes under test belong to code thoenissen/Reihitsu#962, #1533, and #2111 share, so this handover has one section. No production code changed. The task text carried no intended fix.

## Whole run

### Conflicts

- `RH8304`, `RH8305`, `RH8307`, `RH5404`, and `RH8303…AnalyzerTests.cs`: both sides kept. A line comparison finds every line of ffdb18c in the merged files, and every line of 57b5eff except six (four in `RH8304`, two in `RH8303`) that main itself rewrote for tabs outside the conflicts.
- `Base/AnalysisCostVerifier.cs`: the file of ffdb18c, unchanged. **`origin/main` has moved since the merge started**: it is at 62a9563, four commits further. The task named `git show origin/main:<path>`; that version passes a `LinearCostLimits`, a type of a later commit that the merged tree does not hold, so I took the version of the commit being merged. The four commits (`git log ffdb18c..62a9563`) are not in this merge.

### Tests

Formatter tests use `AssertRuleResult(input, expected)`: one pass, second pass, each phase alone, the FMT-PIPE-021 round trip, LF and CRLF. Code-fix tests run with LF and CRLF and analyze the fixed text again, so RH7207 does not report the result. The column *Before* is the result on 7252c77, in an export with these test files; every test passes on the merged tree.

`Formatter.Test/Regression/UsingDirectives/UsingDirectiveAdjacentDocumentationCommentTests` (new):

| Test | Requirement / failure class | Before |
|---|---|---|
| `CommentThatLeadsADirectiveIsSeparatedFromTheOneBehindTheDirectiveInFront` | FMT-USING-010, FMT-USING-008, FMT-PIPE-021 | red |
| `CommentThatLeadsTheFirstDirectiveIsSeparatedFromTheOneBehindAnExternAlias` | FMT-USING-010, FMT-USING-008, FMT-PIPE-021 | red |
| `CommentThatLeadsANamespaceIsSeparatedFromTheOneBehindTheNewLastDirective` | FMT-USING-007, FMT-USING-010, FMT-PIPE-021 | red |
| `LinesOfOneCommentBehindADirectiveStayTogether` | FMT-USING-010, FMT-USING-006 | green, the other side |

`Analyzer.Test/Formatting/RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAdjacentCommentTests` (new, `BatchCodeFixTestsBase`; the existing class would exceed the 3,000 lines of RH2111):

| Test | Requirement / failure class | Before |
|---|---|---|
| `FixSeparatesTheCommentThatLeadsADirectiveFromTheOneBehindTheDirectiveInFront` | FMT-USING-010, FMT-USING-008, FMT-PIPE-021, RH7207-004 | red |
| `FixSeparatesTheCommentThatLeadsTheFirstDirectiveFromTheOneBehindAnExternAlias` | FMT-USING-010, FMT-USING-008, FMT-PIPE-021, RH7207-004 | red |
| `FixSeparatesTheCommentThatLeadsANamespaceFromTheOneBehindTheNewLastDirective` | FMT-USING-007, FMT-USING-010, FMT-PIPE-021, RH7207-004 | red |
| `FixKeepsTheLinesOfOneCommentBehindADirectiveTogether` | FMT-USING-010, FMT-USING-006 | green, the other side |
| `FixWritesNoBlankLineBetweenADocumentationCommentAndAnOrdinaryCommentThatLeadsADirective` | FMT-USING-010 | green, the other side |
| `FixWritesNoBlankLineBetweenADocumentationCommentAndAnOrdinaryCommentThatLeadsANamespace` | FMT-USING-007 | green, the other side |
| `FixLeavesNoSpaceBehindADirectiveThatSharedItsLine` (*Finding 5*) | FMT-USING-006, FMT-USING-008 | green |
| `FixAllCorrectsEveryDiagnostic` (inherited; the first shape in two namespaces) | FC-008 | red |

Existing formatter classes:

| Test | Requirement / failure class | Before |
|---|---|---|
| `UsingDirectiveDocumentationCommentTests.CommentPlacedAboveItsDirectiveStartsALineWhereTheDirectivesSharedOne` (*Finding 5*) | FMT-USING-006, FMT-USING-008, FMT-CLEAN-010 | green |
| `TrailingCommaWhitespaceTests.SpacesAroundTheTrailingCommaOfAnEnumInFrontOfALineBreakLeaveNoWhitespace` | FMT-STRUCT-019, FMT-CLEAN-001, FMT-PIPE-004 | red |
| `TrailingCommaWhitespaceTests.SpacesAroundTheTrailingCommaBehindADocumentationCommentInFrontOfALineBreakLeaveNoWhitespace` | FMT-STRUCT-019, FMT-CLEAN-001, FMT-PIPE-004 | red |
| `TrailingCommaWhitespaceTests.SpacesAroundTheTrailingCommaOfAWrappedArrayInitializerInFrontOfALineBreakLeaveNoWhitespace` | FMT-STRUCT-020, FMT-CLEAN-001, FMT-PIPE-004 | red |

Failure messages read: the enum and the array comma test differ by the one space at the end of the line, and the namespace fix by the missing blank line. The messages of the other red tests were not read.

The two *Finding 5* tests pin the output across the removal of the branch; they do not show a defect. `27-implementer.md` says, by reading, that the fixes kept the space behind `using B;` on that input before the repair. The RH7207 fix on 7252c77 did not keep it.

## Not covered, and why

- An attribute list behind the block, and a `///` comment behind the directive with none in front of the next: checked by hand in `28-spec-author.md`; the task limits the new tests to the three changes.
- The fixes of RH7201 to RH7206: the task asks for one of the seven.

## Commands

Release build of the solution: no warning, no error. `scripts/format.sh` was run on the touched files.

- `scripts/test.sh --no-build --project formatter --filter "FullyQualifiedName~UsingDirectiveAdjacentDocumentationCommentTests|FullyQualifiedName~UsingDirectiveDocumentationCommentTests|FullyQualifiedName~TrailingCommaWhitespaceTests"`: 70 passed.
- `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH8304Xml|FullyQualifiedName~RH8305Summary|FullyQualifiedName~RH8307Text|FullyQualifiedName~RH5404Element|FullyQualifiedName~RH8303Element|FullyQualifiedName~RH7207Using"`: 852 passed.
- `scripts/test.sh --no-build --project architecture`: 368 passed.
- `scripts/test.sh --no-build --project cost --filter "FullyQualifiedName~RH5104CommentsMustBeOnTheirOwnLineAnalysisCostTests"`, one user of `AnalysisCostVerifier`: 8 passed. The other cost classes were not run.

## Follow-up candidates

_None._
