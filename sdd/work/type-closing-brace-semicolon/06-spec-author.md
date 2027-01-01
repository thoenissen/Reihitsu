Role: spec author
Commit: d4dca2e
Verdict: spec written

## Changed requirements

- RH3108-003 — A semicolon that another build can read differently is not reported — clarified. Only the last part of its `Why:` changed; the normative sentences and the examples are as they were. The `Why:` no longer says that the directives stand in the same places in every build. It says that the verdict can differ between builds, shows it on `V`, and calls the requirement an exception to SHARED-DIAG-008.

The change doc does not hold the wrong claim: its decision *The formatter's boundary for other builds* names only the break in the other build and the price. It is unchanged.

## Examples for the tests

None new. No test has to change.

## Examples checked

No example changed, and nothing was run, as the task asked. That `V` is not reported in the build that defines `X` is taken from `05-test-implementer.md` (*Spec problem*) and follows from *Another build* in FMT-STRUCT-031: `#endif` stands in the trivia of `class`, a token behind the first token `public`.

## Output questions

_None._

## Internal choices

1. **Open, for the lead: the corrected reason does not fit SHARED-DIAG-008 as it is written.** Its first paragraph says that a conditional directive MUST NOT keep a construct from being reported, and allows a rule's own requirement to depart from that only "for a reason that holds in every build configuration". For `V` the reason, a directive inside the declaration, holds only in the build that defines `X`. The `Why:` of RH3108-003 therefore names an exception that SHARED-DIAG-008 does not yet grant, and a `Why:` cannot grant it. This also corrects the internal choice on SHARED-DIAG-008 in `02-spec-author.md` and the matching line in `03-skeptic.md`, which both rested on the wrong claim.

   Recommendation: add one sentence at the end of the first paragraph of SHARED-DIAG-008. It is not written, because `sdd/specs/shared/diagnostics.md` is outside this task:

   > A rule's own requirement may also leave a construct unreported where making the change the diagnostic asks for can break another build and the analyzed build's syntax tree does not rule that out, as RH3108-003 does; whether such a construct is reported can then differ between builds.

   Alternative: make the verdict the same in every build, by treating a conditional directive in front of any declaration like one inside it. Rejected: it changes what answer 3A settled, as `V` would stay unreported while formatting removes its semicolon.

   Neither the report nor any output changes with the recommended sentence. The code and the tests do not depend on it.

## Follow-up candidates

_None._

## Addition: decision 10

Derived from 29bf37d. Verdict: spec written. It closes internal choice 1 above; where this section and the ones above differ, this one holds.

- SHARED-DIAG-008 — A conditional directive in the judged span — changed: the accepted sentence ends its first paragraph, its `Why:` gives the reason, and `Uses` names RH3108-003. The second paragraph (fixes), the rest of the `Why:`, and the examples stay true and are unchanged.
- RH3108-003 — clarified: the end of its `Why:` now says that SHARED-DIAG-008 allows the silence and the difference between builds, instead of calling it an exception.
- Change doc: SHARED-DIAG-008 is among the affected requirements, and the decision *The formatter's boundary for other builds* records the difference between builds and the new permission. No visible output change is added. The doc was already accepted; its status is unchanged.

No example changed, and no test has to change. No build or test was run, so `scripts/test.sh --project architecture`, which checks the changed `Uses` row, is still to run.

Output questions: _None._ Follow-up candidates: _None._
