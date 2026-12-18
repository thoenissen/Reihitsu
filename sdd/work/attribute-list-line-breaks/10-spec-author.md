Role: spec author
Commit: 7a34fe2
Verdict: #1549: spec written; #2237: spec written

Repair round 1, worklist: finding 1 of `09-spec-checker.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the finding itself.

## thoenissen/Reihitsu#1549

### Changed requirements
_None._ Finding 1 is a rule-page finding; it is repaired under #2237, which owns the lambda exemption.

### Examples for the tests
_None new._

### Examples checked
_None:_ no example was added or changed.

### Output questions
_None._

### Internal choices
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2237

### Changed requirements
_None._ No spec text changed. Documentation repaired:
- `documentation/rules/RH5513.md` — the added sentence "Attributes of a lambda are not reported: ..." is removed. The page keeps only the change of the owner list: "operators, conversion operators, destructors, and local functions" (lambdas dropped).
- `documentation/rules/RH5514.md` — the added sentence "Attribute lists of a lambda are not reported: ..." is removed, likewise; the owner list without lambdas stays.
- `sdd/changes/2026-12/attribute-list-line-breaks.md`, *Visible output changes* item 6 — the sentence "Each now says that a lambda's attributes stay on the lambda's line." is removed, so the change doc describes the pages as they now are.

### Agreement check
- RH5513-001 and RH5514-001 name the reported owners (method, operator, conversion operator, destructor, local function) and exempt a lambda's own list (SHARED-ATTR-027). The pages now list the same owners and leave lambdas out, with no exception note, as `create-rule-doc` requires.
- Change doc item 6 now says only that the pages no longer list lambdas, which matches the diff of both pages against `origin/main`.
- No other file under `sdd/` or `documentation/` quotes the removed sentences (`grep`).

### Examples for the tests
_None new._

### Examples checked
_None:_ the pages' examples are unchanged.

### Output questions
_None._

### Internal choices
_None._

### Follow-up candidates
_None._

## Whole run
- Files changed: `documentation/rules/RH5513.md`, `documentation/rules/RH5514.md`, `sdd/changes/2026-12/attribute-list-line-breaks.md`, and this handover.
- No requirement ID, `Uses` row, or code owner changed, so the architecture tests were not rerun.
- Nothing from memory was used.
