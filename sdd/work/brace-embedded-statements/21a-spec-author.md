Role: spec author
Commit: 68a7ded
Verdict: spec written

Batch 7 and decision 14 on top of `21-spec-author.md`; what that handover says of the other conditions stands, and its two output questions are answered. The prompt carried no intended fix or hoped-for verdict.

## Changed requirements

- FMT-STRUCT-003 — *A body whose braces a directive could break is not braced* — changed: a new condition, a conditional directive in the header; the condition on `while (…) ;` looks past every `while (…) ;` in front; `Why:` states the principle of batch 7.
- FMT-PIPE-024 — changed: the fact *Statement in front with a conditional directive* looks past every `while (…) ;` in the same way.
- FMT-BREAK-073 — clarified: names the header among the refusals whose body it moves. FMT-BREAK-074 names no condition.

Change doc (stays `Accepted`): *What*, *Why*, items 4 and 10, *Decisions* (the numbered list has five entries now, and the principle has a heading of its own), *Alternatives considered*, and the FMT-PIPE-024 entry of *Affected requirements*.

No further shape was found that needs a refusal. Shapes I tried:

- A `do` that another build holds in the label of a switch section, in front of the statement in front of the `while`: that build cannot compile, since a labeled statement is no body of a `do` (CS1023). No condition is stated for it.
- Another statement in place of the header's keyword (`r =` against `lock`, with `(T) F();` behind): covered by the header condition.
- Top-level statements, one and two footers in a row, also with an `if` between the two `do`: covered.

The rest is reasoned, not run: with no conditional directive behind the owner's first token up to the body's end, another build reads the same tokens there; the owner's keyword is reserved, so header and body are the same, and only what follows the body, or a `do` in front of a `while (…) ;`, can differ.

## Examples for the tests

FMT-STRUCT-003: the header example (replaces *a group that starts in the header*, whose second body is no longer braced), the `Log` call, and the two `while (…) ;` in a row. FMT-PIPE-024: a root `while (…) ;` behind another `while (…) ;`. Existing tests that brace a body behind a header with a conditional group change, those with an `if` included. The FMT-BREAK-073 examples do not change.

## Examples checked

The rule is not built on the branch; I used a scratch copy with batch 6 and both amendments, and one of `main` (523b28b), outside the repository.

- FMT-STRUCT-003, the three pairs above: the scratch copy turns each input into the output shown and leaves it unchanged in a second run. `scripts/compile-fixture.sh`: inputs and outputs compile with and without `X`. With batch 6 alone, the `Log` call and the two `while` in a row fail with `X` (CS1002).
- Change doc, items 4 (header) and 10 (row of `while`): *before* is the output of `main`, *after* that of the scratch copy; input and *after* compile with and without `X`.
- All 560 C# examples with an `#if` in `sdd/specs/` and `documentation/rules/`, as committed in 68a7ded, without their symbols and with all of them: the amendments change only the old header example of FMT-STRUCT-003. Formatter only; examples the formatter refuses are the same in both runs.
- No code fix was run with the extended fact of FMT-PIPE-024.
- `scripts/test.sh --project architecture`: 368 passed; after it, one sentence of FMT-STRUCT-003 was reworded, with no ID in it.

## Output questions

_None._

## Internal choices

- The header of a body behind an `else` is the `else` alone, and that of a `do` body the `do` alone, so a conditional directive in the `if` condition, or in the condition behind the `do`, leaves these bodies braced, as today for the `else`. `else` and `do` are the same in every build there, so batch 7's reason does not reach them and FMT-STRUCT-001 decides. Alternative: count every condition of the statement.
- A header that holds only another directive, such as a `#pragma`, does not keep the body unbraced; the examples now show it, as the specs already decided it.

## Follow-up candidates

_None._
