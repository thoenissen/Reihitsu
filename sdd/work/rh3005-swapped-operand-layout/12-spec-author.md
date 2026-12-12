Role: spec author
Commit: c5cb97e (statements derived from it); spec commit f7c69f6
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 14, which is the change it asked for. This handover works from `00-lead.md` (decision 14), `06-spec-author.md`, `11-auditor.md` (finding #1, *Hints*), FMT-PIPE-035, and `sdd/specs/analyzer/RH3005.md`.

**Read this first: f3 is not offered under decision 14.** Decision 14 says f1 and f3 "stay offered". In f3 (`/tmp/aud3005/a/f3_case3_right.cs`), the left operand `(Max⏎+ Two)` spans lines as well as the right operand, so RH3005-011 withholds it. The case-3 class itself stays offered where the left operand is on one line. The spec's example uses that form (`b2` below).

## Changed requirements

- **RH3005-011 — Two operands that span lines withhold the fix — added** (decision 14). The fix is withheld when both operands span lines. The diagnostic is still reported.
  - The cause: the left operand's later lines follow the column at which the right operand ends. When the right operand spans lines, the formatter decides that column through its joins or its own layout, and the fix cannot read it before it formats.
  - When an operand spans lines: its last token ends on a later line than the one its first token starts on. The line break may stand between two of its tokens or inside one of them, such as a verbatim string.
  - What does not count: a line break in front of the operand's first token or behind its last token, such as one between an operand and the operator.
  - The condition is decided on the code as written, also where a join would put an operand on one line.
  - Accepted over-refusal: f7-like inputs, where both operands are already in the formatter's layout.
  - `requirement-ids.txt` gains RH3005-011.
- **RH3005-009 — clarified.**
  - The opening now reads "Where neither RH3005-010 nor RH3005-011 withholds it".
  - The clause "keeps its offset to that token" now says the line "moves with that token as FMT-PIPE-035 (*A line laid out from a token a join moves*) moves it". This is the auditor's Hint.
  - A new MUST paragraph: an operand that FMT-PIPE-035 (*A part that cannot keep its lines*) does not let keep its code is laid out as formatting the document lays it out. The other operand, which RH3005-011 then keeps on one line, keeps its code. Two named cases reach this, because RH3005-010 measures before the joins:
    - a later line laid out from a token a join moves goes left of the indentation through that token's move (f1, and f8 for the left operand);
    - a case-3 line break (f3 with a left operand on one line).
  - The *Why* gains one sentence: SHARED-FIX-007 holds there too.
  - A new example (b1, b2, b3) shows these cases.
- **RH3005-010 — clarified.**
  - The normative text adds that the condition is decided on the code as written, before the joins. Every moving later line is measured by the first-token shift, also one that hangs from a joined token. A line that only a join moves left of the indentation is not withheld; RH3005-009 lays that operand out as formatting does.
  - The *Why* no longer claims the fix never lays an operand out "in another way". It gives three reasons instead:
    - one shift per operand is a cheap check;
    - the indentation is FMT-PIPE-035's own boundary;
    - a join case is left to the formatter, while RH3005-011 keeps the other operand on one line.
- The rule page `documentation/rules/RH3005.md` is unchanged, because the change withholds the fix for a rare class (`sdd/policy.md`, *Code-fix coverage*).
- No change doc, as for RH3005-010 (decisions 6 and 11). See *Internal choices*.

## Examples for the tests

RH3005-011, RH3005-009 (the new example "an operand that the formatter does not let keep its code"), and RH3005-010 (the left-operand boundary, re-seeded below).

Resulting test expectations:

- **New, RH3005-011, withheld** (spec example, single fix under LF and CRLF, `VerifyNoCodeFixIsOffered`):
  - `b1`: `(Max⏎+ Two) < Get(x,⏎_a)`, both operands in the formatter's layout;
  - `b2`: a verbatim `@"a⏎b" == Text(x,⏎_a)`, where the left operand spans lines inside a token.
- **New, RH3005-011, offered** (`b3`): `(Max + Two)⏎< Get(x,⏎_a)`, with the line break between the left operand and the operator. The result is `Get(x,⏎_a) > (Max + Two)`, with `_a` in column 21 under `x`. It passes today.
- **New, RH3005-009, offered, the formatter's own layout of an operand** (spec example). It passes today:
  - `b1`: a right operand with a hanging line through a join. The result is `Get(x,⏎_a) > 0`, with `_a` under `x`.
  - `b2`: a case-3 `?.` chain on the right. The result is `list.FirstOrDefault()?.ToString().Length > 0`.
  - `b3`: a left operand with a cast join, `(long)⏎(Max⏎+ Two)`, behind a one-line right operand. The result is `Get(x,  _a) > (long)(Max⏎+ Two)`, with `+ Two` in column 38 under `Max`, and `Get(x,  _a)` keeps its spacing.
- **Existing tests that change:**
  - `RH3005UseReadableConditionsOperandLayoutTests.FixMovesTheLaterLinesOfBothOperandsThatSpanLines` becomes a no-fix test under RH3005-011.
  - `RH3005UseReadableConditionsUnkeptOperandTests.FixKeepsTheCodeOfALeftOperandWhoseLaterLineMovesBehindTheKeptRightOperandToTheColumnOfTheStatement` (input line 468) becomes a no-fix test under RH3005-011.
  - The three `FixIsWithheldWhenALaterLineOfTheLeftOperandBehindTheKeptRightOperand…` tests (lines 353, 391, 429) stay withheld, but now by RH3005-011 as well. They no longer isolate RH3005-010's left side.
- **Re-seed the RH3005-010 left-operand boundary with a one-line right operand**, checked today:
  - withheld: `var b1 = (Max⏎   + Two) < x;`, with `+ Two` in column 3. The left operand moves 4 columns right, so `+ Two` would start in column 7, left of column 8;
  - offered: the same with `+ Two` in column 4. The result is `var b1 = x > (Max⏎        + Two);`, with `+ Two` in column 8.
  - A left operand behind a one-line right operand always moves right, so only a later line written left of the statement can reach the boundary.
- The architecture coverage test fails until a test carries `[Requirement("RH3005-011")]`: `RH3005-011: no test covers it (analyzer/RH3005.md:363)`.

## Examples checked

Fixtures are in `/tmp/sa12`. Each spec block was compared byte-for-byte, with its markup stripped, against these files; all match.

- **RH3005-009, new example** (`o9in`, `o9out`):
  - `compile-fixture.sh`: both compile.
  - `apply-fix.sh --diagnostics-only RH3005`: three diagnostics, on the marked operators.
  - `apply-fix.sh RH3005`, LF and CRLF: exactly the example's output.
  - `format.sh`, twice, on a copy of the output: it changes only `Get(x,  _a)` to `Get(x, _a)`, which the example's own text says formatting still corrects, and the final newline. b1 and b2 are unchanged.
- **RH3005-011, withheld** (`w11in`):
  - compiles;
  - two diagnostics, matching the markup;
  - `apply-fix.sh` today gives `fixed`. That is the change not built yet; the spec withholds both.
- **RH3005-011, offered** (`k11in`, `k11out`):
  - both compile;
  - one diagnostic;
  - `apply-fix.sh`, LF and CRLF: exactly the example's output;
  - `format.sh`, twice: only the final newline changes.
- **RH3005-010, left-operand re-seed** (`lb`, `lb2`): `apply-fix.sh` gives no fix for column 3 and the fix shown above for columns 4 and 5.
- `scripts/test.sh --project architecture`: 294 passed. The one failure is RH3005-011 coverage, which is expected until the test exists.

## Output questions

_None._ Withholding for a rare class puts nothing in question (decision 14). The output of b1, b2, and b3 in the RH3005-009 example is today's output, and SHARED-FIX-007 demands it.

## Internal choices

- **A new requirement, RH3005-011**, rather than a sentence in RH3005-010. Each withholding has its own requirement (RH3005-005 to RH3005-010). The alternative was to widen RH3005-010.
- **"Spans lines" counts a line break inside a token** (a verbatim or raw string) and is decided on the code as written, before joins. This is the cheapest check: first-token line against last-token line. The alternative was to count only line breaks in trivia, which would leave `@"a⏎b" == Text(x,⏎_a)` offered, with the same dependence on the right operand's end.
- **RH3005-009 names the left operand's other-mode case too** (f8 → `b3`), not only the right operand's. The auditor listed f8 as holding, and the paragraph has to cover it to match what the fix does.
- **No change doc**, as for RH3005-010. The alternative was a change doc, because a withholding is added.

## Follow-up candidates

_None._ The auditor's formatter candidate stays dropped (decision 16): RH3005-011 keeps every operand that spans lines away from a multi-line operand in front of it.
