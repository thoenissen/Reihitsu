Role: spec author
Commit: 9b1979f
Verdict: change doc written

Amends the draft of `03-spec-author.md` for decisions 7 and 9 and for the choice 2 of `04-skeptic.md`. What is not named here holds as `03-spec-author.md` states it. No prompt or handover carried an intended fix that I used.

## Changed requirements

- FMT-BLANK-007 — No blank lines inside braces or at the start of a file — statement unchanged; new example pair for `{ /** a */ // b` and `{ /** a */ /* b */` (decision 7).
- FMT-BLANK-010 — No blank line after a documentation comment — clarified: whether the comment stands behind the brace is read on the lines the output keeps, so a `///` comment that FMT-DOC-001 moves onto its own line has the blank line in front of the region directive. New example pair (row 35 of `04-skeptic.md`).

No ID added or removed; `Uses` rows and code owners unchanged.

Change doc `sdd/changes/2026-12/rh5022-comment-behind-brace.md`:

- *What* and *Why* no longer say that the formatter already removes every such line. The exception is stated by its cause: the last comment on the brace's line is an ordinary one that follows a documentation comment.
- *Visible output changes* has a new section for that shape, with the RH5301 fix as the example of a code fix whose result follows.
- *Decisions*: "The formatter follows for every comment behind the brace" added; "The comment behind the brace gets a rule of its own" replaced by "The comment behind the brace is not part of this change", which names RH5104. The matching sentence in *What* names RH5104 too.
- *Alternatives considered*: the claim that the formatter treats all comments alike now refers to FMT-BLANK-007.

## Examples for the tests

FMT-BLANK-007 (new last pair), FMT-BLANK-010 (new last pair; it passes today), and the change doc's RH5301 case. The list in `03-spec-author.md` still holds.

Facts for the cells:

- `{ /** a */ // b` keeps its blank line today also in front of `}` (empty body) and in front of `#region`. `{ /** a */ /* b */ /** c */` loses it today, because the last comment is a documentation comment.
- Code fixes whose result keeps the blank line below `{ /** a */ // b` today, while the same input with `{ // b` loses it: RH3202, RH3208, RH5111, RH5201, RH5205, RH5206, RH5301, RH5302, RH5404 (the brace of the reported type), RH7101. This replaces the statement of `03-spec-author.md` that RH5404 is the one fix whose result changes; that holds only for a region directive below the brace.
- The RH3004 fix is the exception: it writes a delimited documentation comment behind the brace onto a line of its own, so the blank line below it is not directly below the brace.

## Examples checked

- `scripts/compile-fixture.sh` on the 9 new blocks: 9 compile, 0 errors.
- `scripts/format.sh`, twice, stable:
  - FMT-BLANK-007 and the change doc's formatter pair: today's output is the input, the difference to the example is only the blank line; the example's output is unchanged by the formatter.
  - FMT-BLANK-010: today's output is the example's, also with a blank line in the input.
- `scripts/apply-fix.sh RH5301`, LF and CRLF: the result is the block under "Before"; the block under "After" is unchanged by the formatter.
- `scripts/apply-fix.sh`, LF and CRLF, for the other fixes named above, each with `/** a */ // b` and with `// b` behind the brace: as stated.
- `scripts/apply-fix.sh RH5104`, with and without `--diagnostics-only`, LF and CRLF: `{ // note` and `{ /* a */` are reported and the comment moves above the brace; `{ /** a */` is not reported; in `{ /** a */ // b`, the ordinary comment is reported and no fix is offered.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, for SHARED-BLANK-010, which has no test yet, as before. Two sentences of the change doc were reworded after this run; no requirement ID was touched.

## Output questions

_None._ FMT-BLANK-007 on `main` and answer 1 decide the new shape (decision 7).

## Internal choices

- FMT-BLANK-010 gets both the sentence and the example, not one of the two: the sentence states the cause, the example shows it.
- The change doc shows one code fix with code and names the others, because every one changes in the same way. Alternative: one block set per fix.

## Follow-up candidates

- The RH3004 fix moves a delimited documentation comment behind the brace onto its own line and does not align it with the code. Inputs `{ /** a */` and `{ /** a */ // b` behave alike. No user code is damaged; no hit in `src/`; `thoenissen/Scruffy` was not searched. Input:

  ```csharp
  using System;

  class C
  {
      Action<int> _f = delegate(int a)
                       { /** a */

                           a++;
                       };
  }
  ```

  Part of the result:

  ```csharp
      Action<int> _f = (int a) =>
                       {
                         /** a */

                           a++;
                       };
  ```

  FMT-DOC-001 says that a delimited comment that ends the brace's line stays where it is, and FMT-INDENT-006 gives a comment on its own line the column of the code below it. The result does neither. Proposal: deferred register.
