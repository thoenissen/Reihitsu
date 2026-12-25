Role: spec author
Commit: 6dbe61c
Verdict: change doc written

Change doc: `sdd/changes/2026-12/rh7501-comment-before-brace.md` (`Status: Draft`). Spec: `sdd/specs/analyzer/RH7501.md`. Written on answer 1 in `00-lead.md`: the fix is withheld for every comment in front of the block's closing brace on the brace's line; the diagnostic stays.

## Changed requirements

- RH7501-004 — The fix moves the `break` behind the block — changed. New condition: only whitespace stands in front of the block's closing brace on its line. It replaces the half-sentence that the brace is the first token on its line. The condition about comments that span several lines now says that a comment that stays in the block does not withhold the fix "under this condition". No ID was added; the ledger, the `Uses` row, and `sdd/specs/README.md` are unchanged.

## Examples for the tests

- RH7501-004, two new examples in front of "A `break` that shares its line with other code":
  - fix offered: a comment below the `break` that ends above the brace's line (`case 1` to `case 3`);
  - no fix offered, diagnostic reported: a comment in front of the brace on its line (`case 1` to `case 6`).
- The change doc's two inputs are the issue's inputs. Its two unchanged cases are the other side of the boundary.

## Examples checked

Fixtures outside the repository; `scripts/apply-fix.sh RH7501` under LF and CRLF, which agree, and `scripts/compile-fixture.sh`. "Today" is the code without the change.

- RH7501-004, fix offered: input and output compile; today's result equals the example's output exactly.
- RH7501-004, no fix offered: the input compiles; `--diagnostics-only` reports the six marked spans. The withheld fix is not built. Today, each section alone: `case 1`, `case 3`, `case 5` fixed; `case 2`, `case 4`, `case 6` invalid-result.
- Change doc, input 1: compiles; today's result equals *Before* and does not compile (CS1525, CS1002), as the doc says.
- Change doc, input 2: compiles; today's result equals *Before*, which compiles.
- Change doc, both unchanged cases: input and output compile; today's result equals the output shown.
- The `Why:` about RH5104: `scripts/apply-fix.sh RH5104` on each of the six withheld sections, then `scripts/apply-fix.sh RH7501` on its result: fixed for all six.
- Not run: the documentation modes other than the one the scripts parse with. The spec states the same outcome for each.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._ Both visible output changes in the change doc are covered by answer 1.

## Internal choices

- The condition is stated by its cause, the text between the start of the brace's line and the brace, not by comment kinds. Alternative: a list of comment forms, which can miss one.
- It is a condition of its own, separate from the one about the `break`'s line, because its reason differs. Alternative: extend the first condition.
- It stays in RH7501-004, which holds every condition of this fix. Alternative: a new requirement for this one condition.
- The rule page `documentation/rules/RH7501.md` is unchanged: a withheld fix in a corner case.

## Follow-up candidates

_None._
