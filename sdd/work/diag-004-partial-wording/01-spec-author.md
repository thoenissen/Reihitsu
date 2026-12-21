Role: spec author
Commit: 18c68fa
Verdict: spec written

## Changed requirements

- SHARED-DIAG-004 — A partial declaration is one declaration — clarified, in `sdd/specs/shared/diagnostics.md`:
  - a new paragraph after the second one: a rule that reports a nested type because its declaration has to move reports each part, as SHARED-NESTED-002 states; whether the type is `static` is still decided by the symbol (RH2101-002). `Why:` gains one sentence for it;
  - a new paragraph before the last one: the region in which a part of a partial member lies is judged part by part, the verdict is on the member, and it is reported at most once on the part SHARED-DIAG-012 selects (RH7401 to RH7412);
  - the last paragraph names the regions in a type part's body, and states that the wording of a partial property's summary is decided by RH8306-001, not here.
- `Uses` of the spec gains RH8306-001 and SHARED-NESTED-002.

No behavior changes, so there is no change doc. No requirement ID is added, and the ledger, the index, and the rule pages are unchanged. The first and second paragraphs keep their text and position, which other specs cite by number.

## Examples for the tests

_None._ No example is added or changed; the existing tests keep their tags.

## Examples checked

- No example changed, so none was run through `apply-fix.sh` or `compile-fixture.sh`.
- `scripts/test.sh --project analyzer --filter "TestCategory=SHARED-NESTED-002|TestCategory=SHARED-DIAG-004|TestCategory=RH8306-001"`: 58 passed, 0 failed.
- `scripts/test.sh --project architecture`: 331 passed, 0 failed.
- `scripts/lane-check.sh docs --head worktree`: `LANE CHECK: confirmed — claimed docs, diff needs docs`.

## Output questions

_None._

## Internal choices

- The nested-type reports get their own paragraph instead of an entry in the second paragraph's list, as the issue proposes: that list is of text a part writes, and a nested part is reported as a declaration, not for its text.
- RH8306 is named in the last paragraph, not the second: the accepted change doc `sdd/changes/2026-11/documentation-rules-reported-elements.md` keeps it out of the second. Alternative: put it under the first paragraph, which does not fit, because that one judges by the symbol and RH8306 judges the summary each part writes.
- SHARED-NESTED-002 is unchanged; it already states the per-part report. Alternative: a pointer back to SHARED-DIAG-004.

## Follow-up candidates

_None._
