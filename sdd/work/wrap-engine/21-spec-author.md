Role: spec author
Commit: the commit that adds this file (parent 984a22d)
Verdict: text written

Text cleanup after the passing audit: findings 3 and 4 of 18-auditor.md, one sentence each.

## Changed requirements
_None._ Changed text:
- `AGENTS.md`, *Workflow expectations* (finding 3): the formatter "wraps lines over 150 characters in each file you touch", as the auditor suggested.
- `sdd/changes/2026-12/wrap-by-width.md`, *The cost of a wrap*, second bullet (finding 4): the auditor's bound, "at most one repetition for each that has to break", stated for lists and chains on a line without an `orderby` clause. The suggested text, for every kind of break point, is untrue: `var a = from x in Find("repository", "module") orderby x.Length, x.Trim(), x.Normalize() select x;` with the maximum 40 has two break points and takes three repetitions (`scripts/trace.sh`), because the clause breaks, is joined again when the list in front of it breaks, and breaks again.

## Examples for the tests
_None._

## Examples checked
- The shape of finding 4 (three lists side by side inside a fourth, maximum 40): two repetitions for four lists (`scripts/trace.sh`), within the bound. The counts of the 12 lists are those of 18-auditor.md, not counted again.
- `TEXT-ONLY PROOF: PASS — base=742ed21 head=worktree — 5 changed file(s) (5 non-compiled, 0 C# comment/layout-only); xml-doc impact: none` (taken before this handover was written)
- Architecture tests: 331 passed, 0 failed. Tooling tests: 577 passed, 0 failed.

## Output questions
_None._

## Internal choices
- The third bullet of *The cost of a wrap* names only several `orderby` clauses, so no bullet states the cost of a list in front of one clause. It says nothing untrue and was not part of the task, so it stays. Alternative: extend it to that shape.

## Follow-up candidates
_None._
