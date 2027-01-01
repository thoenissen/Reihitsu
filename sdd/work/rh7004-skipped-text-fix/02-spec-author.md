Role: spec author
Commit: 2323630
Verdict: spec written

## Changed requirements

- RH7004-009 — The fix is withheld when the using declaration holds text the parser skips — clarified (new ID for decisions 1 and 2; no change doc). `Uses` of `sdd/specs/analyzer/RH7004.md` gains FMT-UNSUP-027, which defines "text the parser skips".

The rule page is unchanged: a withheld fix is covered by `general-notes.md`.

## Examples for the tests

RH7004-009, every example: behind the `;` with a statement below and as the last statement; in front of the `;` and of a `,`; the other side in front of the using declaration, behind a moved statement, and for a documentation comment with a malformed reference and a directive's own words; Fix All over two declarations. The statement also covers the input without the `#pragma` line (the input then has a visible error), `await using`, and a token inside an initializer.

## Examples checked

`scripts/compile-fixture.sh` on every input and every shown output: all compile. `scripts/apply-fix.sh RH7004`, LF and CRLF alike, on today's code:

- Behind the `;`, statement below: reported; `invalid-result` today, no fix required.
- Behind the `;`, last statement: the same.
- In front of the `;` and of the `,` (`M` and `N`): both reported; `invalid-result` for `M`, where the run stopped, so `N` was not reached by it.
- In front of the using declaration: `fixed`, and the diff is the example's.
- Behind a moved statement: `fixed`, and the diff is the example's.
- `#pragma foo )` and `/// <see cref="A B"/>` above the declaration: `fixed`, and the diff is the example's.
- Fix All: both reported; `invalid-result` for the first declaration today. The shown output compiles; the fix of the second alone was not run.
- Without the `#pragma` line (prose): the input reports CS1513, so `apply-fix.sh` answers `parse-error`.
- A skipped `,` in the block of a lambda in the initializer (prose, "a token inside an initializer"): `fixed` and compiles today; RH7004-009 withholds it, as decision 1 states for the harmless cells.

Printed from the syntax trees, documentation modes `Parse` and `None`:

- Skipped text in front of the using declaration belongs to the token in front, `;` or `{`, also where the declaration is the first statement, on the line of the text, or an `await using`. This settles the point `01-skeptic.md` left unprinted.
- Skipped text behind the declaration belongs to the trailing trivia of its `;`, also for `) }` on one line.
- `SyntaxNode.ContainsSkippedText` of the using declaration is `True` in the mode `Parse` for the malformed `cref` in the documentation comment above it, and `False` in `None`. FMT-UNSUP-027 does not count that text, so RH7004-009 keeps the fix there.

`scripts/test.sh --project architecture`: 374 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, `RH7004-009: no test covers it`, and it stays until a test carries the tag.

## Output questions

_None._

## Internal choices

- "Text the parser skips" is taken from FMT-UNSUP-027 by reference, so a malformed reference in a documentation comment in front of the declaration does not withhold the fix. The alternative, counting it, would withdraw a fix that works today.
- The harmless cells inside the boundary are named in the `Why:` with one example in words (a `]` in front of a `,`), not as code examples.

## Follow-up candidates

_None._
