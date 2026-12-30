Role: spec author
Commit: 8e827b5 (production code as on `b670827`)
Verdict: spec written

The third batch's answer and decision 8 are in the specs; `sdd/changes/2026-12/attribute-list-in-front.md` is `Status: Accepted`. No requirement ID was added. Everything in 04-spec-author.md that is not named here still holds.

## Changed requirements

- FMT-BREAK-006 — One statement per line — changed: an empty statement behind another statement, an empty one included, stays; two new examples (block and switch section; top-level code). Decision 8, correction 1: its last sentence now speaks of the first top-level statement "that is not empty".
- FMT-BREAK-035 — The first statement of a switch section starts its own line — changed: the statement behind an empty first statement starts its own line unless it is empty too.
- SHARED-ATTR-032 — The separate-line fix breaks the line in front of the list — changed. Correction 2: where the fix of a later list breaks in front of the member's first list, a comment on the line of that first list's `[` withholds it. Correction 3: skipped text in front of the first list withholds the fix of a later list too, where that fix breaks the gap. One example each.
- Checked and unchanged: FMT-BREAK-007 (points to FMT-BREAK-006), SHARED-ATTR-031, FMT-SPACE-042, RH5103, and the rule pages.
- Change doc: *What*; visible output change 9 (`; ;`) and change 7 (skipped text, which also withholds the fix of a first list); two decisions; one alternative; the count of answered questions.

## Examples for the tests

- FMT-BREAK-006, FMT-BREAK-007: `; ;`, `i++; ; ;`, `i--; ; ; i++;` in a block, in a switch section, and in top-level code, there also in front of a type; two `;` already on lines of their own stay there; the second run changes nothing. This decides the case 04-spec-author.md held back.
- FMT-BREAK-035: `case 2: ; ; break;` gives `;;` inside the section's braces. The braces are today's (FMT-SWITCH-003 counts both `;`), while `case 1: ; break;` gets none.
- SHARED-ATTR-032, comment: `int _a; /* c */ [return: A]⏎[B] int M()` and `int _b; [return: A] // d⏎[B] int N()` — RH5513 reports, no fix. That is today's result; no test was found for it, and the gap gets a new owner.
- SHARED-ATTR-032, skipped text: `int _a; ) [return: A] [B] int M()`, the same with `[B]` on the next line, and the first list `int _c; ) [B] int O()` — reported, no fix. Today all three get a fix. Other side: in `class D { ) [return: A] [B] int M() => 0; }`, the fix of `[B]` leaves the gap in front as written, so RH5513 still offers it.

## Examples checked

"Prototype" is a throwaway clone outside the repository in which the two line-break rewriters skip only an empty statement; not committed, no proposal.

- FMT-BREAK-006, both new examples: `scripts/format.sh` twice on the prototype gives the output shown, and the second run changes nothing. On the branch the inputs differ only where other code stands behind the empty statements, and the outputs are stable. `scripts/compile-fixture.sh`: the block example compiles; the top-level one gives only CS8805.
- SHARED-ATTR-032, comment: `scripts/apply-fix.sh RH5513`: two diagnostics at the marked spans, `no-fix-offered`, LF and CRLF; compiles.
- SHARED-ATTR-032, skipped text: `parse-error` in `apply-fix.sh`, by design. The "before" output of change 7 comes from the clone with the runner's syntax check off. The withheld fix is not built, so nothing shows it yet.
- Change doc, change 9: its statements are part of the block example above.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed — SHARED-ATTR-033 has no test yet, as before.

## Output questions

_None._

## Internal choices

- The change doc lists the fix lost to skipped text as a visible change decided without the maintainer, on decision 8. Alternative: leave it out; the rulebook asks for every change of a code-fix result.

## Follow-up candidates

_None_ beyond 04-spec-author.md and 05-skeptic.md.
