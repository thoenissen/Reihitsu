Role: spec author
Commit: c67fc1f (production code equal to `main` 9d4b0ff)
Verdict: change doc written

Written on the maintainer's answers 1A and 2A. Change doc: `sdd/changes/2026-12/rh5308-parenthesized-nested-conditional.md`, `Status: Draft`. The lead's prompt carried no suspected cause or intended fix.

## Changed requirements

- RH5308-001 — An operator that does not start its line is reported — changed: a nested conditional in parentheses is checked; "nested" and "outermost" are defined here
- RH5308-002 — An operator that starts its line outside its column is reported — changed: the columns of a nested conditional in parentheses
- RH5308-008 — An operator without its branch on its line is reported — changed: checks nested conditionals of both forms
- RH5308-003 — The diagnostic is on the first misplaced operator — changed: one diagnostic for the outermost conditional and all nested in it
- RH5308-004 — The fix lays out the conditional expression — changed: construct and parts
- RH5308-005 — The fix is withheld for a comment or directive behind an operator — changed: the outermost conditional decides
- RH5308-007 — The fix is withheld for a parenthesized branch in a `for` header or a tuple — retired

No ID is added, so `requirement-ids.txt` and `specs/README.md` stay as they are. FMT-BREAK-018, FMT-INDENT-020, and SHARED-FIX-013 agree with the change and keep their text. No other spec example shows a construct the change makes stale.

## Examples for the tests

RH5308-001, RH5308-002, RH5308-003, RH5308-004, RH5308-005, RH5308-008. Existing tests that lock the old behavior in, among them those tagged RH5308-007 in `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyJoinedConstructTests`, have to be updated or retagged; the coverage check fails while a test tags the retired ID.

## Examples checked

The change was tried in a disposable clone outside the repository, never committed, to run the examples; it is no proposal for the implementation. "Diagnostics" means the spans of `scripts/apply-fix.sh --diagnostics-only RH5308` equal the markup, "fix" that the diff of `scripts/apply-fix.sh RH5308` equals the block behind the example; diagnostics and statuses under LF and CRLF, the text of the fix result under LF.

- All 23 inputs and 11 fix results of `RH5308.md`: `scripts/compile-fixture.sh` reports 0 errors.
- RH5308-001 (3), RH5308-002 (2), RH5308-003 (2), RH5308-008 (2): diagnostics match, on the clone.
- RH5308-004 (10): diagnostics and fix match, on the clone.
- RH5308-005 (4): diagnostics match; no fix is offered for the first two; the fourth's fix matches; the third is fixed, and the spec shows no result for it.
- Change doc, changes 1 to 6: each *before* is the output of the code on this branch, each *after* that of the clone; all inputs compile. A fragment without its class was run inside one.
- Neighbours run on the clone and converged: comments inside the parentheses in front of the condition, behind it, and in front of `)`; line breaks behind `(` and in front of `)`; a comment that spans lines behind `(`; branches that are a lambda with a block or an array creation; a nested conditional in the condition. A `#region` inside the conditional withholds the fix, before and after. `scripts/format.sh` on them is stable on a second pass.
- `scripts/test.sh --project architecture`: 366 of 367 pass. `EveryRequirementReferenceNamesAnActiveRequirement` fails on the retirement alone: eight tests in `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyJoinedConstructTests` and one in `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests` tag RH5308-007. The test implementer retags or updates them.

## Output questions

The answers 1A and 2A cover changes 1 to 6 of the change doc: 1, 2, and 3 are the shown outputs; 4 and 5 are "one fix that lays out all of it"; 6 follows the reason of 2A (the form with parentheses behaves like the one without, whose fix is withheld for this input today). They do not cover the rule page.

**1 · RH5308 · Conditional expressions should be formatted correctly — the rule page**

Input: the last sentence of *Description* on `documentation/rules/RH5308.md`.

Before (`main`):

```text
A conditional that fits on a single line is never reported.
```

After, A (recommended):

```text
A conditional that is itself a branch, with or without parentheses around it, is checked in the same way, even when it fits on a single line. A conditional that fits on a single line as a whole is never reported.
```

After, B: the page stays as it is.

Why A: with the new report, a reader whose one-line `(b ? 1 : 2)` is reported would find the page saying that this never happens.

Nothing in the tests depends on the answer; the page and the change doc are written on A. Requirement: RH5308-001.

## Internal choices

- RH5308-001 takes the term "nested" from FMT-BREAK-018 and defines "outermost" next to it; the other requirements refer to it. Alternative: keep "is itself a branch" and add the parentheses to each requirement.
- RH5308-007 is retired, not narrowed: a nested conditional in parentheses is never formatted alone any more, so no input is left for it. Its example of an argument and an operand that are joined moved to RH5308-004.
- `documentation/cognitive-complexity.md` holds one example with a one-line conditional in parentheses inside a wrapped one (`Pick`), which RH5308 now reports. It stays: the page explains a score, its comments need the layout, and the example above it already violates RH5308 today.
- No resource text changes: title, message, and fix title fit the new form.

## Follow-up candidates

_None._
