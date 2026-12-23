# Lead — rh3201-comment-kinds

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1280 (`agent-filed`) |
| Branch | `claude/determined-cerf-gthj2v` |
| Pull request | thoenissen/Reihitsu#2443 |
| Lane | behavior-change |
| Next step | repair round 2 of 3, finding 3 of `15-auditor.md`: test implementer (16), implementer (17), cleaner (18), spec checker (19), auditor on the repair (20), validator (21), publish |
| Audited | c5fb100: findings 1 and 2 closed, finding 3 new; repair round 2 of 3 running |

## Lane

The issue asks for a changed set of diagnostics of RH3201 and leaves output questions open, so the run claims `behavior-change` from the start. Every role of the lane runs; none is skipped.

## Intake check (`scripts/apply-fix.sh RH3201`, LF and CRLF, on `main` 1787428)

| Input of the issue | Output on `main` | The issue's text after the arrow |
|---|---|---|
| empty `//` between a `/* First. */` line and a `// Second.` line | reported, line removed | reported and removed |
| `/* */` line between two `//` lines | reported, line removed | reported and removed |
| `// First.` / `//` / `/// Second.` in a method | reported, line removed | reported |
| `int _a; //` with a `//` line above and below | not reported | not reported |
| `int _a; //` without `//` lines around it (neighbour) | reported, comment removed | — |

Read literally, the issue expects what `main` already does. Its reasons say the opposite: P13 (every ordinary comment kind counts alike), P6 (a `///` that documents nothing is an ordinary comment), and P11 (only a stand-alone empty comment is a paragraph break). thoenissen/Reihitsu#1235, Q1, Q5, and Q6, from which the issue was filed, lists the same outputs as the wrong "real output". That issue's decision comment carries the agent footer and is no maintainer clarification; for Q6 it also contradicts itself. No maintainer answer in the maintainer's own words decides the outputs, so they are output questions.

## Maintainer answers

First batch, the shape questions of `01-spec-author.md` with the same labels. The maintainer chose every recommended option: 1A, 2A, 3A, 4A.

- **1A** — `//` and `/* */` count alike, both as the empty line and as the lines around it; an empty comment line between two such lines is not reported.
- **2A** — a neighbouring comment that spans several lines counts too, unless it shares its last line with code.
- **3A** — a `///` or `/** */` comment that documents nothing counts as an ordinary comment; one that documents a declaration does not.
- **4A** — an empty `//` behind code or behind another comment is reported, also between two `//` lines, and the fix removes it.

The boundary blocks shown with each question were part of what was answered. The question said for 1A that both kinds count alike; the author's handover lists consecutive empty lines of mixed kinds under *Internal choices*.

Second batch. The maintainer chose every recommended option.

- **1A** (as worded in `03-skeptic.md`) — an empty line next to a comment that starts behind code is reported, as today.
- **2A** (`02-spec-author.md`) — a line that holds nothing but empty comments, each starting and ending on it, counts as an empty line; between comment lines none of them is reported.
- **3A** (`03-skeptic.md`) — rule page: "An empty comment line between two other comment lines is a paragraph break and is not reported, unless one of the two belongs to the documentation comment of a declaration."

Third batch (finding 1 of `09-auditor.md`). The maintainer delegated the choice to the lead's recommendation, and asked not to be asked again in this run: further output questions are decided by the lead's recommendation and listed in the PR's review notes.

- **A** — where an empty multi-line comment stands between comment lines and only empty comments that start and end on its last line follow it there, only the multi-line comment is reported; the comments behind it are the paragraph break that is left once it is gone. This holds for `/* */` and `//` alike. Fix All and the single fixes then give the same result. It adds to the second batch's 2A. Shown boundary, unchanged from today, all empty comments reported: `/* */` in front of the multi-line comment on its first line; a comment with text behind them on the last line; code in front of the multi-line comment; a line above or below that is no comment line of the block; and a multi-line comment alone is reported.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | The SDK installer's host is not reachable | SDK 11.0.101 taken from Microsoft's package feed and put into `$HOME/.dotnet` | Same official SDK, from a reachable official host | Environment only | — |
| 2 | Shape questions | Consecutive empty lines of mixed kinds (`// First.` / `/* */` / `//` / `// Second.`) | Neither empty line is reported, as for two empty `//` lines today | Follows answer 1A: both kinds count alike; list it in the PR's review notes | Answered pattern 1A | — |
| 3 | Spec | Reference SHARED-COMMENT-001 for what documents a declaration | Yes, under `Uses` | One statement of the rule | Spec wording | — |
| 4 | Skeptic | Which *Internal choices* of `03-skeptic.md` to take | All six: one statement of the boundary, by its cause; the same-line gap closed; the reach of `Uses SHARED-COMMENT-001` limited; one tag moved; the change doc completed | Each is right on the evidence there | No output changes; the added change-doc entries follow 1A, 2A, decision 2 | — |
| 5 | Skeptic | `_b` of question 1 in `02-spec-author.md` | Not asked: reported, as today | 2A names it: the comment shares its last line with code | Answered by 2A | — |
| 6 | Spec | Several comments on a neighbouring line without code; an empty `//` behind a directive; an empty multi-line `/* */` as a neighbour; runs of empty comments at a block's edge | As the change doc and input 4 of `03-skeptic.md` state | Follow 1A, 4A, 2A, and 1A with decision 2; list them in the PR's review notes | Answered patterns | — |
| 7 | Spec amendment | Question 1 of `04-spec-author.md`: an empty line below a second comment that follows a comment behind code | A: reported, as today | The reason of the second batch's 1A (the formatter writes a blank line there, after which the `//` is reported) gives exactly this output; list it in the PR's review notes | Answered pattern, second batch 1A | — |
| 8 | Spec amendment | `/* */ /** */` on one line between comment lines | The `/* */` stays reported, as today | 2A names empty comments only, and the unchanged definition excludes `/** */` | Answered by 2A and an unchanged non-goal | — |
| 9 | Tests | `/*` line break `*/ /* */` between comment lines: one single fix leaves the second comment as a paragraph break, Fix All removes both | Keep; no change; name it in the PR's review notes | `*/ //` in that place behaves this way on `main`; 2A decides that both are reported, and each single result follows from the spec | Both outputs are decided by 2A | — |
| 11 | Audit | Decision 9 | Withdrawn: asked as an output question | A result that contradicts the unchanged SHARED-FIX-002 is not the lead's to keep | It is in question | — |
| 12 | Audit | Finding 2, quadratic analysis | Repair in round 1, with cost tests | Introduced by this run | No output changes | — |
| 13 | Repair 1 | `/* */`, then an empty multi-line comment, then `/* */` | The last comment is not reported, as `10-spec-author.md` recommends | Its reason is the third answer's, and reporting it breaks SHARED-FIX-002; list it in the PR's review notes | Decided on the recommendation, as the maintainer asked (third batch) | 6eb803d |
| 14 | Repair 1 | Several empty multi-line comments in a row | Taken together; the empty comments behind the last one are not reported | Follows the third answer's reason; list it in the PR's review notes | Answered pattern | 6eb803d |
| 15 | Repair 2 | Finding 3 of `15-auditor.md` | Repaired, with a test; the row `14-spec-checker.md` notes as missing is added with it | PR-introduced, brings the code back to RH3201-002 | The spec decides the output | — |
| 10 | Implementation | A new analyzer-only type and a split of the shared `IsDocumentingComment` with other consumers | Accepted; the auditor judges the design and the size | It implements the issue's own change, runs in analysis code only, and keeps one owner for the documentation rule; the consumers' tests pass | The consumers' output does not change | 5fb66d0 |

## Follow-up candidates

- The RH3201 fix joins a detached `///` comment to a member's documentation (`01-spec-author.md`, `03-skeptic.md`) — `register`: no text is dropped, the result compiles, no corpus hit.
