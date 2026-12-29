# Run rh5204-line-starts

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1157 (`agent-filed`) |
| Branch | `claude/dazzling-dijkstra-wwpu75` (designated by the session) |
| Pull request | thoenissen/Reihitsu#2534 (draft) |
| Lane | behavior-change — RH5204 gains new diagnostics; the issue asks for a change doc |
| Roles | all of the lane; none skipped |
| Audited SHA | 831f5ec757ae0d95b0f54977c8c6cd80c0a322d5 |

## Intake check

`scripts/apply-fix.sh --diagnostics-only RH5204` on `main` (c2cfb76), LF and CRLF, on a class with every misindented line the issue and its comment name: only the two controls (`private int _control;`, `return;`) are reported. `int _a;`, `[Obsolete]`, `/// ` and `//` in front of a member that starts with a type, `int P { get; set; }`, `bool Value { get; }`, `M(1);`, and `var y = 1;` are not reported. The goal does not hold yet. The blocker thoenissen/Reihitsu#951 is closed as completed.

## Maintainer's clarifications

- thoenissen/Reihitsu#1124, question round 5c, Q1 (recorded there as the maintainer's decision of 2026-10-19): a line's indentation does not depend on its first token, so RH5204 reports misindented lines that start with a type, an identifier, an attribute list, or a `///` comment. A change doc comes first. P11 is in `sdd/README.md`.
- The comment on thoenissen/Reihitsu#1157 carries the agent footer: a proposal (a member that starts with a predefined type, and a comment line above it, as covering tests).

## Maintainer answers

Batch 1 (shape), answered 2026-12-29, all as recommended (option A):

1. Misindented using directives (also inside a namespace), extern aliases, `[assembly: ...]` and `[module: ...]` lists, and the comment lines above them are reported and fixed. The list is complete. A wrapped argument stays unreported.
2. The `while` of a `do` statement on its own line, and a comment line above it, are reported and fixed.
3. A misindented comment line at the end of the file is reported and fixed to the first column.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | After spec author and skeptic | Is change doc case 6 (a line that holds a string literal) an output question? | No, it is resolved and stays in the run | RH5204-001 and RH5204-004 as they stand on `main`, with SHARED-DIAG-003, give exactly one output for it; no test pins the skip (03) | An unchanged requirement demands the output; named in the PR and to the maintainer | (spec: d5b34da) |
| 2 | Skeptic finding 1 | RH5204-001 leaves out the attribute lists of a type | Amend RH5204-001 and the change doc | The maintainer's decision covers every attribute list | Decided by thoenissen/Reihitsu#1124 Q1 | |
| 3 | Skeptic finding 2 | The last sentence of RH5204-002 forbids two diagnostics `main` reports | Amend: the condition is the token behind the comment, not whether that token's line is judged | The sentence was not meant to change output | Keeps `main`'s output | |
| 4 | Skeptic, internal choice | How RH5204-001 states its boundary | By reference to FMT-INDENT-034 plus what that requirement does not hold; never as "every line that is not a continuation line" | One statement of the list instead of two that drift | Wording only | |
| 5 | Skeptic, internal choice | Raw string in case 6 | One sentence: later lines of the literal keep their columns | RH5204-006 already demands it | Wording only | |
| 6 | Skeptic, architecture finding | Analyzer and formatter each decide whether a token begins a line that block indentation places | Change the structure in this run: one shared predicate in `Reihitsu.Core`, used by both; the two differences (the `;` behind a type's closing brace, the file's attribute lists) stay with their users | The narrow fix would add a copy, and the decision serves common code. Under 100 lines, no new type, so no escalation 9 | The formatter's output must stay as it is | |
| 7 | Skeptic, internal choice | `GetStringLineIndices` loses its only outside caller | Make it private when that stays a few lines | No dead public surface | Internal | |
| 8 | Change doc | Accept it? | Yes, once the amendment is written | No output question is open | All visible changes are decided by the maintainer or an unchanged requirement | |
| 9 | Test implementer, cost | `main` already takes quadratic time for a statement that starts with a long wrapped chain; must this run make it linear? | Yes, the cost test stays as written | The run touches exactly this decision and would make the cost several times worse; FC-046 asks for it; 05 shows it can be met | Run time only, no output | |
| 10 | Implementer, scope | `TokenGapAnalysis.StartsLineAtLeadingTriviaIndex` was changed too, a shared helper with other consumers | Take it in as an adjacent fix, with a cost test | The new end-of-file check calls it per comment and would add a quadratic path; a few lines, same results | Run time only | 7da4a6b |
| 11 | Implementer, test gap | `BeginsPartAtScopeLevel` has no direct Core test | The test implementer checks it coverage first and adds what no test pins | New shared member of Core | Internal | |
| 12 | Auditor, hint 1 | Comments that each stand directly behind a `///` comment or a directive still take quadratic time | Not in this run; a sighting in the deferred register, `many-separate-comments-in-one-gap-cost.md` | Rare shape, on `main` too; it would add a special case to a helper the formatter runs | Run time only | |
| 13 | Validator | The three RH5204 cost tests are not in the `Cost` category, unlike every other test class of `Reihitsu.Analyzer.Test` that uses `AnalysisCostVerifier` | Move them to a cost test class of their own | `scripts/README.md`, *The cost tests*: a ratio needs an idle machine, and in parallel it can fail for no reason | Tests only | |
| 14 | After the audit | `main` gained RH5207 (1aeac34), which edits RH5204.md in lines this run edits | Merge; the spec author resolves the conflict keeping both sides; then cleaner, an audit of only what changed since 831f5ec, and the validator | The test move is compiled and re-runs both roles anyway | RH5207 reports lines RH5204 leaves out; neither side's output changes | |
| 15 | After the cost test move | Run the cleaner and the spec checker again? | No; `format.sh` changed nothing (14), the Release build is run by the lead, and the auditor reads the merge resolution and the moved tests | Three tests moved unchanged and a two-line spec conflict; both checks have a result already | Tests and spec wording | |

## Follow-up candidates

_None yet._

## State

Decisions 13 (14, 1e8e959) and 14 (13, 64a4056) are carried out; Release build green. Next: auditor on the changes since 831f5ec, validator, publish. Register work at publishing: a sighting (decision 12), and the stale RH5204 mention in `blank-lines-inside-interpolation-hole.md`.
