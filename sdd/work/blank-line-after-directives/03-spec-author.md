Role: spec author
Commit: 8c9ee3d
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the maintainer's recorded answers (1A, 2A, 3A, 4A, 5B in `00-lead.md`), which this round carries out.

## Changed requirements

- SHARED-STMT-006 — The fix inserts the blank line after the last directive when a directive opens the gap — changed (draft, not yet shipped): it now applies only when the first trivia in the leading trivia of the statement's first token that is neither whitespace nor a line break is a directive. A second paragraph states the condition by its cause (the previous statement's end-of-line comment is that statement's trailing trivia, so it does not open the gap) and the other side (a comment on its own line opens the gap: blank line above it, SHARED-STMT-004, directives and comments below it as written). The `Why` no longer claims "a fix and the formatter give the same output" for every input: it says so for a gap a directive opens (FMT-BLANK-016, SHARED-AFTERBRACE-001) and explains the comment-opened gap by FMT-BLANK-011 and RH5020. "Comments above the directive" in the list of what stays as written became "comments between two directives". The boundary example (old example 2, which showed reading A) is replaced by one with both sides: `M` (comment opens the gap, blank line above `// first`) and `N` (`a++; // t`, the directive opens the gap, blank line behind it). Examples 1 (M/N/O) and 3 (RH5008) are unchanged.
- SHARED-STMT-004 — first bullet changed: when the gap holds a directive, the first non-whitespace, non-line-break trivia of the statement's leading trivia decides — a comment: blank line above it, what follows stays; a directive: SHARED-STMT-006.
- `Uses` of `shared/statement-blank-lines.md` gains FMT-BLANK-011.
- Change doc `sdd/changes/2026-12/blank-line-after-directives.md`: `Status: Accepted`; title and *What* name the condition; *Why* qualifies the formatter claim to directive-opened gaps; old case 4 removed from *Visible output changes* (it is now "no change"), **old case 5 (RH5008) renumbered to case 4**; case 1 gains the trailing-comment variant (`a++; // t` / `#pragma` / `// c` / `if`), a visible change from `main` that both readings agreed on; a sentence after the cases says the comment-opened gap keeps today's output. *Decisions*: the maintainer's answers; *The boundary is the trivia that opens the gap* (with the unchanged C#, the FMT-BLANK-011/RH5020 reasoning, and the RH5030 divergence left as follow-up); the last-directive-of-any-kind decision kept. The former "One placement for every blank-line fix" decision is gone: it is false under 5B. *Alternatives*: today's output kept rejected for directive-opened gaps; reading A rejected by the maintainer with the corrected reason (the skeptic's false FMT-BLANK-016 claim removed); "one placement for every caller, RH5030/RH3208 included" not taken.

The skeptic's two false statements are both corrected: SHARED-STMT-006 `Why` (fix = formatter) and the change doc's rejection reason (FMT-BLANK-016 in both shapes).

No rule page changes (unchanged from 01). SHARED-AFTERBRACE-001 unchanged.

`scripts/test.sh --project architecture`: 281 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, "SHARED-STMT-006: no test covers it". Expected until the test implementer adds the tagged tests.

## Examples for the tests

SHARED-STMT-006: example 1 (RH5002, `M`/`N`/`O`), example 2 (boundary, `M` unchanged from `main` and `N` changed), example 3 (RH5008). Change-doc cases 1 (incl. the empty group and the `a++; // t` variant), 2, 3, 4 (RH5008). The comment-opened gap (example 2 `M`, also with a two-line `/* */` in place of `// first`, skeptic cell 12) needs a regression test that it stays above the comment. Skeptic's cell table in `02-skeptic.md` holds; cell 12's expected output is now B, and cell 10 is example 2 `N`.

## Examples checked

Fixtures in `/tmp/sa1447b/` (outside the repository). Examples unchanged since 01 were checked there and not rerun.

- SHARED-STMT-006 example 2 (new): `scripts/compile-fixture.sh` on input and output — both compile. `scripts/apply-fix.sh --diagnostics-only RH5002` on the input — two diagnostics at (9,9) and (19,9), LF and CRLF; on the output — none. `--diagnostics-only RH5020` on the output — none. `scripts/apply-fix.sh RH5002` on the input today (8c9ee3d code) — `M` equals the example's output (unchanged behavior); `N` puts the blank line above `#pragma` (the old placement, as the change expects). `scripts/format.sh` on a copy of the input, twice — equals the example's output apart from the formatter's final-newline cleanup; the second pass formats 0 files.
- Change-doc case 1 trailing-comment variant: the same shape as example 2 `N` (with `disable`), fragment only; covered by the fixture above.

## Output questions

_None._ Batch 1 is answered and carried out.

## Internal choices

- The placement is still restated in SHARED-STMT-006 rather than referenced to FMT-BLANK-016, as the skeptic recommended under B: the condition now differs from FMT-BLANK-016's own wording (the formatter's outcome in a comment-opened gap comes from FMT-BLANK-011 together with FMT-BLANK-001), so a reference alone would not state it. Alternative: reference FMT-BLANK-016 and add only the condition.
- SHARED-STMT-006's title changed to name the condition; the ID was never shipped, so no ledger change.
- Change-doc case 5 renumbered to 4 rather than leaving a gap in the numbering; `00-lead.md` and `02-skeptic.md` still use the old numbers (their "case 4" is the comment-opened gap, their "case 5" is the RH5008 case).
- The `behindLeadingDirectives` flag: under B the statement fixes need their own condition (first content trivia is a directive, as `SyntaxTriviaUtilities.IsFollowedByDirective` decides on a trivia sequence); whether the flag stays is the implementer's choice, no visible output depends on it.

## Follow-up candidates

Unchanged from `00-lead.md`: the RH5011 candidate (`01-spec-author.md`) and the RH5030 comment-opened-gap candidate (`02-skeptic.md`), which now holds since 5B was chosen.
