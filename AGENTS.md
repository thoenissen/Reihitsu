# Reihitsu — Agent Instructions

These are the repository instructions for every agent and every contributor. Agent-specific files such as `CLAUDE.md` import this file and add only what applies to that one agent; anything that holds regardless of which agent runs belongs here or in one of the files that *Reads tied to conditions* names.

## Build, test, and lint

The repository scripts under `scripts/` are the canonical entry points — use them instead of hand-written `dotnet` invocations. They are Bash scripts for Linux and macOS; the repository ships no PowerShell variants. See `scripts/README.md`.

Each script resolves the .NET SDK itself: it probes `dotnet --list-sdks` and installs .NET 11 into `$HOME/.dotnet` only when no `11.*` SDK is present. In an environment that must not change — a preinstalled SDK, a locked-down sandbox — pass `--no-install`, so a missing SDK fails instead of being installed.

```shell
scripts/prepare.sh        # verify the toolchain, installing only if needed
scripts/build.sh          # dotnet build Reihitsu.sln -c Release
scripts/test.sh           # the default test run; scripts/README.md states what it covers
```

Focused runs:

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyExpressionBodiedMethodsAreDetectedAndFixed"
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.Indentation.LayoutComputerTests.ComputeReturnsNonEmptyModelForSimpleClass"
scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.CasingUtilitiesTests.ToCamelCaseTest"
scripts/test.sh --project cli --filter "FullyQualifiedName~Reihitsu.Cli.Test.Unit.ProgramTests.ParseArgumentsUnknownOptionReturnsUnknownOption"
```

`scripts/verify-text-only.sh` proves mechanically that a change carries no compiled behavior — a Roslyn comparison of the token stream, directive and disabled-text structure, literal contents, and changed trivia categories of every changed C# file. Use its verdict, not a line-based `grep`, to decide whether a change that touches a `.cs` file is text-only.

## Workflow expectations

- Before running tests, run `Reihitsu.Cli` over the changed paths so formatting issues are corrected first:

```shell
scripts/format.sh --max-line-length 2147483647 <changed-path-1> [<changed-path-2> ...]
```

  The option switches off the wrap by width, for this repository's own files only: without it, the formatter wraps every line over 150 characters of each file you touch. The files keep their long lines until operators, patterns, and collections are wrapped by width as well, so that one change rewrites them all once. That change ends this rule and removes the option here, in `CONTRIBUTING.md`, and in `scripts/README.md`. A fixture whose formatter output you examine is formatted without the option, or with the length under test.

- Do not consider a change complete until all relevant unit tests pass.
- For analyzer bug fixes, reproduce the bug in a unit test before changing production code.
- For formatter bug fixes, add a regression test first before implementing the fix.
- For analyzer tests, prefer many small, focused tests over one large test with many cases.
- Keep forward-slash paths in repository documentation and `dotnet` commands, on every platform.

## Reads tied to conditions

The rules below live in their own files. They apply whether or not you read them, so read each one when its condition holds:

- Before you work on an issue — check its premise, judge its goals, or decide whether to implement it — read *Issue intake* and *Supported inputs* in [`sdd/policy.md`](sdd/policy.md).
- Before you hand over or file a follow-up candidate, read *Follow-up filter* in [`sdd/policy.md`](sdd/policy.md).
- Before you write or change a code fix, a formatter phase, or a spec requirement or test about either, and before you decide to withhold a fix, leave a construct as written, or declare a shape unsupported, read *Code-fix coverage* in [`sdd/policy.md`](sdd/policy.md).
- Before you ask the maintainer anything, read [`sdd/asking-the-maintainer.md`](sdd/asking-the-maintainer.md).
- Before you write or change a code fix, change `Reihitsu.Formatter`, or change the CLI's formatting flow, read [`sdd/formatter-architecture.md`](sdd/formatter-architecture.md).
- Before you add, rename, or remove an analyzer rule, or write or change a rule page under `documentation/rules/`, read [`create-rule-doc`](.claude/commands/create-rule-doc.md).
- Before you change behavior a spec covers, read [`sdd/README.md`](sdd/README.md).
- Before you run or change a repository script, read [`scripts/README.md`](scripts/README.md).
- Before you act as a squad role or its lead, read your role file under [`squad/roles/`](squad/roles/) or [`squad/lead.md`](squad/lead.md); it names your further reads.

## The squad

Agents implement issues as a squad: the maintainer talks only to a lead, the lead delegates every stage to a role with a narrow job, decides every internal question itself, and asks the maintainer only about what an end user sees. [`squad/README.md`](squad/README.md) describes the roles and handovers and lists the parts that hold the lanes, what reaches the maintainer, and the escalations; [`squad/lead.md`](squad/lead.md) is the lead's playbook, and `squad/roles/` holds one file per role. `scripts/lane-check.sh <lane>` confirms the lane a run claimed against its diff.

## Spec Driven Development

The intended behavior of every shipped surface is specified under `sdd/specs/`, and decisions that change it are recorded as change docs under `sdd/changes/`. [`sdd/README.md`](sdd/README.md) is the rulebook: layout, spec format, requirement IDs, when a change doc is required, temporary working docs under `sdd/work/`, and how an open question about intended behavior reaches the maintainer. Read it before changing behavior a spec covers.

In short: a bug is a difference between the code and a spec. Behavior that looks wrong while a spec is being written is not specified as it stands and not silently fixed — it is escalated to the maintainer as an open question, as [`sdd/README.md`](sdd/README.md#open-questions) describes, and never recorded only in a pull-request description.

## High-level architecture

- `Reihitsu.Formatter` is the shared formatting engine. `ReihitsuFormatter` is the public entry point, and `Pipeline/FormattingPipeline` applies its phases in a fixed order; [`sdd/formatter-architecture.md`](sdd/formatter-architecture.md) describes the pipeline and which phase owns which decision.
- `Reihitsu.Cli` packages the `reihitsu-format` .NET tool. `Program` parses arguments and hands execution to `FormatCommandHandler`, which walks files/directories, skips `bin/`, `obj/`, and generated files, then formats through the shared formatter. `--check` and `--dry-run` are first-class modes, not wrappers around shell diff tools.
- `Reihitsu.Core` contains shared Roslyn syntax and ordering utilities that are reused by analyzers, code fixes, and the formatter.
- `Reihitsu.Analyzer` contains Roslyn analyzers grouped by RH rule IDs and categories. `Reihitsu.Analyzer.CodeFixes` contains the matching code fixes and depends on both the analyzer project and the formatter project.
- `Reihitsu.Analyzer.Package` is the shipping NuGet package. It packs `Reihitsu.Analyzer.dll`, `Reihitsu.Analyzer.CodeFixes.dll`, and `Reihitsu.Formatter.dll` together under `analyzers/dotnet/cs`, so analyzer fixes can reuse formatter behavior inside the package.
- Test projects mirror the runtime surfaces: analyzer tests use Roslyn verifier helpers, formatter tests cover unit/regression/idempotency/full-pipeline behavior, Core tests cover the shared utility assembly directly, CLI tests cover unit, integration, and end-to-end flows, tooling tests cover the fixture runner, and architecture tests enforce repository-wide conventions.

## Key conventions

- Diagnostic ID ranges carry meaning across the repo: `RH0###` Analyzer, `RH1###` Performance, `RH2###` Design, `RH3###` Clarity, `RH4###` Naming, `RH5###` Layout, `RH6###` Spacing, `RH7###` Organization, `RH8###` Documentation.
- Diagnostic suffix letters such as `A` are reserved for alternative rules; new rules must use their own numeric IDs.
- Analyzer tests follow the `AnalyzerTestsBase<TAnalyzer>` / `AnalyzerTestsBase<TAnalyzer, TCodeFix>` pattern and use Roslyn markup like `{|#0:...|}` for expected diagnostic locations.
- A test class that verifies a code fix never derives from `AnalyzerTestsBase<TAnalyzer, TCodeFix>` directly. It derives from `BatchCodeFixTestsBase<TAnalyzer, TCodeFix>` when the provider returns a Fix All provider, and from `SingleCodeFixTestsBase<TAnalyzer, TCodeFix>` when it deliberately returns none. The batch base requires a `GetFixAllScenario` override that corrects at least two diagnostics in one document; both bases assert that the chosen base matches the provider, so a provider that gains or loses Fix All support fails its own test class with the base to switch to.
- CLI end-to-end tests call `Program.Main()` directly, use the console/temp-directory helpers in `tests/Reihitsu.Cli.Test/Helpers`, and are marked `[DoNotParallelize]`.
- A `Regex` match timeout is a ReDoS guard against untrusted input, not a general safety margin — it is a wall-clock budget, so a thread merely descheduled on a loaded machine can throw even when the engine has done almost no matching work. Inside an analyzer, that throw surfaces as `AD0001` and silently disables the analyzer for the whole compilation; inside a test, it is a spurious failure under CI contention. Default new `Regex` instances to `Regex.InfiniteMatchTimeout`. Only add a bounded timeout when the pattern matches genuinely untrusted input (not a repository-owned file, not source Roslyn already parsed) *and* is capable of catastrophic backtracking (nested or overlapping quantifiers) — and when you do, record both facts in a comment at the declaration so the bound reads as a decision, not a copied neighbour.
- Source carries no `TODO` comments. Unfinished work is a follow-up issue, labeled `agent-filed` when an agent writes it, and linked from the pull request, never from the code.
- Source comments, documentation comments, and declared type/member/file names must not reference this repository's own GitHub tracker numbers (`issue #123`, `PR #123`, or a bare `#123`) — state the durable behavior, invariant, or constraint the code protects instead; a tracker number can be renumbered, closed, or deleted, and it carries no information a reader can act on without leaving the editor. A link to another project's tracker, written as a full `https://github.com/<owner>/<repo>/issues/<n>` URL, stays legitimate. This does not restrict a pull-request description's `Closes #123` link, or agent workflow files that document passing an issue URL as workflow input — both name a tracker reference in a context outside source. `Reihitsu.ArchitectureTests` enforces the source-comment and declared-name rule and fails, naming file and line, when it is violated.

## Instructions

- The repository language is English. Everything must be in English: code, comments, documentation, commit messages, issues, pull requests, review comments, and every agent's chat replies to the maintainer and contributors — regardless of the language the user writes in.
- When drafting pull requests, keep the description concise, link related issues explicitly (for example `Closes #123`), and do not include a list of locally executed tests because CI already reports that information.
