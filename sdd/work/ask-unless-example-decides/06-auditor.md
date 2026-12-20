Role: auditor
Commit: 60b71595ddb69de95a4d6d749b5124194a45a6a1
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict; none was used. `00-lead.md` decisions 2–5 are the lead's recorded decisions and were read as such, not as a verdict to reach.

## Scope
Repair delta of round 1 for thoenissen/Reihitsu#2346 (`agent-filed`, tooling lane), against the first audit of `1eeaf34` (`03-auditor.md`). Head checked out: `60b7159` on `claude/gallant-curie-3o5myr`, clean tree. Base: `origin/main` = `1b07ee5df9d6f281cc1d00f08c5da07fd134469d` (as in the prompt), an ancestor of the head (`git merge-base --is-ancestor` passes). The repair is `e794e58`; `git diff --stat 1eeaf34 HEAD -- . ':!sdd/work'` shows only `squad/lead.md` (1 line) and `squad/maintainer.md` (1 paragraph replaced, 1 removed) — what `04-implementer.md` describes. The other five files of the run's diff (`AGENTS.md`, `sdd/policy.md`, `squad/README.md`, `squad/roles/skeptic.md`, `squad/roles/spec-author.md`) are byte-identical to the first audit, so its evidence for them is reused. The repair stays inside the two files the first audit's findings named and changes no spec; scope did not grow. `scripts/lane-check.sh tooling` on the head: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | `squad/maintainer.md` now holds one statement: the bold *Ask unless an example decides it* paragraph is the *resolved* paragraph. Members (a) issue-named case decided by an answered pattern, (b) issue-named case decided by an unchanged requirement's example, (c) a whole-class output question decided by an answered pattern: the single text resolves each by the same three routes, and the lead (`squad/lead.md` line 125, which names the paragraph), the spec checker (check 6) and the auditor (check 10, and `maintainer.md` "the paragraph above") all read that text. Member (d): the whole-class clause now reads "an output question whose decision covers a whole class", and withholding a fix or leaving a construct as written for a rare input class is stated as not an output question, matching the *in question* paragraph (line 15), `squad/lead.md` line 134, and `sdd/policy.md` *Code-fix coverage* ("the rule decides them for a rare class"). The previously holding member — a kept output against the main statement while another example shows it — still asks: "only when an example clearly decides" plus the *in question* item "two readings of a spec". This now matches the issue's text, where an example still decides the three kinds |
| 2 | closed | `squad/lead.md` section 3 limits the intake claim to an issue "you would otherwise claim as tests, bug fix, or tooling"; "a docs or wording issue keeps its lane". Members (a) docs-lane removal on a rule page and (b) wording-lane text removal or output question now keep their lanes. Holding members (tests, bug fix, tooling naming an output question) still claim behavior change. Precedence against the sentences before it is explicit ("would otherwise claim"), including a docs issue that becomes tests through a characterization test |
| 3 | closed | The "[below](#what-reaches-the-maintainer)" link went with the removed paragraph; `rg "maintainer.md#"` and the in-file anchors show no link whose text and target disagree |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no new finding in the repair delta._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is an output question resolved, or asked? | `maintainer.md` *Ask unless an example decides it* (the one paragraph): requirement example or exactly-one-output statement, recorded maintainer answer, recorded answered pattern; corpus miss, rarity, recommendation decide nothing | `maintainer.md` *in question* (line 15: "no unchanged spec requirement demands it, and no maintainer answer covers it"); answered-pattern paragraph; `lead.md` §5 lines 125 and 132; spec-checker check 6; auditor check 10 | Agree — one statement, the others point to it or state the same two sources | ok |
| Is a rare-class refusal asked? | carve-out: withholding a fix or leaving a construct as written for a rare input class is not an output question, as *Code-fix coverage* decides | `maintainer.md` line 15; `lead.md` line 134; `sdd/policy.md` *Special cases do not grow the source* (refusal only when safety needs more than a cheap guard; common code and declaring unsupported stay questions; escalations 9 and 10) | Agree. Checked the overlap with the first kind (kept output against an unchanged requirement's main statement): the carve-out reaches it only through *Code-fix coverage*'s own trigger — a rewrite whose safety needs more than a cheap guard — so the incident the issue cites (today's placement kept for `param:`/`typevar:` lists with no safety reason, `squad/notes/2026-12-19-param-typevar-list-placement.md` at `1b07ee5^`) is not refusable through it and is asked | ok |
| Claim behavior change at intake | `lead.md` §3: issue the lead would otherwise claim as tests, bug fix, or tooling that names an output question or a removal on a visible surface | `lead.md` §3 lane picking; `lanes.md` widening orders (docs → wording → tests → bug fix → behavior change; docs → tests → tooling → behavior change); lane check (`behavior-change` needs an added change doc; exit 1 names the needed lane) | Agree — the span is now exactly the lanes whose widening re-runs the spec author; the end-of-run correction "change the claim to the lane the lane check names" uses the lane check's exit-1 verdict, and `lead.md` line 197 (never claim a lane the check does not confirm) stays satisfied | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| When an output question is resolved / asked | `rg -n -i "ask unless\|example decides\|is resolved\|already resolved\|resolved output\|one statement of when\|rare shapes are"` over `squad`, `sdd/*.md`, `.claude`, `AGENTS.md`, `CLAUDE.md` (notes and deferred excluded): stated only in `squad/maintainer.md` line 29; pointers `squad/lead.md` line 125, `squad/roles/spec-checker.md` line 28, `squad/roles/auditor.md` line 41; `sdd/asking-the-maintainer.md` line 74 points to `squad/maintainer.md` without restating | One owner — ok |
| Rare-class refusal is not asked | `sdd/policy.md` *Code-fix coverage* (owner); restated as pointers in `squad/maintainer.md` lines 15 and 29 and `squad/lead.md` line 134, all citing *Code-fix coverage* | ok — the pointers agree with the owner |
| Intake lane claim | `rg -n -i "claim"` in `squad/lead.md`: §3 line 55 only; `squad/several-issues.md` line 7 and `.claude/commands/coordinator.md` point to §3 | One owner — ok |
| "Narrowing" | `squad/repairs.md` line 5 only; `rg "narrow the claim"` finds nothing | ok — first audit's wording hint resolved |

## Assertion adequacy
_N/A — Markdown process files only; the tooling lane runs no tests for them, and the repair adds none._

## Failure classes dismissed
- FC-001, FC-002, FC-015 — reach the repair in process terms; traced above (Guard scope, Policy ownership); all hold.
- FC-016 — sibling pointers to the removed separate paragraph: none left (`rg` above); `lead.md` line 125 names the bold label the merged paragraph carries.
- FC-031 — stale descriptions: `maintainer.md` "the paragraph above names" (auditor sentence) now points at the merged paragraph, which holds the routes; `lead.md` §8 step 6 unchanged by the repair and still consistent.
- FC-003 through FC-014, FC-017 through FC-030, FC-032 through FC-046 and every class matrix — about C# rewrites, analyzers, the formatter, the precheck, tests, or analyzer cost; the repair changes no C#, build, spec, or test file. Byte-identical to the first audit's dismissal.

## Architecture findings
_None._ The two statements the first audit reported (architecture finding under finding 1) are now one.

## Hints
- The first audit's several-issue hint (a bug-fix batch with one issue naming an output question splits under escalation 8) is decided by `00-lead.md` decision 5; the repair narrows it further, since docs and wording batches are no longer affected.
- A bug fix that does not reproduce, claimed behavior change at intake under the new rule, ends with only a test; the lane check then names `tests`, where an ordinary bug-fix claim would have stayed `bug-fix` (`lanes.md`, "a bug that does not reproduce ends in the bug-fix lane with only a test"). Only the recorded lane differs; no role is skipped or rerun. Not a finding.

## Follow-up candidates
_None._
