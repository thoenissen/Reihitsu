Role: test implementer
Commit: the commit that adds this file (parent da4e4f6)
Verdict: tests written

Repair round 2. The default run found one more outdated test, which is repaired too. After the repairs, only the changed classes and the architecture tests ran again, not the whole default run.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit`: the same six rows, now on a wrap in front of `\|\|` (FMT-BREAK-086: not wrapped by length) | none (tool; `scripts/README.md`, accepted gaps) | `TemporaryDirectoryFixture` | passes: 97 and 150 (LF, CRLF) accepted; 151 (LF, CRLF) and 187 a differing gap |
| `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncFindsNoGapInAnAuthoredArgumentListWrapOverTheLimit`, new: the argument list | none (tool) | same | passes: 150 (LF, CRLF) `1 / 1 passed`, 1 accepted gap; 151 (LF, CRLF) and 187 `1 / 1 passed`, no accepted and no differing gap |
| `InterpolatedAttributeListLayoutTests.RemovedAttributeLineBreakOutsideTheInterpolationDoesNotCountInCSharp10`: formats without a maximum line length; inputs and expected texts unchanged | FMT-BREAK-044, FMT-BREAK-062 (tags unchanged) | `AssertRuleResult` | passes, all three rows |
| `LongExpressionCostTests.AssertCostComparableToControl`: summary only | none | - | - |

When operators are wrapped by width as well, the first test needs another construct; its summary says so.

## The further failure
Row `Clause` of `RemovedAttributeLineBreakOutsideTheInterpolationDoesNotCountInCSharp10` failed here and passes on `origin/main` (3eba3a4). Its joined `orderby` line has 159 characters, so the formatter now puts the second ordering on its own line. FMT-BREAK-088 and the maintainer's answer 11B decide that output, so the test was outdated. The test is about the attribute's line break, not the width, and passes `int.MaxValue` like the other such tests (05-test-implementer.md).

## Results
Default run (`scripts/test.sh`), with the first, second, and fourth repair of the table in place and before the third:

| Project | Passed | Failed | Skipped |
|---|---|---|---|
| Analyzer | 17254 | 0 | 0 |
| Formatter | 12405 | 1 (above, repaired since) | 0 |
| Core | 1071 | 0 | 0 |
| Cli | 697 | 0 | 1 (`OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory`, Windows only) |
| Architecture | 331 | 0 | 0 |
| Tooling | 577 | 0 | 0 |
| Playground | 177 | 0 | 0 |

Cost tests (`--project cost`, not part of the default run): Analyzer 33 passed, Formatter 33 passed.

After the third repair: `scripts/build.sh` 0 warnings, 0 errors; `InterpolatedAttributeListLayoutTests` 24 passed; `TriviaFreeCommandAcceptedGapTests` 34 passed; Architecture 331 passed.

## Not covered, and why
- No matrix: no production condition changes.
- The self-hosting tests did not run: the default run leaves them out. `WorkingDocumentsDirectoryContainsNoFiles` is one of them.

## Commands
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~TriviaFreeCommandAcceptedGapTests"`
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~InterpolatedAttributeListLayoutTests"`
- `scripts/test.sh`
- `scripts/test.sh --project cost`

## Follow-up candidates
_None._
