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

## Follow-up candidates

None yet.

## Next step

The run continues in a second session, which took over the claim. Spec author done (`01-spec-author.md`, commit `530360e1`): RH8106-001 changed, RH8106-003 added. Next: the skeptic (`02-skeptic.md`), then the output-question batch before the test implementer: decide or ask whether the case of several `<returns>` elements on a `void` member is resolved by the recorded answer.
