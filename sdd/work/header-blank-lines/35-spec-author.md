Role: spec author
Commit: 2234c62d
Verdict: spec written

Repair round 3, decisions 25 and 26. No new ID. The prompt carried no intended fix beyond the decisions of `00-lead.md`.

## Changed requirements

- SHARED-USING-009 — Blocks with preprocessor directives among their directives or a conditional directive in front of them are not reordered — changed (decision 25): a directive in the trailing trivia of any token of the block, the `;` of its last directive included, makes the block unsafe. The false premise in the *Why* is replaced. "Follows the last using directive" now reads "in the leading trivia of the token behind the block", because skipped text puts the directive into the block's own trivia.
- FMT-USING-004 — Unsafe blocks only get one directive per line — clarified: examples for such a block; the statement is unchanged.
- FMT-BLANK-011, FMT-BLANK-026 — changed (decision 26): the exception for the gap between two using directives is gone, and its example shows the input unchanged.

Change doc: visible output change 15 without the exception, new visible output change 16, a decision, two rejected alternatives, and the affected requirements.

Checked, unchanged: FMT-USING-012 (it reads the leading trivia in front of the block), SHARED-USING-007, SHARED-USING-011 (it allows the blank line above a comment and leaves the need for it to the blank-line rules), SHARED-DIAG-010 (it names the gaps by FMT-BLANK-026, so it covers this gap now), SHARED-HEADER-006, and the specs and pages of RH7201 to RH7207. The premise also stands in `sdd/changes/2026-11/using-header-directive-reorder.md`, a merged change doc, which is history and is not edited.

## Examples for the tests

SHARED-USING-009 (the three inputs with `#pragma foo`), FMT-USING-004 (the three new ones), FMT-BLANK-026 (the two inputs between using directives), and the `#if !NEVER` input and the `) using System.Text;` input of visible output change 16.

## Examples checked

"Before" was run on a build of `origin/main`. "After" was run on a disposable copy of this branch outside the repository, with a trailing-trivia check in `CanSafelyReorder` and without the exception in the blank-line phase; the code of the branch is not changed yet.

- All: `scripts/compile-fixture.sh`: the 22 new blocks compile.
- SHARED-USING-009: on the copy, `scripts/apply-fix.sh` with RH7203 and RH7207 reports the marked spans and offers no fix for the first two inputs, and gives the shown result for the third; the formatter leaves the first two unchanged. LF and CRLF.
- FMT-USING-004, FMT-BLANK-026: the CLI on the copy gives the shown outputs; a second pass changes nothing.
- Visible output changes 15 and 16: before and after match both builds. On `main`, `) using Microsoft.Win32;` needs two passes, and RH7207 reports `) using System.Text;` with a fix that changes nothing.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed. It ran on a clone of the branch with these files, because the test files being edited did not build in the working tree at that moment (RH2111 on the RH7203 test class, 3015 lines, limit 3000; the test implementer's).

## Output questions
_None._

## Internal choices

- A directive with skipped text behind the **last** using directive makes the block unsafe too: it stands in that directive's trailing trivia and moves with it. Decision 25 names trailing trivia without limiting it. Alternative: except the last `;`, which keeps moving the directive.
- RH7207 no longer reports the blank lines of such a block, and no blank line separates its groups. Both follow from the unchanged statements of SHARED-USING-009 and FMT-USING-004 for every unsafe block.

## Follow-up candidates

- A conditional directive with skipped text **in front of** the block, behind another header element, stands in the trailing trivia of that element's last token, which is not a token of the block: `namespace N;` / (blank) / `#if !NEVER` / `#pragma foo` / `)` / `using System.Text;` / `using System;` / `#endif` / (blank) / `class C;` is reordered, as on `main` (run on both; stable). SHARED-USING-009 asks for this by its position, while without the skipped text the block stays as written. No using directive crosses the `#if`, so no code is damaged; no corpus hit. Mark: `register`.
