Role: spec author
Commit: 9b3ab18
Verdict: spec written

## Changed requirements

- RH5306-001 — clarified, example only: the line `int ]` of the second example now has 16 spaces of indentation instead of 20, so the closing bracket stands in column 20 like the opening one (it stood in column 24). The normative text and the reported span are unchanged.

## Examples for the tests

_None._ The test implementer already uses a fixture whose brackets share a column.

## Examples checked

- RH5306-001, second example: bracket columns computed from the file without the markup, 20 and 20. Not run through the scripts, because another agent changes `src/` in the same tree; only whitespace changed.
- RH5305-001, list `c`: 18 and 18, correct, unchanged.
- Change doc, change 3: 18 and 18 before and after the fix, correct, unchanged. It does not contain the RH5306 example.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
