# Lead — accessor-list-gap-unsupported

- Issue: thoenissen/Reihitsu#2136 — `agent-filed` (goals are proposals). Labels: enhancement, formatter, cli. Milestone 1.8.0.
- Branch: `claude/inspiring-cannon-ibyooz` (designated by the session). Draft PR: thoenissen/Reihitsu#2318.
- Slug: `accessor-list-gap-unsupported`.
- Lane: **behavior-change** — the issue declares a new unsupported shape (a new FMT-UNSUP requirement, a visible output change: the precheck refuses and reports whole files, code fixes are withheld), which needs a change doc and production code.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager only if follow-up candidates are marked `issue`. None skipped.

## Intake check

Ran the issue's input (Q, R, S, T, V properties and an indexer, each with a comment between the token before `{` and `{`) through `scripts/format.sh` on `main` at e9b2395: every accessor list is spread over several lines (`{`, `get;`, `set;`, `}` on their own lines; `= 5;` behind `}` for V). The file is reported `Formatted`, not unsupported. **The goal does not hold yet** — the run goes on.

## Maintainer's relevant clarifications

- The issue body states that the maintainer decided, in an earlier run (escalation 10), to declare this shape unsupported in a change of its own, instead of deciding its layout. This is the follow-up that carries that answer.
- Triage comment (agent footer, so agent text, not a clarification): milestone 1.8.0, run after thoenissen/Reihitsu#2122 (now closed), same precheck and FMT-UNSUP spec, each shape in a change of its own.

## Maintainer answers

- (earlier run, carried by the issue) Declare "trivia between the token in front of an accessor list's `{` and the `{`" (properties and indexers) unsupported, in a change of its own. Scope of the answer: the shape as the issue states it; boundary cases the answer does not name stay in question.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Audited SHA

(none yet)

## Open worklist / next step

- Spec author done (967619a): change doc `sdd/changes/2026-12/unsupported-accessor-list-gap.md` (Draft), FMT-UNSUP-025. Lane check: confirmed.
- Pending output questions for the batch before the test implementer: (1) scope — every property/indexer accessor list (bodies, attributes, get-only, directive) vs. only auto-accessor lists FMT-BREAK-024 joins; (2) the CLI reason text; events excluded shown as neighbour. Sections 1 and 4 of the change doc follow from the carried answer.
- Next: skeptic running (02-skeptic.md), then the output-question batch.
