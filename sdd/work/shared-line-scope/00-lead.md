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

## Follow-up candidates

(none yet)

## Worklist / next step

- Next: spawn the spec author.
