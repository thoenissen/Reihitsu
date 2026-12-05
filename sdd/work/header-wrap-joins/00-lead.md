# Lead — issues #955, #1639

- Branch: `claude/squad-955-1639-s78ax3` (designated by the session)
- Draft PR: thoenissen/Reihitsu#2113
- Slug: `header-wrap-joins`
- Base at claim: `origin/main` 1251eb0
- Lane: **behavior change**

## Issues

| Issue | agent-filed | Lane on its own | Reason |
|---|---|---|---|
| thoenissen/Reihitsu#955 | yes | behavior change | Triage reclassified it as an extension: no requirement covers a colon-ended constructor initializer. Later comments (agent text) say part 2 — the wrap after `where T :` — already ships as FMT-BREAK-037; only part 1, the wrapped constructor-initializer colon, remains. To be verified, not taken as fact. |
| thoenissen/Reihitsu#1639 | yes | behavior change | Requests new formatter behavior for a wrap between `where` and the type parameter; needs a change doc. Its "Before" block is reported as outdated (agent comment: since FMT-INDENT-034 the type parameter already sits one level deeper than `where`, i.e. the issue's option B); the output question needs a fresh Before from `main`. |

Shared mechanism: the line-break phase joining wraps inside a member header (constructor initializer, constraint clause). One lane, two issues — no split needed.

Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when there are follow-up candidates.

## Maintainer clarifications

- Triage (2026-12-05, maintainer-decided per the comment): the planned run of #955, #1639, #1829 is split; this run covers #955 and #1639; #1829 runs later with #2102.
- All other comments carry the agent footer and are proposals, not clarifications.

## Maintainer answers

- Batch 1 (before test implementer), answered `1a 2a 3a`:
  - Q1 (#955) constructor initializer wrapped behind colon: **A** — join, `: this(1)` / `: base()` on one line; blank lines in the gap removed; a comment behind the colon keeps today's layout; RH5417 fix follows.
  - Q2 (#1639) type parameter wrapped below `where`: **A** — join onto the `where` line, blank lines removed, for every clause owner; a comment behind `where` keeps today's layout; RH5417 and RH5110 fixes follow.
  - Q3 sibling header gaps (`operator`, `implicit operator`, `event`, `delegate`): **A** — unchanged in this run; the list of Q1+Q2 is complete; siblings become a follow-up carrying the output question.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Comment/directive in either gap: refuse (keep as written) or declare unsupported? | Keep as written (block the join, FMT-BREAK-001); no escalation 10 | Declaring would delete no special case, so the shape is not declarable (`sdd/policy.md`) | Leaving it as written is today's output | 5097396 |
| 2 | Spec author | Where to state the rules | New FMT-BREAK-055 for the initializer gap; `where` gap in FMT-BREAK-037 step 1 | Each gap has one owner | Spec structure is internal | 5097396 |
| 3 | Skeptic | FMT-BREAK-055 refers to SHARED-BLANK-008 for which line breaks count? | Yes | Same wording as FMT-BREAK-037 | Spec wording only; the `/* */` example is today's output | 20dd389 |
| 4 | Skeptic | Union owner not named in the change doc | No spec change; tests include a union clause (skeptic cell 2) | "A type" covers it | Test choice only | |
| 5 | Skeptic | #1639 goal "Blocked by #1631" | Dropped as met (#1631 closed) | Already satisfied | Nothing changes | |
| 6 | Skeptic | #955 part 2 (`where T :⏎class`) | Already met by FMT-BREAK-037; add one test of the issue's exact input so Closes #955 rests on it | Only a cousin input is pinned today | Output unchanged | |
| 7 | Skeptic | New-rule candidates (initializer layout, constraint-clause inner layout) | Not filed | No report asks for them; the formatter owns these layouts (P11); a new rule is the maintainer's call and nothing here needs it | Nothing changes | |
| 8 | Implementer | Disputed test `VerbatimTypeParameterAndAllowsRefStructConstraintJoinTheWhereLine` expects `where @V`, spec gives `where@V` | Test is wrong: expect `where@V : IDisposable`; route to a fresh test implementer (also tagged FMT-BREAK-031, FMT-SPACE-002 — kept). Spacing after a constraint clause's `where` becomes a follow-up candidate | Unchanged FMT-BREAK-031 + FMT-SPACE-002 decide the output (no space when the pair reads back; one-line `where@V` stays as written on `main`) | Unchanged requirements decide it; verbatim type parameter is a rare input | 3f21528 |
| 9 | Auditor | Finding #1: FMT-BREAK-031's list of joins omits FMT-BREAK-055 and FMT-BREAK-037 (and 042) | Take in as a text cleanup: spec author names FMT-BREAK-037, -042 and -055 in the list; prove with verify-text-only against the audited SHA | Spec text the run's joins rely on; general sentence already decides the output | Spec text only | 0c5d56a |

## Follow-up candidates

- Header-keyword sibling gaps (`operator`⏎type/token, `implicit operator`⏎type, `event`⏎type, `delegate`⏎return type) — Q3 answered A, so it is a follow-up carrying the output question (input/before/options in 02-skeptic, #1639 Output questions); check #1829/#2102 first (02-skeptic, Whole run).
- No spacing requirement for the gap after a constraint clause's `where`: `where@V : class` stays as written (FMT-SPACE-012 lacks `where`, FMT-SPACE-030 is query-only). An output question for the follow-up (05-implementer).

## Audited SHA

1530c823081bc8dcb02d58a333860c9cca16ee1f (audit 09: pass, text cleanup). Text cleanup 0c5d56a proven text-only against it (TEXT-ONLY PROOF: PASS); the publish-time diff check uses 0c5d56a as reference.

## Open worklist / next step

- Done: spec author (01), change doc `sdd/changes/2026-12/header-wrap-joins.md` Draft. #955 part 2 confirmed shipped (FMT-BREAK-037); part 1 reproduces.
- Done: skeptic (02): proceed for both; one shape question (sibling header gaps).
- Batch 1 answered 1A 2A 3A.
- Done: spec author follow-up (03): answers in change doc, Status Accepted, 20dd389.
- Done: test implementer (04): tests b8d51ae, 39 fail for the missing joins, 25 pass.
- Done: implementer (05): 187848e; all pass except the disputed verbatim test (decision 8).
- Done: test implementer (06): 3f21528.
- Done: cleaner (07): clean, 0 warnings.
- Done: spec checker (08): consistent, 0962ee6. main not ahead; Release build green; no open output questions.
- Done: auditor (09): pass, text cleanup (finding #1, decision 9).
- Done: spec author (10) 0c5d56a; verify-text-only PASS.
- Done: validator (11): pass on ca8da2e. LANE CHECK: confirmed — behavior-change.
- Next: issue manager (12) with the two follow-up candidates, then note + publish.
