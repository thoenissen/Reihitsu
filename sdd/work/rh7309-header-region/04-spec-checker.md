Role: spec checker
Commit: 8436f4f
Verdict: consistent

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. Change doc: ok. None is required and none is added: the diff changes no spec and no production code.
2. Specs match the diff: ok. The expected outputs of both tests follow from SHARED-TYPEREGION-006 (RH7309 does not count the pair), RH7309-004 (blocks reordered, code outside them stays) and RH7309-005 (no lone region directive between two blocks).
3. IDs: ok, none added, changed, or retired.
4. Code owners: ok, no spec header touched; no owner added, renamed, or removed.
5. User documentation: ok, no rule, fix, or rule page changes.
6. Open questions: ok. The skeptic has no output question; the issue's own open question is decided by the Accepted change doc `sdd/changes/2026-12/rh7303-regions-inside-elements.md` (Decisions: RH7309 does not count the region). No follow-up candidate is open.
7. Coverage: ok, `sdd/specs/` is not touched and no requirement is new.
8. Tags: ok. Both added methods carry RH7309-004, RH7309-005 and SHARED-TYPEREGION-006, as the `Tests` table lists them; no spec author named examples. Focused run of `RH7309RegionsShouldFollowCategoryOrderRegionDirectiveTests`: Passed! Failed: 0, Passed: 26, Skipped: 0, Total: 26.
9. Nothing left behind: ok, the only tracked `sdd/work/` files are this run's.
