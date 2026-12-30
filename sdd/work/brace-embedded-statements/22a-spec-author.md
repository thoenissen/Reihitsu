Role: spec author
Commit: c1bc2f7
Verdict: spec written

Decisions 17 and 18 on top of `21a-spec-author.md`; what that handover says of the rest stands. The prompt carried no intended fix or hoped-for verdict.

## Changed requirements

- FMT-PIPE-024 — changed: the fact *Statement in front with a conditional directive* is gone, from the table, the list of decisions, and the paragraph on the code in front of the root. For a root that starts with a `while (…) ;`, only the directives in the root count, those in front of its first token included; `Why:` gives the reason.
- FMT-STRUCT-003 — clarified: at a node-level entry point, the condition on `while (…) ;` counts only the directives in the formatted node. Formatting a document is unchanged.

Change doc (stays `Accepted`): the FMT-PIPE-024 entry of *Affected requirements*, and in item 9 the blank line between a body that gets braces and a directive behind it (decision 18).

## Examples for the tests

None new. Tests that pass a root `while (…) ;` and expect the statement in front of it to keep its `;` unbraced go. One with the directive directly in front of the `while`, in the root's leading trivia, stays.

## Examples checked

- Change doc, item 9, blank line: with a copy of `main` (523b28b) outside the repository, `scripts/format.sh` gives *before* for the `while`, and for the same code with `if` the layout of *after*. *After* for the `while` was not run, since the rule is not built on the branch; `main` leaves it unchanged, apart from the newline at the end of the file. Input and *after* compile (`scripts/compile-fixture.sh`).
- `scripts/test.sh` was not run, as the prompt asks; the spec checker runs the architecture tests.

## Output questions

_None._

## Internal choices

- The blank line is not written into a spec: decision 18 asks for the change doc only, and `22-test-implementer.md` found no requirement for its removal.

## Follow-up candidates

_None._
