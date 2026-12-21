Role: spec author
Commit: dfe5ff8
Verdict: change doc written

Records the third batch's answers (16A, 17A, `00-lead.md`) in `sdd/changes/2026-12/token-alone-joins.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

None. The spec already matches both answers:

- 16A — FMT-UNSUP-017's rows *A `goto`'s label or value* and *A directive's name* (`sdd/specs/formatter/unsupported-syntax.md`, lines 1268 and 1270) carry exactly the two reasons of answer A; a using alias's name keeps 10A's row.
- 17A — FMT-BREAK-072's example (`sdd/specs/formatter/line-breaks-joins.md`, line 3189) writes `..(`; no spec or change-doc line writes `.. (`.

Change doc edits: the *Decisions* intro names the third batch; *A comment between those keywords is declared unsupported* records 16A with both texts and the alias exception; *A spread element's and a slice pattern's `..` joins what follows* records 17A (`..(` tight, `.. {` as today); the question-9 and question-12 sections of *Visible output changes* no longer leave the texts or the spacing unconfirmed; *Alternatives considered* gains 16B and 17B (17B worded from 04's note as `.. (`, the shown spacing).

## Examples for the tests

Unchanged from 04-spec-author.md.

## Examples checked

None run; text only (no build or test, as instructed).

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
