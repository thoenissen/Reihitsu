# Run: shared-line-break-owner

- Issues (prompt order): thoenissen/Reihitsu#1775, thoenissen/Reihitsu#1961, thoenissen/Reihitsu#1957 — all three `agent-filed` (goals are proposals).
- Branch: `claude/bold-euler-lxi185` (session-designated). Draft PR: thoenissen/Reihitsu#2182.
- Lane: **behavior-change** (claimed bug-fix; widened after 02-spec-author wrote change doc `sdd/changes/2026-12/shared-line-break-owner.md`; lane check confirmed).
  - #1775: observed-vs-expected difference (two owners of the shared-line break disagree; comment gap disagrees with SHARED-FIX-007) — bug fix. Carries an output question (tab indentation of the separated member, RH5511/RH5513/RH5517).
  - #1961: Fix All of two declarations on one line needs two iterations — bug fix.
  - #1957: RH2001 fix writes an LF into a CRLF document — bug fix.
- Roles: spec author (clarification of SHARED-FIX-007 and the rare classes it states; RH3202-002/RH5417-003 refer to it) → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist.
- Batch: the three issues share one mechanism, `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` and its private copy in `TargetAttributePlacementCodeFixProviderBase`; the rules named are callers of that helper, not separate fixes. No split proposed.

## Intake check (main @ 09320fb, `scripts/apply-fix.sh`)

- #1775: goal does not hold. RH5511 on a tab-indented line `\tprivate int _pad; [First] internal Example() { }` writes `    [First]` with spaces (LF and CRLF). RH3202 on `private int _a; internal int M() => 1; /* c */ private int _b;` ends with `} /* c */ private int _b;` on one line (LF and CRLF).
- #1961: goal does not hold. RH5412 on `class A { } class B { }` and `class A { }; class B { };` converges in 2 iterations (LF and CRLF); final text `class A;` / `class B;`.
- #1957: goal does not hold. RH2001 on the issue input: CRLF arm reports `[line-ending-drift]` (CRLF=7, LF=1); in both arms `#nullable enable` moves to column 0.

## Maintainer clarifications

- None from the maintainer. The issue comments on #1961 and #1957 carry the agent footer, so they are agent proposals: #1957's comment proposes narrowing to the line-ending defect, treating the `#nullable` outdent as formatter indentation outside SHARED-FIX-003. #1775's comment (agent) adds that RH5110 also leaves a sibling behind a comment on the changed member's last line; the formatter counterpart is #2074 (outside the run).

## Maintainer answers

- Batch 1 (shape questions from 01-spec-author, #1775): the maintainer answered "as recommended" → **Q1 = B**: every line an attribute-placement fix starts (RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525) gets the declaration's nesting depth in spaces, in front of and behind the member, on every line (1b, 1d, 1f change; 1a, 1c, 1e stay). **Q2 = A**: a comment between the fixed member and a member on its line no longer keeps them on one line; they are separated and the comment stays behind the code in front of it (what formatting the document writes), for every shared-line caller including RH3209/RH3210 (fix now offered).

- Batch 2: the maintainer answered "3a 4b" → **Q3 = A**: a documentation comment `/** */` in the gap (documentation comments parsed) goes onto the next line with the member it documents (owner-token rule; reading (i) of 02-spec-author case a), also for the attribute-placement fixes on both sides (RH5511 `int _x; /** c */ [A] C() { } /** d */ int _y;` → `int _x;` / `/** c */ [A]` / `C() { }` / `/** d */ int _y;`). **Q4 = B**: no declaration of "two members joined only across a multi-line comment" as unsupported; today's outputs stay for that shape and thoenissen/Reihitsu#2074 decides it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Split the batch (names many rules)? | Keep one run | All rules are callers of one helper; the issues share its mechanism and were placed together | Internal (scope) | — |

| 3 | After batch 1 | Continue the spec author for the full draft? | Spawn fresh | Its context grew ~146k and its cache is cold (large by lead.md section 4) | Internal | — |
| 4 | 02-spec-author | Widen lane? | bug-fix → behavior-change | Change doc written (answers 1B/2A) | Internal (lane) | 2e69764 |
| 5 | 02-spec-author | Does answer 2A cover RH3209/RH3210 with a comment in the gap on a line that does not begin with a member (case b)? | Yes, answered pattern: fix offered, members stay on their line as without the comment | 2A's reason "no fix is given up" and the unchanged "line begins with a member" condition give exactly one output | Follows answered pattern 2A | 2e69764 |
| 6 | 02-spec-author | Does 2A cover a `/** c */` documentation comment in the gap under Parse/Diagnose (case a)? | No — two readings (stays behind code in front per 2A's option text, or moves down with the member per "what formatting writes"); asked in batch 2 | — | In question | — |
| 7 | 03-skeptic | #1957 does not share the helper's mechanism (RH2001-specific trivia re-layout behind the property) — keep it in the run? | Keep | An issue does not leave a batch once the run started (several-issues.md); same component area, lane admits it | Bug against unchanged SHARED-FIX-006/008 | — |
| 8 | 03-skeptic | #1957 goal: widen from the `#nullable` line to the whole leading trivia of the token behind the property (directives, off-depth comment/member lines, whitespace-only lines, line endings)? | Widen | SHARED-FIX-006/008 demand it; same mechanism | Unchanged requirements decide | — |
| 9 | 03-skeptic | #1961 goal: widen to every BatchFixer caller whose two reported members share a gap, assert Fix All = single fixes in sequence (incl. wrong-text cells RH5412 nested, RH3203, RH3205); drop the "spec states two iterations" alternative? | Widen; drop the alternative | SHARED-FIX-002 decides every cell | Output moves toward unchanged SHARED-FIX-002 | — |
| 10 | 03-skeptic | Architecture finding: four owners of the shared-line break (formatter MemberLineStartRewriter, RH7101 FormatSplitFieldInContext, the helper, the attribute base's in-front branch) | Change structure in this run for the two fix-side writers (one owner of the break, as #1775's goal); do not switch to reading the phases' result (would change the column SHARED-FIX-007 specifies); file the remaining fix-side prediction of the formatter's break decision as a follow-up naming its structural cause | Narrow helper fix alone would keep the second writer; the formatter switch would change specified output | Outputs decided by answers 1B/2A and unchanged specs | — |
| 11 | 03-skeptic | #1775 stale goal "`/** c */` gap is offered under Parse and stays on one line" | Drop | Withheld on main already | Nothing visible | — |
| 12 | 04-spec-author | RH3208 out of the list of shared-line fixes (provider never calls the helper; local functions are statements) | Accept | Code shows it | Nothing visible changes | a95104e |
| 13 | 04-spec-author | Accept change doc | Accepted after skeptic and amendments | lead.md section 4 | Internal | a95104e |
| 14 | 06-implementer | Two RH5417 tests (`FixKeepsACommentBetween…DoesNotSeparateThem`, lines ~1415/1441) still assert main's output | Test is wrong; route to test implementer to assert the change doc's RH5417 After | Change doc + answer 2A decide | Answer 2A decides it | — |
| 15 | 06-implementer | Four CRLF arms whose input has no line break (RH5412 ×3, RH5413 ×1) expect `\r\n`; the line ending of a document without one falls back to Environment.NewLine (unchanged FMT-PIPE-007) | Test is wrong; route to test implementer to give those inputs a line ending so each arm states its ending | Unchanged requirement decides | Unchanged requirement | — |
| 16 | 06-implementer | Scope growth: DocumentOrderFixAllProvider needs the analyzer — abstract `Analyzer` on two bases, ctor param on ExpressionBodyToBlock base, 1–2 line edits in 27 providers; also switches RH5501/5503/5523/5527/5530/RH3206–3208 | Accept | Reuses the existing provider, no new type, small per-file edits; per-base choice is simpler than per-rule | Fix All toward SHARED-FIX-002; single fixes unchanged | 207bf21 |
| 17 | 13-implementer | Single-fix step of the new chained tests is flaky: `TryApplyCodeFixAsync` fixes the first diagnostic in unsorted (concurrent) analyzer order | Test helper is wrong; route to test implementer to make the single-fix sequence deterministic in document order (SHARED-FIX-002) | SHARED-FIX-002 states document order; expected values are right | Test infrastructure only | — |
| 18 | 17-auditor | Change doc lists RH5110-006 as "reference only" although its *Why* changed (hint, not a finding) | Leave as is | Non-normative rationale text; requirement unchanged; another spawn costs more than the nit | Change-doc text is internal | — |
| 2 | Spec author | #1961, #1957 need spec text? | No: SHARED-FIX-002 decides #1961; SHARED-FIX-006/008 decide #1957 (both column and line ending — the agent comment's narrowing is not taken) | Unchanged requirements decide them | Bug fixes back to unchanged requirements | — |

## Follow-up candidates

- Multi-line comment in the gap on the fix side: extend thoenissen/Reihitsu#2074 (formatter side, same question) rather than file new — 02-spec-author.md (question form there).
- Single fixes applied out of document order on chained members (fix Q before P in `int P⏎ => 1; int Q⏎ => 2; int R => 3;`) leave R on Q's line with no diagnostic left — result depends on the order a user applies single fixes; pre-existing on main (SHARED-FIX-007 condition read on the current document) — 13-implementer.md.
- RH5110-006 could now report a declaration behind a comment owned by a sibling's last token on a line that begins with a member, since the fix would separate it (visible output; carry the question) — 10-auditor.md.
- Other code fixes may build nodes with `SyntaxFactory` carrying elastic trivia, so Roslyn's cleanup formatter re-lays the surrounding trivia (FC-030): candidates `ExpressionBodyCodeFixUtilities`, RH7104, `CasingAnonymousMemberUtilities`, RH3005; unverified — 06-implementer.md.
- Structural: the fix-side helper predicts the formatter's member-line-start decision (FMT-BREAK-007) and RH7101's `FormatSplitFieldInContext` states the same comment rule — one rule in three places; consider one owner reading the phases' result (would change specified column for off-depth/tab lines) — 03-skeptic.md, Architecture findings.

## Worklist / next step

- 01-spec-author: shape questions Q1 (attribute fixes: where a separated member starts) and Q2 (comment in the gap) for #1775 — asked as the first batch. A change doc follows for any answer except Q1=C alone → lane widens to behavior-change once it is written.
- 02-spec-author: full draft done (2e69764). Open output question for batch 2: case (a) doc comment in gap.
- 03-skeptic: all three proceed (widened #1961, #1957). Batch 2 asked: Q3 = case (a) doc comment in the gap with attribute neighbour; Q4 = escalation 10 multi-line comment gap shape.
- 04-spec-author: answers carried, change doc Accepted (a95104e). No open output questions.
- 05-test-implementer: tests written (5f8e9fe); 165 new/rewritten tests fail as expected.
- 06-implementer: production done (207bf21); 6 disputed tests.
- 07-test-implementer: decisions 14/15 done (1461c3d, 00205c4); analyzer project 14499 passed, 0 failed.
- 08-cleaner: clean, Release build 0 warnings (d5ae336).
- 09-spec-checker: consistent (9ad415a). Merged origin/main 2e9d7af (01aeb6d, clean merge in requirement-ids.txt); Release build green.
- 10-auditor (1af60ee, audited 9f6adf6 vs main 2e9d7af): findings. Repair round 1 worklist:
  - A1 (high, same requirement SHARED-FIX-002): RH5111, RH5113, RH5401, RH5408, RH5419 Fix All with three members chained across lines → test implementer (three-member Fix All tests), then implementer.
  - A2 (low, PR-introduced, text): RH5110.md RH5110-006 rationale "in every case" → spec author.
- Repair round 1: 11-spec-author A2 done (3309931); 12-test-implementer A1 tests written (5693332), class = exactly the five providers, 10 runs fail as expected.
- 13-implementer: five providers switched to DocumentOrderFixAllProvider (0091ef2); disputes the test helper's diagnostic order (decision 17).
- 14-test-implementer: single-fix order deterministic in document order (8c65a7e); filter 6/6 green, analyzer project 14526 passed twice.
- 15-cleaner: clean (1a93889).
- 16-spec-checker: consistent (f372dac).
- 17-auditor: pass (8fa2bea). **Audited SHA: 0624ac0** (base main 2e9d7af).
- 19-issue-manager (ee8a12e): commented #2074; created #2192, #2193, #2194, #2195.
- Next: validator (18) result, then note, delete sdd/work, trigger commit, PR.
