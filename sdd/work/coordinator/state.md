# Coordinator state

Active milestone: **1.8.0** (milestone 16). Branch: `coordinator`.
Theme (roadmap): T1 code-fix layout (partial write-back, shared lines); T11 part B attribute-list layout; T14 code-fix coverage and shared helpers; plus the 1.7.0 follow-ups placed by triage.

Milestone numbers: Backlog = 20 (parked rare cases, unplanned), 1.8.0 = 16, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. Released: v1.7.0. Milestone 1.7.0 (15) is still open on GitHub (0 open issues): the maintainer closes it.

## Decisions

- 2026-12-19 · release check O1 (accessor-list refusal hits AutoMapper multi-target property): 1C — behavior is fine as is, nothing enters 1.8.0; no workaround in the notes.
- 2026-12-13 · #2271 → 1.9.0 (1A), after #2231. Comment posted.
- 2026-12-13 · triage: 1A — 1.9.0: `#2293 #2315` (one tooling run), #2300, #2287, #2288; 1.10.0: #2291 then #2290. Comments on all 7.
- 2026-12-13 · 1.9.0 hold: 1A — one version at a time: no 1.9.0 run starts or merges before the v1.8.0 tag; runs already started may finish but their PRs wait. #2180 and #2178 (merged) ship in 1.8.0. Batch lists only active-milestone runs.
- 2026-12-12 · 1.8.0 freeze: 1A — only release-blocking defects of 1.8.0's own changes and release-check findings enter 1.8.0; every other follow-up goes to its theme milestone or Backlog. Applied at every triage. 2A — check whether the line-breaks chain runs share only `line-breaks.md` or also LineBreakPhase code; split the spec where only the spec is shared.
- 2026-12-12 · triage: 1A — 1.8.0: #2253 #2264 #2265 #2268 #2269 (free), #2271 (after #2231), #2274 (after #2181, not with #1140); 1.9.0: #2250 (after #2232 in the chain); 1.12.0: #2251 #2252 (one run); Backlog: #2254 #2266 #2267 #2272 (with #2235) #2273 (with #2238). Comments on all 15.
- 2026-12-11 · triage: 1A — 1.8.0: #2239 (own run, free), #2237 (run `#1549 #2237`), #2234 (after it); 1.9.0: #2232 #2236; 1.12.0: #2233; Backlog: #2235 (with #2174) #2238 #2240 #2241 #2242 #2243 #2244. Comments on all 13.
- 2026-12-11 · #2077 closed (completed; rest split into #2209 #2210), #1928 closed (completed by #2152), with comments.
- 2026-12-11 · 1.9.0 question round: 1A but no blank line between two fields — two consecutive fields are written together; an authored blank line between two undocumented fields is removed (follow-up answer); 2A reihitsu.json `formatting.maximumLineLength` 150 + CLI `--max-line-length`; 3A outermost first; 4A keep authored wraps that fit; 5A enum one member per line; 6A all spacing rows; 7A join all rows; 8B keep the braces for a return/throw-only section, but the section braces are indented one level under the label (as the other braced sections in question 1). Not yet applied to the issues.
- 2026-12-11 · triage: 1A — 1.8.0: #2181 #2191 #2192 #2194 #2195 #2204 #2205 #2208 #2217 #2218 #2219 #2221; Backlog: #2187 #2193 #2202 #2203 #2206 #2207 #2209 #2210 #2216 #2220; label `tests` on #2206 #2221. Comments on all 22.
- 2026-12-08 · way of working: 1A — pilot on 1.9.0: decide per area first. (1) #2175 runs first (after #2156, #2159); (2) the coordinator surveys the milestone (measurement + specs + open issues) into one complete case list and asks the maintainer one question round; answers go onto the issues as comments; (3) implementation runs in small runs against the decided cases; inside the area they file only defects in shipped behavior, everything else goes to `Backlog`. If it works, the same front end for 1.10.0–1.12.0. Comment on #2175.
- 2026-12-08 · recut: 1B — 1.9.0 formatter completeness for trivia-free code, 1.10.0 comments/blank lines/doc-comment formatting, 1.11.0 doc-comment rules and regions, 1.12.0 (21, created by the maintainer) P11 counterparts and the rules' own gaps, Backlog 22 rare cases; 91 moves (`inventory/recut-moves-2026-12-08.txt`), Backlog comments posted. 2A with a setting — #2176 (line-length setting in reihitsu.json, width wrapping). 3A — #2175 (trivia-free script, policy, release-check report); gap issues #2177 (blank lines) #2178 (enum) #2179 (spacing) #2180 (bug: using + assembly attribute, stacked using), all on 1.9.0.
- 2026-12-08 · issue inflow: 1 — milestone `Backlog` (20) created by the maintainer for rare cases (comment/directive/disabled text in an unusual gap, pathological sizes, extensions no real code hits); defects in shipped behavior never go there. 2A — formatter goal: format trivia-free input completely; metric format(minified) == format(original without comments) on a corpus, starting with this repository and thoenissen/Scruffy; first measure the current status. 3A — recut the open issues into thematic milestones, proposed by an inventory and confirmed by the maintainer.
- 2026-12-07 · #2156–#2159 (squad tooling) → 1.8.0 and run before every other 1.8.0 run: `#2156` → `#2157 #2158` → `#2159`. Start-now set sorted by priority (unblockers first, then user-visible leaves, then internal). Comments on all four.
- 2026-12-07 · coordinator command changes: 1A — pull request #2154 opened with the five collected changes.
## Plan

Open issues: 10 on milestone 16 (2026-12-18, origin/main 42be21379). Merged since 12-13: #1140 (#2316), `#1773 #1443` (#2317), #2136 (#2318), `#2117 #2118` (#2319), #2274 (#2322), #2320 (#2321, tooling).

Runs in progress (claim PRs, 1.9.0, on hold until the v1.8.0 tag): #2307 (`#1440 #2179 #2153`), #2308 (#2227), #2309 (`#2177 #2065`), #2310 (#2231).

Start-now set (given 2026-12-18): `#1552 #2059` · #1835

After-merge list:
- attribute/accessor chain: `#1552 #2059` → `#1549 #2237` → `#1557 #1131` → #2063; `#1549 #2237` → #2234
- #2039 last, when no other analyzer run is open (after #1835)
- then: no open issue → `/coordinator finish`

Watch: possibly done, the run verifies: #1436 (static part), #1081 item 2, #1131 Q1, #2082 (Analyzer.Test part), #2090 (coalescing), #1555, #1606 item 2. If #1774 stalls at its design escalation, `#1775 #1961 #1957` may go ahead of it.

## Status

Status 2026-12-19 (c): answer 1C; writing the notes (inventory/release-notes-1.8.0.md).
Status 2026-12-19 (b): release check in (55c8d149): no gap or blocker; TRIVIA-FREE: 10 / 1868 passed (0.5 %) (v1.7.0: 10 / 1858); corpus 2,485 files, 1 new refusal (AutoMapper MemberConfigurationExpression.cs: #if between a property's `=> false;` and `{ get; }`), 18 hunks all intended, idempotent. Asked: 1 on that refusal (A enters 1.8.0: narrow the accessor-list refusal so that file formats again / B to 1.10.0 (comments and directives theme), heads-up line in the notes / C dropped, heads-up line only). Recommendation 1B.
Status 2026-12-19 (a): finish started — milestone 16 has no open issue (#1835 #2039 #1552 #2059 #1549 #2237 #1557 #1131 #2063 merged, #2234 closed); open PRs are only the 1.9.0 claims on hold. Release check delegated on origin/main 55c8d149 (inventory/release-check-1.8.0.md).
Status 2026-12-18 (a): batch answered — #1140, `#1773 #1443`, #2136, `#2117 #2118`, #2274 merged; 10 open; start-now `#1552 #2059`, #1835.
Status 2026-12-13 (f): #2271 moved to 1.9.0.
Status 2026-12-13 (e): batch answered — 11 PRs merged; start-now #1140, `#1773 #1443`, #2136, `#2117 #2118`; asked: move #2271 to 1.9.0 (A move / B keep in 1.8.0 and run after the tag, delaying nothing else), recommendation A.
Status 2026-12-13 (d): triage applied (1A), 7 comments.
Status 2026-12-13 (c): merged origin/main into coordinator on the maintainer's request (new rules: follow-up filter, deferred register `squad/deferred/`, Backlog takes no new rare case, gh api only, trivia-free line in finish). Triage asked (question 1, 7 issues, freeze applies): 1.9.0: `#2293 #2315` (one tooling run, FixtureRunner), #2300 (docs/process), #2287 (rule-page docs), #2288 (dead Core method); 1.10.0: #2291 (tabs gate, decided) then #2290 (OQ A/B, comment gate), serial (same fixes). Options 1A apply / 1B change rows. Recommendation 1A.
Status 2026-12-13 (b): answer 1A — 1.9.0 on hold until v1.8.0; start-now set corrected to 1.8.0 only.
Status 2026-12-13 (a): maintainer asked why #2227 (1.9.0) is in the batch. The 1.9.0 runs were handed out by the coordinator since 12-11 without a maintainer decision; everything merged to main ships with the next release, so they would ship in 1.8.0. Asked: 1 (A: hold all 1.9.0 runs until the v1.8.0 tag, except the 1.9.0 runs already merged / B: keep them parallel and ship what merges in 1.8.0). Recommendation 1A.
Status 2026-12-12 (e): batch answered — 14 PRs merged incl. the split #2276; new start-now #2181 #2122 #1684 #2208 #2178.
Status 2026-12-12 (d): split check in (inventory/line-breaks-split.md): runs share code within two chains (attribute/accessor, joins), split saves 4–6 of 17 serial steps; filed #2275 on 1.8.0 (documentation, agent-filed), comment none needed; chain re-planned per file.
Status 2026-12-12 (c): answers 1A 2A; agent checking the line-breaks chain file sets (inventory/line-breaks-split.md).
Status 2026-12-12 (b): triage applied (1A), 15 comments. 1.8.0 open 27 (50 on 12-09; 44 closed, 22 added by triage since). Asked: 1 freeze 1.8.0 (A: from now on only release-blocking defects of 1.8.0's own changes and release-check findings enter, every other follow-up to its theme milestone or Backlog / B: keep the current placement rule); 2 split `line-breaks.md` so the serial chain can run in parallel (A: a planning agent first checks whether the chain runs share only the spec file or also the same LineBreakPhase code; where only the spec, one docs run splits it by area and those runs go parallel / B: keep one file, chain stays serial). Recommendation 1A, 2A.
Status 2026-12-12 (a): triage asked (question 1, 15 issues; inventory/triage-2026-12-12.md). Proposed 1.8.0: #2253 #2264 #2265 #2268 #2269 (free), #2271 (after #2231), #2274 (after #2181, not alongside #1140); 1.9.0: #2250 (line-breaks chain right after #2232); 1.12.0: #2251 #2252 (one run); Backlog: #2254 (new check may trigger follow-ups), #2266, #2267, #2272 (with #2235), #2273 (with #2238). Options 1A apply / 1B change rows. Recommendation 1A.
Status 2026-12-11 (j): batch answered — #1777 #1689 #1521 #2066 #2149 #2146 merged; new start-now #2192 #2180 #2194 #1474; earlier handed-out runs stand.
Status 2026-12-11 (i): triage applied (1A) — 13 issues placed, 13 comments.
Status 2026-12-11 (h): triage asked (question 1, 13 issues; inventory/triage-2026-12-11b.md). Proposed 1.8.0: #2239 (own run, free now), #2237 joins #1549 as `#1549 #2237` in the line-breaks chain, #2234 right after it; 1.9.0: #2232 (line-breaks chain after the 1.8.0 chain, before #1157), #2236 (after `#1549 #2237`, #2234); 1.12.0: #2233 (after #2232); Backlog: #2235 (pairs with #2174), #2238 #2240 #2241 #2242 #2243 #2244. Options 1A apply / 1B change rows. Recommendation 1A.
Status 2026-12-11 (g): 1.9.0 decisions posted on 18 issues; #2227–#2231 filed on 1.9.0; Q8 brace indent already correct on main (no issue); run plan in roadmap; four 1.9.0 runs handed out.
Status 2026-12-11 (f): follow-up answered; #2077 #1928 closed; agent applying the 1.9.0 decisions as issue comments, filing the split-out issues, and writing inventory/runs-1.9.0.md.
Status 2026-12-11 (e): answers 2A–8B received; follow-up asked on 1 (between two undocumented fields: A insert none, keep an authored blank line / B write fields together, remove an authored blank line) and the two pending closes (#2077 as split, #1928 as done by #2152).
Status 2026-12-11 (d): 1.9.0 pilot question round asked (inventory/survey-1.9.0.md, section Questions, verbatim): 1 blank lines (A every member pair / B only next to multi-line members / C as B and remove between single-line); 2 line-length setting (A reihitsu.json formatting.maximumLineLength 150 + CLI override / B same, 120 / C .editorconfig max_line_length / D no default); 3 break order (A outermost first / B fixed order by kind); 4 authored wrap that fits (A keep / B join); 5 enums (A one per line always / B only when too long / C as authored); 6 spacing rows a–g (A all / B except named / C none); 7 lone-token joins rows a–i (A all / B except named / C none); 8 return/throw-only section with multi-line label #1659 (A bare / B keep today's braces). Recommended: 1A 2A 3A 4A 5A 6A 7A 8B. Measurement 10/1,864 (0.5 %). Also proposed: close #1928 as done by #2152.
Status 2026-12-11 (c): batch answered — 18 PRs merged, #1554 closed; 15 runs start now; #2077 close as split proposed; 1.9.0 survey started.
Status 2026-12-11 (b): triage applied (1A) — 12 issues to 1.8.0, 10 to Backlog, `tests` labels, 22 comments.
Status 2026-12-11 (a): triage asked (question 1, placements of 22 issues; inventory/triage-2026-12-11.md). Proposed 1.8.0: #2181 #2191 #2192 #2194 #2195 #2204+#2205 #2208 #2217 #2218 #2219 #2221; Backlog: #2187 #2193 #2202 #2203 #2206 #2207 #2209 #2210 #2216 #2220; labels: `tests` on #2206 #2221. Options 1A apply as proposed / 1B change rows. Recommendation 1A. Open note for batch: #2077's remaining causes split into #2209 #2210 — propose close as split at next batch.
Status 2026-12-09 (a): batch answered — squad tooling chain and #1447 #1789 #2148 #1555 #1774 merged; 21 runs start now; #2149 #2146 joins the line-breaks chain behind #1554; #1777 #1758 wait for #1775 #1961 #1957 (`code-fixes.md`). Untriaged: #2181.
Status 2026-12-08 (e): pilot "decide per area first" for 1.9.0 recorded.
Status 2026-12-08 (d): recut applied (1B); #2175–#2180 filed on 1.9.0; harness saved under `inventory/trivia-free-harness/`. Milestones: 1.8.0 52, 1.9.0 25, 1.10.0 32, 1.11.0 30, 1.12.0 34, Backlog 22, vNext 2.
Status 2026-12-08 (c): trivia-free measurement done (origin/main 69c6a114c; Reihitsu src 966 + Scruffy 885 files; strict pass 0.5 %; no defects in correctness; top gaps: blank lines between members/after usings/namespace, no width-based wrapping at all, enum one-per-line, 6 spacing cases, 2 layout defects); scripts in session scratchpad `trivia-free/`. Recut proposal ready (75 moves, new 1.12.0, Backlog 22). Asked 1 (recut: 1A as proposed with completeness = 1.10.0, 1B completeness = 1.9.0 right after 1.8.0, 1C change rows), 2 (width-based wrapping: 2A line-length limit + wrapping rules as part of completeness, 2B no width wrapping — trivia-free goal limited to blank lines/enums/spacing), 3 (file issue: policy text + metric script as tooling run: 3A file on the completeness milestone, 3B later); recommended 1B, 2A, 3A.
Status 2026-12-08 (b): answers 1 (Backlog), 2A, 3A recorded; delegated: trivia-free measurement (inventory `trivia-free-status.md`) and milestone recut proposal (inventory `milestone-recut.md`).
Status 2026-12-08 (a): maintainer on issue inflow — park rare cases in a milestone; formatter goal: format trivia-free input completely ("almost everything"); thematic milestones. Asked 1 (parking milestone `Parked`: 1A create + rule what goes there, 1B no), 2 (formatter goal + corpus metric format(minified) == format(original without comments): 2A adopt as policy + metric script, 2B goal only), 3 (milestone recut: 3A inventory proposes new thematic milestones and moves, 3B keep 1.9–1.11 themes, only park); recommended 1A, 2A, 3A.
Status 2026-12-07 (j): #2156–#2159 placed on 1.8.0 ahead of all runs (maintainer); start-now set reordered by priority.
Status 2026-12-07 (i): start 1.8.0 answered — 38 runs, 22 start now.
Status 2026-12-07 (h): start 1.8.0 — merged origin/main (PR #2154 in) into coordinator; 55 open issues; planning delegated (inventory `runs-1.8.0.md`). Not yet triaged: #2156–#2159.
Status 2026-12-07 (g): PR #2154 opened (coordinator command changes, branch `claude/focused-dirac-k6ut9n`).
Status 2026-12-07 (f): finished 1.7.0, notes given (release check on 3cb9f17b6: no findings; notes in the branch history, commit "1.7.0 release check and notes"). Asked: open the pull request to `main` with the collected coordinator command changes (A open now, B later).

## Next

When inventory/release-notes-1.8.0.md is in: commit and push it, then close out (section 5) and answer with the notes.
