# Lead notes — rh1002-builder-conversions

Branch: claude/fervent-rubin-hexc67. Draft PR: thoenissen/Reihitsu#2088.

## Issues
- thoenissen/Reihitsu#2030 — `agent-filed`. RH1002: `ToImmutableHashSet()` / `ToImmutableDictionary()` called on an immutable builder that keeps its own comparer are not reported.

## Lane
behavior-change (requested changed behavior of an existing rule; the issue says it touches RH1002-001 and needs a change doc). Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Maintainer answers
- None yet. The issue comment naming option A carries the agent footer, so under `sdd/policy.md` (*Issue intake*) it is agent text, a proposal, not a maintainer answer. The visible output changes in the change doc (including the builder created without a custom comparer, and a builder received as a parameter) are an output question for the batch before the test implementer.

## Decisions taken
| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

## State
Spec author done (c9b405b, handover 01). Next: skeptic, then output-question batch, then test implementer.
