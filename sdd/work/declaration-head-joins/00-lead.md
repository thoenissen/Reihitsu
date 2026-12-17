# Lead — declaration-head-joins

- Issues: thoenissen/Reihitsu#2117, thoenissen/Reihitsu#2118 — both `agent-filed` (goals are proposals; the visible output is still the maintainer's)
- Slug: `declaration-head-joins`
- Branch: `claude/loving-archimedes-44ivgq` (session-designated)
- Draft PR: thoenissen/Reihitsu#2319
- Lane: `behavior-change` for both. Each asks for a new formatter join (a visible output change no current requirement demands), which needs a change doc. The issues share one mechanism (joining a line break inside a declaration head / in front of a designation, like FMT-BREAK-056 and FMT-BREAK-057), so one run.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager only if follow-ups marked `issue`.

## Intake check (`scripts/format.sh` on `main` at e9b2395)

Fixtures: `intake-2117-a.cs.txt` (the issue's input), `intake-2117-b.cs.txt` (the other type keywords and a `ref` return type), `intake-2118.cs.txt` (recursive and list pattern).

- #2117: the goal does not hold. `namespace⏎N`, `class⏎C`, `struct⏎S`, `interface⏎I`, `enum⏎E`, `record⏎R1`, `record class⏎R2`, `record struct⏎R3`, `using⏎var w`, `ref⏎int q`, `ref⏎int M()` all keep the break with a continuation indent.
- #2118: the goal does not hold. `o is { }⏎r` and `o is []⏎l` keep the break with a continuation indent.

## Maintainer clarifications

Both issues carry one comment under the maintainer's account with the agent footer — agent text, not a clarification: it places the two issues in milestone 1.8.0 as one run and says the run asks the output question.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- Next: spawn the spec author.
