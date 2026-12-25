Role: spec author
Commit: 3d88cbc
Verdict: spec written

Amendment of the draft in `02-spec-author.md` for the skeptic's findings 1 to 3 (`03-skeptic.md`). The change doc `sdd/changes/2026-12/rh7501-comment-before-brace.md` is now `Status: Accepted`, on the lead's decision 1 in `00-lead.md`. No visible output differs from the draft.

A background note of unknown author that came with my prompt named an outcome for the fix. I did not use it; the outcome specified is maintainer answer 1 in `00-lead.md`.

## Changed requirements

- RH7501-004 — The fix moves the `break` behind the block — changed (wording of the draft):
  - Finding 1: the condition on the closing brace now says that the brace starts its line, as SHARED-BLANK-008 decides it. SHARED-BLANK-008 is added to the `Uses` row, and the change doc's *The text in front of the brace decides* refers to it too.
  - Finding 2: in the last condition, the documentation comment that stays in the block and the ordinary comment behind the brace do not withhold the fix "under this condition". The same words were added to the brace condition's sentence about a comment that ends above the brace's line.
  - Finding 3: the `Why:`, and *Why* in the change doc, now speak only of a comment that starts below the line on which the `break` statement ends, and say that this comment no longer withholds the fix, not that the fix is offered.

## Examples for the tests

Unchanged from `02-spec-author.md`: the two RH7501-004 examples in front of "A `break` that shares its line with other code", and the change doc's two inputs.

## Examples checked

No example changed, so none was run again as a spec example. The findings were re-derived on fixtures outside the repository: the change doc's class with the text below behind `a++;`. All compile (`scripts/compile-fixture.sh`); `scripts/apply-fix.sh RH7501`, LF and CRLF alike, on the code without the change (`⏎` is a line break):

| Text | RH7501 today | Finding |
|---|---|---|
| `break;⏎/** a */ }` | fixed | 2: the new condition withholds it |
| `break;⏎/* a */ } // b` | fixed | 2: the new condition withholds it |
| `break; /* a⏎ */ }` | no-fix-offered | 3 |
| `break; /* a⏎ */⏎}` | no-fix-offered | 3: the brace is on its own line, still no fix |
| `break⏎; /* a⏎ */⏎}` | no-fix-offered | 3: why the text names the line on which the statement ends |
| `break;⏎/* a */⏎} /** b */` | no-fix-offered | 3: another condition withholds it, so "the fix is offered" was too wide |
| `break;⏎/* a */⏎}` and `break;⏎/* a⏎ */⏎}` | fixed | 3: the comment below the `break` |

- `scripts/apply-fix.sh RH5104`: on both change doc inputs, the brace goes onto its own line below the comment; on `break; /* a⏎ */ }`, the comment goes above the `break`.
- Finding 1 was derived by reading SHARED-BLANK-008: only whitespace between the token and the last line break in front of it, and a line break inside a multi-line comment does not count. That is the draft's condition.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._

## Internal choices

- "Under this condition" was also added to the brace condition, which the skeptic did not name; it had the same unconditional reading. Alternative: leave it.
- The rule page `documentation/rules/RH7501.md` stays unchanged: a withheld fix in a corner case.

## Follow-up candidates

_None._
