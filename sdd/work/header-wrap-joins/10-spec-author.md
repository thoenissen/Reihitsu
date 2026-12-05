Role: spec author
Commit: 81d5776
Verdict: spec written

Follow-up stage for the auditor's finding #1 (`09-auditor.md`, both issues) under lead decision 9. The prompt carried the intended repair, which is lead decision 9 itself; I checked it against the finding and agree with it, so the change follows it.

## Changed requirements
FMT-BREAK-031 — A join writes the minimal separator, and the phase writes no other space — clarified: the sentence "This holds for every join of the phase: …" now also names the joins of FMT-BREAK-037 (a constraint clause's `where` keyword and its type parameter, its type parameter and its colon, two tokens of one of its constraints, and the colon and the first constraint of a wrapped clause), FMT-BREAK-042 (a base list's colon and its first base type), and FMT-BREAK-055 (a constructor initializer's colon and its `this` or `base` keyword). The normative first sentence already covered them; no behavior changes.

## Examples for the tests
_None._ No example was added or changed; the existing tests pin the joins (`VerbatimTypeParameterAndAllowsRefStructConstraintJoinTheWhereLine` already rests on FMT-BREAK-031 for the `where` join).

## Examples checked
_None changed._ `scripts/test.sh --project architecture`: 282 passed (the edit adds requirement-ID references).

## Output questions
_None._

## Internal choices
- Extended FMT-BREAK-031's list (the finding's first suggestion) rather than adding "the join writes the minimal separator (FMT-BREAK-031)" to FMT-BREAK-037 and FMT-BREAK-055; the list is the one place that reads as exhaustive, and fixing it also covers FMT-BREAK-042, which the list omitted before the run.

## Follow-up candidates
_None._
