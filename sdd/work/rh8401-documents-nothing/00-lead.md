Role: lead
Commit: 09564af018befdc1513344b16982061559ff9290
Verdict: answered; roles running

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

First batch, all answered as recommended. The recorded sentence "RH8401 is unchanged" in `comment-that-documents-nothing.md` therefore only scoped that change.

1. RH8401 reports a `///` comment that documents nothing also when it holds XML, on its own line in a method body and behind code (`int b = 0; /// <c>x</c> behind code`). The code fix writes `//` and keeps the text, XML included. (Rejected: leave it unreported and close the issue.)
2. The same holds, with the code fix offered, where the comment looks like misplaced documentation: in front of a local function, behind an attribute list, and detached from the declaration's documentation by a remark. These three stand for every other position where the compiler reads no documentation, such as in front of an accessor, a parameter, or a namespace. Reason: one rule for every position, and no text is lost. (Rejected: report without a fix; do not report these positions.)
3. A `/** */` comment that documents nothing stays unreported, with or without XML: the rule is about single-line comments and slashes. (Rejected: report it and write `/* */`.)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | intake | What is left of the RH830x parts | Nothing; the run covers RH8401 only | They hold on `main` and are pinned by tests | No output changes | – |

## Follow-up candidates

None yet.

## Next step

Spec author done (059ce6d, `01-spec-author.md`). Next: the skeptic, then accept the change doc, then the test implementer.
