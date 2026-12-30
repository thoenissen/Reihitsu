# Lead state: comment-tail-members

- Issues: thoenissen/Reihitsu#1864 (`agent-filed`), thoenissen/Reihitsu#2074 (`agent-filed`)
- Branch `claude/awesome-bell-ibw6kq` (designated by the session), PR #2552 (draft), base `main` at a28f32e
- Lane: behavior-change. Answer 2A changes what SHARED-FIX-007 leaves unspecified, so a change doc is required. The run covers #2074 only; #1864 left it before any role ran.

## Intake check

Run at a28f32e with `scripts/format.sh` and `scripts/apply-fix.sh`, LF and CRLF.

### thoenissen/Reihitsu#1864

- All shapes of the issue (operator, `?`/`:`, argument, parameter, attribute argument, collection expression, `where` clause, constraint) are refused as FMT-UNSUP-026; no file changes. RH5302, RH5308, RH5203 offer no fix there.
- The goal contradicts the accepted change doc `sdd/changes/2026-12/code-behind-comment-closing-line.md` (PR #2506), which names #1864 under *Alternatives considered*. Escalation 4.

### thoenissen/Reihitsu#2074

- Formatter part: both inputs refused (FMT-UNSUP-026); same change doc, names #2074 too.
- Member fixes, `int _a; /* c⏎d */ <member>`, own-line `/* c⏎d */ <member>`, and `<member> /* c⏎d */ int _b;`: no fix offered for RH2001, RH3202, RH3203, RH3209, RH3210, RH5111, RH5113, RH5401, RH5404, RH5408, RH5419, RH7101.
- Remaining: `<member> /** c⏎d */ int _b;`, where the comment belongs to the next member, so the formatted node does not hold it. RH3209, RH3210, RH7101 offer no fix; RH2001, RH3202, RH3203, RH5111, RH5113, RH5401, RH5404, RH5408, RH5419 fix the member and leave the sibling behind `*/`. RH3205-RH3207, RH3208, RH5110, RH5417 fixtures did not trigger a usable diagnostic or fix in the control either, so they are unchecked.
- No file in `src/` holds a token behind such a comment's `*/`.

## Maintainer answers

- **1A** (escalation 4) — thoenissen/Reihitsu#1864 is to be closed without a run: its goal contradicts `sdd/changes/2026-12/code-behind-comment-closing-line.md`. It leaves this run.
- **2A** (output question, thoenissen/Reihitsu#2074) — for `<member> /** c⏎d */ <sibling>`, where the sibling stands behind the `*/` on the comment's closing line, the member code fixes are not offered; the diagnostic stays. Every fix that puts a member on lines of its own follows the same rule. As the question showed: the fix stays offered when the sibling stands on the line below the `*/`, and when the comment starts and ends on one line (`/** c */ int _b;`).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Output question 1: `<member> /* c⏎d */ <sibling>` with an ordinary comment, where the fix edits another line of the member | Withheld, as answer 2A | Answered pattern: 2A's reason (all member fixes treat the shape alike, none writes a result the formatter refuses) gives one output; also a rare class withheld by a cheap check (`sdd/policy.md`) | Decided by answer 2A; listed in the PR | spec amendment |
| 2 | Spec author | Output question 2: the changed member stands behind the `*/`, a sibling in front of the comment | Withheld, as answer 2A. Where the comment starts a line of its own, so no sibling shares it, the fix stays offered as today | As row 1; RH3209 and RH3210 already withhold on both sides (SHARED-GETONLY-008) | Decided by answer 2A; listed in the PR | spec amendment |
| 3 | Spec author | Do the eleven attribute-placement fixes and members of a type written on one line fall under 2A | Yes | 2A names every fix that puts a member on lines of its own and sets no condition on the line | Decided by answer 2A; listed in the PR | ca6ab00 |
| 4 | Spec author | SHARED-ATTR-026 holds an example twice, with text pointing to a missing example | Adjacent fix in this run | The run edits that requirement; text only | Spec text | spec amendment |
| 5 | Spec amendment | The changed member behind an ordinary `/* c⏎d */`: more fixes affected than handover 01 named (change doc, section 5) | Covered; withheld | Decisions 1 and 2 cover either comment kind and either side | Decided by answer 2A; listed in the PR | be5e142 |
| 6 | Spec amendment | RH5517, enum members with a comma between the changed member and the comment, or behind it | Unchanged; the fix stays offered | SHARED-FIX-007 (*Sharing a line*): a separator such as the comma between two enum members belongs to no member, so there is no gap to a sibling | An unchanged requirement decides it; output stays as on `main` | be5e142 |

## Follow-up candidates

None.

## Roles

Behavior-change lane, every role runs: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator.

## Next step

Skeptic on the amended change doc and specs (handover 02 is current). Then the lead accepts the change doc. No output question is open.
