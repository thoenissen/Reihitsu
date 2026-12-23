# Lead — rh8107-owns-void-members

- **Issue:** thoenissen/Reihitsu#1293 (`agent-filed`; its goals are proposals). No comments, so no maintainer clarifications beyond the decision the issue cites.
- **Branch:** `claude/issue-1293-rh8107-owns-void-members`; **draft PR:** thoenissen/Reihitsu#2460.
- **Lane:** behavior change. The issue asks for a changed diagnostic output (RH8106 no longer reports on `void` members), which needs a change doc.
- **Roles:** all of the lane: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Intake check

The goal does not hold on `main` (`dedcf313`). `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF alike, on `void` methods of a class:

| Documentation of the `void` method | RH8106 | RH8107 |
|---|---|---|
| `<returns/>` | reported | reported, same span |
| `<returns></returns>` then `<returns/>` | both reported | first reported |
| `<returns>Text</returns>` then `<returns/>` | second reported | first reported |

An `int` method with `<returns/>` is reported by RH8106 only.

The issue states that the maintainer decided the behavior on 2026-10-20 (thoenissen/Reihitsu#912, option A of question 1 of thoenissen/Reihitsu#1196). The comments on both issues confirm it: "RH8107 owns void members, RH8106 skips them". The question asked then showed one input, a single `<returns/>` on a `void` method; the comment gives no reason beyond the question's text.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spawn | The role agents of `.claude/agents/` are not registered in this session (the repository was attached after its start) | Spawn each role as a separate general-purpose agent that reads its wrapper and role file, at the model and effort the wrapper sets | The roles stay separated and keep their tuning; only the tool allow-list is stated in the prompt instead of enforced | Process only | - |
| 2 | Spawn | The run continues in a session where the role agents are registered | Row 1 applied only to the first session; every role is spawned by its own `subagent_type` | The maintainer's instruction in the prompt of the continuing session | Process only | - |
| 3 | Skeptic | Keep the `void` exclusion as its own requirement RH8106-003, with its wording? | Yes | Its reason differs from RH8106-001's; both roles recommend it | Requirement structure only | 530360e1 |
| 4 | Skeptic | The issue's "SHARED-FIX-004 spirit" remark | Dropped | RH8106 has no fix | No output depends on it | - |

## Follow-up candidates

None yet.

## Next step

Spec author (`01-spec-author.md`) and skeptic (`02-skeptic.md`) are done. The first output-question batch is with the maintainer, as `02-skeptic.md`, *Output questions*, drafts it (same labels): question 1, several `<returns>` on a `void` member (1A only the first reported, recommended; 1B RH8107 reports each); question 2, the RH8106 page sentence (2A "that return a value", recommended; 2B an extra sentence naming RH8107). No answer yet.

After the answer: record it above; a spec-author follow-up amends the change doc (replace "it covers every `<returns>` element of the member" by the answer to question 1, name the later answer for thoenissen/Reihitsu#1270 there, set `Status: Accepted`), with RH8107-005 and Fix All in scope only for 1B; then the test implementer. The RH8106-003 example needs unsafe code allowed in its test.
