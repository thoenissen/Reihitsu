# An unused using directive fails the build of every project

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | none — process change |

## What

An unused `using` directive (IDE0005, "Using directive is unnecessary") fails the build of every project in `Reihitsu.sln`, in Debug and in Release, as it already does for `Reihitsu.Analyzer.Test`. This change applies thoenissen/Reihitsu#2327 and widens it: the issue asked for the test projects, and the maintainer asked for the rule to be active everywhere, the `src/` projects included.

- **Reach.** The rule covers every project that imports the root `Directory.Build.props`: today the eight projects under `src/` and the eight under `tests/`, and any project added later without further setup. `Reihitsu.Analyzer.Package` holds no C# file, so the rule has nothing to check there.
- **The file-based script apps stay outside.** The apps under `scripts/` (`apply-fix`, `benchmark`, `compile-fixture`, `lane-check`, `proof`, `trace`, `trivia-free`) are not part of `Reihitsu.sln`, and each one's own `Directory.Build.props` stops the property search from reaching the root file, so they keep building without the solution's analyzer settings.
- **The directives that are unused today are removed**, so every project builds clean. Measured at d5af445 with the rule switched on for every project as a warning: 233 directives in 202 files, the same set in Debug and Release.

  | Project | Files | Directives |
  |---|---|---|
  | `src/Reihitsu.Analyzer` | 27 | 42 |
  | `src/Reihitsu.Analyzer.CodeFixes` | 36 | 39 |
  | `src/Reihitsu.Core` | 3 | 4 |
  | `src/Reihitsu.Formatter` | 36 | 37 |
  | `src/Reihitsu.Tooling` | 1 | 1 |
  | `tests/Reihitsu.ArchitectureTests` | 1 | 1 |
  | `tests/Reihitsu.Cli.Test` | 11 | 12 |
  | `tests/Reihitsu.Formatter.Test` | 84 | 94 |
  | `tests/Reihitsu.SelfHosting.Test` | 1 | 1 |
  | `tests/Reihitsu.Tooling.Test` | 2 | 2 |

  `Reihitsu.Cli`, `Reihitsu.Playground`, `Reihitsu.Core.Test`, and `Reihitsu.Playground.Test` hold none.

## Why

Only `Reihitsu.Analyzer.Test` failed its build on an unused directive, so directives accumulated unnoticed in every other project: the measurement above found 233. A check that runs in the build stops the accumulation where it starts, on the change that leaves a directive behind, and needs no reviewer to notice it.

## Visible output changes

None. No output an end user sees changes. The change is to the build configuration and to `using` directives the compiler does not need: IDE0005 reports a directive only when no name in the file binds through it, so removing it changes no binding and no compiled behavior.

## Decisions

### One setting for the repository, not one per project

`EnforceCodeStyleInBuild` is set once in the root `Directory.Build.props`, and the IDE0005 severity `error` is set once for every C# file in the root `.editorconfig`. The per-project `EnforceCodeStyleInBuild` entries of `Reihitsu.Analyzer`, `Reihitsu.Core`, `Reihitsu.Formatter`, and `Reihitsu.Analyzer.Test`, and the `[tests/Reihitsu.Analyzer.Test/**.cs]` section, are removed, so the setting has one owner. The issue proposed the per-project pattern because it covered one project; with every project in scope, a per-project copy would have to be repeated sixteen times and remembered for every new project.

### Every code-style option marked `error` is now enforced in every project

`EnforceCodeStyleInBuild` makes the build report every code-style option, not only IDE0005. Eleven projects with C# files did not enforce code style before, so every option the root `.editorconfig` marks `:error`, such as `dotnet_style_prefer_auto_properties` and `csharp_style_expression_bodied_lambdas`, now fails their build too. The measurement above ran with every such option lowered to a warning and found no site of any of them; IDE0005 was the only code-style diagnostic reported. This widening is accepted as part of the change: those options already state the repository's style, and the projects that enforced code style already held to them.

### The script apps keep their isolation

The file-based apps under `scripts/` are isolated from the solution's analyzer settings by design, which their own `Directory.Build.props` states. The change does not reach into them. The `.editorconfig` severity applies to their files as well, so an editor shows an unused directive there, but their build does not fail on it.

## Alternatives considered

- **Only the test projects, as the issue proposed.** Rejected: the maintainer asked for the rule in every project.
- **One `EnforceCodeStyleInBuild` entry and one `.editorconfig` section per project, following the existing pattern.** Rejected: sixteen copies of one decision, and a new project would start without the check.
- **Enforce IDE0005 alone, without enforcing the other code-style options.** Rejected: the build reports code-style options only through `EnforceCodeStyleInBuild`, which enables them together; lowering every other option to keep them out of the build would change what the editor shows. No other option has a site today, so enabling them together costs nothing.
- **Add the setting to the file-based script apps through `#:property`.** Rejected: they are outside the solution and deliberately do not inherit its analyzer settings; changing that is a separate decision about the script apps.
