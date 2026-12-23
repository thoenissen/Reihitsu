Role: spec author
Commit: e581a49
Verdict: change doc written

Repair round 1, decisions 11, 13, and 14. Decision 11 names a suggested boundary; the class below was derived again from the compiler's result on 36 comment shapes, and both hold together, with one precision (*Internal choices*, first line).

## Changed requirements

- SHARED-BLANK-011 — A blank line that keeps a directive valid is not removed — added: the refused class, by its cause, stated once. Needs a covering test; until then `EveryRequirementOfAnEnforcedSpecIsCovered` fails for it.
- SHARED-BLANK-010 — clarified: a brace the parser inserts is not an opening brace (decision 13), with an example.
- RH5022-004, FMT-BLANK-007, FMT-BLANK-010, SHARED-FIX-007 (*Removed directive line*) — changed: each points to SHARED-BLANK-011.
- SHARED-DIAG-010 — changed: the kept blank line is an exception. Without it, decision 11 (reported, but kept by the formatter) contradicts the requirement.
- Change doc: *What*, one *Visible output changes* section, one decision, the header's IDs.

No rule page changed: a withheld fix.

## Examples for the tests

- SHARED-BLANK-011: both examples, for RH5022 and the formatter. The first pair of methods holds decision 11 (`M`) and decision 14 (`N`).
- SHARED-FIX-007: the new RH7303 example.
- SHARED-BLANK-010: the missing brace.

Facts for the cells:

- In the class: `/* b */ /// c` on its own line; `/** a */ /* b */ /// c` behind a brace or on its own line; an ordinary comment that spans lines in front of `/// c`; `/* b */ /// c` with a second line `/// d`; `/* b */ /** c */ /// d` on its own line. Outside it: `{ /* b */ /// c`, `{ /* b */ /** c */ /// d`, `/** a */ /// c`, `/* b */` with `/// c` on the next line, and every last line that ends in `/** */`.
- The formatter keeps a run as one blank line (FMT-BLANK-014).
- FMT-DOC-001 first moves a `///` comment that documents code onto its own line. The class reaches the blank-line phase only where the comment stays, such as in front of a closing brace with only trivia between.

## Examples checked

- `scripts/compile-fixture.sh`: 7 of the 9 new blocks compile. The change doc's "Before" output fails with CS1040 and CS1028, as it states. The missing-brace example is incomplete code (CS1513, CS1514, CS8803, CS8805, CS1022), and `apply-fix.sh` refuses it as `parse-error`, so the auditor's run stands for it.
- `scripts/format.sh` and `scripts/apply-fix.sh RH5022`, LF and CRLF, on head: they differ from the class's examples only in the blank lines the repair keeps. The other side's example (SHARED-BLANK-011, second pair) already gives its output from the formatter; the RH5022 fix gives the `M` part.
- `main`, in a worktree: the formatter breaks both methods of the change doc's input, and the RH7303 fix breaks the SHARED-FIX-007 example, as the change doc says.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed, the missing test above. One sentence of SHARED-DIAG-010 was reworded and the SHARED-DIAG-010 reference (with its `Uses` entry) added to SHARED-BLANK-011 after this run; the spec tests, run again after it, show the same single failure.

## Output questions

_None._

## Internal choices

- The ordinary comment has to be in the leading trivia of the token that owns the `///` comment. `{ /* b */ /// c` is therefore not in the class: `/* b */` is the brace's trailing trivia, the result compiles, and the fix is offered. A check that reads only the brace's line text would refuse it needlessly.
- "Whatever follows" is taken literally, a closing brace included: the formatter then keeps the blank line in `{ /** a */ /* b */ /// c⏎⏎}`, which it removes today and which RH5024 reports and fixes. Alternative: refuse only where more trivia stands behind the run, since a directive is trivia; equally cheap, and it leaves that line and the ones in front of code as on head. The spec follows the decision as taken.
- For the fixes that remove directive lines, only the start-of-body removal is refused. The blank lines behind the removed line and those in front of a closing brace still go; one blank line stays in front of whatever else follows.

For the lead: the "why" of decision 13 is not exact. By the auditor's finding 3, `main` does report `class C⏎⏎⏎int x; }`, where only blank lines follow the missing brace; the repair ends that report too. No opening brace stands there, so RH5022-001 never asked for it, and the change doc does not list it.

## Follow-up candidates

- The RH8302 fix has the same defect, on `main` as well as far as read (the run does not touch its code; run on head only). It damages user code: the result does not compile (CS1040). No hit in `src/`; `thoenissen/Scruffy` was not searched. SHARED-FIX-003 already forbids it, so no spec change is needed. It is the class of SHARED-BLANK-011, so the lead may take the same check as an adjacent fix, as in decision 14: withhold the fix there. Input, reported by RH8302, `invalid-result` under LF and CRLF:

  ```csharp
  class C
  {
      int _a;

      /* b */ /// c
      /// d

  #pragma warning disable CS0169
      int _x;
  }
  ```

  Result: the blank line below `/// d` is gone, and the `#pragma` is the error.
