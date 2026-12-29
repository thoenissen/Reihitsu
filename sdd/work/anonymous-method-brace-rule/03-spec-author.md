Role: spec author
Commit: 8c9da87
Verdict: change doc written

Files: `sdd/changes/2026-12/anonymous-method-brace-rule.md` (Status: Accepted), `sdd/specs/analyzer/RH5207.md`. The rule page repeats none of the amended text and stays as it is.

## Changed requirements

RH5207 is new in this run; its IDs and the ledger do not change.

- RH5207-001 — clarified: the boundary is stated by its two causes, the brace does not start its line or starts it in another column; the third example shows the brace behind a comment tail in the anchor's column, with the comment behind `delegate` (`e`) and on a line of its own (`f`)
- RH5207-002 — clarified: "at most one of the two rules reports" the brace; neither does under RH5417-005
- RH5207-004 — clarified: directives (SHARED-DIAG-008) and Fix All (SHARED-FIX-002), three new examples

`Uses` gains RH5417-005, SHARED-DIAG-008, and SHARED-FIX-002.

Change doc: outputs 4 (comment tail added), 5 (directives), and 6 (RH5205's Fix All) are listed; decision 6 of `00-lead.md` is recorded under *Fix All follows the fixes in front*. The sentence "RH5205 does not change" was no longer true and now names what stays. Decision 5 is not recorded: it moves code and changes no output, and a change doc records intended behavior.

## Examples for the tests

RH5207-001 (three), RH5207-002 (two), RH5207-004 (three from the first draft; new: directives, `#region`, neighbouring arguments under Fix All). For RH5205's Fix All fix: input and outputs 6 of the change doc, against SHARED-FIX-002; the RH5205 spec needs no change.

## Examples checked

RH5207 is not built, so no example ran through it.

- All 15 code blocks of the spec — `scripts/compile-fixture.sh`: all compile. The two new inputs of the change doc's 4 and 5, wrapped in a method, compile too.
- RH5207-001, third example, `e` and `f` — `scripts/format.sh` refuses the file (FMT-UNSUP-026).
- RH5207-004, directives — `scripts/format.sh` turns the input into the output and leaves the output unchanged; the twin with `() =>` gives the same through `scripts/apply-fix.sh RH5205`.
- RH5207-004, `#region` — `scripts/format.sh` refuses the file; the `() =>` twin is `no-fix-offered`.
- RH5207-004, neighbouring arguments — the `() =>` twin gives the shown layout through `scripts/apply-fix.sh RH5205` (single fixes in sequence). Whole-document formatting also puts the second argument on a line of its own, which the fix does not, because the first token keeps its line.
- Change doc 6, "before" — the output of RH5205's Fix All after one application, logged from a throwaway worktree, now deleted; two applications were needed.

`scripts/test.sh --project architecture`: 365 passed; the same three failures as in the first draft remain, all because the rule and its tests do not exist yet.

## Output questions

_None._ Outputs 4 to 6 of the change doc follow from unchanged requirements (SHARED-COMMENT-012, SHARED-DIAG-008, SHARED-FIX-010, SHARED-FIX-002).

## Internal choices

- Fix All is a sentence and an example in RH5207-004, not a requirement of its own, because it does not differ from SHARED-FIX-002 (`sdd/README.md`, *Analyzer specs*).

## Follow-up candidates

_None_ beyond the register entry `00-lead.md` already lists.
