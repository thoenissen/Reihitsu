# Run: special-cases-scope

- Issue: thoenissen/Reihitsu#2269 — `agent-filed` (goals are proposals), labels `maintenance`, milestone 1.8.0.
- Branch: `claude/hopeful-hawking-owy8qm` (session-designated). Draft PR: #2299.
- Slug: `special-cases-scope`.
- Lane: **tooling** — the issue changes only `sdd/policy.md` and `squad/*.md`, which the lane-check table classifies as tooling.
- Roles run: implementer → spec checker → auditor → validator.
- Roles skipped: spec author, skeptic (not in the tooling lane); test implementer (the changed files are instructions, no tool with tests changes); cleaner (no C# or build file changes).
- Intake check: text goal, read on `main` at 851157a. `sdd/policy.md` line 15 says the rule is the one statement "for code fixes and the formatter" but nowhere states that analyzer analysis code is outside it; `squad/maintainer.md` escalation 9 names "a new type" with no scope limit. The goal does not hold yet; the run goes on.
- Maintainer clarifications: none. The only comment (triage, milestone 1.8.0) carries the agent footer, so it is agent text.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | implementer | Does escalation 9 still apply to a structural change in analyzer analysis code? | No: escalation 9 is scoped to code fixes and the formatter; analysis code gets the ordinary design review | The issue's Done when states the rule's scope is code fixes and the formatter, not analysis code; the triggering case was a new type in analysis code | Agent instructions only; no visible surface changes | 2f3e729 |
| 2 | audit 1 | Architecture finding: the rule's scope is restated in many pointer files that drifted | Fix in this run: every pointer the auditor lists is aligned, preferring a pointer to `sdd/policy.md` over a restatement | The issue's Done when names the pointers; the files are within the run's components | Agent instructions only | 68c5c10 |
| 3 | audit 1 | Finding #2: analysis code is sent to a size review that does not exist | Keep decision 1 (escalation 9 and its new-type trigger do not apply to analysis code), but name the reviews that exist: auditor check 7 and the growth report the lead decides under `findings.md` *Scope* | The triggering case was a new type in analysis code the maintainer found fine; a dangling reference is a defect | Agent instructions only | 68c5c10 |
| 4 | audit 1 | Finding #3: shared `Reihitsu.Core` owner used by analysis and a fix | Code a code fix or the formatter runs stays in scope; only code that only an analyzer's analysis runs is outside | Escalation 9 names shared owners; a fix depends on them | Agent instructions only | 68c5c10 |
| 5 | audit 1 | Finding #4: duplicated scope sentence in `sdd/policy.md` | Repair | Low cleanup in a touched paragraph | Agent instructions only | 68c5c10 |
| 6 | audit 2 | Three non-blocking hints (shared helper only for reporting; repeated class in analysis-only code; skeptic question 7 has no analysis-only refuse option) | No follow-ups; the PR states the shared-code boundary | The hints describe deliberate limits or behavior already on `main`, which the issue did not ask to change | Agent instructions only | — |

## Follow-up candidates

None.

## State

- Spec checker 02: consistent. Audit 1 (03-auditor.md, audited 2c8cf6c, base 851157a): findings #1 high, #2-#3 medium, #4 low, one architecture finding.
- Repair round 1: worklist #1-#4 to a fresh implementer (decisions 2-5).
- Repair 04-implementer.md done (68c5c10).
- Spec checker 05: consistent. Audit 2 (06-auditor.md): pass, audited SHA 6c728b4d76c8f2ea7d3f04268be333e762770f32. Hints not taken as follow-ups (decision 6).
- Next: validator, then publish.
