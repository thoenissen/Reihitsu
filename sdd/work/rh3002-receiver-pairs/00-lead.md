# Lead note

Slug: rh3002-receiver-pairs
Branch: claude/happy-ride-yxw4x8 (designated by the session). PR: #2084 (draft)

## Issues
- thoenissen/Reihitsu#2075 — `agent-filed` (goals are proposals). RH3002 Fix All writes a generic-looking invocation for receiver pairs in middle arguments.

## Lane
behavior-change. Reason: the issue's "Done when" requires recording the `(C)` output change in the spec's change doc, so the diff carries a change doc plus production paths (the issue's `Lane: bug-fix` is a proposal). Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Maintainer clarifications
None.

## Maintainer answers
(none yet)

## Decisions taken
| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Inner-pair exemption of drafted RH3002-004 drops protection of other operators | Amend spec: limit exemption to the `<`/`>` the outer pair stands between; RH3002-011 decides directive-condition pairs | Keeps today's outputs for nested shapes, fixes nested issue shape | Output equals today's | pending |
| 2 | Skeptic | Issue goal "Fix All test covers the input" | Replace with a no-diagnostic test on the `int` form | Nothing is reported there after the change | Same visible change the output question covers | pending |

## Follow-up candidates
- RH3002-004: the two paragraphs overlap for arguments between the operators; a later change could remove the duplicate (02-skeptic.md).

## Open worklist / next step
Next: spec author amends spec/change doc per skeptic (02-skeptic.md), then output question batch (readings A/B + extra visible changes), then test implementer. Follow-up candidate: overlapping paragraphs of RH3002-004 (02-skeptic.md).
