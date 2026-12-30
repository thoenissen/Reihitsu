Role: spec author
Commit: f7268d7
Verdict: spec written

Repair round 1, decision 9.

## Changed requirements

- FMT-STRUCT-026 — The phase writes only the separators its text needs — clarified: the sentence below the nested-`if` example holds with `#if DEBUG` behind it only in a build that defines `DEBUG`. In a build that does not, the outer body stays unbraced (FMT-STRUCT-003), and a line break stands between the inner inserted `}` and `#if DEBUG`.

No other sentence or example needed a correction. I searched `sdd/specs/` with a script for every C# block with a conditional group and an unbraced body or nested statements, and for every sentence that names a body, a brace, and a directive or disabled text, and read the hits that the two new conditions could reach. The other examples outside FMT-STRUCT-003 that brace a body next to a group stay right:

- FMT-STRUCT-026, the example with `// leading`: the body in front of `#if DEBUG` is `Foo();`, which ends in neither an `if` nor a `try`.
- The RH5406 examples in `shared/code-fixes.md` and `shared/statement-braces.md`: the disabled text inside the body holds neither a `;` nor a `}`.
- `line-breaks-statements.md`, FMT-BREAK-073 and FMT-BREAK-074: they already refer to FMT-STRUCT-003 for the unbraced bodies.

No requirement ID was added or removed; FMT-STRUCT-003 is in the same spec, so no `Uses` row changes.

## Examples for the tests

FMT-STRUCT-026: both builds of the nested-`if` example are already covered in `StructuralTransformSeparatorTests` (`16-test-implementer.md`).

## Examples checked

No code block changed. No command was run, as an implementer builds in the same tree; `scripts/test.sh --project architecture` is left to the spec checker.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
