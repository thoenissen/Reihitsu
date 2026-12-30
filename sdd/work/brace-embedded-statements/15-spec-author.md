Role: spec author
Commit: 20eb541
Verdict: spec written

Repair round 1, amendment for batch 5. It replaces *Inside the body* and *Limits of decision 7* of `14-spec-author.md`; what that handover says on disabled text behind the body still holds.

## Changed requirements

- FMT-STRUCT-003 — changed: disabled text inside the body, outside every pair of braces inside the body, keeps the body unbraced when it contains a `;` or a `}`, whatever that code is. Neither the token behind the text nor the parentheses of a header count any more. The condition, its part of `Why:`, and the examples changed; everything else stays.

Change doc (stays `Accepted`): the fourth case of *What*, item 10, *Uncompiled code that can end or continue a body keeps it unbraced*, and one rejected alternative. No other spec or rule page repeats the withdrawn condition.

## Examples for the tests

FMT-STRUCT-003, on this condition:

- Unbraced: a `;`; the `catch` between a `try` and its `finally`; an empty block (`}` without a `;`); `new[] { 1 }` in an argument, for `while` and `if`. The wording of `14-spec-author.md` braced the last one.
- Braced: the argument `1`; disabled text inside the braces of a block inside the body.

The example with an uncompiled `if` behind a statement and one that closes a header is removed: the `}` alone now decides it. The three examples new in `14-spec-author.md` on groups in front of and behind the body stay.

## Examples checked

The condition is not built on the branch. I ran a scratch copy of the branch outside the repository, changed to it.

- All examples of FMT-STRUCT-003 and of item 10: the scratch copy formats each input to the output shown and leaves each output unchanged. Every *before* of item 10 is the output of the scratch copy of `main` made for the earlier handovers.
- `scripts/compile-fixture.sh` on the inputs, as written and with `#define X`: all compile, except the unchanged first example, which is parsed only (`CS0103`, undeclared `Bar`). The example with `Y` was not compiled with `Y`.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None_ beyond those in `00-lead.md`.
