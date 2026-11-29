# Lead — rh1002-comparer-judgement

Branch: `claude/admiring-sagan-cax9hi` (designated by the session). Draft PR: thoenissen/Reihitsu#2018.

## Issues

| Issue | agent-filed | Lane on its own | Reason |
|---|---|---|---|
| thoenissen/Reihitsu#1290 | yes | behavior change | New reports (P16 extension: parentheses, `!`, `throw` arms are transparent for argument/initializer values, RH1001/RH1002); the maintainer reads it as an extension; SHARED-EQUAL-002 leaves these forms unspecified, so a change doc is needed. The issue's agent comment adds a `default(T)`-of-type-parameter instance (proposal, agent text, not a maintainer clarification). |
| thoenissen/Reihitsu#1295 | yes | behavior change | New reports: look through `Nullable<S>` and tuples, recognize collection expressions (`with(comparer)` counts, `[...]` converted to `HashSet<S>` is a creation without comparer). |
| thoenissen/Reihitsu#1296 | yes | behavior change | RH1002 method list extended (CountBy, AggregateBy, LeftJoin, RightJoin, ImmutableHashSet.Create/CreateRange, ImmutableDictionary.CreateRange) and query clauses `group`/`join` reported at the clause keyword. |
| thoenissen/Reihitsu#1297 | yes | bug fix | SHARED-EQUAL-002 already covers a comparer parameter only when its `T` is the compared type; the value comparer of `ToImmutableDictionary` is taken as key comparer. |

Run lane: **behavior change** (maintainer answer 1). Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when there are follow-up candidates. No role skipped.

Blocker thoenissen/Reihitsu#1260 is closed (merged as #1359), so SHARED-DIAG-005/-007 wording is on `main`.

## Maintainer answers

1. Escalation 8 (lanes differ: #1297 bug fix, the rest behavior change) — answer **A**: one run, one PR, all four issues in the behavior-change lane.

2. Batch 1 (shape questions, from 01-spec-author plus two neighbours) — answers **1A 2A 3A 4A 5A**:
   - Q1 RH1002: also report FullJoin, ImmutableHashSet.CreateBuilder, ImmutableDictionary.Create/CreateBuilder/CreateRangeWithOverwrite, FrozenSet.Create, FrozenDictionary.Create (complete list for .NET 11).
   - Q2 RH1001: a collection expression converted to HashSet<S> is reported on its opening `[`.
   - Q3 RH1002: a comparer counts only when passed to the key-comparer parameter (value comparer of type IEqualityComparer<S> does not exempt).
   - Q4: default(T) is a null comparer when T is known to be a reference type: `class`, `class?`, or a class-type constraint.
   - Q5 RH1001: Nullable<T> and tuples are looked through at every nesting level.
3. Batch 2 (shape, from 03-skeptic #1295): anonymous types and records holding a struct without equality members — answer **A**: one case; only `Nullable<T>` and tuples are looked through, as drafted; anonymous types/record structs/record classes stay unreported. The question goes to an agent-filed follow-up.
4. Batch 3 (from 06-implementer): `default(TU)` with `where TU : TR`, `TR : class, IEqualityComparer<S>` — answer **A**: not reported, like an unconstrained type parameter; `default(T)` is a null comparer only when the compiler knows T is a reference type. Supersedes decision 2.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author 02 | One change doc per issue or grouped by cause? | Three docs grouped by cause (#1290+#1297, #1295, #1296) | several-issues.md allows one doc for issues sharing a cause | change-doc structure is internal | 47fb9c2 |
| 2 (superseded by answer 4) | spec author 02 | Does a type parameter constrained to another reference-type type parameter count as a reference type for `default(T)`? | Yes | follows the maintainer's answer 2/Q4 ("known to be a reference type"); keeps today's report | covered by answer 2/Q4 | 47fb9c2 |
| 3 | spec author 02 | Leave a `switch` whose arms all throw and `??` with a `throw` right operand unspecified | Accept | no issue names them; rare shapes | no output changes for them | 47fb9c2 |
| 4 | spec author 02 | Spawn a fresh spec author for the full draft instead of continuing | Fresh | first agent's context growth 128k with a cold cache (above the ~50k threshold) | process only | — |
| 5 | skeptic 03 | Architecture finding: SHARED-DIAG-005 (parentheses, `!`, `throw` transparency) is implemented in four places (two paths in `EqualityComparerArgumentUtilities`, RH1001 `HasExplicitEqualityComparerInitializer`, RH1001 `IsAnalyzedByTargetTypeReference`) and the two helper paths disagree | Change the structure in this run: one owner of the unwrap/transparency decision that all four places use; no new per-site copy of the `throw`/parentheses handling | Extending each copy would add a fourth statement of the rule (findings.md: narrow fix would itself add copies); all four are in components the run changes. If it needs > ~100 production lines or a new type, the implementer reports it and it becomes escalation 9 | Outputs are those the spec decides; structure is internal | — |
| 6 | skeptic 03 | Change doc misses members of the wrapped class (`((switch))`, `((x)?.y)`, `(conditional)!`, `(null as …)!`); `System.Enum` constraint in SHARED-EQUAL-005; 8-tuple in SHARED-EQUAL-003 example | Spec-author amendment (fresh agent): add the members to the change doc, a `( … )!` line to SHARED-EQUAL-002's example, the 8-tuple to SHARED-EQUAL-003's example, and leave a `System.Enum` constraint unspecified | Already decided by "at every level" / SHARED-DIAG-005; Enum case uncallable | the added members follow SHARED-DIAG-005 (P16, maintainer decision); Enum case no caller can reach | — |
| 7 | skeptic 03 | #1290 instance `Distinct(flag ? null : Default!)` is already reported today | Drop that instance from the goals; its real counterpart `(flag ? null : Default)!` is covered | agent-filed goal, nothing changes for it | output unchanged | — |
| 8 | auditor 12 | Stale XML summary of RH1001 `OnImplicitObjectCreation` (pre-existing; the run changed its call arguments) | Fix it with the auditor's comment finding (cleaner, text-only, proven by verify-text-only) | Cleanup in a method the run touches; comment only | comment only | — |
| 9 | before publishing | Follow-up for the location of a generic factory called through `using static` without member access (12-auditor hint) | Drop, not passed to the issue manager | `using static` of the immutable/frozen factory classes is a rare input class (policy: a candidate that only serves a rare input class is not a follow-up); the location stays a reported diagnostic on the whole call | no output changes | — |

## Follow-up candidates

- RH1002 reports `ToImmutableHashSet`/`ToImmutableDictionary` called on a builder, which keeps the builder's own comparer — a false positive when the builder was created with a custom comparer (02-spec-author, Follow-up candidates; pre-existing, outside the run's issues).
- RH1001/RH1002 look through anonymous types and records that hold a struct without equality members — agent-filed follow-up carrying the shape question in output-question form (03-skeptic, #1295 Output questions / Follow-up candidates; maintainer answer 3 = A).
- Analyzer tests default to the .NET 9 reference assemblies while the specs target .NET 11; consider raising the default for every analyzer test (05-test-implementer).
- RH1002-005 does not decide the location of a generic method called through `using static` without a member access (e.g. `CreateBuilder<S>()`); today the whole call is reported; the new factories make it more reachable (12-auditor, Hints).

## Open worklist / next step

- Spec author (01, de01edb) handed over a shape question. Asked batch 1 (Q1–Q3 from 01 plus Q4 default(T) constraints and Q5 recursive Nullable/tuple, from its internal choices, as neighbours). Spec author 02 (47fb9c2): change doc written, no output questions. Skeptic 03 (8db99b5): #1290 proceed, #1295 output question (shape: anonymous types/records), #1296 proceed, #1297 proceed. Spec author 04 (9728dd1): amendment done. Change docs accepted by the lead (Status set to Accepted by the spec author in its next follow-up). Batch 2 answered (3). Test implementer 05 (70a5718, cbf9245): tests written; new `Net110ReferenceAssemblies` helper for newer APIs. Implementer 06 (a1dae1e, 164e37a): tests pass; decision 5 carried out in `EqualityComparerArgumentUtilities` (~90 lines, no new type). Implementer disputes decision 2 (`default(TU)` with `TU : TR`, `TR : class`: TU can be a struct implementing an interface TR, so not known to be a reference type; Roslyn IsReferenceType false). Not named by answer 2/Q4 -> output question asked at once (batch 3), since it changes a test's expected value. Answered (4A). Answer 4 routed: spec author 07 (826697b, change docs Accepted), test implementer 08 (8b4ad3a), implementer 09 (301e240, uses Roslyn IsReferenceType). Release build broken by S3358 at RH1001 analyzer line 178 (from a1dae1e) -> cleaner. Cleaner 10 (4c63729): clean, S3358 fixed, Release 0 warnings. Spec checker 11 (4e69a11): consistent. main not ahead (af11578); build green; no open output questions. Auditor 12 (6961e48): pass, text cleanup (1 comment finding). Audited SHA 8081a2a. Next: cleaner for the comment findings (+ decision 8), prove with `scripts/verify-text-only.sh --base 8081a2a --head worktree`, Cleaner 13 (a3215ee): comment fixes done; TEXT-ONLY PROOF PASS against 8081a2a (no second audit). Validator 14 (8a8d133): pass, all default projects green, line-count rows green. Lane check on head confirmed. No escalation 10 open. Next: issue manager (15) with follow-up candidates 1–3 (4 dropped, decision 9), then note, delete sdd/work, trigger commit, PR.
