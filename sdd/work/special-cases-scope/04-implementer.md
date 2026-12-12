Role: implementer
Commit: 68c5c10
Verdict: tests pass

Repair round 1: audit findings #1-#4 and the architecture finding of `03-auditor.md`, as `00-lead.md` decisions 2-5 decide them. My prompt carried no intended fix or hoped-for verdict beyond naming those decisions.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `sdd/policy.md` | *Special cases do not grow the source*: one sentence states it is the one statement of the rule and of its scope (#4). Scope: the code a code fix or the formatter runs, a shared helper such as a `Reihitsu.Core` owner included (#3, decision 4); code only an analyzer's analysis runs is outside, not limited, refused, or escalated for a rare class. Names the reviews that exist: auditor check 7 for design, `squad/findings.md` *Scope* for growth (#2, decision 3) | #2269; findings #2-#4 |
| `squad/maintainer.md` | Escalation 9: the analysis-code sentence (with the non-existent "design and size review") replaced by a pointer to the policy section's scope | #2, architecture finding |
| `squad/findings.md` | *Scope* (line 14), *Refuse the class first* (line 30): rare-input-class refusal limited to code within the policy section's scope. *Change the structure in this run* (line 31): "escalation 9 when it lies within that escalation's scope", no own restatement | #1, architecture finding |
| `squad/lead.md` | Routing rows 103 and 104, *Follow-ups* drop rule (181), *Never* (197): scoped by pointer to the policy section | #1 |
| `squad/roles/auditor.md` | Check 11 and the suggested-change rule (111): scoped by pointer, replacing "in a code fix or the formatter" so a shared helper is covered | #1, #3 |
| `squad/roles/implementer.md` | Guard bullet (33): scoped by pointer, so an analyzer's report decision is not `blocked` under it | #1 (ambiguous member) |
| `.claude/commands/coordinator.md` | Principle (163): scoped by pointer | #1 |

Every restatement now carries the scope as the same pointer phrase ("in code within the scope of `sdd/policy.md`, *Special cases do not grow the source*") instead of its own component list; only `sdd/policy.md` states the scope. Members the auditor found holding were left unchanged. The skeptic hint (question 7) was left unchanged: the auditor judged it no contradiction.

## Policy owners
`rg -n -i "\brare\b|grow the source|new type|escalation 9" squad sdd/*.md AGENTS.md CLAUDE.md .claude` — owner of the scope: `sdd/policy.md` *Special cases do not grow the source*. Escalation owner: `squad/maintainer.md` item 9, which now points to the policy for its scope. Pointers: every member listed in `03-auditor.md` finding #1.

## Production diff size
None: `git diff --shortstat origin/main...HEAD -- src` is empty; round delta in `src` is empty. No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project architecture --filter "FullyQualifiedName~MarkdownLinkTests"` → `Passed! - Failed: 0, Passed: 12` (the new relative links in `sdd/policy.md` resolve).
- `scripts/lane-check.sh tooling --head worktree` → `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

## Disputed tests or scope
None. Decision 3 note for the PR: the issue's "general design and size judgement for analysis code stays as it is" is met by naming the existing reviews (auditor check 7, `findings.md` *Scope*); escalation 9's ~100-line confirmation no longer applies to analysis-only code, as decision 1 decided.

## Architecture findings
None new. The auditor's finding (one rule stated in several places) is repaired by reducing each restatement's scope to a pointer to the single statement in `sdd/policy.md`.

## Follow-up candidates
None.
