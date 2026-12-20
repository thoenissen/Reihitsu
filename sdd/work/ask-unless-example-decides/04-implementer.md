Role: implementer
Commit: e794e58
Verdict: tests pass

Repair round 1 for auditor findings 1–3 (`03-auditor.md`), repaired as `00-lead.md` *Decisions taken* rows 2–4 state. The tooling lane has no tests for these Markdown process files; "tests pass" means the repair is complete and the lane check confirms it. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's recorded decisions.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/maintainer.md` | Finding 1 (decision 2): the separate *Ask unless an example decides it* paragraph is removed; the rule now lives in one statement, the *resolved* paragraph, which carries the bold name *Ask unless an example decides it* so `squad/lead.md` section 5 still points to it by name. It lists the three routes that resolve a question (an unchanged requirement's example or a statement that gives exactly one output, a recorded maintainer answer, an answered pattern), says the lead asks every other one and never resolves one by its own judgment (corpus miss, rarity, a role's recommendation), and names the three kinds as cases where that holds in particular — so an example still decides them, as the issue's text says. The whole-class clause is confined to output questions; withholding a fix or leaving a construct as written for a rare input class is stated as not an output question and left to `sdd/policy.md`, *Code-fix coverage*. Finding 3 (decision 4): the broken "[below](#what-reaches-the-maintainer)" link went with the removed paragraph | #2346 goal 1 |
| `squad/lead.md` | Finding 2 (decision 3), section 3: the intake claim applies only to an issue the lead would otherwise claim as tests, bug fix, or tooling; a docs or wording issue keeps its lane. The later correction now says "change the claim to the lane the lane check names" instead of "narrow", which `squad/repairs.md` uses for another thing | #2346 goal 2 |

Failing members of finding 1 after the repair: (a), (b), (c) — the single statement resolves them by the answered pattern or the requirement example, and the lead, spec checker, and auditor read the same text; (d) — the rare-class refusal is excluded explicitly, matching the *in question* paragraph and `squad/lead.md` line 134.

## Policy owners
`rg -n -i "ask unless|example decides|one statement of the rule|is resolved|already resolved|narrow the claim|claimed as behavior change"` over `squad sdd .claude AGENTS.md CLAUDE.md` (excluding notes, deferred, work, changes, specs): the rule is stated only in `squad/maintainer.md` (*Ask unless an example decides it* / *resolved*). Pointers: `squad/lead.md` section 5 (line 125, names the paragraph — still valid) and line 132; `squad/roles/spec-checker.md` check 6 and `squad/roles/auditor.md` check 10 point to *What reaches the maintainer* — still valid, no change. The lane-claim rule is only in `squad/lead.md` section 3; `squad/lanes.md`, `squad/several-issues.md`, `.claude/commands/coordinator.md` line 140 point there and need no change.

## Production diff size
_N/A — no file under `src` changed; this round changes `squad/maintainer.md` and `squad/lead.md` only (2 insertions, 4 deletions)._

## Deleted special cases
_N/A._

## Tests run
`scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`. No build or test: Markdown process files only; the cleaner can be skipped.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
