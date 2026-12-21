Role: test implementer
Commit: f773f318b5613dee4fd2a11e35ad370eaa5e1d78
Verdict: tests written

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `StackLimitedScriptRunnerTests.ScriptSeesTheRequestedStackLimitAndItsArguments` (1024, 2048) | FC-017 / FC-033, no requirement, no tag | `StackLimitedScriptRunner.RunAsync` | pass |
| the 7 cases of the three `*ScriptDeepNestingTests` | unchanged | `StackLimitedScriptRunner.RunRepositoryScriptAsync`, `DeeplyNestedFixture`, `CapturedOutput` | pass |
| `CodeFixRunCommandDiagnosticsOnlyTests`, `CodeFixRunCommandLanguageVersionTests` | unchanged | `CapturedOutput` | pass |

New helpers in `tests/Reihitsu.Tooling.Test/Helpers/`:

- `CapturedOutput`: `SplitLines` (`string[]`, five classes) and `FromFirstHeader` (was `ExtractListing` / `ExtractReport`).
- `DeeplyNestedFixture.CreateSource`: was `CreateNestedSource`.
- `StackLimitedScriptRunner`: `RunAsync` takes any script path and holds the `ulimit` command, with the fixed label `stack-limit`; `RunRepositoryScriptAsync` calls it for a script under `scripts/` and appends `--no-install`.

Established:

- The body of `CreateSource` has the same MD5 as each of the three removed bodies (compared before formatting).
- With `ulimit -s "$1" &&` removed from the launcher, both cases of the new test fail on the limit alone (observed `8192`, expected `1024` and `2048`); restored, both pass.
- Test names, data rows, and assertions of the five existing classes are unchanged; only the helper calls in them differ.
- Results: deep nesting 7 of 7; the new class with the two `CodeFixRunCommand` classes 41 of 41; architecture 331 of 331.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- Failure classes of the formatter, analyzers, and code fixes: none of that code changes.
- The shape of the generated fixture has no test of its own; the MD5 comparison above covers the move.
- `CapturedOutput` has no test of its own: its bodies moved unchanged, and the five classes use them.
- The splits in `TriviaFreeCommandAcceptedGapTests` and `CompileFixtureCommandTests` stay (decision 2).

## Commands
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~ScriptDeepNesting"`
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~StackLimited|FullyQualifiedName~CodeFixRunCommandDiagnosticsOnly|FullyQualifiedName~CodeFixRunCommandLanguageVersion"`
- `scripts/test.sh --project architecture`

## Follow-up candidates
_None._
