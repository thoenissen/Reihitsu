Role: spec author
Commit: d120868
Verdict: change doc written

Repair round 1, finding 1 of 07-spec-checker.md. Only the change doc changed: the wrong sentence in *Visible output changes* is corrected, and a new section 6 shows the Fix All results of RH5524 and RH5529 before and after.

## Changed requirements

_None._ SHARED-FIX-002 and SHARED-ATTR-018 already demand the new result.

## Examples for the tests

_None new._ `VerifyFixAllMergesTheListsOfSeveralTargetsInOneIteration` in the RH5524 and RH5529 classes covers the inputs of section 6.

## Examples checked

- Section 6, input, before, and after: `scripts/compile-fixture.sh` with the two attribute classes added: all three compile.
- Section 6, results: a throwaway probe (one `FixAllContext`, document scope, LF) ran on `610e8fe` (old production code) and on `d120868`. The output equals the before and after blocks, `[field: B]` stays reported on `R` and `G` before, and nothing stays reported after.
- The corrected sentence: the same probe gave identical results on both commits for one fixture each of RH5514, RH5528 (splits, two lists on one line), and RH5531 (method target). The other rules on the shared base were not run.
- `scripts/test.sh --project architecture`: 368 passed; run before two last wording edits of section 6 (its heading and one sentence).

## Output questions

_None._ Section 6 is a visible change that no maintainer answer covers. It follows from the unchanged SHARED-FIX-002 (decision 5), so I recommend naming it to the maintainer without asking.

## Internal choices

- The change is shown as a section of its own, at the end so that sections 1 to 5 keep the numbers other handovers cite; the alternative was one clause in the sentence.

## Follow-up candidates

_None._
