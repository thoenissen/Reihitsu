Role: spec author
Commit: 33a08dd
Verdict: change doc written

Records the maintainer's answers 3A, 4A, and 5A (batch 2, "as recommended", in `00-lead.md`) in the change doc `sdd/changes/2026-12/indexer-parameter-list-join.md` and sets it to `Status: Accepted`, as the lead accepts it. My prompt carried no intended fix, suspected cause, or hoped-for verdict. Nothing else changed.

## thoenissen/Reihitsu#1889

### Changed requirements

None. The spec already reflects every answer, so it is unchanged:

- 3A: FMT-BREAK-058 already judges a spanning parameter as the line-break phase leaves it, in one pass (04-spec-author, row 6).
- 4A: the RH5417 and RH5110 results follow from FMT-BREAK-058 because both fixes format through the formatter. Their specs show no wrapped indexer list (`rg "this\[" sdd/specs/analyzer` finds none in them), so no example goes stale.
- 5A: FMT-BREAK-058 already keeps a list with a comment, a directive, or disabled text as written. No shape is declared unsupported.

Change doc, *Decisions*:

- *A parameter that spans lines*: a new paragraph records 3A.
- New *Code fixes that format an indexer*: records 4A.
- New *A comment, a directive, or disabled text inside the list is not declared unsupported*: records 5A and says why the doc has no `Special cases` section.
- Header: `Status: Accepted`.

### Examples for the tests

Unchanged: FMT-BREAK-058 (four examples), plus the RH5417 and RH5110 results under *Visible output changes → Code fixes*.

### Examples checked

No new examples. The existing ones were checked in 02 and 04.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None new._

## thoenissen/Reihitsu#2123

Same as #1889: one change doc covers both issues.
