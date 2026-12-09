Role: test implementer
Commit: 049e1cf9 (base of this repair; the tests are committed on top of it)
Verdict: tests written

Repair round 1, worklist: auditor finding #1 (a, b, c) from `05-auditor.md`. Finding #2 is not mine. My prompt carried no intended fix, suspected cause, or hoped-for verdict. Tooling lane, no spec: no test carries a `[Requirement]` tag. Production code is unchanged.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TriviaFreeCommandMeasurementTests.ExecuteAsyncRemovesCommentsBeforeFormatting`, new row `class C\n{\n    int/* c */x;\n}\n` (1a) | – (FC-003, FC-017: the between-code branch of `TriviaFreeCommentRemover.RemoveAt`) | `TriviaFreeCommand.ExecuteAsync` | passes; fails with `not measured, comment removal failed: 1` when the added `SyntaxFactory.Space` is replaced |
| `TriviaFreeCommandMeasurementTests.ExecuteAsyncCountsAFileTheFormatterSkipsForSyntaxErrors` (1b) | – (FC-003, FC-017: `GetSkipStatus`) | same | passes; asserts `skipped for syntax errors: 1` and the two other skip counts at 0, `measured: 1` |
| `TriviaFreeCommandMeasurementTests.ExecuteAsyncCountsAFileTheFormatterSkipsForHiddenCode` (1b) | – (FC-003, FC-017: `GetSkipStatus`) | same; the carrier is a multi-line `/* */` holding `#endif` inside `#if true`, the shape `PipelineTraceCommandTests.ExecuteAsyncHiddenCodeIsSkippedWithoutRunningAnyPhase` uses | passes; asserts `skipped for hidden code: 1`, the two other skip counts at 0, `excluded for directives: 0`, `measured: 1` |
| `TriviaFreeCommandArgumentTests.ExecuteAsyncClonesAndMeasuresACloneUrl` (1c, strengthened) | – (FC-017) | same; the fixture repository's `git rev-parse --short=12 HEAD` through a new private `RunGitAsync` that returns stdout (`TryRunGitAsync` now delegates to it) | passes; asserts `== <url> (<12-char sha>) ==` |

Mutation check, each run against the 27 tests and reverted (`git checkout`) before commit:
- `result.Add(SyntaxFactory.Space)` → `ElasticMarker` in `TriviaFreeCommentRemover`: only the new row fails (`comment removal failed: 1`).
- `SyntaxErrors` ↔ `HiddenCode` swapped in `GetSkipStatus`: both new skip tests fail.
- Both mapped to `null` (measured): both new skip tests fail.
- Header writes a 7-char commit instead of the full one: the clone test fails. (Dropping the commit from the header entirely does not compile: S1172 on the then-unused parameter.)

## Scenarios (bug fix)
Not a bug fix.

## Not covered, and why
- Hint items in `05-auditor.md` (undecodable files, `Differs` with no gap, wrapper `--`/`--no-install`): not in my worklist; the lead decided them (`00-lead.md`, decision 8).
- The clone test stays `Inconclusive` without git, as before.

## Commands
```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TriviaFreeCommandArgumentTests"
scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TriviaFreeCommandMeasurementTests"
```

## Follow-up candidates
_None._
