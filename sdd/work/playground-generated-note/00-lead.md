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

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | The issue asks for the wording to live in the resources; the Playground has no resource file | Keep the text as a literal next to the other Playground messages, stated in the spec | The Playground's other three messages follow this pattern; adding a resource file only for one message adds machinery | Where the text is stored is internal; the text itself is an output question | b97fd32 |
| 2 | Spec author | Requirement ID and placement | PLAY-015, after PLAY-014 | Next free ID; IDs are internal | Spec structure is internal | b97fd32 |

## Follow-up candidates

(none yet)

## State

- Audited SHA: —
- Last step finished: spec author (01, change doc written, Draft).
- Next step: skeptic; then output questions batch (change doc's visible output changes 1-4).
