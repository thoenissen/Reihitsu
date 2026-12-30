Role: spec checker
Commit: 39375a3b
Verdict: consistent

Repair round 1, the repair only. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings

_None._

## The findings of `09-spec-checker.md`

| # | State | Read in the rows and the text |
|---|---|---|
| 1 | closed | Every `;` in the six rows is a `for` header's, which FMT-BREAK-051 leaves to FMT-BREAK-041 and FMT-BREAK-099. The tags that stay fit: joins behind `;` (041), the header on one line (099), `var i` (056), a wrapped `i < 3` (017), the blank lines in front of `)` (BLANK-019). |
| 2 | closed | No line in the rows of the three parts, or in what their helpers add, ends in whitespace. |
| 3 | closed | The one row of the active region part has `»` only, and the helper for active directives adds no tab. |

## The tags that stay in `RH5601UseTabsCorrectlyFormatterTests`

- `FMT-CLEAN-011` on the end-of-line, inactive with a text, and file-based program parts: rows end a comment, a message, skipped text, or a token's text in a tab, which the requirement says the preparation phase keeps; the end-of-line part also has one behind a token, which the phase replaces.
- `FMT-CLEAN-011` on the two region parts: their rows end a region line in a tab that the phase replaces. The requirement states this exception ("The text of a region directive is none of these"), so the rows check that sentence. Not a finding.
- `RH5601-002` on the parts that keep it: each has an unreported tab, from a `→` in a row or, for the inactive region part, from the disabled line its helper adds.
- `FMT-TAB-003` on the active region part: the tabs behind `//` in the `#endregion` text are replaced, as the requirement states.

## Checked

1. ok: the repair removes five attributes in two test files; no change doc needed.
2. ok: no spec diff.
3. ok: no IDs added or changed.
4. ok: no spec header touched.
5. ok: no user documentation affected.
6. ok: no output question and no follow-up candidate is open.
7. ok: no spec diff. Architecture run not repeated; `10-test-implementer.md` reports 368 passed, 0 failed, for this tree.
8. ok: findings 1 to 3 of round 0 closed; no new mismatch.
9. ok: the only `sdd/work/` folder is `rh2010-own-tests`.
