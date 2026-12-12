Role: spec checker
Commit: 3b0dacc
Verdict: consistent

Repair round 1 check. My prompt carried no intended fix, suspected cause, or hoped-for verdict, so none was used.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| none | | | | |

## Checked
1. Change doc: ok. The lane is bug-fix. The SHARED-CASING-004 edit writes down behavior `main` already ships (private default for record struct, union, extension block, and a type nested in an interface), so it is a clarification and needs no change doc.
2. Specs match the diff: ok. The requirement keeps its format (normative sentence first, `Why:`, a new RH4111 example with `{|RH4111:…|}` markup). No requirement contradicts the diff. The RH7104 fix change touches no output, because the branch is unreachable for parsed documents, and RH7104-004 already states the interface default.
3. IDs: ok. No ID was added, renumbered, or removed, and `requirement-ids.txt` is unchanged.
4. Code owners: ok. No spec header changed.
5. User documentation: ok. No rule page is affected.
6. Open questions: ok. 08 reports none, and audit finding #2 is resolved by decision 7 (clarification).
7. Coverage: ok. `scripts/test.sh --project architecture`: Passed 282, Failed 0. There is no new requirement, and the new example is covered by four tagged RH4111 tests.
8. Tags: ok. The union and extension-block RH4111 tests carry `[Requirement("SHARED-CASING-004")]` and `[Requirement("RH4111-001")]`. The 09 table matches.
9. Left behind: ok. `sdd/work/` holds only this run's directory, which the lead deletes before publishing.
