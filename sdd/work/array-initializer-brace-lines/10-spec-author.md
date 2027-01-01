Role: spec author
Commit: 08fa99c
Verdict: spec written

10A is stated in RH5310-007, and is case 10 with decision 10 of the change doc. The change doc stays `Accepted`; its count of decided cases is now ten. `documentation/rules/RH5310.md` is unchanged, because unfinished code is a corner case.

The prompt and the handovers carried no intended fix I had to ignore.

## Changed requirements

- RH5310-007 — Each written brace of an initializer with a missing brace is reported — changed. Such an initializer also spans several lines when its closing brace is missing and the token behind its last written token stands on a later line. The sentence on what the compiler reads now names the code an initializer holds as well.

RH5310-003 is unchanged and agrees: it decides an initializer with both braces by their lines, and RH5310-007 states when one with a missing brace spans several lines. No other statement of the two documents is made wrong by 10A.

## Correction to `09-spec-author.md`

`09` describes the array in `var a = new[] { 1, 2⏎var b = 3;` as standing on one line. The compiler reads it differently (syntax tree printed with Roslyn 5.13.0): the elements are `1`, `2`, `var`, and `b = 3`, and the missing brace stands in front of the `;` of the second line. The first condition of RH5310-007, a line break inside the written code, therefore already covers the input shown in question 10. The second condition covers a next line that the compiler does not read as elements, such as `return;`, `if`, `for`, or a lone `;`. The output is the one of 10A in both cases, so nothing visible is open.

## Examples for the tests

- RH5310-007, the second block: `a` (first condition) and `e` with its second row (second condition) reported; `c`, `d`, and the first row of `e` not. Only `e` pins the second condition.
- RH5310-007, the third block: the array as the last statement of a method.
- RH5310-007, the first block: unchanged, `a` to `d` reported, `e` and `f` not.

## Examples checked

All are parsed only: `apply-fix.sh` answers `parse-error` (run on the first draft of the second block and on the final form of the others), so no fix is offered, and `compile-fixture.sh` prints the errors below. The diagnostics were run with `apply-fix.sh --diagnostics-only` in a scratch copy of the repository outside it, in which the analyzer has no early return for a missing brace and marks no missing one, and the runner does not refuse a parse error. LF and CRLF agree.

- RH5310-007, first block: reported spans equal the markup (6).
- RH5310-007, second block: reported spans equal the markup (3). Errors: CS1003 and CS0103 from the line below `a` being read as elements, CS1513 behind it, at `c`, and twice at `e`, CS1002 at `e`.
- RH5310-007, third block: reported spans equal the markup (1). Errors: CS1002 at the method's brace, CS1513 at the end of the file.
- Change doc, case 8 (5) and both blocks of case 10 (1 each): reported spans equal the markup. Errors of case 10: the same kinds as above.
- Further shapes, each in front of `var z = 3;` on a later line, all reported: a trailing comma, a comment behind the last element, a blank line, a directive line, and `int[] a = { 1, 2`. Not reported: `new[] 1, 2 };`, which lacks the opening brace, and `{ 1, 2` at the end of a file without a line break.
- RH5305 reports `List<int> a = [1, 2` in front of a further line, as decision 10 says.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test is tagged RH5310-007 yet.

## Output questions

_None._

## Internal choices

- The case extends RH5310-007 by a condition; alternative: a requirement of its own, which would split the statement of when such an initializer spans several lines.

## Follow-up candidates

_None._
