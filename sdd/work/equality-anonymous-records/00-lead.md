# Lead — equality-anonymous-records

- Issue: thoenissen/Reihitsu#2031 (`agent-filed`, labels enhancement, analyzer) — RH1001/RH1002: whether anonymous types, record structs, and record classes that hold a struct without equality members are looked through like `Nullable<T>` and value tuples.
- Slug: `equality-anonymous-records`
- Branch: `claude/charming-bardeen-84s30n` (session-designated); draft PR thoenissen/Reihitsu#2096
- Lane: **tests** (specs and tests for existing behavior). The issue's `Lane: behavior-change` line is a proposal. The unchanged SHARED-EQUAL-001 already decides the issue's option A: a type lacks equality members only when it is a struct (or a nullable value type or value tuple per SHARED-EQUAL-003); classes — anonymous types and record classes are classes — and record structs MUST NOT be treated as lacking them. So no intended behavior changes; the run writes the clarification (that these types are not looked through) into the shared spec and covers each kind in RH1001 and RH1002 with tests. No change doc (`sdd/README.md`, *When a change doc is required*: a clarification).
- Roles: spec author (clarification) → skeptic (spec against the code) → test implementer → cleaner → spec checker → validator. Skipped: implementer (no production change in this lane), auditor (not in the tests lane).

## Issue clarifications

- An issue comment under the maintainer's account carrying the agent footer records a triage decision for option A (only `Nullable<T>` and tuples are looked through; reports stay as on `main`; record it in the spec). Per `sdd/policy.md` it is agent text, i.e. a proposal; it agrees with what the unchanged SHARED-EQUAL-001 already demands.

## Maintainer answers

(none)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Lane and change doc | Tests lane, no change doc; drop the issue's "with a change doc" goal | Option A is today's behavior and already demanded by SHARED-EQUAL-001; a clarification needs no change doc | No output changes; the unchanged SHARED-EQUAL-001 decides every case of the issue | claim |
| 2 | Lane | Ask the maintainer to confirm option A? | No | An unchanged requirement decides the output (`maintainer.md`: not in question) | as above | — |

## Follow-up candidates

(none)

## Worklist / next step

- Spec author done (01, commit acfac2e): SHARED-EQUAL-006 added. Lane check: tests confirmed.
- Next: skeptic (spec against the code).
