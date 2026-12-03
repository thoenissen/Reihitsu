# Lead — playground-generated-note

- Issue: thoenissen/Reihitsu#976 — Playground: explain why generated input is left unchanged. Label `agent-filed`: its goals are proposals.
- Slug: `playground-generated-note`
- Branch: `claude/confident-fermi-pa5134` (session-designated)
- PR: thoenissen/Reihitsu#2071 (draft, claim)
- Lane: behavior change — the issue requests new visible Playground behavior (a message for input marked as generated) with a new spec requirement and a removed non-goal; that needs a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped. Issue manager before publishing when follow-up candidates exist.

## Maintainer clarifications (summarized)

- The issue cites a maintainer decision on thoenissen/Reihitsu#934 (`playground.md` question Q1): the Playground should explain generated input that it leaves unchanged.
- The issue states the maintainer decided, in the run that unified the formatter's whole-document skip decision, that generated input holding a hiding carrier is shown unchanged with the generated-input note and no hiding-carrier message.
- The issue carries no comments.

## Maintainer answers

Batch 1 (before the test implementer), answered "1A, 2A, 3A":
- Q1 (generated input): A — the output shows the input unchanged and the message box says "The input is marked as generated and was left unchanged." (Not B, a wording naming the marker; not C, no message.)
- Q2 (generated input already formatted): A — the same message is shown also when formatting would change nothing.
- Q3 (generated input holding a shape the formatter refuses as unsupported): A — the generated message is shown, no unsupported-syntax message, no mark.
- Shown as unchanged neighbours: generated input with a syntax error keeps the syntax-error message; a marker not at the start of the input does not count.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | The issue asks for the wording to live in the resources; the Playground has no resource file | Keep the text as a literal next to the other Playground messages, stated in the spec | The Playground's other three messages follow this pattern; adding a resource file only for one message adds machinery | Where the text is stored is internal; the text itself is an output question | b97fd32 |
| 2 | Spec author | Requirement ID and placement | PLAY-015, after PLAY-014 | Next free ID; IDs are internal | Spec structure is internal | b97fd32 |
| 3 | Skeptic | PLAY-015's disappearance sentence misses generated input with a syntax error | Reword to "disappears on the next format that does not show it"; route to the spec author with the maintainer's answers | Skeptic's 02 finding; the visible outcome is already fixed by the "PLAY-006 instead" sentence | Wording only; the outcome is unchanged | 310fb3a |
| 4 | Skeptic | The #934 comment the issue cites carries the agent footer, so it is not a maintainer decision | Ask change 1 (message and wording) as an open output question; the change doc's Decisions entry is rewritten from the maintainer's answer | `sdd/policy.md`, Issue intake | It is asked, not decided | — |

## Follow-up candidates

(none yet)

## State

- Audited SHA: 54e0a6def4035484dfd7beedf8a30441aae96e0d (pass, 08-auditor b4c0181).
- Last step finished: auditor (08, pass).
- Batch 1 answered (1A, 2A, 3A).
- Next step: validator; then note, delete sdd/work, trigger commit, PR. PR must state the dropped "wording in resources" goal.
