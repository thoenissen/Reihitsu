Role: spec author
Commit: 3830253
Verdict: spec written

This is the amendment after the skeptic. It carries out decision rows 5, 6, and 7 of `00-lead.md`. I read `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, `03-skeptic.md`, and the change doc. My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore. The change doc stays `Status: Draft`.

## Changed requirements

- **SHARED-BLANK-009 — clarified** (decision rows 5 and 6).
  - Statement: a deconstruction declaration behind a label (`L: var (b, c) = t;`) is a labeled statement. It MUST NOT count as a local declaration in either slot.
  - Why: `BlankLineSpacingPolicy` decides the rule once, from the statement itself rather than from its syntax kind. RH5029, RH5021, the blank-line phase (FMT-BLANK-002), and the line-break phase (FMT-BREAK-006) read that one decision. A label hides the statement it holds from every statement-kind rule.
  - New example: a labeled deconstruction, with today's output.
  - `Uses` gained FMT-BREAK-006.
- **FMT-BREAK-006 — clarified (example only).**
  - New example: a deconstruction declaration behind an empty statement, a deconstruction declaration behind a multi-line comment that starts on `a++;`'s line, and `M(…);` behind a multi-line comment that starts on a deconstruction declaration's line.
  - The requirement text is unchanged: its empty-statement clause and first exception already read FMT-BLANK-002.
  - `Uses` gained SHARED-BLANK-009.
- **RH5029-002 — clarified (wording).** "first token of the local declaration statement" now reads "first token of the local declaration (SHARED-BLANK-009)". A deconstruction declaration is an expression statement, so the old wording was inexact. No output changes.
- **Change doc** `sdd/changes/2026-12/deconstruction-local-declaration.md` (decision row 7):
  - `Affected requirements` gained FMT-BREAK-006 (example).
  - `What` gained a paragraph on the labeled deconstruction and one on the line-break phase.
  - `Visible output changes` gained the empty-statement and multi-line-comment input, with its output before and after for RH5029, RH5021, their fixes, and the formatter. It also gained the unchanged `var (d, e) = t; ;` case and the labeled deconstruction, which is unchanged.
  - `Decisions`: "One definition for all three rules" now names the one owner. "A labeled deconstruction is not a local declaration" was added.

The owner and `Uses` statements now match decision row 5:

- SHARED-BLANK-009's owner is `BlankLineSpacingPolicy`, which is already a code owner of `shared/blank-line-spacing.md`.
- RH5029 and RH5021 list SHARED-BLANK-009 under `Uses` (from 7174316).
- `formatter/blank-lines.md` lists it too (from 7174316).
- `formatter/line-breaks-statements.md` lists it now.

No new code owner was needed.

## Examples for the tests

New seeds:

- SHARED-BLANK-009: the labeled example. Pin it on both sides, so an implementation that unwraps labels fails. Pin it for the formatter and for both analyzers: RH5029 reports `var d` at (7,9), and RH5021 reports `M` at (8,9), as on `main`.
- FMT-BREAK-006: the deconstruction example. The analyzer side is in the change doc:
  - RH5029 reports `var (b, c)` at (6,11) and `var (d, e)` at (8,12);
  - RH5021 reports `a` at (7,9) and `M` at (10,12);
  - the fixes write what they write today for a local declaration statement in the same place.

Seeds from `02-spec-author.md` that still hold: SHARED-BLANK-009 (first example), RH5029-001, RH5021-001, RH5021-002, and FMT-BLANK-002.

**Existing tests whose expected values change.** I found them with a heuristic scan of `tests/` for deconstruction declarations next to a statement whose blank line the change decides (`/tmp/sa4-tools/scan.py`), and checked every hit by hand. The hits in real code are not fixtures, and they are multi-line false positives or existing blank lines that stay.

- `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/DeclarationTypeNameJoinTests.cs`, `DeclarationExpressionsInAnArgumentAndATupleJoinTheirDesignation`: the expected output gains a blank line between `N(out int x);` and `(int c, int d) = t;`. The skeptic named this one; no spec example shows it.
- Same file, `SpecExampleEveryDeclarationKindJoinsItsTypeAndName` (FMT-BREAK-056): the expected output loses the blank line between `var (a, b) = t;` and `var q`, because the input has none. The spec example was already updated in 7174316.
- `tests/Reihitsu.Formatter.Test/Regression/Spacing/HorizontalSpacingRequirementTests.cs`, `ModifiersInFrontOfTypesAndRefExpressionsGetOneSpaceBehind` (FMT-SPACE-024): the expected output gains a blank line between `var (u, w) = s_t;` and `N(ref …)`. The spec example was already updated in 7174316.
- `tests/Reihitsu.Core.Test/BlankLineSpacingPolicyTests.cs`: 19 calls of `RequiresBlankLineForStatementKind` and `RequiresBlankLineBetweenStatements`. Their expected values do not change. Their calls change only if decision row 5 changes the policy's signature, for example by passing the previous statement instead of its `SyntaxKind`.
- Checked and unchanged:
  - `ArgumentListSpacingTests` (around line 366): an existing blank line between two declarations stays.
  - `UnsupportedAssignmentCommentTests` (around line 138): the precheck refuses the input, so it is unchanged.
  - The RH4115, RH4117, and RH4125 analyzer fixtures: other rules.

## Examples checked

The change is not built, so I checked the "after" outputs on a local-declaration analog: the same fixture with each deconstruction declaration replaced by a local declaration statement such as `var b = t;`. Today's formatter, analyzers, and fixes treat that statement the way the change will treat the deconstruction.

- **FMT-BREAK-006 example** (`/tmp/sa4/b6`, analog `/tmp/sa4/b6a`):
  - Today `scripts/format.sh` leaves the input unchanged, apart from the trailing newline.
  - The analog formats to exactly the example's output, with the statements substituted. A second pass leaves it unchanged.
  - Neither RH5029 nor RH5021 reports anything on the analog's output.
  - `scripts/apply-fix.sh RH5029` and `RH5021` on the analog report the positions listed above and fix them, under LF and CRLF, with 0 failures. The fixes break the line behind `;` and behind `*/` and insert the blank line.
  - Today both rules report nothing on the deconstruction input ("no-diagnostic").
  - Input and output compile (`scripts/compile-fixture.sh /tmp/sa4/ex`, 5 of 5 compiled).
- **Skeptic's T5 and T6 fixtures**:
  - `/tmp/sa4/t5` and `/tmp/sa4/t6` reproduce today's output exactly as `03-skeptic.md` states.
  - The analogs `/tmp/sa4/t5a` and `/tmp/sa4/t6a` give the after outputs the change doc states. They are idempotent.
  - The `var d = t; ;` analog stays `var d = t;;`, with no line break, which confirms that the `var (d, e) = t; ;` case is unchanged.
- **SHARED-BLANK-009 labeled example** (`/tmp/sa4/ex/lab`):
  - `scripts/format.sh`, run twice, gives the example's output. It is idempotent.
  - `apply-fix.sh --diagnostics-only`: RH5029 reports (7,9) `var d`, and RH5021 reports (8,9) `M`.
  - It compiles; the unused labels give only CS0164 warnings.
- **Claim that a label hides the statement it holds** (`/tmp/sa4/lab2`, `L: if …` and `K: return a;` behind `a++;`):
  - The formatter inserts no blank line in front of either.
  - RH5002 and RH5008 report nothing.
- **`scripts/test.sh --project architecture`**: 330 passed and 1 failed. The one failure is the expected "SHARED-BLANK-009: no test covers it", which the test implementer's tagged tests close. The `Uses`, ledger, and code-owner checks pass.

## Output questions

_None._ Each new visible change follows from requirements whose text did not change:

- The empty-statement and multi-line-comment cases follow from FMT-BREAK-006 and FMT-BLANK-002 together with SHARED-BLANK-009. Decision row 7 has them asked with the batch before the test implementer.
- The labeled case keeps `main`'s output (decision row 6).

One fact for the lead: a labeled local declaration statement does not compile (CS1023), so a labeled deconstruction is the only labeled statement that declares locals. Its output keeps `var d` separated from the declaration above it. Decision row 6 settles this; I did not reopen it.

## Internal choices

- **FMT-BREAK-006 gets an example, not a sentence of rule text.** Its requirement text already reads FMT-BLANK-002, so restating SHARED-BLANK-009 there would be a second statement of the rule. The alternative was no change to FMT-BREAK-006, which would leave the new cells without a requirement-tagged seed.
- **RH5029-002 wording fixed** as the skeptic proposed. The alternative was to keep "local declaration statement".
- **The repeated gloss stays.** RH5021-002 and FMT-BLANK-002 still each carry the gloss "a deconstructing assignment that holds no declaration is an assignment" next to their reference to SHARED-BLANK-009. The skeptic left this to the lead, and I did not change it. The alternative is to remove the gloss and keep only the reference.

## Follow-up candidates

_None._
