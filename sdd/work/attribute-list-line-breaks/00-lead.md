# Lead — attribute-list-line-breaks

- Issues: thoenissen/Reihitsu#1549, thoenissen/Reihitsu#2237 (prompt order). Both carry `agent-filed`: their goals, recommendations, and "Done when" items are proposals. All issue comments carry the agent footer, so none is a maintainer clarification.
- Branch: `claude/hopeful-carson-tbf16t` (session-designated). Draft PR: thoenissen/Reihitsu#2325.
- Slug: `attribute-list-line-breaks`
- Lane: behavior-change, for both issues. Reason: both ask for changed formatter output (and, for #1549's addendum and #2237, changed code-fix and diagnostic behavior of the attribute rules), which needs a change doc and production code. Shared mechanism: the line break inside and behind an attribute list (FMT-BREAK-027 and its neighbours), so one run.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-ups are marked `issue`. None skipped.

## Intake check (main at 6500e32)

`scripts/format.sh` over a fixture (`/tmp/intake`), and `scripts/apply-fix.sh RH5514`:

- #1549 part 1, wraps inside a declaration's attribute list: kept. `[return⏎:Obsolete]` → `[return⏎    : Obsolete]`; `[return:⏎Obsolete]` kept as two lines; `[A⏎]` kept as `[A⏎ ]`. Goal does not hold.
- #1549 part 2 / #2237, lambda behind its attribute list: broken after the list. `Func<int, int> a = [A] (int x) => x;` → `[A]⏎    (int x) => x;`; `var g = [A, B] (int x) => x;` → `[A]⏎    [B]⏎    (int x) => x;`; in an argument list `P([A]⏎  (int x) => x,⏎  1);`; block-bodied lambda broken the same way. Goal does not hold.
- #1549 addendum, split fix for `[method:⏎    A, B]` (RH5514): `no-fix-offered`. Goal does not hold.

## Issue notes

- #1549's colon spacing part was settled by an earlier change (agent comment names C5 / #1548): the open part is the wraps inside a declaration's attribute list and the lambda behind its attribute list. The issue body's addendum says the maintainer decided the join for `[method:⏎A, B]`; the spec author verifies against change docs/specs where that answer is recorded, otherwise it is an output question.
- #2237 asks the same lambda question (recommends B, no change), with the open sub-question of block-bodied lambdas, and names RH5513, RH5527, RH5528, FMT-BREAK-013/014/027 as affected if A. #1549 recommends A for the lambda. Output question for the maintainer.

## Maintainer answers

- Batch 1 (before the test implementer), answered "as recommended":
  - OQ 1 → **1A**: every lambda keeps its own attribute lists (no target, `return:`, `method:`) on its line, whatever its body; an author-written line break behind the list is joined, a comment keeps it; RH5513 and RH5527 no longer report a lambda's list. Block braces follow FMT-INDENT-028 (anchored at the lambda's first token after the list).
  - OQ 2 → **2A**: a lambda's own lists of one target are merged into one, as on a parameter (`[A] [B]` → `[A, B]`; `[return: A] [B]` stays two lists); RH5514 and RH5528 no longer report a lambda's list.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author (shape question) — WITHDRAWN by row 8 | Q1: a lambda's own attribute list (no target, `return:`, `method:`) — on its own line or on the lambda's line | 1A: stays on the lambda's line for every lambda body; an author-written break behind it is joined, a comment keeps its break; RH5513/RH5527 stop reporting lambda lists | Spec author's recommendation; rare shape (no corpus hit in `src/` or Scruffy, verified by the lead with `rg`), so `maintainer.md` *Rare shapes are the lead's* | Rare shape: decided by the lead, listed in the PR's Review notes with before/after for overruling | (spec author 02) |
| 2 | spec author (shape question) — WITHDRAWN by row 8 | Q2: several attributes on a lambda that keeps its lists on its line | 2A: lists of one target are merged, as on a parameter; RH5514/RH5528 no longer report a lambda's list | Same | Same | (spec author 02) |
| 3 | spec author (shape question) | Q3: line break behind `[`, around the specifier colon, or in front of `]` | 3A: joined for every attribute list whatever owns it; a comment keeps its break; a break between two attributes stays | Same | Same | (spec author 02) |
| 4 | spec author (shape question) — WITHDRAWN by row 9 | Q4: split fix (RH5502–RH5531) for `[method:⏎A, B]` | 4A: fix offered, writes `[method: A]⏎[method: B]` | Same; the issue's claim of an earlier maintainer answer is unverified (no change doc records it) | Same | (spec author 02) |
| 5 | spec author 02 | Lambda exemption scope | One shared requirement (SHARED-ATTR-027) for RH5513/5514/5527/5528 only; other targets (`[field: A]` on a lambda) keep their rule | Spec author's proposal; the decision covers method/return targets only | Follows decisions 1–2; no further output beyond them | f210379 |
| 6 | spec author 02 | RH5205-004 (no fix for a lambda with an attribute list) | Unchanged | Not touched by the decisions | Unchanged requirement | f210379 |
| 7 | spec author 02 | Specifier gap without a line break in the split fix | Keeps its whitespace, as today | Unchanged behavior | Unchanged requirement | f210379 |
| 8 | skeptic 03 | Are rows 1–2 (lambda list on its line; merge of one target's lists) rare shapes? | No: withdrawn. Asked as output questions 1 and 2 in the batch before the test implementer | `sdd/changes/2026-12/index-list-lambda-attribute-line-break.md` "answer D later" records the maintainer deferring exactly this to its own issue (#2237), so the follow-up filter's "maintainer asked" holds; minimal-API code (`MapGet("/x", [Authorize] () => ...)`) commonly writes it. Verified by the lead | It is in question: asked | — |
| 9 | skeptic 03 | #1549 addendum: split fix for `[method:⏎A, B]` | Dropped: the fix stays withheld as on `main` (SHARED-ATTR-023 unchanged). Row 4 withdrawn | Agent-filed goal; the addendum's claimed maintainer answer is recorded nowhere; keeping it costs a new rewrite branch, 14 rule-spec edits, and a second statement of the colon spacing. The formatter still writes `[method: A]⏎[method: B]` once FMT-BREAK-068 holds | Keeps `main`'s fix output; a diagnostic without a fix is a supported end state | (spec author 04) |
| 10 | skeptic 03 | Under answer 1A: a lambda's own list with `field:`/`property:`/`event:`/`assembly:`/`module:` target | 1A answered, so in force: no attribute rule reports a lambda's own list, whatever its target (one exemption in the shared analyzer base), so the formatter's output stays analyzer-clean | Skeptic's OQ 2 recommendation; rare shape (no corpus hit, attributes the compiler does not apply there) | Rare shape: decided by the lead, listed in the PR | (after answers) |
| 11 | test implementer 05 | `[A⏎,]` (break in front of a trailing comma), no requirement decides it | Not specified, not tested; keeps `main`'s output | Rare shape outside FMT-BREAK-068's four gaps | Keeps `main`'s output | d7e4709 |
| 12 | implementer 06 | Disputed row: `[null, [A]⏎(int x) => x]` in `LineBreakBehindTheListIsRemovedInEveryParent` | The test is wrong: expect the FMT-BREAK-063 output (one element per line, `[A] (int x) => x` joined) | Unchanged FMT-BREAK-063 decides it | Unchanged requirement | 5cf1dbe |
| 13 | implementer 06 | Disputed row: `[A] /** d */ [B] (int x) => x;` in `CommentOnTheLambdasLineKeepsTheListsAsWritten` | Drop the row; no requirement decides it (FMT-DOC-001 leaves positions inside an expression undecided) | Rare shape (documentation comment between a lambda's attribute lists); same mechanism as the registered blank-line follow-up | Rare shape, output left untested and unchanged by this run's code | 5cf1dbe |
| 14 | implementer 06 | `sdd/formatter-architecture.md` StructuralTransformPhase row omits a lambda's own lists | Adjacent fix in this run, by the spec author | Text the run makes stale; small | Text only | 2f2b756 |
| 15 | auditor 12 (hint) | `[A,⏎B] (int x) => x`: a line break between two attributes of a lambda's own list | Kept as written, untested; FMT-BREAK-068 leaves the gap between attributes alone on every owner | Rare shape (no corpus hit); consistent with the declaration rule | Rare shape, decided by the lead; listed in the PR | e94b92a |

## Follow-up candidates

- FMT-BREAK-011 wording: an attribute list in front of a lambda makes `[` its first token, which the requirement does not say (02-spec-author). Spec wording, no damage, no corpus hit → `register`.
- RH5205-004 may no longer need its special case under 1A (03-skeptic). No damage, no corpus hit → `register`.
- Blank-line phase inserts a blank line in front of a `/** */` comment that starts the line behind a lambda's attribute list (05-test-implementer). No damage, no corpus hit named → `register`.
- `IsAttributeListInScope` stated in the analyzer base and both code-fix bases; only the analyzer copy excludes a lambda's list (12-auditor). Cleanup → `register`.

## Worklist / next step

- 01 spec author: shape question (4 rare-shape questions), decided by the lead as rows 1–4.
- 02 spec author: change doc `sdd/changes/2026-12/attribute-list-line-breaks.md` (Draft) + spec diff, f210379. Lane check passes.
- 03 skeptic: rows 1–2 are not rare (row 8); drop Q4 (row 9); OQ2 decided conditionally (row 10). FC-015 internal recommendation (one owner for "lambda's own list", `AttributeTargetUtilities.TryResolveLayoutTarget`) is for the implementer.
- Batch 1 answered 1A, 2A.
- 04 spec author: amendment written, change doc Accepted, be5a404 (SHARED-ATTR-027 now covers RH5501–RH5531 by the list's parent being the lambda; SHARED-ATTR-022 examples fixed).
- 05 test implementer: tests written d7e4709, handover d713c48; red tests fail for their requirement.
- 06 implementer: 1964958 (+79/−79, new `AttributeTargetUtilities.IsLambdaAttributeList`), handover 754e8cc; 2 disputed rows.
- 07 spec author: row 14 done, 2f2b756 (also LineBreakPhase row names FMT-BREAK-068). Architecture tests not run by it — validator covers.
- 07 test implementer: rows 12–13 done, 5cf1dbe; Debug class passes. Release build fails on RH7103 in `ContinuationJoinRewriter.cs:152` (implementer's 1964958) — cleaner's job.
- 08 cleaner: clean, f54bcc5 (RH7103 member order fixed; Release 0 warnings).
- 09 spec checker: 1 finding (RH5513/RH5514 rule pages carry an exception note; drop the sentences, dropping "lambdas" from the owner list suffices). Repair round 1 (same requirement): spec author (10). Cleaner skipped for this round: Markdown only. Then spec checker (11), auditor.
- 10 spec author: finding 1 repaired, b9204d0.
- 11 spec checker: consistent, 6f67afc.
- Merged origin/main (d6bc83d, IDE0005 in analyzer tests) as e94b92a; Release build green, 0 warnings.
- 12 auditor (audited SHA de42f8f, base d6bc83d): #1549 findings (medium, no defect): escalation 10 — declare a comment/directive/disabled text in the four FMT-BREAK-068 gaps unsupported (a) or keep the local guard in `ContinuationJoinRewriter.IsJoinedAttributeListGap` (b, auditor/policy: usually enough for a single construct). #2237 pass. Asked before publishing (section 8, step 3).
- 13 validator: pass on 85be83b (all 7 projects, line-count rows). Lane check on head: confirmed.
- Escalation 10 posted to the maintainer (declare comment/directive/disabled text in the four FMT-BREAK-068 gaps unsupported: A declare in this work, B keep local guard — recommended B). Waiting.
- (done) spec author fresh (04) for the amendment (answers 1A/2A recorded as maintainer answers, row 9 revert of Q4, row 10 exemption for every attribute rule), change doc accepted by the lead with it; then test implementer (05).
