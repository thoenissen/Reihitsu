Role: spec author
Commit: d386a33
Verdict: spec written

Only the worklist of `00-lead.md`, *State*. `04-spec-author.md` stays valid for everything else; its output question 1 is answered (A). `→` stands for one tab. No fix or cause was suggested to me. One worklist item is carried out differently: `BlankLineCodeFixUtilities` is not named as an owner of SHARED-FIX (*Internal choices*).

## Changed requirements

- SHARED-FIX-016 — new title "A tab a fix copies into the code becomes a space" (was "A fix copies the whitespace at the start of a line without its tabs") — clarified. The normative sentence is unchanged and already gave answer A, through "each tab that RH5601 would report there"; nothing named the case. It now states that a tab copied in front of a later `///` line is copied as written, for RH8304, RH8305, and RH8307, and has an RH8304 example. The old title contradicted the case.
- SHARED-FIX-013 — examples only: the two RH5102 examples mark the argument list, `N{|RH5102:(1, …)|}`.
- Header of `shared/code-fixes.md` and its row in `sdd/specs/README.md`: `ReihitsuCodeFixProviderBase` added as a code owner (SHARED-FIX-015).

Change doc `sdd/changes/2026-12/tabs-withhold-fixes.md`: *Decisions* has "A tab copied in front of a later line of a `///` comment stays a tab"; the decision on copied tabs is limited to places where RH5601 would report the tab; section 8 shows the unchanged RH8304 output and names RH8305 and RH8307; the bullet under *What* and one rejected alternative follow. No visible output changes beyond what was answered. No rule page changes, and no ID is added.

## Examples for the tests

- SHARED-FIX-016, the new RH8304 example. RH8305 and RH8307 with the inputs of `04-spec-author.md`, question 1.

## Examples checked

On the branch, with `scripts/apply-fix.sh`, LF and CRLF:

- SHARED-FIX-013, both RH5102 examples: the result is the example's; inputs and outputs compile (`scripts/compile-fixture.sh`). With `--diagnostics-only`, RH5102 reports the marked span, from `(` through `)`.
- SHARED-FIX-016, RH8304: the result is the example's; input and output compile. RH5601 reports nothing in the output. The change doc shows the same code.
- RH8305, `→/// <summary>Stops</summary>` behind `/// <remarks>R</remarks>`: three lines, each behind the tab. RH8307, `→/// <remarks>Stops⏎→/// it</remarks>` behind `/// <summary>S</summary>`: four lines, each behind the tab.

`scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._

## Internal choices

- `BlankLineCodeFixUtilities` carries SHARED-FIX-016 but already is a code owner of `shared/statement-blank-lines.md` (SHARED-STMT). `sdd/README.md` allows a type one spec, and `SpecStructureTests` enforces it. It stays there, because it also owns SHARED-STMT-004 and SHARED-STMT-007; its documentation comment names SHARED-FIX-016. Alternative: move it to SHARED-FIX, which leaves SHARED-STMT without the owner of its blank line, or split the copy into a type of its own.
- `FormattingTextAnalysisUtilities`, whose `GetReportedTabs` finds the tabs of SHARED-FIX-015, stays with `shared/blank-line-spacing.md` for the same reason.

## Follow-up candidates

_None._

## Merge of main

- `sdd/specs/formatter/pipeline.md`: only the `Uses` row conflicted. It is the union of both sides: SHARED-FIX-015 and FMT-RAW-010 from the branch, FMT-STRUCT-006 from `main`. The text references all three.
- Every line that `main` adds under `sdd/` and `documentation/` was searched for tabs, copied line starts, and conditions that withhold a fix, and the code-fix and formatter changes were read: nothing is stale under SHARED-FIX-015 or SHARED-FIX-016, so no other file changes. No added example holds a tab. The RH8309 fix moves text inside one documentation comment, and the RH5111 fix formats the construct; neither copies the start of a line. The conditions the new texts state for a fix stand next to the shared ones, as SHARED-FIX-015 applies to every fix without being listed.
- The `Uses` rows of all specs were compared with their references by a script of my own; the architecture tests are not run, as instructed, and have to run on the merged tree.
