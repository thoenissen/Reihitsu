# Lead — spacing-pairs

- Issues (prompt order): thoenissen/Reihitsu#1440, thoenissen/Reihitsu#2179, thoenissen/Reihitsu#2153 — all three carry `agent-filed`.
- Slug: `spacing-pairs`. Branch: `claude/hopeful-brown-na6rt1` (session-designated). Draft PR: thoenissen/Reihitsu#2307.
- Lane: **behavior-change**. All three request new formatter spacing behavior in `HorizontalSpacingPhase` (`sdd/specs/formatter/horizontal-spacing.md`), with a change doc; one shared mechanism, so one run.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Intake check (2026-12-13, `scripts/format.sh` on `main` 94398a0)

Input: `sdd/work/spacing-pairs/intake-input.cs.txt`. Result: no goal holds yet.

- `arr [0]`, `typeof (C)`, `new List<int> ()`, `global :: System.String.Empty`, `M (a, ...)`: unchanged (author gap kept).
- `public(int, int) G;`, `static(int A,int B)M()` → `static(int A, int B) M()`, local `static(int, int) K()`: no space behind the modifier.
- `new int[] {1, 2}` → `{1, 2 }`; `new byte[]{1,2}` → `new byte[] {1, 2 }`; `new[]{1,2}` → `new[] {1, 2 }` (asymmetric).
- `o is string{Length:1}` → `o is string {Length: 1 }`.
- `N(a)switch{...}` → `N(a)switch` (no space).
- `s[ .. 1]` → `s[.. 1]`; `text[from .. to]` unchanged.
- `when!b`, `when-a > 0`, `when(b)` (catch filter and switch arm): unchanged.

## Maintainer's clarifications (issue comments marked "Maintainer decision (1.9.0 question round)", question 6, answer A)

Note: these comments carry the agent footer; they record the maintainer's answers of the 1.9.0 question round and are taken as the decided outputs.

- #1440: one space behind a member's or local function's modifier in front of a tuple type (`public (int, int) G;`, `static (int, int) F() => default;`, local `static (int, int) K() => default;`). Already decided and kept: one space inside both braces of a one-line initializer (`new int[] { 1, 2 }`, `new[] { 1, 2 }`), no space before the `[` of an element access or the `(` of an invocation (`arr[0]`, `typeof(C)`, `new List<int>()`), no space around `::` (`global::System`). Items of the issue body already shipped per the 2026-11-16 inventory comment: `?:` (FMT-SPACE-018), name colons (019), `when`-related (020 — check), constraint colons (009), relational-pattern and modifier gaps (023, 024).
- #2179: property-pattern brace `o is string { Length: 1 }`; modifier + tuple type `static (int A, int B) M()`, `public (int, int) G;`; `)` or `]` before `switch`: `N(i) switch`; range operator tight: `s[..1]`, `text[from..to]`, while a spread element in a collection expression keeps its space (`[.. items]`). Initializer braces as under #1440.
- #2153: one space behind every `when` keyword — case label, switch-expression arm, catch filter: `case 2 when !b:`, `case 3 when -i > 0:`, `catch (System.Exception) when (b)`, `int when (b) => 10,`. `when` is a listed non-goal of the horizontal-spacing spec, so a change doc is needed.
- A change doc for `sdd/specs/formatter/horizontal-spacing.md` covers the run.

## Maintainer answers

- Earlier rounds (recorded before this run; source: issue comments and branch `coordinator`, `sdd/work/coordinator/state.md` 2026-12-11 "6A spacing rows a–g", `inventory/survey-1.9.0.md` question 6): every output the change doc lists is decided — invocation/element access/`typeof`/`::`/initializer braces (#958, #1440), explicit-interface dot (#1107 Q1), function-pointer brackets (#1369 SP-Q2), modifier before tuple type, property-pattern brace, `)`/`]` before `switch`, tight range with spread keeping its space, one space behind every `when` (1.9.0 round, question 6 A). These are resolved and not re-asked.
- Batch 1 (2026-12-20, before the test implementer): Q1 constructor-initializer/base-type argument lists, Q2 `default`/`sizeof`/`checked`/`unchecked`, Q3 space before `switch` whatever ends the expression (03-spec-author.md). Answer (2026-12-20): **1A, 2A, 3A** — Q1: `: this(0)`, `: base(1)`, primary-ctor base `B(a)` tight; attribute `[Obsolete ("x")]` stays as written (follow-up F1). Q2: `default(int)`, `sizeof(int)`, `checked(a + 1)`, `unchecked(a + 1)` tight (and `__makeref` etc. alike). Q3: one space in front of every switch expression's `switch` whatever token ends the expression, incl. `r.End.. switch`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Keep #1440's explicit-interface dot (`void I . M()` → `void I.M()`) and function-pointer brackets (`delegate*<int, void>`) in the run? | Keep both | Decided goals of #1440's body (#1107 Q1, #1369 SP-Q2), still open on `main`; RH6016 already reports the dot | Outputs decided in those rounds; still shown to the maintainer in the batch as change-doc output changes | 9179a7f |
| 2 | skeptic | FMT-SPACE-038 covers only a declared type that is itself a tuple; `public(int, int)[] A;`, `public(int, int)? N;`, local `static(int, int)[] K()` stay tight | Widen to "the declared type starts with the `(` of a tuple type" | Answered pattern: #1440 row b answer, reason "the modifier is a keyword in front of a type"; gives one output (one space) | Follows answered pattern (6A row b); listed in the PR's Review notes | (amendment) |
| 3 | skeptic | #1440 goal "check RH6021's exemption for consistency" | Drop from this run | The issue defers analyzer questions to a later change; analyzer reporting is F5 | No analyzer output changes in this run | — |
| 5 | implementer | Disputed row `InitializerBraceSpacingTests…` "Implicitly typed stackalloc" expects `stackalloc[] { 1, 2 }` | Test is wrong: expect `stackalloc [] { 1, 2 }` | Unchanged FMT-SPACE-024 example writes `stackalloc [] { 1 }` | Unchanged requirement decides it | (repair) |
| 6 | implementer | `VerbatimIdentifierKeywordSpacingTests.VerbatimStringLiteralBehindAKeywordKeepsItsGap` asserts `when@"y"` stays | Test is wrong for `when`: expect `when @"y"`; other keywords of that test unchanged | Answered pattern: 1.9.0 Q6 row e, "one space behind every `when` keyword" | Follows answered pattern; listed in PR Review notes | (repair) |
| 7 | implementer | FMT-SPACE-040 turns `[.. ..5]` into `[....5]` | Amend 040: the gap between a spread's `..` and a range's `..` behind it is not 040's; it keeps the spread's gap as written (`[.. ..5]` stays) | Maintainer's #2179 answer: only the range operator is tight, a spread element keeps its space | Follows the maintainer's answer; listed in PR Review notes | (repair) |
| 8 | implementer | Eight new rule types vs folding into existing rules | Keep one type per requirement | Keeps FMT-SPACE-002's order; the issue's own fix, not a structural change (escalation 9 does not apply) | Internal structure | a478484 |
| 9 | auditor (12) | Finding 1: range `..` glued to a neighbouring dot (`a[1 .. .5]` → `a[1...5]`, CS8635) | Repair round 1: state FMT-SPACE-040's boundary by the cause — the gap is not decided when the token on the other side ends or starts with `.` — replacing the spread-only guard; such gaps stay as written | Refuse by the cause, not the cell (findings.md); safety rail repaired in scope | Leaving a gap as written for a rare class is not in question; `[.. ..5]` etc. unchanged; Review notes | (repair) |
| 10 | auditor (12) | Finding 2: `ArgumentListSpacingRule` copies `AttachedPartGapUtilities.StartsAttachedPart` | Repair: decide through the shared owner | One owner per decision (FC-015) | Same outputs | (repair) |
| 11 | auditor (12) | Finding 3: stale "keeps its gap" sentences at horizontal-spacing.md 1372, 1906, 2045, 2063 | Repair by spec author | Spec text only | Text only | (repair) |
| 4 | lead | Merge `origin/main` (29 commits, squad process changes) after the skeptic, as the maintainer asked | Merged, no conflicts; FMT-SPACE-034..041 still free on main | Maintainer request | No output of the run changed | (merge) |

## Follow-up candidates

- F1 (01-spec-author.md): `(` and `[` in declarations, types and attributes — `int []`, `new int [3]`, `this [int i]`, `[Obsolete ("x")]`, `void N ()`.
- F2 (01-spec-author.md): `public delegate(int, int) D();` and `extern~C();`.
- F1 extension (02-skeptic.md): `delegate (int x)`.
- F3 (02-skeptic.md): space in front of a positional pattern's parenthesis (`o is T (1, 2)`) — carries an output question.
- F4 (02-skeptic.md): gap behind a spread's or slice pattern's `..` — carries an output question.
- F5 (02-skeptic.md): analyzer rules reporting the newly decided pairs (RH6006/RH6007 check only after the bracket; RH6001 has no `when`).
- F6 (18-auditor.md): pre-existing on `main` — the line-break join writes no separator between two `..` tokens (`a[1 ..⏎..2]` → `a[1....2]`, CS8635); cause `TokenSeparationUtilities.WouldMergeIntoOneToken` misses `..`+`..`. Damages user code (a parsing file stops parsing) → `issue`, filed as `bug`, named first in the PR's Review notes. Only non-compiling inputs reach it.
- Filter (lead, 2026-12-20; corpus = `src/`, `thoenissen/Scruffy` not reachable from this session):
  - F1 + extension → `issue`: attribute argument lists occur in 585 files (e.g. `src/Reihitsu.Analyzer.CodeFixes/Rules/Naming/RH4112ProtectedPropertyCasingCodeFixProvider.cs:17`), method declarations' and array types' `(`/`[` everywhere (e.g. `src/Reihitsu.Core/OrderingDeclarationUtilities.cs`). No damage.
  - F2 → `register`: no corpus hit for `delegate(`-tuple or `extern~`. No damage.
  - F3 → `register`: no corpus hit for a positional pattern behind `is T`. No damage.
  - F4 → `issue`: spread elements in `src/Reihitsu.Core/RewriteBindingUtilities.cs:69`. No damage.
  - F5 → `issue`: the decided pairs (invocations, element access, `when`, `switch`) occur throughout `src/`; analyzer side named as later work by #1440. No damage.
  - F6 → `issue` (`bug`): damages user code.
- (old) All candidates need the follow-up filter facts (corpus hit / damage) before publish (`sdd/policy.md`, *Follow-up filter*); F5 is analyzer behavior, same filter.

## State

- Last step finished: spec author (commit 9179a7f, verdict spec written; change doc `sdd/changes/2026-12/token-pair-spacing.md`, Draft; FMT-SPACE-034..041).
- Spec author added two goals from #1440's body that were decided earlier (#1107 Q1 explicit-interface dot, #1369 SP-Q2 function-pointer angle brackets).
- Open output questions for the batch before the test implementer: Q1 `: this (0)`/`: base (1)`/primary-ctor base tight; Q2 `default (`/`sizeof (`/`checked (`/`unchecked (` tight; Q3 space before `switch` whatever precedes it — full text in 01-spec-author.md. Plus every visible output change the change doc lists.
- Paused by the maintainer 2026-12-13; resumed 2026-12-20.
- Skeptic done (02-skeptic.md, 801ce87): proceed all three; amend 038; Q3 rows incomplete (add `$"x"switch`, `"""x"""switch`, `'c'switch`, `i--switch`, switch-expression `}` before `switch`).
- Maintainer answers: source records on branch `coordinator` (`sdd/work/coordinator/state.md` 2026-12-11 "6A spacing rows a–g", `inventory/survey-1.9.0.md` question 6).
- Process: main's squad changes merged — prompts carry `SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/spacing-pairs/timing.log`; follow-up filter; ask every output question no example decides.
- Spec author amendment done (03-spec-author.md, 0358a99): 038 widened; Q3 now 13 rows. Internal choices accepted (keep 038 title; pointer row in prose only; RH6021 named as left out).
- Spec author 04 (6aa120e): answers carried in, change doc Accepted; 035 and 039 retitled, `__arglist` under 034 (parsed as invocation) — internal choices accepted.
- Test implementer 05 (2a36e4e): tests written; 76 formatter cases + RH3202 case fail on spacing only; architecture 311/311.
- Implementer 06 (a478484 code, 01a5c9d handover): test disputed — decisions 5–7.
- Spec author 07 (551cd02): 040 amended; `[....5]` was a non-compiling output (CS8635), a safety rail repaired in scope by decision 7.
- Test implementer 08 (9f3037f), implementer 09 (b75a30c code, 9b97895 handover): all run tests pass.
- Cleaner 10 (fbcf9fe): nothing to change, 0 warnings. Spec checker 11 (5bfdd21): consistent, no findings.
- Merged origin/main 681eb32 (tooling only, no overlap); build green.
- Auditor 12 (e62b5b1, audited c2a030b vs main 681eb32): #1440 findings, #2179 findings, #2153 pass. Repair round 1 of 3: decisions 9–11.
- Repair round 1 done: spec author 13 (f99786e), test implementer 14 (7420274), implementer 15 (1c91dd7), cleaner 16 (7c11254, clean), spec checker 17 (01e95f3, consistent). Build green; main not moved.
- Auditor 18 (b832e75): pass for all three; **audited SHA df658984cf1fb71749e973a4f016b52316b4a2f8**. Findings 1–3 closed.
- Validator 19 (3ba45d3): pass, full default set + line-count rows. Lane check on head: confirmed.
- Next (in progress): issue manager (20) for F1, F4, F5, F6; then + issue manager; note; delete sdd/work; trigger commit; PR.
- Old next (done): fresh spec author (07) amends 040 for decision 7; fresh test implementer (08) fixes the two tests (5, 6) and adds a `[.. ..5]` test; implementer (09) continued/fresh for 040.
