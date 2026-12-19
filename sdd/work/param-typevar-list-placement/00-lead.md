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
| 8 | Maintainer change | Deferred entries `param-and-return-accessor-attribute-lists-share-a-line` and `rh5523-param-list-on-other-owners-unspecified` | both are decided by the answers; delete them at publish (the latter was written by this run, the former's shape is decided by answer 1A/3A) | the maintainer's answer decides their shape | (this commit) | — |
| 9 | Spec author | RH5529 (`typevar:`) on non-type-parameter owners: answer 4A names only RH5523/RH5524 | Not reported either (SHARED-ATTR-028, RH5529-001) | Answered pattern: the answer's reason (the target is irrelevant; analyzer and formatter agree) gives one output — a `typevar:` list on a type or method is laid out and split like any list (2A), so a rule asking for a merge would report the formatter's output | follows answers 1A–4A | 15b4046 |
| 10 | Spec author | SHARED-ATTR-028 scope: every attribute-target rule vs. only RH5523/RH5524/RH5529 | Every rule (as written) | Keeps the other rules (e.g. RH5513) at today's output — they do not report these lists now; one exemption by owner states it once | no rule's output changes beyond 4A/row 9 | 15b4046 |
| 11 | Spec author | Code-fix outputs that follow the formatter (RH5412–RH5416, RH5418 typevar split; RH5417 `[param: A]⏎set`; RH7101 field split) | Take them as the change doc's section 5 states | Answered pattern: these fixes write the formatter's layout of the node, which answers 1A–3A decide; the fixes' own requirements are unchanged | follows answers 1A–3A; listed in the PR | 15b4046 |
| 12 | Skeptic | Output question 1 (02-skeptic.md): crossed specifiers (`param:` on a type parameter, `typevar:` on a parameter, CS0657) — which rule reports them | Option A: keep today's diagnostics; wording: RH5523/RH5524/RH5529 sentences say "neither a parameter nor a type parameter", SHARED-ATTR-028's parenthetical aligned with SHARED-ATTR-003 | Rare shape: no corpus hit, no damage, formatter output identical under every option; A changes nothing visible (`maintainer.md`, *Rare shapes are the lead's*) | rare shape; listed in the PR's Review notes | 99d10dd |
| 13 | Skeptic | Change doc section 5 misses code-fix outputs (RH5408, RH5401, RH5419, RH5417 on a method, RH5404 with the list on its own line) and the kept blank line in `[param: A]⏎⏎void M()` | Route to the spec author as an amendment; these follow answers 1A–3A (answered pattern, fixes write the formatter's layout) | completeness of the change doc | follows answers 1A–3A | 99d10dd |
| 14 | Skeptic | #1131 goals about the lane and the open-question issues | Drop them (agent-filed; docs-only work done) | the goals are process text, not behavior | nothing visible | — |
| 15 | Test implementer | `[param: A] /** c3 */ void M3()` with documentation mode None: the comment is an ordinary block comment, output `[param: A] /** c3 */⏎void M3()` | Take it | Answered pattern 1A: same output as a `return:` list today | follows answer 1A | 732e31d |
| 16 | Lead | `main` moved (release workflow only) | Merged into the branch before the implementer | no overlap with the run's files | — | cedb8cf |
| 17 | Implementer | Disputed tests (05-implementer.md): 9 formatter tests in AttributedAccessorListInsideJoinTests expect the line behind the list at 7 spaces while the list is at 8; RH5404/RH5417 tests mark two diagnostics but use the single-fix verifier | Tests are wrong; route to the test implementer: expect the accessor indentation the unchanged requirements give (8, as the list), and use the verifier for several diagnostics, keeping the expected texts of change doc section 5 | Unchanged indentation requirements decide the column (an accessor and its lists share the accessor's indentation); the verifier choice is internal | the asserted column follows an unchanged requirement; the fix texts are the change doc's | 251736a |

## Follow-up candidates
- No rule reports `[param: A] void M()` on one line or `[param: A, B]` on a method, which the formatter now rewrites (P11 new-rule candidate, no damage). No corpus hit (the first pass's spec author cloned Scruffy: no `param:`/`typevar:` list in `src/` or Scruffy) → **register** (01-spec-author.md).
- No rule reports `[param: AllowNull] set;` sharing a line in a multi-line accessor list (RH5530-001 checks only method-target lists); no damage, no corpus hit → **register** (02-skeptic.md).
- `[typevar: A]⏎int b` (crossed specifier on a parameter): formatter joins it, no rule reports it; no damage, no corpus hit → **register** (02-skeptic.md).

## Worklist / next step
- 01 spec author done (15b4046): change doc `sdd/changes/2026-12/param-typevar-lists-on-declarations.md` (Draft), new SHARED-ATTR-028 (uncovered until tests).
- 02 skeptic done (0004599): proceed after amendment.
- 03 spec author done (99d10dd): change doc Accepted; no output questions open.
- 04 test implementer done (732e31d, 42a9a9f): 43 formatter + 33 analyzer tests fail on unchanged code, as intended.
- 05 implementer done (e1918f6, a142aa4): one-line change in `AttributeTargetUtilities.TryResolveLayoutTarget`; 11 tests disputed.
- 06 test implementer done (251736a, f364cd6): 11 tests corrected, all pass.
- 07 cleaner done (8acd50f): clean, 0 warnings.
- 08 spec checker (806ad40): one finding for the lead (stale deferred entries) — carried out: both entries deleted (row 8); register entries written for the three candidates (two files: param-typevar-list-sharing-a-declaration-line-unreported, typevar-list-on-a-parameter-joined-unreported).
- 09 auditor (27936c3): pass, audited SHA 8c401a1130dfb1a0f622555d382b501723ada3c4; one comment finding (FC-031, TryResolveLayoutTarget summary cites SHARED-ATTR-003 for the crossed case).
- 10 cleaner (3fbf848): comment fixed; TEXT-ONLY PROOF PASS against 8c401a1 (lead re-ran).
- Next: validator (11) on final tree; then note, delete sdd/work, trigger, PR.
- Then skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator.
