Role: test implementer
Commit: d329976
Verdict: #2117: tests written; #2118: tests written (no change)

Follow-up pass for `00-lead.md`, *Decisions taken*, rows 16 and 17, which decide the two disputes in `06-implementer.md`, *Disputed tests or scope*. The prompt carried no intended fix, suspected cause, or hoped-for verdict. No production code touched.

## thoenissen/Reihitsu#2117

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.VerifyFixKeepsTheLineBreakBehindTheClassKeyword` (LF, CRLF; renamed from `VerifyFixJoinsTheLineBreakBehindTheClassKeyword`) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `UnsupportedDeclarationKeywordAndDesignationCommentTests.FindUnsupportedSyntaxAnswersForABuiltNode` (namespace row rebuilt) | FMT-UNSUP-017; FC-043 | `FindUnsupportedSyntax` | passes |

### Changes (row 16)

- The test now asserts RH5110-003's output, unchanged from `main`: `class⏎    C<T> where T : class⏎{⏎}` fixes to `class⏎    C<T>⏎    where T : class⏎{⏎}`. RH5110-003 (*In front of the first clause*) keeps the header's lines "also where formatting the document would … join a line break inside it", and its later line `    C<T>` starts right of the declaration's indentation, so *Code that cannot keep its lines* does not apply.
- The tag changed from FMT-BREAK-066 to RH5110-003: the test is derived from that sentence. It no longer tests FMT-BREAK-066.
- I kept the test instead of dropping it. No existing RH5110 test pins a kept line break in the keyword–name gap. The nearest one, `VerifyFixKeepsTheLineBreakBehindAnAttributeListInTheParameterList`, pins a kept break inside the parameter list. That gap is joined by a different rule, so it is not the gap this run newly joins.
- The change doc's RH5110 bullet under *Code-fix results* still says the fix joins. Removing it is the spec author's part of row 16; I did not touch the change doc.

### Changes (row 17)

- The namespace row built its node with `SyntaxFactory.ParseMemberDeclaration("namespace /* c */ N { }")`. That returns `null` for a namespace.
- It now uses `SyntaxFactory.ParseCompilationUnit("namespace /* c */ N { }").Members[0]`, and the same for the node without the comment. The assertions are unchanged: reason `NamespaceKeywordReason`, location at `/* c */`, and no answer without the comment.
- Rows for the type declaration and the pattern are unchanged.

## thoenissen/Reihitsu#2118

No test changed. `FindUnsupportedSyntaxAnswersForABuiltNode` also holds #2118's pattern row, and that row is unchanged.

## Not covered, and why

Nothing new. Both changes correct existing tests; the matrix in `05-test-implementer.md` is otherwise unchanged.

## Commands

The Release build currently fails on production code: `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs(259,30): error RH2009` (cognitive complexity 20, limit 15), in a member changed by 91282cd. So these runs used `--configuration Debug`, where the same diagnostic is a warning:

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.VerifyFixKeepsTheLineBreakBehindTheClassKeyword"
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~UnsupportedDeclarationKeywordAndDesignationCommentTests.FindUnsupportedSyntaxAnswersForABuiltNode"
```

Result: 2/2 and 1/1 passed.

## Follow-up candidates

_None._ The RH2009 build error is in this run's own production change, not out of scope; it goes to the implementer.
