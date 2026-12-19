# attribute-list-interior-comment

| | |
|---|---|
| Date | 2026-12-19 |
| Run | issue #2063 |
| Pull request | #2337 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | 10 (with the shape question) | Place an attribute list with a comment or directive between its brackets like every other list (A), or declare the shape unsupported (C)? | A; fall back to C if A turns out costly | Yes (A), with a condition the maintainer added |

## Cost

- One stop: the shape question from the first spec-author pass, asked as escalation 10 together with the rare-shape A/B choice the lead decided itself. The A-vs-B part was a rare shape (no corpus hit), so only the declaration option reached the maintainer.
- The maintainer's fallback condition ("C if costly") was read by the lead as: more than a cheap check, escalation 9, or a repeated audit class. A needed only the removal of one existing skip in two places (8 lines), so C was not taken.
- Spec author spawned four times: shape question (01), full draft (02, fresh because 01 was large and cold), skeptic amendment (04), and a small change-doc amendment (06) for two outputs the test implementer found that the change doc did not name (RH5111, union/struct).
- One repair round: the auditor found one weak formatter test (FC-017). Repair: test implementer, cleaner, spec checker, auditor on the delta — all small.
- Expensive parts: spec author 02 (~220k context growth, 23 min), test implementer 05 (~320k growth, 20 min; 27 test files touched across 15 placement rules), skeptic 03 (~186k). The full analyzer test project dominates wall time (~12–13 min per full run, run twice: implementer Debug and validator Release).

## Usage

Session `8c482793-0ad2-5bbe-bb54-208c56fccf85`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 18 | 69 | 137 | 29.121 | 3.325 | 9.899.758 | 153.968 | 0 | 153.968 | 68.765 | 125.260 | 0:10:28 |
| spec-author | 1 | a1bf6f8fc517c9067 | Spec author for issue 2063 | large | medium | 1 | 32 | 64 | 23.390 | 10.420 | 2.439.009 | 115.117 | 115.117 | 0 | 15.372 | 99.747 | 0:06:15 |
| spec-author | 2 | a7b4aec1f7291ccee | Spec author full draft 2063 | large | medium | 1 | 88 | 176 | 67.207 | 28.771 | 13.015.789 | 234.930 | 234.930 | 0 | 15.510 | 219.422 | 0:22:59 |
| skeptic | 1 | a719b6740739f7569 | Skeptic for issue 2063 | large | high | 1 | 63 | 126 | 59.952 | 33.840 | 7.893.455 | 200.522 | 200.522 | 0 | 14.844 | 185.680 | 0:16:25 |
| spec-author | 3 | a691e594e053b382a | Spec amendment 2063 | large | medium | 1 | 26 | 52 | 15.860 | 2.902 | 1.354.518 | 77.355 | 77.355 | 0 | 15.418 | 61.939 | 0:06:19 |
| test-implementer | 1 | a4211b9061c89b9b6 | Test implementer 2063 | large | medium | 1 | 101 | 202 | 91.325 | 29.418 | 20.584.153 | 329.918 | 329.918 | 0 | 15.480 | 320.283 | 0:19:55 |
| implementer | 1 | ae7a8d632033d3362 | Implementer 2063 | large | medium | 2 | 19 | 38 | 7.656 | 570 | 666.245 | 149.506 | 149.506 | 0 | 15.424 | 39.005 | 0:22:18 |
| spec-author | 4 | a1c5c060d29fe1a00 | Change doc amendment 2063 | large | medium | 1 | 17 | 34 | 7.534 | 1.513 | 683.476 | 56.328 | 56.328 | 0 | 15.398 | 46.775 | 0:01:04 |
| cleaner | 1 | a7f4383af57e93d05 | Cleaner 2063 | medium | low | 1 | 6 | 12 | 1.683 | 33 | 95.060 | 20.974 | 20.974 | 0 | 15.371 | 5.605 | 0:02:29 |
| spec-checker | 1 | a663fd720aa74a41d | Spec checker 2063 | medium | medium | 1 | 7 | 14 | 4.406 | 852 | 205.956 | 47.697 | 47.697 | 0 | 14.893 | 32.806 | 0:02:33 |
| auditor | 1 | afb0e1a3b983f7b2d | Auditor 2063 | large | high | 1 | 50 | 100 | 41.643 | 23.244 | 6.513.631 | 210.452 | 210.452 | 0 | 14.961 | 195.493 | 0:09:45 |
| test-implementer | 2 | a72336fb46b7019d0 | Test repair 2063 | large | medium | 1 | 13 | 26 | 5.743 | 920 | 341.701 | 40.015 | 40.015 | 0 | 15.413 | 24.604 | 0:01:33 |
| spec-checker | 2 | a860bb63231332efa | Spec check repair 2063 | medium | medium | 3 | 7 | 16 | 2.095 | 117 | 175.448 | 34.161 | 34.161 | 0 | 14.939 | 19.224 | 0:00:16 |
| cleaner | 2 | aa24ded53c5c38013 | Cleaner repair 2063 | medium | low | 1 | 4 | 8 | 1.301 | 0 | 60.480 | 23.357 | 23.357 | 0 | 15.392 | 7.967 | 0:02:01 |
| auditor | 2 | a0a47298541bba8fb | Auditor repair 2063 | large | high | 2 | 17 | 34 | 7.934 | 2.040 | 814.396 | 67.439 | 67.439 | 0 | 15.042 | 58.840 | 0:01:13 |
| validator | 1 | a10c5c6b8d11b4cab | Validator 2063 | small | low | 1 | 10 | 20 | 3.621 | 246 | 175.586 | 85.779 | 85.779 | 0 | 14.907 | 15.961 | 0:21:39 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 495 | 989 | 357.365 | 136.963 | 64.206.131 | 1.635.550 | 1.481.582 | 153.968 |
| medium | 24 | 50 | 9.485 | 1.002 | 536.944 | 126.189 | 126.189 | 0 |
| small | 10 | 20 | 3.621 | 246 | 175.586 | 85.779 | 85.779 | 0 |
| **Total** | 529 | 1.059 | 370.471 | 138.211 | 64.918.661 | 1.847.518 | 1.693.550 | 153.968 |

## Time

Spawn durations (from `scripts/usage.sh`): spec author 1 0:06:15, spec author 2 0:22:59, skeptic 0:16:25, spec author 3 0:06:19, test implementer 1 0:19:55, implementer 0:22:18, spec author 4 0:01:04, cleaner 1 0:02:29, spec checker 1 0:02:33, auditor 1 0:09:45, test implementer 2 0:01:33, spec checker 2 0:00:16, cleaner 2 0:02:01, auditor 2 0:01:13, validator 0:21:39; lead 0:10:28.

From the timing log (35 lines; several lines carry no role because the lead's prompts set only `REIHITSU_TIMING_LOG`, not `SQUAD_ROLE` — attributed here by time and handover):

- Builds: 5 (implementer Debug 69 s; cleaner 1 Release 64 s; lead Release after merging `main` 51 s; cleaner 2 Release 94 s; validator Release 56 s) — 334 s.
- Test runs by role: test implementer 1 — 11 runs (9 focused, 2 full architecture), 442 s; implementer — 6 runs (2 focused, 4 full: formatter, analyzer, CLI, architecture), 1184 s; cleaner 1 — 1 focused, 55 s; spec checker 1 — 1 full architecture, 105 s; test implementer 2 — 2 focused, 40 s; cleaner 2 — 1 focused, 7 s; validator — 8 runs (7 full projects, 1 focused self-hosting line-count), 1215 s.
- Full runs per project: analyzer 2, formatter 2, CLI 2, architecture 5, core 1, tooling 1, playground 1. Focused: formatter 10, analyzer 4, self-hosting 1.

## Decisions taken

11 rows. Worth the maintainer's eye: row 6/10 — the fixes that format a declaration through the formatter (RH5401, RH5419, RH5408, RH5412 family, RH5111) and the union/struct case change their output as an answered pattern of answer A; and row 2 — the 15 placement fixes are now offered on such a list (rare shape, decided by the lead).

## Suggestions

- The lead's role prompts should carry `SQUAD_ROLE=<role>` alongside `REIHITSU_TIMING_LOG`; five roles in this run left the role column empty, so the note's time attribution had to be reconstructed by timestamp.
- A spec author that tries its intended code change in a scratch copy writes that change into its handover (which file and which condition); every later role then has to state it ignored it. The role file could ask for the outcome only ("cheap: removes an existing skip, no new check") without naming the code.
