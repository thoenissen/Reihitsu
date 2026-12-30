Role: spec author
Commit: 0bd3646 (amended by the commit that adds this file)
Verdict: spec written

Repair round 1, amendment for batch 4. No question is open. Everything can be tested and built now.

## Changed requirements

- FMT-STRUCT-003 — changed: the condition on disabled text inside the body also covers a complete statement without a `;` (batch 4, 2A); the condition on disabled text behind the body leaves out another branch of a group whose `#if` stands in front of the body (1A); second paragraph of `Why:`; five new examples.

The title, the requirement IDs, `Uses` rows, and code owners do not change. FMT-STRUCT-001, FMT-BREAK-073, and FMT-BREAK-074 name the conditions only in general ("disabled text inside it or behind it", "whichever of its conditions holds") and still hold.

Change doc (stays `Accepted`): two bullets of *What*; item 9 (one example more, today's output for `if`), item 10 (two examples more); *Uncompiled code that can end or continue a body keeps it unbraced*.

## How the conditions are decided

- **Inside the body.** A `;` counts anywhere, as before. A `{` with a `}` behind it counts only by the token in front of the group's `#if`: it closes a statement's or `catch` clause's header, is `else`, `do`, `try`, `catch`, or `finally`, or ends a statement (not a lambda's block); or the `#if` stands inside such a header and the text holds a `)` it does not open. The token *behind* the group is not enough: an `else` or a `)` can follow there too, as the examples show.
- **Behind the body.** Walk the directives behind the body with a nesting depth. An `#elif`, `#else`, or `#endif` at depth 0 belongs to a group that starts in front of the body: its later branches are skipped up to its `#endif`, nested groups included. Disabled text at depth 1 or more counts, and the walk ends at the first token that is reached at depth 0.

## Examples for the tests

FMT-STRUCT-003, the five new ones: a body in one branch of a group; a further group behind that group's `#endif`; an uncompiled empty block; an uncompiled `if` behind the end of a statement and one that closes the header; braces between the parts of an expression.

## Examples checked

The conditions are **not built** on the branch. I ran the examples through `main`, this branch, and the scratch copy of this branch outside the repository, extended by batch 4.

- All 53 C# blocks of FMT-STRUCT-003 and of items 9 and 10: the scratch copy formats each input to the output shown and leaves each output unchanged, and every *before* in items 9 and 10 is the output of `main`.
- Already this branch's output: the body in one branch of a group (batch 4, 1A), and the braces in an argument. Only the scratch copy gives the unbraced outputs of the other three new examples; for their loop bodies alone, `main` leaves the body unbraced too.
- `scripts/compile-fixture.sh` on all of them, as written and with `#define X`: all compile, except the unchanged first example of FMT-STRUCT-003, which uses an undeclared `Bar`. The example with the symbol `Y` was not compiled with `Y`.
- `scripts/test.sh --project architecture`: 368 passed, before the last edits, which added blank lines to three examples and reworded three sentences.

## Output questions

_None._

## Internal choices

- **Braces where a statement can end are not read further.** An uncompiled `else if (c) { }`, `catch (E) { }`, or an expression with an initializer that starts directly behind a header (`lock (this)` ⏎ `#if X` ⏎ `new C { }` …) also keeps the body unbraced, although braces around it would be safe. This goes slightly beyond the words of 2A ("complete statement", "only part of an expression"), only toward leaving code as written; for the seven statements it is `main`'s output, and an `if` or `else` body loses today's braces. Alternative: tell these apart; rejected, because `else if (c) { } if (d) { }` starts the same way and does end the body, so it needs a parser for the other build. The change doc states it in item 10, so the lead can show it to the maintainer.
- **A group whose `#if` stands in the header of the owner** is treated like one in front of the owner: the reason of 1A, that no build holds both, is the same, and `if` bodies are braced there today (run with `while`). Alternative: only an `#if` in front of the owner, as the answer words it; rejected, the cause does not differ.
- **A further group behind the `#endif` of the group that holds the body counts**, by the boundary of 1A: its `#if` stands behind the body, and a build can hold both.

## Follow-up candidates

_None_ beyond the one on RH5405 to RH5407 in `13-spec-author.md`.
