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

## Follow-up candidates

None yet.

## State

- Last step: implementer (`02-implementer.md`, ce54fdc); continued for decisions 4 and 5 (eb2a4ee).
- Cleaner: clean (4f1be97).
- Spec checker: consistent (8e7188a). Release build green; main 7746100 is the base.
- Next: auditor (`05-auditor.md`), base SHA 774610030c5e7c4e859db357dd72508b359e6b96.
