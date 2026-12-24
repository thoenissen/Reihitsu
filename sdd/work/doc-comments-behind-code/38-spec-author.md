Role: spec author
Commit: 04c0e07 (the code the statements describe)
Verdict: spec written

Decision 31. The three issues share the statements, so there is one section.

## Changed requirements

- `FMT-PIPE-021` — clarified: its exception is stated by its cause, a phase removed what the source had between the two `///` comments, a blank line or a token, or FMT-USING-010 writes no blank line behind `{`. The restriction to "one gap" is gone. The last sentence now excludes only comments the reorder joins; before, it excluded every pair in front of the same directive, which contradicted the header with a blank line
- `FMT-USING-010` — clarified: one sentence, a header whose blank line the reorder keeps stays a comment of its own, also when the blank-line phase removes that line
- `FMT-DOC-003` — checked, unchanged: it reads the run on the source and names a removed blank line, so it agrees for the header

The change doc and `sdd/formatter-architecture.md` repeat the exception and are adapted in one phrase each.

## Examples for the tests

No new example. The inputs are items 1 and 2 of *Disputed tests or scope* in `37-implementer.md`: the comparison helper has to accept two comments for both.

## Examples checked

No example changed, and nothing was built or run. The behavior is taken from `37-implementer.md`. No requirement-ID was added to a file that did not already use it.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._ The split XML element is in `00-lead.md` already.
