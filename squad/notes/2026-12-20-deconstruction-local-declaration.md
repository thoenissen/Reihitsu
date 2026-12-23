# deconstruction-local-declaration

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issue #1095 |
| Pull request | #2378 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question (shape, batch 1) | Does a mixed deconstruction `(var h, f) = t;` count as a local declaration? | B — yes, declarations are to stand out | No (A recommended) |
| 2 | output question (neighbour, batch 1) | Does a discard-only `var (_, _) = t;` count? | B — yes | No (A recommended) |
| 3 | output question (batch 2) | Empty statement / multi-line comment on the shared line: split like a local declaration statement (FMT-BREAK-006)? | A | Yes |
| 4 | output question (batch 2) | Labeled deconstruction `L: var (b, c) = t;` stays as today? | A | Yes |
| 5 | output question (batch 2) | Add one sentence to the RH5029 and RH5021 rule pages? | A | Yes |

## Cost

Two output-question stops (the spec author's shape question with one neighbour, then the batch before the test implementer). One repair round, from the spec checker (a restated shared definition and a change-doc header), Markdown only. Roles spawned more than once: spec author four times (shape question, full draft as a continuation, amendment after the skeptic, status-only Accepted, repair); test implementer twice (the matrix, then one test call site the implementer's signature change broke); spec checker twice. The most expensive spawns were the test implementer's matrix (about 250 thousand context growth, 16 minutes) and the skeptic. The skeptic found two visible changes through FMT-BREAK-006 the change doc had missed, which cost one spec-author amendment before the second batch. No validator failure.

## Usage

Session `4f9bb2da-9145-5f7a-814c-14961bc1dc8a`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 17 | 70 | 141 | 31.890 | 5.105 | 10.335.918 | 162.718 | 0 | 162.718 | 63.133 | 134.893 | 0:09:30 |
| spec-author | 1 | a8dbdc37b89077dd7 | Spec author for #1095 | large | medium | 2 | 52 | 106 | 46.412 | 18.774 | 4.888.788 | 228.370 | 228.370 | 0 | 15.441 | 129.995 | 0:10:37 |
| skeptic | 1 | ad92ec4e46ad5b807 | Skeptic for #1095 | large | high | 1 | 45 | 90 | 54.255 | 31.592 | 5.237.903 | 182.570 | 182.570 | 0 | 15.063 | 173.952 | 0:08:20 |
| spec-author | 2 | aa8f2292b31f62f14 | Spec author amendment #1095 | large | medium | 1 | 42 | 84 | 33.197 | 12.645 | 3.581.960 | 118.859 | 118.859 | 0 | 15.868 | 109.896 | 0:08:30 |
| test-implementer | 1 | a40d0d16c0afe187a | Test implementer #1095 | large | medium | 1 | 80 | 160 | 84.041 | 26.619 | 13.110.797 | 255.686 | 255.686 | 0 | 15.605 | 246.988 | 0:16:13 |
| implementer | 1 | a033c6f0c1b80df5c | Implementer #1095 | large | medium | 1 | 32 | 64 | 21.743 | 5.044 | 2.302.209 | 98.011 | 98.011 | 0 | 15.686 | 88.170 | 0:06:22 |
| test-implementer | 2 | a8323440f0a29deb7 | Test call-site adaptation | large | medium | 1 | 7 | 14 | 3.081 | 165 | 144.240 | 20.258 | 20.258 | 0 | 15.671 | 11.494 | 0:00:35 |
| cleaner | 1 | a71dd69f1c8605205 | Cleaner #1095 | medium | low | 1 | 6 | 12 | 1.378 | 0 | 93.059 | 20.660 | 20.660 | 0 | 15.527 | 5.135 | 0:01:29 |
| spec-author | 3 | ab00bb93c7419b695 | Change doc status Accepted | large | medium | 1 | 5 | 10 | 2.374 | 100 | 99.743 | 22.322 | 22.322 | 0 | 15.551 | 12.616 | 0:00:18 |
| spec-checker | 1 | a70b7371e6349c342 | Spec checker #1095 | medium | medium | 1 | 10 | 20 | 7.068 | 2.163 | 321.511 | 62.883 | 62.883 | 0 | 15.144 | 47.741 | 0:02:35 |
| spec-author | 4 | a6bc535fe1f2b716b | Spec author repair #1095 | large | medium | 1 | 9 | 18 | 5.305 | 1.328 | 263.807 | 35.312 | 35.312 | 0 | 15.625 | 26.592 | 0:02:18 |
| spec-checker | 2 | a476b27fb753353b5 | Spec checker re-run #1095 | medium | medium | 1 | 5 | 10 | 1.984 | 0 | 103.125 | 22.833 | 22.833 | 0 | 15.105 | 14.174 | 0:01:57 |
| auditor | 1 | ae1da7792134a9b04 | Auditor #1095 | large | high | 1 | 47 | 94 | 38.079 | 20.577 | 5.944.183 | 201.096 | 201.096 | 0 | 15.121 | 185.977 | 0:06:48 |
| validator | 1 | a759efb813b3076ae | Validator #1095 | small | low | 1 | 13 | 26 | 4.108 | 417 | 256.912 | 52.498 | 52.498 | 0 | 15.068 | 12.848 | 0:16:04 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 389 | 781 | 320.377 | 121.949 | 45.909.548 | 1.325.202 | 1.162.484 | 162.718 |
| medium | 21 | 42 | 10.430 | 2.163 | 517.695 | 106.376 | 106.376 | 0 |
| small | 13 | 26 | 4.108 | 417 | 256.912 | 52.498 | 52.498 | 0 |
| **Total** | 423 | 849 | 334.915 | 124.529 | 46.684.155 | 1.484.076 | 1.321.358 | 162.718 |

## Time

Spawn durations (from `scripts/usage.sh`): lead 0:09:30; spec author 0:10:37, 0:08:30, 0:00:18, 0:02:18; skeptic 0:08:20; test implementer 0:16:13, 0:00:35; implementer 0:06:22; cleaner 0:01:29; spec checker 0:02:35, 0:01:57; auditor 0:06:48; validator 0:16:04.

From the timing log:

| Role | Builds (s) | Test runs (s) | Full runs | Focused runs |
|---|---|---|---|---|
| spec author | 0 | 295 | 3 (architecture) | 0 |
| test implementer | 0 | 286 | 1 (architecture) | 11 (core 6, analyzer 4, formatter 1) |
| implementer | 49 | 124 | 1 (architecture) | 3 (core, analyzer, formatter) |
| cleaner | 45 | 25 | 0 | 3 (analyzer, formatter, core) |
| spec checker | 0 | 209 | 2 (architecture) | 0 |
| lead | 45 | 0 | 0 | 0 |
| validator | 38 | 704 | 7 (analyzer, formatter, core, cli, architecture, tooling, playground) | 1 (self-hosting line counts) |

The implementer reported one Debug build and one earlier attempt that ran without the timing-log prefix; they are not in the log. The skeptic and the auditor ran no build or test script.

## Decisions taken

Twelve. The ones the maintainer may want to see: row 2 (a declared discard in a mixed tuple, `(var _, f) = t;`, counts as a declaration, as the answered pattern of Q1 B and Q2 B gives; listed in the PR); row 5 (the skeptic's architecture finding: what counts as a local declaration was decided in three places, now one predicate in `BlankLineSpacingPolicy`, which changed an internal method's signature).

## Suggestions

- The spec author's first draft missed two visible consequences that reach the line-break phase through the shared policy (FMT-BREAK-006); the skeptic found them. A spec author changing a predicate in `Reihitsu.Core` could list every reader of the predicate before writing *Visible output changes*. Evidence: one amendment spawn (0:08:30) and a second question batch item.
- Three architecture-test full runs by the spec author and two by the spec checker for Markdown-only changes cost about 8 minutes; a focused run of the spec-coverage tests may suffice for a spec-only edit.
