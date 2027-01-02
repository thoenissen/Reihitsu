Role: auditor
Commit: 5fd79bbd6f0977fd3a3bd76cf0b95c5f2016ce8f
Verdict: pass

## Scope

Full audit. Head `5fd79bbd6f0977fd3a3bd76cf0b95c5f2016ce8f`, base `b919c8afdbfbcbd3784a109e9615396d356b775f`; `git ls-remote origin refs/heads/main` gives the same base, and it is the merge base, so it is merged. The diff is what the handovers describe: `Directory.Build.props`, `scripts/lib/dotnet-env.sh`, `scripts/proof/verify-text-only.cs`, three workflows, four assemblies, and the run's `sdd/work/` files.

### Requirements of thoenissen/Reihitsu#2340

The comment of 2027-01-02 replaces the issue's approach (decision 1 in `00-lead.md`); the issue's "Done when" items hold otherwise.

| Goal | Result |
|---|---|
| Roslyn 5.12.0 wherever a version is named | Holds. `git grep` finds two places, `RoslynVersion` and the `#:package` pin in `scripts/proof/verify-text-only.cs`; both say 5.12.0. The projects read the property |
| Toolset reference and `DOTNET_ROLL_FORWARD` removed, with comments | Holds. Compared with the parent of the commit that introduced them (5007f25f), the files contain no remainder of either |
| `binaries/` match Roslyn 5.12 and otherwise stay 1.11.0 | Holds; see below |
| Build on SDK 11.0.101 with the analyzers loaded | Holds. The cleaner's full build passed; my own build of the head tree confirms the loading (below) |
| No documentation names a leftover toolset requirement | Holds. No Markdown file outside `sdd/work/` matches `toolset` or `ROLL_FORWARD` |
| CI is green | Open until the lead publishes: every commit so far is `[skip ci]` |

### Provenance of the assemblies

Checked from the files, in a detached worktree outside the repository that is removed again.

- I checked out tag `v1.11.0` (`c2cfb76fc51d413c28ad79b0220c27328a4a6b01`, the same SHA on `origin`) and edited only `Directory.Build.props`: `RoslynVersion` to 5.12.0, without the toolset reference and the `<Analyzer>` items. I built `Reihitsu.Analyzer.CodeFixes` in Release with SDK 11.0.101. All four outputs are **byte-identical** (`cmp`) to the files under `binaries/`:

  ```text
  62df5246720788fc4376168484ca7e36126f94da633f78fbfa26f6ae0a59da44  Reihitsu.Core.dll
  dfd970f26679cfb583c4725d1b2f9ad9427c7092e17f17eccf87be536de86372  Reihitsu.Formatter.dll
  bf0f18c8d0e79f365160c954f7af2b48a07b10fc58af2ca5e638ea5a4077c70f  Reihitsu.Analyzer.dll
  3ee7083ef7aa84799a1f439165d814c28b6037ad033fa5d60a473a8912aa7597  Reihitsu.Analyzer.CodeFixes.dll
  ```

  The binaries therefore contain the tagged 1.11.0 source and nothing else. This also settles what the implementer left open, that the IL was not compared instruction by instruction. The worktree path was the implementer's `/tmp/w1110`, because the path is embedded in each assembly as its PDB path.
- `git diff f6e47bf3 v1.11.0` holds only the version line and the four binaries, so the new informational version names the same source as the old one.
- Metadata read with `System.Reflection.Metadata`: every `Microsoft.CodeAnalysis*` reference is 5.12.0.0 (5.13.0.0 on `main`); every other reference, the assembly version, and the type and method counts are unchanged.

### Loading

- Head tree, `src/Reihitsu.Tooling` and its references in Release, `--no-incremental`, `DOTNET_ROLL_FORWARD` unset: 0 warnings, 0 errors. All 6 compilations ran `/root/.dotnet/sdk/11.0.101/Roslyn/bincore/csc`, each with its own execution-time report for `Reihitsu.Analyzer, Version=1.11.0.0`. No `CS9057`, `CS8032`, `CS8034`, or `AD0001`, and no mention of the toolset package.
- Counter-check: the head tree with the binaries of `main` fails with `CS9057`, so a version mismatch cannot pass unnoticed.

### Consumers of the removed export

`scripts/lib/dotnet-env.sh` is sourced by eleven scripts. Every executable project targets `net11.0`, and the SDK's own compiler runs on the SDK's runtime, so none of them needs the roll-forward. `scripts/benchmark.sh` starts tools for older runtimes; `benchmark.cs` sets the variable only under `--roll-forward`, and `scripts/README.md` says each version otherwise runs on the runtime it targets. The old export contradicted that; the removal restores it.

## Findings

_N/A — no confirmed finding._

## Guard scope

_N/A — the diff adds or changes no predicate, guard, or exemption._

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The repository's Roslyn version | `RoslynVersion` in `Directory.Build.props`; the literal pin in `scripts/proof/verify-text-only.cs` | ok: a file-based app cannot read the property, `scripts/README.md` states that, and `RoslynPackageVersionTests` keeps the two equal |
| Which compiler runs the build | the installed SDK only | ok: the second source is gone |
| Roll-forward of the runtime | `--roll-forward` in `scripts/benchmark/benchmark.cs` | ok: one owner, an option of that script |

## Assertion adequacy

_N/A — the diff adds or changes no test. `RoslynPackageVersionTests` pins the version's single owner, and the build pins the loading, because `CS9057` fails it._

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-044 — no guard or condition changes.
- FC-015, FC-016 — checked; see *Policy ownership*. No sibling setting is left in another workflow: `build.yml`, `SelfHosting.yml`, `ToolingTests.yml`, and `CostTests.yml` never set the variable and call the scripts.
- FC-004, FC-005, FC-019 to FC-021 — no edit of trivia or token gaps in compiled code.
- FC-006, FC-022 to FC-029, FC-036, FC-045 — no rewrite, rename, or type decision changes; `src/` is untouched.
- FC-007 to FC-009, FC-018, FC-030 — no code fix changes.
- FC-010 to FC-014 — no formatter phase and no rule changes.
- FC-038 to FC-043 — no unsupported shape or precheck changes.
- FC-046 — no walk or recursion changes.
- FC-017, FC-033 to FC-035 — no test or expected value changes.
- FC-031 — checked: the comments of the removed settings went with them, and the remaining comments in `Directory.Build.props`, `dotnet-env.sh`, and the workflows describe the current state.
- FC-032 — the implementer's architecture run, the cleaner's build, and the spec checker's architecture run are on the changed tree. The libraries the tests run against changed version, so the validator's full default run is the evidence for unchanged output.
- FC-037 — no comment-only claim is made.
- The class matrices do not apply, because their components are rules, code fixes, and formatter phases.

## Architecture findings

_None._

## Hints

- `release.yml` and `deploy-pages.yml` do not run on a pull request, so its CI does not cover their part of the change. Both now match, in this respect, their state before the 1.8.0 bump. The build they run is the one checked here, except for the publish step of the Playground, which nobody ran.
- The packages built from this tree load again in the compiler of SDK 11.0.101, where those built against 5.13 are rejected with `CS9057`. `sdd/changes/2026-11/roslyn-512-csharp-15.md` already decides 5.12 as the host floor, so nothing is undecided, but it is worth a line in the PR and the release notes.

## Follow-up candidates

_None._
