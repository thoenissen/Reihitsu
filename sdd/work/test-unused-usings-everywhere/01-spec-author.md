Role: spec author
Commit: d5af445
Verdict: change doc written

Change doc: `sdd/changes/2026-12/unused-usings-fail-every-build.md` (`Status: Draft`, `Affected requirements: none — process change`). No spec diff: no spec under `sdd/specs/` covers build configuration, and no requirement changes. No rule page changes.

## Changed requirements

_None._

## Examples for the tests

_None._ The change has no requirement; the build is the check.

## Examples checked

No C# examples. The measurement the change doc reports was taken instead, in a scratch worktree at d5af445 (removed afterwards): `EnforceCodeStyleInBuild` set in the root `Directory.Build.props`, `dotnet_diagnostic.IDE0005.severity = warning` for `[*.cs]`, and every `:error` / `severity = error` in `.editorconfig` lowered to warning so no project stops the build early.

- `scripts/build.sh --configuration Debug`: exit 0, 233 warnings, all IDE0005, 233 distinct sites in 202 files. Per project (files / directives): Analyzer 27/42, Analyzer.CodeFixes 36/39, Core 3/4, Formatter 36/37, Tooling 1/1, ArchitectureTests 1/1, Cli.Test 11/12, Formatter.Test 84/94, SelfHosting.Test 1/1, Tooling.Test 2/2. None in Cli, Playground, Core.Test, Playground.Test. File counts agree with the lead's intake measurement.
- `scripts/build.sh -p:TreatWarningsAsErrors=false` (Release): the same 233 sites; no site depends on the configuration.
- No other code-style diagnostic (any IDE code besides IDE0005) was reported, although enforcing code style in the eleven projects with C# files that lacked it turns every `:error` option of `.editorconfig` on there. So the implementer should expect only IDE0005 sites, plus whatever a removed directive changes in the file's own layout (for example a blank line the repository's RH rules then report).

Both builds are in the timing log under `SQUAD_ROLE=spec-author`.

## Output questions

_None._ Nothing an end user sees changes: build configuration and `using` directives that IDE0005 reports as unnecessary.

## Internal choices

- **One owner for the setting**: `EnforceCodeStyleInBuild` once in the root `Directory.Build.props` and IDE0005 `error` once for all C# files in the root `.editorconfig`; remove the per-project `EnforceCodeStyleInBuild` of `Reihitsu.Analyzer`, `Reihitsu.Core`, `Reihitsu.Formatter`, `Reihitsu.Analyzer.Test` and the `[tests/Reihitsu.Analyzer.Test/**.cs]` section. Alternative: the issue's per-project pattern, sixteen copies (rejected, a new project would start without the check).
- **Enforcing every `:error` code-style option in all projects** is accepted as part of the change (no site today). Alternative: lower the other options to keep IDE0005 alone in the build (rejected, it changes what the editor shows for options the repository already marks as errors).
- **The file-based script apps under `scripts/` stay outside**: they are not in `Reihitsu.sln`, and their own `Directory.Build.props` isolates them from the root settings by design. I read the maintainer's "everywhere" as every project of the solution. Alternative: add `#:property EnforceCodeStyleInBuild=true` to each script app. The lead decides; it changes nothing an end user sees.
- **Change doc only, no spec diff**: as `00-lead.md` expected.

## Follow-up candidates

_None._

## Notes

- The issue's prescribed solution (per-project settings, test projects only) is a proposal (`agent-filed`). The change doc departs from it in scope, following the maintainer's clarification, and in mechanism (one central setting), as recorded above.
- My prompt carried no intended fix or verdict beyond the lane, the intake measurement, and the maintainer's clarification, which I took from `00-lead.md`.
