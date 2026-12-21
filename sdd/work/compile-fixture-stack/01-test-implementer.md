Role: test implementer
Commit: (this commit; see `git log -1 -- sdd/work/compile-fixture-stack/01-test-implementer.md`)
Verdict: reproduced

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CompileFixtureScriptDeepNestingTests.CompileReportsADeeplyNestedFixtureTheSameWayUnderEveryStackSize(6400)` | Issue goal (no requirement; tooling); FC-033, FC-034 | `RepositoryScriptRunner.RunProcessAsync` through `bash -c "ulimit -s <n> && exec bash scripts/compile-fixture.sh ..."` | Fails: `Stack overflow.` on stderr, at 1024 KB already |
| `CompileFixtureScriptDeepNestingTests.CompileReportsADeeplyNestedFixtureTheSameWayUnderEveryStackSize(1600)` | Issue goal (no requirement; tooling) | same | Fails: `Stack overflow.` at 1024 KB (compiles at 8192 KB today) |

File: `tests/Reihitsu.Tooling.Test/Unit/CompileFixtureScriptDeepNestingTests.cs`, modelled on `ApplyFixScriptDeepNestingTests` and using its fixture generator (6400 / 1600 nested parenthesized `dynamic` invocations; valid C#). For each stack size 1024, 2048, 8192 KB it asserts: no `Stack overflow` on stderr, the line `== Deep.cs == compiles`, the summary `COMPILE-FIXTURE: 1 fixture(s) — 1 compiled, 0 with errors`, exit code 0; then that exit code and report (from the first `== ` line on) are identical across the three sizes. No requirement tags: no spec covers the tool.

The expected value `compiles` comes from the fixture being valid C#, not from a patched shim. Feasibility only: a throwaway copy of the shim outside the repository (Task.Run plus `System.Threading.DefaultStackSize` = 64 MB, as in `scripts/apply-fix/`) reported `== Deep.cs == compiles`, exit 0, for both nestings under 1024 and 8192 KB; the copy was deleted and nothing in the repository was patched.

## Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| 6400 nesting, directory argument, `ulimit -s 1024` | LF | `scripts/compile-fixture.sh` | reproduced | Observed `Stack overflow.`, repeated frames in `LanguageParser.ScanType` / `ScanTupleType`, no per-file report; expected a per-file report |
| 6400 nesting, default 8192 KB stack | LF | same | reproduced | Observed `Stack overflow.` in binding (`AnalyzedArguments`), no report; expected `compiles` |
| 1600 nesting, `ulimit -s 1024` | LF | same | reproduced | Observed `Stack overflow.` in `ScanType`; expected the report seen at 8192 KB |
| 1600 nesting, 8192 KB | LF | same | report | `== Deep.cs == compiles`, exit 0 |

## Not covered, and why
- CRLF: the command does not split arms by line ending (unlike apply-fix); the stack depth does not depend on the line ending. Not a layout change.
- File argument versus directory argument: both reach the same loop in `CompileFixtureCommand.ExecuteCoreAsync` (`foreach (var (fixturePath, displayPath) in fixtures)` → `FixtureRunner.GetLibraryCompileErrorsAsync`); the stack issue is in that shared call, so one test (directory) covers both.
- A fixture with compile errors: the error path uses the same compilation call; the deep-nesting fixture is chosen to compile so the expected report is exact.
- Formatter, code-fix, analyzer, trivia and unsupported-shape failure classes and matrices: the change touches no analyzer, fix, or formatter.
- FC-046 (cost): the change adds no walk; out of scope.
- `scripts/README.md` sentence: documentation, no test (decision 1 in `00-lead.md`).

## Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/compile-fixture-stack/timing.log scripts/test.sh --no-install --project tooling --filter "FullyQualifiedName~CompileFixtureScriptDeepNestingTests"
scripts/test.sh --project architecture   # passed, 331/331
```

## Follow-up candidates
_None._
