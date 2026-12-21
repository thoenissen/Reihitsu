Role: spec author
Commit: bd85ae3
Verdict: change doc written

The prompt carried the maintainer's answer, 7A, which is the recorded answer in `00-lead.md`. It carried no intended fix, suspected cause, or hoped-for verdict.

The answer is recorded in `sdd/changes/2026-12/async-arrow-join.md` in two places:
- **Decisions:** a new section, *A later line of the expression keeps its offset to the expression's first token*. It covers the lone-arrow input and gives `2);` under `1` in column 15. It also points to the block-body fallback of RH5110-003, *Code that cannot keep its lines*.
- **Alternatives considered:** a new entry for question 7, B (offset to the `=>`, column 12), rejected by the maintainer.

## Changed requirements

_None._ RH5110-003, *Behind the last clause*, already says this: "an expression with its first token", "wherever the `=>` and the expression were written … each on a line of its own". The tests already pin it too: `VerifyFixKeepsTheOffsetOfALaterLineToTheFirstTokenOfAnExpressionBehindALoneArrow` and `VerifySpecificationExampleOfAnExpressionBodyThatKeepsItsLinesMovesWithTheClause` both keep `2);` in column 15. Both agree with 7A, so neither changed.

## Examples for the tests

_None new._

## Examples checked

- The change doc's example column was checked by hand against the expected text of `VerifyFixKeepsTheOffsetOfALaterLineToTheFirstTokenOfAnExpressionBehindALoneArrow`. The `1` of `=> Foo(1,` and the `2` of `2);` are both in column 15.
- No build or test run: only the change doc's prose changed. No requirement ID, `Uses` row, or code owner changed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
