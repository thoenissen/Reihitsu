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
- Rule number: **RH2112**, assigned by the coordinator. No other run holds a lower `RH21##` number, and there is no merge to wait for. Tell the coordinator if the run does not use it.
- Last step: full audit passed without findings (`09-auditor.md`).
- Next: validator (`10-validator.md`), then publishing (`squad/lead.md`, section 8).
- Audited SHA: 155b0b5c025f477a8032d92c86f4b80f63e2e5be, against `main` 92b97eed6b798a8169edbc5a6ce30ce204c9a88e.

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
| 1 | Skeptic | Is a nested `static` class that is `protected internal`, `protected`, or `private protected` reported? | Only `protected internal` is reported | The answered pattern of question 6: the class's public interface consists only of extensions, and members other code cannot use are fine. Code outside the class can use a `protected internal` class (checked) and cannot use the other two (CS0122) | The maintainer's stated reason gives exactly this output for each of the three; the PR lists it under `Review notes` so the maintainer can overrule it | a6f585c |
| 2 | Spec author | An extension block in a generated part, a nested type whose own rule is turned off, and one report per part of a nested `partial` `static` class | As drafted | Answers 4A, the nested-type answer, and 3A with SHARED-NESTED-002 | Recorded answers and unchanged requirements give each output | 37f44f5 |
| 3 | Skeptic | Accept the change doc and the skeptic's wording findings | Accepted; routed to the spec author | The findings change no diagnostic and state the boundaries by their cause | No output changes | a6f585c |
| 4 | Auditor | Two non-blocking hints: a missing comment on nested types, and `[GeneratedCode]` on one part of a partial method | No change for either | The spec states the nested-type reason; the second is the analyzer driver's behavior for every rule and SHARED-DIAG-001 covers it | An unchanged requirement gives the output | – |

## Follow-up candidates

- RH2004 holds a private copy of the shared `GetDiagnosticLocation` (`06-implementer.md`) — `register`, a cleanup that predates the run.
