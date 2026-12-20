Role: spec author
Commit: cb07ed6a
Verdict: spec written

Repair round 1, auditor finding #1, on the maintainer's answer R1 A (`00-lead.md`, *Maintainer answers*).

## Changed requirements
- FMT-BLANK-022 — Two fields of one group are not separated by a blank line — clarified: the requirement reads the member list after the structural phase's split (FMT-STRUCT-021); a comment in front of a split declaration stays in front of its first field only (FMT-STRUCT-022), so the gap behind the last split field is read as between two fields without a comment — removed when the next declaration is of the same group with no comment, kept by FMT-BLANK-021 when it is of another group or another member; a declaration left unsplit by its documentation comment (FMT-STRUCT-030) keeps the author's blank line behind it. `Why:` names the maintainer's decision. New example with both sides (same group: blank line removed; `static` field behind: kept). `Uses` row gains FMT-STRUCT-022 and FMT-STRUCT-030.
- Change doc `sdd/changes/2026-12/blank-lines-members-types.md`: *Visible output changes* → *Fields and field-like events* gains the input with main's output as Before (blank line kept) and the run's output as After (removed), plus the other-group side (unchanged); *Decisions* → *Which cases follow from it* gains the R1 bullet; *Alternatives considered* gains the rejected reading B.

## Examples for the tests
FMT-BLANK-022 (the new split-declaration example, both sides). FMT-STRUCT-030's existing example already shows the same output and agrees.

## Examples checked
- FMT-BLANK-022 split example, same group (`/tmp/sa20/in/r1.cs`) and other group (`r1b.cs`): `scripts/format.sh` on the branch, twice — output matches the example (only the missing final newline of the run copy differs), second run formats 0 files; `scripts/compile-fixture.sh` on inputs and outputs — all compile.
- Change doc Before: `scripts/format.sh` from a worktree of main (a315c7b8) on the same inputs — `r1.cs` keeps the blank line behind `public int Y;`, `r1b.cs` as in the After; matches the Before blocks.
- `scripts/test.sh --project architecture`: 331 passed (after adding FMT-STRUCT-022 and FMT-STRUCT-030 to the `Uses` row).

## Output questions
_None._

## Internal choices
- The rule is stated by its cause (the blank-line phase reads the declarations after the split; the comment stays on the first field) rather than as a split-declaration exception; alternative: a separate sentence listing comment kinds, rejected as a list of cells.
- RH7101's code fix (`apply-fix.sh RH7101` on `r1.cs`) splits the declaration and keeps the blank line behind it, as on main: the fix formats the declaration, not the gap behind it, so it is not a changed code-fix result and is not listed under *Code fixes that format a whole node*; formatting the document then removes it per FMT-BLANK-022.

## Follow-up candidates
_None_ (the maintainer's idea of separating groups by accessibility is already F5 in `00-lead.md`).
