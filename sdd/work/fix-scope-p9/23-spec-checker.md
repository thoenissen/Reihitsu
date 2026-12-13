Role: spec checker
Commit: 9751849
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Repair round 2: I checked `git diff 822bd3b HEAD` against decisions 27-28, handovers 19-21, and the specs.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

## Checked
1. Change doc: ok. `layout-fix-headers-keep-their-code.md` stays Accepted. Decision 27 (rare-class withholding) is now named in *What* ("New withholding"), section 11 (RH5417 initializer, cells a and b, offered side), and section 15 (multi-line initializer moves as one piece; fallback). The Decisions paragraph names the initializer.
2. Specs match the diff: ok. No spec file changed this round. RH5417-003 plus SHARED-FIX-013 (*Withholding*) and FMT-PIPE-035 (*A part that cannot keep its lines*) already state the behavior; the spec author's choice to cite and not restate is sound. No production code changed (diff is the change doc, handovers, and one test file).
3. IDs: ok. No change; `requirement-ids.txt` untouched.
4. Code owners: ok. No spec header changed.
5. User documentation: ok. No rule page affected.
6. Open questions: ok. None open (handovers 20 and 21 list none).
7. Coverage: `scripts/test.sh --project architecture` -> `Passed!  - Failed: 0, Passed: 302, Skipped: 0, Total: 302`. The diff touches no `sdd/specs/` file, so no new requirement lacks a test.
8. Tags: ok. The five new RH5417 tests carry `[Requirement("RH5417-003")]`; the three withholding tests also `SHARED-FIX-013`, the fallback test also `FMT-PIPE-035`. This matches table 21. Every example the spec author named (required and optional) is a test.
9. Nothing left behind: ok for this round. Only `sdd/work/fix-scope-p9/` exists; the lead deletes it before publishing.
