# Lead — list-join-after-wrap

- Issues (prompt order): thoenissen/Reihitsu#2060 (`agent-filed`), thoenissen/Reihitsu#2061 (`agent-filed`)
- Branch: `claude/squad-2060-2061-ufe4zu` (designated by the session); draft PR thoenissen/Reihitsu#2147
- Slug: `list-join-after-wrap`
- Lane: behavior-change
- Base at claim: `origin/main` 1bdd5c1

## Lane and reason

- #2060: requested changed formatter output — an argument list whose only wrap is a member access split inside one argument (`M(e.⏎B, y)`, `M(e⏎.B, y)`, `M(e⏎?.B, y)`, `M(x = e.⏎B, y)`) should return to one line after the join. Today it stays one argument per line. Behavior change; the visible output is an open output question (A: one line, B: keep today's output).
- #2061: a collection expression wrapped only inside an element. The issue body records a maintainer answer: B, today's output is kept (judged on the lines as written), and states it in FMT-BREAK-022, which main now carries (merged with thoenissen/Reihitsu#2126; see FMT-BREAK-022's first bullet, "Whether one of them spans several lines ..."). What is left for this issue is to confirm that the spec requirement and regression tests cover the issue's inputs under both line endings, and add tests where they do not. On its own that is the tests lane, which the behavior-change claim admits (tests → bug fix → behavior change). The maintainer's triage put both issues in one run.
- Roles: all roles of the behavior-change lane (spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator); the issue manager before publishing if there are follow-up candidates.

## Maintainer clarifications (summarized)

- Triage, 2026-12-01 (comment on both issues, carries the agent footer, so it is a proposal under `sdd/policy.md`, *Issue intake*, though it records a maintainer decision): milestone 1.7.0; one run for both issues on the `line-breaks.md` chain; both are gaps in the "list returns to one line after a join" statement that thoenissen/Reihitsu#2055 added; if the two turn out not to share a mechanism, #2061 would move to its own run.
- #2061 body, "Maintainer answer": B — a collection expression is judged on the lines as written; a wrap only inside an element leaves it one element per line. Recommendation A not taken. Stated once in FMT-BREAK-022.

## Maintainer answers

- Batch 1 (shape question, #2060): the maintainer answered "as recommended", i.e. **1A** — an argument list whose only wrap is a member access split inside one argument (`M(e.⏎B, y)`, `M(e⏎.B, y)`, `M(e⏎?.B ?? 0, y)`, `M(x = e.⏎B, y)`, `M(x =⏎e⏎.B, y)`) returns to one line; and **2A** — parameter lists (`void P(int a = K⏎.V, int b = 0)`) and attribute argument lists (`[A(K.⏎V, 1)]`) follow the same layout. The boundary inputs shown (`M(e.F⏎.G(), y)` stays wrapped, `M([e.⏎B, y], y)` keeps the collection one element per line, `M(e.G⏎(), y)` already one line) stay unchanged.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Two issues need different lanes on their own (#2060 behavior change, #2061 at most tests)? | One run in the behavior-change lane, no split escalation | The maintainer's triage put both into one run; #2061's remainder (tests) fits the wider claim along the widening order | Lane choice is internal | 322d090 |
| 3 | Spec author | Where the member-access join's effect on FMT-BREAK-012 lists is stated | The spec author's proposal: a new requirement modelled on FMT-BREAK-047, with FMT-BREAK-012 and FMT-BREAK-014's "judged once … joined" sentences naming it and a cross-reference in FMT-BREAK-020 | Follows the precedent FMT-BREAK-047 set for the assignment join, so the lists' judgment reads alike for every join | Spec structure is internal; the output is the maintainer's answer 1A/2A | — |
| 4 | Spec author | `e[e.⏎B,⏎y]` gives `e[e.B,⏎y]` then `e[e.B, y]` on the next pass: output question or demanded? | Demanded by unchanged requirements (FMT-PIPE-004 idempotency, FMT-BREAK-014): `e[e.B, y]`; no question | The only stable output FMT-BREAK-014 allows; a bug fix back to unchanged requirements | Unchanged requirements decide it | bc45283 |
| 5 | Spec author | Code-fix results that change (RH5101, RH5111, RH5308, RH5305, RH3202 fix results `M(e.B,⏎y)` → `M(e.B, y)`): separate output question? | No: covered by answer 1A — the fixes format through the formatter and show the answered layout | The answer decided the layout of the list itself, whichever surface formats it | Covered by the maintainer's answer 1A | bc45283 |
| 2 | Start | GitHub MCP server not available in this session | Read issues and manage the PR through `gh api` REST | The session environment provides only `gh api` | Internal tooling | — |

## Follow-up candidates

(none yet)

## Worklist / next step

- Spec author (01, commit 9737da2): #2060 shape question (1: argument lists A/B; 2: parameter and attribute argument lists, only if 1 is A); #2061 no spec change needed (FMT-BREAK-022 already states answer B). Internal choice pending answer: new FMT-BREAK-061 modelled on FMT-BREAK-047 vs. extending FMT-BREAK-012 only.
- Batch 1 answered (1A, 2A). Spec author 02 (bc45283): FMT-BREAK-061 added, change doc `sdd/changes/2026-12/member-access-join-list-layout.md` (Draft). Lane check confirmed.
- Next: skeptic (03).
