Role: test implementer
Commit: 561f7cd (specs the tests follow; the tests are in the commit that adds this file)
Verdict: tests written

Repair round 1: decision 27. The examples of the changed SHARED-DOC-028 are among the rows.

## Tests

In `RH8107VoidReturnValueMustNotBeDocumentedAnalyzerTests` and `RH8202ValueTagMustNotBeUsedAnalyzerTests` under `tests/Reihitsu.Analyzer.Test/Documentation/`, twins with the same rows. Every row runs under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoCodeFixInFrontOfSlashOrAsterisk` (25 rows) | SHARED-DOC-028, RH8107-006 / RH8202-003 | `VerifyNoCodeFixIsOffered` | all rows fail: the fix is offered |
| `VerifyCodeFixInFrontOfCommentEndNextLineOrOtherText` (7 rows) | SHARED-DOC-028, RH8107-006 / RH8202-003 | `Verify` | passes |
| `VerifyFixAllKeepsTheAdjacentElementInFrontOfSlashOrAsterisk` (3 rows) | SHARED-DOC-028, RH8107-006 / RH8202-003 | `Verify`, Fix All included | all rows fail: both elements are removed |

- Withheld: `/` and `*` directly behind the element and behind spaces, a tab, or both; in `///` comments between blank lines and in one comment, and in `/** */` comments; behind an element over several lines, an empty element, and an element with text in front. `*/` behind an element in a `///` comment is withheld too, because it ends no comment there. So are `**/` and `/*/` behind an element in a `/** */` comment, because their first character does not start the end of the comment.
- Offered: `*/` directly behind the element and behind a tab, behind an element on one line and over several lines; a next line that starts with `*` or `*/`, trailing blanks behind the element included; and `and/or` behind the element, where `/` is not the first character.
- Fix All: `/` directly behind the second element, `*` behind a space, and `*` in a `/** */` comment. The first element is removed, the second stays reported.

### Changed expectations

None. A search of `tests/` for `</returns>`, `</value>`, `<returns/>`, or `<value/>`, with or without markup, followed on its line by `/` or by a `*` that does not start `*/`, found nothing before these tests.

### Result

Analyzer filter below: 204 passed, 56 failed (28 for each rule), only rows of the two tests marked as failing. Architecture: 368 passed; only two data rows of the first test were added after that run.

## Not covered, and why

- `/**<returns>x</returns>*/` and `/** <returns>x</returns> */` as the only comment: `VerifyCodeFixWithoutDelimitedOrIgnoredCommentBesideTheReportedOne` (`Stop` and `Pause`, both rules) pins them.
- Both conditions of SHARED-DOC-028 at once: each one withholds the fix on its own, and both are pinned.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8107V|FullyQualifiedName~RH8202V"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
