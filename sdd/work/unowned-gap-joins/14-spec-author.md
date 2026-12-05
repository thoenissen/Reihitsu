Role: spec author
Commit: 986ce0b
Verdict: spec written

Repair round 1, spec text only: findings 1 and 2 of `13-spec-checker.md` and its observation (decision 15 of `00-lead.md`). My prompt carried no intended fix, suspected cause, or hoped-for verdict. No tests, code, or rule page touched.

- Finding 1: `ForEachInSpacingRule` (exists, `internal sealed class ForEachInSpacingRule : ISpacingRule`) added to the `Code owners` row of `sdd/specs/formatter/horizontal-spacing.md` and to the FMT-SPACE row of `sdd/specs/README.md`, after `FunctionPointerCallingConventionSpacingRule`, matching the rule-type position in both lists.
- Finding 2: the change doc's `Affected requirements` now also names FMT-UNSUP-011, SHARED-USING-004, and RH5419-004 as clarified, and FMT-PIPE-013, SHARED-BODY-003, and SHARED-USING-009 as examples only. SHARED-GETONLY-003 moves from "(example)" to "(clarified)": its normative text changed too (the sentence pointing to FMT-UNSUP-017 and SHARED-GETONLY-006). The trailing "(examples only)" group is now unambiguous (FMT-INDENT-035, FMT-SPACE-001, FMT-DOC-003, FMT-PIPE-013, SHARED-BODY-003, SHARED-USING-009). FMT-SPACE-028 is not added: the only diff hunk located under it is the insertion of FMT-SPACE-029 behind it; its own text is unchanged. Note on the checker's description of FMT-UNSUP-011: the "in front of the `;` or behind it" sentence that now points to FMT-UNSUP-017 belongs to FMT-UNSUP-012 (already listed); FMT-UNSUP-011's change is the pointer for a relational pattern's operator in its first bullet and its example (`n is > 1 /* c4 */ or 3`), a clarification.
- Observation: new `Decisions` entry *A getter block's `return` with a comment in front of its `;` (follows from 9A)*, placed before the entry for answer 15. It states that RH3209/RH3210 still report `public int B { get { return _value /* d */; } }` and no longer offer the fix, because the gap in front of a statement's `;` is one of the gaps 9A declares unsupported and unchanged SHARED-GETONLY-006 withholds the fix for a getter as written that holds a refused shape; and why 13A' does not reach it (it covers an expression body's `;`, the fix's output, not the getter's statement `;`).

## Changed requirements
None. Spec metadata (code owners) and change-doc text only.

## Examples for the tests
None; no example added or changed.

## Examples checked
No example added or changed. `scripts/test.sh --project architecture`: Passed 282, Failed 0.

## Output questions
_None._

## Internal choices
- Owner position: `ForEachInSpacingRule` after the last spacing rule type, before `TrailingWhitespaceWriter`; alternative was appending at the end of the list.
- FMT-SPACE-028 left out of `Affected requirements` (unchanged text); alternative was listing it as "examples only", which would misstate the diff.

## Follow-up candidates
_None._
