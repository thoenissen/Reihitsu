Role: test implementer
Commit: 0c9c1d525d44fca36f769c41e331830a95007f25
Verdict: tests written

Repair round 2, findings 1 and 4 of `13-auditor.md`. The prompt carried no intended fix beyond the two findings. Production code is untouched.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzerTests.ParenthesisThatStartsItsLineIsNotReported`, new rows `Form feed in front of the indentation, LF` and `..., CRLF` | RH6006-004 | `Verify(source)` | green |
| `RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzerTests.BracketThatStartsItsLineIsNotReported`, the same two rows | RH6007-004 | `Verify(source)` | green |
| `OpeningBraceSpacingTests`, renamed from `InitializerBraceSpacingTests` (class and file, `git mv`) | unchanged | unchanged | green |

The gap of the new rows is `\n\f` or `\r\n\f`, then 12 spaces. The source holds the escape `\f`, checked with `cat -A`; neither file holds a raw form feed byte. The CRLF rows change the line break of the gap only; the rest of the source has LF.

**The new rows fail without the distinction.** In a throwaway worktree, since removed, `GetSpanBehindPreviousToken` returned `GetSpan(sourceText, token)` alone. Of the 155 RH6006 and RH6007 tests, exactly the 4 new rows failed, each with `expected "0" actual "1"` and the report of its own rule at line 6, column 2, the run behind the form feed. The other 151 passed.

**References to the old class name.** `git grep InitializerBraceSpacing` outside `sdd/work/` found the class itself and the checked-in `binaries/Reihitsu.Formatter.dll`. The binary is left: `/bump-version` rebuilds it.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- Another whitespace character than a form feed, such as a vertical tab: `GetSpan` stops its run at every character but a space and a tab, so each takes the same path.
- The other side of the condition, a bracket on the line of the token in front of it: pinned by the existing tests that report such a gap.
- Findings 2 (accepted) and 3 (repaired in `dfaca26`) need no test.

## Commands
After `scripts/build.sh --configuration Debug` (0 warnings, 0 errors), each with `--no-build --configuration Debug`:

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH6006"`: 94 passed, 0 failed
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH6007"`: 61 passed, 0 failed
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~OpeningBraceSpacingTests"`: 44 passed, 0 failed
- `scripts/test.sh --project architecture --filter "FullyQualifiedName~Test"`: 375 passed, 0 failed

## Follow-up candidates
_None._
