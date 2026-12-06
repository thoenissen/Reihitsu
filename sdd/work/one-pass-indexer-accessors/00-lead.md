# Lead — one-pass-indexer-accessors

- Issue: thoenissen/Reihitsu#2058 (`agent-filed`: goals are proposals), milestone 1.7.0.
- Slug: `one-pass-indexer-accessors`
- Branch: `claude/project-thread-s1laqs` (taken over from the earlier claim; draft PR thoenissen/Reihitsu#2125)
- Lane: **bug-fix** — the issue reports an observed-versus-expected difference against unchanged requirements (FMT-PIPE-004 idempotency, FMT-BREAK-024 one-line accessor list).
- Roles run: skeptic (premise), test implementer (reproduction), implementer, cleaner, spec checker, auditor, validator. Spec author skipped unless a clarification is needed (bug-fix lane).

## Maintainer clarifications

- Triage comment (agent text, not a maintainer clarification): own run on the `line-breaks.md` chain after #1830 and #1442.
- Maintainer (chat, 2026-12-06): take over the earlier run and its draft PR #2125 on its branch instead of claiming anew. This resolves the existing-claim check (escalation 8).

## Maintainer answers

- Escalation 4 (not reproduced): maintainer chose option A (publish the characterization tests) but with `Closes #2058` instead of `Refs`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Skeptic says do not make the change (fixed on main by #2121) for an agent-filed issue | Drop the production change and the issue's suggested fix; the test implementer writes the reproduction tests the skeptic lists; if they pass, follow *Not reproduced* (Refs #2058, escalation 4) | Issue is agent-filed; HEAD already gives the issue's required output in one pass | The required output is the issue's own and already shipped on main; no output changes | 8b39e4f |

## Follow-up candidates

(none yet)

## State

- Last step finished: skeptic (01-skeptic.md, verdict: do not make the change; not reproduced at HEAD).
- Test implementer: not reproduced (02-test-implementer.md, commit 001f0e6); tests fail at a13a845, pass at HEAD.
- Following *Not reproduced*: PR links `Refs #2058`; remaining roles skipped except spec checker and validator; then escalation 4.
- Spec checker: consistent, no findings (03, d1416df). Validator: pass on d1416df (04, 55d2578).
- Escalation 4 sent to the maintainer (2026-12-06); waiting for the answer.
- Next step: on answer A, publish per section 8 with `Refs #2058` (note, delete sdd/work, trigger commit, PR body, ready).
