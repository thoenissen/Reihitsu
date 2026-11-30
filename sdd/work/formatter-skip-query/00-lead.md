# Lead — formatter-skip-query

- Issues: thoenissen/Reihitsu#1816 (`agent-filed`), thoenissen/Reihitsu#1723 (`agent-filed`) — goals are proposals.
- Branch: `claude/ecstatic-darwin-kqz7sm` (session-designated). Draft PR: thoenissen/Reihitsu#2044.
- Slug: `formatter-skip-query`
- Lane: **behavior-change** (claimed bug-fix; widened after Q1, decision 7).
  - #1816: the ordered whole-document skip checks (syntax errors, generated source, hiding carrier) are stated in several callers, and one of them already drifted; a production-only consolidation with unchanged output, no change doc.
  - #1723: the Playground keeps a private copy of the formatter's syntax-error check; same mechanism (a formatter skip decision copied by a caller), production-only, unchanged output.
  - Both share the mechanism: one formatter query owns the whole-document skip decision.
- Roles run: skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. Spec author only for a clarification (bug-fix lane).
- Maintainer clarifications: none. The only issue comment (on #1816) carries the agent footer, so it is agent text: it plans both issues as one run and says the shape of the new formatter member is decided in this run.

## Maintainer answers

- Q1: Playground, generated input that also holds a hiding carrier — maintainer chose **A**: the output pane shows the input unchanged with no message box, as for any generated input (same reason as CLI and trace).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | #1816 says the shape of a new public formatter member is an owner decision | Decided by the lead, not escalated | No assembly is a public API (`maintainer.md`); code implementing the issue's own fix, a new type included, is not escalation 9 | The API is internal; the issues require unchanged CLI, trace, and Playground output | — |
| 3 | Skeptic | Playground not listed as a visible surface in `maintainer.md` | Treat it as visible: output question 1 goes to the maintainer | Its spec defines user-visible behavior and PLAY-009 decides this precedence explicitly | — | — |
| 4 | Skeptic | #1723 goal: bool query vs. a definition that yields the errors | Take the skeptic's change: the Playground's skip and its error list both come from the formatter's one definition | A bool leaves the `Severity == Error` copy in place | Output unchanged for every syntax-error input | — |
| 5 | Skeptic | #1816 goal "a test shows adding a reason reaches every caller" | Replace with per-caller tests for each reason and each pair of reasons | A test cannot add a reason | Tests only | — |
| 6 | Skeptic | Precheck in the query; file-name generated check; reason value vs. bool | Precheck stays out of the query; file-name check stays in the CLI; the query returns a reason value | Skeptic internal choices, checked against FMT-UNSUP-002 and FMT-PIPE-033 | No output differs | — |
| 7 | After Q1 | Answer A changes PLAY-009 (intended behavior) | Change doc required; widen lane bug-fix → behavior-change; spec author writes change doc + PLAY-009 amendment, then a fresh skeptic checks the spec diff | `sdd/README.md`, *When a change doc is required* | The one visible change is answered (Q1 = A) | — |
| 2 | Start | GitHub MCP server unavailable in this session | Use `gh api` (REST) for PR and issue reads/writes | Only tool the harness provides | Tooling only | — |

## Follow-up candidates

- Under answer A: a note on thoenissen/Reihitsu#976 that its generated-input message also covers generated + carrier input (01-skeptic). Extend, not new.

## Audited SHA

(none yet)

## Worklist / next step

- Skeptic done (01-skeptic.md): #1816 output question 1; #1723 proceed with changed goal.
- Spec author done (02-spec-author.md, 4fcbfdd): change doc Draft, PLAY-009 changed, PLAY-006 clarified. Next: fresh skeptic on spec diff, then test implementer.
