# Run documentation-tag-casing

- Issues: thoenissen/Reihitsu#1356 (`agent-filed`: goals are proposals)
- Branch: `claude/sweet-pascal-f7rzxn`
- Intake check: none; the rule does not exist yet, so no repository script runs its input.
- Lane: behavior change — a new analyzer rule with a code fix. Runs every role; skips none.
- Related, open, not part of the run: thoenissen/Reihitsu#1091, thoenissen/Reihitsu#1355.
- Maintainer clarifications: none beyond the issue text (no comments).
- Audited SHA: none yet
- Last step: skeptic done; output question batch 1 posted (questions 1 to 7), waiting for the maintainer.
- Next: one spec-author follow-up with the answers, decisions 2 and 3, and the boundary of RH8205-004 stated by its cause (02-skeptic.md, *Internal choices*); then the test implementer.
- Batch 1 (A recommended unless noted): 1 tags that do not belong together; 2 unescaped type named like the unclosed tag around it; 3 inside `<code>`/`<c>`; 4 known tags (B recommended: with `a`, `b`, `br`, `i`, `u`); 5 one diagnostic per element; 6 namespaced tags not reported; 7 severity and texts. Outputs: 01-spec-author.md and 02-skeptic.md, *Output questions*.

## Maintainer answers

| # | Question | Answer |
|---|---|---|

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Rule number | RH8205 | Next to the rules about which tags are used; never used before | The issue leaves the number to the run; shown in batch question 7 | 14d2dcd |
| 2 | Skeptic | Does SHARED-FIX-003 allow changing the end tag when the span is on the start tag | RH8205-006 states that the diagnostic reports both wrong tags and is located on one | Removes a literal contradiction with the shared requirement | Location and fix result stay as answered in batch question 5 | pending |
| 3 | Skeptic | Reason for leaving out the HTML tags | Remove or correct it, by the answer to batch question 4 | Quick info does distinguish the casing of these tags | Reasoning text only | pending |

## Follow-up candidates

| Candidate | From | Mark |
|---|---|---|
