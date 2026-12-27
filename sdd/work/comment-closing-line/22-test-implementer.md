Role: test implementer
Commit: db619f5
Verdict: tests written

Repair round 2, finding 1 of 20, with the clarified FMT-PIPE-039 and RH7101-008 of 21. My session carried background messages of the user to the coordinator; I took nothing from them. The auditor's suggested change was not used; the expected values follow from FMT-PIPE-039, FMT-PIPE-018, FMT-PIPE-029, and RH7101-008, and were then confirmed on `main` (f1eb98c), with the same test files in a worktree of `main`.

On HEAD (db619f5, no change to `src/` since the audit), 15 of the new formatter rows and 10 of the new analyzer rows fail. On `main` all of these pass, except the two formatter rows marked "both", which also pin the refusal of answer 1.

## Tests

F: `ReihitsuFormatterFieldSplitTests`, through `FormatNodeInDocumentWithContextAsync`. Its helpers run LF and CRLF, compare the exact text, and run a second pass; `AssertRefused` checks the unchanged text and the reported location. A: `RH7101DoNotCombineFieldsTypeShapeTests`; every test runs LF and CRLF. "Fails" means on HEAD, until the repair.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| F `SpecExampleLineBreakOfAMemberLeftOutBehindACommentOverSeveralLinesDoesNotRefuseTheInput` | FMT-PIPE-039 | `AssertNotRefused`, `AssertSplitsTarget` | fails |
| F `SpecExampleCodeOfAMemberLeftOutBehindACommentOverSeveralLinesDoesNotRefuseTheInput` | FMT-PIPE-039 | same | fails |
| F `SpecExampleTargetBehindACommentOverSeveralLinesRefusesTheInput` | FMT-PIPE-039 | `AssertRefused` | passes (refusal of answer 1, so fails on `main`) |
| F `MemberLeftOutBehindACommentOverSeveralLinesDoesNotRefuseTheInput`, 10 rows | FMT-PIPE-039, FMT-PIPE-018 | `AssertNotRefused`, `AssertSplitsTarget` | 3 fail: `///` comment; another comment between the two; two members left out. 7 pass: blank line, line comment, or directive in front of the target; ordinary comment; first comment on one line; both comments, or the comment, on a member left out |
| F `MemberLeftOutBehindACommentOverSeveralLinesDoesNotRefuseAMemberOnTheTargetsLine`, 3 rows | FMT-PIPE-039, FMT-PIPE-029 | same | all fail: member left out on its own line; three members on one line; three members on the comment's closing line |
| F `MemberLeftOutBehindTheTargetAndACommentOverSeveralLinesDoesNotRefuseTheInput`, 4 rows (`}` is the next kept token) | FMT-PIPE-039, FMT-PIPE-010 | same | 3 fail: comment behind the target; behind a member on its line; code of the member left out. 1 passes: line comment in front of `}` |
| F `ColumnsOfTheTargetDoNotDependOnAMemberLeftOutBehindACommentOverSeveralLines` | FMT-PIPE-039, FMT-PIPE-017, FMT-PIPE-018 | same | fails |
| F `RefusedCommentInTheTargetIsReportedInsteadOfTheCommentInFrontOfAMemberLeftOut` | FMT-PIPE-039, FMT-UNSUP-001 | `AssertRefused` | fails: the location is that of the other comment |
| F `CommentOverSeveralLinesInFrontOfCodeThatReachesThePhasesRefusesTheInput`, 7 rows (the other side) | FMT-PIPE-039, FMT-UNSUP-026 | `AssertRefused` | 5 pass; 2 fail by the reported location ("In front of the target", "Inside the member on the target's line"). All 7 fail on `main` (answer 1), so these 2 fail on both |
| A `SpecExampleLineBreakOfAMemberBehindACommentOverSeveralLinesDoesNotWithholdTheFix` | RH7101-008 | `VerifyCodeFixWithEndOfLine` | fails, LF and CRLF |
| A `MemberBehindACommentOverSeveralLinesDoesNotWithholdTheFix`, 11 rows | RH7101-008 | same | 4 fail: the 3 of F, and code of the member left out; 7 pass, as in F |
| A `MemberBehindACommentOverSeveralLinesDoesNotWithholdTheFixBehindAMemberOnTheDeclarationsLine`, 2 rows | RH7101-008 | same | both fail |
| A `FixAllSplitsEveryDeclarationOfATypeWithAMemberBehindACommentOverSeveralLines` | RH7101-008, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | fails, LF and CRLF |
| A `CommentOverSeveralLinesOnTheDeclarationsLastLineWithholdsTheFix`, 2 rows | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | pass, also on `main` |
| A `MemberOnTheDeclarationsLineWithCodeBehindACommentOverSeveralLinesWithholdsTheFix`, 3 rows (the other side) | RH7101-008, SHARED-FIX-010 | same | pass. The 2 rows with the comment inside a method fail on `main` (answer 1); the third passes there because of SHARED-FIX-017 |

`AssertRefused` now converts the line endings of the shape it is given, which it needs for a comment that spans lines; the existing callers pass one-line comments, so nothing changes for them. No existing test changed its expected value.

The condition that withholds the fix on `main` where the comment stands behind the declaration, which 20 and 21 left open, is SHARED-FIX-017 (`ReihitsuCodeFixProviderBase`): the fix would change a line on which such a comment stands. It withholds the fix for one-line comments there too.

LF and CRLF: the F helpers and the A tests with a `front` parameter stop at the first failure, so a failing row shows LF only; for the line break of the member left out, `scripts/apply-fix.sh` and the spec-example test show both line endings failing on HEAD.

## Not covered, and why

- A: three members on the comment's closing line (`*/ int a; int y; int c, d;`) gets no fix on `main` or HEAD (`apply-fix.sh`). F covers it at the entry point.
- A comment that spans lines directly in front of the target or of a neighbor on its line, without a member left out: pinned by `FieldSplitNextToAMemberBehindTheCommentIsRefused` and the `…WithholdsTheFix` tests in `RH7101DoNotCombineFieldsCommentAndDirectiveTests`.
- A member left out that holds the shape inside itself: pinned by `FieldSplitBesideAMemberWithTheCommentOnItsOwnLinesIsNotRefused`.
- Documentation mode `None`: no caller passes it to the formatter (`sdd/policy.md`, *Supported inputs*).
- The remaining failure classes: a test-only change to one copy of the context; the auditor's dismissals in 20 stand.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterFieldSplitTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7101DoNotCombineFieldsTypeShapeTests"
scripts/test.sh --project architecture
```

| Tree | Formatter class | Analyzer class |
|---|---|---|
| HEAD (db619f5) | 64 passed, 15 failed | 68 passed, 10 failed |
| `main` (f1eb98c) | 66 passed, 8 failed | 76 passed, 2 failed |

Every failure on HEAD is a refusal or a missing fix, or one of the 3 wrong locations; every failure on `main` is a missing refusal of answer 1. `Reihitsu.ArchitectureTests`: 368 passed on HEAD.

## Follow-up candidates

_None._
