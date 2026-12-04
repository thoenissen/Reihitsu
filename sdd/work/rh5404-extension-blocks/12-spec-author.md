Role: spec author
Commit: df20919
Verdict: change doc written

Repair round 1, auditor finding 3 (`10-auditor.md`). The change doc keeps `Status: Accepted`; only the text of *Visible output changes* §8 changed. No spec, requirement, rule page, test, or code was touched.

Correction derived from `git show origin/main:documentation/rules/RH5404.md`: the old Description required the body not to be on one line, each brace on its own line, and each member of a non-enum type on its own line (enum members may share a line). §8 now states that before-state and that the brace and member claims are dropped, because under maintainer answer 1A an opening brace on the header line (`N`) and two members on one line between own-line braces (`M`) stay unreported. It also says the *How to fix it* section (which describes the fix result) and the example are unchanged. This adds no visible output change: the rule page was already changed as listed. It only corrects how the before-state is described.

## Changed requirements
_None._ (change doc text only: `sdd/changes/2026-12/rh5404-brace-line-and-trailing-semicolon.md`, §8)

## Examples for the tests
_None._

## Examples checked
_None._ §8 has no C# example.

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
