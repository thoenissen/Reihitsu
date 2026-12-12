Role: spec author
Commit: 580a8e8 (statements derived from it; the spec diff is committed on top)
Verdict: spec written

Follow-up pass for audit finding #1 (`09-auditor.md`), as lead decision 7 in `00-lead.md` states it. The prompt named the change asked (record the RH5105 withholding); that is the lead's decision, which I carried out. It carried no suspected cause or hoped-for verdict.

Files:
- `sdd/specs/analyzer/RH5105.md`: RH5105-003 now says "Where RH5105-004 and RH5105-005 do not withhold it". RH5105-005 is new.
- `sdd/specs/requirement-ids.txt`: RH5105-005 was added.
- `sdd/changes/2026-12/parameter-list-fixes-lay-out-list.md`:
  - *Affected requirements* lists RH5105-005 (added).
  - *What*: a new bullet under "New withholdings for rare classes".
  - Section 5 has a new bullet with an input and the before output (measured on main 8a963c3). After: no fix.
  - *Decisions* has a new subsection, "The RH5105 fix is withheld for a parameter that spans lines from the parenthesis's line": the cause, the rare class, the refusal by a cheap check, and that nothing is declared unsupported.
- Rule page `documentation/rules/RH5105.md`: not changed. A withheld fix for a rare class is not on the page (`sdd/policy.md`, *Code-fix coverage*).

## Changed requirements

- RH5105-005 — A parameter that spans lines from the parenthesis's line withholds the fix — added. The boundary is stated by its cause: a parameter whose first token stands on the line of the reported `(` and that ends on a later line. This covers the first parameter or a later one on that line. Kept side: a parameter that starts a later line, and a parameter that stays on the `(` line from its first to its last token.
- RH5105-003 — clarified: it now refers to RH5105-005 as well as RH5105-004.

## Examples for the tests

- RH5105-005, withheld (one block, four methods):
  - `N`: first parameter, the join shifts it right;
  - `O`: first parameter, the join shifts it left (`(` at column 24);
  - `P`: a list of one such parameter;
  - `Q`: a later parameter on the `(` line spans lines.
- RH5105-005, kept: `R`, where the multi-line parameter starts a later line. It is laid out as one piece.
- Lead decision 7 also names a raw-string later line, and LF and CRLF. Those are for the tests and are not in the spec examples.
- **Correction to the auditor's "hold" list.** The auditor lists "a later parameter that shares the `(` line and spans lines" as holding. That is wrong in general. The auditor's `O` landed at 19/19 by coincidence of its columns. On HEAD 580a8e8, `apply-fix.sh RH5105` on `void Q⏎        (int a, int b = 3 +⏎                        4)` gives `3` at column 19 and `4` at column 17, which is torn. `void S⏎        (int a, int b = 3 +⏎                4)` gives `4` at column 9. So that shape is on the withheld side, as the lead's wording "a parameter that starts on the `(` line spans lines" already says (example `Q`). The test implementer must not write it as a holding case. The holding boundary is "a single-line parameter on the `(` line, followed by a multi-line parameter on a later line" (`R`).

## Examples checked

Fixtures are in `/tmp/sa10`, on HEAD 580a8e8.
- `scripts/compile-fixture.sh` on the inputs (`withheld.cs`, `kept.cs`) and the outputs (`kept_after.cs`, and the change doc's before `n_before.cs`): all compile. The first draft's `int b` without a default gave CS1737, so `N`, `O`, and the change doc example now use `int b = 0`.
- `apply-fix.sh --diagnostics-only RH5105`, LF and CRLF: the 4 marked spans in `withheld.cs` and the 1 in `kept.cs` are reported.
- RH5105-005 kept example `R`: `apply-fix.sh RH5105` on HEAD gives exactly the example's output under LF and CRLF.
- RH5105-005 withheld examples: the change is not built. On HEAD, the fix is offered and tears `N`, `O`, `P`, and `Q`, which is finding #1. "No fix" is the change.
- Change doc section 5, before output for `N`: `apply-fix.sh RH5105` in a worktree of main 8a963c3 gives exactly the shown single-gap output.
- `scripts/test.sh --project architecture`: 294/295. The only failure is `EveryRequirementOfAnEnforcedSpecIsCovered` for RH5105-005, which has no test yet. That test is the test implementer's job.

## Output questions

_None._ Withholding a fix for a rare class is not in question (lead decision 7).

## Internal choices

- **New requirement RH5105-005, not an amendment of RH5105-004.** RH5105-004 is about trivia in the list. This one has a different cause, and it needs its own test tag. Alternative: a second paragraph in RH5105-004.
- **Spec examples left out the raw-string member.** It has the same cause as `N`, and a raw string in an example adds nothing to the boundary. Lead decision 7 lists it for the tests.

## Follow-up candidates

_None._
