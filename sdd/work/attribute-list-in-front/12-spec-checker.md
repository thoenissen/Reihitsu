Role: spec checker
Commit: 33e4b44
Verdict: consistent

Scope: the repair only (`sdd/changes/2026-12/attribute-list-in-front.md`, changes 6, 7, and 9 and decisions 1 to 3). The task prompt carried no intended fix, cause, or verdict.

## Findings

_None._ Finding 1 of 10-spec-checker.md is repaired: change 6 states the cause and shows before and after for every kind of code in front that it named.

## Checked
1. Change doc: ok. Change 6 matches SHARED-ATTR-032 and, for what had both breaks on `main`, the code (`SharesLineWithSiblingMember` for members, the directive gap for a list of the file). The lost fix of change 7 matches SHARED-ATTR-032 and SHARED-FIX-017. Change 9 matches FMT-BREAK-006 and FMT-BREAK-007. The additions have a maintainer answer (1A, 2A, 3A, namespace and top-level statement, formatter answer) or are a withheld fix for a rare class, recorded in `Decisions`. In change 6, "member" excludes an enum member, as in *What*; the enum case is shown separately as changing.
2. Specs match the diff: not affected, the repair changes no spec.
3. IDs: not affected.
4. Code owners: not affected.
5. User documentation: not affected.
6. Open questions: ok. 11-spec-author.md raises none.
7. Coverage: not run, the repair does not touch `sdd/specs/` and building was excluded; 11-spec-author.md records 368 passed, 0 failed.
8. Tags: not affected.
9. Nothing left behind: ok. `sdd/work/` holds only this run.

The doc examples were compared with the specs and the code by reading; they were not run again here.
