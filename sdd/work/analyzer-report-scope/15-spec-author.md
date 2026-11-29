Role: spec author
Commit: 5754824 (audited head bdec9aa)
Verdict: #973: text written; #1298, #1300, #1350, #1452: no change in this round

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It passed on the auditor's suggested wording as a suggestion, and I derived the wording from the amended RH1003-001 and RH1003-005 bodies.

## thoenissen/Reihitsu#973

Repairs auditor finding 14 #2 (FC-031, stale text). The repair round amended RH1003-001 and RH1003-005 so that a nested addition is flattened when its own type is `string` or `dynamic`. Every place that still said "not `string`" now says "neither `string` nor `dynamic`", or names the `string` and `dynamic` additions as the flattened ones.

### Changed requirements

- RH1003-005 — An addition whose type is neither `string` nor `dynamic` is one part — clarified. The heading and the first sentence of `Why:` now match the normative body. The body is unchanged.
- Change doc `sdd/changes/2026-11/rh1003-non-string-addition-one-part.md`, text only:
  - title: "neither `string` nor `dynamic`";
  - What, bullet 1: flattens the nested additions "whose type is `string` or `dynamic`";
  - What, bullet 2: RH1003-005 covers a nested addition "whose own type is neither `string` nor `dynamic`";
  - Why, paragraph 1: same qualifier;
  - Decision "A non-`string` addition is one part" is renamed "An addition that is not a concatenation is one part". Its record of answer 1A is kept as asked, and it gains one sentence saying that answer 3 keeps a nested `dynamic` addition flattened;
  - Decision "A non-`string` addition stays one part inside a `dynamic` chain" is renamed "An `int` addition stays one part inside a `dynamic` chain", which is the case answer 4 decided;
  - *A requirement of its own*: RH1003-001 narrows its flattening "to `string` and `dynamic` additions".
- The change doc's file name keeps `non-string`. Renaming it would change a path that the run's handovers already cite, and the title carries the precise rule.
- The rule page is unchanged. It does not state the flattening rule.

### Examples for the tests

None new. No example or normative sentence changed.

### Examples checked

None run. No example changed.

### Output questions

_None._

### Internal choices

- I kept the change doc's file name. Alternative: rename it to match the title.
- I kept the answer-1A decision record as it was asked ("not `string`") and added the later `dynamic` exception to it. Alternative: rewrite the record, which would misquote the decision as it was taken.

### Follow-up candidates

_None._ Several test doc comments in `RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzerTests` say "non-`string` addition", for example at lines 283 and 475. Each names an `int` addition, so none is stale. They are also outside this repair's `sdd/`-only scope.

## thoenissen/Reihitsu#1298

No change in this round.

## thoenissen/Reihitsu#1300

No change in this round.

## thoenissen/Reihitsu#1350

No change in this round.

## thoenissen/Reihitsu#1452

No change in this round.

## Whole run

- `rg` over `sdd/` (excluding `sdd/work/`) for "not `string` is one part", "whose type is not `string`", "only narrows", "flattens only", and "non-`string` addition": the only hits left are the reworded lines.
- `scripts/verify-text-only.sh --base bdec9aa --head worktree`, before this handover was written:
  `TEXT-ONLY PROOF: PASS — base=bdec9aa head=worktree — 4 changed file(s) (4 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`
  The four files are the change doc, `RH1003.md`, and the lead's `00-lead.md` and `14-auditor.md` committed after bdec9aa.
- `scripts/test.sh --project architecture`: 281 passed. The requirement heading changed.
