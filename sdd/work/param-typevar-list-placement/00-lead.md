# Lead — param-typevar-list-placement (maintainer change after publishing)

- Issues: thoenissen/Reihitsu#1557, thoenissen/Reihitsu#1131 — both `agent-filed`.
- Branch: `claude/affectionate-dirac-ip8nd4`. PR: thoenissen/Reihitsu#2329 (set back to draft while this change runs).
- Slug: `param-typevar-list-placement`. Run note: `squad/notes/2026-12-19-param-typevar-list-placement.md` (the record of the first pass).
- Lane: **behavior change** (widened from tests on the maintainer's answer below: formatter output and analyzer output change; a change doc and production code are needed).

## State before this change

The first pass (published at 865fee1) wrote down today's output: on an owner other than a parameter, a type parameter, or a lambda, a `param:`/`typevar:` list stays on the line of the token behind it (FMT-BREAK-027), is never split (FMT-STRUCT-028), and lists of one such target are merged (FMT-STRUCT-029, FMT-BREAK-032); #1131's `Uses`/`Why:` references were added. The maintainer rejected the placement part.

## Maintainer answers

The maintainer said the first pass's placement is wrong: on declarations, whether a list is a plain attribute list or a `param:`, `typevar:`, `return:` etc. list must not matter. Asked as four output questions (summarized), answered "as recommended" (1A, 2A, 3A, 4A), with the stated reason that the target of an attribute list is irrelevant:

1. **1A** — On a declaration (type, member, delegate, enum member, local function, …), a `param:` or `typevar:` list starts its own line like every other list, and the declaration starts its own line behind its last list. `[typevar: A]⏎class D<T>` stays so; `[param: B]⏎[return: R]⏎void M(int a)` stays so (today they are joined: `[typevar: A] class D<T>`, `[param: B] [return: R]⏎void M`).
2. **2A** — Such a list with several attributes is split into one attribute per list, like any declaration list: `[param: A] [param: B, F]⏎void M` → `[param: A]⏎[param: B]⏎[param: F]⏎void M` (today merged into `[param: A, B, F]`).
3. **3A** — Accessors: in an accessor list laid out over several lines, a `param:`/`typevar:` list starts its own line and is split, like any other accessor list (`[param: A]⏎set => …` keeps the line break). In an accessor list that stays on the declaration's line, every list stays on that line and lists of one target are merged, as today for every target (`int Q { get; [param: A] [param: B] set; }` → `int Q { get; [param: A, B] set; }`, unchanged).
4. **4A** — RH5523 and RH5524 check only lists whose owner is a parameter; on a method, type, accessor, or other non-parameter owner a `param:`/`typevar:` list is not reported by them (`[param: A]⏎void M(int a)` is not reported).

Unchanged by the answer: a parameter's and a type parameter's own lists stay inline; a lambda's own lists stay on its line whatever their target (accepted change doc `sdd/changes/2026-12/attribute-list-line-breaks.md`). The answer's reason ("the target is irrelevant") is an answered pattern for every other declaration owner and every other position where a `param:`/`typevar:` list sits on a non-parameter owner.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane for the batch | tests | first pass: writing down existing behavior | internal | claim |
| 2 | First pass | Q1 `[param: A] [B]⏎void U()` | Reading A (today's output) — **superseded by maintainer answers 1A–3A** | rare shape | — | 5e6637f |
| 3 | First pass | #1131 `Uses` rows: only SHARED-ATTR-003/-004/-006/-015 | kept unless the change makes them stale | internal | spec references are internal | 51c402a |
| 4 | First pass | line break between two attributes of a `param:` list on a non-parameter owner kept | **superseded**: under 2A such a list is split like any declaration list (FMT-STRUCT-028/FMT-BREAK-068 apply) | rare shape | follows answer 2A | 5e6637f |
| 7 | Maintainer change | Lane | widen tests → behavior change | answers change formatter and analyzer output | lane is internal | — |
| 8 | Maintainer change | Deferred entries `param-and-return-accessor-attribute-lists-share-a-line` and `rh5523-param-list-on-other-owners-unspecified` | both are decided by the answers; delete them at publish (the latter was written by this run, the former's shape is decided by answer 1A/3A) | the maintainer's answer decides their shape | — | — |

## Follow-up candidates
(none open)

## Worklist / next step
- Next: spec author (01) — change doc + spec diff carrying answers 1A–4A; replaces the first pass's placement statements.
- Then skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator.
