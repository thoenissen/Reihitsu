Role: spec author
Commit: 3d7b889
Verdict: change doc written

Repair round 1. Findings 1 and 2 of `12-spec-checker.md` hold and are repaired in `sdd/changes/2026-12/rh7303-regions-inside-elements.md`. The comparison with the implementation found two more missing changes (23, 24). No spec, rule page, test, or code changed.

## Changed requirements

_None._ Change doc only:

- *Visible output changes* 22 — RH7310 fix and its comment check (finding 1), and the *What* bullet that was wrong.
- *Visible output changes* 23 — Fix All of RH7303 and RH7310 left blank lines on `main`, between members and inside bodies too, not only at the end of the file. New find; SHARED-FIX-002, unchanged, decides it.
- *Visible output changes* 24 — the rule page of RH7303. New find; a rule page is a visible surface.
- *Visible output changes* 19 — one sentence: which lines below the `#endregion` count like code.
- *Decisions*, last section — why 18, 19, and 21 to 24 were not asked, stated as such and not as a maintainer decision (finding 2). The enum comma (decision 9) is recorded next to the answer it follows.

The changed expected values of existing tests (RH7303 class: the parameter list, the region that ends directly behind its method) are changes 1 and 2. No other existing expected value changed.

## Examples for the tests

Change 23: no test on the branch pins Fix All for two regions inside a type or a method body. `FixAllRemovesTwoEmptyRegionsAtTheEndOfTheFileInOneApplication` pins the end of the file only. The inputs below would pin it.

## Examples checked

- Change 22, both inputs and the form over two lines: `scripts/apply-fix.sh RH7310` on origin/main (6ff1143) and on the branch, LF and CRLF. `main`: fix, no fix, fix. Branch: no fix, fix, no fix. All compile.
- Change 23: a throwaway test with one Fix All iteration, 15 inputs, in worktrees of origin/main and of the branch (both removed). Branch: 15 passed. `main` left a blank line for RH7310 at the end of a body (three forms) and with the two regions directly below each other between members and behind an opening brace; for RH7303 with nested regions (both directly below each other and spaced, around the whole body; directly below each other between statements) and with two regions directly behind each other. The single fixes give the result shown on both (`scripts/apply-fix.sh RH7310`). Both examples compile.
- Change 19, a `#region` and a `#pragma` below the `#endregion`: `main` offers the fix, the branch withholds it.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._

## Internal choices

- **The rule page is listed as following answers 1A and 3A of batch 1.** `00-lead.md` shows no question that quoted its text. Alternative: show the maintainer the text. The page states only what these answers decide, plus one sentence of reason.
- **`Status` stays `Accepted`**, as decision 22 did for change 21: 22 to 24 are decided by unchanged requirements or answers. The lead confirms it.

## Follow-up candidates

_None._

The prompt carried no intended fix and no hoped-for verdict.
