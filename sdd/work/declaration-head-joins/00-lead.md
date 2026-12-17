# Lead — declaration-head-joins

- Issues: thoenissen/Reihitsu#2117, thoenissen/Reihitsu#2118 — both `agent-filed` (goals are proposals; the visible output is still the maintainer's)
- Slug: `declaration-head-joins`
- Branch: `claude/loving-archimedes-44ivgq` (session-designated)
- Draft PR: thoenissen/Reihitsu#2319
- Lane: `behavior-change` for both. Each asks for a new formatter join (a visible output change no current requirement demands), which needs a change doc. The issues share one mechanism (joining a line break inside a declaration head / in front of a designation, like FMT-BREAK-056 and FMT-BREAK-057), so one run.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager only if follow-ups marked `issue`.

## Intake check (`scripts/format.sh` on `main` at e9b2395)

Fixtures: `intake-2117-a.cs.txt` (the issue's input), `intake-2117-b.cs.txt` (the other type keywords and a `ref` return type), `intake-2118.cs.txt` (recursive and list pattern).

- #2117: the goal does not hold. `namespace⏎N`, `class⏎C`, `struct⏎S`, `interface⏎I`, `enum⏎E`, `record⏎R1`, `record class⏎R2`, `record struct⏎R3`, `using⏎var w`, `ref⏎int q`, `ref⏎int M()` all keep the break with a continuation indent.
- #2118: the goal does not hold. `o is { }⏎r` and `o is []⏎l` keep the break with a continuation indent.

## Maintainer clarifications

Both issues carry one comment under the maintainer's account with the agent footer — agent text, not a clarification: it places the two issues in milestone 1.8.0 as one run and says the run asks the output question.

## Maintainer answers

- Escalation 10, Q3 of `01-spec-author.md` (#2117): a comment or directive between a type declaration's (or namespace's) keyword(s) and its name — the maintainer chose **A**: declare the shape unsupported, in this work (new row of FMT-UNSUP-017's gaps table). The lead had recommended B.
- Escalation 10, Q5 of `01-spec-author.md` (#2118): a comment or directive between a recursive or list pattern and its designation — the maintainer chose **A**: declare the shape unsupported, in this work (new row of FMT-UNSUP-017's gaps table). The lead had recommended B.
- Escalation 10, Q1 of `02-spec-author.md` (#2117): a directive or disabled text between a using declaration's `using` and its type — the maintainer chose **A**: declare it unsupported in this work, reason `a comment or directive between using and its declaration's type`; a comment there keeps FMT-UNSUP-004's reason. (Answer given: "a".)
- Escalation 10 (row 22, raised by the auditor 16): a comment or directive inside a `ref` type outside a declaration (using alias, type argument, `typeof`, …) — the maintainer chose **A**: declare it unsupported in this work, widening the refusal FMT-UNSUP-024 already makes for a declaration's `ref` type, so the guard on the `ref`-type gap is deleted. The lead had recommended B. (Answer given: "A yes, unsupported".)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Q1 (#2117): join `namespace⏎N`, type keyword⏎name, `using⏎var`, `ref⏎int` | A, join | Rare shape (no corpus hit, `01-spec-author.md`, *Whole run*); the raising role recommends A | Rare shape: the lead's under `maintainer.md`, *Rare shapes*; listed in the PR's Review notes | pending (spec author) |
| 2 | spec author | Q2 (#2117): neighbours — file-scoped `namespace⏎N;`, `record⏎class`, `record class⏎R`, `ref⏎readonly`, `delegate ref⏎int`, `ref readonly⏎int`, `scoped⏎ref`, lambda `ref⏎int ()` join; `using⏎(` statement and `class E⏎<T>` stay kept | A, join every listed row; the list is complete | Rare shape, no corpus hit; role recommends A | Rare shape, as row 1 | pending (spec author) |
| 3 | spec author | Q4 (#2118): designation joins a recursive (property, positional) or list pattern, also in `case` labels and switch arms; a multi-line pattern keeps its layout and the designation joins its closing token | A, join | Rare shape, no corpus hit; role recommends A | Rare shape, as row 1 | pending (spec author) |
| 4 | spec author | Where the requirements live | One new FMT-BREAK requirement per issue in `formatter/line-breaks-joins.md`; FMT-BREAK-056/057 boundary sentences point at them | Role's recommendation; each existing requirement keeps one decision | Spec structure is internal | pending (spec author) |
| 5 | spec author | Continue the first spec author for the full draft? | Fresh agent | `scripts/usage.sh`: context growth 101k, cache cold — above the 50k threshold | Process only | — |
| 6 | spec author (02) | `ref⏎(int, int) r` (tuple behind `ref`) under FMT-BREAK-066 | A, join (`ref(int, int) r`); the PR states that #1550's space question stays open | Rare shape (no corpus hit in `src/`); role recommends A | Rare shape, `maintainer.md`, *Rare shapes* | 082880a |
| 7 | spec author (02) | Reason text for a comment behind `namespace` | Own text: `a comment or directive between namespace and its name` | A namespace is not a type declaration; rare shape; role recommends it | Rare shape | 082880a |
| 8 | spec author (02) | `union` type keyword and `await using` | Joined, as answered-pattern cases of row 1 / answer 1A (a comment there is refused as for the other type keywords) | Row 1's reason (every head gap joins) gives one output | Answered pattern | 082880a |
| 9 | spec author (02) | Directive between a using declaration's `using` and its type | Escalation 10 asked with the batch before the test implementer; meanwhile the draft refuses locally (break kept) | `lead.md`, escalation 10 | Answered A (see Maintainer answers) | ef1afd8 |
| 10 | skeptic (03) | Destructor `~⏎C()`, a head gap no requirement owns | B: leave it as written; correct the "last gaps of a head" claim in FMT-BREAK-066 and the change doc, and row 2's "complete" list excludes it | Rare shape, no corpus hit; skeptic recommends B; joining would raise a new comment question | Rare shape | ef1afd8 |
| 11 | skeptic (03) | Change doc misses RH5401/RH5419 withheld→offered on `ref⏎int P =>⏎ref s_f;` and the `ref readonly` indexer | Spec author adds them to the change doc's visible output changes | RH5401-003/RH5419-003 decide the output from the formatter result; nothing new in question | Follows unchanged requirements | ef1afd8 |
| 12 | skeptic (03) | `case { }⏎c when c != null:` and FMT-BREAK-028's `when` guard | A: `case { } c when c != null:`; written into FMT-BREAK-067 (or 028) | Rare shape; matches `main` for FMT-BREAK-056's `case int⏎i when i > 0:` | Rare shape | ef1afd8 |
| 13 | skeptic (03) | Row 6 and open #1550 | Keep row 6; issue manager extends #1550 noting the join part is delivered and the spacing question stays open | Issue text, not code behavior | Issue text is internal | — |
| 14 | spec author (04) | FMT-BREAK-063's "does not count" list gains the case label's pattern | Accept | Keeps the list complete under row 12; same output as row 12 | Follows row 12 | ef1afd8 |
| 15 | lead | Change doc acceptance | Accepted (`Status: Accepted` set in ef1afd8) after skeptic amendments | All visible changes answered or decided | — | ef1afd8 |
| 16 | implementer (06) | RH5110 test expects `class C<T>` joined, but RH5110-003 keeps the lines in front of the first clause | Test is wrong: RH5110's output stays as on `main`; test implementer turns the test into an unchanged-output test (or drops it if an existing test pins it), spec author removes the RH5110 bullet from the change doc's *Code-fix results* | Unchanged requirement RH5110-003 decides | Unchanged requirement decides | 011b0a1, e066354 |
| 17 | implementer (06) | `FindUnsupportedSyntaxAnswersForABuiltNode` builds a null node via `ParseMemberDeclaration` for a namespace | Test construction is wrong; test implementer builds the node so it is not null (assertion unchanged) | Test bug, not behavior | Internal | 011b0a1 |
| 18 | implementer (06) | Extra `WouldJoinAcrossUnjoinableTrivia` guard on the `ref`/`scoped` type gap | Remove it | It only serves a bare `RefTypeSyntax`/`ScopedTypeSyntax` formatting root, which no caller passes (`03-skeptic.md`, 16 call sites checked; `sdd/policy.md`, *Supported inputs*); every reachable owner is refused by FMT-UNSUP-024 | No caller reaches it | 6a6ba92 — **reversed by row 21**: the auditor (16) showed whole-document formatting reaches `ref` types outside FMT-UNSUP-024's owners (using alias, type argument, `typeof`, …), so the premise was false |
| 19 | spec checker (11) | Repair round 1 (one text finding: change doc line 37 says code-fix results are unmeasured) | Spec author rewords; cleaner skipped for this round (no C# or build file changes); spec checker re-runs on the repair | `repairs.md`; nothing to format or build | Change-doc text is internal | 96a303a |
| 20 | lead (merge) | Run the cleaner after the conflict resolution? | Skip | Resolution was additive; test implementer ran `scripts/format.sh` on the four files (no change); `scripts/build.sh` Release on the merged head: 0 warnings, 0 errors | Process only | 56f6151 |
| 21 | auditor (16) | Finding 1 (high, PR-introduced): the `RefTypeKeyword` join swallows code into a comment/directive in `ref` types outside FMT-UNSUP-024's owners | Repair round 2: refuse by cause — restore the `WouldJoinAcrossUnjoinableTrivia` guard on the `ref`/`readonly`/`scoped` type gap (line break kept across unjoinable trivia, as `main` keeps it); regression test for `typeof(ref // c⏎int)`, `using R = ref⏎#if X⏎#endif⏎int;`, `M<ref // c⏎int>()`, `#pragma`; spec author corrects FMT-BREAK-066 ("the join never meets one") and the change doc's *Special cases*; implementer corrects the remarks/summary | Safety rail (escalation 2 class) repairable in scope with an existing cheap check; same output as `main` for these inputs | Superseded by row 22 (the answer): inputs refused instead | — |
| 22 | auditor (16) | Declaring a comment/directive inside any `ref` type unsupported (widening FMT-UNSUP-024) is an option | Escalation 10, asked now (raised at the auditor → before publishing); the run refuses locally meanwhile (row 21) | `sdd/policy.md`, *Special cases do not grow the source* | Answered A (see Maintainer answers) | c22fe53, 0bcc701, 6512523 |
| 23 | spec author (18) | `typeof(ref⏎int)` (a `ref` type outside a declaration, no trivia) becomes `typeof(ref int)`; `main` keeps two lines | Keep the join; listed in change doc *Visible output changes* 9 | Rare shape: only non-compiling code holds it, no damage, no corpus hit; role recommends it; follows decision row 2's reason | Rare shape | f63399b |
| 24 | spec author (19) | Row 23's reason also joins `using R = ref⏎int;` and `typeof(ref readonly⏎int)` (main keeps two lines) | Extend row 23: joined; listed in change doc section 9 | Rare shape (non-compiling code), no damage, no corpus hit | Rare shape | c22fe53 |
| 25 | spec author (19) | Reason text for the widened FMT-UNSUP-024 refusal outside a declaration | Keep `a comment or directive inside a declaration's type` (answered pattern of the row-22 answer, which widens that requirement) | Role recommends; changing it would also change the reason the existing cases report | Answered pattern / rare shape; named in the PR | c22fe53 |
| 26 | auditor (23) | Finding 2 (medium, FC-046): precheck time is quadratic in the nesting depth of `ref` types (depth 1500: +2 s; depth 400: milliseconds) | Accept the cost; no code change; register entry | Only absurd, non-compiling nesting holds it (a `ref` type nested in a `ref` type is a compiler error); no damage, no corpus hit; a fix would cost a third repair round for a rare input class | No output changes; timing only on absurd input | — |
| 27 | auditor (23) | Findings 3 and 4 (low, comment/doc only) | Audit counts as passed with comment/doc findings: cleaner fixes the code comments (`JoinedGap` summaries, CLI test summaries), spec author fixes `sdd/formatter-architecture.md` line 18; prove with `scripts/verify-text-only.sh --base 70151133 --head worktree`, no second audit | `lead.md` section 7 | Text only | 07296f7, c8ea3aa (TEXT-ONLY PROOF: PASS vs 7015113) |
| 28 | validator (26) | `PhaseOwnershipDocumentationTests.EveryGuardNameInOwnershipMapResolves` fails: c8ea3aa wrote `` `ref` `` and `` `scoped` `` in the `PrecheckPhase` guard column of `sdd/formatter-architecture.md` | Repair round 3 (PR-introduced): spec author rewords that row so every backticked name resolves; validator re-runs | The text-only proof covers compiled code, not the doc tests | Doc text | efd5816 |
| 29 | lead | Re-run the full validator after efd5816? | No: only `sdd/formatter-architecture.md` changed since the validated bd642cf; the architecture project, the only one that reads it, passed 302/302 on efd5816 (`27-spec-author.md`); every other project passed in `26-validator.md` | Doc-only change, the one failing test re-run green | Nothing compiled changed | efd5816 |

## Follow-up candidates

- `extension⏎<TA>(…)` keeps its break while `extension⏎(` is joined (`02-spec-author.md`): no damage, no corpus hit → `register`.
- `~⏎C()` keeps its break (`03-skeptic.md`, row 10): no damage, no corpus hit → `register`.
- Extend thoenissen/Reihitsu#1550: its wrapped-`ref` join is delivered by this run, its spacing question stays open (`03-skeptic.md`, row 13) → `issue` (extend).
- Precheck cost quadratic in nested `ref`-type depth (`23-auditor.md`, finding 2; row 26): no damage, no corpus hit → `register`.

## Worklist / next step

- Spec author handed over shape questions (`01-spec-author.md`). Q1, Q2, Q4 decided as rare shapes (rows 1–3). Q3 and Q5 (escalation 10: declare a comment in the new gaps unsupported) asked to the maintainer as the first batch; waiting.
- Maintainer answered 1A 2A (both declared unsupported). Next: fresh spec author for the full draft (`02-spec-author.md`).
- Spec author full draft done (`02-spec-author.md`, 082880a). Change doc `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md`. Open: escalation 10 on a directive behind a using declaration's `using` (ask with batch before test implementer). Next: skeptic (`03-skeptic.md`).
- Skeptic done (`03-skeptic.md`, 8be6039): proceed; amendments rows 10–12 plus the test update it names. Escalation 10 (directive behind a using declaration's `using`) asked to the maintainer as the batch before the test implementer; waiting. Next: fresh spec author (04) with the answer and rows 10–12, then test implementer.
- Maintainer answered "a". Next: fresh spec author (04) for the answer and rows 10–12.
- Spec author 04 done (ef1afd8): amendments in, change doc Accepted, no open output questions → no stop. Next: test implementer (`05-test-implementer.md`).
- Test implementer done (`05-test-implementer.md`, 990fcc9): new-behavior tests fail on unchanged code as expected; the removed RH5412 test (`class /* c */ A;` fixed) is decided by maintainer answer 1A (shape declared unsupported → fix withheld). Next: implementer (`06-implementer.md`).
- Implementer done (`06-implementer.md`, 91282cd): all tests pass except 3 disputed. Repair worklist (rows 16–18): test implementer (07) for rows 16–17, implementer (08) for row 18, spec author (09) for row 16's change-doc bullet. Then cleaner.
- Test implementer 07 done (011b0a1): rows 16 (test part) and 17 carried out. Release build fails on RH2009 in JoinedGapUtilities.cs:259 (this run's code) → cleaner. Next: implementer (08) row 18 and spec author (09) row 16 change-doc bullet, in parallel; then cleaner (10).
- Implementer 08 (6a6ba92) and spec author 09 (e066354) done; all Debug tests pass. Spec author 09 also reworded one *What* sentence (accepted). Next: cleaner (10) — includes RH2009 at JoinedGapUtilities.cs:259 in Release.
- Cleaner 10 done (82a9e43): Release build 0 warnings. Next: spec checker (11).
- Spec checker 11 (734d93b): one text finding → repair round 1: spec author (12), spec checker (13). Then auditor.
- Spec author 12 done (96a303a). Next: spec checker (13) on the repair.
- Merged origin/main (56f6151); conflicts resolved by spec author (14) and test implementer (15). Build green. Next: auditor (16).
- Auditor 16 (6bce23d, audited 5e4ebdb on base 9e8e845): #2117 finding 1 high; #2118 pass. Repair round 2: test implementer (17) + spec author (18) in parallel, then implementer (19), cleaner (20), spec checker (21), auditor on repair (22), validator. Escalation 10 (row 22) asked.
- Spec author 18 done (f63399b). Note for the run's note: the lead's repair prompts named the intended fix (the guard) — a process slip; the spec author derived the behavior independently. Waiting for test implementer 17.
- Maintainer answered row 22: A (declare). Repair round 2 is redirected: spec author (19) widens FMT-UNSUP-024 and rewrites f63399b's FMT-BREAK-066/FMT-INDENT-034/change-doc text; test implementer turns the regression tests into refusal tests; implementer widens the precheck, no guard on the `ref`-type gap.
- Spec author 19 done (c22fe53). Waiting for the resumed test implementer (17) to switch its tests to refusal; then implementer (20).
- Test implementer 17 refusal pass done (0bcc701); a test-file deletion landed in spec commit c22fe53 via the shared index (content correct, attribution only). Next: implementer (20).
- Implementer 20 done (6512523): default test set green in Release, 0 warnings. Next: cleaner (21), spec checker (22), auditor on the repair (23), validator (24).
- Cleaner 21 clean (d7fd32c). Next: spec checker (22).
- Spec checker 22 consistent (c70ac12). Next: auditor on the repair (23).
- Merged origin/main 74577ea cleanly (tooling/timing changes, RH5404); build green. Next: auditor on repair (23).
- Auditor 23 (a819b49, audited 70151133 on base 74577ea): #1 closed; #2 accepted (row 26); #3/#4 text-only (row 27). Audited SHA for publish: 70151133080fa0c7ef0b441ef6f4d223413bfb8c. Next: cleaner (24) + spec author (25) text fixes, verify-text-only, validator (26), publish.
- Text fixes 24/25 done; proof passes. Reference SHA for the publish diff check: c8ea3aa (audited 7015113 + proven text-only fixes). Next: validator (26).
- Validator 26 (31dd13c, bd642cf): FAIL, one architecture test (row 28). Repair round 3: spec author (27), validator (28). Register entries drafted (uncommitted) for extension `<TA>`, finalizer `~`, nested `ref` cost.
- Repair round 3 done (efd5816). Next: publish — lane check, issue manager (extend #1550), note, register, delete work, trigger, PR.
