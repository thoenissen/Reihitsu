Role: spec author
Commit: 300bb00
Verdict: spec written

Amendment after the skeptic (`02-skeptic.md`), on decisions 2, 4, and 6 of `00-lead.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond those recorded decisions.

## Changed requirements

- RH7501-004 — The fix moves the `break` behind the block — changed:
  - Decision 6, blank-line definition: the lines in front of the `break` are now stated on the `break`'s leading trivia. A comment that starts on the line of the token in front belongs to that token and stays, also when it spans several lines. A blank line is "a line that holds only whitespace, outside a comment, as SHARED-FIX-007 defines it", so an empty line inside a multi-line comment is not a blank line.
  - Decision 6, `Why:`: the SHARED-FIX-003 citation now reads "SHARED-FIX-003 ties a comment to the code below it only when no blank line separates them, so the `break` does not take along a comment that a blank line separates from it". The change doc's *Why* uses the same wording.
  - Decision 2: the normative sentence already required the `break` to be indented with the whitespace in front of `}`, but it did not name the `///` case. It now says "whatever comment stands on the line above it, a `///` documentation comment included". It also states that each line of a moving comment starts with that whitespace, which is today's behavior and is shown by the existing `case 1` example. New example: `case 1` (blank, `/// leave the section`, `break;`) and `case 2` (`/// leave the section`, `break;` with no blank line, which is the skeptic's cell 9 defect).
  - Decision 4: a third condition for offering the fix. No comment that moves with the `break` may span several lines. That covers a comment on the moving lines, on the `break`'s line, or inside the `break` statement. A comment spans several lines when a line break lies inside it. The line break that ends a `///` comment does not count, so one `///` line is a one-line comment and two or more `///` lines in a row are one comment that spans several lines. A multi-line comment that stays in the block does not withhold the fix. The `Why:` gives the reason. There is a new positive example (`case 3`: a `/* */` of two lines above a blank line stays whole in the block) and a new negative example (a multi-line `/* */` above the `break`, two `///` lines, and a multi-line comment behind `break;`). "When the first or the second condition does not hold" now reads "When one of these conditions does not hold".
- `Uses` gains SHARED-FIX-007, because RH7501-004 now references it.
- Change doc `sdd/changes/2026-12/rh7501-blank-before-break.md`:
  - `Status: Accepted`.
  - *Why* reworded (decision 6).
  - *What* no longer claims that the withholding conditions are unchanged. It lists the two neighbouring changes.
  - *Visible output changes* gains a before and after for the `///` alignment and for the withheld multi-line comment.
  - New decision section "A comment that spans several lines withholds the fix only when it moves", plus the blank-line definition under "The cut lies at the last blank line".
  - New rejected alternative: re-indenting every line of a moving multi-line comment.
- Rule page `documentation/rules/RH7501.md` is unchanged. A withheld fix in a corner case and the `///` alignment do not change the normal case (role file, Job 4). Decision 3 keeps its sentence.

## Examples for the tests

RH7501-004: the new `///` / multi-line-comment example (`case 1`–`3`) and the new negative example (three cases). The examples from 8e0099b still stand. The `///` cases need the test helper's `DocumentationMode.Parse`, which is the default (`02-skeptic.md`, cell 9).

## Examples checked

- RH7501-004, new positive example. I ran `scripts/apply-fix.sh RH7501 /tmp/sa3/ex/in` and got `fixed` under LF and CRLF. Today's output differs from the example only where this change applies:
  - `case 1`: the blank line moves, and `break` stays in column 20.
  - `case 2`: `break` stays in column 20.
  - `case 3`: the comment and the blank line move.

  `scripts/compile-fixture.sh /tmp/sa3/ex` compiles the input and the expected output.
- RH7501-004, new negative example. `scripts/apply-fix.sh --diagnostics-only RH7501 /tmp/sa3/ex/neg` reports 3 diagnostics, one per case, under LF and CRLF. Today the fix is offered on all three. The withholding is not built yet. The example compiles.
- Change doc, the two new *Before* blocks. `scripts/apply-fix.sh RH7501 /tmp/sa3/cd/in` reproduces both exactly (`fixed`, LF and CRLF). Both inputs compile.
- `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._ Decisions 2 and 4 are recorded in `00-lead.md` as putting no visible output in question.

## Internal choices

- **Two or more `///` lines in a row count as one comment that spans several lines, so the fix is withheld for them when they would move.**
  - Today, the second `///` line keeps its column while the first moves (`/tmp/sa3/in/doc.cs` `case 2`). This is the same defect as the multi-line `/* */` of decision 4: Roslyn keeps the whitespace in front of the later `///` markers inside the structured trivia.
  - Alternative: re-indent each `///` line on its own marker, as SHARED-FIX-007 does for moved code. That needs a rewrite of the structured trivia, for a rare input.
  - I recommend withholding. It is the same trivia-level check as decision 4, and the lead can switch to the alternative.
- **A comment inside the `break` statement (`break /* … */;`) is counted among the comments that move.** A multi-line one withholds the fix too. This case is rare and follows from the same reason.
- **A multi-line comment in the trailing trivia of the token in front stays with that token and does not withhold.** This is today's behavior, and the skeptic's wording point asks for exactly this.

## Follow-up candidates

_None._ The multi-line comment candidate of `02-skeptic.md` is settled in this run by decision 4.
