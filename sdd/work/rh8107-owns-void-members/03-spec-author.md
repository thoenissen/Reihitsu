Role: spec author
Commit: ccd033a009ee5cb6cf865c82de0926dffce7242c
Verdict: change doc written

Follow-up after the maintainer's answers 1A and 2A. Only `sdd/changes/2026-12/rh8107-owns-void-members.md` changed:

- `Status: Accepted`, approved by the lead; each of the three listed visible changes has a maintainer answer.
- `Decisions`: the claim that the 2026-10-20 answer covers every `<returns>` element is replaced by the answer to question 1, with its relation to the later answer for thoenissen/Reihitsu#1270; the answer to question 2 is added.
- `Alternatives considered`: options 1B and 2B added as rejected.

## Changed requirements

_None in this follow-up._ RH8106-001 (changed) and RH8106-003 (added) stay as `01-spec-author.md` lists them. Reread against both answers: RH8106-001, RH8106-003, RH8107-005, the rule page sentence, and the change doc's What, Why, and Visible output changes agree with them.

## Examples for the tests

As in `01-spec-author.md`: RH8106-003 (its test needs unsafe code allowed) and the two inputs of the change doc.

## Examples checked

No example changed; the results in `01-spec-author.md` stand.

`scripts/test.sh --project architecture`: 366 passed, 1 failed, `EveryRequirementOfAnEnforcedSpecIsCovered` ("RH8106-003: no test covers it"), expected until the test implementer tags a test.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
