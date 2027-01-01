Role: spec author
Commit: c3fc6fa67305016b21c6fc2193e808174d11f859
Verdict: spec written

Repair of finding 1 of `08-spec-checker.md`, after the merge of `origin/main` (0b87500) in df053f2. The prompt carried no intended fix beyond the finding's own suggestion.

## Merge

- One conflict, the `Uses` line of `sdd/specs/shared/code-fixes.md`: main's line, with this branch's RH5011-010, RH5122-004, and RH5123-004 added. No conflict in a file of another role.
- SHARED-FIX-021 against this run's specs: no contradiction, no change needed. It looks at the trivia that holds the reported position; RH5122 and RH5123 report positions on tokens, so it never withholds their fixes. Skipped text inside the gap they rewrite withholds them through SHARED-FIX-003, and the code does that, because it accepts a gap of whitespace only (read, not run: such an input does not parse without an error). The fixes of RH5011 and RH5405 to RH5407 are registered through the same base class, which applies SHARED-FIX-021, in their Fix All too.
- The branch builds without warnings after the merge.

## Changed requirements

- RH5122-004 — changed: it states the column of a label that a fix moves without laying out the label's `switch` statement. A fix that lays out the whole `switch` through the formatter is not covered; an example with the RH5301 fix shows that side. `Uses` gains RH5301-004.
- SHARED-FIX-007 — changed: the departure has the same scope, and every other fix that puts a label on a new line follows the requirement without a departure.
- Change doc `sdd/changes/2027-01/switch-label-own-line.md` — corrected in the header row, *What*, *Why*, and the decision on the four fixes: the maintainer's decision is now the column only, and the list of the four rules, with its scope, stands as a fact in a paragraph of its own. No listed visible output change is added or altered; the results of the formatter-based fixes do not change in this run.

RH5011-010, SHARED-BRACE-002, RH5123, and the rule pages do not make the claim and are unchanged.

The scope is the cause the code decides by, not "moves only the label": the brace fixes move the body as well.

## Evidence for the scope

Every fixable rule (251) was run with `apply-fix` over 12 fixtures with one-line `switch` statements in lambdas, initializers, members, and embedded statements, and over 40 fixtures with a label behind another kind of statement (3 of the 40 do not compile, CS0163). Labels came to start new lines only in the results of:

- RH5122, RH5011, RH5405, and RH5407, which leave the rest of the `switch` as written (RH5406 had no matching fixture here; it shares SHARED-BRACE-002);
- RH3202, RH3203, RH3205, RH3206, RH3208, RH5201, RH5206, and RH5301, and RH5205 on a fixture of its own. In the results read (RH5201, RH5205, RH5206, RH5301), the whole `switch` is laid out.

## Examples for the tests

None needed. The new example shows output that exists and that the RH5301 fix owes to RH5301-004; no expected value of an existing test changes.

## Examples checked

- RH5122-004, new example: `scripts/compile-fixture.sh` — both blocks compile; `scripts/apply-fix.sh RH5301` — the result is the example's, and the reported span matches; `--diagnostics-only RH5122` on the result — nothing reported; `scripts/format.sh` on the result — only the line break at the end of the file differs.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.
- `scripts/test.sh --project analyzer`, filtered to RH5122, RH5123, RH5011, RH5405 to RH5407, the skipped-text tests of main, and the embedded-statement rule tests: 760 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The change doc names three of the formatter-based fixes as examples, not as a list; the scope is stated by the cause.

## Follow-up candidates

- None. Finding 2 (the class summary of `BlankLineCodeFixUtilities`) is the implementer's; the scope to repeat there is "a label that a fix moves onto a new line without laying out its `switch` statement".
