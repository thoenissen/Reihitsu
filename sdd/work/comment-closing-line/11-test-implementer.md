Role: test implementer
Commit: 4bb12b942a85610e89c057580c4da6323733302d
Verdict: tests written

Every new test passes on HEAD. One contradiction between requirements needs a decision (*Findings*). My session carried two background messages of the user to the coordinator; I took nothing from them.

## Tests

A = `CodeBehindCommentClosingLineTests`, U = `UsingDirectiveCommentClosingLineTests`, E = `ReihitsuFormatterUsingDirectivesTests` (the entry point the using fixes call), X = the analyzer test class of the rule. Formatter and fix tests run LF and CRLF, and A and U a second pass as well.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `SpecExampleDocumentationCommentBehindARemovedAccessorBlock` (`First` and `Second`) | FMT-STRUCT-012, FMT-UNSUP-005 | `AssertRuleResult` | passes; fails on 749cf58~1 |
| A `DocumentationCommentBehindARemovedAccessorBlockStaysBehindTheComment`, 4 rows (the variants of 09) | FMT-STRUCT-012, FMT-UNSUP-005 | `AssertRuleResult` | pass; all fail on 749cf58~1 |
| A `OrdinaryCommentBehindTheClosingBraceKeepsTheAccessorBlock`, 2 rows | FMT-STRUCT-012 | `AssertRuleResult` | pass |
| A `DocumentationOfTheMemberBehindAConvertedPropertyStartsTheLineBelowTheComment`, 2 rows | FMT-STRUCT-015, FMT-DOC-001, FMT-UNSUP-005 | `AssertRuleResult` | pass |
| U `DirectiveBehindAMovedUpLastDirectiveStartsItsLineInFrontOfADocumentedType`, 3 rows (the new example of FMT-USING-005 among them) | FMT-USING-005, -006, FMT-UNSUP-005 | `AssertRuleResult` | pass; fail on `main` |
| U `DirectiveBehindAMovedUpLastDirectiveStartsTheLineBelowBothCommentsInFrontOfANamespace` | FMT-USING-005, -006, FMT-UNSUP-005 | `AssertRuleResult` | passes, also on `main` |
| U `DocumentedTypeBehindTheBlockStartsBelowTheCommentOfTheNewLastDirective` (section 8) | FMT-USING-007, FMT-UNSUP-005 | `AssertRuleResult` | passes, also on `main` |
| E `CodePutBehindACommentOverSeveralLinesStartsTheNextLine`, 1 new row | FMT-USING-005, -007, FMT-UNSUP-005 | `AssertOrganizes` | passes; fails on `main` |
| X RH7203 `FixStartsTheLineBelowACommentOverSeveralLinesWithTheCodeItPutsThere`, 1 new row (section 8, fix now offered) | RH7203-004, FMT-USING-005, -007, FMT-UNSUP-005 | `VerifyCodeFixWithEndOfLine` | passes; fails on `main` |
| X RH7203 `CommentOverSeveralLinesInFrontOfTheDocumentationOfATypeIsReportedWithoutFix`, 2 rows (section 9, second case) | RH7203-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` | pass, also on `main` |
| X RH7203 `FixMovesACommentOverSeveralLinesUpNextToADocumentationComment`, 2 rows | RH7203-004, FMT-USING-005, -006, -007 | `VerifyCodeFixWithEndOfLine` | pass, also on `main` |
| X RH3209 `CommentOverSeveralLinesWithADocumentationCommentBehindABraceWithholdsTheFix`, 3 rows | SHARED-FIX-017 | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` | pass, also on `main` |

## Results

| Code, with the new test files | Formatter filter | Analyzer filter |
|---|---|---|
| HEAD | 60 passed | 11 passed |
| 749cf58~1 | 5 failed (the 5 cases marked above), 55 passed | 11 passed |
| `origin/main` | 41 failed, 19 passed; most of the failures are the tests of 05 | 3 failed, 7 passed |

`scripts/test.sh --project architecture`: 368 passed.

## Findings

**1. FMT-STRUCT-012 contradicts itself together with FMT-DOC-014, FMT-DOC-003, and SHARED-COMMENT-001; b97d1b9 decides it by example only.**

- FMT-STRUCT-012: when both the statement's semicolon and the closing brace carry a trailing comment, the block MUST be kept.
- FMT-DOC-014: a documentation comment that documents nothing and stands behind other text trails that text, although the parser gives it to the next token, and the code around it is laid out as around an ordinary comment. The two exceptions it names concern a comment *in front of* a removed brace.
- By these sentences, `set { _value = value; /* a⏎b */⏎} /** d */` keeps its block, as it does with `/* d */`. HEAD and `main` convert it, and the new example of FMT-STRUCT-012 shows the conversion.
- The `Second` half of that example also puts `/** e */ }` on a line of its own. FMT-DOC-003 says a comment that documents nothing MUST NOT be moved from behind other text, and FMT-DOC-014 puts the line break between the comment and the `}`. `main` writes `b */ /** e */ }`; HEAD writes the new line.

I first wrote these tests with the kept block as the expected output; 7 cases failed on HEAD. After b97d1b9 I replaced those expectations with the outputs of its example, because an explicit example states exactly this input. The tests therefore pin the example, not a resolution of the contradiction. If the block is to be kept, the first two tests of the table change.

**2. The same comment behind an accessor that is not the last one keeps the block.** Observed on HEAD, 749cf58~1, and `main` alike:

| Input | Output |
|---|---|
| `get { return v; /* a⏎b */⏎} /** d */⏎set { v = value; }` | block of `get` kept, `} /** d */` |
| `set { v = value; }⏎get { return v; /* a⏎b */⏎} /** d */⏎}` | `get => v; /* a⏎b */ /** d */` |

The new sentence of FMT-STRUCT-012 (a documentation comment behind the removed brace changes nothing) does not cover the first row. No test pins it.

## Not covered, and why

- A type on the line of the documentation comment behind the moved directive (`/* a⏎b */ /** d */ class C`): that input holds the shape and is refused; `UnsupportedCommentClosingLineCodeTests` pins a comment between the `*/` and the code.
- RH3210: it shares the fix with RH3209 (`GetOnlyMemberExpressionBodyCodeFixProviderBase`, the only caller of the conversion outside the formatter). The fix never makes this conversion next to such a comment, because SHARED-FIX-017 withholds it.
- RH7201, RH7202, RH7204 to RH7207: they reach the using phase through `OrganizeUsingDirectivesInDocumentAsync`, which E tests. RH7201 on the section 9 input with `Microsoft.CodeAnalysis` offered no fix either (`scripts/apply-fix.sh`).

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~CodeBehindCommentClosingLineTests|FullyQualifiedName~UsingDirectiveCommentClosingLineTests|FullyQualifiedName~CodePutBehindACommentOverSeveralLinesStartsTheNextLine"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~CommentOverSeveralLines|FullyQualifiedName~FixMovesACommentOverSeveralLinesUp"
```

The second filter also matches `FixStartsTheLineBelowACommentOverSeveralLines…`.

## Follow-up candidates

- The contradiction of finding 1 also exists with comments on one line, on `main` as on HEAD, so outside this run's shape: `set { v = value; /* a */⏎} /** d */` becomes `set => v = value; /* a */ /** d */`, and with `// a` the `/** d */` moves to a line of its own, while `/* d */` keeps the block. Two comments around the brace of an accessor block are a rare input; the output compiles and loses no comment.
