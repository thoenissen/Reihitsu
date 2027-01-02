Role: spec author
Commit: e6b6731
Verdict: change doc written

The amendment of the draft in `02-spec-author.md`; what is not named here is unchanged. The change doc `sdd/changes/2027-01/attribute-argument-lines.md` is `Status: Accepted`: output questions 1 to 5 stand under `Decisions`, each rejected option under `Alternatives considered`.

## Changed requirements

Every ID is new in this run, so "changed" means changed against the draft.

- RH5126-002 — changed: example `[A(/* c */ 1, 2)]`, not reported (answer 3A)
- RH5126-004 — changed: refers to RH5127-004 for the layout (decisions 1 and 2)
- RH5126-005 — changed: refers to RH5127-005 for the guard (decision 1); examples of a comment whose line the fix joins (no fix) and of directives inside an argument (fix) (answer 2A)
- RH5127-001 — changed: example of an interpolated string (decision 4)
- RH5127-002 — changed: the line break that ends a `///` comment counts (decision 3); interpolated strings named (decision 4); examples `[A(1, /// c⏎2, 3)]`, `[A(1, /// c⏎2)]`, and `[A(/* c */ 1, 2)]`
- RH5127-004 — changed: only the `Why` names RH5126-004
- RH5127-005 — changed: names a comment inside an argument whose line the fix joins or splits; examples of a split line (no fix) and of directives inside an argument (fix) (answer 2A)

RH5126-006 and RH5127-006 already stated answer 1A. Decision 5 changes no requirement; the change doc records it next to the shape answer it follows. The `Uses` rows of both specs are updated. No rule page, resource text, ledger line, or index row changed.

## Examples for the tests

RH5126-001, -002, -004, -005, -006; RH5127-001, -002, -004, -005, -006. RH5126-003 and RH5127-003 refer to the example of -001.

## Examples checked

Run against a new throwaway prototype of both rules in a separate worktree, now deleted; it used the existing layout call and guard of the RH5118 and RH5125 fixes. All 43 C# blocks of the two specs and the change doc were run, without markers, under LF and CRLF.

- `scripts/compile-fixture.sh`: 40 compile. The other three, the examples of RH5126-006, RH5127-006, and the change doc's file with a syntax error, are parsed only: CS1525 `Invalid expression term ';'`, as intended. `apply-fix.sh` answers `parse-error` there, so the missing report was not observed.
- `scripts/apply-fix.sh --diagnostics-only`: in the change doc, exactly the marked start positions of both rules. In each spec, exactly the marked start positions of its own rule. The other rule also reports in RH5126-004 (fourth list of the first example, last list of the second), RH5127-001 (second list, and the second list of the "other side" block), and RH5127-004 (second list). A test that runs one analyzer does not see these.
- `scripts/apply-fix.sh`: every input with an output gives exactly that output. The change doc's blocks that mix both rules give it in either order of the two fixes.
- Every list of the "no code fix is offered" blocks, run in a file of its own: `no-fix-offered`.
- A raw string over several lines as the first of two arguments, in a `for` header and in a tuple: one argument per line, as RH5127-004 and the change doc say.
- `scripts/test.sh --project architecture`: 372 passed, 3 failed. Every failure line names RH5126 or RH5127, for the types and tests that do not exist yet, as in `02-spec-author.md`.

## Output questions

_None._

## Internal choices

- RH5127 states the layout and the guard, and RH5126 refers to it, because decision 2 takes RH5127-004's wording. Alternative: RH5126 states them.
- RH5126-004 and RH5126-005 stay requirements of their own, so each keeps its examples and its tests. Alternative: one requirement that refers to both.
- In `[A(⏎int⏎.MaxValue, 1+2)]`, the example added to question 4, the question marked RH5126 only. RH5127 reports the list as well, by shape answer 2A, as it does `[A(int⏎.MaxValue, 1)]`. The change doc marks both; the fix's result is the one shown.
- The change doc said that a list in a `for` header or a tuple stands on one line. It now adds the case of an argument that has to keep a line break, because decision 2 made the short form stale.

## Follow-up candidates

None beyond those in `00-lead.md`.
