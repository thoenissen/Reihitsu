Role: spec author
Commit: 94458bf
Verdict: text written

Repair round 3: `00-lead.md`, row 28. The validator (`26-validator.md`) reported that `PhaseOwnershipDocumentationTests.EveryGuardNameInOwnershipMapResolves` fails. The cause is my edit in c8ea3aa: it wrote `` `ref` `` and `` `scoped` `` in backticks in the guard column of the `PrecheckPhase` row. A backticked span that has the shape of a name must resolve to a declaration or a `SyntaxKind` member, and these two keywords resolve to neither. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

_None._ The one edit is in the `PrecheckPhase` row of `sdd/formatter-architecture.md`, the seventeenth shape. It now ends "…, the name of an explicit interface specifier, or a ref or scoped type wherever it stands (FMT-UNSUP-024)". I dropped the backticks around the two keywords. The column already writes keywords unquoted, for example "behind the delegate, event, implicit, explicit, operator, or checked keyword", so the row now follows that style. What the row states is unchanged.

## Examples for the tests

_None._

## Examples checked

_None._ No example was touched. `scripts/test.sh --project architecture` passed: 302 tests, 0 failed, 0 skipped. That includes `EveryGuardNameInOwnershipMapResolves`.

## Output questions

_None._

## Internal choices

- I chose unquoted keywords to match the column's existing style. The alternative was to keep the backticks and use the `SyntaxKind` names (`RefType`, `ScopedType`). I rejected it because it would name syntax kinds where the spec's own phrase names keywords.

## Follow-up candidates

_None._
