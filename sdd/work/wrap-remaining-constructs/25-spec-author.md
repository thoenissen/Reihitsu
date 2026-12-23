Role: spec author
Commit: 7b05653
Verdict: change doc written

Answer 15A is written, for finding 1 of `24-auditor.md` and for thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230 together. No output question is open. The code does not implement the rule yet. My prompt named no intended fix or suspected cause beyond the answer and the auditor's finding.

**A second cause of finding 1, not in the auditor's matrix.** A `for` header also changes on the second run without any of the three constructs of answer 15A, in the rows the matrix lists as "holds" for `/* */`. Reproduced with the head's CLI at 80:

```csharp
for (var index = 0; access.Permits(module.DisplayName, /* the owner */ module.Owner) is 1000 or 2000 or 3; index++)
```

The first run breaks the `or` chain (last on the line), then the argument list. The list's line break stands next to the comment, so it stays in the second run, and the `or` chain then fits and is joined. Rule 15A alone does not repair this. FMT-BREAK-099 has a bullet of its own for it (*A line break the wrap writes next to a comment*).

## Changed requirements

- FMT-BREAK-099 — The header of a `for` statement is on one line or one part per line — changed: two bullets, *A construct that cannot stand on one line* (answer 15A by its cause, its reach, and what it does not reach) and *A line break the wrap writes next to a comment*
- FMT-BREAK-077, FMT-BREAK-079, FMT-BREAK-082, FMT-BREAK-089, FMT-BREAK-095, FMT-BREAK-101, FMT-BREAK-017, FMT-BREAK-021, FMT-BREAK-046, SHARED-CHAIN-002 — changed: the exception for a `for` header
- FMT-BREAK-100 — A tuple is on one line or one element per line — changed: a tuple inside a `for` header
- FMT-PIPE-024 — Node-level input facts are plain values — changed: two facts, *`for` header* and *Index or array size*
- FMT-PIPE-042 — A document wrapped by width is laid out by the phases again — changed: the join after a break next to a comment, the reason the repetition ends, and the `Why`

Change doc: *What*, item 29, a sentence in item 23 (code fixes), the decision on question 15, two rejected alternatives. CLI README: one sentence. `sdd/formatter-architecture.md`: the wrap paragraph and the `LineBreakPhase` row. No ID added, no rule page changes.

## Examples for the tests

- FMT-BREAK-099, the three new examples; item 29 of the change doc holds the same ones. Each needs a second pass, and the input variant of the third with the line break already written behind `/* the owner */` gives the same output.
- Cells the text decides and no example shows:

| Construct in the header | Line break that stays | Layout |
|---|---|---|
| `or` / `and` pattern chain | inside one of its patterns: `is @"a⏎b" or "c" or "d"` | one combinator per line (today it stays on its line) |
| Operator chain, method chain, array | a nested `? :`, a comment over several lines, a directive | stacked |
| Operator chain in an interpolation | a lambda's block | stacked; not in C# 10 and earlier in a string that is not verbatim (FMT-BREAK-044) |
| Method chain with several calls | in its root: `new Section { A = 1 }.Find(1).Find(2)` | stacked |
| Chain with one call | a comment behind its root (`module // c⏎.Values.Where(1)`) | as SHARED-CHAIN-005 gives it, unchanged |
| Several operators directly in an index | a comment (`values[first // c⏎+ second + limit]`) | only that line break, unchanged |
| Single comparison `index < names.Count(…{ }…)` and `names.Count(…{ }…) - 1` | the lambda's block | the operator starts a line: both are operator chains (FMT-BREAK-089, answer 13B) |
| `names.Count(…{ }…) > 0` | the lambda's block | stays (FMT-BREAK-090) |

- FMT-PIPE-024: a target inside a header that cannot stand on one line, a target in a tuple outside a header (no stacking), and an operator chain that stands directly in an index inside a header (no stacking).

## Examples checked

- FMT-BREAK-099, three examples, and item 29: every input and output compiles (`scripts/compile-fixture.sh` in a worktree outside the repository: 6 compiled). The blocks in both documents are identical to the checked files.
- The outputs differ from what the head's CLI gives at 80 only at the constructs the new rules stack or join; every other line matches, the `while` statement included. The columns of the stacked method chain and of the array and its row match what the head writes at 50, where a line between the braces is too long.
- *Before* of item 29: `scripts/format.sh --max-line-length 80` of `origin/main` (1787428).
- `scripts/test.sh --project architecture` in the worktree with the changed documents: 367 passed.

## Cells decided twice or left open before, and how the text decides them now

- FMT-BREAK-099 against FMT-BREAK-077 (the finding): only the line breaks that have to stay decide in a header.
- FMT-BREAK-099 against FMT-BREAK-100 for a tuple in a header: FMT-BREAK-100 removed the line breaks answer 15A writes. The header's rule wins; a tuple elsewhere is unchanged.
- FMT-BREAK-077 against FMT-BREAK-017 for a pattern chain with a line break inside a pattern: FMT-BREAK-077 said it gets its form from the first line break in it, FMT-BREAK-017 says it does not. FMT-BREAK-077 is corrected; in a header, FMT-BREAK-099 stacks the chain.
- FMT-BREAK-046 against FMT-BREAK-099 for the element behind a multi-line creation in a jagged array: in a header every element starts its line.
- FMT-PIPE-024 gave the phases one fact for headers and tuples and none for an index, so a fix that formats part of a header could not have followed the rule.

## Output questions

_None._

## Internal choices

Each follows from an answer; the first three show in the output, so the lead may want them in the pull request's list.

- What decides is the line break that has to stay, whatever keeps it, so a string over several lines and a nested `? :` stack the chain around them. The answer names code between braces and a comment; batch 4 names the string and the `? :` as causes too, and answer 6C treats them alike for tuples. Alternative: only the two named causes, as today for the others, which is stable as well.
- A pattern chain is stacked in the one case where it did not behave as question 15 said of the other constructs. Alternative: it stays on its line, which is stable as well.
- A chain in a tuple in a header follows 15A, not the join of FMT-BREAK-100: the answer speaks of a chain in a header, and answer 4.4 A only of the length.
- The header is laid out again once the wrap has written a line break next to a comment. Every other stable layout would have to tell that line break from an authored one in the next run, which nothing can.
- Two new facts in FMT-PIPE-024. Alternative: one fact with the value header, tuple, or none, which the implementer may use as well, since only the answers count.

## Follow-up candidates

_None._
