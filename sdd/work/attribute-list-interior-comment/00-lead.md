# Run: attribute-list-interior-comment

- Issue: thoenissen/Reihitsu#2063 — `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/wonderful-carson-b23c5f` (session-designated). Draft PR: thoenissen/Reihitsu#2337.
- Slug: `attribute-list-interior-comment`.
- Lane: behavior change — the issue asks to decide (and change) where the formatter places an attribute list that holds a comment or directive between its brackets (FMT-BREAK-027 leaves it unspecified), and how RH5530 / the RH55xx family relates to it. Requested changed behavior of the formatter's visible output, so a change doc is expected.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-ups are marked `issue`. None skipped.

## Intake check

Ran on `main` d459ad6 with the issue's input in a temp directory:

- `scripts/format.sh`: output keeps `[System.Obsolete /* c */] get;` on the accessor's line, as the issue says.
- `scripts/apply-fix.sh RH5530` on that output: RH5530 reports, `no-fix-offered` under LF and CRLF.

Result: the goal does not hold yet; the run goes on.

## Maintainer clarifications

- Triage comment (2026-12-01, by the maintainer): milestone 1.8.0, to be run on its own after #1557 and #1549 (both closed). Nothing on the output itself.
- The issue's text frames the placement as an open output question for the maintainer (option A: the list starts its own line; option B: keep today's output, specify it, and make RH5530 not report it). Not answered yet.

## Maintainer answers

- Escalation 10 / question 1 of 01 (asked 2026-12-19): the maintainer chose **A** — such a list is placed like every other list, in both directions (and, by rows 1–2 below, the placement fixes are offered). Condition stated with the answer: if A turns out to be costly to implement, fall back to **C** (declare the shape — a comment or directive between an attribute list's brackets — unsupported, in this work). The lead reads "costly" as: A needs more than a cheap syntactic check in the formatter or a fix (the *Special cases do not grow the source* line), triggers escalation 9, or an audit finding repeats a class of this shape. In that case the run switches to C without asking again.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author 01 | Placement of an attribute list with a comment or directive between its brackets (01, question 1, A vs B) | 1A: placed like every other list, both directions — confirmed by the maintainer's answer (A) | Spec author's recommendation; comment stays inside the brackets, output becomes clean for the placement rules | Rare shape (`maintainer.md`, *Rare shapes are the lead's*): no corpus hit in `src/` or Scruffy, damages no user code; listed in PR `Review notes` | pending |
| 2 | spec author 01 | Placement code fixes on such a list (01, question 2) | 2A: offered, rewriting only the gap behind `]` — only under 1A | Spec author's recommendation; fix then writes what the formatter writes | Rare shape, same facts as row 1; listed in PR `Review notes` | pending |
| 3 | spec author 01 | Change doc required? | Yes | Intended formatter and code-fix output changes | Internal | pending |
| 4 | after answer | Continue spec author 01 or fresh? | Fresh | 01 grew ~100k tokens, cache cold (>5 min) — above the 50k cold number | Internal | — |
| 5 | spec author 02 | Fall back to C? | No — A stays | 02 reports A needs only removing an existing skip in the formatter and the placement fix base; no new check, no escalation 9 | Follows the maintainer's answer | 96c5ca2 |
| 6 | spec author 02 | Changed outputs of the fixes that format a declaration through the formatter (RH5401, RH5419, RH5408, RH5412–RH5416, RH5418) on such a list | Accepted as following the answered pattern of question 1 (A): those fixes place lists as FMT-BREAK-027 does | Answer A's reason (list placed like every other list) gives exactly one output | Answered pattern + rare shape; listed in PR `Review notes` | 96c5ca2 |
| 7 | spec author 02 | Retire SHARED-ATTR-011 / RH5501-004 / RH5503-004 / RH5523-004, add SHARED-ATTR-029 and FMT-BREAK-069 | Taken as recommended | No test tag keeps an ID whose meaning flipped; retired IDs had nothing left / no parsable test | Spec structure, internal | 96c5ca2 |
| 8 | skeptic 03 | Findings 1 (file-level `assembly:`/`module:` lists) and the internal choices of 03 | Amend: name file-level lists in FMT-BREAK-069 and the change doc's visible output changes; state that FMT-UNSUP-004 still refuses a field/event field with such a list; restore in SHARED-ATTR-029 that a comment in front of `[` withholds nothing; name the target-colon position; keep `#if DEBUG` examples. Finding 2 and the file-level case get tests (test implementer). Accept retiring RH5501-004/RH5503-004 | Skeptic's recommendations; FMT-BREAK-064 and answer A already demand the outputs | Unchanged requirement (FMT-BREAK-064) and answer A decide the outputs | 06c5b09 |
| 9 | skeptic 03 | Change doc acceptance | Accept after the 04 amendment; 04 sets `Status: Accepted` | No output question open | Internal | 06c5b09 |
| 10 | test implementer 05 | RH5111 enum-member fix test and `UnionDeclarationStructuralTests.UnionAttributeListWithACommentInsideStaysOneList` change their expected output (list on its own line) | Accept; both follow answer A (row 6 pattern / FMT-BREAK-069). Route a change-doc amendment naming both under the visible output changes (spec author 06) | Answer A's reason gives exactly one output | Answered pattern + rare shape; list in PR `Review notes` | c2c4bc2 |
| 11 | test implementer 05 | RH5413–RH5416, RH5418 without own tests (share RH5412's fix) | Accept; auditor to check they share the call site | Coverage-first; one mechanism | Internal | — |

## Follow-up candidates

- 01: `[/* c */ A]` loses the space behind the comment — rare shape, no damage → `register`.
- 01: `[A /* c */, B]` not split, one-attribute-per-list rule reports with no fix — rare shape, no damage → `register` (unless the run falls back to C).

## Worklist / next step

- Done: spec author 01 (`shape question`), commit ef3bdfb.
- Answered: escalation 10 → A, fallback C if costly.
- Done: spec author 02 `spec written` (96c5ca2); lane check confirmed behavior-change. Change doc `sdd/changes/2026-12/attribute-list-interior-comment.md` (Draft). Note: 02 names the code it changed in a scratch copy — not passed to later roles by the lead.
- Done: skeptic 03 `proceed` (35104ad), no output question.
- Done: spec author 04 amendment, change doc Accepted (06c5b09); lane check confirmed.
- Done: test implementer 05 `tests written` (e0bdbe3); lane check confirmed.
- Done: spec author 06 change-doc amendment (c2c4bc2). Open check for auditor/validator: RH5507/RH5508 diagnostics on change doc section 6 input are taken from specs, not run.
- Done: implementer 07 `tests pass` (0244d4d), 2 src files, 8+/8-.
- Done: cleaner 08 `clean` (55012b3), Release 0 warnings.
- Done: spec checker 09 `consistent` (79af17a). Merged origin/main 17c411a (Roslyn 5.13.0) as 7d29708; Release build green.
- Done: auditor 10 `findings` (c34f51a): one medium finding, weak test (FC-017, same requirement). Open check (section 6 RH5507/RH5508) holds.
- Repair round 1: test implementer (11, fresh) strengthens `AParametersListWithADirectiveBetweenItsBracketsIsJoinedOntoTheParametersLine`; then cleaner (12), spec checker (13), auditor on the repair (14), validator (15).
- Done: test implementer 11 (f99e942, b5e6ce3), cleaner 12 `clean` (1647c96), spec checker 13 `consistent` (8a847e1).
- Done: auditor 14 `pass` on 682d6d8 (handover 1721041). Audited SHA: 682d6d8.
- Next: validator (15), then publish.
