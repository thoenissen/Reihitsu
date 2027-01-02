Role: spec author
Commit: 8e5e6030 — the tree the changes were written on; they are in the commit of this handover
Verdict: change doc written

The maintainer's answers 1A to 4A are in the change doc, which is now `Accepted`, and in the spec; decision 3 of `00-lead.md` is carried out. RH6028 is still provisional. The rule page is unchanged: answer 3A keeps it as drafted, and the cases of answers 2A and 4A are corner cases it does not list.

## Changed requirements

Every requirement is new in this run; the changes are against the draft `a504310`.

- RH6028-001 — A constraint-clause colon without exactly one space on a side is reported — changed: also when no constraint is written behind the colon (4A)
- RH6028-002 — One space on a side, a line break, a comment, or a colon that is not written is not reported — changed: a colon the parser fills in as a missing token is not reported (4A); title extended
- RH6028-004 — The fix puts one space on each reported side — example added for `where T:{}` (4A); the statement is unchanged
- RH6028-005 — A comment or directive on a side the fix does not change keeps the fix — clarified: a comment on a line the fix changes withholds it (SHARED-FIX-017), with an example without a fix (decision 3, 2A)
- RH6028-003 — unchanged

`Uses` gained SHARED-FIX-017. Change doc: the entry "A colon or a constraint that is not written" is new under *Visible output changes*, the entry about a comment on the colon's line also shows `where T:/* c */ class`, *Decisions* records the four answers, and *Alternatives considered* lists the options not chosen. Answer 1A needed no change to the spec.

## Examples for the tests

RH6028-001, RH6028-002, RH6028-004, RH6028-005; RH6028-003 points at RH6028-001.

## Examples checked

"Prototype" is the throwaway clone of `01-spec-author.md`, in which RH6021 stands for RH6028; for this round it also skips a missing colon. Only the new examples were checked; the others are as in `01-spec-author.md`.

- RH6028-002 (`where T{}`, `where T  class`) — a throwaway verifier test on the prototype, LF only: no diagnostic. Parsed only: `scripts/compile-fixture.sh` prints CS1003 and CS1031 for the first clause and CS1003 for the second.
- RH6028-001 and RH6028-004 (`where T:{}`), and the change doc's entry with both classes — a throwaway verifier test on the prototype, LF only, with the change doc's two classes: one diagnostic, on the colon; the fix gives `where T : {}` and leaves `where T{}` as written. Parsed only: CS1031.
- RH6028-005 (`where T:/* c */ class`, `where T /* c */:class`, `where T:class // note`) — `scripts/apply-fix.sh`, LF and CRLF: three diagnostics, each on the colon, no fix offered. Compiles.
- `scripts/apply-fix.sh` refuses a fixture that does not parse, so the examples without a colon or a constraint need a verifier test with the compiler diagnostics turned off.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed, the same three as before, which fail until the rule and its tests exist: `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, `EveryRequirementOfAnEnforcedSpecIsCovered`.

## Output questions

_None._

## Internal choices

- The missing colon is a sentence of RH6028-002, as the skeptic recommended, not a requirement of its own. Alternative: RH6028-006.

## Follow-up candidates

_None._
