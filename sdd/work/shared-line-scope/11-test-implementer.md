Role: test implementer
Commit: 52e9718
Verdict: #1773: tests written; #1443: tests written

This is repair round 1, for the finding in `10-spec-checker.md` (check 8, a missing tag). My prompt carried no intended fix, suspected cause, or hoped-for verdict. I touched no production file and no spec file. No expected value and no input changed.

## thoenissen/Reihitsu#1773

### Tests

No change. The finding does not concern this issue.

### Not covered, and why

As in `05-test-implementer.md`.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1443

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifyContainingClosingBraceBehindABlockCommentOnItsLineKeepsTheFixAndGetsALineOfItsOwn` | SHARED-EMPTY-006, SHARED-EMPTY-009, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` (LF, CRLF) | pass |

What changed:
- I added `[Requirement("SHARED-EMPTY-006")]`. The test's input and expected output are the same text as the new SHARED-EMPTY-006 example in `sdd/specs/shared/empty-type-declarations.md`: the containing namespace's closing brace behind `/* note */;` on its line, separated by SHARED-FIX-007 (*The closing brace of the list*).
- The summary now says the test verifies that specification example.
- The `SHARED-EMPTY-009` and `SHARED-FIX-007` tags stay, as `08-test-implementer.md` explains.
- The spec checker also found no other test carrying SHARED-EMPTY-006 in the diff. The new example is the only SHARED-EMPTY-006 example the run adds, and this test covers it.

### Not covered, and why

_None beyond `05-test-implementer.md`._

### Follow-up candidates

_None._

## Whole run

- `scripts/format.sh` on the changed test file: formatted 0 of 1 file(s).
- Focused test: `Passed! - Failed: 0, Passed: 2, Total: 2` (LF and CRLF).
- `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 302, Total: 302`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifyContainingClosingBraceBehindABlockCommentOnItsLineKeepsTheFixAndGetsALineOfItsOwn"
scripts/test.sh --project architecture
```
