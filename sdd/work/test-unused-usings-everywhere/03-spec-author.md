Role: spec author
Commit: cd21871
Verdict: change doc written

Follow-up pass on `sdd/changes/2026-12/unused-usings-fail-every-build.md`, carrying out decisions #7, #8 (which replaces #5), and #9 of `00-lead.md`. `Status` set to `Accepted` as the lead asked: the doc lists no visible output change. My prompt named the decisions to carry out and nothing beyond them; no suspected cause or hoped-for verdict to set aside.

Amendments:

- **#7** — new decision *Severity `error`, in Debug as well as Release*: keeps `error`, and states that a leftover directive in `Reihitsu.Cli`, in a project a script references, or in a script app's own file stops `scripts/format.sh` or that script app (both build in Debug through `dotnet run`). Added the rejected alternative `warning`.
- **#8** — *What* and *Reach* now include the seven script apps; the decision *The script apps keep their isolation* is replaced by *The script apps share one owner of the setting*: one shared props file under `scripts/` sets `EnforceCodeStyleInBuild` and `GenerateDocumentationFile`, imported by each app's `Directory.Build.props`; the severity comes from the root `.editorconfig`. The old `#:property` alternative is now rejected as seven copies; "leave them outside" is added as a rejected alternative. The doc does not fix the shared file's name; that is the implementer's.
- **#9** — (b) a bullet on the dependency on documentation generation (`DocumentationFile` only in the `Debug` and `Release` groups; otherwise only the `EnableGenerateDocumentationFile` warning); (c) a bullet that `.razor` `@using` directives are not checked; (d) the projects the script apps reference via `#:project` import the root props and are covered; plus the skeptic's positive controls for the four zero-site projects and the script apps' zero sites.

## Changed requirements

_None._ Process change; no spec diff.

## Examples for the tests

_None._ The tests of decision #6 derive from the skeptic's candidate list in `02-skeptic.md`; the shared script props file would be a further candidate for the same test class (it sets both properties, without condition, and every `scripts/*/Directory.Build.props` imports it).

## Examples checked

No C# examples. One probe for the shared-owner mechanism, in a scratch worktree at cd21871 (removed afterwards), run with plain `dotnet build` rather than a repository script, so it is not in the timing log: a `scripts/CodeStyle.props` with both properties, imported by `scripts/benchmark/Directory.Build.props` via `$(MSBuildThisFileDirectory)../CodeStyle.props`, and `[*.cs] dotnet_diagnostic.IDE0005.severity = error` appended to `.editorconfig`. `dotnet build scripts/benchmark/benchmark.cs` succeeded; with `using System.Xml;` inserted it failed with `benchmark.cs(27,1): error IDE0005`.

## Output questions

_None._

## Internal choices

- The shared script props file's name and location are left to the implementer (the probe used `scripts/CodeStyle.props`). Alternative: fix the name in the doc; not needed, it changes nothing the doc decides.

## Follow-up candidates

_None._
