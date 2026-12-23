# Lead — rh8203-constructor-matching

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1294 (`agent-filed`) |
| Branch / PR | `claude/issue-1294-rh8203-constructor-matching` / thoenissen/Reihitsu#2461 (draft) |
| Lane | behavior-change |

## Intake check

`scripts/apply-fix.sh --diagnostics-only RH8203` on `main` (dedcf3135), LF and CRLF: no diagnostic for a derived constructor `D(int)` with `<inheritdoc/>` when the base constructor is `private B(ref int)`, `private B(int)`, or `protected B(ref int)`; also none for `D(string?)` over `protected B(string)`. The goal does not hold yet; the run goes on.

## Lane

Behavior change, not the issue's proposed bug lane: RH8203-001 excludes from its coverage a base type with a `private` constructor and constructors that differ only in `ref`/`in`/`out`/`params` or nullable annotations. Covering them changes the requirement and adds diagnostics, which needs a change doc (`sdd/README.md`, *When a change doc is required*). All roles run; none is skipped.

## Maintainer answers

- Before the run (thoenissen/Reihitsu#1200, Q2, round 7b of thoenissen/Reihitsu#912, 2026-10-20): option A — constructors are matched the way the compiler resolves them: ref kind and accessibility count, nullability is ignored.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | The issue proposes the bug lane | behavior-change | The spec excludes the case, so no requirement is violated today | Process only | this one |
| 2 | Roles | The wrappers under `.claude/agents/` are not registered as agent types, because the repository was attached after the session started | Spawn each role as `general-purpose` with the model and effort its wrapper sets, and have it read the wrapper and its role file | Keeps role separation and tiers; only the tool allow-list is stated instead of enforced | Process only | this one |

## Follow-up candidates

None yet.

## Next step

The run moves to a new session, at the maintainer's request, because this one started without the repository attached. That session takes over this branch and thoenissen/Reihitsu#2461; it makes no new claim. Decision 2 ends with this session: the new one spawns the roles by their `subagent_type`.

The spec author was stopped before it finished. It wrote no handover and gave no verdict. The change doc, the edit of `RH8203.md`, and the ledger line on this branch are its unfinished, unchecked draft. Next: a fresh spec author, which may use or discard that draft and writes `01-spec-author.md`.
