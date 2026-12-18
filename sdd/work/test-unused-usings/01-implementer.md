Role: implementer
Commit: 62878e7
Verdict: tests pass

Nothing in my prompt carried an intended fix, a suspected cause, or a hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `tests/Reihitsu.Analyzer.Test/Reihitsu.Analyzer.Test.csproj` | `<EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>`, with a comment saying why | Issue #2039 "Done when" |
| `.editorconfig` | New section `[tests/Reihitsu.Analyzer.Test/**.cs]` with `dotnet_diagnostic.IDE0005.severity = error`, plus a comment. It is limited to that project's files, so no other project's IDE0005 severity changes. | Issue #2039 "Done when" |
| 27 files under `tests/Reihitsu.Analyzer.Test/` | Removed 44 unused using directives: 35 in the first build, 8 more in the second, 1 in the third. Roslyn reported some of them only after the ones next to them were gone. | Issue #2039 "Done when" (builds clean) |
| `Documentation/RH8031…Tests.cs`, `Documentation/RH8032…Tests.cs`, `Ordering/RH7103…Tests.cs`, `Ordering/RH7106…Tests.cs` (2 sites) | 5 block-bodied single-statement lambdas `test => { test.X(...); }` are now expression bodies. `EnforceCodeStyleInBuild` reports them as IDE0053 errors because the root `.editorconfig` already sets `csharp_style_expression_bodied_lambdas = when_on_single_line:error`. The issue listed 7 such sites. On this base only these 5 exist: the RH8035 and RH8203 tests no longer report one. | Issue #2039 "What and why", option "fix those sites" |

I fixed IDE0053 rather than turning it down for this project. Lowering it would be a suppression, which my role must not add. The style is already the repository's declared style, so the fix applies it and does not change it. No test assertion, input, or expected output changed: only using lines and lambda bodies in test methods. `scripts/format.sh --force` over the 30 changed `.cs` files reformatted 0 files. `scripts/lane-check.sh tooling` returned `confirmed`.

## Policy owners
_N/A._ The change touches no production policy. For code-style severity, `rg IDE0005` over csproj, props, rulesets, and `.editorconfig` finds only the new section and the csproj comment. Before this change nothing in the repository set IDE0005.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` is empty. No new type.

## How the build was shown to fail on an unused directive
I used the repository scripts and the timing log for every run.
1. **Builds clean.** `scripts/build.sh --configuration Debug` finished with exit 0, `0 Warning(s)`, `0 Error(s)`. `scripts/build.sh` (Release) also finished with exit 0, `0 Warning(s)`, `0 Error(s)`. Both build the whole solution.
2. **Probe.** I inserted `using System.Text;` as line 2 of `tests/Reihitsu.Analyzer.Test/Formatting/RH5020CommentsShouldBePrecededByABlankLineAnalyzerTests.cs` and built:
   - Debug: exit 1, `1 Error(s)`: `RH5020…Tests.cs(2,1): error IDE0005: Using directive is unnecessary.`
   - Release: exit 1, `3 Error(s)`: the same `error IDE0005` at (2,1), plus RH7207 and RH7203. Those two come from the probe's grouping and ordering, not from this change.
   I then restored the file from a copy taken before the probe. The committed tree has no probe line.
3. **Baseline before the cleanup.** With only the two configuration changes, the Debug build failed with 35 distinct IDE0005 errors and 5 IDE0053 errors. That is how the directives to remove were found.
4. **Other projects.** The new `.editorconfig` section matches only `tests/Reihitsu.Analyzer.Test/**.cs`, and `EnforceCodeStyleInBuild` is set only in that csproj. The solution builds in both configurations with 0 warnings and 0 errors, so no other project's build changed. `Reihitsu.ArchitectureTests` references the analyzer test project and its tests pass; see below.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project analyzer` (Release): `Passed!  - Failed: 0, Passed: 16799, Skipped: 0, Total: 16799, Duration: 10 m 12 s`
- `scripts/test.sh --project architecture` (Release): `Passed!  - Failed: 0, Passed: 302, Skipped: 0, Total: 302, Duration: 42 s`
- Builds: Debug ×4 (the iterations and the probe), Release ×2 (clean, and the probe). All are in the timing log.

## Disputed tests or scope
_None._ The issue estimated about 180 directives. This base had 44, presumably because earlier runs already removed many. The IDE0053 sites were 5, not 7.

## Architecture findings
_None._

## Follow-up candidates
_None._ Possible but not filed: the other test projects (`Reihitsu.Formatter.Test`, `Reihitsu.Cli.Test`, and the rest) still do not enforce IDE0005. The issue scopes only the analyzer test project, and the lead decides whether this is worth a candidate.
