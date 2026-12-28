Role: spec author
Commit: 4d1d5cc
Verdict: change doc written

Repair round 2, finding 5 of `40-auditor.md`. The prompt carried no suspected cause and no hoped-for verdict. The change doc stays `Accepted`.

## Changed requirements
_None._ SHARED-DOC-010 stays as it is.

Change doc:

- *What*, the neighbours for which nothing changes: the bullet on `<include>` elements that SHARED-DOC-010 does not cover now names only the prefix declared outside the element. The kept `*` is no longer listed there.
- Entry 2, below the table with `docs.xml`: for a kept `*` the output is not specified and can change, with the auditor's input as the example.

## Examples for the tests
_None._ The new example shows output that no requirement specifies, so no test pins it.

## Examples checked
- Entry 2, new example: not run or compiled by this role, because the task allows no build or test. The comment is the first input of finding 5, which the auditor ran on `main` (not reported) and on the branch (reported); the class below it is added here. That `**` in the element is not reported on either side is also the auditor's result.

## Output questions
_None._ The change is one report in a case that SHARED-DOC-010 leaves open on purpose. The auditor finds the report right, since a line start is no text. The lead can name it in the pull request.

## Internal choices
- The change stands in entry 2 and not only in *What*, because `Visible output changes` lists every visible change. Alternative: a sentence in *What* alone.

## Follow-up candidates
_None._
