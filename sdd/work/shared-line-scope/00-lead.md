# Lead — shared-line-scope

- Issues: thoenissen/Reihitsu#1773, thoenissen/Reihitsu#1443 (both `agent-filed`: their goals are proposals)
- Slug: `shared-line-scope`
- Branch: `claude/blissful-lovelace-jw6cbr` (session-designated); draft PR thoenissen/Reihitsu#2317
- Base: `origin/main` e9b2395
- Lane: behavior-change

## Issues and intake check

### thoenissen/Reihitsu#1773 — SHARED-FIX-007 shared line for gap-only fixes

Asks which reading of SHARED-FIX-007 (*Shared line*) holds for a fix that only changes a gap or token inside a member (RH6023, RH6024, RH5111 field declarator/enum member, RH5113, ...): keep the shared line (A, issue's recommendation) or separate the changed member (B). Done when: the answer is written into SHARED-FIX-007 naming which fixes it applies to, and each affected fix has a test for a member sharing its line, LF and CRLF. Carries an output question.

Intake (`scripts/apply-fix.sh`, main e9b2395):
- RH6024 on `int _a = 1+2; int _b;` → `int _a = 1 + 2; int _b;` (shared line kept), LF and CRLF.
- RH5111 on `private int _a; private int _b =⏎        1;` → `private int _a; private int _b = 1;` (shared line kept).
Result: the requirement text does not decide it yet (goal does not hold); the run goes on.

### thoenissen/Reihitsu#1443 — RH5417 fix moves the type's `}` off the edited line

Asks that when the RH5417 fix edits a line the containing type's closing brace shares, that brace goes to its own line at the type's column; SHARED-FIX-007's shared-line bullet extended to a closing brace (change doc); RH5417 spec states the case.

Intake (`scripts/apply-fix.sh RH5417`, main e9b2395): `    void M() { } }` → `    void M()⏎    {⏎    } }`, LF and CRLF. Goal does not hold; the run goes on.

## Lane

behavior-change for both: each asks for changed behavior of SHARED-FIX-007 (*Shared line*) with a change doc. Shared mechanism: the shared-line condition of SHARED-FIX-007, which decides what a fix does with code sharing the edited member's line. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if candidates are marked `issue`. None skipped.

## Maintainer clarifications

None (no comments on either issue).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author (01) | Shape question 1 (01-spec-author.md): which fixes the shared-line rule of SHARED-FIX-007 applies to | Option **A**: only fixes that lay out the whole member separate (the complete list of `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` callers in 01); spacing fixes (RH6023, RH6024), renames/token rewrites (RH4106), and RH5111 on a field declarator or an enum member, and every other fix not on the list, keep the shared line | Role's recommendation; follows the recorded round-9 item 10 decision (thoenissen/Reihitsu#1363 Q2, tracked in thoenissen/Reihitsu#1394) and SHARED-FIX-006 | Rare shape: no corpus hit (src/, Scruffy), no damage (01); A also changes no output on main | — |
| 2 | spec author (01) | thoenissen/Reihitsu#1443: closing brace of the list that holds the changed member, sharing the edited line | The brace goes to its own line exactly where a member behind it would, under every SHARED-FIX-007 (*Shared line*) condition, only for the fixes decision 1 puts under the rule; applies to the `}` of a type, a namespace, or an extension block; not where the chain starts on a line that does not begin with a member; comment in the gap as *A comment in the gap* | Recorded round-9 item 11 decision (thoenissen/Reihitsu#1363 Q3, option a, recorded on thoenissen/Reihitsu#1393); spec author's reading of its pattern | Rare shape: no corpus hit, no damage (01); also the pattern of item 11 | — |
| 3 | spec author (01) | Rare shapes: several `}` in a row behind the member; `} int _x; }` behind a nested type; the brace's column | As recommended in 01: each `}` to its own line as formatting the document gives; move only the nested type's own `}` case as 01 recommends; column = whitespace at the start of the line where the list's opening brace stands | Role's recommendation | Rare shapes: no corpus hit, no damage | — |
| 4 | spec author (01) | One change doc or two | One change doc for both issues (shared cause); #1773's part is a clarification, the change doc lists #1443's visible change | Shared cause (several-issues.md) | Internal | — |

## Follow-up candidates

(none yet)

## Worklist / next step

- Spec author 01: shape question; decided as rows 1-3 (no maintainer stop: all rare shapes).
- Next: fresh spec author for the full draft (02), then skeptic.
- PR Review notes must list rows 1-3 as Before/After (rare-shape decisions).
