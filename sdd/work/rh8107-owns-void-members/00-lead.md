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

Batch 1, before the test implementer: the maintainer took the recommended option of both questions.

- **1A** — several `<returns>` on a `void` member: only the first element is reported, by RH8107, which stays unchanged; an empty element after it has no diagnostic until the first is removed.
- **2A** — the RH8106 rule page sentence ends "... that return a value".

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spawn | The role agents of `.claude/agents/` are not registered in this session (the repository was attached after its start) | Spawn each role as a separate general-purpose agent that reads its wrapper and role file, at the model and effort the wrapper sets | The roles stay separated and keep their tuning; only the tool allow-list is stated in the prompt instead of enforced | Process only | - |
| 2 | Spawn | The run continues in a session where the role agents are registered | Row 1 applied only to the first session; every role is spawned by its own `subagent_type` | The maintainer's instruction in the prompt of the continuing session | Process only | - |
| 3 | Skeptic | Keep the `void` exclusion as its own requirement RH8106-003, with its wording? | Yes | Its reason differs from RH8106-001's; both roles recommend it | Requirement structure only | 530360e1 |
| 4 | Skeptic | The issue's "SHARED-FIX-004 spirit" remark | Dropped | RH8106 has no fix | No output depends on it | - |
| 5 | Spec checker | RH8106-002's second sentence has no limit to declarations that return a value and contradicts RH8106-003 | Repair round 1: same requirement, routed to the spec author | The finding holds on reading the spec | Answer 1A and RH8106-003 decide the output; code and tests follow them | f74daa2 |
| 6 | Repair round 1 | Run the cleaner again? | Skipped | The repair changes only Markdown, so there is nothing to format or build | Process only | - |

## Follow-up candidates

- `register`, cleanup (`10-auditor.md`): `IsVoidReturnType` and `TryGetNonVoidReturnType` in `DocumentationAnalysisUtilities` repeat the return-type switch and the `void` keyword check; they agree for every registered kind.
- `issue`, extend thoenissen/Reihitsu#1709 (`10-auditor.md`), which already exists: the open question there about RH8107 lacks two facts from this run. The maintainer chose, for thoenissen/Reihitsu#1293 (question 1, option A), that RH8107 keeps reporting only the first of several `<returns>` elements in this change, and an empty later element on a `void` member no longer gets an RH8106 diagnostic. The question itself stays open.

## Next step

Full audit passed on `6b25403c1e2b1505abe70554c3a53b1ed5716f81` (`10-auditor.md`), no findings. Next: the validator (`11-validator.md`) and the issue manager (`12-issue-manager.md`), then the run's note, the register entry, and publishing (`squad/lead.md`, section 8).
