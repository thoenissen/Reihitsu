Role: spec author
Commit: 64de72b
Verdict: spec written

Repair round 3: decision 14, finding 1 of `18-spec-checker.md`, and the hint of `19-auditor.md`. The behavior is that of the head; no code change follows.

## Changed requirements
- FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code — clarified. *Joins inside a part* owns the exception: the line break FMT-BREAK-027 writes behind an attribute list that has to stand on a line of its own counts, although the part does not get it. Inside an element only a local function has such a list.
- FMT-BREAK-014 — Indexer arguments and angle-bracket lists are joined — clarified: points to FMT-PIPE-035 for a kept part.
- FMT-BREAK-073, RH5403-003 — clarified: point to the exception.

Change doc `orderby-and-type-part-joins.md`: *Code fixes* points to the exception in both places, a new decision records it, and *Affected requirements* now lists FMT-BREAK-014 and the 13 reworded analyzer requirements of finding 1. A comparison of every requirement's text with `main` finds no other missing ID.

## Examples for the tests
- FMT-PIPE-035: `orderby xs.Count(z => { [A] bool F() => true; return F(); }),⏎-y` inside a part keeps its line break, and an index list with that element too; without the attribute, both join.

## Examples checked
In fixtures outside the repository, `scripts/apply-fix.sh RH5403` built from a detached worktree at 64de72b, LF and CRLF:
- FMT-PIPE-035, both constructs and both sides: matches, and compiles (`scripts/compile-fixture.sh`).
- The boundary of the cause, `apply-fix.sh` only: `[A]`, `[return: A]`, and `[param: A][B]` on a local function, in a lambda and in an anonymous method, keep the line break; `[A]` on a lambda and on a type parameter and `[return: A]` on a parameter of a local function do not.

`scripts/test.sh --project architecture` with these edits: 331 passed, 0 failed.

## Output questions
_None._

## Internal choices
- The exception says that such an element is judged as one over several lines, not that the clause stays exactly as written as decision 14 puts it: with a line break on both sides of a comma (`y⏎,⏎-y`), the one in front of the comma is still joined, as for every ordering over several lines. An index list stays as written on both sides.
- The class is stated by FMT-BREAK-027's line break, with the local function as its explanation.

## Follow-up candidates
_None._
