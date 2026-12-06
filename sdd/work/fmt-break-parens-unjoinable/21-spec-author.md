Role: spec author
Commit: b085bad with the merge of origin/main daee5b5 (#2133) in progress in the working tree; the two spec conflicts are resolved there
Verdict: spec written

## Changed requirements

- RH5308-001 — An operator that does not start its line is reported — merged (both sides clarified it). The normative text is #2133's: a conditional "that is itself the `true` or the `false` branch" is checked with the conditional that holds it; an outermost conditional on one line is not reported, whatever its branches hold; and one that lies inside a branch (in parentheses, in an argument, in a lambda) is outermost itself. That text already says what this run's clarification said: a conditional in parentheses is checked as a conditional of its own. So I dropped this run's semicolon clause. I also dropped the old last sentence ("on one line that contains no nested conditional"), which #2133 broadened. Kept from this run: the Why sentence that points at FMT-INDENT-020 (a conditional in parentheses is a stair of its own). The example keeps #2133's `w`, `v`, `u`, and `t`, plus this run's case renamed from `w` to `s` (`var s = a ? (b ? 1 : 2) : 3;`). The paragraph below the example gets a sentence for `s`.
- FMT-BREAK-018 — Why only — merged. This run's sentence on parentheses around a branch is kept. The RH5308 sentence is #2133's, which points at RH5308-001 instead of restating it. The merge leaves the normative text unchanged (#2133 did not touch it).
- `line-breaks.md` Uses row — union of both sides: this run's FMT-INDENT-020 and #2133's RH5308-001.
- Change doc `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md` — wording only; Status stays Accepted. Two places changed: the RH5308 bullet under *What*, and the section *RH5308 and a conditional in parentheses*. Neither says any more that RH5308-001 uses the word "nested", because RH5308-001 now says "itself the branch" and "outermost". Both now say that a conditional in parentheses is outermost itself, and that FMT-BREAK-018's "nested conditional" is a different term.

## Examples for the tests

RH5308-001, the merged example. The `s` line is this run's existing case; `t`, `u`, `v`, and `w` are #2133's. There is nothing new to derive: both sides' tests already cover their own lines.

## Examples checked

- RH5308-001 merged example, with the markup removed, in `/tmp/rh5308fx`. `scripts/compile-fixture.sh`: compiles. `scripts/apply-fix.sh RH5308` on the branch's analyzer: 3 iterations, and the fix changes exactly `x`, `y`, and `u`, the three marked conditionals. `z`, `w`, `v`, `t`, and `s` are untouched, so none of them is reported. Matches the example.
- `scripts/test.sh --project architecture` cannot build in the working tree while `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.cs` still has conflict markers (CS8300). I ran it on a copy of the working tree (`/tmp/rhcopy`) with only that file taken from origin/main: 282 passed, 0 failed. The test implementer re-runs it on the real resolution.

## Output questions

_None._ For every input either side names, the two sides give the same output:
- `a ? (b ? 1 : 2) : 3` on one line. This run: the conditional in parentheses is checked on its own, so it is not reported. #2133: an outermost conditional on one line, not reported.
- `a⏎? 1⏎: (b ? 2 : 3)` (#2133's `t`). This run: the conditional in parentheses is not nested for RH5308, so it is checked on its own; it is on one line and is not reported. #2133: not reported. Same output.
- `a⏎? 1⏎: b ? 2 : 3` (#2133's `u`): both sides report it at the inner `?`.
- `a ? 1 : b ? 2 : 3` and `a ? b ? 1 : 2 : 3` on one line: this run did not change RH5308 for these. #2133 writes down that they are not reported today (maintainer answer A on #2129).
- The formatter spreads both the parenthesized and the bare nested forms (FMT-BREAK-018, this run). RH5308 does not report them, and the merged FMT-BREAK-018 Why says this is allowed (P11).

## Internal choices

- Took #2133's RH5308-001 normative wording over this run's. It already includes this run's clarification and covers more one-line conditionals (the maintainer answered this on #2129). Alternative: keep both sentences, which would state the parenthesized case twice, once in each vocabulary.
- Renamed this run's example variable from `w` to `s`, so #2133's `w` keeps the name it has on main.

## Follow-up candidates

_None new._ One note for the lead: this run already filed a follow-up because RH5308 does not report `a⏎? (b ? 1 : 2)⏎: 3`. That follow-up would now also change #2133's `t` line in the RH5308-001 example, which states today's non-report explicitly. It may be worth adding that pointer to the follow-up issue, but it raises no new question.
