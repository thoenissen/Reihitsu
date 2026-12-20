# The RH5107 and RH5109 specs restate the kept-part fallback with only its column trigger

| | |
|---|---|
| Kind | cleanup |
| Component | RH5107 and RH5109 code fixes (FMT-PIPE-035) |

## Input

- `sdd/specs/analyzer/RH5107.md`, RH5107-002: "A parameter whose later lines would start left of the indentation of the line on which the opening parenthesis stands is laid out as the formatter lays it out with the list (FMT-PIPE-035, *A part that cannot keep its lines*); a later line that would start exactly in that column keeps its code."
- `sdd/specs/analyzer/RH5109.md`: the same sentence.

Both restate FMT-PIPE-035's fallback and name only the column trigger, not the second trigger (*Joins inside a part*, case 3). RH3005 and RH5404-003 refer to FMT-PIPE-035 instead of restating it: "An operand that FMT-PIPE-035 (*A part that cannot keep its lines*) does not let keep its code MUST be laid out as formatting the document lays it out".

## Output today

No wrong output is known. Whether join case 3 can occur inside a parameter of these fixes was not probed; the two statements were checked by reading them against FMT-PIPE-035. For RH5404, the same kind of restatement had already drifted from the code before it was replaced by a reference.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-17 | rh5404-nested-semicolon | #2322 |
