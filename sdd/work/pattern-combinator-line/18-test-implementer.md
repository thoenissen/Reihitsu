Role: test implementer
Commit: f81cb1a (the tree this round started from)
Verdict: tests written

Repair round 2, worklist item 3: two tags added, no assertion changed, no new test. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Tests

Both are in `RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzerTests` and run under LF and CRLF. The requirement column lists all tags each test now carries.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleLineBreakInsideACommentDoesNotWrapTheChain` | RH5309-004, RH5309-007 (new), SHARED-COMMENT-012 | `VerifyNoCodeFixIsOffered` | green |
| `SpecExampleCombinatorBehindTheEndOfACommentIsJudgedByThePlaceTheCommentStartsAt` | RH5309-001, RH5309-002, RH5309-007 (new), SHARED-COMMENT-012 | `VerifyNoCodeFixIsOffered` | green |

Both assert what RH5309-007 states for a combinator behind the `*/` of a comment that spans several lines:

- The first test's `a` is the requirement's withheld example `a`; the second test's `a` is its withheld example `b`.
- The helper verifies that exactly the marked combinators are reported, then asks the code fix for each reported diagnostic on its own and fails when any of them gets an action. Another withheld diagnostic in the same source therefore cannot hide an offered fix.

## Not covered, and why

- RH5309-007, fix offered on the line below the comment's end: pinned and tagged by `FixKeepsTheTriviaInFrontOfTheCombinator`, row "Comment that spans lines above the combinator".

## Commands

- `scripts/build.sh`: Release, 0 warnings, 0 errors.
- `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH5309"` (leaves out the cost category): 243 passed, 0 failed.
- `scripts/test.sh --no-build --project architecture`: 375 passed, 0 failed.

## Follow-up candidates

_None._
