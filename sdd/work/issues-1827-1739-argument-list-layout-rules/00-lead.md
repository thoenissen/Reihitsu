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

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | One rule or two | Two rules | Each issue names its own construct, and each can be turned off alone | Structure of the question only; whether each rule exists is asked (1, 4) | – |
| 2 | Spec author | One change doc or two | One | The rules share the cause and most answers | Internal | – |

## Follow-up candidates

None yet.

## Open output questions (next batch)

- 8 of `02-spec-author.md`: RH5124 fix for an object creation in front of a wrapped chain.

## Numbers

Draft uses RH5124 (#1827), RH5125 (#1739), FMT-BREAK-107. To request from the coordinator once the questions before the tests are answered.

## State

Done: 01, 02 spec author (65b508d; change doc Draft). Next: skeptic (`03-skeptic.md`), then the next batch to the maintainer, the numbers, and the test implementer.
