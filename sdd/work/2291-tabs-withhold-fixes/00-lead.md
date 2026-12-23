# 00 — Lead

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2291 (`agent-filed`) |
| Slug | `2291-tabs-withhold-fixes` |
| Branch | `claude/awesome-edison-57fb91` |
| Pull request | thoenissen/Reihitsu#2454 (draft claim) |
| Lane | `behavior-change` — the issue requests changed code-fix behavior, with a change doc |
| Roles | all: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates marked `issue` |

## Issue status

The issue is `agent-filed`, and it and its comments carry the agent footer, so the decision it attributes to the maintainer is a proposal until the maintainer confirms the outputs. thoenissen/Reihitsu#2241 (closed as not planned) was closed in favor of this issue; thoenissen/Reihitsu#2290 (the same idea for comments) is a later run of its own and is not part of this one.

## Intake check

Run with `scripts/apply-fix.sh` on `dedcf31`, LF and CRLF alike:

| Input | Rule | Result on `main` |
|---|---|---|
| Tab indents the line the fix changes | RH5103 | fixed |
| Tab indents the next statement | RH5103 | fixed |
| Tab indents an unrelated member | RH5103 | fixed |
| Tab only inside a verbatim string elsewhere | RH5103 | fixed |
| Tab only inside a comment elsewhere | RH5103 | fixed |
| Tab between two tokens of an unrelated member | RH5102 | fixed |
| Tab in front of the second line of a verbatim string argument of the reported call | RH5102 | no fix offered |

The goal does not hold yet: outcomes 1 and 2 of the issue (no fix) and part of outcome 3 (fix offered) differ from `main`.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

Next step: spec author, first pass (shape questions).
