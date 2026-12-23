# Lead — rh5108-parameter-list-kinds

- Issues: thoenissen/Reihitsu#1158 (`agent-filed`), thoenissen/Reihitsu#1843 (`agent-filed`)
- Branch: `claude/issues-1158-1843-rh5108-parameter-list-kinds`; PR: thoenissen/Reihitsu#2466 (draft claim)
- Lane: behavior change. Both issues ask RH5108 to report parameter lists it does not report today (new diagnostics, RH5108-001 changes), so each needs a change doc and production code. Both share one mechanism, the RH5108 analyzer.
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: none.

## Intake check

Run on `main` at dedcf313 with `scripts/apply-fix.sh --diagnostics-only RH5108` (LF and CRLF) and `scripts/format.sh`, first parameter on the line below `(`:

| List | RH5108 | Formatter |
|---|---|---|
| class and struct primary constructor | not reported | joined |
| `record struct` (reference) | reported | joined |
| anonymous method | not reported | joined |
| parenthesized lambda, one and two parameters | not reported | joined |
| `extension(...)` | not reported | joined |

- #1158: the goal does not hold yet; the run goes on.
- #1843: the goal does not hold yet; the run goes on. Its class and struct primary constructors are a part of #1158's scope.

## Clarifications

- #1158 cites a decision recorded on #1118 (question round 5c, Q1): the four list kinds are parameter lists, RH5108 reports them and its fix joins the first parameter. That comment carries the agent footer, so by `sdd/policy.md`, *Issue intake*, it is a proposal; the outputs are asked in the run's batch.
- The triage comments on #1843 and #1844 propose one run for both. The prompt does not name #1844 (RH5110), so it is not part of this run.

## Maintainer answers

First batch, answered 2026-12-23: the recommended option, A, for every question.

| Question | Number in `01-spec-author.md` | Answer |
|---|---|---|
| 1 - class and struct primary constructors | 1 | A: both are reported and fixed |
| 2 - parenthesized lambdas and anonymous methods | 2 | A: both are reported and fixed |
| 3 - extension blocks | 4 | A: reported and fixed |
| 4 - interfaces | 5 | A: reported and fixed |
| 5 - rule page | 6 | A: the new opening sentences and the longer list of kinds, without interfaces |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Must change doc entry 2 say that RH5201 or RH5203 can report code behind a list once the fix joined the list? | Yes, one sentence, written by the spec author together with the maintainer's answers | It completes the record | RH5108-003 decides the output unchanged | 85fc82a |
| 2 | Skeptic | Is the column of the code behind a lambda's list (item 3 of `01-spec-author.md`) an output question? | No, left out of the batch | RH5108-003, unchanged, gives exactly one output | Same | - |
| 3 | Skeptic | Does the analyzer check every `ParameterListSyntax`, or keep a list of owners? | Every `ParameterListSyntax` | RH5108-001 states that the parentheses decide; a list of owners can drift from it | Both give the same diagnostics for every owner (`02-skeptic.md`) | b0205dc |
| 4 | Implementer | Is the expected text of `VerifyFormatterFixesTheListOfALambdaAnAnonymousMethodAndAnExtensionBlock` wrong? | Yes; the test implementer corrects it | FMT-BLANK-022, FMT-SPACE-043, and FMT-STRUCT-004 decide the three differences against the test | Unchanged requirements demand the output; the formatter is not changed | open |
| 5 | Implementer | Is the diagnostic without a location, for an empty first parameter in code that does not compile, fixed in this run? | Yes, as an adjacent fix with a test: such a list is not reported | The defect is one condition in the handler this run changes, and the run spreads it to the new lists | SHARED-DIAG-007 forbids a diagnostic without a source location, and RH5108-002 allows no location but the first token of the first parameter, which an empty parameter does not have; so only "not reported" is left | open |

## Follow-up candidates

- `02-skeptic.md`: `ParameterListParentPolicy.IsClosingParenthesisCovered` names every owner and never returns `false` - `register` (cleanup).

## State

Resumed in a second session, with the role subagents available; `main` is still at dedcf313, so the intake check stands. The session designates another branch, but the maintainer's prompt names this one, so the run stays on it.

Last step: implementer (`05-implementer.md`, b0205dc; one test disputed). Next: test implementer, fresh, for decisions 4 and 5 (`06-test-implementer.md`); then the implementer, fresh, for decision 5 (`07-implementer.md`); then the cleaner (`08-cleaner.md`).
