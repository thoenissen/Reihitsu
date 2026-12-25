Role: test implementer
Commit: f4cdf3c
Verdict: tests written

Decision 27: the class of finding 5 in `31-auditor.md`. This adds to the earlier test implementer handovers. The prompt carried no suspected cause and no hoped-for verdict. No production code and no spec was edited. "Expected now" is the result on the unchanged production code.

## Tests

Every test asserts that the diagnostic is reported and that no code fix is offered, under LF and CRLF. "Parsed" is `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed`, which runs `Parse` and `Diagnose`; "every mode" is `VerifyNoCodeFixIsOfferedInEveryDocumentationMode`, which adds `None` and the same code with ordinary comments.

### Finding 5

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5413 `VerifyDocumentationOfTheNextDeclarationBehindTheSemicolonWithholdsTheFix` (3 rows: `// note` with `///`, `// note` with `/** */`, `#pragma` with `///`) | SHARED-EMPTY-012 | parsed, and `VerifyNoCodeFixIsOffered` in `None` | passes |
| RH7102 `DocumentationOfTheNextFieldBehindTheConstantWithholdsTheFix` (2 rows: `///`, `/** */`) | SHARED-ORDER-009 | parsed | passes |
| RH3209 `MultiLineDocumentationOfAMemberBehindTheMemberWithholdsFix` | SHARED-GETONLY-008 | parsed | passes |
| RH3209 `MultiLineDocumentationOfTheMemberBehindAMemberWithholdsFix` | SHARED-GETONLY-008 | parsed | passes |
| RH3102 `DocumentationCommentBehindTheStatementInsideAnInterpolatedStringWithholdsTheFix` (2 rows: `///`, `/** */`) | RH3102-004 | every mode | passes |
| RH3103 `CommentBehindTheTypeInsideAnInterpolatedStringWithholdsTheFix` (2 rows: `/* c */`, `/** c */`, one per branch of the check) | RH3103-005 | every mode | passes |
| RH7004 `DocumentationCommentBehindALastUsingDeclarationInAnInterpolationWithholdsTheFix` (2 rows: `///`, `/** */`) | RH7004-007 | parsed | passes |

### `StatementBracesCodeFixProviderBase`

It refuses because of a comment in three places. With all three removed in the copy, every existing test of RH5405, RH5406, and RH5407 passed, so no test isolated any of them. An input still reaches each: in the first two, the body stands below the header, so the fix leaves the comment's line as it is and SHARED-FIX-017 does not apply. This is ordinary code, not only code in a string.

| Test (RH5407) | Refusal | Requirement / failure class | Helper | Expected now |
|---|---|---|---|---|
| `NoFixIsOfferedForABodyBelowAnIfBehindACommentOnItsLine` | a comment in front of the owner on its line | SHARED-BRACE-003 | every mode | passes |
| `NoFixIsOfferedForABodyBelowAnElseBehindACommentBehindAClosingBrace` | `IsSeparatedByWhitespaceOnly`, between `}` and `else` | SHARED-BRACE-003 | every mode | passes |
| `NoFixIsOfferedForABodyBelowAnElseIfWithACommentBetweenItsKeywords` | `IsSeparatedByWhitespaceOnly`, between `else` and `if` | SHARED-BRACE-003 | every mode | passes |
| `NoFixIsOfferedForABodyWhoseCommentContinuesOntoALaterLineInsideAnInterpolatedString` | a delimited comment behind the body carries it onto a later line | SHARED-BRACE-003 | every mode | passes |

### Isolation

One throwaway clone outside the repository, now deleted, held a switch for each of the nine guards and left SHARED-FIX-017 on.

| Guards removed | Result of the 17 new test cases |
|---|---|
| none | 17 pass |
| all nine | 17 fail, each because a code fix was offered |
| each one alone | exactly the cases of that guard fail |

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **The other rules of a shared guard** (RH5412, RH5414 to RH5416, RH5418; RH7103, RH7109; RH3210; RH5405, RH5406): decision 27 asks for one rule per shared guard, and the guard is in the shared base class or helper.
- **Another line ending inside a comment behind the body** (`HoldsOtherLineBreak` in `StatementBracesCodeFixProviderBase`): `NoFixIsOfferedForALineFeedInsideACommentBehindTheBodyInACarriageReturnLineFeedDocument` pins it; it fails in the clone without that check.
- **The refusals for directives and disabled text** in the same class: SHARED-FIX-017 is about comments and cannot stand in for them.
- **RH7102 and RH7004 in the documentation mode `None`:** their requirements do not withhold the fix for the comment there. **RH3209 in `None`** was not tested.

## Commands

```shell
scripts/test.sh --project analyzer --filter "ClassName~RH3102|ClassName~RH3103|ClassName~RH3209|ClassName~RH5407|ClassName~RH5413|ClassName~RH7004UsingDeclarationsShouldNotBeUsedMoved|ClassName~RH7102"
scripts/test.sh --project architecture
```

Results: 481 of 481 and 368 of 368 pass. The Release build of the solution shows 0 warnings, RH2111 included.

## Output questions

_None._

## Follow-up candidates

_None._
