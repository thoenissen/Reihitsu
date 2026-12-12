Role: spec author
Commit: 09e4303
Verdict: spec written

Documentation fix after the passing audit, decision 8 of `00-lead.md`: the auditor's hint in `15-auditor.md` (*Hints*). My prompt named the wording change the lead decided and nothing more. It carried no suspected cause and no hoped-for verdict. Wording only: no normative change, no change to the change doc, and no rule page touched. FMT-STRUCT-018's `Why:` stays as it is, by the lead's decision.

## Changed requirements

- RH3202 (the shared-line paragraph, line 59, which applies SHARED-FIX-007) — clarified: "where the line where the method's chain starts begins with a member of that type" now reads "where the method's chain starts on a line that begins with a member of that type". This matches the wording of SHARED-GETONLY-008 and RH5417-003. No normative change.
- SHARED-EMPTY-011 — example heading clarified: "where the line where the chain starts stands in another column than the declaration's own line" now reads "where the chain starts on a line that stands in another column than the declaration's own line". The example code is unchanged.

No requirement ID was added or retired. `requirement-ids.txt`, the `Uses` rows, and the code owners are unchanged, so I did not rerun the architecture tests.

## Examples for the tests

None new. No example changed.

## Examples checked

None. No example changed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
