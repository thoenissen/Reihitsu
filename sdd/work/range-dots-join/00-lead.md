# Lead — range-dots-join

- Issue: thoenissen/Reihitsu#2360 — Formatter: line-break join glues two `..` tokens into `....`. Labels `bug`, `formatter`, `agent-filed` (goals are proposals). No comments.
- Branch: `claude/exciting-heisenberg-9g2ux1` (session-designated). Draft PR: #2374.
- Slug: `range-dots-join`.
- Intake check: `scripts/format.sh` on the issue's input (temporary directory) on `main` fbb4eb8 writes `var q = a[1....2];` and `var r = a[....];` — the goal does not hold yet; the run goes on.
- Lane: **bug fix** — a reported observed-versus-expected difference in formatter output.
- Roles: skeptic (premise and reachability), test implementer (reproduction), implementer, cleaner, spec checker, auditor, validator. Spec author skipped unless a clarification is needed.
- Timing log: `SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/range-dots-join/timing.log`.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Take the RH3002 code-fix case (`[..(..5)]` → `[....5]`, same shared predicate) into the run? | Yes, as an adjacent fix with tests | Same cause and component (`TokenSeparationUtilities`); the shared-predicate fix corrects it anyway | Brings the fix back to SHARED-FIX-003 / RH3002-008; output `[.. ..5]` follows from the unchanged separator rule once the cause is stated | |
| 2 | skeptic | Issue's expected `a[1 .. ..2]` and "or leave the line break" | Adjust to `a[1.. ..2]`, `a[.. ..]`; drop the line-break alternative | FMT-BREAK-015/031 and FMT-SPACE-040 examples decide the output; issue is `agent-filed` and said "for example" | Unchanged requirements decide every output | |
| 3 | skeptic | Spec clarification: add "the lexer reports an error for the pair written together" with the `..` `..` example to FMT-BREAK-031 and RH3002-008 | Route to spec author as a clarification (bug-fix lane), no change doc | The requirements' outcome lists do not literally cover `....`; the intent (output parses) is unchanged | Clarification of an existing requirement's intent, no new output | |
| 4 | skeptic | `TriviaFreeMinifier.IsLexedApart` same flaw — adjacent fix? | Follow-up issue, not taken in | Tooling path next to production without a change doc is no lane; tooling follow-ups are not filtered | Tooling, not a visible surface | |
| 5 | skeptic | `RangeOperatorSpacingRule.TouchesWithADot` private copy | Cleanup → deferred register | `findings.md`, *Cleanups are not follow-up issues*; correct today | Nothing changes | |
| 6 | test implementer | Three formatter tests pin today's kept line break when a comment or directive sits between the two `..` | Keep them as characterization tests; no output question | Output is unchanged from `main` and does not look wrong; the join refuses trivia in the gap | No output changes |  b9bcf5e |
| 7 | implementer | Spec statements (FMT-BREAK-031, RH3002-008, FMT-SPACE-040) and a new core test message name a lexer error, but Roslyn reports it from the parser | Route wording correction to spec author and test implementer (message text only) | Statement must name the real cause | Wording of spec and a test message; no output changes | ad45dc7, 203cb7d |
| 8 | auditor | Audit finding #1 (stale "lexer decides" doc comments in `TokenSeparationUtilities`) and hint on `CreateReplacement` summary | Route both doc-comment fixes to the cleaner; prove with `verify-text-only.sh` against audited SHA cae54cf | Comment-only findings after a passing audit (lead.md section 7) | Doc comments only | f2c58f3 |
| 9 | auditor | Rename `WouldMergeIntoOneToken` (hint) | No rename in this run | Compiled change for naming only; would need a re-audit; the summary states the full decision | Internal name | |

## Follow-up candidates

- `TriviaFreeMinifier.IsLexedApart` treats `..` + `..` as lexed apart (01-skeptic.md, #1) — **issue** (tooling follow-ups are not filtered).
- `RangeOperatorSpacingRule.TouchesWithADot` restates the shared merge decision (01-skeptic.md, #2) — **register** (cleanup).

## Worklist

- Skeptic: proceed (01-skeptic.md, d3c8bfb). No output questions.
- Spec author: spec written (02-spec-author.md, ad7fd2e): FMT-BREAK-031, RH3002-008 clarified; FMT-SPACE-040 wording aligned. No output questions.
- Test implementer: reproduced (03-test-implementer.md, b9bcf5e); 17 tests fail on a07da82 as expected.
- Implementer: tests pass (04-implementer.md, 5e1d984).
- Wording correction (row 7): spec ad45dc7, tests 203cb7d.
- Cleaner: clean (05-cleaner.md, ceb2bd4); Release build 0 warnings.
- Spec checker: consistent (06-spec-checker.md, 9d0ad69).
- Before auditor: no open output questions; full audit (production change).
- Auditor: pass, text cleanup (07-auditor.md, fc0f0d9). Audited SHA: cae54cf.
- Cleaner: doc comments fixed (08-cleaner.md, f2c58f3); text-only proof vs cae54cf PASS.
- Validator: pass (09-validator.md, 1595c92).
- Next: issue manager (TriviaFreeMinifier follow-up), note, register, publish.
