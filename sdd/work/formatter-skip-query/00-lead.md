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
- Q2: CLI, generated header + syntax error (CLI-007 vs CLI-008 conflict) — maintainer chose **A**: as today, reported `Skipped (syntax errors)` and counted in the file total (a clarification of existing behavior).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | #1816 says the shape of a new public formatter member is an owner decision | Decided by the lead, not escalated | No assembly is a public API (`maintainer.md`); code implementing the issue's own fix, a new type included, is not escalation 9 | The API is internal; the issues require unchanged CLI, trace, and Playground output | — |
| 3 | Skeptic | Playground not listed as a visible surface in `maintainer.md` | Treat it as visible: output question 1 goes to the maintainer | Its spec defines user-visible behavior and PLAY-009 decides this precedence explicitly | — | — |
| 4 | Skeptic | #1723 goal: bool query vs. a definition that yields the errors | Take the skeptic's change: the Playground's skip and its error list both come from the formatter's one definition | A bool leaves the `Severity == Error` copy in place | Output unchanged for every syntax-error input | — |
| 5 | Skeptic | #1816 goal "a test shows adding a reason reaches every caller" | Replace with per-caller tests for each reason and each pair of reasons | A test cannot add a reason | Tests only | — |
| 6 | Skeptic | Precheck in the query; file-name generated check; reason value vs. bool | Precheck stays out of the query; file-name check stays in the CLI; the query returns a reason value | Skeptic internal choices, checked against FMT-UNSUP-002 and FMT-PIPE-033 | No output differs | — |
| 7 | After Q1 | Answer A changes PLAY-009 (intended behavior) | Change doc required; widen lane bug-fix → behavior-change; spec author writes change doc + PLAY-009 amendment, then a fresh skeptic checks the spec diff | `sdd/README.md`, *When a change doc is required* | The one visible change is answered (Q1 = A) | — |
| 8 | Skeptic 2 | Non-goal wording (generated + syntax error shows PLAY-006) and change-doc wording ('names' → decides which message) | Accept both; route to spec author with the Q2 answer | Wording matches PLAY-006 and observed behavior | Wording only | — |
| 9 | Skeptic 2 | FMT-PIPE-033 sentence on CLI/Playground naming a carrier skip is loose for generated input | Take in as adjacent wording edit by the spec author | Same decision, same run, a few words | Wording only | — |
| 10 | Implementer | Public-surface architecture test rejects the new public `DocumentSkipReason` | Widen the test's allow-list to the enum; route to test implementer | The Playground needs the reason and has no InternalsVisibleTo; alternatives (three bools, InternalsVisibleTo, nesting) reintroduce the copy or bypass the guard; the enum is the issue's own fix (decision 1) | Internal API only | — |
| 11 | Audit 1 | Finding #1: three callers' switches treat an unknown future reason as 'format' | Repair round 1: implementer lists every reason explicitly and makes the default throw; test implementer adds a test pinning the `DocumentSkipReason` members that names the callers to update | Restores #1816's purpose (a new reason cannot silently miss a caller) | No output changes for any existing reason | — |
| 12 | Audit 1 | Change doc filed under 2026-12 while today is 2026-11-30 | Keep 2026-12 | The PR cannot merge before CI and review finish; month of merge is likelier December | Docs path only | — |
| 13 | Audit 1 | Hint: CLI-018 vs CLI-007 use of 'generated' | No change | Output unchanged; CLI-018 matches its literal text | Wording only | — |
| 2 | Start | GitHub MCP server unavailable in this session | Use `gh api` (REST) for PR and issue reads/writes | Only tool the harness provides | Tooling only | — |

## Follow-up candidates

- Under answer A: a note on thoenissen/Reihitsu#976 that its generated-input message also covers generated + carrier input (01-skeptic). Extend, not new.

## Audited SHA

- Audit 1: 1f67c78262e77683b4ef82a7497803e7681f2546 (base 2857c20) — findings.
- Audit 2 (repair 1 only): ae2e819143083d7a112ac689af1b0b9cffd2cf44 (base 2857c20) — pass, text cleanup (finding #2: BOM + summary period in DocumentSkipReasonMembersTests.cs).

## Worklist / next step

- Skeptic done (01-skeptic.md): #1816 output question 1; #1723 proceed with changed goal.
- Spec author done (02-spec-author.md, 4fcbfdd): change doc Draft, PLAY-009 changed, PLAY-006 clarified. Skeptic 2 done (03-skeptic.md): Q2 asked; wording fixes 8, 9. Q2 answered A. Next: spec author amendment (Q2 answer, decisions 8, 9, Status Accepted), then test implementer (inputs listed in 03-skeptic).
- Spec amendment done (04-spec-author.md, bbacaa1): Q2 in CLI-008, decisions 8 and 9, change doc Accepted. Next: test implementer.
- Test implementer done (05-test-implementer.md, 42ec84d): 4 Playground cases fail today (PLAY-009 change), 14 pass. Next: implementer.
- Implementer done (06-implementer.md, 14131b3): all 18 tests pass; architecture public-surface test disputed → decision 10. Next: test implementer for decision 10, then cleaner.
- Decision 10 done (07-test-implementer.md, 658ba93): architecture 281 pass. Next: cleaner.
- Cleaner done (08-cleaner.md, 02162d9): clean, 0 warnings. Next: spec checker.
- Spec checker done (09-spec-checker.md, 506e906): consistent. Branch contains origin/main. Next: auditor.
- Auditor done (10-auditor.md, d202741): finding #1. Repair round 1 of 3: implementer, then test implementer, cleaner, spec checker, auditor (repair only), validator.
- Repair 1 implementer done (11-implementer.md, b9dd9a3). Next: test implementer (enum pin test).
- Repair 1 test implementer done (12-test-implementer.md, 4316510). Next: cleaner.
- Repair 1 cleaner done (13-cleaner.md, 4274412): clean. Next: spec checker, then auditor on repair.
- Repair 1 spec checker done (14-spec-checker.md, de4c99c): consistent. Next: auditor on repair.
- Auditor on repair done (15-auditor.md, a56e408): pass, text cleanup → cleaner, proven with verify-text-only against ae2e819. Then validator.
- Text cleanup done (16-cleaner.md, 8e77efb): TEXT-ONLY PROOF PASS vs ae2e819, no further audit. Next: validator.
- Validator done (17-validator.md, e765f27): pass on 34036fb. Next: publish (issue manager for #976 note, note, delete sdd/work, trigger).
