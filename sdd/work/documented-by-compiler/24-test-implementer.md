Role: test implementer
Commit: 8001602 (specs the tests follow; the tests are in the commit that adds this file)
Verdict: tests written

Repair round 1: decisions 22 and 24, findings 1, 2, and 4 of 22-auditor.md.

## Tests

Paths are under `tests/Reihitsu.Analyzer.Test/Documentation/`. The RH8107 and RH8202 tests of one name are twins; `RH8107` rows are tagged RH8107-006, `RH8202` rows RH8202-003, except where noted.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoCodeFixNextToIgnoredOrDelimitedComment` (14 rows RH8107, 15 rows RH8202, each under LF and CRLF) | SHARED-DOC-028, RH8107-006 / RH8202-003; FC-001, FC-007, FC-044 | `VerifyNoCodeFixIsOffered` | all rows fail: the fix is offered |
| `VerifyCodeFixWithoutDelimitedOrIgnoredCommentBesideTheReportedOne` (both rules) | SHARED-DOC-028, RH8107-006 / RH8202-003 | `Verify`, Fix All included | passes |
| `VerifyNoCodeFixBehindIgnoredCommentWhenADocumentationCommentWouldBeLeft` (both rules, changed) | SHARED-DOC-028, RH8107-006 / RH8202-003 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoCodeFixWhenTheDocumentingCommentsWouldStayTheSame` (RH8107, changed) | SHARED-DOC-028 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `PartialTypeDocumentationTests.VerifyUnionWithParameterElementInGeneratedPartIsNotJudged` | SHARED-DOC-019, SHARED-DOC-026 | `VerifyRule` | passes |

Rows 1 to 5 of the first test are the inputs of finding 1: the plain input, blank lines between the comments, the `/**<returns>*/` comment last, an ignored comment in front, and the element first with the summary last. The other rows are the branches of decision 22: an ignored `///` comment above a directive, an ignored `/** */` comment above `/* */`, an ignored comment above two `///` comments, and a `/** */` comment first, in the middle, or last among several, with the reported element inside or outside it. RH8202 has one row more (`/**<value>*/` below a summary), which the changed RH8107 test pins for RH8107.

The offered test covers three `///` comments separated by blank lines, the middle one holding only the element; two reported elements in different `///` comments; a single `/**<returns>*/` and a single `/** <returns> */`; one `///` comment below an ordinary comment and one below a directive.

### Changed expectations

| Old test | Rule | Old expectation | New expectation |
|---|---|---|---|
| `VerifyCodeFixWhenADocumentationCommentIsLeft`, now `VerifyNoCodeFixBehindIgnoredCommentWhenADocumentationCommentWouldBeLeft` | RH8107, RH8202 | Fix offered on `Run`, `Stop`, `Pause` below an ignored comment, leaving the summary, `/** */`, and `///` | Reported, no fix |
| `VerifyCodeFixWhenTheDocumentingCommentsStayTheSame`, now `VerifyNoCodeFixWhenTheDocumentingCommentsWouldStayTheSame` | RH8107 only; RH8202 had no twin | Fix offered on `Run`, `Stop`, `Open` (ignored comment) and `Pause`, `Resume` (`/** */` next to `///`) | Reported, no fix |

`VerifyNoCodeFixWhenTheRemovalWouldLeaveAnOrdinaryCommentBetweenTwoComments` (RH8107) keeps its expectation; only its summary no longer calls the input a specification example.

### Result

Analyzer filter below: 220 passed, 35 failed (RH8107 18, RH8202 17). Every failure is `Assert.IsEmpty(actions)`, a fix offered where decision 22 withholds it. Architecture: 368 passed. After that run only the line breaks of four documentation comments changed.

## Not covered, and why

- Finding 3: no test, as decision 23 says.
- The `/` or `*` directly behind the element (decision 25): goes to the register, no test.
- Fix All where the fix is withheld: `VerifyFixAllKeepsElementsWhoseFixWouldPublishAnIgnoredComment` (both rules) pins it for an ignored comment. `rg CanRemoveElement src` shows one call in each provider's `RegisterCodeFixesAsync`, so there is one gate for both reasons.
- `///` comments separated by a blank line with a reported element first or last: `VerifyCodeFixRemovesTheElementOfALaterComment` (both rules).
- Second example of SHARED-DOC-028: `Pause` is row 1 (`Runs` instead of `Pauses`), `Resume` its own row. First example: `Run` in `VerifyNoCodeFixWhenTheRemovalWouldPublishAnIgnoredComment`, `Stop` in the changed test.
- RH8036 for the union: the unjudged check does not depend on the accessibility group, and the spec's example names RH8035.
- A changed expectation outside the two classes: `rg` finds both providers in no other test file.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8107V|FullyQualifiedName~RH8202V|FullyQualifiedName~PartialTypeDocumentationTests"
scripts/test.sh --project architecture
```

The two calls can run at the same time; their builds take turns.

## Follow-up candidates

_None._
