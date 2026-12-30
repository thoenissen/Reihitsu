# Lead state: comment-tail-members

- Issues: thoenissen/Reihitsu#1864 (`agent-filed`), thoenissen/Reihitsu#2074 (`agent-filed`)
- Branch `claude/awesome-bell-ibw6kq` (designated by the session), PR #2552 (draft), base `main` at a28f32e
- Lane: provisional bug-fix; the member-fix part of #2074 changes a requirement (SHARED-FIX-007 leaves the gap unspecified), so behavior-change if answer 2A. No role has run.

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

None yet. Open, asked in the chat: 1 close #1864 (escalation 4); 2 the remaining member-fix shape of #2074, or close it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.

## Next step

Wait for answers. 1 close: drop `Closes #1864` from PR #2552. 2A: claim behavior-change, spawn the spec author. 1 and 2B: close PR #2552 and end the run.
