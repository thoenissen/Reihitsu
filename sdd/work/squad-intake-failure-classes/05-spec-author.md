Role: spec author
Commit: 36a58ee (statements derived from); repair committed in 10722f7
Verdict: change doc written

This is repair round 1 for both findings in `04-spec-checker.md`, routed by `00-lead.md` decision 17. Nothing else changed. `scripts/test.sh --project architecture`: 282 passed, 0 failed. The routing message carried no intended fix beyond the findings themselves.

## thoenissen/Reihitsu#2157

### Changed requirements
None — process change.
- Finding 1: the change doc's *What* gains a bullet, **Adjacent fix in `sdd/asking-the-maintainer.md`**. It states the old and the new meaning of that file's last sentence (decision 6). `Status: Accepted` is kept, and the doc names no run note.
- Finding 2: `sdd/README.md` *Open questions*. "as that section defines it" now reads "as `squad/maintainer.md` (*What reaches the maintainer*) defines it".

### Examples for the tests
None.

### Examples checked
None — no C# example.

### Output questions
_None._

### Internal choices
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2158

### Changed requirements
None.

### Examples for the tests
None.

### Examples checked
None.

### Output questions
_None._

### Internal choices
_None._

### Follow-up candidates
_None._

## Whole run

- Repair commit: 10722f7, which changes 2 files.
- Architecture tests pass (282/282).
- Output questions: _None._ Follow-up candidates: _None._
