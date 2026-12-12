# Lead — rh5108-parameter-list-layout

- Issue: thoenissen/Reihitsu#2265 — `agent-filed` (goals are proposals). Labels: enhancement, analyzer, agent-filed. Milestone comment (triage, agent text): 1.8.0, own run.
- Branch: `claude/affectionate-maxwell-3jhac1` (session-designated). Draft PR: #2296.
- Slug: `rh5108-parameter-list-layout`
- Lane: **behavior-change** — the issue requests changed code-fix output (the RH5108 fix, and possibly RH5105/RH5106, lay out the whole parameter list as the formatter does) with spec rewrites and a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.
- Maintainer clarifications: none. The issue's output question (A: lay out the whole list; B: keep moving only the first parameter) is unanswered; the triage comment is agent text.

## Intake check (main 851157a)

`scripts/apply-fix.sh` on `main`, fixtures in /tmp:

- RH5108, input `void M(\n        int a,\n        int b)`: fix gives `void M(int a,\n        int b)` — `int b` keeps its old indentation.
- RH5105, input `void M\n        (int a,\n        int b)`: fix gives `void M(int a,\n        int b)` — same divergence.
- RH5106, input `void M(int a,\n        int b\n        )`: fix gives `void M(int a,\n        int b)` — same divergence.
- `scripts/format.sh` on all three inputs gives `void M(int a,\n           int b)` (continuation aligned under the first parameter).

Result: the goal does not hold yet; the run goes on. RH5105 and RH5106 show the same divergence on this shape.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Last step: spec author 01 handed over `shape question` (3 output questions: 1 RH5108 rest of list, 2 RH5105/RH5106 extension, 3 comment elsewhere in the list). Lead verified Q1 boundary outputs with format.sh/apply-fix.sh.
- Next: first batch of output questions asked to the maintainer; on answer, continue spec author for the full draft.
