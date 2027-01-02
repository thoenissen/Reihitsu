Role: spec author
Commit: 3ac6c9e (production code identical to base fdd8624)
Verdict: spec written

Follow-up on `03-spec-author.md`: the amendment of decision 5, and the acceptance of decision 4.

## Changed requirements

- RH8203-001 — `<inheritdoc>` on a declaration that inherits nothing is reported — clarified: the sentence that reports each part "whatever the other parts carry" now excepts a union that SHARED-DOC-019 leaves unjudged because of the documentation of any of its parts, in the words of RH8203-004. No output changes.

`sdd/changes/2027-01/rh8203-partial-types.md`: `Status: Accepted`; nothing else in it changed.

## Examples for the tests

As in `03-spec-author.md`; no example was added or changed.

## Examples checked

No example changed, so none was run again. `scripts/test.sh --project architecture`: 375 passed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None new._
