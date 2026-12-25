Role: spec author
Commit: b300850a
Verdict: spec written

Repair round 1, first hint of `10-auditor.md` (decision 8). The prompt gave the wanted result, "the output stays what `main` and the head write today"; that is decision 8, and it was checked, not assumed.

## Changed requirements

- FMT-BLANK-026 — In the gap in front of a member, a header element, or a switch section, a directive stays with the code it guards — clarified: behind the using block, the blank line above a comment directly behind the last using directive is FMT-BLANK-011's and is inserted in front of a whole conditional group as well. One example added.
- FMT-BLANK-011 — not changed; its text already asks for this blank line.

Change doc: one sentence under *What* and one case under *Cases that follow from these answers*. No visible output change is added. No ID, ledger, or rule page changes.

The gap does not exist behind the head of a file-scoped namespace. A comment directly behind the head has no `#if` of a whole group above it, so FMT-BLANK-026 itself asks for the blank line there. A comment below the group has a directive directly above it or above the directives in front of it, so FMT-BLANK-011 asks for none.

## Examples for the tests

- FMT-BLANK-026, the new example (*a comment directly behind the last using directive*).

## Examples checked

- FMT-BLANK-026, the new example: `scripts/format.sh --force` turns its input into its output and leaves the output as it is; `scripts/compile-fixture.sh`: 2 of 2 compile.
- 11 more fixtures outside the repository, on the head: behind the using block, a `//` and a documentation comment above a group, with a directive between, with a second comment below that directive, a comment only below the directive, and an `#endif` whose `#if` stands above the using directive; behind the head, the mirrored shapes. Only a comment directly behind the using directive gets the additional blank line. A second pass changes nothing; inputs and outputs compile.
- `main` was not run here. That it writes the same rests on the audit's first hint.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._

## Internal choices

- The exception stands in FMT-BLANK-026 as a pointer to FMT-BLANK-011, not as a second MUST, so the rule keeps one owner. Alternative: an exception in FMT-BLANK-011, which would change today's output.

## Follow-up candidates

_None._
