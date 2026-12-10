# Lead — host-reference-set-owner

- Issue: thoenissen/Reihitsu#2082 — `agent-filed` (goals are proposals), milestone 1.8.0, labels `maintenance`, `agent-filed`. No maintainer clarifications (no comments).
- Branch: `claude/dreamy-hypatia-vny8m5` (session-designated). Draft PR: #2214.
- Slug: `host-reference-set-owner`.
- Intake check: none — the goal is the structure of test helpers, an input no repository script runs. The five copies the issue lists exist on `main` (`rg TRUSTED_PLATFORM_ASSEMBLIES`), as does the Analyzer.Test helper `tests/Reihitsu.Analyzer.Test/Base/HostMetadataReferences.cs` (merged in #2078).
- Lane: **tooling** — the issue's paths are test files and `src/Reihitsu.Tooling/**` (tooling); no production path, no visible output.
- Roles run: implementer → cleaner → spec checker → auditor → validator.
- Roles skipped: spec author and skeptic (not in the tooling lane); test implementer — no tool's behavior changes; the change consolidates test-only helpers whose callers' existing tests exercise them, and the one tooling file (`FixtureRunner.cs`) changes only by a comment (decision 2).

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Where does the one owner live, and is a new test-support project worth it? | The owner is one public helper in `tests/Reihitsu.Formatter.Test/Helpers/`. The existing `Reihitsu.Analyzer.Test/Base/HostMetadataReferences.cs` moves there (its Analyzer.Test callers call the moved helper), and the copies in `PipelineInvariantTests`, `AnalyzerViolationReportTests`, and `SelfHostingSolution` call it (the last one needs paths, not references, so the owner may also expose the path set). No new shared test-support project: `Reihitsu.Core.Test` and `src/Reihitsu.Tooling` keep their copies, each with a short comment at the copy stating why it stays separate (Core.Test references no test project; Tooling is a non-packable production tool under `src/`, run by the repository scripts, that must not reference a test project). | Formatter.Test is already referenced by Analyzer.Test and SelfHosting.Test, so three projects share one owner at no project cost; a new project for two remaining small copies costs a csproj, a solution entry, and build/package configuration for low value, as the issue itself weighs. | Test helpers and a tooling comment only; no analyzer, fix, formatter, rule page, or CLI output changes. | — |
| 2 | Lane | Which empty-entry policy does the owner use? | The owner skips empty entries (as `AnalyzerViolationReportTests` and `FixtureRunner` already do) and returns an empty set when the host lists none, as the existing Analyzer.Test helper does. | One consistent policy; skipping empty entries cannot remove a real reference. | Test-only. | — |
| 3 | Lane | Test implementer in the tooling lane? | Skipped. | No tool's behavior changes; the helper is exercised by every caller's existing tests (coverage-first). | — | — |
| 4 | Implementer | The Core.Test copy also skips empty entries (beyond a comment) | Accepted. | It aligns the remaining copy with the owner's policy (decision 2), so the copies cannot drift on that point. | Test-only. | 7b76004 |

## Follow-up candidates

None yet.

## Worklist / next step

- Implementer done (tests pass, 7b76004). Lane check: confirmed tooling.
- Cleaner: clean (6bab828), Release build 0 warnings.
- Spec checker: consistent, no findings (ed1d289). Build green on head.
- Auditor: pass, text cleanup — audited SHA 647e9ed (main 29cc728). Finding #1: FixtureRunner.cs comment calls Reihitsu.Tooling "shipped"; it is non-packable. Routed to cleaner; prove with verify-text-only --base 647e9ed.
- Cleaner comment fix 80b4a77; TEXT-ONLY PROOF: PASS vs 647e9ed — no second audit.
- Next: validator.
