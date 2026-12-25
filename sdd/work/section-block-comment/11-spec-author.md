Role: spec author
Commit: 480ae3b
Verdict: change doc written

Repair round 1, documents only: findings 1 and 2 of `10-spec-checker.md`, as decisions 10 and 11 settle them. The change doc stays `Accepted`.

## Changed requirements

- FMT-BREAK-002 — Braces start their own line — changed: it points to FMT-BREAK-103 for the opening brace of a block that is the first statement of a switch section, behind a comment (finding 2).

Change doc:

- Entry 1 lists the kept whitespace in front of a comment and between two comments, with an example for spaces and a line for a tab (finding 1).
- *Decisions* says that FMT-SPACE-001, FMT-SPACE-046, and FMT-TAB-001 decide that spacing.
- The sentence that called every *after* not built yet is corrected.
- `Affected requirements` and *What* name FMT-BREAK-002.

One member of finding 1 is new: two comments without a space between them. `/* f⏎g *//* h */ {` got a space between the comments on `main` and now stays glued. FMT-SPACE-046 (*Between two comments*) asks for that, and `A();` in the brace's place gives the same, so decision 10's reason covers it. It is `case 3` of the new example.

## Examples for the tests

None required. The new example of entry 1 can seed a row for spaces, for whitespace between two comments, and for glued comments; `05` to `10` name only a row for the tab.

## Examples checked

Branch and `origin/main` (c0c1e29, worktree since removed), LF, two runs of `scripts/format.sh`; the second run changed nothing.

- Entry 1, first example: `main` gives the *before*, the branch gives the *after*.
- Entry 1, new example: the same, and the *after* is left unchanged; CRLF checked on the branch. The input, both outputs, and the tab case compile (`scripts/compile-fixture.sh`).
- Entry 1, tab: `case 1: /* a` on `main`, four spaces behind the colon on the branch.
- Entry 2, `scripts/apply-fix.sh RH3202`: LF and CRLF, the *before* on `main` and the *after* on the branch; the formatter leaves the *after* unchanged.
- FMT-BREAK-103, both examples: the branch gives the output shown.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

The formatter drops the final line break of a file; the comparisons ignore it.

## Output questions

_None._

## Internal choices

- The spacing is part of entry 1, not an entry of its own, because it occurs only in that gap; the alternative renumbers entry 2.
- FMT-BREAK-103 does not restate the spacing, because FMT-SPACE-001 owns it.

## Follow-up candidates

_None._
