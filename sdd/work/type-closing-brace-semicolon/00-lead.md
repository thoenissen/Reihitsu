# Lead — type-closing-brace-semicolon

- Issue: thoenissen/Reihitsu#2064, `agent-filed` (its goals are proposals).
- Branch: `claude/issue-2064-type-closing-brace-semicolon`, created from `origin/main` at 92b97ee.
- Intake check: none. The issue asks for a new rule, so no repository script runs its input through the surface it names.
- Lane: behavior-change, because the issue asks for a new rule.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; none skipped. Issue manager when there are candidates.
- Maintainer clarifications: none. The one comment on the issue carries the agent footer and only concerns the milestone.
- Started by another session through `/squad`; `@parent` may be the coordinator that assigns rule IDs.

## Maintainer answers

Batch 1 (`01-spec-author.md`, questions 1 to 5): every question answered as recommended.

1. 1A — a new Clarity rule (provisional `RH3108`), warning, on by default, with the proposed title, message, and fix title, for the complete list of declarations in the question. This answers escalation 5.
2. 2A — the semicolon of an empty type is reported beside the RH5412-family diagnostic; the new fix removes only the semicolon.
3. 3A — a semicolon the formatter keeps for another build is not reported.
4. 4A — a comment or directive between brace and semicolon: reported, no code fix offered.
5. 5A — the fix leaves a following declaration on its line; this departs from the issue's goal that the fix equals whole-document formatting.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## Next step

Skeptic (`03-skeptic.md`), then output question batch 2, then the rule number from the coordinator.

Open for batch 2: a semicolon that starts its line with a declaration behind it (`}` / `; class B`, RH3108-006, second example). The lead does not read answers 1A, 4A, and 5A as deciding it: question 5 and its reason cover only a declaration that shared the brace's line.
