Role: spec author
Commit: c72af17
Verdict: change doc written

The maintainer answered 1A, and the lead widened the lane to behavior-change (`00-lead.md`, decisions 1 and 2). This draft covers all three items of thoenissen/Reihitsu#1606. The change doc `sdd/changes/2026-12/rh3201-comment-at-line-start-keeps-indentation.md` (`Status: Draft`) records answer 1A under `Decisions`. No rule page changes: the normal case of RH3201, RH3001, RH3005, RH3101, and RH3105 is unchanged, so `documentation/rules/` is not touched.

## Changed requirements

- RH3201-008 — A comment at the start of a line keeps the line's indentation — added (new behavior, change doc).
- RH3201-005 — The fix removes the comment — clarified: where code touches the comment on both sides, the fix removes the comment alone unless RH3201-006 withholds it (`return 1/**/+a;` → `return 1+a;`, decision 2).
- RH3201-007 — A comment directly in front of a token keeps the whitespace before it — clarified: the rule also holds when another comment follows the reported comment directly (`return /**//**/a;` → `return a;`, applied once per comment and with Fix All).
- RH3001-007 — A fix that would parse as a generic name is withheld — clarified: names the safe side (`G <= A`, `G < A + 1` in front, and the `G > A` already tested) and the output, which is the comparison in parentheses behind the operator.
- RH3005-008 — A swap that would parse as a generic name is withheld — clarified: names the safe side (`B > 7`, `B >= (7)`, `G + 1` between the operators).
- RH3101-005 and RH3105-005 — A fix that would parse as a generic name or a cast is withheld — clarified: names the safe side (`D > 7`, `D < (7)`, `B + 1` between the operators).

The ledger gains `RH3201-008`.

## Examples for the tests

- RH3201-008: the four-method example (`/**/x++;`, `/* */ x++;`, the multi-line `/*` … `*/x++;`, `/**/ // note`) and the column-0 example. All of them are reported today. The fix result differs until the implementer builds it.
- RH3201-005: the `return 1/**/+a;` example.
- RH3201-007: the two-adjacent-comments example, for both the single fix and Fix All. Fix All is not run by `apply-fix.sh`, so the test has to establish it.
- RH3001-007, RH3005-008, RH3101-005, RH3105-005: the new safe-side example block of each. Each statement in a block is worth its own small test.

Tests that already pin a safe side: `NegationAfterGreaterThanWithoutALessThanInFrontIsFixed` (RH3001-007, `G > A`) and `ConstantLeftArgumentWhoseSwapStillReadsAsAComparisonIsFixed` (RH3005-008, `B > 7`). RH3101-005 and RH3105-005 have no generic-name safe-side test today. Only their cast safe side is covered (`Parenthesized…FollowedByABinaryOperatorIsFixed`).

## Examples checked

I extracted every added C# block into `/tmp/ex/<rule>/{in,out}` with the markup stripped. I ran `scripts/apply-fix.sh <rule>` on the inputs and on the outputs, and `scripts/compile-fixture.sh /tmp/ex`. All 16 blocks compile.

- RH3001-007: `fixed`. The diff is the example's output, under LF and CRLF. The output has no diagnostic.
- RH3005-008: `fixed`. The diff is the example's output. The output has no diagnostic.
- RH3101-005: `fixed`. The diff is the example's output. The output has no diagnostic.
- RH3105-005: `fixed`. The diff is the example's output. The output has no diagnostic.
- RH3201-005 (`return 1/**/+a;`): `fixed`. The diff matches. The output has no diagnostic.
- RH3201-007 (`return /**//**/a;`): `fixed` in 2 iterations. The diff matches. The output has no diagnostic.
- RH3201-008 column 0: `fixed`. The diff matches.
- RH3201-008 four-method example: reported and `fixed`, with today's output (`x++;`, ` x++;`, `x++;`, ` // note` in columns 0 and 1). That is the change doc's *Before*, not the example's output, since the change is not built yet. The output block has no diagnostic and compiles.
- Change doc's second visible block (`/**/ // note`, `/**/ /**/x++;`, `/**//**/x++;`): I ran it as `/tmp/rh3`. Its *Before* is today's output.

`scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, reporting only `RH3201-008: no test covers it`, which is expected until the test implementer adds the test.

## Output questions

_None._

Two shapes in the change doc's second visible block were not in the question: `/**/ // note` and `/**/ /**/x++;` or `/**//**/x++;` at an indented line start. Today they give ` // note` in column 1 and `x++;` in column 0. I placed them under answer 1A as the answered pattern, because its reason ("the comment is removed and nothing else on the line moves") gives exactly one output for each: the indentation stays. The lead decides whether that holds and records it next to answer 1A.

## Internal choices

- Item 1 is written as a clarifying paragraph and example inside each existing generic-name requirement, not as new requirements. Both sides of the qualifier belong to one decision. Alternative: four new requirements.
- The RH3201-008 condition is stated by cause: only spaces and tabs before the comment on its first line, and anything other than spaces and tabs after it on its last line. So it covers a following comment as well as code. Alternative: code only, which would leave `/**/ // note` to today's column-1 output.
- RH3001-004 still opens with "a negation whose `!` is not the next token after a `>`". I left it unchanged. The output behind `>` is now stated in RH3001-007's safe side, and both rows are tested. Alternative: drop the qualifier from RH3001-004. That rewords a requirement outside the issue.

## Follow-up candidates

_None._
