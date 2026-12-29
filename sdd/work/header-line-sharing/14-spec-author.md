Role: spec author
Commit: 35192f3
Verdict: spec written

Repair round 1, finding 1 of `13-spec-checker.md`. Wording only: no output, code, or test changes. The suggested fix in the finding was read as a suggestion; the wording was derived from `TryGetFixableAttributeList` and `HasUnusableEnclosingScope`.

## thoenissen/Reihitsu#2252

Nothing to do.

## thoenissen/Reihitsu#2251

### Changed requirements

- SHARED-ATTR-008 — The separate-line fix breaks the line after the list — clarified:
  - second paragraph: limits only the indentation by scope levels, no longer the whole requirement, and points to SHARED-ATTR-009 for a list inside an initializer or anonymous object. It also names a list that no scope level encloses; read literally, the old sentence sent such a list, for example every list of the file outside a braced namespace, to SHARED-ATTR-021's withheld fix, which neither the code nor the examples of SHARED-ATTR-032 do.
  - third paragraph: names the code fix of a rule that requires the list on its own line, so a same-line rule such as RH5523 is not covered.

The change doc already lists SHARED-ATTR-008 as changed; it needs no edit.

### Examples for the tests

_None._ No example changed.

### Examples checked

_None._ No example changed.

## Whole run

`scripts/test.sh --project architecture` on the final text: 368 passed, 0 failed. It ran twice, because one phrase was clarified after the first run, which passed too.

## Output questions

_None._

## Internal choices

- The list that no scope level encloses is named in the sentence the finding is about, beyond what the finding asks. Alternative: leave the older inaccuracy in place.

## Follow-up candidates

_None._
