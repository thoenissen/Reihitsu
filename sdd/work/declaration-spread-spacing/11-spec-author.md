Role: spec author
Commit: ab9c7cd8
Verdict: change doc written

Finding 1 of `10-auditor.md`, settled by the maintainer's answer 6 in `00-lead.md`.

## thoenissen/Reihitsu#2357

### Changed requirements

_None._ FMT-SPACE-043 needs no correction: it states the interface's output and carries no attribution to the answer on structs and unions. It says that the maintainer chose the tight form for all the lists, which answer 6 makes true for the interface.

Change doc `sdd/changes/2026-12/opening-bracket-spacing.md`:

- `Visible output changes`: new section for an interface's parameter list; it was missing.
- `Decisions`, *An interface's parameter list*: names the maintainer's own answer.
- `Alternatives considered`: the rejected option of question 4 added.

### Examples for the tests

_None new._ The existing row for an interface stands.

### Examples checked

- Change doc, interface example: `scripts/format.sh` on this branch gives the "after", and a second run changes nothing; on `origin/main` it keeps the gap. `scripts/compile-fixture.sh`: CS9122 only, so parsed only.

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2358

Nothing to do: the audit has no finding on it.

## Whole run

- `scripts/verify-text-only.sh --base d599b88537730eb990a18f0607040f497c524965 --head worktree`: `TEXT-ONLY PROOF: PASS — base=d599b885 head=worktree — 5 changed file(s) (5 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`
