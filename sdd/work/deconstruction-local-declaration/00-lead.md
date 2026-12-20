# Lead — deconstruction-local-declaration

- Issues: thoenissen/Reihitsu#1095 — `agent-filed` (goals are proposals). Milestone 1.9.0.
- Slug: `deconstruction-local-declaration`
- Branch: `claude/lucid-bohr-fns4ou` (designated by the session); draft PR #2378.
- Lane: **behavior change**. The issue asks for changed behavior of RH5029, RH5021, and the formatter's blank-line phase (FMT-BLANK-002), with a change doc first.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped.

## Intake check

Run on `main` at fbb4eb8 with the issue's input (`a++; var (b, c) = t; var d = b + c; M(d, t);` in a method):

- `scripts/format.sh`: inserts a blank line between `var (b, c) = t;` and `var d = b + c;`, and one between `var d = b + c;` and `M(d, t);`; none between `a++;` and `var (b, c) = t;`.
- `scripts/apply-fix.sh --diagnostics-only RH5029`: reports `var d` (line 7) only.
- `scripts/apply-fix.sh --diagnostics-only RH5021`: reports `M(d, t);` (line 8).

The goal does not hold yet — the run goes on. No accepted change doc contradicts it.

## Background (summarized)

The issue records a decision on Q1 of thoenissen/Reihitsu#1001 (an open-question issue from the RH5029/RH5021 spec work): reading B — a deconstruction declaration (`var (b, c) = t;`, `(int e, int f) = t;`) counts as a local declaration for RH5029, RH5021, and the formatter's blank-line rule, which share the predicate. With the input above, reading B means RH5029 reports `var (b, c)`, `var d` follows a declaration and is not reported, and the blank line separates `a++;` from the run of declarations. The issue also names "also observed" shapes from #1001: `var b = a; var (c, d) = t;` (today exempt from RH5021 as an assignment) and a statement such as `M(c + d, t);` directly after a deconstruction (today not reported by RH5021). It refers to thoenissen/Reihitsu#1087, where RH4117 owns every variable a deconstruction declares. The decision comment on #1001 carries the agent footer, so it is treated as part of the agent-filed proposal; the visible output changes still go to the maintainer as output questions before the test implementer.

## Maintainer answers

- Batch 1, Q1 (mixed deconstruction `(var h, f) = t;`): **B** — a deconstruction counts as a local declaration when its left side declares at least one variable; the mixed form counts too. Reason given: declarations are to be made to stand out, so the mixed form is separated as well.
- Batch 1, Q2 (discard-only left side `var (_, _) = t;`): **B** — it counts as a declaration because of its `var (…)` form; RH5029 and RH5021 report it and the formatter separates it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Do other expression statements that declare a local (`out var` argument, pattern variable such as `_ = o is int n;`) count as local declarations too? | No: write them as non-goals of RH5029 and RH5021; they stay expression statements | The issue and #1001 Q1 name only deconstructions; their output does not look wrong | Their output stays as on `main` | (spec draft) |

## Follow-up candidates

(none yet)

## State

- Last step: spec author `01-spec-author.md` handed over a shape question (mixed deconstruction `(var h, f) = t;`); asked as the first batch, with a neighbour on a discard-only left side.
- Answers received (1B, 2B). Next: continue the spec author for the full draft.
