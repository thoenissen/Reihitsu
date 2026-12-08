# attribute-join-list-unwrap

| | |
|---|---|
| Date | 2026-12-08 |
| Run | issue #2148 |
| Pull request | #2167 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | A parameter list wrapped only by a line break behind a parameter's attribute list returns to one line | A | yes |
| 2 | output question | The same when the line break stands between two attribute lists of one parameter (merged) | A | yes |
| 3 | output question | A lambda's own `param:`/`typevar:` attribute list joined onto its line leaves the surrounding argument list on one line (auditor finding) | A | yes |

## Cost

- Stops: two — the shape-question batch (1, 2) before the full spec draft, and question 3 asked at once after the first audit.
- Repair rounds: two. Round 1: the spec checker found the merge's one-pass `]` cleanup unstated in FMT-STRUCT-029. Round 2: the auditor found the predicate wider than the requirement (a lambda's own `param:`/`typevar:` list), decided by question 3, plus a stale comment; then a text-only cleanup proven with `verify-text-only.sh`, no third audit.
- Roles spawned more than once: spec author seven times (shape question, full draft, skeptic corrections, a change-doc test list, two repairs, a text cleanup) — the first agent was retired at 90k growth on a cold cache, every later pass was fresh; test implementer three times (matrix, disputed tests plus the two-pass class, 3A pins); implementer twice (the fix, then the two-pass `]` repair the disputed tests exposed).
- Most expensive: the first audit (224k growth), the skeptic (178k), and the first test implementer (175k).
- The implementer's "test disputed" exposed a pre-existing two-pass defect (`[A⏎] [B]`) in an output the run changed; fixing it in the shared merge also repaired the indexer and type-parameter owners.

## Usage

Session `a67251d2-350d-5b98-bd59-6d8cc6472392`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 25 | 103 | 253 | 47.946 | 7.360 | 14.888.606 | 177.725 | 0 | 177.725 | 52.577 | 158.842 |
| spec-author | 1 | af98e7a8e48aede49 | Spec author for #2148 | large | medium | 1 | 29 | 58 | 18.243 | 6.888 | 1.896.691 | 103.879 | 103.879 | 0 | 13.512 | 90.369 |
| spec-author | 2 | a6477aab40a95bee3 | Spec author full draft #2148 | large | medium | 1 | 47 | 94 | 39.462 | 14.687 | 4.061.846 | 120.052 | 120.052 | 0 | 13.504 | 112.948 |
| skeptic | 1 | a9633813041d634a3 | Skeptic for #2148 | large | high | 1 | 58 | 116 | 59.630 | 31.631 | 6.844.319 | 185.510 | 185.510 | 0 | 12.968 | 178.482 |
| spec-author | 3 | ade4b9d332caddf64 | Spec author amendment #2148 | large | medium | 1 | 19 | 38 | 15.387 | 2.422 | 794.745 | 57.340 | 57.340 | 0 | 13.558 | 50.182 |
| test-implementer | 1 | a5ed38f691a6b4c0a | Test implementer for #2148 | large | medium | 1 | 59 | 118 | 57.893 | 16.055 | 6.969.145 | 182.478 | 182.478 | 0 | 13.464 | 175.416 |
| implementer | 1 | a49cc5c89dddcfb9b | Implementer for #2148 | large | medium | 1 | 29 | 58 | 12.866 | 3.539 | 1.640.915 | 170.843 | 170.843 | 0 | 13.471 | 80.617 |
| test-implementer | 2 | ad78b6572c2630510 | Test repair for #2148 | large | medium | 3 | 25 | 50 | 20.668 | 5.679 | 1.229.910 | 65.192 | 65.192 | 0 | 13.642 | 57.307 |
| spec-author | 4 | a013506e323080932 | Change doc test list #2148 | large | medium | 1 | 8 | 16 | 5.376 | 1.356 | 217.733 | 35.268 | 35.268 | 0 | 13.606 | 28.062 |
| implementer | 2 | accb1a4310ac04b41 | Implementer repair #2148 | large | medium | 1 | 22 | 44 | 10.218 | 3.066 | 838.623 | 98.866 | 98.866 | 0 | 13.617 | 46.618 |
| cleaner | 1 | add0d0e63581fbaac | Cleaner for #2148 | medium | low | 1 | 10 | 20 | 3.928 | 103 | 172.340 | 23.960 | 23.960 | 0 | 13.428 | 10.534 |
| spec-checker | 1 | a271ead5d88c644d2 | Spec checker for #2148 | medium | medium | 1 | 12 | 24 | 7.085 | 1.945 | 399.331 | 54.047 | 54.047 | 0 | 12.935 | 41.114 |
| spec-author | 5 | ab2ca8adedbfca93b | Spec repair round 1 #2148 | large | medium | 1 | 23 | 46 | 15.391 | 5.105 | 1.173.068 | 65.506 | 65.506 | 0 | 13.465 | 57.798 |
| spec-checker | 2 | a861ccc18c5a2f597 | Spec checker repair 1 #2148 | medium | medium | 1 | 5 | 10 | 2.020 | 129 | 95.403 | 33.770 | 33.770 | 0 | 12.973 | 20.799 |
| auditor | 1 | a3c36ea034617782b | Auditor for #2148 | large | high | 1 | 59 | 118 | 54.128 | 32.255 | 8.652.179 | 237.201 | 237.201 | 0 | 12.984 | 224.219 |
| spec-author | 6 | a9520be87a3bada92 | Spec repair round 2 #2148 | large | medium | 1 | 26 | 52 | 19.244 | 6.822 | 1.318.030 | 80.857 | 80.857 | 0 | 13.479 | 67.380 |
| test-implementer | 3 | a74e94dc58b571d00 | Test repair round 2 #2148 | large | medium | 1 | 17 | 34 | 11.947 | 2.211 | 732.324 | 59.836 | 59.836 | 0 | 13.584 | 46.254 |
| cleaner | 2 | a6d0c87c8c8292db8 | Cleaner round 2 #2148 | medium | low | 1 | 6 | 12 | 1.987 | 61 | 90.886 | 21.565 | 21.565 | 0 | 13.514 | 8.053 |
| spec-checker | 3 | a7231cabb2591cb96 | Spec checker round 2 #2148 | medium | medium | 1 | 6 | 12 | 2.784 | 382 | 134.690 | 45.551 | 45.551 | 0 | 13.018 | 32.535 |
| auditor | 2 | a04e931ac38161205 | Auditor round 2 #2148 | large | high | 1 | 44 | 88 | 34.923 | 17.387 | 3.899.815 | 132.590 | 132.590 | 0 | 13.057 | 119.535 |
| spec-author | 7 | a655d8de780a84a78 | Spec text cleanup #2148 | large | medium | 1 | 14 | 28 | 6.595 | 1.257 | 361.668 | 29.015 | 29.015 | 0 | 13.482 | 21.933 |
| validator | 1 | a7215a99c63e15ddd | Validator for #2148 | small | low | 2 | 11 | 22 | 3.831 | 478 | 173.825 | 43.770 | 43.770 | 0 | 12.940 | 11.087 |
| issue-manager | 1 | a9311fc21ce30a272 | Issue manager for #2148 | medium | medium | 2 | 9 | 20 | 5.372 | 462 | 261.655 | 41.822 | 41.822 | 0 | 12.957 | 28.867 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 582 | 1.211 | 429.917 | 157.720 | 55.519.617 | 1.802.158 | 1.624.433 | 177.725 |
| medium | 48 | 98 | 23.176 | 3.082 | 1.154.305 | 220.715 | 220.715 | 0 |
| small | 11 | 22 | 3.831 | 478 | 173.825 | 43.770 | 43.770 | 0 |
| **Total** | 641 | 1.331 | 456.924 | 161.280 | 56.847.747 | 2.066.643 | 1.888.918 | 177.725 |

## Decisions taken

23 decisions. Worth the maintainer's eye: decision 13 (a pre-existing two-pass defect fixed in the run because the run changed that output), decisions 17, 19 and 22 (outputs decided by answered patterns — blank line before `]`, the indexer list returning to FMT-BREAK-058, and a modifier or second list behind a lambda's `param:` list), and decision 3 (FMT-STRUCT-029 keeps its "MUST keep one line break" rule although no output depends on it any more).

## Suggestions

- The skeptic and the first audit both found members of "which joins count toward an element spanning lines". The predicate change reused the existing later-joins judgment, which is wider than the requirement text; a spec stated by cause ("every join FMT-BREAK-027 performs") from the first draft would have saved round 2. Spec authors could be asked to state an exclusion by the component that performs it rather than by the shapes the issue names.
- The implementer's run of the whole formatter project caught two older tests the change doc did not list; the test implementer's matrix searched by requirement tag only. Searching existing tests by the construct as well (`coverage-first.md`) would have listed them up front.
