Role: implementer
Commit: 1bf1118ecd1e39a997bbdf828f5b4a1110dae022
Verdict: #2011: tests pass; #2013: nothing on the worklist

Repair round 1. The prompt marked each finding's suggested change as a suggestion only. It carried no intended fix, suspected cause, or hoped-for verdict to ignore.

## thoenissen/Reihitsu#2011

Worklist: auditor findings #2 (with lead decision 6), #3, and #4 (`05-auditor.md`).

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/CodeFixRunCommand.cs` | New `internal static GetDirectoryFixtures(string fullDirectory)`, placed next to the shared `--lang-version` parser. It is the one statement of which files are fixtures (`*.cs`, recursive), their order (ordinal on the full path), and their display path (relative, forward slashes), and it returns `List<(string FullPath, string DisplayPath)>`. `ExecuteCoreAsync` calls it. `RunFixturesAsync` now takes the tuples and no longer takes `fullDirectory`, so it no longer computes the display path itself. The class summary names both shared members (finding #4) | auditor #2, decision 6; auditor #4 |
| `src/Reihitsu.Tooling/CompileFixtureCommand.cs` | The directory branch calls `CodeFixRunCommand.GetDirectoryFixtures`. The copied enumeration and its comment are removed, and the comment's reason now lives in the helper's summary | auditor #2, decision 6 |
| `src/Reihitsu.Tooling/FixtureRunner.cs` | The class summary also covers compiling a single fixture on its own, with no analyzer or code fix (`GetLibraryCompileErrorsAsync`) | auditor #4 |
| `scripts/README.md` *The fixture compiler* | The reference set is now described as it is: every assembly the running host was started with (.NET 11 framework, Roslyn, Reihitsu), not the analyzer tests' .NET 9 reference assemblies. It says what follows from that: a fixture can compile here and still fail in a test. It also names the output-kind difference: `apply-fix.sh` keeps the workspace default, a console application, and this command compiles a library | auditor #3 |
| `scripts/compile-fixture.sh` header | The same two facts, in comment form | auditor #3 |

I verified that the ad-hoc workspace's default output kind is a console application before writing it down. A scratch app outside the repository, built against the Roslyn assemblies the Playground build ships, created a project with `ProjectInfo.Create` and no compilation options, and it printed `ConsoleApplication`.

No new type (decision 6). The helper returns a tuple list, the same shape `CompileFixtureCommand` already used.

### Policy owners
- Fixture selection, order, display path: `rg -n "EnumerateFiles|GetRelativePath" src/Reihitsu.Tooling` finds only `CodeFixRunCommand.GetDirectoryFixtures` (lines 101, 103). One owner, which `CompileFixtureCommand` and `CodeFixRunCommand.ExecuteCoreAsync` both call.
- `--lang-version` parsing: `rg -n "TryParseLanguageVersion\(" src/Reihitsu.Tooling` finds the definition and its two callers, as before.

### Production diff size
- `git diff --shortstat origin/main...HEAD -- src` at 1bf1118: 4 files changed, 422 insertions(+), 72 deletions(-).
- Delta of this round: 3 files changed, 28 insertions(+), 21 deletions(-). No new type.

### Deleted special cases
_N/A._

### Tests run
```shell
scripts/build.sh --configuration Debug                                   # 0 Error(s)
scripts/test.sh --configuration Debug --project tooling                  # Passed! Failed: 0, Passed: 288
scripts/test.sh --configuration Debug --project architecture             # Passed! Failed: 0, Passed: 281
```
`scripts/format.sh` over the three C# files changed nothing (0 of 3). No test was changed. The ordering tests from `06-test-implementer.md` pass with the shared helper.

### Disputed tests or scope
_None._ The only addition is the internal helper, with two callers in the one assembly (decision 6).

### Architecture findings
_None._

### Follow-up candidates
_None new._ The reference-set mismatch between `FixtureRunner.CreateDocument` and the test harness is already a follow-up candidate in `00-lead.md`. The docs now state it rather than fix it.

## thoenissen/Reihitsu#2013

Nothing on the worklist; no file changed.
