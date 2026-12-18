# Lead — test-unused-usings

## Run

- Issue: thoenissen/Reihitsu#2039 — `agent-filed` (goals are proposals). Labels: analyzer, maintenance. Milestone 1.8.0.
- Slug: `test-unused-usings`
- Branch: `claude/relaxed-bohr-96x4py` (designated by the session)
- Draft PR: thoenissen/Reihitsu#2326
- Base at claim: `6500e32`

## Intake check

The goal is a tooling file's content (build settings of `tests/Reihitsu.Analyzer.Test`). Read on `main`: neither `tests/Reihitsu.Analyzer.Test/Reihitsu.Analyzer.Test.csproj`, nor `Directory.Build.props`, nor `.editorconfig` enables `EnforceCodeStyleInBuild` or sets an IDE0005 severity for that project (only `src/Reihitsu.Core`, `src/Reihitsu.Analyzer`, `src/Reihitsu.Formatter` set `EnforceCodeStyleInBuild`). The goal does not hold yet; the run goes on.

## Lane

**Tooling.** The issue changes a test project's build configuration (`*.csproj` / `.editorconfig` / `*.props`, all tooling) and removes unused directives from test files (test paths); the tooling lane admits tooling, tests, and text. No production path, no visible output: the change affects only how the analyzer test project builds.

Roles: implementer → cleaner → spec checker → auditor → validator.

- Spec author, skeptic: skipped — the tooling lane runs neither.
- Test implementer: skipped — the "tool" here is the build configuration, which has no test project; the build itself is the check ("Done when": an unused directive fails the build, the project builds clean).
- Cleaner: runs (C# and build files change).

Note for the roles: raising the severity of IDE0005 (and any build property that makes it count) is the issue's own goal, not a suppression or a ruleset change to silence a warning; it is in scope.

## Maintainer clarifications

The one issue comment carries the agent footer, so it is agent text, not a clarification (`sdd/policy.md`, *Issue intake*). It records a triage: milestone 1.8.0, run after #2037 and #2038 (both closed), touches about 180 analyzer test files.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Skip the test implementer in the tooling lane | Skip | The changed tool is a build setting without a test project; the build is the check | Build configuration of a test project only | claim |

## Follow-up candidates

| # | Candidate | From | Decision |
|---|---|---|---|
| 1 | Other test projects (e.g. `Reihitsu.Formatter.Test`, `Reihitsu.Cli.Test`) do not fail the build on unused using directives | 01-implementer.md | issue (tooling follow-ups are not filtered) → #2327 |

## Worklist / next step

- [x] Claim, prepare
- [x] Implementer (tests pass; 62878e7)
- [x] Cleaner (clean; b5704f7)
- [x] Spec checker (consistent; 48d5559)
- [x] Auditor (pass, no findings; audited SHA 60d2557180db02759d77154bb6708378fe1420c6; handover ac64087)
- [x] Validator (pass; 3d0de93)
- [x] Issue manager (#2327)
- [ ] Publish
