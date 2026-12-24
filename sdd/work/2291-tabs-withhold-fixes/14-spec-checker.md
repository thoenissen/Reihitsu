Role: spec checker
Commit: 58c552a
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict came with the task.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/changes/2026-12/rh7303-regions-inside-elements.md`, *Decisions*, "A region that starts in the header of a type and ends in its body ...", second-last sentence but one | "A region that starts in the header and ends behind the type counts for no rule, and RH7303 reports both of its directives with a fix." RH7303 does that only for an `#endregion` directly behind the type. The same doc (change 5, table "The other regions with one directive in a header", first row: "behind the next type ... only `#region` reported, no fix") and SHARED-TYPEREGION-007 say otherwise for one that ends further behind. SHARED-TYPEREGION-006 says "directly behind" and is right. The sentence follows the wording of the maintainer's answer, whose example `B` ends directly behind; "ends directly behind the type" matches spec and code. Wording only, no code or test change | spec author |

## Checked

Scope: 8dfdfd8, 1aa6647, 58c552a, against SHARED-TYPEREGION-006, the answer in `sdd/work/rh7303-header-regions/00-lead.md`, decisions 31 to 34, every spec that refers to SHARED-TYPEREGION-006 or states which regions belong to or count for a type, the casing change doc, the rule pages of RH71xx, RH73xx, and RH74xx, and the region comments in `src`.

1. Change doc: finding 1; otherwise ok. The doc of #2462 is corrected (decision 33), is `Accepted`, lists SHARED-TYPEREGION-006, and records the answer with both rule lists under `Decisions`.
2. Specs match the diff: finding 1 (change doc); the specs ok. The calls of `GetTypeRegions` and `GetTopLevelRegions` give exactly the two lists: counted by RH7308, RH7311, and RH7401-RH7412; not by RH7305, RH7305A, RH7309, RH7102, RH7103, RH7109, and RH7110. An unclosed `#region` in the header encloses nothing, as "A `#region` in such a place" states. SHARED-TYPEREGION-003, -007, SHARED-ORDER-004, SHARED-REGGROUP-001, -007, RH7308-004, and RH7311 agree. The source comments agree.
3. IDs: ok. No ID added or removed.
4. Code owners: ok. No spec header changed, no type added or renamed. Architecture tests not run here.
5. User documentation: ok. No rule page needs a change; the RH7303 page names the header of a type and carries no exception note.
6. Open questions: ok. `10` raises one (four shapes), decided as decision 32; no example or test locks one of them in. `11` and `12` raise none.
7. Coverage: ok for what changed (SHARED-TYPEREGION-006 is changed, not new, and its new examples have tagged tests). `scripts/test.sh --project architecture` was left to the cleaner's run, as the task says; `12-implementer.md` reports 367 passed, 0 failed.
8. Tags: ok. The tests of 1aa6647 carry the requirements of the table in `11-test-implementer.md`, the flipped RH7311 test included.
9. Nothing left behind: ok for the branch's diff. `sdd/work/rh7303-header-regions/` is tracked by `origin/main`.
