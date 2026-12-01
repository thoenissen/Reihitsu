# Lead — compound-assignment-argument-join

- Issue: thoenissen/Reihitsu#1652 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.7.0.
- Branch: `claude/determined-noether-9jidl9` (session-designated). Draft PR: thoenissen/Reihitsu#2055.
- Slug: `compound-assignment-argument-join`
- Lane: **tests** — the issue asks which layout an argument list gets once the wrap inside a compound-assignment argument is joined; no requirement decides it. A coordinator comment on the issue (agent text, not a maintainer clarification) reports that `main` already produces the issue's option A (`M(x += 1, y);`). If confirmed, the run specifies and pins existing behavior: spec + tests, no production change.
- Roles run: spec author, skeptic, test implementer, cleaner, spec checker, validator. Skipped: implementer and auditor (tests lane has none). Issue manager only if follow-up candidates exist.
- Maintainer clarifications: none (the only comment is agent text).

## Maintainer answers

- Escalation 10 (comment, directive, or disabled text in front of an assignment operator inside an argument): answered **A** — do not declare the shape unsupported; the formatter keeps the wrap and the list stays one argument per line, as on `main`. No follow-up.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Scope of the new requirement: assignment joins only, or every join inside a list element | Assignment joins only (FMT-BREAK-047) | Covers the issue; the general rule would put the member-access case in question and leave the tests lane | It states the output `main` already writes for the issue's case | 3506251 |
| 2 | skeptic | Ask the issue's own A/B output question? | Not asked; the run pins option A | `main` already writes A, under LF and CRLF, stable; nothing changes for a user; the goal of an agent-filed issue is a proposal | The output stays `main`'s; the PR states it in Review notes so the maintainer can overrule | — |
| 3 | skeptic | Skeptic's spec amendments 1–5 (owner wording in the FMT-BREAK-012 pointer, nested self-laid-out constructs, primary-constructor base list and FMT-BREAK-014 element access, refer instead of restate, directives/disabled text in the trivia bullet) | Accept all; route to the spec author after the escalation 10 answer | Wording that matches the code; a test derived from the current sentence would fail | Each states today's output | 22f2799 |
| 4 | spec author (03) | Element access in FMT-BREAK-047's scope; nested-construct limit stated by cause with collection and switch expressions as examples | Accepted | Matches the code; one statement of the rule | Today's outputs | 22f2799 |

## Follow-up candidates

- Member access split inside one argument (`M(e.⏎B, y)`, `M(e⏎.B, y)`) is joined but the list stays multi-line (`M(e.B,⏎  y)`); carries the output question as drafted in `01-spec-author.md` (recommended `M(e.B, y);`). Extended by `02-skeptic.md` follow-up 1 (`M(e⏎?.B, y)`, `M(x = e.⏎B, y)`, `M(x =⏎e⏎.B, y)`).
- Collection expression wrapped only inside an element gets one element per line while an array initializer is joined (`int[] a = [x⏎+= 1, y]` vs `new[] { x⏎+= 1, y }`); `02-skeptic.md` follow-up 2, carries its output question.
- Shared cause of both: a line-break rewriter decides a container's layout before a later rewriter of the same phase joins a wrap inside one of its elements.

- Filed by the issue manager (08): thoenissen/Reihitsu#2060 (member access), thoenissen/Reihitsu#2061 (collection expression).

## Worklist / next step

- Done: spec author (01, commit 3506251, FMT-BREAK-047 added, FMT-BREAK-012 pointer). Lane check tests: OK.
- Done: skeptic (02, commit 128a6c2): proceed, no output questions; names a declarable shape (comment/directive/disabled text in front of an assignment operator), recommends not declaring.
- Escalation 10 answered A.
- Done: spec author (03, commit 22f2799): amendments 1–5 applied, outputs today's.
- Done: test implementer (04, commit 4916589): 26 tests in `AssignmentInsideArgumentListTests`, all green on existing code; architecture 282/282. Lane check tests: confirmed.
- Done: cleaner (05, commit 965f595): clean, Release 0 warnings.
- Done: spec checker (06, commit 2622e47): consistent, no findings.
- Next: validator (07) and issue manager (08) in parallel; then note, delete sdd/work, trigger, publish.
