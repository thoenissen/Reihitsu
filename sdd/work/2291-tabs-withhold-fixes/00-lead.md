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

First batch, the questions of `01-spec-author.md`, answered "1a 2a 3a 4a":

1. **1A** — while a file holds a tab that RH5601 reports, no code fix is offered in it, except RH5601's own; the exception list is complete.
2. **2A** — a tab counts wherever RH5601 would report it if it were on, also where RH5601 is turned off.
3. **3A** — a fix is offered for a tab in front of a later line of a verbatim or a raw string, for every fix that withholds itself for such a tab today, with the outputs the question shows.
4. **4A** — only a tab in the file that holds the diagnostic withholds the fix, not one in another file the fix changes; for every fix that changes more than one file.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

First batch answered. Next step: a fresh spec author writes the change doc and the full spec diff (`02-spec-author.md`), then the skeptic.
