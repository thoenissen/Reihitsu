Role: spec checker
Commit: eae9854
Verdict: consistent

My prompt carried no intended fix, suspected cause, or verdict; I ignored none because there was none. Both issues share one spec diff, so #2102 points to #1829.

## #1829
### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
_None._

## #2102
Shared with #1829. _None._

## Whole run
### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
_None._

### Checked
1. Change doc: ok. `sdd/changes/2026-12/declaration-head-joins.md` is Accepted, has Visible output changes and Decisions (maintainer answers 1A/2A/3A plus standing instruction), no task list.
2. Specs match the diff: ok. FMT-BREAK-056/057 new, FMT-SPACE-021, RH5419-004 changed, clarifications in FMT-BREAK-015/031/041/048 and FMT-STRUCT-021; format with Why and examples.
3. IDs: ok. FMT-BREAK-056 and -057 follow -055, sorted in requirement-ids.txt; nothing reused or removed.
4. Code owners: ok. Architecture project passed (SpecConsistencyTests included); no owner renamed/added/removed (DeclaredNameSpacingRule already listed).
5. User documentation: ok. No rule page or resource text in the diff.
6. Open questions: ok. All answered in 00-lead.md; follow-up candidates 1-5 listed there; none in specs.
7. Coverage: ok. `scripts/test.sh --project architecture`: Passed! Failed 0, Passed 282, Skipped 0, Total 282.
8. Tags: ok. FMT-BREAK-056 (53), -057 (15), FMT-SPACE-021 (7), RH5419-004 (3) and the other tagged requirements all appear in the test implementer's tables; the dropped SHARED-BODY-003 case is tagged.
9. Leftovers: ok. Only sdd/work/decl-type-name-join/ exists (the lead deletes it before publishing).
