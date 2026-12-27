Role: lead
Commit: 09564af018befdc1513344b16982061559ff9290
Verdict: waiting for the maintainer (escalation 4 and output questions, first batch)

Run: thoenissen/Reihitsu#1341 (`agent-filed`), slug `rh8401-documents-nothing`, branch `claude/compassionate-bohr-1lun3v`, draft PR thoenissen/Reihitsu#2509.

## Intake check

Run with `scripts/apply-fix.sh --diagnostics-only` on `main` (09564af), LF and CRLF.

- RH8301 to RH8305, RH8307, RH8308: every input of the issue is already not reported. Pinned by the tests tagged RH8301-002, RH8302-002, RH8303-002, RH8304-002, RH8305-002, RH8307-002, RH8308-002; done by thoenissen/Reihitsu#2486.
- RH8309: not reported, pinned by RH8309-008; done by thoenissen/Reihitsu#2457.
- `VerifyDocumentationAfterSwitchLabelProducesDiagnostic` no longer exists under that name.
- RH8401: the goal does not hold. A `///` comment with XML that documents nothing is not reported in any position (method body, behind code, in front of a local function, behind an attribute list, detached by a remark, end of a type).
- The RH8401 goal conflicts with `sdd/changes/2026-12/comment-that-documents-nothing.md`, answer 3: "RH8401 is unchanged." It is unclear whether that decided the rule or only scoped that change; the recorded question was about the formatter's text layout.

## Lane

Claimed: behavior-change (production paths of RH8401 with a change doc). Roles: all of the lane. No role has run yet.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | intake | What is left of the RH830x parts | Nothing; the run covers RH8401 only | They hold on `main` and are pinned by tests | No output changes | – |

## Follow-up candidates

None yet.

## Next step

After the answers: spec author (change doc and spec for RH8401), or close the run when the maintainer closes the issue.
