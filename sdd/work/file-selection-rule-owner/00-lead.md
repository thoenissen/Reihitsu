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
| 4 | spec author | Code-owner cell in `sdd/specs/cli/reihitsu-format.md` and `sdd/specs/README.md` when the owner type is renamed/added | Spec author writes the two-cell edit in a follow-up after the implementer, before the cleaner, since `SpecConsistencyTests` fails on an owner that does not exist yet | Specs are the spec author's | Spec metadata only | 21b8428 |
| 5 | skeptic | Keep the issue's goal that the architecture tests call the shared owner? | Drop it (agent-filed goal). The owner is shared by `Reihitsu.Cli` and `Reihitsu.Tooling` only; `BuildOutputDirectories` and the other test copies stay. Decision 3 becomes moot; the change doc drops "the architecture tests take the CLI's case sensitivity" and "the owner decides a single directory name too", and no `InternalsVisibleTo("Reihitsu.ArchitectureTests")` is added | The architecture tests' helper decides which repository files convention scans read, a different decision from CLI-006/007; coupling them makes a later visible CLI change silently change the scans, and the full goal would also need four more test copies in projects that do not reference the CLI. Tooling's copy is the one bound to the CLI by contract (`scripts/README.md`) | No visible surface changes; architecture tests are internal | |
| 6 | skeptic | PR link | `Closes #2187`; the PR states the departure (architecture tests keep their own helper) | The issue's purpose — one owner for the CLI's rule and the copy that must match it — is met | Internal | |
| 7 | spec checker | Backslash inside a Linux directory name (04, *Not covered*) as a follow-up? | Dropped | No caller is known to produce it and behavior is unchanged from main (`sdd/policy.md`, *Supported inputs*) | Behavior unchanged | |

## Follow-up candidates

- C1 (02-skeptic): `RepositoryRoot.IsInBuildOutputPath` in `Reihitsu.SelfHosting.Test` matches `/bin/` or `/obj/` anywhere in the full path, so a checkout below such a directory empties project discovery and the self-hosting scans pass without checking. Test-infrastructure/tooling defect, not user code → `issue` (tooling follow-ups are not filtered).
- C2 (02-skeptic): test-side copies of the build-output/generated-file check — `BuildOutputDirectories` (architecture tests), `CodeFixMaximumLineLengthTests.IsBuildOutput`, `LayoutContributorOwnershipTests.IsBuildOutput`, `RepositoryRoot.IsInBuildOutputPath`/`IsGeneratedSourceFile`, `FormatterSelfHostingTests` inline check, `SelfReferentialTrackerReferenceTests._generatedFileSuffixes` → `register` (cleanup: one rule for repository scans stated in several test projects).
- C3 (09-auditor hint): the recursive `*.cs` listing of CLI-006 is written in both `FormatCommandHandler.CollectFiles` (via `IFileSystem.EnumerateFiles`) and `TriviaFreeCommand.SelectFiles`; same call today → `register` (cleanup: rule stated twice).

## Worklist / next step

- Spec author done (01, change doc Draft, no visible output change, no output question). Change doc accepted by lead after skeptic.
- Skeptic done (02: proceed narrower); decision 5 taken.
- Spec author amendment done (03, change doc Accepted, a526bae). No output questions: no stop before the test implementer.
- Test implementer done (04, tests written, b39f82d; all pass on main behavior by design).
- Implementer done (05, tests pass, 4b611d7; owner `FileSelection` in Reihitsu.Cli). Open: SpecConsistencyTests code-owner cells (decision 4).
- Spec author code-owner pass done (06, 21b8428; architecture 331/331).
- Cleaner done (07, clean, 6dee893).
- Spec checker done (08, consistent, 1b89c03).
- Section 6: main not ahead; build green. Full audit passed (09, 245fc01). Audited SHA: 99c41a2 (base main 9d2887a).
- Validator done (10, pass, d053caa).
- Next: section 8 — lane check, issue manager for C1, note + register (C2, C3), delete sdd/work, trigger, PR body, ready.
