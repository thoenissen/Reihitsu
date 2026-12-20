Role: spec checker
Commit: 2de9db4
Verdict: findings

Prompt carried no intended fix or verdict. Lane: tooling; no specs or change doc in the diff, none required. No build or test run was needed (no `sdd/specs/` change).

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | Consistency of the build-free condition (run focus) | `squad/roles/validator.md` "When you run" (line 9); `squad/lanes.md` table, docs lane Validator cell ("only if a compiled file changed") | The condition is not stated once. These two places still decide whether the validator runs by "no compiled file", while *Run* now decides the build-free case by "every changed path is Markdown outside `src/` and `tests/`". A docs-lane diff that changes Markdown under `src/` (for example the packed package README, which `validator.md` itself says the pack step reads) has no compiled file, so the validator would be skipped, yet it is not build-free and *Run* demands the full build and default run. Neither place links to *Run*. | implementer |
| 2 | Same (informational) | `squad/lanes.md` line 14, cleaner-skip list ("a project, solution, `.props`, `.targets`, or `.editorconfig` file") | It is still an enumeration of files the build reads, which *Run* says other documents must not list. Lead decision 8 keeps it deliberately and separate, so it is recorded only, not a defect. | none |

## Checked
1. Change doc: ok (no behavior change, tooling lane, none required).
2. Specs match diff: ok (no spec touched, none covers these paths).
3. IDs: ok (no requirement change).
4. Code owners: ok (no spec header touched).
5. User documentation: ok (no rule page touched).
6. Open questions: ok (none in handovers; decisions 7 and 8 recorded in `00-lead.md`).
7. Requirements covered: ok (`sdd/specs/` untouched).
8. Test tags: ok (the new tests are tooling tests, no requirement tags listed).
9. Left behind: ok (only `sdd/work/test-runs-timing-log/` under `sdd/work/`).

Run focus, 1122a77..HEAD (outside `sdd/work/`): the condition is stated once, in `squad/roles/validator.md` *Run*, and its command is consistent with the "no `src/` or `tests/` Markdown" wording. `squad/README.md`, `squad/lanes.md`, `.claude/agents/validator.md`, `squad/roles/implementer.md` and `scripts/README.md` link to it. The `validator.md` self-reference in the intro, the Must-not line and the handover table also link or point to it without restating it. `scripts/README.md` text-only section is consistent (the proof is no longer used for the run choice). Finding 1 is the only inconsistency. The `git diff --name-only --no-renames origin/main...HEAD | grep ...` command on the current branch prints `scripts/test.sh` and two files under `tests/`, so the branch itself is correctly not build-free.
