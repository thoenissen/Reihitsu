Role: spec author
Commit: 2c0afee
Verdict: spec written

This round amends the draft after the skeptic. It covers decisions 2 and 3 in `00-lead.md` and the maintainer's batch 2 answers (2A, 3A), and it accepts the change doc. The prompt carried no intended fix or verdict.

Files:
- `sdd/specs/analyzer/RH5111.md`: RH5111-005 and the `Uses` row.
- `sdd/changes/2026-12/rh5111-fix-guard-span.md`: now `Status: Accepted`.
- The rule page is unchanged, for the reason given in 02.

## Changed requirements

RH5111-005 is changed again (same ID and title).

**Decision 2.**
- The fix's own guard now covers only the gap in front of the `=`: the trailing trivia of the token in front of the `=` (the target's last token for every construct kind) and the `=`'s leading trivia.
- The gap behind the `=` is stated by reference: FMT-UNSUP-020 refuses it, and SHARED-FIX-010 then withholds the fix. The requirement adds no guard of its own for that gap.
- `Why` now says that only the gap in front needs the fix's own guard, because the formatter carries that gap but does not join across it (FMT-BREAK-016).

**Decision 3.**
- The third paragraph states the principle: "outside the two gaps around the `=`".
- Positions are listed only as examples, with the added sentence "the list explains the principle and does not limit it".
- The list gains attribute lists and the type in front of the target.

**Answer 2A.**
- New example: a comment line inside the target of an assignment behind a conditional access (the skeptic's fixture 21, with its classes `A` and `D`).
- The fix gives `.C` and `// c` in the `?` column (RH5111-006), with the blank line from FMT-BLANK-011 above the comment.

**`Uses` row.** It gains FMT-UNSUP-020 and FMT-BLANK-011.

**Change doc.**
- `What` names the split: the fix's own guard covers the gap in front, and FMT-UNSUP-020 with SHARED-FIX-010 covers the gap behind.
- `Visible output changes` gains fixture 21 and its two variants, the end-of-line comment and the `#pragma`, with before and after.
- The boundary list says that a comment in front of the `=` stays supported syntax (answer 3A).
- `Decisions` gains four sections: D2, D3, answer 2A, and answer 3A.
- `Alternatives considered` gains three entries: a fix guard over the gap behind the `=` as well, declaring the gap in front unsupported, and withholding the fix for the conditional-access case.

## Examples for the tests

RH5111-005, every example. Two matter most:
- The new conditional-access example. It is the expected output of the flipped test `VerifyNoFixIsOfferedForAnAssignmentBehindAConditionalAccessWithACommentLineInFrontOfTheWrappedMember`.
- The change doc's two variants. These are the expected outputs of `…WithACommentBehindTheBinding` and `…WithADirectiveInFrontOfTheWrappedMember`.

These three tests flip, and so does `VerifyConditionalDirectiveInTheJudgedSpanOrInsideTheValueWithholdsOnlyTheFix` (03-skeptic.md §1). The skeptic's §2 table and §4 list the remaining cells.

Under D2, the gap behind the `=` is withheld through FMT-UNSUP-020, and RH5111 tests there keep passing unchanged.

## Examples checked

Fixtures are in `/tmp/sa04/`, outside the repository. "Under B" means `scripts/apply-fix.sh` run from the spec author's scratch copy `/tmp/rh5111/repo`. That copy guards both gaps, which gives the same output as D2 because FMT-UNSUP-020 refuses the gap behind the `=`.

- **RH5111-005, conditional access, comment line (`in/21.cs`).**
  - `compile-fixture.sh`: compiles.
  - `apply-fix.sh` on HEAD: `no-fix-offered` (LF, CRLF).
  - Under B: `fixed`, 1 iteration, LF and CRLF. The diff matches the example: a blank line, then `// c` and `.C = 5;` in column 9.
  - `format.sh` run twice on a copy: the same body, and idempotent.
- **Change doc variants (`in/22.cs`, `in/23.cs`, and `v/2223.cs` with both in one method).**
  - All compile.
  - `no-fix-offered` on HEAD.
  - Under B: `fixed`, LF and CRLF. 2223 takes 2 iterations, one per diagnostic.
  - The result equals `format.sh`: `.C = 5;` in column 9, with no blank line.
- **All other examples are unchanged** in text and outcome from 02-spec-author.md.
- **`scripts/test.sh --project architecture`:** 282 passed.

## Output questions

_None._ Batch 2 is answered (2A, 3A) and carried into the spec and the change doc.

## Internal choices

- I referenced FMT-BREAK-016 in `Why` for "the formatter carries the gap in front of the `=` but does not join across it". It names the joins in front of the operator, which keep FMT-BREAK-001's refusal. The alternative was to cite FMT-BREAK-001, which is not in `Uses`.
- I placed the conditional-access example in RH5111-005, not RH5111-006. The question it answers is whether the fix is withheld. RH5111-006 is referenced for the layout.
- In the spec I showed only the comment-line case, the one that adds a blank line. The two variants are in the change doc, as the test seeds for the other two flipped tests. The alternative was three spec examples.

## Follow-up candidates

_None new._ The `00-lead.md` follow-up (decision 5) stands.
