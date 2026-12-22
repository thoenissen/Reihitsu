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
| 3 | Skeptic | Which engine does the check use? | ArchUnitNET | Already referenced and loaded, about 4 s against 20 s; blind only to constants and enum members | Test code | |
| 4 | Skeptic | Do `Reihitsu.Tooling` and `Reihitsu.Playground` count as production callers? | No; the callers are `Assemblies.Implementation` | No member's result depends on it; a helper only a development tool needs is not product code | Test code | |
| 5 | Skeptic | Does the check cover internal members too? | Yes, public and internal | `InternalsVisibleTo` lets a test keep an internal member alive just as a public one; same data, same loop | Test code | |
| 6 | Skeptic | Reachability to a fixed point or one step? | Fixed point | Finds dead chains; a short loop over data already read | Test code | |
| 7 | Skeptic | Issue goal: every public member without a caller fails | Narrowed: constants and enum members are excluded, with the reason stated in the check; no exclusion by member name; none for overrides and interface implementations, which Core does not have | The compiler inlines them, so no reference exists in IL | Goal of an `agent-filed` issue about a test | |
| 8 | Skeptic | Which members are removed? | `FluentChain.AttachedParts` with `FluentChainAttachedPart` and `FluentChainAttachedPartKind`; `FluentChainLink.Node`; `OrderingDeclarationUtilities.TryGetMemberDeclaration`; `OrderingDeclarationUtilities.ChangesInitializerExecutionOrder` | Dead by three independent methods (01-skeptic.md) | No production IL references them | |
| 9 | Audit | Who repairs audit #2, a comment in a test helper? | The test implementer, with #1 | It owns the new file, and one worklist costs one spawn | Test code | |

## Follow-up candidates

_None._

## State

- Done: skeptic (01), test implementer (02, reproduced), spec author (03, names only), implementer (04, tests pass), cleaner (05, clean), spec checker (06, consistent), main merged.
- Audited: 78457df3 (07, findings: 1 medium, 1 low; production clean).
- Repair round 1, worklist: audit #1 and #2, both to the test implementer (08); then cleaner, spec checker, auditor on the repair, validator.
- Repair round 1: tests repaired (08), cleaner (09, clean), spec checker (10, consistent). Auditor on the repair (11, pass); audited SHA 97760268. The hint in 11 is not acted on: no Core member has the case. Next step: validator (12), publish; no follow-up candidates, so no issue manager.
