Role: spec author
Commit: e205055
Verdict: change doc written

My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 9 of `00-lead.md`, which I carried out. No spec requirement changed; SHARED-FIX-013 and SHARED-BODY-003 are untouched. No spec text of this run repeats the code-fix claim (`rg` over `sdd/specs` for RH5417, RH5403, RH3202 and "code fix" in `horizontal-spacing.md` and `RH6003.md`: no hit), so only the two change docs changed.

One correction to decision 9 as worded: "no code-fix output changes" holds for the code a fix keeps as written, but not for code a fix builds and lays out. Under the unchanged SHARED-FIX-007, the block body RH3202 writes is laid out as the formatter lays it out, so a label or a `ref` tuple type inside it (in a lambda's block in the converted expression) gets the new space. `scripts/apply-fix.sh` on the built head (6d9dfa4 code) confirms it. The change docs now list both sides. The output follows from unchanged requirements and the answered formatter rule, so it is not an output question, but it is a visible change that the PR's list should carry.

## thoenissen/Reihitsu#1559

### Changed requirements

None. Change doc `sdd/changes/2026-12/label-colon-spacing.md`, *Code fixes*, rewritten:
- The claim "RH5417 and RH5403 format the body they lay out" and its example (giving `L: M(x);`) are removed.
- RH5417 and RH5403 now keep the gap behind a label's colon as written, because each statement is a part (SHARED-FIX-013). The example shows `void M(int x) { goto L; L:M(x); }` giving `L:M(x);` before and after.
- A fix that builds new code writes the space there (SHARED-FIX-007). The RH3202 example converts `void M() => Run(() => { goto L; L:M(); });`, and the lambda's `L:M();` becomes `L: M();`.

### Examples for the tests

The RH5417 example of the change doc, as the replacement for the disputed `VerifyFixWritesTheSpaceBehindALabelsColonInTheBody` (LF and CRLF): expected output `L:M(x);`. Optionally the RH3202 lambda example as a seed that a built block gets the space.

### Examples checked

- RH5417 example: `scripts/apply-fix.sh RH5417 /tmp/sa07/a` gives `L:M(x);` under LF and CRLF, matching. `scripts/compile-fixture.sh` compiles.
- RH3202 lambda example: `scripts/apply-fix.sh RH3202 /tmp/sa07/c` gives exactly the *After* block (`L: M();`) under LF and CRLF, and the input compiles. *Before* is derived from the old rule (the labeled statement's gap kept as written, as the doc's formatter *Before* shows for `J:M(x);`). It was not run on `main`.

### Output questions

_None._

### Internal choices

- I kept a code-fix example in each change doc instead of dropping the section, so the doc states what the unchanged requirements give on both sides (kept part vs. built code). The alternative was a one-line "no code-fix output changes", which would be wrong for code a fix builds (see above).

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1550

### Changed requirements

None. Change doc `sdd/changes/2026-12/ref-type-tuple-spacing.md`, *Code fixes*, rewritten:
- The claim "RH3202 formats the method whose expression body it converts" and its example (signature `ref (int, int) M()`) are removed.
- RH3202 keeps the signature, return type included, as written (SHARED-BODY-003). It lays out the block body it writes (SHARED-FIX-007).
- One example shows both: `ref(int, int) M() => ref Get(() => { ref(int, int) r = ref s_t; });` keeps `ref(int, int) M()`, and the lambda's local becomes `ref (int, int) r`.
- One sentence states that a fix that keeps parts as written (SHARED-FIX-013) keeps the gap inside a part.

### Examples for the tests

The change doc's RH3202 example, as the replacement for the disputed `VerifyFixWritesTheSpaceBehindTheRefOfARefReturnTypeInFrontOfATupleType` (LF and CRLF): the signature stays `ref(int, int) M()`, and a `ref` tuple local in the built body gets the space.

### Examples checked

- `scripts/apply-fix.sh RH3202 /tmp/sa07/d` gives exactly the *After* under LF and CRLF (one iteration), and `scripts/compile-fixture.sh` compiles the input.
- The plain `ref(int, int) M() => ref s_t;` (`/tmp/sa07/b`) gives `ref(int, int) M()` with `return ref s_t;`.
- *Before* is derived from the old FMT-SPACE-024 (gap kept as written) and was not run on `main`.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._ Observation only, which passes no filter condition: the merged `sdd/changes/2026-12/token-pair-spacing.md` (line 1050) uses the same loose wording, "RH3202 formats the method whose expression body it converts". Its example only changes code inside the body, so its output is right.

## Whole run

- Files changed: `sdd/changes/2026-12/label-colon-spacing.md`, `sdd/changes/2026-12/ref-type-tuple-spacing.md`, and this handover. No requirement IDs, `Uses` rows, or code owners changed, so the architecture tests were not run.
- Fixtures are under `/tmp/sa07/`, outside the repository.
