Role: spec author
Commit: e0485a2c584da1ec48eb268f361deb4378364bb4
Verdict: spec written

Amended for batch 3 and the second hint of `09-auditor.md`: `sdd/specs/analyzer/RH5119.md`, `sdd/specs/requirement-ids.txt`, and `sdd/changes/2026-12/extern-alias-line-rule.md` (stays `Accepted`: every listed change is answered or follows an answer's reason, see *Internal choices*). The rule page, the package README, and the specs index are unchanged: these are corner cases with a compiler error. No prompt or handover carried an intended fix.

## Changed requirements

- RH5119-001 — An extern alias directive on the line of the header element in front of it is reported — clarified: a directive behind a directive without its semicolon is not reported (3, 1A); one example added
- RH5119-005 — An `extern` keyword without the `alias` keyword is not an extern alias directive — added (3, 2B)

RH5119-002, -003, -004, and SHARED-USING-010 are unchanged. RH5119-005 states how SHARED-USING-010's "first directive" reads for such an `extern`.

## Examples for the tests

RH5119-005 (all), and the new last example of RH5119-001.

## Examples checked

`scripts/apply-fix.sh` refuses inputs with parse errors, so all C# blocks of the spec and the change doc (61) ran through a harness outside the repository, with the Release analyzer and fix at the head (LF only; a fixed block was compared by eye with the result of applying the last diagnostic's fix, for the new examples only).

- RH5119-001, the new example — nothing is reported for `Y`, as the example shows. Parsed only: CS1002, CS0430.
- RH5119-005, `extern alias ;` — matches today's diagnostic and fix result. Parsed only: CS1001, CS0430.
- RH5119-005, not built yet, so today's output differs:
  - `namespace N; extern class C` and `extern alias X; extern class C` in a block namespace: `extern` is reported. Parsed only: CS1003, CS1001, CS1002, CS0430.
  - `namespace N; extern X; extern alias Y;`: both are reported. Parsed only: CS1003, CS0430.
  - `extern X;` on the first line of the block: `Z` is reported as the example shows, but the fix writes no indentation instead of two spaces. Parsed only: CS1003, CS0430.
- Every other marked example of the spec — the reported spans still match.
- The corrected sentence of the change doc — `namespace ; extern alias X;`, and `extern alias ; extern alias Y;` in a namespace: reported, the fix is offered, and it changes only the whitespace of the gap.
- In a file, the parser makes no extern alias directive of an `extern` without `alias`: `extern alias X; extern class C { }`, `extern alias X; extern Z;`, and `extern alias X; extern` report nothing today.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed, `EveryRequirementOfAnEnforcedSpecIsCovered`, because RH5119-005 has no test yet. Three wording changes in `Why:` and in the change doc followed the run; they touch no ID or code owner.

## Output questions

_None._

## Internal choices

Three outputs that the maintainer was not shown follow from the reason of 2B ("there is no extern alias directive"), as an answered pattern; the lead records them next to the answer or asks:

- `namespace N; extern X; extern alias Y;` — `Y` is not reported, because what stands in front of it is not an extern alias directive (batch 1, 1A names only a directive or the namespace's head). Alternative: `Y` stays reported, as today.
- `extern X;` as the first line of a block does not give the indentation; the first directive with `alias` does (batch 2, 1A: the block's first extern alias directive). Alternative: the line of `extern X;` decides, as today.
- `namespace N; extern alias ;` and `namespace N; extern alias X` (no semicolon) stay reported: the `alias` keyword is there.

The boundary is stated by its cause, the missing `alias` keyword, so it also covers a misspelled keyword (`extern alais X;`) and an unfinished line (`extern`).

2B is a requirement of its own, because it has another reason than RH5119-001. Alternative: a sentence in RH5119-001.

## Follow-up candidates

_None._
