Role: test implementer
Commit: fa2d1c9a
Verdict: tests written

One helper call changed (decision 8 of `00-lead.md`); source text, expected text, line endings, and requirement tags are unchanged. No production code is touched.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests.VerifyFixWritesNoLineBreakBetweenTheClausesOfAQueryInAnArgument` (LF, CRLF) | FMT-PIPE-035, FMT-BREAK-105 | `VerifyEachCodeFixWithEndOfLine`, before `VerifyCodeFixWithEndOfLine` | pass |

The new helper applies the fix once per marked diagnostic, each time to the raw result of the previous fix, and compares the exact text. It asserts no less than the old one.

### The same mismatch in the other tests of this run's diff

Every analyzer test the diff adds or changes was checked. None needs a change.

- RH3004, RH5102, RH5111, RH5302 (2), RH5303, RH5307, RH5308: one marked diagnostic, `VerifyCodeFixWithEndOfLine`.
- RH5201 `VerifyFixInsideAnInterpolatedStringKeepsTheClausesOfAQuery`: three marked diagnostics of one chain with `VerifyCodeFixWithEndOfLine`. One fix aligns the whole chain, so the single-fix comparison is right and passes; `VerifyEachCodeFixWithEndOfLine` is for diagnostics that a single fix cannot all remove.
- RH5401, RH5419 `VerifyFixIsWithheldForAQuery`: two marked diagnostics; `VerifyNoCodeFixIsOffered` checks every reported diagnostic.
- RH3202 (2), RH5403, and the formatter tests of RH5115 and RH5401: the helper is not changed by the run, and the implementer's focused run passed them.

## Not covered, and why

No new test: the change corrects a helper call and adds no condition.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5101|FullyQualifiedName~RH5201MethodChainsShouldBeAlignedFirstCallTests"
scripts/test.sh --project architecture
```

Analyzer: 150 passed, 0 failed (all RH5101 classes and the RH5201 class above). Architecture: 368 passed, 0 failed.

## Follow-up candidates

_None._
