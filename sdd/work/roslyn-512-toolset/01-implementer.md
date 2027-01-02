Role: implementer
Commit: a616343e5754a68f96e75eb5402ea90bd1a4f752
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `Directory.Build.props` | `RoslynVersion` 5.13.0 to 5.12.0; the `Microsoft.Net.Compilers.Toolset` reference and its comment removed | Goal 1, 2 |
| `scripts/proof/verify-text-only.cs` | `#:package Microsoft.CodeAnalysis.CSharp` 5.13.0 to 5.12.0, the only other place that names the version | Goal 1 |
| `scripts/lib/dotnet-env.sh` | `DOTNET_ROLL_FORWARD` export and comment removed | Goal 2 |
| `.github/workflows/SonarCloud.yml`, `deploy-pages.yml`, `release.yml` | `DOTNET_ROLL_FORWARD` `env:` block and comment removed | Goal 2 |
| `binaries/*.dll` (4) | Rebuilt from tag `v1.11.0` against Roslyn 5.12.0 | Goal 3 |

No documentation named the toolset, so no document changed (goal 5). `DOTNET_ROLL_FORWARD` in `scripts/benchmark/benchmark.cs` stays: it implements that script's own `--roll-forward` option. The removed global export also reached `benchmark.sh` without the option, so its runs again use the runtime each version targets, as `scripts/README.md` says.

## How the binaries were produced

All four come from one build of commit `c2cfb76fc51d413c28ad79b0220c27328a4a6b01` (tag `v1.11.0`) in a detached worktree outside the repository, since removed, with SDK 11.0.101 and its own compiler (5.12.0.0):

```shell
git worktree add --detach /tmp/w1110 v1.11.0
cd /tmp/w1110
sed -i 's/<RoslynVersion>5.13.0</<RoslynVersion>5.12.0</; /Microsoft.Net.Compilers.Toolset/d; /<Analyzer Include=/d' Directory.Build.props
dotnet build src/Reihitsu.Analyzer.CodeFixes/Reihitsu.Analyzer.CodeFixes.csproj -c Release -v minimal   # 0 warnings, 0 errors; builds the other three as references
# copied src/<project>/bin/Release/netstandard2.0/<project>.dll of each of the four projects to binaries/
```

`Directory.Build.props` was the only file edited there. The `<Analyzer>` items were removed for that build because the 5.12 compiler rejects the tag's own 5.13 binaries (`CS9057`); analyzers do not affect the compiled output.

The informational version changes its commit from `f6e47bf3` to `c2cfb76f`: the old binaries were built before the bump was committed, the new ones from the tagged bump. `git diff f6e47bf3 v1.11.0` holds only the version line in `Directory.Build.props` and the four binaries, so the source is the same.

### Evidence read from the files

Read with `System.Reflection.Metadata`. Each line: file, assembly version, informational version, type and method count, then the SHA-256 hash and every assembly reference.

Before:

```text
Reihitsu.Analyzer.CodeFixes.dll | 1.11.0.0 | 1.11.0+f6e47bf30f4831f7dc0ecf2c3faddac2066ed0af | 1005 types, 3097 methods
   sha256 f48401dedff401d6801d7a94b2ddc5658ebc41795078970687cfd9b878fb61f2
   refs: Microsoft.CodeAnalysis 5.13.0.0, Microsoft.CodeAnalysis.CSharp 5.13.0.0, Microsoft.CodeAnalysis.Workspaces 5.13.0.0, netstandard 2.0.0.0, Reihitsu.Analyzer 1.11.0.0, Reihitsu.Core 1.11.0.0, Reihitsu.Formatter 1.11.0.0, System.Collections.Immutable 10.0.0.0, System.Composition.AttributedModel 10.0.0.10, System.Memory 4.0.2.0
Reihitsu.Analyzer.dll | 1.11.0.0 | 1.11.0+f6e47bf30f4831f7dc0ecf2c3faddac2066ed0af | 740 types, 2757 methods
   sha256 1ec38d604c7b5560b63692ea4f501929d13d55cab1689c59bee5c836b2432c24
   refs: Microsoft.CodeAnalysis 5.13.0.0, Microsoft.CodeAnalysis.CSharp 5.13.0.0, netstandard 2.0.0.0, Reihitsu.Core 1.11.0.0, System.Collections.Immutable 10.0.0.0, System.Memory 4.0.2.0, System.Reflection.Metadata 10.0.0.0, System.Text.Json 11.0.0.0
Reihitsu.Core.dll | 1.11.0.0 | 1.11.0+f6e47bf30f4831f7dc0ecf2c3faddac2066ed0af | 162 types, 1031 methods
   sha256 8830e8dfc6506a9a501823cb03c3a97f4faa150f8064dd99532126ec7e7e40f6
   refs: Microsoft.CodeAnalysis 5.13.0.0, Microsoft.CodeAnalysis.CSharp 5.13.0.0, netstandard 2.0.0.0, System.Collections.Immutable 10.0.0.0, System.Memory 4.0.2.0
Reihitsu.Formatter.dll | 1.11.0.0 | 1.11.0+f6e47bf30f4831f7dc0ecf2c3faddac2066ed0af | 404 types, 2140 methods
   sha256 cde161229040dfcc157d0e9d3f12ce4b75d8afc311ee6d3e0b516b04011c4913
   refs: Microsoft.CodeAnalysis 5.13.0.0, Microsoft.CodeAnalysis.CSharp 5.13.0.0, Microsoft.CodeAnalysis.Workspaces 5.13.0.0, netstandard 2.0.0.0, Reihitsu.Core 1.11.0.0, System.Collections.Immutable 10.0.0.0, System.Memory 4.0.2.0
```

After:

```text
Reihitsu.Analyzer.CodeFixes.dll | 1.11.0.0 | 1.11.0+c2cfb76fc51d413c28ad79b0220c27328a4a6b01 | 1005 types, 3097 methods
   sha256 3ee7083ef7aa84799a1f439165d814c28b6037ad033fa5d60a473a8912aa7597
   refs: Microsoft.CodeAnalysis 5.12.0.0, Microsoft.CodeAnalysis.CSharp 5.12.0.0, Microsoft.CodeAnalysis.Workspaces 5.12.0.0, netstandard 2.0.0.0, Reihitsu.Analyzer 1.11.0.0, Reihitsu.Core 1.11.0.0, Reihitsu.Formatter 1.11.0.0, System.Collections.Immutable 10.0.0.0, System.Composition.AttributedModel 10.0.0.10, System.Memory 4.0.2.0
Reihitsu.Analyzer.dll | 1.11.0.0 | 1.11.0+c2cfb76fc51d413c28ad79b0220c27328a4a6b01 | 740 types, 2757 methods
   sha256 bf0f18c8d0e79f365160c954f7af2b48a07b10fc58af2ca5e638ea5a4077c70f
   refs: Microsoft.CodeAnalysis 5.12.0.0, Microsoft.CodeAnalysis.CSharp 5.12.0.0, netstandard 2.0.0.0, Reihitsu.Core 1.11.0.0, System.Collections.Immutable 10.0.0.0, System.Memory 4.0.2.0, System.Reflection.Metadata 10.0.0.0, System.Text.Json 11.0.0.0
Reihitsu.Core.dll | 1.11.0.0 | 1.11.0+c2cfb76fc51d413c28ad79b0220c27328a4a6b01 | 162 types, 1031 methods
   sha256 62df5246720788fc4376168484ca7e36126f94da633f78fbfa26f6ae0a59da44
   refs: Microsoft.CodeAnalysis 5.12.0.0, Microsoft.CodeAnalysis.CSharp 5.12.0.0, netstandard 2.0.0.0, System.Collections.Immutable 10.0.0.0, System.Memory 4.0.2.0
Reihitsu.Formatter.dll | 1.11.0.0 | 1.11.0+c2cfb76fc51d413c28ad79b0220c27328a4a6b01 | 404 types, 2140 methods
   sha256 dfd970f26679cfb583c4725d1b2f9ad9427c7092e17f17eccf87be536de86372
   refs: Microsoft.CodeAnalysis 5.12.0.0, Microsoft.CodeAnalysis.CSharp 5.12.0.0, Microsoft.CodeAnalysis.Workspaces 5.12.0.0, netstandard 2.0.0.0, Reihitsu.Core 1.11.0.0, System.Collections.Immutable 10.0.0.0, System.Memory 4.0.2.0
```

Old and new hold the same types, method names, resources, and string literals (10,483 entries compared, no difference). The IL length of some methods differs, for example 12 to 21 bytes in `get_FixableDiagnosticIds`; the likely cause is that the old binaries were compiled by the 5.13 compiler of the toolset package. The IL itself was not compared instruction by instruction.

## Release build with the new binaries

With `DOTNET_ROLL_FORWARD` unset:

```shell
dotnet build-server shutdown
scripts/build.sh --no-incremental -p:ReportAnalyzer=true "-flp:logfile=/tmp/full.log;verbosity=detailed" -fl
```

Result: exit 0, 0 warnings, 0 errors, 2:53. From the detailed log:

- 16 compilations, all with `/root/.dotnet/sdk/11.0.101/Roslyn/bincore/csc`; that compiler's `Microsoft.CodeAnalysis.dll` is 5.12.0.0.
- 16 analyzer reports that list `Reihitsu.Analyzer, Version=1.11.0.0` with an execution time, one per compilation; they name 356 distinct RH rule IDs that ran.
- No `CS9057`, `CS8032`, `CS8034`, or `AD0001`.

Counter-check: with the new `Directory.Build.props` and the old binaries, building `src/Reihitsu.Core` in Release fails with `error CS9057` ("references version '5.13.0.0' of the compiler, which is newer than the currently running version '5.12.0.0'").

## Policy owners
Roslyn version and toolset: `git grep -niE "5\.1[0-9]\.0|RoslynVersion|Compilers\.Toolset|toolset|ROLL_FORWARD|CS9057"`. Owners: `RoslynVersion` in `Directory.Build.props`, and the literal pin in `scripts/proof/verify-text-only.cs`, which `RoslynPackageVersionTests` keeps equal to it.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` is empty; no new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project architecture`: Passed, 375 of 375 (`RoslynPackageVersionTests` included).
- `scripts/test.sh --project selfhosting --filter "FullyQualifiedName~BuildConfigurationTests"`: Passed, 32 of 32.
- `scripts/verify-text-only.sh --base HEAD --head worktree`: the app builds and runs on 5.12.0; its verdict is FAIL (behavioral), as expected for this diff.
- `scripts/lane-check.sh tooling --head worktree`: confirmed.
- `scripts/format.sh scripts/proof/verify-text-only.cs`: skipped the file, because the formatter reports the `#:` directives as syntax errors; the change is one version number.

Not run locally: the three workflows, which only CI executes, and the tooling tests, which are outside the default run.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
