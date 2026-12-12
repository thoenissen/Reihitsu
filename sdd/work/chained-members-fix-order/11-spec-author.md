Role: spec author
Commit: 6978b62
Verdict: spec written

Repair round 1, decision 7 of `00-lead.md`: the auditor's hint on SHARED-GETONLY-008 (`09-auditor.md`, *Hints*). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the wording change the lead decided. Wording only; no normative change, no change-doc change, no rule page touched.

## Changed requirements

- SHARED-GETONLY-008 — The fix and a member that shares its line — clarified: both occurrences of "where the line where the member's chain starts [does not] begin(s) with a member" now read "where the member's chain starts on a line that [does not] begin(s) with a member", the phrasing SHARED-EMPTY-011 uses. The condition is the same SHARED-FIX-007 (*The line begins with a member*) condition as before.

No requirement ID added or retired; `requirement-ids.txt`, `Uses` rows, and code owners unchanged, so the architecture tests were not rerun (and the prompt forbids running tests in this tree now).

## Examples for the tests

None new; the requirement's examples are unchanged.

## Examples checked

None: no example changed.

## Output questions

_None._

## Internal choices

- The same "where the line where" construction also stands in `sdd/specs/analyzer/RH5417.md` (RH5417-003, line 106) and `sdd/specs/formatter/structural-transforms.md` (FMT-STRUCT-018 `Why:`, line 920). Left as they are: decision 7 names only SHARED-GETONLY-008. Alternative: reword them the same way in this round, wording only. Recommendation: reword RH5417-003 too if the lead wants consistency (identical sentence); the FMT-STRUCT-018 occurrence reads acceptably.

## Follow-up candidates

_None._
