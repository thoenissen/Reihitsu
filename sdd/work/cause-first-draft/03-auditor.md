Role: auditor
Commit: b781c2137bf0be4b3a31284bd66395fc9e215f4a
Verdict: pass, text cleanup

## Scope
Head b781c2137bf0be4b3a31284bd66395fc9e215f4a, base `origin/main` 1b07ee5df9d6f281cc1d00f08c5da07fd134469d (merged: it is the parent of the run's first commit). Full audit. The diff against the base is `squad/roles/spec-author.md` (*Job* step 6 rewritten), `squad/roles/skeptic.md` (question 12 appended), and the three handovers under `sdd/work/cause-first-draft/`, which is what `01-implementer.md` and `02-spec-checker.md` describe. No C#, no spec, no rule page, no test, no script changes. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `squad/roles/spec-author.md`, *Job*, step 6, first sentence | – | – | PR-introduced | "state every requirement, every refusal — … — and every shape the change doc declares unsupported by its cause, in the terms …" can be parsed with "by its cause" as part of the relative clause ("declares unsupported by its cause", the reason for declaring), so the adverbial that applies the rule to all three objects is lost on a first read. The rest of the sentence ("in the terms the code decides it by") keeps the intent recoverable, so this is wording only. | Put the adverbial ahead of the list, e.g. "From the first draft, state by its cause every requirement, every refusal — … — and every shape the change doc declares unsupported, in the terms the code decides it by: …". |

Text cleanup: finding 1 is confined to a Markdown role file; no compiled file, diagnostic, rule metadata, or spec changes, so it cannot reach compiled behavior.

## Guard scope
_N/A — the diff adds or changes no predicate, guard, or exemption in code; it changes two prose role files._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| State a requirement, refusal, or declared unsupported shape by its cause, not as a list of found shapes | `rg -n "by its cause\|by the cause\|shapes found\|cells an enumeration\|a list misses\|syntax tree uses" squad .claude AGENTS.md sdd/README.md sdd/policy.md`: `squad/findings.md:35` *Refuse by the cause, not by the cells* (refusals in code); `squad/roles/spec-author.md:52` step 6 (statements in spec and change doc, links `findings.md` for the code side); `squad/roles/skeptic.md:41` question 12 (the check of the draft, points to step 6 instead of restating it); `squad/lead.md:108` (points to `findings.md`); `squad/README.md:32` (table summary only) | One owner per object: `findings.md` for the code, step 6 for the spec text; the skeptic question and the lead row point to their owner. No stale copy of the old step 6 wording ("the syntax tree uses") remains. |
| Numbering of the skeptic's questions | `rg -n "question 1[0-2]\|questions [0-9]" squad .claude sdd/README.md sdd/policy.md`: citations of questions 1, 5, 7, 8, 9, 11 in `skeptic.md` and `failure-classes.md` | Appending as 12 shifts no cited number. |

## Assertion adequacy
_N/A — the diff adds or changes no test; the role files are prose that no test pins beyond the architecture tests' Markdown-link check, which the implementer ran (302 passed). The new link target `squad/findings.md#architecture-findings` exists (`## Architecture findings`, and the bold paragraph *Refuse by the cause, not by the cells* within it)._

## Failure classes dismissed
- FC-001 … FC-016, FC-018 … FC-030, FC-036, FC-038 … FC-046 — every one concerns an analyzer, code fix, formatter phase, precheck, or shared helper; the diff changes none of them, nor any spec or test that pins one.
- FC-017, FC-032 … FC-035 — no test, expected value, or project result is added or changed.
- FC-031 — no method or XML summary is changed. The prose analogue was checked: the surrounding text of both role files (skeptic *Required reads*, *When you run*, *Handover*; spec-author *Before the full draft*, steps 3 and 8) still agrees with the new text, and question 12's results fit the existing `Output questions` and `Internal choices` handover sections.
- FC-037 — no `.cs` file is changed, so no text-only proof is needed.

Checks 1, 9, 10, 11 in brief: both goals of thoenissen/Reihitsu#2343 are addressed (spec-author step 6 now covers requirements, refusals, and declared unsupported shapes "from the first draft"; skeptic question 12 checks the draft for a shape list and names the cause before tests are written); the issue's *Expected effect* and *Risk* sections are measures for a later process review, not role-file text, as `01-implementer.md` states. Scope: only the two role files and the run's handovers change; tooling lane is consistent with the paths (`01-implementer.md` quotes the lane check). No visible-surface test or rule page is changed. No production code is changed.

Question 12's classification — a missed member whose visible output the cause would decide differently is an output question, otherwise an internal choice — agrees with `squad/maintainer.md`, *What reaches the maintainer*, and with the skeptic's *Must not* on two readings; rare shapes are still filtered by the lead under that section.

## Architecture findings
_None._

## Hints
- In the bug-fix lane the skeptic runs its premise check before the reproduction, while the spec author there only writes a clarification once the bug exposed a gap; such a clarification is likely written after the skeptic has run, so question 12 ("when there is a spec diff or change doc") does not reach it. The issue's expected effect is measured on behavior-change runs, where the order spec author → skeptic holds, so this does not block; it is an observation for the next process review.

## Follow-up candidates
_None._
