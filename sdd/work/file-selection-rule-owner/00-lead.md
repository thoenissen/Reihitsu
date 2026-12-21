# Run: file-selection-rule-owner

- Issue: thoenissen/Reihitsu#2187 — `agent-filed` (goals are proposals). Labels: cli, maintenance, agent-filed. Milestone: Backlog.
- Branch: `claude/dreamy-volta-44n5va` (session-designated). Draft PR: thoenissen/Reihitsu#2392.
- Slug: `file-selection-rule-owner`
- Lane: behavior-change. Reason: the issue asks for one shared owner of the CLI's file-selection rule (bin/obj path segments, generated-file names) used by `Reihitsu.Cli`, `Reihitsu.Tooling`, and the architecture tests. The diff touches production paths (`src/Reihitsu.Cli`, possibly `src/Reihitsu.Core`) next to tooling paths (`src/Reihitsu.Tooling`), which the lane check admits only with a change doc; the change doc records that no intended behavior changes.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped.

## Intake check

No repository script runs this issue's input: its goal is a code-structure change (one owner of a rule), not formatter output, a diagnostic, or a text. Recorded as not checked by script; the skeptic keeps the premise check. A read on `main` (commit 9d2887a) confirms the restatements the issue names still exist: `FormatCommandHandler.IsInBuildOutputDirectory` (private), `GeneratedFileUtilities.IsGeneratedFile` (internal), `TriviaFreeCommand.SelectFiles` with its own `IsInBuildOutputDirectory` and `_generatedFileSuffixes`, and the architecture tests' `BuildOutputDirectories` and `SelfReferentialTrackerReferenceTests._generatedFileSuffixes`. The goal does not hold yet.

## Maintainer clarifications

- Issue comment (agent footer, so agent text, not a clarification): triage parked the issue in Backlog as internal tidying without user-visible effect, and notes it pairs with thoenissen/Reihitsu#2015 (the same one-owner question for CLI and Tooling). thoenissen/Reihitsu#2015 is not part of this run.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Where does the one owner of the file-selection rule live? | In `Reihitsu.Cli`, with `InternalsVisibleTo` for `Reihitsu.Tooling` and `Reihitsu.ArchitectureTests` and a Tooling→Cli project reference; not `Reihitsu.Core` | Core targets netstandard2.0 (no `Path.GetRelativePath`, no `OperatingSystem.IsWindows`) and ships in the analyzer package; the CLI already owns CLI-006/CLI-007 | Internal structure only; CLI-006/CLI-007 unchanged, their tests must pass unchanged | 648ae7c |
| 2 | spec author | One owner type for both checks, or two? | One type, using `PathComparison.Comparer`, answering: name is bin/obj; file lies in build output below a root; file name is generated | One rule, one owner | Internal structure | 648ae7c |
| 3 | spec author | Architecture tests compare bin/obj case-insensitively today; adopt the CLI's platform case sensitivity? | Yes; the `BuildOutputDirectoriesTests` rows that pin other-casing behavior change or move | The repository has no Bin/Obj/BIN/OBJ directory, so no scan changes what it reads; the CLI's behavior is the rule | Architecture tests are not a visible surface | 648ae7c |
| 4 | spec author | Code-owner cell in `sdd/specs/cli/reihitsu-format.md` and `sdd/specs/README.md` when the owner type is renamed/added | Spec author writes the two-cell edit in a follow-up after the implementer, before the cleaner, since `SpecConsistencyTests` fails on an owner that does not exist yet | Specs are the spec author's | Spec metadata only | |

## Follow-up candidates

(none yet)

## Worklist / next step

- Spec author done (01, change doc Draft, no visible output change, no output question). Change doc accepted by lead after skeptic.
- Next: skeptic.
