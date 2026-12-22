# Run core-member-callers

- Issue: thoenissen/Reihitsu#2397 (`agent-filed`: its goals are proposals). No comments, no maintainer clarifications.
- Branch: `claude/wonderful-fermi-mswp3p` (designated by the session). Base: `3073d74`.
- Intake check: none; no repository script runs the issue's input (a test that does not exist yet).
- Lane: **bug-fix**. The run adds an architecture test and removes the dead `Reihitsu.Core` members it finds, a change of production paths that changes no intended behavior. The issue's `Lane: tests` holds only if every dead member were excluded instead.
- Roles: skeptic, test implementer, spec author (code-owner entries only), implementer, cleaner, spec checker, auditor, validator. Issue manager only when a follow-up is marked `issue`.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Remove or exclude `FluentChain.AttachedParts` with `FluentChainAttachedPart` and `FluentChainAttachedPartKind`? | Remove, and delete the deferred-register entry `fluent-chain-unread-attached-parts` that asks for it | An exclusion for a known dead member defeats the check; `squad/findings.md`, *Scope*, admits a registered cleanup the run touches | Internal model that no production code reads | |
| 2 | Order | When does the spec author run? | After the test implementer, not first | The specs change only in their code-owner entries, and the set of removed types is complete only once the check has run | Code-owner entries describe no behavior | |

## Follow-up candidates

_None._

## State

- Next step: skeptic.
