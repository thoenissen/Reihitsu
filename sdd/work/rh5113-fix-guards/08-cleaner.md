Role: cleaner
Commit: see git log (this commit)
Verdict: clean

## Formatted
_None._ (formatter changed 0 of 6 files)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| MSTEST0037 (5 errors) | tests/Reihitsu.Core.Test/SyntaxNodeUtilitiesTests.cs lines 378, 379, 404, 405, 421 | `Assert.IsTrue(x.Any(pred), msg)` rewritten to `Assert.Contains(pred, x, msg)`; same predicate, collection, and message |

## Unresolved
_None._

## Checks
scripts/build.sh: 0 Warning(s), 0 Error(s).
core SyntaxNodeUtilitiesTests: Passed 123/123. analyzer RH5113|RH5514: Passed 239/239.

## Follow-up candidates
_None._
