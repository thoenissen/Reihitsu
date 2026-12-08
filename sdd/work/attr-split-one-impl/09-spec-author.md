Role: spec author
Commit: 582c841
Verdict: spec written

Repair round 1, worklist: decision 9 in `00-lead.md` (finding #1 of `08-auditor.md`). The prompt named the decision (withhold the split fix when the reported list holds a syntax error); that is the lead's decision under decision 9, not a hoped-for verdict, and I checked the boundary against the code before writing it (below).

## Changed requirements

- SHARED-ATTR-025 — A syntax error inside the list withholds the split fix — added (new ID, ledger updated). Boundary by cause: a syntax error between the list's `[` and its `]`, both included — a token the parser inserted as missing (the `]`, an attribute name), a token it skipped there, or any other syntax error on a token, node, or trivia of the list, also inside an attribute's argument list. A syntax error outside the list (the declaration's parameter list or body, anywhere else in the file) does not withhold it. The diagnostic is still reported.
- SHARED-ATTR-017 — clarified: its list of exceptions now names SHARED-ATTR-025 next to SHARED-ATTR-022 and SHARED-ATTR-023.
- `shared/attribute-targets.md` `Uses` row: added FMT-PIPE-005, SHARED-FIX-003, SHARED-FIX-011 (referenced in the new `Why:`).
- The 14 split-mode rule specs (RH5502, RH5504, RH5506, RH5508, RH5510, RH5512, RH5514, RH5516, RH5518, RH5520, RH5522, RH5526, RH5528, RH5531): the withholding sentence and the `Uses` row now name SHARED-ATTR-025 with SHARED-ATTR-019/022/023.
- No rule page changed: a withheld fix for a rare input class (`sdd/policy.md`, *Code-fix coverage*; `general-notes.md` covers it). No change doc (bug-fix lane, no visible output change in the normal case).

## Examples for the tests

SHARED-ATTR-025, three blocks (all RH5514):
1. Missing `]` with the declaration on the list's line (`[A, B void M()`) and on the next line (`[A, B` ⏎ `void N()`): reported, no fix. The diagnostic span ends at the missing `]`, behind the whitespace/line break after `B` (the markup shows it).
2. `[A,, B]`, `[A(1 +), B]`, `[A, B ) ]`: reported, no fix.
3. Counter-side: `[A, B]` on `void M(int)` (syntax error in the parameter list, outside the list): fix offered, `[A]` / `[B]`.

`scripts/test.sh --project architecture` fails only on `EveryRequirementOfAnEnforcedSpecIsCovered`: SHARED-ATTR-025 is uncovered until the test implementer's reproduction test carries `[Requirement("SHARED-ATTR-025")]`. All 281 other architecture tests pass, including the `Uses` and ledger checks.

## Examples checked

`scripts/apply-fix.sh` refuses a fixture that does not parse (`parse-error`), so every example of this requirement was run through a throw-away probe outside the repository (`/tmp/probe1555`, an AdhocWorkspace that runs the RH5514 analyzer and code fix of the working tree, head `582c841` production code) and through `scripts/compile-fixture.sh` (fixtures in `/tmp/spec1555`, with `AAttribute`/`BAttribute` declarations appended):
- Block 1: both lists reported (span as marked); compile-fixture shows exactly the two CS1003 `]` expected. Today the fix is offered and writes `[Bvoid M()` and `[B    void N()` — the defect the requirement withholds.
- Block 2: all three lists reported; compile-fixture shows exactly CS1001, CS1525, CS1003 (`,` expected). Today the fix is offered and writes `[]` for `[A,, B]`, drops the skipped `)` for `[A, B ) ]`, and writes `[A(1 +)]` / `[B]` for the argument-list error.
- Block 3: reported, fix offered, output `[A]` / `[B]` as in the example; compile-fixture shows only CS1001 (the parameter list), on input and output. The same holds for an error in the method body (`int x = ;`), probed, not in the spec.
- Also probed: a skipped `)` in front of the list on its line (`void K() { } ) [A, B]`) attaches outside the list (`[`'s leading trivia is empty, `ContainsDiagnostics` of the list is false), so the fix stays offered; `[A, B] ) void M()` is not reported. These are the outside-the-brackets side of the boundary and are not in the spec.

## Output questions

_None._ Withholding a fix for a rare input class puts nothing in question (decision 9).

## Internal choices

- A new requirement SHARED-ATTR-025, appended after SHARED-ATTR-024 to keep ID order, linked from SHARED-ATTR-017's exception sentence and from each rule spec's withholding sentence, rather than a third bullet in SHARED-ATTR-023 (whose cases are line breaks, a different cause). Alternative: the bullet in SHARED-ATTR-023.
- The boundary is the list from `[` through `]`, including an error inside an attribute's argument list (`[A(1 +), B]`), where today's fix writes no new error; the lead's decision 9 names "a diagnostic inside the list", and one cause-based check is cheaper and clearer than separating harmless errors from harmful ones. Alternative: only missing and skipped tokens, which would keep the fix for `[A(1 +), B]`.

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
