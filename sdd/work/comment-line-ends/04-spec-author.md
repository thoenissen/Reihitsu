Role: spec author
Commit: 33963950efd00eb70d0223742473c87e80199d74
Verdict: spec written

Amendment of the draft of `02-spec-author.md` with batches 2 and 3 of `Maintainer answers` and rows 6 and 7 of `Decisions taken`. The change doc is `Accepted`. Everything `02-spec-author.md` states still holds, except its two statements on the line-ending detection (it stayed as it was; the platform's line ending for a comment-only file) and that RH5604 does not change.

## Changed requirements

- FMT-PIPE-007 — The file's predominant line ending is used — changed: line breaks inside `/* */` comments and disabled text count; those inside literals and in disabled text that FMT-PIPE-043 keeps do not
- FMT-EOL-005, FMT-EOL-006 — changed: their line breaks count
- FMT-PIPE-043 — clarified: its reason for code fixes no longer rests on not reading the whole file
- SHARED-FIX-008 — changed: it follows the count of FMT-PIPE-007
- RH5604-001, RH5604-002, RH5604-005 — changed
- RH5604-006 — Line breaks inside block comments and disabled text count, but are not reported or converted — added (ledger line added)
- RH8402-002, RH8402-003, RH8402-005 — changed: whitespace at the end of the header's lines; RH8402-006 — wording
- FMT-CLEAN-012, FMT-DOC-006, FMT-PIPE-002 — wording (row 6): what a bare `///` does to the generated XML documentation file
- Change doc — sections 6 to 8, decisions 6 to 8, row 7's sentence on RH8305 in section 2, the XML documentation file under *Why*
- `sdd/formatter-architecture.md` — the line-ending row of the phase table
- Rule page RH8402 — one sentence; the page said the header is written "exactly as it should appear"

## Examples for the tests

FMT-PIPE-007 (the six new examples), FMT-EOL-005 (the prose side), RH5604-006 (three, and the `@"g"` side), RH8402-003 (whitespace), RH8402-005 (whitespace), change doc 6 (the RH5404 fix with a tie). The examples listed in `02-spec-author.md` stay valid, except that FMT-PIPE-007 now has the opposite side for comments and disabled text. An existing test that pins that these line breaks do not count changes with it.

Architecture tests: 367 pass; `EveryRequirementOfAnEnforcedSpecIsCovered` fails for the six added IDs (FMT-CLEAN-012, FMT-CLEAN-013, FMT-EOL-005, FMT-EOL-006, FMT-PIPE-043, RH5604-006) and nothing else, as expected before the tests exist. The rule-documentation tests pass.

## Examples checked

Nothing of the change is built, so no changed output was produced by the tools.

- FMT-PIPE-007, change doc 6: `scripts/format.sh --force` leaves the inputs with the comment, the literal, and the disabled text unchanged today, and writes `\n` next to the kept `\r\n` for `/* a␍⏎   b */ enum E { A }` on Linux, which are the *Before* outputs. Run on the *After* outputs, it changes nothing. `scripts/compile-fixture.sh`: all compile.
- RH5604-006, change doc 7: the same files, so they compile. The reported lines and *Before* ("not reported") were not run: `scripts/apply-fix.sh` normalizes every fixture to one line ending. *Before* follows from the unchanged part of the old RH5604-002.
- RH8402-003, RH8402-005, change doc 8: `scripts/apply-fix.sh RH8402 --config` on a second line `//`, `//·`, and `// x` gives the *Before* column; with a bare `//` configured, `//·` and three spaces at the end of the other lines are reported today. All compile. The RH8402-005 result is the file of the first row.
- Change doc 6, the RH5404 fix: run with one line ending, it gives the shown layout; the mix of line endings was not run, for the same reason as RH5604.
- XML documentation file: compiled with the SDK's compiler and `-doc`. With `///·` between text lines, the space behind every `///` is removed; with a bare `///`, every other line keeps it. Whitespace at the end of a text line is in the file.

## Output questions

_None._ One effect is not named by an answer and follows answer 1A of batch 3 and the unchanged main statement of SHARED-FIX-008 (a fix writes the line ending FMT-PIPE-007 detects): a code fix writes the line ending of the new count, and a fix that moves code as written is withheld, or newly offered, by it. Change doc 6 lists it; the lead records it as answered pattern.

## Internal choices

- RH5604-006 is a requirement of its own instead of a non-goal, because the line breaks now count. The alternative, a clause in RH5604-001 and RH5604-005, would hide the reason.
- "Mixed" in RH5604-001 is decided on every counted line break, not only on those the rule can report; otherwise the first input of batch 3 would not be reported.
- The count is the same for a code fix, whose entry points leave disabled text as written. The alternative gives one file two line endings.
- RH8402 removes the whitespace after the placeholders are filled in, since a setting's value can end a line with it, and uses the whitespace of FMT-CLEAN-012.
- Rule page RH5604 stays: "in the majority in the file" is now literally true, and that lines inside comments are counted but not reported is a corner case.
- The background text in my prompt ("go with the recommended option for all five questions") concerns batch 1; I worked from `00-lead.md`.

## Follow-up candidates

_None._
