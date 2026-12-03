Role: test implementer
Commit: 414d556
Verdict: tests written

Repair round 2. The finding is auditor finding 1 on thoenissen/Reihitsu#1636 (`13-auditor.md`), lead decision 11, and the requirement is RH5110-006 (commit 03fa4df). The prompt carried no suspected cause or hoped-for verdict beyond decision 11.

All tests are in the existing RH5110 classes:
- `tests/Reihitsu.Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.cs` (A)
- `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineFormatterTests.cs` (F)

No existing test asserts an output this change alters. I ran `rg` over every RH5110 test for a comment in front of a declaration's first token, and no other test project quotes RH5110 diagnostics.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `VerifySpecificationExampleOfDeclarationsBehindACommentOnTheirLineIsNotReported` (spec example 1) | RH5110-006 | `Verify(source)` | fail: 4 diagnostics reported (class, `/** d */` method, multi-line-comment method, extension block) |
| A `VerifyClassBehindABlockCommentOnItsLineIsNotReported` | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyStructBehindABlockCommentOnItsLineIsNotReported` | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyInterfaceBehindABlockCommentOnItsLineIsNotReported` | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyRecordBehindABlockCommentOnItsLineIsNotReported` | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyUnionBehindABlockCommentOnItsLineIsNotReported` | RH5110-006 | `Verify(source, onConfigure)` with `UnionSupport` | fail: reported |
| A `VerifyDelegateBehindABlockCommentOnItsLineIsNotReported` | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyMethodBehindABlockCommentOnItsLineIsNotReported` | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyLocalFunctionBehindABlockCommentOnItsLineIsNotReported` | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyExtensionBlockBehindABlockCommentOnItsLineIsNotReported` | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyExtensionBlockBehindABlockCommentOnItsLineIsNotReportedForAClauseOneLevelDeeperThanTheLine` (the formatter's layout, the auditor's no-progress input) | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyExtensionBlockBehindADelimitedDocumentationCommentOnItsLineIsNotReported` (`/** d */`) | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyNoClauseOfAMethodBehindABlockCommentOnItsLineIsReported` (two clauses, the second on the first clause's line) | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifySpecificationExampleOfCommentsThatDoNotStopTheReportIsFixed` (spec example 2, LF/CRLF): a comment behind the first token, a comment in front of a later token, a comment on the line above | RH5110-006, RH5110-003 | `Verify(source, fixed)`: iterative and Fix All over 4 diagnostics | pass |
| A `VerifyExtensionBlockBelowABlockCommentIsFixedInOneApplication` (LF/CRLF) | RH5110-006, RH5110-003 | `VerifyCodeFixWithEndOfLine` | pass |
| A `VerifyClassBelowASingleLineDocumentationCommentIsReportedAndFixed` (LF/CRLF): the `///` trivia holds its own line break, so no separate end-of-line trivia stands between it and the token | RH5110-006, RH5110-003 | `VerifyCodeFixWithEndOfLine` | pass |
| A `VerifyMethodBelowAMultiLineCommentIsReportedAndFixed` (LF/CRLF): the multi-line comment ends on the line above | RH5110-006, RH5110-003 | `VerifyCodeFixWithEndOfLine` | pass |
| A `VerifyClassBelowADirectiveIsReportedAndFixed` (LF/CRLF): a directive in the leading trivia is not a comment | RH5110-006, RH5110-003 | `VerifyCodeFixWithEndOfLine` | pass |
| A `VerifySpecificationExampleOfAMethodInsideAClassBehindACommentIsFixedAlone` (spec example 3, LF/CRLF) | RH5110-006, RH5110-003 | `VerifyCodeFixWithEndOfLine` | fail: the class `D` is also reported (2 diagnostics, 1 expected) |
| F `VerifyFormattedExtensionBlockBehindABlockCommentOnItsLineIsNotReported` (the auditor's closure: the formatter's output stays unchanged and is not reported) | RH5110-006 | `VerifyFormatter(source)`, LF/CRLF | fail: reported at (4,9) |
| F `VerifyFormatterOutputOfAnExtensionBlockBehindABlockCommentOnItsLineIsNotReported` (input and output are both not reported; the output is the FMT-BREAK-023 and FMT-INDENT-017 layout the auditor observed) | RH5110-006, FMT-BREAK-023 | `VerifyFormatter(input, fixed)`, LF/CRLF, second pass | fail: input reported at (3,35) |
| F `VerifyFormattedMethodBehindABlockCommentOnItsLineIsNotReported` | RH5110-006 | `VerifyFormatter(source)`, LF/CRLF | fail: reported at (4,9) |

Focused run on this head: 123 tests in the two classes, 18 fail and 105 pass. Every failure is a diagnostic the analyzer still reports on a declaration with a comment in front of its first token on that token's line, which RH5110-006 says it must not report. All the boundary tests (reported and fixed) pass. `scripts/test.sh --project architecture` passes 282 of 282, so `EveryRequirementOfAnEnforcedSpecIsCovered` is now green.

## Scenarios (bug fix)
_Not a bug-fix reproduction; repair round._

## Not covered, and why

- **`{ /* c */ class C<T> where …`**, a comment in the previous token's trailing trivia. The spec author probed it (`14-spec-author.md`, `edge/b.cs`: fixed in 1 iteration), and RH5110-006 excludes it through "leading trivia". The fixed layout for this shape involves splitting the `{` line, and no spec example states it. Writing the expected value would mean copying the code's output (FC-035). The not-reported side does not apply to this shape.
- **A comment in front of an attribute list** (`/* c */ [Obsolete] void M<U>() where …`): the first token is `[`, so this is the not-reported side, by the same leading-trivia check of the first token. Not added: the class and method tests already pin the check, and RH5110-006 names the `[` only as the first token.
- **Per-kind CRLF on the not-reported side**: `Verify(source)` reports diagnostics only, and the RH5110-006 condition (a comment with no line break before the token) does not depend on the line-break form. The line-break boundary is covered under LF and CRLF by the `///`, multi-line-comment, line-above, and formatter tests.
- **Fix All**: spec example 2 runs Fix All over 4 diagnostics in one document through `Verify(source, fixed)`. Example 3 pins that a nested declaration is fixed alone while its refused parent stays as written.
- **Failure classes**:
  - FC-013, FC-007, FC-009: covered by the formatter-closure tests and the one-application tests.
  - FC-003, both sides of the condition: covered as listed above.
  - FC-015: the requirement applies to every owner kind, and one not-reported test per kind pins that the guard is not limited to the extension block.
  - The other classes cannot be reached by a change that only suppresses a report: no rewrite, no new node, no column computation.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
