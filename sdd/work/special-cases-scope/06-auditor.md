Role: auditor
Commit: 6c728b4d76c8f2ea7d3f04268be333e762770f32
Verdict: pass

## Scope
Repair round 1 delta for thoenissen/Reihitsu#2269 (`agent-filed`), lane tooling. The repair diff is `2c8cf6c..6c728b4`. Head `6c728b4d76c8f2ea7d3f04268be333e762770f32` is checked out and the tree is clean. `origin/main` is `851157abd4efb6b8e61bf103c5501f864025b0b1`: `git ls-remote` agrees, and it is an ancestor of head. Outside `sdd/work/`, the repair commit 68c5c10 changes `sdd/policy.md`, `squad/maintainer.md`, `squad/findings.md`, `squad/lead.md`, `squad/roles/auditor.md`, `squad/roles/implementer.md`, and `.claude/commands/coordinator.md`, as `04-implementer.md` describes. `scripts/lane-check.sh tooling`: confirmed. The repair stays inside the surface of the first audit (the rule's statement and the files that point to it), so scope did not grow and this is a delta audit. My prompt carried no intended fix or hoped-for verdict.

Status of the previous findings (`03-auditor.md`):
- #1 — **closed.** Every failing member now carries the scope as a pointer to `sdd/policy.md`, *Special cases do not grow the source*: `squad/findings.md:14`, `squad/lead.md:181`, `squad/lead.md:197`, `squad/roles/auditor.md:111`, `.claude/commands/coordinator.md:163`. The members that said nothing for analysis code also carry it: `squad/findings.md:30` and `squad/lead.md:103`. So do the ambiguous members `squad/roles/implementer.md:33` and `squad/lead.md:104`. A new `rg` over `squad`, `sdd/*.md`, `AGENTS.md`, `CLAUDE.md`, and `.claude` finds no other restatement of the rare-input-class limit that names no component. The members that held before are unchanged and still hold: `sdd/policy.md:17-26,34,52`, `sdd/formatter-architecture.md:14`, `squad/maintainer.md:16,23`, `squad/lead.md:94,134`, `squad/roles/skeptic.md:36`.
- #2 — **closed.** The review that does not exist is gone. `sdd/policy.md:15` names auditor check 7 (it exists, *Code quality*) and `squad/findings.md` *Scope* (the heading `## Scope` exists, so the anchor `#scope` resolves). Escalation 9 no longer words this review itself: it points to the policy section ("reviewed as that section states"), so the two files cannot differ. Analysis-only code no longer gets escalation 9's size confirmation for an architecture-finding change. That is decisions 1 and 3 in `00-lead.md`, and `04-implementer.md` records it for the PR.
- #3 — **closed.** `sdd/policy.md:15` now states the boundary: "the code that a code fix or the formatter runs, a shared helper such as a `Reihitsu.Core` owner included". Only code that only an analyzer's analysis runs is outside. Escalation 9 (`squad/maintainer.md:45`), `squad/findings.md:31` ("when it lies within that escalation's scope"), and check 11 (`squad/roles/auditor.md:42`) take that scope by pointer. They no longer use their own component list.
- #4 — **closed.** The paragraph has one scope sentence ("the one statement of the rule and of its scope"). The phrase "as any other production code" is gone.
- Architecture finding (one rule stated in several places) — **closed.** Every restatement now names its scope as the same pointer phrase, and only `sdd/policy.md` states the scope.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding in the repair delta._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which code the rule *Special cases do not grow the source* limits | `sdd/policy.md:15`: code that a code fix or the formatter runs, shared helpers included; outside it, code that only an analyzer's analysis runs | `squad/maintainer.md:45` (escalation 9), `squad/findings.md:14,30,31`, `squad/lead.md:103,104,181,197`, `squad/roles/auditor.md:42,111`, `squad/roles/implementer.md:33`, `.claude/commands/coordinator.md:163`: each a pointer to the policy section | They agree, because each counterpart takes the span from the owner, and code that both run is decided (in scope) | ok |
| Who reviews analysis-only code | `sdd/policy.md:15`: auditor check 7 for design, `findings.md` *Scope* for growth | `squad/roles/auditor.md` check 7; `squad/findings.md` *Scope* (growth reported by a role, decided by the lead); escalation 9 points to the policy | Both named owners exist, and escalation 9 has no wording of its own | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Scope of the rule *Special cases do not grow the source* | `rg -n -i "\brare\b\|grow the source\|escalation 9\|machinery"` and `rg -n -i "seldom\|refuse the class\|refusing\|special case"` over `squad`, `sdd/*.md`, `AGENTS.md`, `CLAUDE.md`, `.claude`: only `sdd/policy.md:15` states the scope. `squad/maintainer.md:45` points to it, and so does every restatement listed under *Guard scope* | One owner, ok |
| The rare-input-class limit (refuse, never machinery) | `sdd/policy.md:17-26` owns it. The restatements at `squad/findings.md:14,30`, `squad/lead.md:103,104,181,197`, `squad/roles/auditor.md:42,111`, `squad/roles/implementer.md:33`, and `.claude/commands/coordinator.md:163` carry the pointer. Those at `squad/lead.md:134`, `squad/maintainer.md:16`, and `sdd/policy.md:34,52` name a fix or the formatter | The restatements stay, but none of them states its own scope any more, ok |
| Two "one statement" claims (`sdd/policy.md:15` for the rule and its scope; `squad/maintainer.md:45` for the escalation item) | Unchanged from the first audit: each claims its own item, and the escalation defers to the policy for scope | ok, as in the first audit |

## Assertion adequacy
_N/A — the repair adds or changes no test. The changed files are agent instructions. The implementer's `MarkdownLinkTests` run (12/12) covers the two new relative links in `sdd/policy.md`._

## Failure classes dismissed
The same as in `03-auditor.md`, for the same reasons: no C#, formatter, code-fix, analyzer, precheck, or test change, and no `.cs` file. FC-002 (span of a scope qualifier) and FC-015 (more than one owner) can reach the change. Both are traced above, under *Guard scope* and *Policy ownership*. FC-016 and the documentation analog of FC-031 (a statement that no longer matches what it points to) were traced over every restatement that `rg` finds. No member fails.

## Architecture findings
_None._

## Hints
- **Shared code and an analysis-side rare gap.** Under the new boundary (decision 4), a shared owner that both an analyzer's analysis and its code fix run is in scope. Take a rare class that needs the shared owner to change only so that the *report* is correct. The policy's refusals (a withheld fix, a construct left as written, a declared shape) do not change a report. So `squad/findings.md:14` and `squad/lead.md:181` drop that gap, or escalation 9 asks about it. The analysis can avoid this only with analysis-only code, and that would give the decision a second owner (FC-015). This is the limit decision 4 chose on purpose, not a contradiction in the text. The PR may want to say it.
- **Pre-existing, unchanged by the run:** under *Refuse the class first* (`squad/findings.md:30`), a finding that repeats an earlier audit class gets a fix-side refusal whichever component it is in. For a repeat in analysis-only code (for example a recurring false positive), withholding the fix does not remove the diagnostic. `main` has the same wording.
- The skeptic hint from `03-auditor.md` still stands, and the repair left it unchanged on purpose: question 7 (`squad/roles/skeptic.md:36`) has no refuse option to name for an issue that only concerns analysis code.

## Follow-up candidates
_None._
