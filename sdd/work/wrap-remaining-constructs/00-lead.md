# Lead — wrap-remaining-constructs

- Issues: thoenissen/Reihitsu#2229 (`agent-filed`), thoenissen/Reihitsu#2230 (`agent-filed`)
- Branch: `claude/admiring-einstein-v82ogk` (designated by the session); PR: thoenissen/Reihitsu#2431 (draft)
- Slug: `wrap-remaining-constructs`
- Lane: **behavior-change** for both. Both ask for new formatter output (new break points of the wrap by width). They share the mechanism: the wrap engine and FMT-BREAK-086.
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates. Skipped: none.
- Intake check: with `--max-line-length 80`, a long `&&` condition, a long `? :`, and a long collection expression are all unchanged on `main`. Neither goal holds yet.

## Facts for every role

- `AGENTS.md` (*Workflow expectations*) states that the change that wraps operators, patterns, and collections by width also ends the `--max-line-length 2147483647` rule, removes the option there, in `CONTRIBUTING.md`, and in `scripts/README.md`, and rewrites this repository's own files once. This run is that change.
- The accepted change doc of the wrap engine is `sdd/changes/2026-12/wrap-by-width.md`; its `Decisions` hold the maintainer's earlier answers.

## Maintainer answers

- Both issues' "Decided output" sections record the maintainer's 1.9.0 question round (questions 3 and 4, answer A): only a line over the limit wraps; outermost construct first and fully; existing columns; the operator leads its line; authored wraps and authored blank lines between collection elements that fit are kept; enum members are not part of this.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

- Next: spec author.
