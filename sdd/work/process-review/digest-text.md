# Digest of the notes' text sections (2026-12-20 to 2027-01-02)

Source: all 164 notes `squad/notes/2*.md`, every section but `Usage` and `Time`, read in full. Runs are named by pull request. **Windows**: W1 = 12-20..12-22 (62 runs), W2 = 12-23..12-26 (47), W3 = 12-27..01-02 (55); `n (a/b/c)` gives the count per window. The mix differs: W1 is mostly tooling, tests, and docs runs, W2 and W3 mostly behavior changes, so a rise from W1 to W2 is partly mix; W2 against W3 is the fairer comparison. Counts of stops, rounds, and groups were tallied by hand from the prose and are approximate by a few; question rows were counted by script. "One run" marks an anecdote. "Open", "partly", "done" refer to the files on this branch.

## 0. Totals
| | W1 | W2 | W3 | All |
|---|---|---|---|---|
| Runs | 62 | 47 | 55 | 164 |
| Question rows in the tables (a few rows hold a whole batch) | 115 | 268 | 308 | 691 |
| Runs that stopped for the maintainer | 18 | 41 | 41 | 100 |
| Stops | ~50 | ~94 | ~105 | ~249 |
| Runs with 3 or more stops | 8 | 14 | 15 | 37 |
| Repair rounds (final and CI rounds included) | ~46 | ~64 | ~69 | ~179 |
| Runs with a repair round | 30 | 32 | 39 | 101 |
| First cause of a round: auditor / spec checker | 28 / 14 | 35 / 23 | 30 / 31 | 93 / 68 |
| First cause of a round: validator / CI / lead's own check | 3 / 1 / 0 | 4 / 2 / 0 | 3 / 4 / 1 | 10 / 7 / 1 |
| Answers that departed from the recommendation | 16 | 16 | 8 | 40 (~6 %) |

Rounds per run that had one: ~1.5 / 2.0 / 1.8. Rounds started by the spec checker grow in every window; rounds started by the auditor do not.

## 1. Runtime
**1.1 The validator's default run was cut off by the time limit of its background shell call and repeated from the start: 15 runs (7/3/5), not stopped.** #2349, #2393, #2396, #2400, #2404, #2413, #2419, #2456, #2499, #2526, #2527, #2538, #2545, #2547, #2583. Cost 9–11 min each; #2419 lost two runs (validator 53 min), #2396 26:44, #2456 34 min, #2527 32, #2545 36. The limit was 10 min in most, the harness default of 30 in #2419, and in #2456 the lead's prompt had named the 10 minutes. Counter-example: #2433 named 2 h in the prompt and passed at the first try. The validator role file says "run it in the background and wait" and names no limit.

**1.2 The default run is the longest stage of most runs, and it is growing again.**
- After #2351 (cost tests out of the default run) the analyzer tests took 341–383 s (#2374, #2388, 12-20/21) against 630 s before (#2354). Whole default run: 11–13 min on 12-20/21, ~15–17 min on 12-21..23, 843 s in #2547 (12-30), ~19 min in #2583 and ~26 min of summed time in #2584 (01-01).
- `Reihitsu.Tooling.Test` became the second long project: 398 s (#2445), "about as long as the analyzer tests" (#2478), ~11 min next to others (#2510).
- Validator spawn times named: 22–39 min (#2393 22:30, #2525 25, #2508 28, #2523 30, #2527 and #2535 32, #2557 39, of which ~17 min were gaps between its script calls).

**1.3 The default run was split by project against the role file ("never split it"): 22 runs (3/9/10), growing.** #2405, #2425, #2445, #2455, #2472, #2478, #2479, #2480, #2498, #2499, #2503, #2505, #2506, #2510, #2517, #2548, #2570, #2579, #2580, #2581, #2584, #2587. No run reports a failure caused by it. Gains stated: 1421 → 828 s (#2405), ~19 → 14 min (#2455), "about a third" less (#2472), to a third (#2505), more than halved (#2503), 26 → 13 min (#2584), 11 min in two lanes (#2517). Advice given: one Release build first; Analyzer in one lane and Tooling first in the other; at most three projects at once on 4 cores and 15 GB. Reason given in several: the maintainer or the session's instructions asked to split slow commands.

**1.4 Serial roles that overlapped without harm: 18 runs (5/5/8).** Spec checker beside the auditor in a repair round: #2402, #2433, #2480, #2490, #2513, #2528, #2579, #2587, #2552. Cleaner beside the spec checker: #2486, #2512, #2517. Validator beside a repair audit: #2461, #2477, #2425, #2423, #2570. Validator beside the spec checker: #2408 (no spec diff). Savings "several minutes per round" (#2402), ~4 min (#2423).
**The validator started before the audit's verdict was wasted in 6 runs (0/1/5):** #2465, #2506, #2518, #2560, #2562 (five runs, one stopped, three repeated), #2584 (two stopped, ~15 min). Any finding under `src/` or `tests/`, also a comment, discards it. So: overlap spec checker and auditor, and the validator only with the audit *of a repair*.

**1.5 The architecture project runs in full in nearly every writing role's spawn: 9 runs name it (5/2/2).** #2366, #2374 (6×), #2378 (5×, ~8 min), #2383 (20×), #2384 (~100 s each), #2459 (6×, 695 s), #2474 (10×), #2530, #2532.

**1.6 Merges of a moving `main`: ~26 runs with real work (7/13/7), peak in W2.** Heaviest: #2452 (seven merges), #2454 (conflicts after publishing cost ~16 spawns and `main` was red), #2486 (two merges, ~80 min of role time), #2487 (15 conflicting files), #2451, #2453 (spec author 35 min), #2511 (three merges), #2567 and #2572 (three each). Causes: several open runs on documentation comments, tabs, and comment spacing at once; one-line rows every spec change edits (`Uses`, requirement ledger).
- Requirement-ID collisions: 5 runs (3/1/1): #2308, #2383, #2402, #2458, #2511. None since the coordinator assigns numbers (12-31); answers came "within minutes" (#2562, #2574).

**1.7 Small diffs that paid a full default run: 13 (12/1/0).** Markdown-only #2348 (17 min), #2349 (33 min): done by #2350. Still paid: one test file or comment-only edit (#2384, #2396, #2404, #2408, #2409, #2424, #2438, #2473), tooling-only diffs (#2354, #2385, #2395: 13 of 16 min in projects that cannot reach the change).

**1.8 Environment.**
- SDK host `builds.dotnet.microsoft.com` blocked: 6 runs, 12-22/23 only (#2440–#2445); each lead fetched the SDK another way. Stopped.
- Sessions started without the repository, so roles could not be spawned and a second session took over: 9 runs, 12-23/24 only (#2457–#2463, #2466, #2468). Stopped.
- Usage limits interrupted a role: 9 runs, 12-23/24 only (#2451, #2453, #2454, #2458, #2462, #2463, #2464, #2467, #2468); agents were continued without loss, except one validator run that started again (#2463).
- One run each: a role wrapped `apply-fix.sh` in its own `flock` and waited for itself ~10 min (#2511); two hung experiment runs ~20 min (#2427); `apply-fix.sh` sweeps ran out of memory (#2486, #2489; fixed by #2547); six Release builds lost to IDE0061 (#2373, fixed by #2387).

**1.9 Several roles build the same throwaway implementation: 10 runs (2/5/3).** #2549 (four prototypes, three of ~40 min), #2468 (three clones), #2455 (12 min of full tests on the option that was not recommended), #2453, #2480, #2445, #2423, #2431, #2546, #2548. The single skeptic prototype is praised (#2423, #2445, #2453: it found the affected tests, costs, and defects before tests existed); the repetition is the waste.

## 2. Cost
- **Most expensive spawns named:** the skeptic, the first full audit, and the first test implementer share the top in almost every behavior run (growth 150–320k tokens each); the full spec draft follows. Largest named: test implementer 640k cache write (#2382), ~500k (#2309); auditor ~446k (#2560); skeptic 312k and auditor 323k (#2545).
- **Production size does not set the cost.** One condition: #2460, #2468, #2472, #2548; two lines: #2537; three lines: #2580; 12 lines: #2525; ~30 lines with 3 rounds: #2467.
- **The spec author is the most re-spawned role.** 13 times #2546, 11 #2451, #2511, #2566, 10 #2309, #2496, #2506, 9 #2490, #2567, 8 #2382. 1.45M tokens of cache writes in nine spawns (#2567). Cause: one fresh spawn per answer batch, amendment, and wording finding; at least 21 notes give "earlier agent large, cache cold" as the reason.
- **Answers that arrive one batch at a time multiply it:** each late batch costs a spec author, often a test implementer and an implementer (#2309, #2431, #2490, #2524 with ~14 of 46 spawns on `[GeneratedCode]`, #2546).
- **Conditions built and then replaced by one refusal:** #2546 (three sets of conditions), #2562 (190 test cases and most code deleted; two rounds and three audits avoidable), #2481 (630 lines removed; twelve audit findings on one line of text), #2581 (condition decided four times), #2571 (requirements 8–13 written and taken out).
- **Lead reads:** #2406 (docs run of two roles): the lead's required reads cost more than either role. `squad/lead.md` grew from 38.9 kB (previous review) to 44.0 kB.

## 3. Roles
- **Spec author (large, medium effort).** Good: shape questions first, examples run. Weak, recurring:
  - the change doc's lists are incomplete (*Affected requirements*, *Visible output changes*, Fix All, `Decisions`): ~20 runs (2/11/7), see 5.
  - sentences that promise more than holds ("the fix is offered for every other input", overview sentences, a `Why:`): ~14 runs (6/3/5): #2409, #2411, #2420, #2427, #2428, #2437, #2467, #2489, #2501, #2538, #2567, #2572, #2580 (both rounds), #2587 (both rounds).
  - a requirement still written as a list although the role file asks for the cause (#2534, #2566, #2545).
- **Skeptic (large, high effort).** The most often praised role. It narrowed or widened issues rightly (#2374, #2396, #2405, #2574 from two fixes to eleven, #2423, #2460, #2570). Missed, found later: conditional directives (#2509, #2584), syntax errors inside a parent (#2551), typographic quotes (#2532), skipped text (#2539, #2562), the neighbour behind a moved tag (#2490), rename fixes and the layout-only mode (#2528).
- **Test implementer (large, medium effort).** Wide matrices. Weak:
  - tests the implementer rightly disputed: 16 runs (7/3/6), e.g. six tests in #2423, three in #2583; cause: expected text taken from a wrong spec example or from assuming what a fix leaves alone. Three W3 runs met the same helper that applies the first fix only (#2580, #2581, #2583).
  - existing tests with the old output missed by a text search: 12 runs (6/3/3): #2309 (30 tests), #2382 (19), #2445 (72 affected, most missed), #2384, #2423, #2425, #2451, #2465, #2495, #2517 (fixtures built from fragments), #2562, #2574.
  - more than 10 data rows per test (RH2010): 6 runs, all W3.
  - conditions without an isolating test, found by the auditor's mutations: 7 runs (0/4/3): #2452, #2464, #2477, #2487, #2528, #2568, #2584.
- **Implementer (large, medium effort).** Few production findings. Recurring: a private copy of a shared helper (section 5), a quadratic read (section 5), a Release-only error passed on because it builds Debug (#2453, #2480; and the `.editorconfig` case #2373). One run each: reported a project as run although it had not finished (#2431); deleted a branch as unreachable by reading (#2506). `git stash` in the shared tree: #2354, #2388; none after 12-21.
- **Cleaner (medium, low effort).** Four small slips, one run each: an unchecked claim (#2354), a force-added `timing.log` (#2307), whole test projects run again (#2552, #2401). Skipped after Markdown-only or test-data repairs in over 20 runs without harm.
- **Spec checker (medium, medium effort).** Finds 68 of ~179 first causes, nearly all text. Missed once and found on its second pass: #2587. Its finding "no new test" for an updated tagged test was wrong (#2535).
- **Auditor (large, high effort).** Finds the real defects: safety rails (#2442, #2487, #2509, #2511, #2532, #2546, #2584) and cost. Generated sweeps are what finds them (#2431, #2458, #2498, #2528, #2532, #2574). Weak: named two of five places that state one rule (#2465); missed in the first audit what the second found (#2431, #2443).
- **Reduced audit:** used in #2365 without harm; no note complains.
- **Validator (small, low effort).** The tier is not blamed for results. Process slips: no time limit (1.1), idle gaps of 17 min (#2557), a handover without `[skip ci]` and a push of its own (#2525).
- **Issue manager:** `flock` wrap (#2511). **Lead:** merge not finished before the next spawn (#2458, #2496), wrong SHA in prompts (#2350), a visible output decided alone (section 4), a message to the wrong agent (#2562).

## 4. Stops and questions
**4.1 Number.** 100 of 164 runs stopped, ~249 stops. 23 runs asked 10 or more questions: #2431 and #2562 (21), #2481 (~23 in six batches), #2309 (19), #2452 and #2487 (18), #2382 (17), #2570 (16), #2511 (15), #2383, #2490, #2524, #2567, #2571 (14), #2423, #2545, #2546, #2566 (13) and others. Most stops: #2431 (10), #2309 (~8), #2546 (7), #2383, #2481, #2490, #2567, #2571 (6). The escalation rule "ask unless an example decides it" (#2349, 12-20) is the base; #2571 says of four of its stops that each "followed the rule" and nothing asked whether the class was worth deciding.

**4.2 A later batch held neighbours of an earlier answer: 21 runs (4/8/9), not falling.** #2309, #2376, #2382, #2425, #2431, #2440, #2442, #2464, #2486, #2490, #2495, #2498, #2510, #2524, #2526, #2545, #2546, #2549, #2567, #2571, #2573. Reasons given:
- an option drew a boundary but not every construct had a row (#2376, #2464 six cells of one `#if` table in three batches, #2567, #2573, #2579);
- the question's list came from the issue or a title search, not the code (#2440 missed RH6002, #2442 missed RH5104, #2524, #2572);
- an answer opened a new surface whose failure modes were not listed (#2510: every way `.editorconfig` can fail, three more stops; #2382: reason texts);
- the number of blank lines or the line behind a moved token was not stated (#2498, #2490).

**4.3 A visible output first filed as an internal choice or decided by the lead: 8 runs (1/4/3).** #2425, #2442 (wrong fact), #2443, #2444, #2481, #2524, #2540, #2545. Each cost a stop of its own; #2540 and #2545 ask for the same check in the same words.

**4.4 Files with a syntax error: 6 runs, all W3, always answered the same way (not reported, or refused).** #2545 Q13, #2551 Q6–7, #2562 Q13, Q15, and Q21, #2571 Q8–14, #2579 Q7, #2587 Q3. SHARED-JOIN-002 states it for its rules; #2578 asks it for all. Cost in #2571: four stops and at least five spawns.

**4.5 Texts, titles, and basics of a new rule asked late: 5 runs (2/0/3):** #2382, #2428, #2555, #2567, #2570; always answered as drafted.

**4.6 Questions a precedent answers.**
- Recorded round answers with the agent footer, asked again or looked up: 12 runs (8/1/3): asked again #2376, #2382, #2383, #2402, #2467, #2508, #2517, #2536; treated as no answer #2377; accepted after a lookup in the coordinator's log #2384, #2409, #2425. The recorded answer was confirmed each time except in #2383 and #2536, where the maintainer reshaped it.
- "As the sister rule": titles, severities, indentation (#2545 Q8–9, #2551 Q4–5, #2587 Q7, #2555 Q7). All as recommended.
- Good example: the principle recorded in #2546 ("what cannot be formatted safely is not formatted, braces are a service") decided every question of #2556 and #2557, without a stop.

**4.7 Standing answers ("no further questions, take the recommendation"): 8 runs (0/2/6).** #2443 (after the 8th), #2481 (6th batch), #2506 (after batch 2), #2526 (4th), #2524 (5th), #2532 (none came up), #2535 (with the first answers; five questions then taken by recommendation and listed in the PR), #2566 (4th stop). Related signs of fatigue: #2546 (asked how many more would come), #2562 (asked for an overview instead of 20 single questions), #2571 (asked why broken files are analyzed at all), #2511 (batch 1 had to be rewritten because the problem was not visible in it).

**4.8 Every answer that departed from the recommendation (40).**

| PR | Kind | Question | Recommended → answered |
|---|---|---|---|
| #2309 S3 | output | Constants, static, instance fields | option → own rule: three groups |
| #2309 S4 | output | Two field-like events | option → own rule: same modifiers together |
| #2309 S5 | output | Directive in front of a member | option → C plus a blank line in front of `#if` |
| #2309 O1 | output | `#pragma` in front of a member | option → C, leave for now (reversed in #2495) |
| #2378 1, 2 | output | Mixed and discard-only deconstruction a declaration? | A no → B yes, declarations stand out |
| #2375 4 | output | Space with a comment in the label gap | option → own rule: a space on both sides |
| #2308 2.1 | output | Warning for an invalid configuration | warning → own rule: stop at once |
| #2308 3.5 | output | Code fixes with an invalid configuration | option → own rule: fixes never wrap |
| #2367 1 | output | Withheld-fix sentences on rule pages | A → A without the appended sentence |
| #2376 3 | output | `=>` behind a multi-line head | A → A, later not for `where` |
| #2376 4 | output | `=>` behind the last clause | B → own rule: below the clause |
| #2376 6 | output | The same per head kind | mixed, row by row |
| #2383 5 | output | Statement behind a label | A → C, braces under the label |
| #2423 2 | output | Parameter list next to a base list | A → A plus own rule: the base list gets its line |
| #2423 6 | output | Attribute arguments wrapped? | A → B, never |
| #2431 2.1 | output | Construct broken in part | A → B, one line or stacked |
| #2431 2.2, 2.4, 7 | output | `for` headers, tuples, code inside them | options → own rules: header on one line or one part per line; tuples on one line |
| #2431 8 | output | Chain around a braces line | A → B, stacked too |
| #2431 10 | output | `for` header with an empty part | → C, every part gets its line |
| #2431 13 | output | Operator with a number | A → B, like any other |
| #2440 3 | output | RH6002 next to a comment | option → own rule: comments are a rule of their own |
| #2442 1 | output | Blank line below a brace with a comment | A → wider: all shown lines |
| #2451 6 | output | Comment behind a comma | A → C, a space behind every comma |
| #2452 15 | output | Spaces behind a directive | A → B, one space |
| #2454 12 | process | Who repairs a red `main` | the causing run → this run |
| #2465 1.6 | output | Tuple types | option → own rule: never wrapped |
| #2490 9 | output | Element behind a moved end tag | option → own rule: a line of its own |
| #2496 6, 9 | output | Counted line breaks; `U+FEFF` | options → own rules: all that can change; no special code |
| #2536 1 | esc. 5 | Scope of the new brace rule | leave one brace unreported → report it |
| #2540 1 | esc. 4 | List pattern with a comment | partly → all four shapes, one without a fix |
| #2549 6 | output | List behind an empty statement | A → B, report and adjust the formatter |
| #2555 1 | output | Default limit of data rows | 20 → 10, for readability |
| #2575 1, 2, 6 | output, esc. 5 | Members beside an extension block | options → own rule by purpose; no double report; one exception |
| #2579 2 | output | Comment in front of `(` of an attribute | exception → no exception |

Besides these, #2375 1 and #2385 1 took the option with an addition; #2546 13 and #2571 14 answered with a principle and are marked "yes" in the notes.
**Pattern.** (a) About half are a rule of the maintainer's own, in 16 runs: the options described shapes, the maintainer decided by a principle. (b) Most of the rest choose the *uniform* option over the lead's exception: more reported, no special case for a number, comma, attribute, empty statement, or multi-line body. (c) Departures fall from 16 of 115 rows (W1) to 8 of 308 (W3). (d) **Escalation 10 is fixed:** 14 rows, all as recommended (previous review: 10 of 26 against), whether declared (#2382 4×, #2402, #2506, #2562, #2579) or not declared (#2376, #2383, #2487, #2489, #2535, #2545).

## 5. Repairs
**5.1 By cause** (a run counts in several)

| Cause | Runs (W1/W2/W3) | Where it could have been caught |
|---|---|---|
| Change doc or spec list incomplete | 20 (2/11/7): #2378, #2425, #2451, #2454, #2458, #2461, #2462, #2465, #2474, #2478, #2488, #2490, #2491, #2509, #2510, #2523, #2537, #2549, #2555, #2573 | spec author; IDs by a script or architecture test over the diff |
| Quadratic cost, recursion, or a cost test that cannot fail | 18 (0/11/7): #2431, #2440, #2442, #2443, #2444, #2452, #2462, #2464, #2467, #2487, #2495, #2509, #2513, #2524, #2528, #2534, #2566, #2572 | implementer and test implementer (FC-046 is in the catalog); two roles had reported "not measured" in #2495 |
| A sentence that claims too much | 14 (6/3/5), list in section 3 | spec author, by running the sentence on both sides |
| A private copy, second owner, or wrong owner (FC-015) | 13 (6/3/4): #2307, #2354, #2382, #2387, #2433, #2434, #2464, #2468, #2479, #2512, #2535, #2571, #2573 | implementer; test implementer for test helpers (#2387, #2433, #2434); the register already named it in #2512 |
| A class narrowed or modeled first, refused by its cause later | 12 (3/4/5): #2350, #2376, #2402, #2442, #2451, #2481, #2501, #2524, #2546, #2562, #2566, #2581 | lead's decision at the first finding |
| Existing tests pinned the old output | 12, section 3 | test implementer, by a trial run instead of a text search |
| Conditions without a test | 7, section 3 | test implementer, by mutating each new condition |
| Missing requirement tags | 3: #2456, #2517, #2560 (too many) | test implementer |

Shape-by-shape audits still occur but less often: three or more rounds in 20 runs (4/9/7), against "a class by shape" in 16 of 67 notes before. The remaining cases are mostly code that models another build, the compiler, or broken code.

**5.2 Validator-caused failures, one by one (11 runs, and #2566 in the lead's own run)**

| PR | What failed | Could a focused run catch it |
|---|---|---|
| #2351 | self-hosting scan after a new project reference (repair round) | self-hosting rows |
| #2423 | 3 tooling rows, 1 formatter row, after the audit | one full run after the implementer |
| #2425 | CLI end-to-end test with a tight spread | CLI project |
| #2451 | RH6021 formatter test in the analyzer project | `*FormatterTests` classes |
| #2465 | tooling test, six wrapped-tuple cases | Tooling project |
| #2479 | line-count rows: `[GeneratedRegex]` in a test helper (CS8795) | line-count rows, ~1 min |
| #2487 | a new cost test at its bound (16.7 against 16) | repeated runs |
| #2546 | formatter test brought in by a merge of `main` | the merged commits' test classes |
| #2562 | one intermittent tooling test (#2565), one formatter fixture with a syntax error | formatter project |
| #2570 | RH2010 on 13 methods (the lead had widened the filter) | RH2010 row |
| #2591 | nine analyzer cases under another Roslyn version | full run; tooling lane has none before the audit |
| #2566 | RH2010 on five methods, in the lead's own run | RH2010 row |

Five to six of them (#2423, #2425, #2451, #2465, #2562, perhaps #2546) are regressions in a project or class outside the focused runs. That is the risk P1 of the last review named; such failures were ~0 before. Each came after the audit and cost a round of several roles.

**5.3 CI-caused failures, one by one (8 runs)**

| PR | What failed | Local check |
|---|---|---|
| #2391 | `selfhosting`: `BuildConfigurationTests` (shared props) | none in the default run |
| #2402 | SonarCloud test step, trace output order | already fixed on `main` |
| #2480 | SonarCloud S2583, false positive | the pinned analyzer lacks the rule |
| #2487 | SonarCloud S2583, false positive | the same |
| #2511 | SonarCloud S2259 | the same |
| #2562, #2573, #2584 | `selfhosting`: RH2010 on test methods | the line-count rows leave RH2010 out |

`main` itself was red once: two green pull requests merged one after the other (#2454).

## 6. Suggestions and their status
Checked against this branch. Runs that only show the problem are not counted here.

### 6.1 Made by three or more runs
| # | Suggestion | Runs | Status |
|---|---|---|---|
| S1 | Allow (or script) splitting the default run by project over one build | 16 (2/7/7): #2405, #2445, #2455, #2472, #2478, #2480, #2498, #2503, #2505, #2517, #2526, #2548, #2570, #2580, #2581, #2584 | **open**: `roles/validator.md` *Run* still says "never split it"; `scripts/test.sh` runs serially |
| S2 | Name the time limit of the validator's background run (≥ 30 min), or resume from finished projects | 14 (7/2/5): #2393, #2396, #2400, #2404, #2413, #2419, #2433, #2456, #2499, #2526, #2527, #2538, #2547, #2583 | **open**: `roles/validator.md` *Run* names none |
| S3 | Ask the whole table at once: every construct, both lines, every failure mode, the count of blank lines | 12: #2309, #2376, #2382, #2464, #2490, #2495, #2498, #2510, #2549, #2567, #2573, #2579 | **partly**: `lead.md` 5 (*Neighbours*), `asking-the-maintainer.md` (*Both sides of a boundary*) exist; no table duty |
| S4 | Focused architecture run for text-only edits | 7: #2374, #2378, #2383, #2384, #2459, #2474, #2530 | **open**: the role files ask for `--project architecture`; a filter stands only in `roles/spec-checker.md` check 4 |
| S5 | New failure-class axes | 9: directive needs a line break (#2442), element without a token (#2466), replaced Fix All provider keeps its scopes (#2479), caches blind cost tests (#2462, #2464), run new reports next to `#if` (#2509), `*/` directly behind a tag (#2530), typographic quotes (#2532), skipped text (#2539) | **open**: none found in `failure-classes.md` |
| S6 | Spec checker and auditor at the same time in repair rounds (also validator beside a repair audit) | 8 (4/2/2): #2402, #2408, #2423, #2433, #2461, #2490, #2528, #2579 | **open**: `lead.md` 7 and `repairs.md` give a serial order |
| S7 | Run whole formatter, CLI, and tooling tests (or `*FormatterTests`) once when a formatter change reaches widely, before the audit | 7: #2309, #2423, #2425, #2451, #2465, #2517, #2562 | **open**, and against `roles/implementer.md` 7 and `roles/test-implementer.md` ("never a whole project") |
| S8 | Add RH2010 (or every analyzer row) to the validator's self-hosting rows | 6 (all W3): #2562, #2566, #2570, #2571, #2573, #2584 | **open**: `scripts/README.md` *The line-count rows* filters RH2008 and RH2111, and itself says every row costs about the same. Related: self-hosting rows on `*.csproj` or `scripts/` changes or a new rule (#2351, #2391, #2479, #2555, #2568) |
| S9 | A recorded maintainer answer on an issue must count (marker, coordinator log, or change doc) | 6: #2383, #2409, #2425, #2508, #2517, #2536 | **open**: `sdd/policy.md` *Issue intake* still calls every footer comment a proposal, and `coordinator.md` writes every comment with the footer |
| S10 | Mutate every new condition or guard once, and name its test in the handover | 6: #2452, #2477, #2487, #2528, #2568, #2584 | **open** in `roles/test-implementer.md` and `roles/implementer.md` |
| S11 | Refuse by the widest cheap check first; ask the class or the principle with the first or second question | 6: #2451, #2501, #2546, #2562, #2571, #2581 | **partly**: `findings.md` *Refuse by the cause* covers audit findings in code, not first drafts, spec text, or questions |
| S12 | Generated sweep or trial change before the tests, kept as a tool | 6: #2431, #2445, #2458, #2488, #2528, #2583 | **open**. Opposite side, one trial shared by the roles: #2468, #2549 |
| S13 | Verify a question's claims and lists before asking (run the sentence, derive the list from the code) | 6: #2428, #2440, #2442, #2524, #2538, #2572 | **partly**: `lead.md` 5 *Reachable "after" outputs* covers code outputs only |
| S14 | `apply-fix.sh` and `compile-fixture.sh`: mixed line endings (#2407), file-based programs (#2519), documentation mode (#2574), several rules per call (#2552) | 4 | **open**; memory (#2489) done by #2547 |
| S15 | Ask of every internal choice "is a diagnostic or fix different under the alternative?" | 4: #2443, #2444, #2540, #2545 | **open**: not in `roles/skeptic.md` |
| S16 | A way to retire a register entry whose shape is decided or whose component is gone | 4: #2488, #2550, #2552, #2572 | **open**: `deferred/README.md`, *No entry is dropped without the maintainer* |
| S17 | Markdown-only diffs skip the full run | 2 in W1 (#2348, #2349) | **done**: `validator.md`, build-free case (#2350). Left: tooling-only diffs #2385, #2395; comment-only #2404 |
| S18 | Run merges of `main` at stated points, and look at open pull requests for the same files | 6: #2452, #2462, #2463, #2486, #2487, #2556 | **partly**: `coordinator.md`, *Runs and the dependency graph* keeps runs on a shared file apart; `lead.md` 6 merges before the audit only, and states no order for a conflict across specs, tests, and code |
| S19 | Reserve or check requirement IDs early | 3: #2383, #2402, #2511 | **done**: `lead.md`, *Numbers from the coordinator* (#2563) |
| S20 | SDK fallback when the installer host is blocked | 3: #2441, #2444, #2445 | **open** in `scripts/lib/dotnet-env.sh`; no run since 12-23 needed it |
| S21 | Prove comment-only or wording edits outside C# as text: XML (#2386), `.claude/` bodies (#2432), dead code (#2441) | 3 | **open** |
| S22 | Check the change doc's lists by script or test: against the diff (#2487, #2537), against the questions asked (#2570) | 3 | **open**: no architecture test reads *Affected requirements* |
| S23 | Run an affected fix, or compare with `main`, before a change doc claims an output (also "unchanged" claims) | 6: #2375, #2402, #2478, #2498, #2506, #2550 | **partly**: `roles/spec-author.md` 7 and 8 run examples, not "unchanged" statements |
| S24 | Timing-log prefix in prompts | 2 in W1: #2348, #2352 | **done**: `lead.md` 4 |

### 6.2 Made by two runs
- Texts and basics of a new rule asked in the first batch: #2555, #2567. Open. Implementer ends with a Release build: #2453, #2480. Open (`implementer.md` 2 builds Debug).
- Implementer may write the code-owner cell for a type it added or renamed: #2392, #2461. In the text already (`implementer.md` 5), but see section 7.
- Skip the lead's Release build before the audit in the build-free case: #2365, #2432. Open (`lead.md` 6, step 3). A lane or step for a measurement: #2351, #2414. Open.
- On publishing, search open issues that name a changed requirement: #2408, #2473. Open.
- Name the alternative to `git stash`: #2354, #2388. Partly (`squad/README.md` names a worktree; the role file does not). Finish a merge of `main` before spawning: #2458, #2496. Open.
- Search existing tests by construct, not by tag: #2384, #2517 (fragments). Partly (`coverage-first.md` names the construct). Skip the cleaner when nothing was reformatted or only test data changed: #2401, #2467. Open. A role removes and stops only what it created, with its own scratch directory: #2524, #2560. Open.
- The helper `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` should say it applies the first fix only: #2580, #2581. Not checked in the test code. Diff of the repository's own files, or the first build's output, shown to the maintainer early: #2431, #2481. Open.
- Skeptic keeps drafted labels, or hands over the corrected question: #2471, #2587. Partly (`lead.md` *Stable labels*). Skeptic in the tooling lane when a process rule or the Roslyn version is in question: #2420, #2591. Open.

### 6.3 Single suggestions worth a look
Overview by behavior with more than about eight answers (#2562); question numbers running through a run (#2549); ask a new rule's purpose first (#2575); state what an option must predict (#2481); cost tests compare one large with many small inputs (#2444) and run ~20 times (#2487); architecture test that every `AnalysisCostVerifier` class has the `Cost` category (#2534); one requirement ID per line in `Uses` (#2508); never wrap a script in `flock` (#2511); exact file lists when work is sliced (#2560); stack-overflow reports retried under a small `ulimit -s` (#2368); a pull request under repair goes back to draft (#2454); validator's calls in one background command (#2557); local SonarAnalyzer 9.32 run for S2583 (#2487); a Code Fix row makes a prose sentence redundant (#2367).

## 7. Topic notes, conflicting rules, misread or long text
**Topic notes:** none; all 164 notes are runs.

**Rules that conflict or do not fit**
- "Never split" (`validator.md`) against the instruction to run slow commands in parallel: 22 departures, each recorded as a decision.
- "No agent-footer comment is an answer" (`policy.md`) against the coordinator, which records answers only that way: 12 runs.
- "Never a whole project" (`implementer.md`, `test-implementer.md`) against formatter changes that reach every test project: 5–6 validator failures after the audit.
- A green Release build before every audit (`lead.md` 6) against the build-free case: #2365, #2432.
- `.claude/**` Markdown counts as behavior, so one wording fix is a full repair round: #2432.
- The tooling lane has no spec author although its diff may hold spec text (#2438), no skeptic although it may choose between rules (#2420), and no full run before the audit although a toolset change alters output (#2591).
- "Cleaner runs after every repair" (`cleaner.md`, `repairs.md`) against over 20 recorded skips.
- `00-lead.md` or the change doc for a case an answered pattern decides: #2523 chose the wrong one and paid a round.

**Misread**
- Code owners: `implementer.md` 5 tells the implementer to name its new type in the spec, yet #2392, #2440, #2461, and #2571 spent a spec-author spawn on it.
- Answered pattern: the lead extended a list marked complete (#2425) and answers about other rules (#2458, decided three times).
- Continue or fresh: the cold-cache number (50k) is exceeded by nearly every spec author, so "fresh" is the normal case and the table rarely continues anyone.
- `coverage-first.md`: an updated tagged test was reported as missing (#2535).

**Too long:** only #2406 measures it. No note reports a compaction problem. The process text was not otherwise criticized for length.
