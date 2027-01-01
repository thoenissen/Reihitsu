# Lead record — exclusive-extension-blocks

- **Issue:** thoenissen/Reihitsu#2026, `agent-filed` (its goals are proposals).
- **Branch:** `claude/issue-2026-exclusive-extension-blocks`.
- **Lane:** behavior change — the issue asks for a new rule and names output questions.
- **Roles:** spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager when candidates are marked `issue`. None skipped.
- **Intake check:** none. No existing rule can be named for the reported input, so no script runs it; the spec author confirms today's output and the skeptic keeps the premise check.
- **Clarifications:** both comments on the issue carry the agent footer, so they are proposals, not the maintainer's words. The first one records a triage outcome: a new rule that reports every member next to an extension block (field, ordinary or classic extension method, nested type) with "A type that holds extension blocks holds only extension blocks", without a code fix; location and exemptions are open. It is put to the maintainer for confirmation with the first batch.
- **Started by:** another session (`@parent`), which is the address for rule numbers.

## State

- Draft PR: #2575.
- Last step: spec author handed over `shape question` (`01-spec-author.md`). First batch answered with a rule of the maintainer's own; the second batch confirms it (see *Maintainer answers*), and the run waits for the maintainer. Question 1 also confirms the new rule (escalation 5).
- Next: route the answers to the spec author for the full draft (fresh agent when its cache is cold and it is large), then the skeptic. Rule number from `@parent` after the second batch, before the test implementer.
- Audited SHA: none.

## Maintainer answers

**First batch — the maintainer stated a rule of their own instead of picking options.** Summary:

- Purpose: a type that is meant for extensions offers extensions and no ordinary logic; its public interface consists only of extensions.
- Private members are fine; public and internal ones are not.
- Nested types need not be reported, because other rules cover them.
- In general, what another rule reports is not reported a second time.

Not answered: question 3 (location), question 4 (partial types). Question 5's recommended title no longer fits, since private members may stand next to a block.

**Second batch — asked to confirm that rule before anything is built on it:** 6 the rule with its member table (a public field RH2005 reports is left out by the no-double-report answer), 7 classic extension methods that are not private, 8 a nested `static` class that is not private (no nested-type rule reports it, so the reason given for nested types does not hold for it), 3 and 4 again, 9 the title. _Open._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._
