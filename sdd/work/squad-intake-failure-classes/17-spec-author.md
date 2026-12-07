Role: spec author
Commit: 202c5a0
Verdict: change doc written

My prompt named decisions 31 and 32, audit finding #14 with its hint, and the implementer's handover 16 as the worklist. It carried no intended fix, suspected cause, or hoped-for verdict beyond them. This is the change doc half of the architecture-finding repair. One file changed: `sdd/changes/2026-12/squad-intake-and-failure-class-matrices.md`, three sentences. `Status: Accepted` is kept.

## thoenissen/Reihitsu#2157

_N/A — the repair touches only #2158's text._

## thoenissen/Reihitsu#2158

### Changed requirements
_None._ No spec requirement changes. The change doc amendments are:
- *Converted type and declared type* bullet (decision 31): "every combination where the two types differ … plus one boundary cell where they agree" becomes "every cell where the two types differ and a compiling input reaches it, plus the one boundary cell the matrix names". A sentence adds that the matrix in `squad/failure-classes.md` alone states where the two types differ, and that the doc does not restate it.
- FC-045 sentence (decision 31): the restated boundary ("differ wherever an implicit conversion other than an identity conversion applies — for example …") is removed. The sentence now says what the row says after e318e7b: the failure, and the pointer to the matrix *Converted type and declared type*.
- Directive matrix bullet (decision 32): "takes them from RH7309-005 to RH7309-007" becomes "takes them from RH7309-005", matching `squad/failure-classes.md` line 203.

`rg -n "identity conversion|own type|converted type"` on the change doc: no sentence left that states where the types differ.

### Examples for the tests
_None._

### Examples checked
_None. The text has no C# examples._

### Output questions
_None._

### Internal choices
- For the converted-type bullet, I chose to point to the catalog matrix and not to state the boundary once in the doc, as handover 16 offered. Decision 31 says the matrix holds the one statement. The alternative, stating it once here, would have kept a second copy.

### Follow-up candidates
_None._

## Whole run

### Tests run
`scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.

### Commits
- 202c5a0: change doc amendment `[skip ci]`. Not pushed.
