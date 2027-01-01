# Lead — run state

- Slug: `issues-1827-1739-argument-list-layout-rules`; branch `claude/issues-1827-1739-argument-list-layout-rules`; draft PR thoenissen/Reihitsu#2579
- Issues, in the prompt's order: thoenissen/Reihitsu#1827 (`agent-filed`), thoenissen/Reihitsu#1739 (`agent-filed`)
- Lane: behavior change. Each issue asks for a new analyzer rule, so each has that lane on its own. They share a mechanism: a separator token of an argument list that starts a line below the code in front of it.
- Roles run: all of the lane. Skipped: none.
- Base: `origin/main` at 80f77a3

## Intake check

Neither rule exists, so no script runs the requested diagnostic. What ran on `main`:

- `scripts/format.sh` joins `M⏎(4, 5)` and `new List<int>⏎(4)`, and moves the comma of `M(1⏎, 2)` and of an attribute argument list behind the previous argument.
- `scripts/apply-fix.sh --diagnostics-only` with RH5105, RH5107, RH5115, RH5118, and RH5101 printed no diagnostic for the same shapes.

Both goals do not hold yet; the run goes on.

## Maintainer's clarifications

None by the maintainer personally: every comment on both issues carries the agent footer, so it is a proposal. Two record a triage: thoenissen/Reihitsu#1739 "a separate analyzer rule will be added", thoenissen/Reihitsu#1827 "whether the rule is wanted, and its ID, name, and span, are decided in that run".

## Maintainer answers

Batch 1 (shape questions 1 to 7 of `01-spec-author.md`, same numbers and option labels):

- 1A, 3A, 4A, 5A, 6A, 7A.
- 2: option B of the follow-up question (a new option; it replaces the B of the handover): the `(` behind a comment or a directive is reported without a fix for every construct of 1A, the attribute included, although the formatter keeps the attribute's `(` there. Reason given to and accepted by the maintainer: to a user it is the same mistake; RH5111 is the precedent for an exception from SHARED-DIAG-010. Without a comment or directive the attribute is reported and fixed like the others (1A).

Checked with `scripts/format.sh` for the follow-up: the formatter refuses `new B // c⏎(4)` and `: base // c⏎(4)`, joins `[Obsolete⏎("old")]`, and keeps the `(` of `[Obsolete // old⏎("old")]` on its own line.

Batch 2 (questions 8 and 10), answered "as recommended":

- 8A, with the boundary and the initializer shown in `03-skeptic.md`.
- 10A: declared in this work. 2B stands: RH5124 still reports such a `(` on a later line without a fix.
- Shown to the maintainer for information, without an objection: decision 3 (a comment that spans lines), and a lambda whose brace keeps its offset when the RH5125 fix moves it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | One rule or two | Two rules | Each issue names its own construct, and each can be turned off alone | Structure of the question only; whether each rule exists is asked (1, 4) | – |
| 2 | Spec author | One change doc or two | One | The rules share the cause and most answers | Internal | – |
| 3 | Skeptic | Question 9: is a `(` or a comma behind a comment that spans lines reported | As its option A: only when the comment itself starts on a later line than the code in front of it; no fix | The unchanged SHARED-COMMENT-012 gives exactly this output, and RH5305-002 applies it to a comma; the draft contradicted it. Told to the maintainer in batch 2 | An unchanged requirement demands it | – |
| 4 | Skeptic | Amendments to RH5125-004, RH5125-005, RH5124-004, FMT-BREAK-107, FMT-BREAK-015 | Take all five as `03-skeptic.md` states them | Each was shown by a run or by the text | FMT-BREAK-099, FMT-BREAK-100 and answer 6A decide the outputs | – |
| 5 | Skeptic | RH5107-003 says "never a single line" | Adjacent fix in this run | One sentence, same mistake as RH5125-004, in the counterpart rule | Spec text only | – |
| 6 | Skeptic | Who moves the later lines of an argument | The formatter's layout-only mode stays the one owner; the handover's sentence is no requirement on the fix | No second owner | Same output | – |
| 7 | Skeptic | `FindChainNodeWithLinks` and `GapsContainCommentOrDirective` would be needed by the new fixes | Reuse or move them to a shared place; no copies | One owner per decision | Internal | – |
| 8 | Spec author | Accept the change doc | Accepted | Skeptic's amendments and all answers are in | Batches 1 and 2 cover its visible outputs | ae7cc59 |
| 9 | Implementer | Shared helpers with other consumers changed (base of the RH5115 and RH5116 fixes, `AttachedPartGapUtilities.IsAttachedPartGap`, the RH5118 gap check) | In scope | One owner per decision (decision 7); the predicate carries answer 10A | The other consumers' tests pass unchanged; the refusal is answer 10A | 419817d |
| 10 | Repair round 2 | Run the spec checker and the auditor on the repair one after the other or at once | At once | The repair is test names, one moved test helper, and a wrapped comment; neither check depends on the other | Process only | – |
| 11 | Validator | Run the default test set in parts at the same time | Yes, two lanes by project over one Release build | The maintainer asked in this session to split slow commands and run the parts at once; no test is left out | Process only | – |

## Follow-up candidates

- `register`: RH5115 and RH5116 report a token behind a comment that spans lines (`x /* o⏎ne */ [0]`), against SHARED-COMMENT-012 (`03-skeptic.md`). Damages no user code; no corpus hit in `src/`, Scruffy not checked.
- `register` (cleanup): a test of the RH5115 class and one of `CodeFixInteractionTests` build inline what the shared `VerifyIsCleanAsync<TOther>` of `AnalyzerTestsBase<TAnalyzer>` now does (`12-test-implementer.md`).

## Open output questions

None.

## Numbers

Assigned by the coordinator, as the draft has them: RH5124 (#1827), RH5125 (#1739), FMT-BREAK-107. No other run is open, so none holds a lower number and no merge is waited for. An unused number is reported back to the coordinator.

## State

Done: 01 to 15. Audited SHA: db8a6b1291d078bcabc6e39c70aa24490c323107 (audit of the repair: pass; full audit of 7fd761d). Spec check of the repair: consistent. No open question, no follow-up marked `issue`, so no issue manager. Next: validator (`16-validator.md`), then publish (`squad/lead.md`, section 8).
