Role: spec author
Commit: 0c586e7
Verdict: spec written

## Changed requirements

- RH7004-009 — The fix is withheld when the using declaration holds text the parser skips — clarified (repair of finding 1 of `09-spec-checker.md`). Only the Fix All paragraph changed. It now reads: "With Fix All, the condition is decided for each using declaration on its own, and one that meets it is not corrected."
  - The clause about a using declaration that does not hold the text is gone.
  - "stays as written" became "is not corrected": such a declaration behind a corrected one moves into the new block and is indented (`SECOND` below), so it did not always stay as written.

The input of the finding is not in the spec. No change doc: no intended behavior changes. The rule page and the code are unchanged.

Every sentence of the requirement outside its examples, read for a statement that a fix is offered or a declaration corrected for an input the examples do not show:

| Sentence | Result |
|---|---|
| Normative sentence, "still reported", first two sentences of bullet 1 | state the condition and the refusal only |
| Bullet 1, "does not meet this condition" | states the condition only |
| Bullet 1, "Where the fix is offered, …" | says where the text ends up under an offered fix, not that one is offered |
| Bullets 2 and 3 | state the condition only |
| Coverage paragraph | limits an offered fix to the examples |
| Fix All paragraph | changed as above; now states only the refusal |
| `Why:` | its last sentence names only this reason to withhold the fix; the rest explains the refusal |
| Sentences that introduce or follow an example | each speaks of the example shown, or of a refusal |

## Examples for the tests

_None new._ The examples of RH7004-009 are unchanged.

## Examples checked

The examples, `src`, and `tests` are unchanged since `08-spec-author.md`, which ran every block, so they were not run again. Two further inputs, `scripts/compile-fixture.sh`: both compile. `scripts/apply-fix.sh RH7004`, LF and CRLF alike:

- The input of finding 1: `no-fix-offered`, as the finding says; the changed text makes no claim about `o`.
- `SECOND`, two using declarations in a method body with the skipped `)` behind the second: the first is fixed; the second gets no fix and stands, indented, in the new block.

`scripts/test.sh --project architecture` was not run: the edit adds or removes no requirement ID, `Uses` row, or code owner.

## Output questions

_None._

## Internal choices

- The clause was deleted, not reworded: the coverage paragraph already covers a declaration that does not meet the condition, with Fix All as without.

## Follow-up candidates

_None new._
