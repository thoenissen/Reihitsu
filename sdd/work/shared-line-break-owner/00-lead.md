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

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Split the batch (names many rules)? | Keep one run | All rules are callers of one helper; the issues share its mechanism and were placed together | Internal (scope) | — |

| 3 | After batch 1 | Continue the spec author for the full draft? | Spawn fresh | Its context grew ~146k and its cache is cold (large by lead.md section 4) | Internal | — |
| 4 | 02-spec-author | Widen lane? | bug-fix → behavior-change | Change doc written (answers 1B/2A) | Internal (lane) | 2e69764 |
| 5 | 02-spec-author | Does answer 2A cover RH3209/RH3210 with a comment in the gap on a line that does not begin with a member (case b)? | Yes, answered pattern: fix offered, members stay on their line as without the comment | 2A's reason "no fix is given up" and the unchanged "line begins with a member" condition give exactly one output | Follows answered pattern 2A | 2e69764 |
| 6 | 02-spec-author | Does 2A cover a `/** c */` documentation comment in the gap under Parse/Diagnose (case a)? | No — two readings (stays behind code in front per 2A's option text, or moves down with the member per "what formatting writes"); asked in batch 2 | — | In question | — |
| 2 | Spec author | #1961, #1957 need spec text? | No: SHARED-FIX-002 decides #1961; SHARED-FIX-006/008 decide #1957 (both column and line ending — the agent comment's narrowing is not taken) | Unchanged requirements decide them | Bug fixes back to unchanged requirements | — |

## Follow-up candidates

- Multi-line comment in the gap on the fix side: extend thoenissen/Reihitsu#2074 (formatter side, same question) rather than file new — 02-spec-author.md (question form there).

## Worklist / next step

- 01-spec-author: shape questions Q1 (attribute fixes: where a separated member starts) and Q2 (comment in the gap) for #1775 — asked as the first batch. A change doc follows for any answer except Q1=C alone → lane widens to behavior-change once it is written.
- 02-spec-author: full draft done (2e69764). Open output question for batch 2: case (a) doc comment in gap.
- Next: skeptic (03), then batch 2 output questions, then test implementer.
