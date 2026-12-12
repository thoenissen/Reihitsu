Role: spec author
Commit: 3d02617
Verdict: spec written

This is a correction pass on the amended draft (04-spec-author.md, 9bb4eb8). It does three things:

- carries out the maintainer's batch-3 answer to 05-skeptic.md output question 1, "as recommended", which is option A: a comment between a lambda's attribute list and its `(` is not declared;
- repairs the four wording defects in 05-skeptic.md *Internal choices*;
- sets the change doc `Status: Accepted`, which the lead accepts, since the skeptic has run and no question is open.

My prompt carried the answer and the task, and no intended fix, suspected cause, or hoped-for verdict. Production code is still `main` dc12bb4.

## Changed requirements

- **FMT-UNSUP-017 — changed (answer A).**
  - The `(` row no longer lists "the `]` of a lambda's attribute list" among its tokens, or `[A] /* c */ (int x) => x` among its refused examples.
  - *These gaps only* gains the case on the other side: "behind a lambda's attribute list (`[A] /* c */ (int x) => x`), a gap that neither FMT-BREAK-011 nor FMT-BREAK-045 joins".
  - *Why*: the sentence that declared the gap ("a comment in it keeps the parameter list off the attribute list's line") is replaced by one that says the gap is not declared, on the maintainer's answer, and why. This repairs defect 2 on the spec side.
  - New example "the other side": the lambda-attribute input, not refused under this requirement. The example does not state the output. FMT-BREAK-027 leaves the placement of a lambda's own attribute list of another target unspecified, so this requirement does not specify it either.
  - The intro already says the `(` row is "the gap … which FMT-BREAK-011 and FMT-BREAK-045 join". With the lambda-attribute gap gone from the row, that sentence is true as written. Defect 1 is resolved without a text change.
- **FMT-BREAK-011 — wording (defect 3).** "…so the join of the opening parenthesis or bracket never meets one" now ends with "where the input holds the declaration".
- **Change doc `sdd/changes/2026-12/unsupported-declaration-head-trivia.md`:**
  - `Status: Accepted`.
  - Header (defect 4): the two FMT-BREAK-011 entries are merged into one, which names both the `(` and the `this`–`[` gap.
  - *What*:
    - the `(` bullet drops the `]` of a lambda's attribute list;
    - the "joins never meet one" sentence now ends "where the input holds the declaration" and points to the kept refusal for a parameter-list-only input (defect 3);
    - *Not refused* gains "behind a lambda's attribute list".
  - *Visible output changes* §5: the lambda-attribute input, with its *Before* and *After*, is removed. This repairs defect 2 on the change-doc side.
  - §7 *Neighbours* gains that input, shown as formatted as today, with its unchanged output.
  - *Decisions*:
    - the 4B section loses its sentence on the lambda-attribute gap;
    - a new section, "Not behind a lambda's attribute list (maintainer, batch 3, answer A)", records the answer, the reason, and that the earlier premise was measured false.
  - *Alternatives*: "Declare the gap behind a lambda's attribute list" is added, rejected by the maintainer (batch 3, A).

No rule page changes. `sdd/formatter-architecture.md` never named the lambda-attribute gap, so it needs no change.

## Examples for the tests

- FMT-UNSUP-017: the new other-side example (`[A] /* c */ (int x) => x`). The test asserts that the input is not refused, only that; its layout is unspecified. The table row's examples no longer include the lambda-attribute case.
- The 04-spec-author.md list stands otherwise.
- 05-skeptic.md lists tests that flip. None of them was a lambda-attribute case, so none changes.

## Examples checked

- **FMT-UNSUP-017 other-side example and change doc §7 neighbour** (`/tmp/sa6/in`):
  - `scripts/compile-fixture.sh`: compiles;
  - `scripts/format.sh` on a copy: formatted to `[A] /* c */⏎            (int x) => x;`, as §7 shows; a second run gives `Formatted 0 of 1`.
- **`scripts/test.sh --project architecture`**: 294 passed, 1 failed.
  - The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, "FMT-UNSUP-024: no test covers it". It is expected until the test implementer adds the test, as in 04.
  - An intermediate run flagged FMT-BREAK-027 as missing from `Uses`, because the new example's sentence cited it. I removed the reference instead of adding a `Uses` row.

## Output questions

_None._

## Internal choices

- **Where the lambda-attribute case is written.**
  - In the spec it is a negative case of FMT-UNSUP-017 only. It does not state the layout, because FMT-BREAK-027 leaves the placement of a lambda's own non-`param:`/`typevar:` attribute list unspecified.
  - In the change doc it moves to §7 *Neighbours* with today's measured output.
  - Alternative: specify the layout. Rejected, because that is outside this issue and would widen FMT-BREAK-027.
- **Change doc decision wording.** The decision says only that a comment there stays formatted as today. A directive or disabled text in that gap was not measured and is not claimed. The row no longer covers that gap, so none of them is refused under FMT-UNSUP-017.
- **Defect 3 also repaired in the change doc's *What*.** The parameter-list-only input of RH5107 and RH5109 is named there, with the kept refusal.

## Follow-up candidates

_None new._ Under answer A nothing follows from question 1, as 05-skeptic.md states. The two candidates in 00-lead.md stand.
