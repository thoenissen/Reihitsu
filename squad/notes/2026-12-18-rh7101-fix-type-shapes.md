# rh7101-fix-type-shapes

| | |
|---|---|
| Date | 2026-12-18 |
| Run | issue #1835 |
| Pull request | #2324 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Offer the RH7101 fix when a refused shape stands elsewhere in the type (reverses the earlier answer A to question 8 of the binary-operator-comment change) | A | yes |
| 2 | 10 | Declare a combined field that shares a line with another member unsupported | B (do not declare) | yes |

## Cost

One stop (batch 1, two questions). Two repair rounds, both on text: round 1 (spec and doc comment overstated which query form context fixes ask; form leftovers in the cleaner's file split), round 2 (an architecture finding: the same rule restated in six places, one copy drifted). A comment-only fix after the passing audit was proven text-only. The test implementer (281k context growth), the auditor's first pass (209k), and the skeptic (203k) were the expensive spawns. The cleaner's split of `ReihitsuFormatter` into a partial class for RH2111 produced most of the low-severity follow-on findings.

## Usage

Session `b32996da-db90-5f74-ae80-f2c4ca999410`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 20 | 66 | 129 | 29.472 | 3.035 | 9.455.490 | 165.268 | 0 | 165.268 | 61.984 | 137.259 | 0:11:39 |
| spec-author | 1 | a19fd8ed9ff57b5b8 | Spec author for #1835 | large | medium | 1 | 52 | 104 | 55.766 | 26.247 | 5.958.392 | 173.469 | 173.469 | 0 | 14.443 | 165.931 | 0:11:14 |
| skeptic | 1 | a1bfe680566ea1058 | Skeptic for #1835 | large | high | 1 | 47 | 94 | 61.154 | 37.973 | 5.806.136 | 217.463 | 217.463 | 0 | 14.033 | 203.432 | 0:10:08 |
| spec-author | 2 | a6126bf120f0d8817 | Spec author: record answers | large | medium | 1 | 10 | 20 | 4.805 | 452 | 293.126 | 35.450 | 35.450 | 0 | 14.682 | 27.673 | 0:05:58 |
| test-implementer | 1 | a14b73ed109b75fb5 | Test implementer for #1835 | large | medium | 1 | 84 | 168 | 106.279 | 32.830 | 15.527.151 | 288.552 | 288.552 | 0 | 14.454 | 281.005 | 0:19:52 |
| implementer | 1 | a294996aff82d0270 | Implementer for #1835 | large | medium | 1 | 40 | 80 | 30.841 | 10.565 | 3.327.803 | 242.254 | 242.254 | 0 | 14.466 | 115.935 | 0:26:55 |
| cleaner | 1 | a9a0fed8fe929e2b3 | Cleaner for #1835 | medium | low | 1 | 10 | 20 | 3.758 | 310 | 223.251 | 35.772 | 35.772 | 0 | 14.463 | 21.311 | 0:04:08 |
| spec-checker | 1 | a54b56c7f327d6316 | Spec checker for #1835 | medium | medium | 1 | 11 | 22 | 4.793 | 530 | 390.921 | 51.994 | 51.994 | 0 | 13.983 | 38.013 | 0:04:40 |
| auditor | 1 | a98785da88ef650aa | Auditor for #1835 | large | high | 1 | 50 | 100 | 49.811 | 31.016 | 6.730.348 | 216.122 | 216.122 | 0 | 14.059 | 208.506 | 0:08:17 |
| spec-author | 3 | a8edf9e025c80b8f9 | Spec author repair round 1 | large | medium | 1 | 14 | 28 | 6.626 | 798 | 504.303 | 45.906 | 45.906 | 0 | 14.572 | 38.239 | 0:04:58 |
| cleaner | 2 | a248e300826304509 | Cleaner repair round 1 | medium | low | 1 | 8 | 16 | 4.639 | 177 | 208.055 | 29.302 | 29.302 | 0 | 14.675 | 21.533 | 0:01:46 |
| spec-checker | 2 | a8335a35170c30665 | Spec checker repair round 1 | medium | medium | 1 | 8 | 16 | 2.160 | 108 | 179.324 | 27.570 | 27.570 | 0 | 14.036 | 19.980 | 0:02:28 |
| auditor | 2 | a25085664e9873c69 | Auditor repair round 1 | large | high | 1 | 25 | 50 | 18.830 | 7.197 | 1.588.271 | 92.944 | 92.944 | 0 | 14.133 | 85.254 | 0:04:09 |
| spec-author | 4 | ac06a41882e24a6a9 | Spec author repair round 2 | large | medium | 1 | 9 | 18 | 3.770 | 250 | 237.342 | 37.353 | 37.353 | 0 | 14.665 | 22.690 | 0:02:31 |
| cleaner | 3 | a44945a58ec31ec47 | Cleaner repair round 2 | medium | low | 1 | 7 | 14 | 4.192 | 147 | 138.267 | 19.836 | 19.836 | 0 | 14.841 | 11.901 | 0:01:30 |
| spec-checker | 3 | a53ff264d808d1d52 | Spec checker repair round 2 | medium | medium | 1 | 6 | 12 | 2.357 | 114 | 123.117 | 35.892 | 35.892 | 0 | 14.012 | 21.882 | 0:03:58 |
| auditor | 3 | aa776459c054d0fb0 | Auditor repair round 2 | large | high | 1 | 12 | 24 | 13.103 | 5.325 | 461.020 | 64.098 | 64.098 | 0 | 14.130 | 49.970 | 0:02:18 |
| cleaner | 4 | a1dcc4a80c10ab7ab | Cleaner comment fix after audit | medium | low | 1 | 6 | 12 | 3.246 | 0 | 111.740 | 27.403 | 27.403 | 0 | 14.588 | 12.817 | 0:00:42 |
| validator | 1 | a3b17aa33cb1e9270 | Validator for #1835 | small | low | 1 | 9 | 18 | 3.629 | 510 | 186.895 | 97.842 | 97.842 | 0 | 13.969 | 22.883 | 0:21:13 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 409 | 815 | 380.457 | 155.688 | 49.889.382 | 1.578.879 | 1.413.611 | 165.268 |
| medium | 56 | 112 | 25.145 | 1.386 | 1.374.675 | 227.769 | 227.769 | 0 |
| small | 9 | 18 | 3.629 | 510 | 186.895 | 97.842 | 97.842 | 0 |
| **Total** | 474 | 945 | 409.231 | 157.584 | 51.450.952 | 1.904.490 | 1.739.222 | 165.268 |

## Time

Spawn durations: see the `Duration` column above; the longest were the implementer (0:26:55), the validator (0:21:13), and the test implementer (0:19:52).

From the timing log (15 lines; incomplete — the implementer, the cleaners, the validator, and later spec-author and spec-checker passes wrote no lines, although their handovers report builds and test runs):

- Builds: 4 Release builds, all `success` — lead 3 (154 s), auditor 1 (56 s).
- Test runs: architecture 6 full (spec author 1, 126 s; test implementer 5, 161 s); analyzer 3 focused (test implementer, 106 s); formatter 3 focused (test implementer, 44 s).

## Decisions taken

Nine. Worth the maintainer's eye: row 2 and 3 (rare shapes, fix withheld for a refused shape on the declaration's own line and among the type's own tokens), and row 6 (the spec was narrowed to what RH5111, RH3208 and the fluent-chain fixes ask, instead of moving those fixes to the two-node query).

## Suggestions

- Several roles did not write to the timing log despite `README.md`, *Rules for every role*; the validator's 21-minute run is missing entirely. The role files could repeat the prefix in their command examples.
- The cleaner's partial-class split for RH2111 copied the main file's usings and summary wholesale, which cost two audit findings across two rounds; the cleaner's role file could say that a file split carries only the usings and docs the new part needs.
