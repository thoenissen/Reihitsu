# Lead — attribute-list-in-front

- **Issue:** thoenissen/Reihitsu#2542, `agent-filed` (its goals are proposals). Milestone 1.12.0.
- **Branch / PR:** `claude/festive-mayer-vjhw5x`, draft PR 2549.
- **Lane:** behavior-change — the issue asks for new diagnostics and names an open output question.
- **Roles run:** spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. **Skipped:** none.
- **Clarifications:** the issue's one comment is agent text (scheduling: goes before #2543, whose rules judge this fix's output). No maintainer clarification.

## Intake check

The goal does not hold yet. The issue's two inputs, run on `b670827` with `scripts/apply-fix.sh`: RH5505 and RH5517 report `no-diagnostic` under LF and CRLF. `scripts/format.sh` splits both inputs as the issue shows.

Context: `sdd/changes/2026-12/header-element-diagnostics.md` holds the maintainer's answers for the same question on RH5501 and RH5503 (its *Decisions*).

## Maintainer answers

First batch, asked in the form of 01-spec-author.md, *Output questions*. The maintainer took the recommended option for each:

1. **1A** — a list behind the element in front of it (directive, file-scoped namespace head, type, member, accessor, enum member with its comma) is reported, and the fix breaks the line on both sides where both share it.
2. **2A** — the first list behind an opening brace (type, enum, extension block, accessor list, block) is reported, and the fix moves it off the brace's line. The one-line auto-property stays unreported.
3. **3A** — the list of a local function behind a statement and behind a `case` label is reported, next to RH5103 where that reports too.

The message also named, without a question, the cases 01-spec-author.md lists as settled and the withheld fix inside an initializer (decision 2); the maintainer raised no objection.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | How is the requirement stated? | By its cause: the first list of a declaration whose `[` stands on the line of the token in front of it, with the exclusions the answers give | A list of token kinds would miss members | Spec wording; the answers fix the outputs | |
| 2 | spec author | Fix for a list inside an initializer (SHARED-ATTR-009) whose line has to break in front | Withheld | No column is known there; computing it is the machinery `sdd/policy.md` rules out | Rare input class, withheld by *Code-fix coverage*; name it under the PR's review notes | |

## Follow-up candidates

- `squad/deferred/rh5517-attributed-enum-member-behind-another.md`: its *Output today* becomes stale with this change (02-spec-author.md) — `register`; the lead updates the entry in the note's commit.

## For the PR review notes

- Fix withheld inside an initializer for a list behind code on its line (decision 2).
- Fix lost for a list that spans lines, shares the line of its `[` with a comment, and has its declaration behind it (02-spec-author.md).

## State

Last step finished: spec author, full draft (02-spec-author.md); its two output questions wait for the second batch. Running: skeptic (03-skeptic.md). Next: any amendment, then the second batch, then the test implementer.
