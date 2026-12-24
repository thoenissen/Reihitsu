Role: spec author
Commit: the merge commit of this handover (b2dd44e merged into the run's branch)
Verdict: spec written

The three issues share the merge, so there is one section.

## Changed requirements

_None._ The one conflict was the `Uses` row of `sdd/specs/formatter/line-breaks-lists-expressions.md`. It keeps the run's row (`FMT-DOC-003` and `FMT-DOC-014` added, `FMT-BLANK-012` and `FMT-PIPE-001` removed) and adds main's `SHARED-JOIN-004`; the file's text agrees with each of the five.

Main's spec and rule-page change was read against the run's texts; no contradiction found:

- Main does not change the formatter's output, so FMT-DOC-003, FMT-DOC-014, FMT-BREAK-011, FMT-BREAK-012, and FMT-BREAK-058 decide a comment in an indexer's list as before the merge.
- `SHARED-JOIN-004` says the formatter still moves the commas and brackets of a list a comment keeps on several lines, as for a method. That agrees with a documentation comment staying behind its comma (FMT-BREAK-012).
- `SHARED-JOIN-005` and RH5105-004 to RH5109-004 withhold the fix for a comment in the list, documentation comments included, so no fix places such a comment and entry 12 of the run's change doc still holds.

## Examples for the tests

No new example.

## Examples checked

_None._ No example changed; nothing was built or run, the cleaner does that next.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
