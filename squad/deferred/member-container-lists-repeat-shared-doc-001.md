# The member specs RH8020 to RH8029 each list the containers that SHARED-DOC-001 states, in a narrower form

| | |
|---|---|
| Kind | cleanup |
| Component | RH8020 to RH8029 (SHARED-DOC-001) |

## Input

RH8020-001 to RH8029-001 in `sdd/specs/analyzer/RH8020.md` to `RH8029.md` each say in whose body the member is declared, while SHARED-DOC-001 in `sdd/specs/shared/element-documentation.md`, which they also refer to, states the containers for every element kind.

- None of the ten lists names a union.
- RH8024-001 and RH8025-001 do not name the extension block. Extension indexers compile in C# 15.

A reference to SHARED-DOC-001 instead of a list would leave one statement.

## Output today

The lists and SHARED-DOC-001 do not agree. The analyzers follow SHARED-DOC-001: RH8024 and RH8025 report indexers of an extension block, and RH8021, RH8023, RH8025, RH8027, and RH8029 report members without an access modifier in a union body. Checked with `scripts/apply-fix.sh --diagnostics-only <RH####>` on a compiled fixture, so no diagnostic is wrong or missing.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | private-group-rule-pages | #2426 |
