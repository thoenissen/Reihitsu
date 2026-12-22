# Lead — embedded-statement-lines

- Issues (prompt order): thoenissen/Reihitsu#2250, thoenissen/Reihitsu#2232 — both `agent-filed`; milestone 1.9.0.
- Branch: `claude/relaxed-maxwell-rhxmva` (session-designated). Draft PR: thoenissen/Reihitsu#2383.
- Slug: `embedded-statement-lines`.
- Lane: **behavior-change** (both). Reason: both request new formatter output (line breaks / brace columns) and #2232 changes RH5204's result; each names output questions; a change doc is required.
- Batch: shared mechanism — the line placement and indentation of an embedded statement next to its owner's header (#2232's `while (b) if (a)` shape is the `if` case of #2250's rule); the maintainer asked for them to run together.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if candidates are marked `issue`. None skipped.
- Timing-log prefix: `SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/embedded-statement-lines/timing.log`

## Intake check (main a3b5b25, `scripts/format.sh`)

Input (inside a method): `while (x)x = false;`, `do x = false; while (x);`, `for (;;) x = false;`, `foreach (var c in "") x = false;`, `lock (this) x = false;`, `using (...) x = false;`, `using (...) using (...) { }`, `while (b) if (a) { ... }`, `L: if (a) { ... }`.

Observed: every embedded statement stays on its owner's line (`while (x)x = false;` keeps the empty gap); `using (...) using (...)` stays on one line with the braces one level deeper; `while (b) if (a)` stays on one line, braces at 12; `L: if (a)` braces at 8 (under `L`, not under `if`). → **The goal does not hold yet** for either issue; the run goes on.

## Maintainer clarifications (summarized, from the issue comments)

Both issue comments are maintainer decisions from the 1.9.0 question round 2 (they carry the agent footer, but they record the maintainer's answers; treated as the maintainer's answers to the issues' output questions):

- #2250 (a) answer A: an unbraced embedded statement of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, `do` that shares its owner's line starts its own line, one level deeper than its owner; the `while` of a `do` with an unbraced body starts its own line too (`do` / `    x = false;` / `while (x);`). (b): a nested `using`/`lock`/`fixed` is indented like any embedded statement, not stacked. (c) is moot since (a) is A. `if`/`else` bodies stay as today (braced anyway); an `else if` stays on its `else` line.
- #2232 point 2: the embedded `if` of a `while` header moves onto its own line, one level deeper, braces under it (covered by #2250's answer A). Point 1 (question 2, answer A): `L: if (a)` puts the braces under the `if` keyword and the body one level deeper; RH5204 does not report these columns.

## Maintainer answers

Batch 1 (questions 1-4 as drafted in 01-spec-author.md, plus 4 = confirm the issue comments):
- Q1 (statements other than `if` behind a label): not answered; the maintainer wonders whether a label should stand on its own line, and notes that labels now also name loops (labeled `break`/`continue`, which compiles under C# 15 on the repo's SDK). Re-asked as Q5.
- Q2 (RH5204, braces of a statement that does not start its line): **A** — RH5204 accepts both columns, the depth column and the column under the statement's first token.
- Q3 (empty statement as loop body): **A** — `while (a) ;` becomes `while (a)` / `    ;` one level deeper.
- Q4: #2250's recorded answer (embedded statement on its own line, one level deeper; nested `using`/`lock`/`fixed` indented) "sounds good", but the maintainer asked to see examples — re-asked as Q6 with examples. #2232's recorded label answer (braces under `if`) is withdrawn: the maintainer leans to braces under `L:`, once the label-line question (Q5) is decided.

Batch 2:
- Q5 (statement behind a label): **C** — the label stays on the statement's line; braces, and the `while` of a `do`, stand under the label; the body is one level deeper than the label; an unbraced embedded statement moves one level deeper than the label (`W: while (a)` / `    a = false;`); `end: ;` stays. The RH5403 fix writes the same layout (braces under the label, not under the `if`). This replaces #2232 point 1 (braces under `if`); #2232's purpose is then met by point 2 and the agreement of fix and formatter. A was rejected as losing the label's connection to its statement.
- Q6 (examples of #2250's rule, incl. nested `using`/`fixed` indented, `do`/`while` split, comment behind `)` stays, `while (a)` / `    ;`): **yes** — confirms #2250's recorded answer as shown.
- New ask: the maintainer wants to check whether the formatter could add braces to all these bodies (`while`, `for`, `foreach`, `using`, `lock`, `fixed`, `do`). Asked as Q7 (this run vs. own issue).
- Q7: **C** — this run delivers 5C and 6; braces for `while`/`for`/`foreach`/`using`/`lock`/`fixed`/`do` bodies become their own issue, where the nested-`using` neighbour and RH5405's scope are decided. The maintainer notes that the layout of 6 must work regardless, since there will be bodies that cannot be braced.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 2 | Skeptic | Change-doc items 1-5 and 7 in question? | Resolved: items 1-3 by Q6 (incl. `do x = false; /* d */ while (x);` as an answered pattern of Q6's comment example: the break goes in front of the moved token, the comment stays behind the body); item 4 and the label case of item 5 by Q5C; item 7 pending Q8/Q9; item 6 (lambda blocks in RH3004/RH5205/RH5111 results) is Q6's rule applied by whole-document layout inside the formatted node — answered pattern | Q5/Q6 answers give exactly one output | Covered by answers | — |
| 3 | Skeptic | FMT-PIPE-041 anchor: line start or label column; false sentence about RH3208; FMT-BREAK-070 `/** */` qualifier; RH5204-007 nested-offset subsets | Spec corrections routed to the spec author; the anchor itself is asked as Q11 (two-label / `case` shapes are not decided by 5C) | Spec accuracy | Anchor asked; rest internal | — |
| 4 | Skeptic | Architecture finding: RH3208 and FMT-PIPE-041 both decide "a statement behind a label is laid out from the label" | Change the structure in this run: one owner of that decision serves RH3208 and the RH5403 path (the narrow fix would add a second statement of the rule); escalation 9 if it exceeds ~100 production lines or a new type | `findings.md`, *Architecture findings* | RH3208's output only changes where it disagrees with Q11's answer | — |
| 5 | Spec author 04 | `c++; J: if (a) { … }` RH5403 fix: braces under `J` (col 13); `case 1: K: if` under `K` | Answered pattern of Q11' ("braces under the first label of the line"; its `case 1: L:` example) | The answer's reason gives one column | Follows Q11' | 3e907df |
| 6 | Spec author 04 | Change doc accepted | Accepted after the skeptic and the answers' revision; no visible output change left open | Every item resolved by Q5C, Q6, Q10A, Q11', Q12'C, Q13 or decision 2/5 | — | 3e907df |
| 7 | Spec author 04 | F3 (RH3208-003 text) | Dropped: fixed by the revision (decision 4) | — | Internal | 3e907df |
| 8 | Test implementer | `K: /** k */ if (a) { c++; }` as RH5403 target: braces under `K` (col 8), today col 11 | Answered pattern of Q11' (first label of the line) | One column follows | Follows Q11' | ed0572e |
| 9 | Implementer | Disputed test `LabelColonSpacingTests.SemicolonThatDoesNotFollowALabelsColonGetsNoSpace` expects `while (x > 0);` | Test wrong: FMT-BREAK-070 and Q3A require `;` on its own line; routed to the test implementer | Q3A | Decided by Q3A | — |
| 10 | Implementer | Disputed RH5403 label tests: idempotency check trips over FMT-BLANK-001's blank line before `goto L;`; single-fix loop runs out of diagnostics because one fix lays out the whole `if`/`else` chain (as on `main`) | Test mechanics wrong, not the asserted fix output; routed to the test implementer | Fix output matches the spec; `apply-fix.sh` gives the expected text | Asserted visible output unchanged | — |
| 11 | Implementer | RH3208 output for a label whose local function stands behind a multi-line comment that starts after the colon | Follows FMT-PIPE-041 (the statement is not on its colon's line, so the label is no anchor); a rare class (comment in the label gap); test implementer pins it | One owner per decision 4 | Rare class, spec-decided | — |
| 12 | Implementer | `sdd/formatter-architecture.md` LineBreakPhase row omits FMT-BREAK-070/071 | Adjacent fix (docs of the changed component), routed to the spec author | Small, same component | Internal doc | — |
| 13 | Audit 1, finding 1 | RH3208 fix behind a multi-line comment that starts behind a label's colon (`L: /* a` ⏎ `b */ int F() => 1;`) now writes col 16, breaking SHARED-FIX-007 (on `main`: col 8) | Refuse the class by its cause: the RH3208 fix is withheld when a comment that spans lines stands between a label's colon and the local function; decision 11 is reversed; RH3208-003, the change doc's "output does not change" sentence, and the test follow. Declaring the shape unsupported is an option → escalation 10, asked before publishing (recommendation: do not declare; it would delete only this guard) | `findings.md`: a rare input class in a code fix is refused, never more reasoning; restoring `main`'s column would need a second owner of the label rule | Withholding a fix for a rare class is not in question (`maintainer.md`) | — |
| 14 | Audit 1, finding 2 | `else /** d */ if (b) { c++; }` RH5403 output changed (col 0/3 on `main`, broken → 8/12, correct per FMT-PIPE-036) without a test | Keep; test implementer adds a test tagged FMT-PIPE-036 | Brings code to an unchanged requirement | Bug fix toward an unchanged requirement | — |
| 15 | Audit 1, finding 3 | `BracePlacer.GapNormalizer` exposed only for one test's constructor | Implementer passes the normalizer to the `LineBreakContainedBlockRewriter` constructor like its siblings; test implementer adapts the test's constructor call | PR-introduced structure | Internal | — |
| 16 | Audit 1, hints | Stale test comment at RH3208 tests:1905; `GetFirstLabelOnLine` summary/name | Test implementer fixes the comment; implementer makes the name/summary state it returns the labeled statement only if cheap — otherwise keep | PR-introduced wording | Internal | — |
| 17 | Repair 1, spec author | Wording of decision 13's class | The spec's narrower form governs: withheld when a comment begins on the label's colon line and ends on the local function's line in front of its first token (incl. `/** */`, accepted over-refusal); a local function starting its own line stays fixed | Still a cheap check on the cause; withholds nothing that is fixed correctly except the accepted `/** */` case | Withholding for a rare class | e0efbd2 |
| 18 | Repair 1, test implementer | `/* a` ⏎ `b */ L: int F() => 1;` (and `… L: if (a) { c++; }`): spec says col 16 under `L`, RH3208 writes 8, RH5403 writes 16 which formatting moves to 8 | Widen the refusal to the cause both shapes share, in both fixes that lay out from the first label (RH3208, and RH5403 on the FMT-PIPE-041 path): the fix is withheld when a comment that spans lines ends on the line of the first label / the statement, in front of the statement's first token (before the label or between colon and statement). The RH5403 `else if` path (FMT-PIPE-036) is not part of it. Covers F7, which is dropped from the register | `findings.md`: refuse a rare class by its cause; never more reasoning | Withholding for a rare class; same escalation 10 as decision 13 | — |
| 19 | Repair 1, spec author 14 | Class of decision 18 | Accept the spec's cause (1ee4bae): withheld when a comment ends on the anchor's line in front of the anchor, and the anchor is a label or the comment begins on a label's colon line — includes single-line `/* a */ L: if` (RH5403 broke SHARED-FIX-007 there); RH3208 over-refusals for `/* a */ L:` / `/* a` ⏎ `b */ L:` accepted for one shared class; `L:` ⏎ `/* a */ if` stays fixed | One cheap cause for both fixes | Withholding for a rare class | 1ee4bae |
| 20 | Repair 1, implementer 16 | Reading of "in front of the anchor" | The gap directly in front of the anchor, no token between; `/* x */ c++; L: if` stays fixed (braces under `L`, decision 5) | Cheapest check on the cause; the spec's examples all sit in that gap | Spec checker confirms the reading | 45b4c15 |
| 21 | Repair 1, spec checker 18 | Finding 1: RH3208-003/RH5403-003 do not say "directly" | Spec author states "in the gap directly in front of the anchor, no token between" in both refusal paragraphs with `/* x */ c++; L: if` on the offered side; test implementer pins that case. Same repair round (before the auditor) | Matches decision 20 and the specs' cause | Internal reading; output follows decision 5 | — |
| 22 | Repair 1 | Cleaner again after decision 21? | Skipped: the change since 17-cleaner is spec text and two test methods that `format.sh` left unchanged (20-test-implementer); no production file, no build file | Nothing to format or warn on | Internal | — |
| 23 | Merge of origin/main 6890905 | `main` (#2382) took FMT-BREAK-070/071/072; conflicts in `sdd/specs/requirement-ids.txt` and `sdd/formatter-architecture.md` | Merge in progress (uncommitted in the worktree). The run's FMT-BREAK-070 → **FMT-BREAK-073**, FMT-BREAK-071 → **FMT-BREAK-074** in every file the run wrote (specs, change doc, architecture doc, tests' tags, the rewriter's comments); `main`'s own 070-072 stay. Spec author resolves the conflicts keeping both sides and renumbers sdd text, then commits the merge; test implementer retags tests; cleaner renumbers the src comments and checks build/format. Re-audit after (the merge brings formatter changes the PR's code meets) | Requirement IDs are internal; `main` owns its numbers | Internal | — |
| 1 | Intake / spec author | Do the issue comments count as maintainer clarifications despite the agent footer? | Revised after 01-spec-author: no — `sdd/policy.md`, *Issue intake*, makes a footered comment agent text. The spec author drafts on them, and the first batch asks the maintainer to confirm them (question 4) | Policy text is explicit | The confirmation is itself asked | — |

## Follow-up candidates

- F5 — New analyzer rule: an embedded statement that shares its owner's header line (`while (a) if (c > 0) { … }`) is reported, its fix moving it onto its own line one level deeper (the formatter's FMT-BREAK-070 layout). Source: maintainer's Q12' answer C. Filter: maintainer asked → `issue`.
- F6 — Cleanup: two private lists of embedded-statement owners (`SyntaxIndentationUtilities.GetEmbeddedStatement` in Core, `LineBreakContainedBlockRewriter.GetEmbeddedStatement`). 11-auditor. Cleanup → `register`.
- F7 (dropped, covered by decision 18) — RH5403 fix behind a multi-line comment that starts behind a label's colon puts braces under `if` (on `main` too), which formatting moves back (SHARED-FIX-007). 11-auditor. Pre-existing, no damage, no corpus hit → `register`.
- F8 — RH5403 fix on `else /* a` ⏎ `b */ if (b) { c++; }` writes braces at 16, formatting moves to 8 (SHARED-FIX-007) — FMT-PIPE-036 `else if` path, outside decisions 18/19. 15-test-implementer. Not checked on `main`; the `else if` anchor is not this run's change (FMT-PIPE-036 unchanged in meaning) → pre-existing class, rare, no damage, no corpus hit → `register` (sighting next to F2).
- F2 — FMT-PIPE-036 anchors an `else if` at line start behind a `case` label, an enclosing `{`, or a lambda; RH5204 reports the RH5403 fix's output in the first two. 03-skeptic. No code damage, no corpus hit → `register`.
- F3 (dropped, decision 7) — RH3208-003 text says "line start", code uses the label column. 03-skeptic. Spec-text cleanup → `register` (may be folded by decision 4).
- F4 — documentation-comment phase moves a `/** */` in front of a statement although FMT-DOC-001 says it doesn't decide that. 03-skeptic. No damage, no corpus hit → `register`.

- F1 — Formatter braces the unbraced bodies of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, `do` (like FMT-STRUCT-001 for `if`/`else`); open there: a `using`/`lock`/`fixed` directly nested in one of the same kind (brace or keep indented), RH5405's scope, refusals for comments/directives. Source: maintainer's Q7 answer (00-lead). Filter: the maintainer asked for it → `issue`.

## Audited SHA

- Audit 1: c8698b6 (base origin/main 9d2887a) — findings.
- Audit 2 (repair 1 + merge): d09c1ae (base origin/main 6890905) — pass, text cleanup (finding 4: FMT-PIPE-041 sentence, RH3208/RH5403 intros, change doc *What* restate the refusal without "directly").

## Worklist / next step

- 01-spec-author: `shape question` (c8597b1). First batch asked: questions 1 (label statements other than `if`), 2 (RH5204 columns), 3 (empty embedded statement), 4 (confirm the recorded decisions). Answered 2A, 3A; Batch 2 answered 5C, 6 yes; Q7 answered C (F1 follow-up).
- 02-spec-author: `spec written` (f98b44f); change doc `sdd/changes/2026-12/embedded-statement-lines.md` (Draft); new FMT-BREAK-070/071, FMT-PIPE-041, RH5204-007; output question Q8 (RH5204 mixed columns). Lane check after it: confirmed behavior-change.
- 03-skeptic: output questions Q9, Q10; spec corrections; architecture finding (decision 4).
- Batch 4 answers: Q10 **A**. Q8/Q9: the maintainer wants RH5204 to check the column the formatter would write ("if that is too much, it can be done later") — a new rule, confirmed as Q13. Q11: "two labels next to each other are fine; a label should be the first element of a line" — confirmed as Q11' (whole-document formatting already starts `L:` on its own line behind `case 1:`, observed). Q12: the maintainer expects two diagnostics on `while (a) if (c > 0) { c--; }` and B after both fixes; observed: only RH5403 reports on the input (RH5103, RH5003, RH5002, RH5204, RH5405-7, RH5036 do not); after the RH5403 fix only RH5204 reports (braces at col 19, lines 6 and 8). Asked back as Q12'.
- Batch 5 answers: **Q13 yes** — RH5204 checks the column the formatter writes, which is its behavior on `main`; RH5204 is not changed in this run, answer 2A is withdrawn, the drafted RH5204-007 goes. Confirmed table: `L: if` braces under `L` not reported; braces under the keyword reported for `K: if`, `else if`, `c++; if` (RH5403 fix output), `else while`, `while (a) if` (RH5403 fix output, moved one level deeper than `while`); mixed columns: every brace outside the depth column reported. **Q11' yes** — a label starts its line (whole-document formatting already does it); the RH5403 fix puts the braces under the first label of the line (`A: B: if` → under `A`; input `case 1: L: if` → under `L`, whole-document formatting then moves `L:` to its own line). **Q12' C** — the RH5403 fix keeps `main`'s output for `while (a) if (c > 0) { c--; }`; a new diagnostic for an embedded statement that shares its owner's line becomes its own issue (F5).
- Q14 (escalation 10, comment directly in front of a label / between colon and statement): **B** — not declared; only the RH5403 and RH3208 fixes are withheld for the shape.
- Batch 4 asked (original): Q8 (RH5204 mixed columns), Q9 (RH5204 keyword column of `else if` / behind a label), Q10 (switch bracing after split), Q11 (label anchor: `case 1: L:`, `A: B:`), Q12 (RH5403 fix on `while (a) if (…)`). Waiting.
- 04-spec-author: spec written (3e907df), change doc Accepted; RH5204-007 removed; FMT-PIPE-041 anchors on the first label of the line; lane check confirmed. No output question open → no stop before the test implementer.
- 05-test-implementer: tests written (ed0572e); 33 formatter + 17 analyzer runs fail on the specified difference; architecture tests pass.
- 06-implementer: test disputed (0f5f579); production in place (8 files, +147/−65), 4 disputed tests (decisions 9, 10).
- 07-test-implementer: decisions 9-11 done (00d84d7). 08-spec-author: decision 12 done (f8ba01b). Both report a Release build error IDE0032 in `BracePlacer.cs` (new `GapNormalizer` property) → cleaner.
- 09-cleaner: clean (6908464); Release build green.
- 10-spec-checker: consistent (e03ccf5). Merged origin/main 9d2887a (clean); Release build green. No output question open. Audit depth: full (production change).
- 11-auditor: findings (b63965f): #1 high (RH3208 regression, rare class), #2 medium (untested FMT-PIPE-036 change), #3 low (GapNormalizer). Audited SHA c8698b6.
- Repair round 1: spec author (decision 13 texts) + test implementer (decisions 13, 14, 15 test side, 16) in parallel; then implementer (13, 15, 16); cleaner; spec checker; auditor (repair only); validator.
- Repair 1 progress: 12-spec-author (e0efbd2), 13-test-implementer (455c731; decision 18 raised). 14-spec-author (1ee4bae), 15-test-implementer (65deba0) done. 16-implementer: tests pass (45b4c15). 17-cleaner clean (96edbe9); 18-spec-checker finding 1 (18bb8a7) → decision 21 done: 19-spec-author (d3d8efb), 20-test-implementer (8b59ced). 21-spec-checker consistent (695c901). Merged origin/main 47a8afc (clean), Release build green. Then main moved to 6890905 with an ID collision → decision 23 (spec author → test implementer → cleaner), then auditor (repair + merge), validator.
- Decision 23 done: 22-spec-author (merge 29404cc, 4045a59), 23-test-implementer (2993ff6), 24-cleaner (6402e3b). 25-spec-checker consistent (e46338f). Next: auditor (repair + merge since c8698b6), validator.
- 26-auditor: pass, text cleanup (797ecf7). 27-spec-author: finding 4 fixed (2098bc3), TEXT-ONLY PROOF PASS vs d09c1ae — no second audit.  28-validator: pass (541146d), full default set green on 3a1d7c1.
- Escalation 10 asked (Q14): answered B. Then issue manager (F1, F5), note + register (F2, F4, F6, F8), delete sdd/work, trigger commit, PR.
- Open escalation 10 (decisions 13/18): ask before publishing.
- (done) fresh spec author: revise the draft on Q10A, Q11', Q12'C, Q13 (drop RH5204-007), the skeptic's corrections (decision 3), decision 4; add Q10 as a visible output change; set `Status: Accepted` (lead accepts it once revised). Then test implementer.
- Next: route the answers to the spec author (continue a9e1737be51c28fc2 if small/warm, else fresh) for the full draft.

## Appendix — questions 5 and 6 as asked (the answers are under *Maintainer answers*)

Q1–Q4 are in `01-spec-author.md` (Q1 unanswered, superseded by Q5; Q4 superseded by Q6).

**Q5 · Formatter · a statement behind a label** — input:

```csharp
class C
{
    void M(bool a)
    {
    outer: for (int i = 0; i < 3; i++) { for (int j = 0; j < 3; j++) { if (j == 1) continue outer; } }
    L: if (a) { a = false; }
    W: while (a) a = false;
    end: ;
    }
}
```

Before (`main`): `outer: for (…)` with braces at the label column (8); `L: if (a)` braces at 8; `W: while (a) a = false;` on one line; `end: ;` as written.

Chosen option C: "the label stays on the statement's line. Braces, and the `while` of a `do`, stand under the label, and the body is one level deeper than the label. Braced statements look as they do today. An unbraced body moves one level deeper than the label":

```csharp
        outer: for (int i = 0; i < 3; i++)
        {
            ...
        }

        L: if (a)
        {
            a = false;
        }

        W: while (a)
            a = false;
        end: ;
```

Also stated with the question: "The RH5403 fix (braces for `if`) writes whichever layout you pick." Rejected: A (label on its own line, statement below at the same column), B (A, but `end: ;` stays).

**Q6 · #2250's rule, confirmed with "yes"** — the rule: an unbraced embedded statement of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` that shares its owner's line starts its own line, one level deeper; the `while` of a `do` with an unbraced body starts its own line too; nested `using`, `lock`, `fixed` are indented, not stacked; an `if`/`else` body the formatter leaves unbraced is not affected. Examples shown (input → output): `while (x)x = false;` → `while (x)` / `    x = false;`; same for `for (;;)`, `foreach`, `lock`; `do x = false; while (x);` → `do` / `    x = false;` / `while (x);`; `using (s) using (t) { }` → `using (s)` / `    using (t)` / `    {` / `    }`; same for `fixed`; `while (b) if (x) { } else if (y) { M(); }` → `while (b)` / `    if (x)` / `    {` / `    }` / `    else if (y)` / `    {` / `        M();` / `    }`; `while (a) while (b) x = false;` → three lines, each one level deeper; `while (a) ;` → `while (a)` / `    ;`; `foreach (var c in s) /* c */ x = false;` → `foreach (var c in s) /* c */` / `    x = false;`. Unchanged: braced `while`, braced `do … while`, `if`/`else if` with braces.
