# Lead — decl-type-name-join

- Issues: thoenissen/Reihitsu#1829 (agent-filed), thoenissen/Reihitsu#2102 (agent-filed). Goals of both are proposals.
- Slug: `decl-type-name-join`
- Branch: `claude/squad-1829-2102-6geemp` (designated by the session); draft PR #2116.
- Lane: **behavior-change** for both. Both ask an output question on the same formatter gap — the line break between a declaration's type (or modifiers) and its name — which no spec decides today; a join is a new line-break requirement in `sdd/specs/formatter/line-breaks.md` with a change doc. #1829 covers fields, properties, events, methods, the modifier gap; #2102 adds locals and `foreach` iteration variables. Shared mechanism: the line-break phase.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if there are follow-up candidates. None skipped.

## Clarifications (summarized)

- Triage comments on both issues (agent footer, so agent text, not maintainer clarification): the two issues form one run on the line-breaks chain after #955/#1639 (both closed) and before #1830; the continuation column was decided by #953 (closed).
- A coordinator comment on #1829 states that keeping the break is today's output, with a continuation indent; the run verifies this.
- The issues recommend opposite options (#1829: keep, #2102: join). The output question goes to the maintainer.

## Maintainer answers

- Batch 1 (shape questions from 01-spec-author.md): **1A, 2A, 3A** — join a declaration's type and its name on every declaration kind (first declarator only); also join the other head gaps (`delegate`, `event`, `implicit`/`explicit`, around `operator`); a comment in the gap keeps the break as written, nothing declared unsupported.
- Standing instruction from the maintainer: every further question that arises in this run is answered with the recommended option without asking; report to the maintainer only the result once the PR is ready. (Safety-rail defects are still never shipped; the recommendation there is always the safe option.)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Next step

Spec author handed over `shape question` (01). First batch answered 1A 2A 3A. Next: spec author full draft (continued). Earlier: first batch of output questions (Q1 join type/name; Q2 other head gaps, only if Q1=A; Q3 comment in gap, keep vs declare unsupported = escalation 10, only if Q1=A) asked in chat; waiting for the maintainer. Then continue/spawn the spec author for the full draft with the answers quoted.
