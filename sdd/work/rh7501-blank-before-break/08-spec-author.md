Role: spec author
Commit: 61955d7
Verdict: change doc written

Repair round 1, finding 1 of `07-spec-checker.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the finding.

## Changed requirements

None. Only `sdd/changes/2026-12/rh7501-blank-before-break.md`, section `## Decisions`, changes:

- New decision "The fix removes the blank lines in front of the moved `break`": the maintainer's answer Q1 = A.
- New decision "A comment moves with the `break` only when no blank line separates them": the maintainer's answer Q2 = A, with its `// first` / `// second` case.
- New decision "A `break` behind a `///` comment lines up with the closing brace": lead decision 2. It is recorded as decided without asking, because unchanged RH7501-004 already required the column.
- Section "A comment that spans several lines withholds the fix only when it moves" is extended:
  - It is marked as decided without asking (lead decision 4, rare input class).
  - It now records lead decision 7: the comments that move include `break /* … */;`; consecutive `///` lines count as one multi-line comment, in every documentation mode (decision 8); a multi-line comment that starts on the line of the token in front stays with that token and does not withhold the fix.

No spec, requirement ID, rule page, or `Uses` row changed.

## Examples for the tests

Unchanged: RH7501-004.

## Examples checked

No example was added or changed. `scripts/test.sh --project architecture`: 282 passed.

## Output questions

_None._ Every entry records an answer already given, or a lead decision that `00-lead.md` lists as putting no visible output in question.

## Internal choices

- I recorded the lead decisions in the change doc without referencing `00-lead.md`, which is deleted before publishing. Each one states its reason instead.

## Follow-up candidates

_None._
