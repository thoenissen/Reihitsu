Role: test implementer
Commit: acce1b6 (tests); this handover is amended into a follow-up commit
Verdict: tests written

No spec or maintainer answer fixes the mode's interface (tooling lane, no spec author), so these tests define it. Each choice below is internal tooling output the lead may change; if it does, the tests change with it through the lead.

## Interface the tests pin

- Option `--diagnostics-only`, accepted anywhere among the arguments, at most once (`apply-fix: --diagnostics-only may only be specified once.`). It takes the same `<diagnostic-id> <fixture-directory>` and `--lang-version`; `--max-iterations` is refused (`apply-fix: --max-iterations does not apply to --diagnostics-only.`), exit 2.
- Resolution needs only an analyzer reporting the ID; an ID no analyzer reports fails with the resolver's existing text `apply-fix: no analyzer reports '<id>'.`, exit 2. Without the option, a rule without a code fix is still refused as today.
- Output: first line `<id> -> <analyzer type names>` (no provider name). Per fixture and line ending, header `== <path> [LF|CRLF] == <n> diagnostic(s)` or `== no-diagnostic` / `parse-error` (the `analyzer-failure` token is pinned only at fixture level, see below). Under a reporting header, one line per diagnostic in source order: `<path>(<startLine>,<startColumn>)-(<endLine>,<endColumn>): <id>: <message>`, 1-based, end column exclusive (one past the last character). No diff, no fix status, no compiler diagnostics.
- Summary: `DIAGNOSTICS RUN: <n> fixture(s) x 2 endings — <d> diagnostic(s), <a> no-diagnostic, <f> analyzer-failure, <p> parse-error`, where `<d>` counts diagnostics and the others count arms.
- Exit codes: 0 when every arm is listed or no-diagnostic; 2 on any parse error or analyzer failure (as in the code-fix mode, so a crash never reads as "no diagnostic"). The wrapper's 0/2 mapping needs no change.
- Usage gains a second line `       apply-fix --diagnostics-only <diagnostic-id> <fixture-directory> [--lang-version <version>]` between the existing two.
- Fixture-level API, needed because no shipped analyzer throws: `FixtureRunner.CollectDiagnosticsAsync(ImmutableArray<DiagnosticAnalyzer> analyzers, string diagnosticId, string source, string lineEnding, string fixturePath, LanguageVersion languageVersion, CancellationToken cancellationToken = default)` returning `FixtureDiagnosticsResult` with `FixtureOutcome Outcome` and `ImmutableArray<Diagnostic> Diagnostics` (in source order, located under `fixturePath`). Outcomes pinned: `AnalyzerFailure`, `ParseError`, `NoDiagnostic` (each with empty `Diagnostics`); for a reporting fixture the tests only require an outcome that is none of the three, so the implementer chooses the member (for example a new `Reported`).

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CodeFixRunCommandDiagnosticsOnlyTests.ExecuteAsyncListsTheDiagnosticsOfARuleWithoutCodeFix` (option first / last) | issue goal: rule without code fix (RH8011) | `CodeFixRunCommand.ExecuteAsync` | fail (unknown argument) |
| `...ExecuteAsyncListsTheDiagnosticsOfARuleWithCodeFixWithoutFixing` | rule with code fix (RH7101), no fix applied, no compiler diagnostic, fixture untouched | same | fail |
| `...ExecuteAsyncListsEveryDiagnosticOfAFixtureInSourceOrder` | three diagnostics, source order, LF and CRLF | same | fail |
| `...ExecuteAsyncReportsNoDiagnosticNextToAReportingFixtureAndSummarizes` | no-diagnostic side, nested path, summary line | same | fail |
| `...ExecuteAsyncReportsAParseErrorAsAToolFailure` | parse error is exit 2; `--lang-version` reaches the parse check | same | fail |
| `...ExecuteAsyncAnalyzesForTheRequestedLanguageVersion` (10 / 11 / none) | `--lang-version` reaches the analyzer project, both sides | same | fail |
| `...ExecuteAsyncUnknownDiagnosticIdReturnsError` | no analyzer for the ID | same | fail |
| `...ExecuteAsyncRefusesMaximumIterations` | option conflict | same | fail |
| `...ExecuteAsyncRefusesTheOptionTwice` | duplicate option | same | fail |
| `...ExecuteAsyncWithoutTheOptionStillRefusesARuleWithoutCodeFix` | other side of the moved "needs a code fix" condition | same | pass (existing behavior) |
| `FixtureRunnerDiagnosticsTests.CollectDiagnosticsAsyncReportsAnalyzerFailure` | crash never reads as no-diagnostic (the issue's wrong-premise risk) | `FixtureRunner.CollectDiagnosticsAsync` | does not compile (API missing) |
| `...CollectDiagnosticsAsyncReturnsTheRequestedDiagnosticUnderTheFixturePath` | reported diagnostic, fixture path | same | does not compile |
| `...CollectDiagnosticsAsyncFiltersOtherDiagnosticIds` | ID filter (no shipped analyzer reports two IDs) | same | does not compile |
| `...CollectDiagnosticsAsyncReportsNoDiagnostic` | no-diagnostic | same | does not compile |
| `...CollectDiagnosticsAsyncReportsParseError` | parse error | same | does not compile |
| `CodeFixRunCommandLanguageVersionTests.ExecuteAsyncInvalidLangVersionArgumentsReturnError` (5 rows), `...ExecuteAsyncHelpNamesTheLangVersionOption` | existing tests of the exact usage text, changed to the new three-line usage | same | fail (usage not yet extended) |

No test carries a `[Requirement]` tag: no spec covers the tooling.

## Scenarios (bug fix)
Not a bug fix.

## Not covered, and why
- The shell wrapper `scripts/apply-fix.sh`: it forwards every argument but `--no-install` unchanged, and the mode returns only 0 or 2, which the wrapper already maps; no script tests exist in the repository.
- Option after `--`: the existing `--` handling (`TryParseArgument` checks `PositionalOnly` before every option) is pinned for `--lang-version` by `ExecuteAsyncLangVersionAfterDoubleDashIsTheFixtureDirectory`; the new option goes through the same branch structure.
- Analyzer failure at command level: no shipped analyzer throws, so it is pinned at fixture level; the command-level summary counter for it is pinned as `0 analyzer-failure`.
- Line-ending drift, document rename, iteration counts: code-fix-mode concerns; the mode applies no fix.
- Missing directory / no C# fixture in the mode: same `ExecuteCoreAsync` checks as the code-fix mode, already pinned by `ExecuteAsyncMissingDirectoryReturnsError` and the no-fixture test, if the implementer shares them; if it does not, the auditor should ask for them.
- Formatter/analyzer failure-class matrices: no analyzer, code fix, or formatter changes.

## Commands
```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.CodeFixRunCommand"
scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.FixtureRunnerDiagnosticsTests"
```
The command-test failures above were observed with `FixtureRunnerDiagnosticsTests.cs` moved aside (the project does not compile with it until the API exists): 18 failed, 40 passed, every new failure on the unknown `--diagnostics-only` argument or the usage text.

## Follow-up candidates
_None._
