Role: test implementer
Commit: 31380c3
Verdict: tests written

Repair round 1, decision 23. This adds to `21-test-implementer.md`. No production code and no spec was edited. The prompt carried no suspected cause and no hoped-for verdict.

## Tests

In `RH5104CommentsMustBeOnTheirOwnLineSharedTargetLineTests`, under LF and CRLF:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| NoFixIsOfferedPastADocumentationCommentThatDocumentsNothingInFrontOfAWrappedStatement | RH5104-007 | `Verify`, `GetCodeFixActionsAsync` | passes |

The input is `/** x */ a =` / `1; // c` in a method. Both comments are reported. The test asserts that no fix is offered for `// c` and that `/** x */` keeps its own fix, so it asks for the actions of each comment and does not use `VerifyNoCodeFixIsOffered`.

Isolation: in a throwaway clone outside the repository, now deleted, `WouldPassCommentOrDirective` let every documentation comment on the target line pass, whether or not it documents a declaration. There the new test failed under both line endings because a fix was offered for `// c`; the other 66 tests of the class passed.

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **The fix for `// c` after `/** x */` has moved:** outside decision 23, which asks for one no-fix test; not checked here.

## Commands

```shell
scripts/test.sh --project analyzer --filter "ClassName~RH5104CommentsMustBeOnTheirOwnLineSharedTargetLineTests"
scripts/test.sh --project architecture
```

Results: 68 of 68 and 368 of 368 pass.

## Follow-up candidates

_None._
