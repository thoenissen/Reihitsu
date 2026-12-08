# Lead — blank-line-after-directives

- Issue: thoenissen/Reihitsu#1447 — `agent-filed` (goals are proposals).
- Slug: `blank-line-after-directives`
- Branch: `claude/great-turing-5xpt4z` (session-designated); draft PR thoenissen/Reihitsu#2165.
- Lane: **behavior change** — the issue asks for changed code-fix output (where the RH5002/RH5008 and other SHARED-STMT-004 fixes put the blank line when directives stand in the gap) and a new requirement in `sdd/specs/shared/statement-blank-lines.md`; a visible output change needs a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Intake check

Ran on `main` (f487f27) with `scripts/apply-fix.sh RH5002` over the issue's example and the variant from the issue comment (empty `#if X`/`#endif` group, then `// note`, then `if`), LF and CRLF: the fix inserts the blank line above `#if` in all four arms. The goal does not hold yet; the run goes on. No accepted change doc decides the directive placement for SHARED-STMT-004 (searched `sdd/changes` for the requirement and the placement).

## Clarifications (summarized)

- The only issue comment is agent text (Claude Code footer), not a maintainer clarification: it reports that the placement is owned by `BlankLineCodeFixUtilities.InsertBlankLineBefore(root, token, behindLeadingDirectives)`; statement base rules (RH5001–RH5019, RH5021, RH5029) pass `false` (blank line above the directive), RH3208 and RH5030 pass `true` (after the last directive, SHARED-AFTERBRACE-001). It proposes one placement for every caller and notes that this changes visible output for the base rules, so it needs the maintainer's answer.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | New requirement or a bullet in SHARED-STMT-004 | New requirement SHARED-STMT-006; SHARED-STMT-004 points to it; SHARED-AFTERBRACE-001 unchanged; no rule page change | Own reason; rule pages show no directive | Spec structure only; the outputs are asked as output questions | 1b7722f |

## Follow-up candidates

- RH5011 with a trailing comment on the `break` line and a directive directly below it: the fix puts the blank line directly in front of `#if X`; the formatter changes nothing (FMT-BLANK-006). Carries an open output question (A: not reported; B: blank line behind `#endif`). Source: `01-spec-author.md`.

## State

- Last step: spec author 01 (change doc Draft, SHARED-STMT-006, five visible output changes), 1b7722f.
- Next: skeptic (02); then output-question batch with the change doc's five visible output changes before the test implementer.
