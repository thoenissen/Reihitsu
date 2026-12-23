Role: spec checker
Commit: 219148d
Verdict: consistent

Checked `git diff fa6eed8..HEAD` outside `sdd/work` (batch 3, A and decision 25). The rest of the branch diff was checked in 12 and 15.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. ok: change doc `Accepted`, change 20 under `Visible output changes`, the later answer under `Decisions` matches `00-lead.md`.
2. ok: SHARED-FIX-007 states what `RemoveDirectiveLines` does, including decision 25; its summary, RH7303-004, and RH7310-004 do not contradict it; no spec, doc, or comment found by search still states the old directive exception.
3. ok: no ID added, renumbered, or removed.
4. ok: no spec header touched; `SpecConsistencyTests` ran within check 7.
5. ok: the RH7303 and RH7310 rule pages say nothing about the end of a file and are unchanged.
6. ok: `16-spec-author.md` has no output question and no follow-up candidate; no skeptic handover in this round.
7. ok: `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367`. No new requirement.
8. ok: the tags of the four added or replaced tests match the `Tests` table of `17-test-implementer.md`; SHARED-FIX-007, the requirement of the spec author's examples, is tagged.
9. ok: `sdd/work/` holds only `rh7303-executable-places`.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
