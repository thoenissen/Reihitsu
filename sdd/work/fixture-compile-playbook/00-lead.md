# Lead — fixture-compile-playbook

- Issues: thoenissen/Reihitsu#2011 (`agent-filed`), thoenissen/Reihitsu#2013 (`agent-filed`). Goals of both are proposals.
- Slug: `fixture-compile-playbook`
- Branch: `claude/squad-2011-2013-hu2mbr` (designated by the session); draft PR thoenissen/Reihitsu#2014.
- Lane: **tooling**.
  - #2011: a new script or `scripts/apply-fix.sh` mode that compiles a fixture and prints compiler errors, plus `scripts/README.md` and `squad/roles/spec-author.md` — `scripts/**`, `src/Reihitsu.Tooling/**`, `tests/**`, `squad/**` are tooling/test paths.
  - #2013: seven one- or two-sentence refinements in `squad/**`, `sdd/policy.md`, `sdd/asking-the-maintainer.md` — all classified as tooling by the lane check.
- Roles run: test implementer (the tool has tests in `tests/Reihitsu.Tooling.Test`; only #2011 needs tests), implementer (writes the script and the process-file edits of both issues), cleaner (the diff changes C#), spec checker, auditor, validator. Skipped: spec author and skeptic (not in the tooling lane). Issue manager only if follow-up candidates arise.
- Maintainer clarifications: none (no comments on either issue).

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Do #2011 and #2013 share a mechanism, or should the batch be split (escalation 8)? | Keep one run | Both are squad tooling in the same lane, both edit `squad/roles/spec-author.md`, together they name no code fix or rule, and the tooling lane has no skeptic or spec author whose handovers would grow; a split would make two runs edit the same role file | Process and tooling only; no end-user surface | claim |
| 2 | Test implementer | New script or an `apply-fix.sh` mode for #2011? | New command `scripts/compile-fixture.sh` / `CompileFixtureCommand`, with wrapper exit-code tests in the architecture tests next to the `apply-fix` wrapper tests | It takes one path and no diagnostic ID; its exit code 1 means "does not compile"; the issue allows either | Repository tooling only | 958bd1f |
| 3 | Implementer | `squad/roles/cleaner.md` line pointing at the new tooling-lane cleaner skip, a file #2013 does not name | Keep | Without it the cleaner's role file contradicts `squad/lanes.md`; the line points there, keeping one statement | Process text only | c6b6a6e |
| 4 | Implementer | `CompileFixtureCommand` copies the private `--lang-version` parser of `CodeFixRunCommand` (architecture finding: one rule in two places) | Share it in this run, without a new type: one internal parser both commands call | The narrow fix would itself be the second statement of the rule; the change stays within `src/Reihitsu.Tooling`, about 30 lines | Repository tooling only | eb2a4ee |
| 5 | Implementer | `squad/roles/skeptic.md` *Must not* names `scripts/apply-fix.sh` for compiling an input, which does not compile inputs | Adjacent fix: name `scripts/compile-fixture.sh` | One sentence, a defect, in a file the run already changes | Process text only | eb2a4ee |
| 6 | Audit 1 | Fixture selection, order, and display path written out in both `CompileFixtureCommand` and `CodeFixRunCommand` (architecture finding, auditor #2) | Share it in this run: one internal helper both commands call, no new type | Same structure as decision 4; the narrow fix keeps two statements of the rule; stays within `src/Reihitsu.Tooling` | Repository tooling only | 1bf1118 |

## Follow-up candidates

- `--lang-version` parsing has three owners in two assemblies: `src/Reihitsu.Cli/Program.cs`, `src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand`, `src/Reihitsu.Tooling/CodeFixRunCommand` (pre-existing; `05-auditor.md`).
- `FixtureRunner.CreateDocument` compiles against every assembly loaded in the host (Roslyn, Reihitsu assemblies, .NET 11), not the reference set the test harness uses (`ReferenceAssemblies.Net.Net90`), so `apply-fix` and `compile-fixture` can report "compiles" for a fixture a test would reject (pre-existing for `apply-fix`; `05-auditor.md`).

## State

- Last step: implementer (`02-implementer.md`, ce54fdc); continued for decisions 4 and 5 (eb2a4ee).
- Cleaner: clean (4f1be97).
- Spec checker: consistent (8e7188a). Release build green; main 7746100 is the base.
- Audit 1 (`05-auditor.md`, cfc02cb, audited 04e617e): #2011 blocks with findings 1–4, #2013 passes.
- Repair round 1 worklist: auditor #1 (ordering tests cannot fail) → test implementer `06`; auditor #2 (decision 6), #3 (README and script header describe the reference set and output kind wrongly), #4 (stale `FixtureRunner` and `CodeFixRunCommand` summaries) → implementer `07`. Then cleaner `08`, spec checker `09`, auditor on the repair `10`, validator.
- Test implementer `06` done (cd408c0, 889eb54).
- Implementer `07` done (1bf1118, c5a4fe8).
- Cleaner `08` clean (6e87112).
- Spec checker `09` consistent (aaeca0b).
- Audit 2 (`10-auditor.md`, 3954431): pass with one comment finding (#5, `CodeFixRunCommand` summary). **Audited SHA: d66ebcf.**
- Cleaner `11` fixed finding #5 (5238515); text-only proof against d66ebcf passes.
- Validator `12` pass (04c52e0).
- Next: issue manager `13-issue-manager.md` for the two follow-up candidates, then note, delete sdd/work, trigger, publish.
