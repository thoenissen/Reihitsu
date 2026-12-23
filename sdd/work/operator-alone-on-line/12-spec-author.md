Role: spec author
Commit: 92dba39
Verdict: spec written

Repair round 2. Finding 1 of handover 11 holds, in both parts, and is repaired. No prompt or handover text named an intended fix.

| Text | Same defect? | Result |
|---|---|---|
| RH5308-004, second sentence | yes, the finding | replaced; the heading line of its `for` header and tuple example is adapted ("unless it cannot stand on one" was the same claim) |
| RH5302-004, second sentence | first part no, second part yes | A chain has no parts that keep their code, so the fix spreads a one-line switch expression operand as FMT-BREAK-099 and FMT-BREAK-100 state, and "where [they] put it on one" holds. "The formatter joins the line breaks of the chain" did not hold for a chain between braces; replaced |
| Change doc, *An operator alone on its line is reported*, the tuple sentence | yes | "the fix writes the expression on one line" in a tuple was stated without a condition; now limited to where RH5302-004 and RH5308-004 state it. The recorded answer in front of it is unchanged |
| Change doc, *Visible output changes*, `for` header and tuple | no | "writes each expression on one line" is about the expressions shown; unchanged |

## Changed requirements

- RH5308-004 — The fix lays out the conditional expression — clarified. The cause is now: which line breaks the joins leave, with FMT-BREAK-018 deciding on them, and none of the braces FMT-PIPE-024 names in between.
- RH5302-004 — The fix lays out the whole chain — clarified; `Uses` gains FMT-PIPE-024.

## Examples for the tests

No example block is added or changed. Covered by no RH5308 fix test, and stated by the new sentence:

- a branch that is a switch expression (or an object initializer) written on one line, in a `for` header and in a tuple: the conditional is written on one line.

Not found in a search of the RH5308 fix tests either: a lone operator of a conditional between braces in a tuple, such as in a lambda's block, which is spread. I did not search the RH5302 tests for the same shape.

## Examples checked

- Finding inputs, lone `?`, `apply-fix.sh RH5308`, LF and CRLF, all inputs compile (`compile-fixture.sh`): `o switch { int => 1, _ => 2 }`, `new D { X = 1 }`, and `() => { return 1; }` as the `true` branch, in a header and in a tuple — one line. The same three written over several lines — spread.
- Line break left, header and tuple — spread: a comment at the end of a line inside a branch, a comment that spans lines, a string that spans lines in either branch, a comment in front of the operator; in a tuple also a directive.
- Nested conditional as a branch, header and tuple — spread; in parentheses, the outer one is spread and the branch keeps its code.
- Between braces — spread: a lambda's block (header and tuple), an object initializer, an anonymous object, and a switch arm in a tuple. An array initializer and a collection expression in a tuple are none of these braces — one line.
- `apply-fix.sh RH5302`: a chain in a lambda's block (header and tuple), an object initializer, and a switch arm — spread; a one-line switch expression as operand — stacked in a header, `a && o switch` with its arms spread in a tuple; `format.sh` lays the chains out the same way.
- The `for` header and tuple examples of RH5308-004 and RH5302-004, taken from the spec files: the fix writes the second block; input and output compile.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._ No output changes; the outputs of the finding follow from unchanged requirements (FMT-PIPE-035, FMT-BREAK-018).

## Internal choices

- RH5308-004 names the one-line switch expression in the sentence and gets no example block. Alternative: a further example.

## Follow-up candidates

- The RH5308 fix spreads a conditional without a line break left in it when a kept part holds, deeper than as a branch, a conditional with a nested conditional on one line. FMT-PIPE-035 (*The shape around the parts*) and RH5308-004 (judged on the parts as the fix writes them) give one line. Existing behavior: the run changes neither the formatter nor the fix. Reached through the RH5308 code fix. Damages no code, since only the layout differs; no corpus hit.

  ```csharp
  var x = a ? s
      .Length : Math.Abs(b ? 1 : a ? 2 : 3);
  ```

  Real output:

  ```csharp
  var x = a
              ? s.Length
              : Math.Abs(b ? 1 : a ? 2 : 3);
  ```

  Output the requirements give:

  ```csharp
  var x = a ? s.Length : Math.Abs(b ? 1 : a ? 2 : 3);
  ```

  The same happens in a tuple with a lone `?`, an input this run newly reports. With a switch expression in place of the nested conditional, the output is one line, as the requirements give it.

## Architecture findings

_None._
