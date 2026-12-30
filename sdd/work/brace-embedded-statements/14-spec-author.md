Role: spec author
Commit: e6c17b9
Verdict: spec written

Repair round 1, amendment for batch 4, corrected by decision 7. No spec question is open, but decision 7 leaves two points for the lead (*Limits of decision 7*).

## Changed requirements

- FMT-STRUCT-003 — changed: the condition on disabled text inside the body also covers a complete statement without a `;` (batch 4, 2A); the condition on disabled text behind the body leaves out another branch of a group whose `#if` stands in front of the body (1A); second paragraph of `Why:`; five new examples.

The title, the requirement IDs, `Uses` rows, and code owners do not change. FMT-STRUCT-001, FMT-BREAK-073, and FMT-BREAK-074 name the conditions only in general ("disabled text inside it or behind it", "whichever of its conditions holds") and still hold.

Change doc (stays `Accepted`): two bullets of *What*; item 9 (one example more, today's output for `if`), item 10 (two examples more); *Uncompiled code that can end or continue a body keeps it unbraced*.

## How the conditions are decided

- **Inside the body** (decision 7). A `;` counts anywhere, as before. A `}` counts when the token behind the disabled text is the first token of a statement (a block's `{` included), or an `else`, `catch`, or `finally`, or when the text stands between the parentheses of a statement's header. I read the parentheses of a `catch` clause as such a header: with them left out, `catch (E` ⏎ `#if X` ⏎ `) { } if (b` ⏎ `#endif` ⏎ `) { }` would escape, which the earlier scan refused.
- **Behind the body.** Walk the directives behind the body with a nesting depth. An `#elif`, `#else`, or `#endif` at depth 0 belongs to a group that starts in front of the body: its later branches are skipped up to its `#endif`, nested groups included. Disabled text at depth 1 or more counts, and the walk ends at the first token that is reached at depth 0.

## Limits of decision 7

**Safety members that escape.** Run with the prototype: the body gets braces, both builds of the input compile, and with `X` the braces pull a second statement into the loop. `main` leaves these loop bodies unbraced.

- The compiled branch holds the start of a statement whose rest stands behind the group, so the token behind the text is in the middle of that statement. Three forms were run; in the other two, the rest behind the group is the last argument (`1);`) or the condition (`(b > 1) …`):

```csharp
while (a)
    lock (this)
#if !X
        M(a, 1)
#else
    {
    }

    M(a, 2)
#endif
        ;
```

- The same with a `catch` filter: `catch` ⏎ `#if !X` ⏎ `(IOException) when` ⏎ `#else` ⏎ `{ } if` ⏎ `#endif` ⏎ `(b > 1) { }`.
- An empty `switch`: `switch (b)` ⏎ `#if X` ⏎ `{ } if (b > 1)` ⏎ `#endif` ⏎ `{ }`; the `{` of a `switch` is not the first token of a statement.

The first group could be closed without a text scan by asking the same question of the token behind the group's `#if` as well. That was reasoned, not run, and is not in the spec. All of these are rare shapes. My recommendation is to add that one check, and to leave the last two.

**Shapes refused needlessly.**

- An initializer or a pattern in the header of a statement inside the body, such as `if (a)` ⏎ `while (N(` ⏎ `#if X` ⏎ `new[] { 1 }` ⏎ `#else` ⏎ `v` ⏎ `#endif` ⏎ `)) …` (run): the body of `if (a)` stays unbraced, where `main` braces it. **This contradicts the words of batch 4, 2A**, "uncompiled code that is only part of an expression still gets the braces". The spec follows decision 7, and the change doc states it in item 10 and in *Decisions*. The lead should decide whether the maintainer has to confirm it.
- An uncompiled `else if (c) { }` or `catch (E) { }` without a `;`, and conditional braces in front of an `else` (`#if X` ⏎ `}` ⏎ `#endif` ⏎ `else`), all run. These are the more common shapes, and they only stay as written.

## Examples for the tests

FMT-STRUCT-003, the five new ones: a body in one branch of a group; a further group behind that group's `#endif`; an uncompiled empty block; an uncompiled `if` behind the end of a statement and one that closes the header; a `}` in an argument.

## Examples checked

The conditions are **not built** on the branch. I ran the examples through `main`, this branch, and the scratch copy of this branch outside the repository, changed to decision 7.

- All 53 C# blocks of FMT-STRUCT-003 and of items 9 and 10: the scratch copy formats each input to the output shown and leaves each output unchanged, and every *before* in items 9 and 10 is the output of `main`.
- Already this branch's output: the body in one branch of a group (batch 4, 1A), and the braces in an argument. Only the scratch copy gives the unbraced outputs of the other three new examples; for their loop bodies alone, `main` leaves the body unbraced too.
- `scripts/compile-fixture.sh` on all of them, as written and with `#define X`: all compile, except the unchanged first example of FMT-STRUCT-003, which uses an undeclared `Bar`. The example with the symbol `Y` was not compiled with `Y`.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._

## Internal choices

- **A group whose `#if` stands in the header of the owner** is treated like one in front of the owner (accepted, decision 8): the reason of 1A, that no build holds both, is the same, and `if` bodies are braced there today (run with `while`). Alternative: only an `#if` in front of the owner, as the answer words it; rejected, the cause does not differ.
- **A further group behind the `#endif` of the group that holds the body counts**, by the boundary of 1A: its `#if` stands behind the body, and a build can hold both.

## Follow-up candidates

_None_ beyond the one on RH5405 to RH5407 in `13-spec-author.md`.
