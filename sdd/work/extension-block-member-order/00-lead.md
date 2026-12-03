# Lead — extension-block-member-order

## Run

- Issue: thoenissen/Reihitsu#1845 — `agent-filed` (goals are proposals). Labels: enhancement, analyzer, agent-filed. Milestone 1.7.0.
- Slug: `extension-block-member-order`
- Branch: `claude/zen-hawking-4sclmi` (session-designated). Draft PR: thoenissen/Reihitsu#2070.
- Base at claim: `2cd52bd` (origin/main).
- Lane: **behavior change** — the issue requests new behavior: the member-order rules RH7102, RH7103, RH7104, RH7105, RH7106, RH7109, RH7110 would order and report the members of a C# 14 extension block, which they do not today. Whether they should is an output question the issue itself carries.
- Roles: spec author → skeptic → (output questions) → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Maintainer clarifications

- The only issue comment (triage, 2026-11-17) carries the agent footer, so it is agent text, not a maintainer clarification. It says the issue was planned for an extension-blocks run together with #1636, #1785, #1446; this run covers only #1845, as the prompt names.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Keep RH7102, RH7104, RH7105, RH7106, RH7109 in scope? | Drop them; the run covers RH7103 and RH7110 only | RH7102/RH7109 need fields (CS9282 in a block), RH7104 needs `partial` (CS0267); RH7105/RH7106 already report and fix block members on `main` (run by the spec author, 01-spec-author.md) | No compiling input changes output for these five rules; the issue is agent-filed | — |

## Follow-up candidates

(none yet)

## State

- Last step finished: spec author handover 01 (shape question).
- Next step: first output-question batch (questions 1–3 of 01-spec-author.md) asked in chat at once; wait for the answer, then continue the spec author with it for the full draft, then the skeptic.
