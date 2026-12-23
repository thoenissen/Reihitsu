Role: spec author
Commit: c1e7a05 (specs and change doc; code as in 8ed54d3)
Verdict: change doc written

Follow-up pass on the draft of 85a4fc1. Change doc: `sdd/changes/2026-12/documentation-rules-every-declaration.md`, now `Status: Accepted`; every visible output change it lists has an answer, and this pass raised no new output question.

## Changed requirements

Relative to 85a4fc1; the list of `02-spec-author.md` stands otherwise.

- SHARED-DOC-021 — The `value` of a setter is a parameter — changed: answer S1A (the position of `value` counts; the coverage exception is gone) and decision 10 (a `value` without an element is not reported)
- SHARED-DOC-015 — Parameter descriptions follow the order of the parameters — changed: decision 7 (`__arglist` has no name; its coverage sentence takes in the name `__arglist`, which is not an identifier)
- SHARED-DOC-020 — Documentation elements are checked on every declaration that can be documented — changed: decision 9 (merged extension blocks are checked one by one); its *Why* also names `<value>` as repeating the summary
- RH8101-001 — An undocumented parameter is reported — clarified: the `value` of an accessor is not a parameter there (SHARED-DOC-021, added to `Uses`); today's output
- RH8202-001 — A `<value>` element is reported — *Why* corrected: decision 11

Rule pages: RH8102 *Description* and RH8202 *Why is this a problem?* have the corrected texts of answer S2A; the other rows were already carried out in 85a4fc1. No resource text changes.

Change doc: section 1 (`__arglist`), section 7 (position of `value`), section 9 (the two texts), *What*, *Decisions* (S1A, S2A, and the cases of decisions 7 to 9 next to the answers they follow), *Alternatives considered*. Decision 8 changed no requirement; its cases are now recorded under *Decisions*.

## Examples for the tests

SHARED-DOC-015, SHARED-DOC-020, SHARED-DOC-021 (four examples, the last one for RH8101), RH8102-001, RH8103-001, RH8109-001, RH8110-001, RH8202-001, RH8202-003.

New in this pass: `__arglist` (SHARED-DOC-015), two merged extension blocks (SHARED-DOC-020), `value` in another position and an indexer without a description of `value` (SHARED-DOC-021).

`VerifyNoDiagnosticForParamElementOnUnion` (RH8102) and `VerifyNoDiagnosticForParamElementWithoutNameOnUnion` (RH8103) still pin the reversed union output; answer 3A decides their new values.

## Examples checked

All `csharp` blocks of SHARED-DOC-015, -020, -021, and of the change doc, markers stripped, one file each, outside the repository (33 blocks). The blocks of the rule specs did not change since `02-spec-author.md`.

- `scripts/compile-fixture.sh --lang-version preview`: 33 compiled, 0 with errors.
- `scripts/apply-fix.sh --diagnostics-only` for RH8101, RH8102, RH8103, RH8109, RH8110, and RH8202, LF and CRLF, on the code of today:
  - SHARED-DOC-021, position of `value`, and change doc 7: RH8102 on the `value` of `this[int index]`, on both elements of `this[long index]`, and on the `value` of `this[int x, int y]`; nothing on `Size`, `Width`, and `Height`. This is the *Before* column.
  - SHARED-DOC-021, indexer without a description of `value`: RH8101 does not report; matches the example.
  - SHARED-DOC-015 `__arglist`, change doc 1 `__arglist`, SHARED-DOC-020 merged extension blocks: not reported today.
- `dotnet build` with `GenerateDocumentationFile`: CS1572 on `__arglist` and on the element of each merged extension block. For the position example, CS1572 on `other` only: the compiler does not check order or repetition, so the other marks follow answer S1A and not the compiler.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed as expected until the tests exist: `EveryRequirementOfAnEnforcedSpecIsCovered` names SHARED-DOC-020 and SHARED-DOC-021.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 7 passed.

## Output questions

_None._

## Internal choices

- RH8101-001 references SHARED-DOC-021, because that requirement now also binds RH8101 (decision 10). Alternative: state it in SHARED-DOC-021 only and leave the spec of RH8101 as it was.
- The reason the change doc gave for not widening RH8104 and RH8111 ("most elements they would newly judge are already reported") is replaced by the scope reason, since `03-skeptic.md` shows two elements for which it does not hold. Alternative: keep it.

## Follow-up candidates

_None_ beyond the RH8104 candidate already in `00-lead.md`.
