# Lead — unsup-type-name-trivia

- Issue: thoenissen/Reihitsu#2122 — "FMT-UNSUP: a comment between a declaration's type and its name is an unsupported shape". Labels: enhancement, formatter, cli, **agent-filed** (goals are proposals). Milestone 1.8.0.
- Branch: `claude/fervent-planck-7urr8j` (session-designated). Draft PR: #2278.
- Slug: `unsup-type-name-trivia`.
- Lane: **behavior change** — the issue requests a new FMT-UNSUP declaration: the precheck refuses and reports a new shape, which is a visible output change (formatter, CLI, code fixes withheld) and needs a change doc. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Intake check

Input of the issue (comment between `int` and `Q`, accessor list over several lines, initializer on the next line) run through `scripts/format.sh` on `main` (dc12bb4): the file is formatted (`public int // c⏎    Q { get; set; } = 5;`), not refused. The goal does not hold yet; the run goes on.

## Maintainer's relevant clarifications (summarized)

- In the run of PR #2121 (change doc `sdd/changes/2026-12/accessor-list-wrapped-declaration.md`, section "The RH5111 fix result keeps the one-line list; the comment's position is declared unsupported separately"), the maintainer answered that a comment between a declaration's type and its name (`public int // c⏎Q`) is not supported at that position, and chose to declare that shape unsupported in a separate change. This issue is that change: escalation 10 for the core shape is answered (declare it). That answer names a comment; whether a directive or disabled text at the same position is covered, and the neighbours the issue lists (a comment inside the type, a comment between `this` and `[`), are not decided by it.
- Triage comment on #2122 (agent footer, therefore agent text): milestone 1.8.0, own run.

## Maintainer answers

(none yet in this run)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Audited SHA

(none yet)

## Worklist / next step

- Next: spawn the spec author.
