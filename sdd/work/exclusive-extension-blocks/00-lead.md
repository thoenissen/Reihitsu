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
- Last step: spec author's full draft (`02-spec-author.md`, provisional number RH2112).
- Next: skeptic (`03-skeptic.md`). Then the batch before the tests: the spec author's open question on a nested `static` class with a `protected` form of accessibility, and what the skeptic adds.
- Audited SHA: none.

## Maintainer answers

**First batch — the maintainer stated a rule of their own instead of picking options.** Summary:

- Purpose: a type that is meant for extensions offers extensions and no ordinary logic; its public interface consists only of extensions.
- Private members are fine; public and internal ones are not.
- Nested types need not be reported, because other rules cover them.
- In general, what another rule reports is not reported a second time.

Not answered: question 3 (location), question 4 (partial types). Question 5's recommended title no longer fits, since private members may stand next to a block.

**Second batch — answered; the rule is confirmed.** In a class that holds at least one extension block:

- 6: confirmed, with one change: a `public` field is reported too, also one RH2005 reports, so that field gets both diagnostics. Reported: every `public` or `internal` constant, field (mutable or not), property, event, and ordinary method. Not reported: private members (also without a modifier), a static constructor, another extension block, and a nested type its own rule reports. A class without an extension block is never reported, also when it holds classic extension methods.
- 7A: a classic extension method is not reported, whatever its accessibility.
- 8A: a nested `static` class that is `public` or `internal` is reported, because no other rule reports it.
- 3A: one diagnostic per member declaration, on its name; a declaration with several names once, on the first.
- 4A: the class is judged over all its parts and files.
- 9A: title and message `Types with extension blocks should only expose extensions.`
- No code fix; Design category, warning, on by default (shown with the first batch, not objected to).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._
