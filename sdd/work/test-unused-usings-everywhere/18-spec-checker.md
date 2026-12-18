Role: spec checker
Commit: f347f87
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. I re-checked after repair round 3 against 14 to 16 and the diff since 3187f9c. Outside `sdd/work/`, that diff touches only `tests/Reihitsu.SelfHosting.Test/Repository/BuildConfigurationTests.cs`. No change doc, spec, rule page, or ledger line changed. There is no `17-cleaner.md` in the run folder, so I did not read it. The test file is the only non-handover change, and nothing contradicts that.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

None.

## Checked
1. Change doc: ok. `sdd/changes/2026-12/unused-usings-fail-every-build.md` is Accepted, has `Visible output changes` (None), and has no task list. It says "Affected requirements: none". The doc names no test at all, so it claims nothing about the checks that decision #13 narrowed. It states the one-time planted-directive measurements as facts of the build, which is where decision #13 puts the proof.
2. Specs: ok. The diff touches no `sdd/specs/` file, and the change introduces no requirement.
3. IDs: ok. `requirement-ids.txt` is unchanged.
4. Code owners: ok. No spec header is touched. I did not run the architecture tests, because no spec changed.
5. User documentation: ok. No rule page is affected. `scripts/README.md` was checked in round 2 and has not changed since.
6. Open questions: ok. Decisions #13 and #14 are the lead's internal decisions. Handover 16 lists no follow-up candidates.
7. Coverage: ok. The change has no requirement, so no test needs a covering `[Requirement]`.
8. Tags: ok. Handover 16 says no test carries `[Requirement]`, and it adds no test. It renames one test and rebuilds two.
9. Left behind: ok. Only this run's `sdd/work/test-unused-usings-everywhere/` exists in the tree. The lead deletes it before publishing.
