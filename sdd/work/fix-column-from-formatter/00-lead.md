# Lead — fix-column-from-formatter

- Issue: thoenissen/Reihitsu#1684 — `agent-filed` (goals are proposals). Milestone 1.8.0. Labels: analyzer, maintenance, agent-filed. No comments.
- Branch: `claude/zen-babbage-95fo61` (session-designated). Draft PR: #2279.
- Slug: `fix-column-from-formatter`
- Lane: **behavior-change**. Reason: the issue's `Lane: bug-fix` line is a proposal. Its goal deletes the refusal inside an initializer or anonymous object that SHARED-STMT-004 states, so code fixes become offered where they are withheld today — a code-fix availability change on a visible surface, which needs a spec change and a change doc. The structural part (delegating the column to the formatter) is production code. Should the spec author find that no visible output changes and no change doc is needed, the lane narrows by the lane check.
- Roles run: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist.
- Intake check: none. The goal is structural (the fixes no longer compute a column themselves) and the refusal's removal is a decision, not an input a repository script runs to show the goal already holding; recorded per lead.md section 3. The skeptic keeps the premise check, including whether delegation is possible at all and the related open issue about a layout-only mode of the node-level entry point.
- Maintainer clarifications: none (no comments on the issue).

## Maintainer answers

- Q1 (column of a statement a fix moves to its own line; statement blank-line fixes RH5001–RH5021/RH5029, RH3208, RH5103): **B** — one indentation level more than the line on which the list opens (line of the block's `{`, or of the switch section's first label), as it stands in the document; neighbours unchanged; fix offered in every case withheld today for lack of a column. Examples E1–E4 of `01-spec-author.md` with outputs B.
- Batch 2 (asked as Q3–Q5, from `03-skeptic.md` Q1–Q3): maintainer accepted the recommendations "for now": **Q3 = A** (opening line starting with code of another nesting level: one level below the opening line, whatever starts it); **Q4 = A** (tabs: the opening line's whitespace as written, then four spaces); **Q5 = A** (opening line starting inside a multi-line comment or string: one level below the line's first character, spec as written).
- Maintainer raised a possible general rule: withhold code fixes generally when tabs are present, since the tab question keeps coming back and the code would get simpler. Asked back (Q6). Answer: **6a = A** — a separate change; this run keeps Q4 = A; a follow-up issue carries the general rule. **6b = A** — any tab in the document that RH5601 reports (outside literals and comments) withholds every code fix in that document; tabs only inside strings or comments do not; user runs the RH5601 fix first. That change then removes tab handling from every fix, including this run's.
- Maintainer raised a second general rule: withhold code fixes where a comment shares a line with code (e.g. in front of an `if` or inside a declaration) and add a rule forbidding such comments, like the tab rule. RH5104 ("Comments must be on their own line", with a fix) already reports these, so no new rule is needed. Asked back (Q7). Answer: **7a = A** — a separate issue. **7b** — not decided now: the exact scope of the rule and of the refused fixes is specified in that issue; the recommendation (only an RH5104-reported comment on the lines the fix changes blocks that fix) is recorded there as a proposal.
- Q2 (RH5103, block whose `{` stands on the preceding statement's line, e.g. `Action a = () => { M(); M(); };`): **A** — unchanged, no fix offered; RH5103-005 stays as written.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 2 | 01 | How the fix obtains the column (formatter call vs. reading the line) | Left out of the spec; skeptic checks the premise, implementer chooses | Mechanism is internal | Output is fixed by the Q1 answer | — |
| 3 | 02 | Switch section whose first label does not start its own line (`case 6:` / `    break; case 7: M(); break;` → moved `break;` at 20, today 16; `switch (a) { case 3: a++; if (…) { } break; }` → 12, today 16) | Follows the Q1 answer as written (line on which the first label starts, as it stands); not re-asked | Answered pattern: Q1-B's reason gives exactly one output | Covered by Q1 answer; rare input (several statements on a line, already an RH5103 violation); listed in PR Review notes | 0d00d24 |
| 4 | 02 | Issue goal "fixes no longer compute a column themselves" (mechanism) | Deferred to after skeptic/implementer; spec states output only | agent-filed goal; mechanism internal | Output fixed by Q1 | — |
| 3a | 03 | Decision 3 contested by skeptic (letter vs. reason of Q1-B differ for opening lines that start with code of another nesting level) | Decision 3 withdrawn; asked as output question (batch 2, Q3) | Skeptic shows reason and letter give different outputs | Asked | — |
| 5 | 03 | RH5011-005 (statement moved off a `break` line) | Taken in as answered-pattern case of Q1-B (Q1 named RH5001–RH5021; its reason gives one column); removed from follow-up candidates | Avoids a third owner and a contradiction with SHARED-STMT-007 | Covered by Q1-B answer; listed in PR Review notes | — |
| 6 | 03 | Issue goal "fixes no longer compute a column themselves" | Dropped; PR keeps `Closes` | Node-level entry points never choose the target's first-token column (FMT-PIPE-017/018); formatting the list would move siblings (SHARED-FIX-006). Purpose (no prediction, no refusal) met | Output fixed by Q1-B | — |
| 7 | 03 | Spec internals: scope SHARED-STMT-007's first sentence to listed fixes (+RH5011); fix its `Why:`; SHARED-FIX-007 names SHARED-STMT-007 as departure; change doc claim narrowed and list completed; one helper for RH5103 and BlankLineCodeFixUtilities; dead Core helpers deleted | Accept all; route to spec author after batch 2 answers; one owner to implementer | Skeptic recommendations checked against handovers | Internal wording/structure | — |
| 8 | 04 | RH5103 rule page hint about a `case` label spanning several lines is obsolete | Drop that half; spec author 04 checks other rule pages likewise | Documentation must match the spec | Follows the answered outputs (Q1-B, Q3-A) | — |
| 9 | 05 | Fix All when an earlier fix moves the list's opening line: column from original line (10) or document-order result (12) | 12, as the two `FixAllFollowsOpeningLineThatAnEarlierFixOfTheSameApplicationMoves` tests assert; Fix All must follow document order (a `DocumentOrderFixAllProvider` already exists in `Core/`) | Unchanged SHARED-FIX-002 requires Fix All = single fixes applied in document order | An unchanged requirement decides the output | 0bf095e |
| 10 | 06 | Fix All switch to `DocumentOrderFixAllProvider` touches 22 providers (20 statement subclasses' constructors, RH5103, RH5011) | Accept | Mechanical consequence of decision 9 / SHARED-FIX-002; one owner | Unchanged SHARED-FIX-002 decides output | 193f331 |
| 11 | 06 | RH5011: a `case`/`default` label following `break;` on the same line keeps today's column (break line's indentation); no spec states it | Keep today's output; follow-up candidate | Outside SHARED-STMT-007 (moves statements only); unchanged output | Output unchanged from main | 193f331 |
| 12 | 06 | `ComputeStatementIndentLevel` has no production caller left | Follow-up (delete with its two Core tests) rather than adjacent fix | Keeps run diff focused; deletion of tests belongs to its own small change | No output | — |
| 13 | 06 | `IsIndentingAncestor` summary partly stale | Route to cleaner (comment only) | Comment correctness | Comment only | — |
| 14 | 15 | Audit finding #3 (stale test summaries) repeats #2's class | Not a structural/architecture finding (wording, no shared decision); handled by cause: cleaner sweeps every summary in the run's changed test files for wording of the deleted rules (anchor line, nesting/depth computation, copy of preceding line, compensation, batch Fix All), summaries only, no renames, proven text-only against audited 364425d; no second audit | `lead.md` §7 pass-with-comment route; refuse by cause, not cells | Comments only | — |
| 1 | Claim | Lane | behavior-change, not the issue's proposed bug-fix | Removing the refusal changes where a code fix is offered; needs a change doc | The lane is internal; visible changes are asked as output questions | claim |

## Follow-up candidates

- Rule-page sweep: `documentation/rules/RH5103.md` still says "No code fix is offered when a stray semicolon separates the statements" (on main, untouched by this run); `create-rule-doc` keeps rule-specific limitations off rule pages. Sweep the rule pages for such notes (docs lane). Source: `09-spec-author.md`.
- `SyntaxIndentationUtilities.ComputeStatementIndentLevel` has no production caller after this run; delete it with its two Core tests. Source: `06-implementer.md`.
- RH5011: when a `case`/`default` label follows `break;` on the same line, the fix moves the label too and gives it the `break` line's indentation; no spec states this column (RH5011-005 / SHARED-STMT-007 cover statements only) and no test applies the fix to such a line. Specify and test it. Source: `06-implementer.md`.
- **Maintainer-answered (Q7a):** general rule — code fixes are withheld where a comment shares a line with code (what RH5104 "Comments must be on their own line" reports; it already exists with a fix, so no new rule); the user runs the RH5104 fix first. Separate change; it deletes the comment special cases in the fixes, including the comment cases of this run's statement fixes. Scope deliberately open, to be specified in that issue: proposal A — only an RH5104-reported comment on the lines the fix changes blocks that fix (inputs: `a++; /* note */ if (a > 0) { }` RH5002 → no fix; `a++; a += 2; // sum` RH5103 → no fix; trailing `// number of items` on a field elsewhere → fix offered); alternative B — any such comment in the document blocks every fix (cost: end-of-line comments are common). Source: maintainer answer in chat.
- **Maintainer-answered (Q6):** general rule — every code fix is withheld when the document holds a tab RH5601 reports (outside string/char/interpolated/raw/UTF-8 literals and comments); tabs only inside literals or comments do not block; the user runs the RH5601 fix first. Separate change; it deletes the tab handling in every fix (about 19 files under `src/Reihitsu.Analyzer.CodeFixes` and `src/Reihitsu.Core` today), including SHARED-STMT-007's tab sentence from this run. Inputs 1–3 of Q6b with outcomes: tab in touched line → no fix; tab elsewhere in document → no fix; tab only inside a string/comment → fix offered. Source: maintainer answer in chat.
- (RH5011-005 taken into the run, decision 5.)
- RH5103 withholds (RH5103-005) while RH5002 moves to column 12 on a block whose `{` stands on the preceding statement's line (`Action<int> f = value => { value++; …; };`). Question: should RH5002 withhold too, or RH5103 give 12? Source: `03-skeptic.md`.

## Worklist / next step

- 01 spec author: verdict `shape question` (Q1: column of a moved statement, readings A today / B one level below the list's opening line / C whole-document column). Handover `01-spec-author.md`.
- Asked as first batch: Q1 with neighbour Q2 (RH5103-005 lambda block on the preceding statement's line). Answered 1B, 2A.
- 02 spec author: spec written (0d00d24), change doc `sdd/changes/2026-12/moved-statement-column.md` Draft, SHARED-STMT-007 new.
- 03 skeptic: output question (3 questions), handover `03-skeptic.md`.
- Batch 2 answered 3A, 4A, 5A; Q6 answered 6a A, 6b A (follow-up).
- 04 spec author: spec written, change doc Accepted (d04edef); continued once for rule-page correction (decision 8).
- 05 test implementer: tests written (0bf095e); 55 failing on ed191f1 as expected; architecture tests green.
- 06 implementer: tests pass (193f331, handover dde0503). analyzer 15776/15776, core 1007/1007, architecture 295/295. src +105 −352.
- 07 cleaner: clean (da1e5dd).
- 08 spec checker: findings (1): RH5103 rule page line 24 corner-case note must go (create-rule-doc). Repair round 1 → spec author (09).
- 09 spec author: hint removed (382cc55).
- 10 spec checker: consistent (4e34673).
- Before auditor: main up to date, build green, no open output questions. Audit head 4e34673, main dc12bb4.
- 11 auditor: findings (2) at audited head 75bb4f0: (1) medium, PR-introduced — no test pins RH5011 document-order Fix All; (2) low — stale test summaries/names describing the deleted mechanism. Repair round 2 → test implementer (12), one worklist.
- 12 test implementer: repair written (067f2e4).
- 13 cleaner: clean (a5bd84c). 14 spec checker: consistent (b24306d).
- 15 auditor: pass, text cleanup (e1ff756), audited SHA **364425d**. Finding #3 → cleaner (16) comment sweep, text-only proof.
- 16 cleaner: 3 summaries reworded (43a0b01), TEXT-ONLY PROOF PASS vs 364425d.
- 17 validator: PASS at 2e3c115 (e2a6fb8). Lane check confirmed on head.
- Next: issue manager (18) with the 6 follow-up candidates, then note, delete sdd/work, trigger commit, PR.
