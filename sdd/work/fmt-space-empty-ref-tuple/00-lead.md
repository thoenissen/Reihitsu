# Lead — issues thoenissen/Reihitsu#1559, thoenissen/Reihitsu#1550

- Slug: `fmt-space-empty-ref-tuple`
- Branch: `claude/inspiring-ramanujan-p3zz8l` (session-designated)
- Draft PR: thoenissen/Reihitsu#2375
- Lane: behavior change (both issues)

## Issues

| Issue | agent-filed | Lane | Why | Intake check |
|---|---|---|---|---|
| thoenissen/Reihitsu#1559 | yes | behavior change | Requested changed formatter output: one space between a switch label's colon and an empty statement behind it (`case 1:;` → `case 1: ;`) | `scripts/format.sh` on `main` (fbb4eb8): `case 1: ; break;` gives `case 1:; break;`, `case 2:;break;` gives `case 2:;break;` — goal does not hold yet |
| thoenissen/Reihitsu#1550 | yes | behavior change | Requested changed formatter output: one space behind `ref` / `ref readonly` in front of a declaration's tuple type (field, local, `foreach` variable, return type of method / local function / property / indexer / delegate) | `scripts/format.sh` on `main`: `ref(int, int) _f;`, `ref readonly(int, int) M()`, `ref(int, int) r = ref s_t;` are kept; wrapped `ref⏎(int, int) r2` is joined to `ref(int, int) r2` — goal does not hold yet |

Both issues share one mechanism: same-line gaps decided by the horizontal spacing phase (FMT-SPACE). The batch is two issues, one phase, no code fix.

Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when there are `issue` candidates.

## Maintainer clarifications (summarized)

The maintainer's decisions of the 1.9.0 question round are recorded as comments on the issues (the coordinator records every maintainer decision on the issue, `.claude/commands/coordinator.md`).

- #1559 (question 6, row g, answer A): one space between a switch label's colon and an empty statement behind it. The empty statement and the statement behind it stay on the label's line as written; only the gap behind the colon changes. `case 1:;break;` → `case 1: ;break;`; `case 1: ; break;` is kept.
- #1550 (question 6, row c, answer A = reading B of the issue): one space behind `ref` and `ref readonly` in front of a declaration's tuple type, as for a parameter: `ref (int, int) _f;`, `ref readonly (int, int) M()`, `ref (int, int) r = ref s_t;`.
- #1550 (question 7, row i, answer A): a wrapped `ref⏎(int, int) r2 = ref t;` is joined like the same wrap inside an argument, giving `ref (int, int) r2 = ref t;`. Per the issue's update, the join itself is already delivered on `main` (gives `ref(int, int) r2`); with the spacing change it gives `ref (int, int) r2`.
- #1550 maintainer-account comment (agent footer): the gap inside a non-tuple `ref` type of a declaration (`ref⏎int q`) is asked with thoenissen/Reihitsu#2117 — outside this run.

## Maintainer answers

- Batch 1 (shape questions of #1559, `01-spec-author.md`): asked — 1 goto label in front of an empty statement (A switch labels only / B every label, recommended), 2 RH6003 on the space between a label's colon and an empty statement (A not reported, recommended / B still reported). Answer (summarized): 1B — every label's colon, switch and goto label alike, gets one space in front of an empty statement; in addition the maintainer wants a space between a goto label's colon and a non-empty statement behind it on the same line (`J:M();` should get a space). 2A — RH6003 stops reporting the space between a label's colon and an empty statement.
- The additional rule of answer 1 is a new rule: asked back for confirmation with concrete inputs (`J:M();`, `I:  M();`, `F:if (true) …`, `H:⏎M();`). Answer: confirmed — exactly one space behind a goto label's colon whenever a statement (any kind, empty statement included) follows on the same line: `J:M();` → `J: M();`, `I:  M();` → `I: M();`, `F:if (true) M();` → `F: if (true)` + block; a statement on the next line (`H:⏎M();`) stays there and is not joined. Switch labels unaffected beyond the empty statement (their first non-empty statement starts its own line).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Do the issue comments headed "Maintainer decision (1.9.0 question round)", posted with the agent footer, count as the maintainer's answers? | Yes, as recorded maintainer answers | The coordinator records every maintainer decision as a comment on the issue (`.claude/commands/coordinator.md`); they name the question round, question, row, and answer | They are taken as the maintainer's answers; nothing is decided beyond them | — |
| 2 | Spec author | Continue the spec author for #1559's full draft or spawn fresh? | Fresh agent | Its context growth was 125k with a cold cache (≥ 50k threshold, `lead.md` section 4) | Internal | — |
| 3 | Spec author | The confirmed goto-label colon rule (`J:M();` → `J: M();`) goes beyond #1559's text | Taken into the run under #1559 | The maintainer asked for it in the answer to the run's shape question and confirmed it | Decided by the maintainer's confirmed answer | — |
| 4 | Skeptic | Accept the change docs `ref-type-tuple-spacing.md` and `label-colon-spacing.md`? | Accepted (status set by the spec author with its next follow-up) | Skeptic proceeds on both; no amendment | Their visible output changes are answered (see 5) | — |
| 5 | Skeptic | Code-fix results the change docs list (RH3202 for #1550, RH5417/RH5403 for #1559) | Follow the answered patterns | The fixes format through the formatter; the answers' reasons (as for a parameter; one space behind a label's colon) give exactly one output | Decided by the answered patterns; listed in the PR | — |
| 6 | Skeptic | One shared label-colon predicate for FMT-SPACE-042 and RH6003-005, or two copies | One shared predicate (implementer places it) | Two copies of one decision can drift (FC-015, `findings.md`) | Internal | — |
| 7 | Skeptic | #1550 goals: join part and `LineBreakPhase` surface already met on `main`; `scoped(int, int)` note | Join goal recorded as already met (PR states it); `scoped` note dropped (does not compile) | agent-filed goals, evidence in `03-skeptic.md` | Nothing visible changes | — |
| 8 | Spec author 04 | Two comments in the label-colon gap (`default:  /* c */  /* d */;`) | `default: /* c */ /* d */ ;` — answered pattern of the confirmed comment rule | The rule "one space on each side of a comment" applied to each comment gives exactly one output | Follows the maintainer's confirmed rule; listed in the PR as input/output | — |
| 9 | Implementer 06 | Disputed code-fix tests: RH5417 (`L:M(x);` in a laid-out body) and RH3202 (`ref(int, int) M()` signature) expect the new spacing, but SHARED-FIX-013 (a part keeps its own code) and SHARED-BODY-003 (signature stays as written, the fix does not format the member) forbid it | Unchanged requirements decide: these fixes keep the gaps as written. Decision 5 is corrected for RH5417/RH5403/RH3202: no code-fix output changes. Spec author removes the code-fix claims and examples from both change docs; test implementer removes or rewrites the two disputed tests (LF and CRLF) | Unchanged shared requirements give exactly one output, which is `main`'s | Unchanged requirements decide the fix output; it equals `main`'s, so no visible output changes | — |
| 10 | Spec author 07 | Decision 9 said no code-fix output changes; code a fix builds itself (RH3202's new block body, SHARED-FIX-007) gets the new spacing (`L: M();`, `ref (int, int) r` inside a lambda of the converted body) | Correct decision 9: kept-as-written code keeps its gaps; code a fix lays out follows the formatter. Change docs state both sides; tests: the two disputed tests expect the kept gaps | Unchanged SHARED-FIX-007/013 and SHARED-BODY-003 plus the answered formatter rules give one output each | Decided by unchanged requirements and answered rules; listed in the PR | e474824 |
| 11 | Auditor 11 | Finding #1: `LabelColonSpacingRule` is registered in `SpacingPolicy` but never decides (the rewriter checks the shared predicate first and writes the space itself) — delete the rule, or make it the only decision | Keep the rule as the only decision of the space count: the rewriter takes the count from `SpacingPolicy`; add a `SpacingPolicyTests` case. Finding #2 (stale summaries in `HorizontalSpacingRewriter.cs`) goes to the implementer with it | The spacing policy is the one owner of same-line gaps; a rewriter-side decision is a second statement of the rule (`findings.md`) | Output unchanged; internal structure | — |

## Follow-up candidates

- #1559, `01-spec-author.md`: empty statement behind another token on its line (`while (b) ;` → `while (b);`, `M(); ;` → `M();;`) — no damage, no corpus hit → `register` (rare shape, passes no filter condition).
- #1559, `03-skeptic.md`: space in front of a label's colon kept as written (`K :M(x);`, `case 3 :`) — no damage, no corpus hit → `register`.
- #1559, `03-skeptic.md`: `/** */` comment behind a goto label's colon moved to its own line with a blank line (`J:/** e */;`) — relocates a comment within its gap, no corpus hit; not damage to content → `register`.
- `11-auditor.md` (pre-existing): `/** */` comment at a line start in front of `;` keeps a double space (`{⏎/** d */  ;⏎}`), RH6003 reports it without a fix — no damage, no corpus hit → `register`.
- #1559, `03-skeptic.md`: no analyzer reports a missing space behind a label's colon (new-rule candidate) — no corpus hit → `register`.

## State

- Audited SHA: 31266fca67d02e0f0301b56f4acf5565a9b2ef52 (repair-round-1 audit: pass, text cleanup — finding #3 comment)
- Last step finished: spec author (#1550 change doc written; #1559 shape question)
- Last step finished: spec author 02 (#1559 full draft: FMT-SPACE-042, RH6003-005, change doc `label-colon-spacing.md`)
- Open for the batch before the test implementer: comment in the label-colon gap (`G:/* c */M(x);`, `default:/* c */;`) — not covered by an answer's reason (space before or after the comment), ask.
- Skeptic 03: proceed on both. Batch 2 asked: comment in the label-colon gap (A space after the comment, recommended / B space before). Answer (summarized): a space on both sides of the comment — a new rule, asked back for confirmation with concrete inputs. Confirmed rule: exactly one space on each side of a comment that stands between a label's colon and the statement on the same line: `case 1:/* c */; break;` → `case 1: /* c */ ; break;`; `G:/* c */M(x);` → `G: /* c */ M(x);`; `F: /* c */M(x);` → `F: /* c */ M(x);`; `E:  /* c */  M(x);` → `E: /* c */ M(x);`; `D: /* c */ M(x);` unchanged; `H: // c⏎M(x);` unchanged (statement on its own line, gap before `//` kept).
- Extra stale tests for the test implementer: `03-skeptic.md` (#1550).
- Spec author 04: comment rule in FMT-SPACE-042, both change docs Accepted.
- Test implementer 05: tests written for both (82f63e1).
- Implementer 06: formatter + RH6003 done (6d9dfa4); two code-fix tests disputed → decision 9.
- Spec author 07: change docs corrected (e474824).
- Test implementer 08: disputed tests aligned (faeb9d5, ce94781).
- Cleaner 09: clean (c78a714).
- Spec checker 10: consistent, no findings (8676a11).
- Merged origin/main (82ad10a, tooling only); Release build green; no open output questions.
- Audit 1 (11-auditor, head dd58b0f, base 82ad10a): findings #1, #2 (low). Repair round 1 of 3.
- Repair 1: test implementer 12 (87902ad), implementer 13 (8aff8ad).
- Repair 1: cleaner 14, spec checker 15 consistent, auditor 16 pass with text cleanup (#3, comment in `HorizontalSpacingRewriter.VisitToken`).
- Cleaner 17: comment #3 fixed (7d9a1c4); TEXT-ONLY PROOF: PASS against 31266fc.
- Next step: validator
