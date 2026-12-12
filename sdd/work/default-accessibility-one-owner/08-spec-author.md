Role: spec author
Commit: 862592715353baae81fc55049d49b98b9614de7c
Verdict: spec written

Repair round 1, finding #2 of 06-auditor.md and decision 7 of 00-lead.md. A clarification in the bug-fix lane: the requirement now states the behavior `main` ships; no behavior changes, no change doc, no rule page change (RH4106/RH4111 pages describe the private group in general terms; nothing reported changes for the user). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the worklist the lead's decision 7 records.

## Changed requirements

- SHARED-CASING-004 — Accessibility groups of fields and properties — clarified (`sdd/specs/shared/casing.md`):
  - the lead sentence now says the group is decided by the modifiers and, when there is none, by the kind of type declaration that directly contains the member (it said "modifiers alone", which the no-modifier bullet already contradicted);
  - the no-modifier bullet names class, struct, record, record struct, union, and extension block for the private group, and interface for the public group;
  - "directly contains" is stated as the parent node, with both sides: a property of a class nested in an interface is private, a property of the interface itself is public (FC-002);
  - `Why:` gains the C# default (same wording as SHARED-ORDACC-002);
  - a new RH4111 example: record struct, union, extension block, class nested in an interface.

## Examples for the tests

- SHARED-CASING-004 (the new RH4111 example). The two untagged tests `RH4111PrivatePropertyCasingAnalyzerTests.PropertyWithoutAccessibilityModifierInUnionIsReportedAsPrivate` and `…InExtensionBlockIsReportedAsPrivate` now match it and take `[Requirement("SHARED-CASING-004")]` (and `RH4111-001`, like their siblings) — test implementer's step.

## Examples checked

- SHARED-CASING-004, new RH4111 example: `scripts/apply-fix.sh --diagnostics-only RH4111` reports exactly the four marked spans (record struct `count`, union `count`, extension `length`, nested `count`), LF and CRLF, none on `I.value` or the `public` members; `scripts/compile-fixture.sh --lang-version preview` — compiles (as 15.0).
- Existing examples of the requirement are unchanged.

## Output questions

_None._ The private default for these containers is the C# language default, ships on `main`, and is already stated by SHARED-DOC-002 and SHARED-ORDACC-002.

## Internal choices

- Example shows properties only (RH4111), not fields: a union and an extension block declare no instance fields, and the record-struct and nested-in-interface field cases follow from the same bullet. Alternative: a parallel RH4106 example for record struct and nested types — redundant.
- Did not run the architecture tests: no requirement ID, `Uses` row, or code owner was added or removed.

## Follow-up candidates

_None._
