Role: spec author
Commit: 969cec4
Verdict: change doc written

Finding 1 of 10-spec-checker.md is confirmed and repaired, in `sdd/changes/2026-12/attribute-list-in-front.md` only. `origin/main` was compared with the branch on 231 attribute fixtures under all twelve rules and on 1073 formatter fixtures (4 skipped for syntax errors), outside the repository.

## Changed requirements

_None._ Change doc only:

- Change 6 now states the cause: a list reported before gets the front line break wherever changes 1 to 5 report it for the code in front of it. New examples: directive, accessor, accessor list's brace, statement, `case` and `default` label, block's brace, file-scoped namespace head, top-level statement. It names what keeps its result: a list behind another member, a list of the file behind a directive, a list behind a `goto` label.
- Change 7: the lost fix for a list that spans lines with a comment on its first line left out a directive and a namespace head; now stated by its cause, with an example. Added: the documentation comment now moves with the list where the declaration is on its line.
- Change 9: added statements in top-level code (`; int j = 1;`, `; if`, `; return;`), which are newly split without a blank line; the doc's "was already split" held only for blocks and switch sections and now says so. Added: a documentation comment behind `;` stays on that line.
- Decisions 1, 2, and 3 point to the wider change 6.

## Examples for the tests

_None_ new; SHARED-ATTR-032, FMT-BREAK-006, and FMT-BREAK-007 already state these outputs.

## Examples checked

- Changes 6 and 7, new examples: `scripts/apply-fix.sh` RH5505, RH5513, RH5530 on `origin/main` and on the branch give the before and after outputs shown; the change 7 example gives `no-fix-offered` on the branch. The change 6 inputs compile with an attribute class added; the top-level one leaves only CS8805.
- Change 9, new example: `scripts/format.sh` on both sides gives the outputs shown; a second run over all formatter fixtures changes nothing. Only CS8805.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._ The added front-side outputs follow answers 1A, 2A, 3A, and 2A of the second batch; the top-level statements follow the formatter answer ("in top-level code", no blank line added); the lost fix is a withheld fix for a rare input class.

## Internal choices

- Change 6 shows one example per kind of code in front, not per rule. Alternative: one per rule; the outputs do not differ by rule.

## Follow-up candidates

_None._

