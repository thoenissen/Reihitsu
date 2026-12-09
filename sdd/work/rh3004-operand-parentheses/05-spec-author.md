Role: spec author
Commit: 2b8e7bb
Verdict: spec written

Follow-up pass for Decision 7 of `00-lead.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict, only the change the lead decided.

## Changed requirements

- RH3004-012 — The lambda of a cast, binary, or null-forgiving operand is written in parentheses — clarified. The first paragraph now says:
  - the trivia behind the anonymous method is the trailing trivia of the block's closing brace (a comment behind `}` on its line);
  - that trivia is not part of the block, so a block with one `return` of an expression and no comment or directive between its braces becomes an expression body: `delegate () { return 1; } /* c */ + h` → `(() => 1) /* c */ + h`;
  - a comment between the braces, also one just in front of `}`, keeps the block body.
  - `Why:` gains one clause: outside the pair, the comment is not in the lambda's body, and the result equals today's fix on the hand-parenthesized input.
  - New example pair (binary left operand, cast operand, and the other side: comment in front of `}`).
- RH3004-003 — The fix writes a lambda — clarified: the first item says that where RH3004-012 adds the pair, the trivia behind the closing brace belongs to the anonymous method, goes behind the closing parenthesis, and is not part of the block. Other positions keep the wording as it was (see Follow-up candidates).
- Change doc `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`:
  - entry 4 gains the expression-body before/after;
  - `Decisions` gains "A comment behind the closing brace of an operand", marked as following answers 1 and 2 (answered pattern), not asked;
  - Affected requirements names the RH3004-003 clarification.
  - Status stays `Accepted`. The new output is settled by the answered pattern; the lead decides whether that holds.
- Rule page unchanged: this is a corner case.

## Examples for the tests

- RH3004-012, the new pair "A comment behind the closing brace …":
  - `a`: binary left operand → `(() => 1) /* c */ + p`;
  - `b`: cast operand with a comment behind → `(Func<int>)(() => 2) /* d */`;
  - `c`: other side, comment in front of `}` → block body in the pair.
- Today all three get no fix offered.

## Examples checked

Fixtures are in `/tmp/sa5`.

- Input `/tmp/sa5/in`:
  - `compile-fixture.sh`: compiles.
  - `apply-fix.sh RH3004` on 2b8e7bb: `no-fix-offered` under LF and CRLF, through the old RH3004-005 guard. This is today's output.
- Hand-parenthesized input `/tmp/sa5/sim`: `apply-fix.sh RH3004` gives exactly the example's output under LF and CRLF, `fixed`.
- Output `/tmp/sa5/out`:
  - `compile-fixture.sh`: compiles.
  - `format.sh` twice: no change.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed. No ID, `Uses` row, or owner changed.

## Output questions

_None._ Decision 7 settles the operand case.

## Internal choices

- RH3004-003 is clarified only for the operand positions of RH3004-012. Settling the trivia behind `}` for every position is the alternative, but it would decide the follow-up below without the maintainer.
- The other side of the boundary is shown as a comment in front of `}` (inside the block), not as an argument position. The argument position is open (below), so it cannot serve as a specified other side.

## Follow-up candidates

- **Comment behind the closing brace in a position without an added pair** (argument, assignment value, and the others). This lies outside the run. `apply-fix.sh RH3004` on 2b8e7bb (`/tmp/sa5/arg`, LF and CRLF):
  - Input:
    ```csharp
    N(delegate () { return 1; } /* c */);
    p = delegate () { return 2; } /* d */;
    ```
  - Today's output (block kept, because the comment is trailing trivia of `}`, which the "no comment" check of RH3004-003 counts as in the block):
    ```csharp
    N(() =>
      {
          return 1;
      } /* c */);
    p = () =>
        {
            return 2;
        } /* d */;
    ```
  - Why it looks wrong: after this run, the same comment in an operand position gives an expression body, so the result depends on the position.
  - Requirement: RH3004-003, first item.
  - Competing reading: the comment stands behind the anonymous method and is not part of the block:
    ```csharp
    N(() => 1 /* c */);
    p = () => 2 /* d */;
    ```
  - Recommendation: the second reading, for consistency with RH3004-012. Today's wording of RH3004-003 does not decide between the two outside operand positions.
