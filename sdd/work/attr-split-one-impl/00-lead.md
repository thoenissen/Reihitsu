# Lead — attr-split-one-impl

- Issue: thoenissen/Reihitsu#1555 — `agent-filed` (goals are proposals). Labels: analyzer, formatter, maintenance. Milestone 1.8.0. No comments.
- Branch: `claude/loving-allen-lfwv52` (session-designated). Draft PR: thoenissen/Reihitsu#2168. Base at claim: `f487f27`.
- Slug: `attr-split-one-impl`.
- Lane: **bug-fix** (provisional). Reason: the issue asks to remove a duplicated implementation (the code fix's attribute-list split vs. the formatter's FMT-STRUCT-028 split) with production paths and no visible output change intended (SHARED-ATTR-017 output stays, formatter output unchanged), so no change doc; its `Lane:` line also says bug-fix.
- Roles: spec author only for a clarification; skeptic (premise check); test implementer (reproduction, then matrix); implementer; cleaner; spec checker; auditor; validator.

## Intake check

`scripts/apply-fix.sh` on `main` (`f487f27`) with the issue's two-pass input (`[A,` + line break + ` B]`):

- RH5514 on a method: `fixed (1 action(s), 1 iteration(s))`, output `[A]` / `[B]` at the list's indentation, LF and CRLF.
- RH5506 on a type: `fixed (1 action(s), 1 iteration(s))`, output `[A]` / `[B]`, LF and CRLF.

The reported two-pass defect does not show on the surface checked. Per `lead.md` section 3, the test implementer runs a reproduction-only pass first. The issue's main goal (one split implementation) is a structural goal independent of that evidence.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Not reproduced | Run spec checker and validator before or after asking escalation 4? | Ask first; run them once the answer decides which roles follow | If the maintainer chooses to continue, the remaining roles run anyway and a spec-checker/validator pass now would be repeated | Ordering of internal roles only | — |

## Follow-up candidates

(none yet)

## Worklist / next step

- Done: test implementer reproduction pass → `01-test-implementer.md`, verdict **not reproduced** (commit `1269dfd`; five characterization tests in the RH5514 analyzer and formatter test classes, all green).
- Per *Not reproduced*: PR link changed to `Refs #1555`; escalation 4 asked (request evidence / accept and close / continue with the structural goal anyway).
- Next: wait for the maintainer's answer. If the answer is to continue: restore `Closes #1555`, run skeptic → test implementer (matrix) → implementer → cleaner → spec checker → auditor → validator. Otherwise: spec checker and validator on the characterization tests, then publish.
