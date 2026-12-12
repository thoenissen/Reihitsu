Role: implementer
Commit: 2f3e729
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `sdd/policy.md` | *Special cases do not grow the source*: states the rule limits code fixes and the formatter only; analyzer analysis code (the code that decides what a rule reports) is outside it, and a new type or structure there is judged by the ordinary design and size review | #2269 goal |
| `squad/maintainer.md` | Escalation 9: states its scope is code fixes and the formatter; a new type or structure in analyzer analysis code is not escalated under it, also when only a rare input class needs it, and is judged by the auditor's design and size review | #2269 goal |
| `squad/findings.md` | *Change the structure in this run*: the pointer to escalation 9 names "in a code fix or the formatter" and that escalation 9 states its scope | #2269 "files that point to the rule do not contradict it" |
| `squad/roles/auditor.md` | Check 11 (*Cost of special cases*): "Production code in a code fix or the formatter that only serves a rare input class" | same |

Checked and left unchanged, because they already speak only of fixes, rewrites, or the formatter: `sdd/policy.md` *Issue intake* (line "asks a fix or the formatter to handle a rare input class"), *Formatter completeness*; `squad/lead.md` rows 94 and 103 (refusal routing and escalation 10); `squad/roles/implementer.md` guard bullet ("making the change safe"); `squad/roles/skeptic.md` item 7 (refuse options are fix/formatter); `squad/roles/spec-author.md`; `sdd/README.md`; `sdd/formatter-architecture.md`.

## Policy owners
`rg -n -i "grow the source|new type" squad sdd/*.md AGENTS.md .claude` — owners: `sdd/policy.md` (the rule), `squad/maintainer.md` escalation 9 (the escalation). Pointers: `squad/findings.md`, `squad/lead.md`, `squad/roles/{implementer,skeptic,auditor,spec-author}.md`, `sdd/README.md`, `sdd/formatter-architecture.md`.

## Production diff size
None: `git diff --shortstat origin/main...HEAD -- src` is empty. No new type.

## Deleted special cases
_N/A._

## Tests run
No tests: the changed files are agent instructions. `scripts/lane-check.sh tooling` → `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

## Disputed tests or scope
None. Interpretation taken: the issue's "general design and size judgement for analysis code stays as it is" is read as the auditor's ordinary design review (medium findings for design issues), not as escalation 9 still applying to analysis code; escalation 9 is now scoped to code fixes and the formatter entirely. The lead may want the spec checker to confirm this reading. A shared `Reihitsu.Core` helper used by both analysis and fixes is not addressed separately; the wording scopes by the code fixes and formatter that use it.

## Architecture findings
None.

## Follow-up candidates
None.
