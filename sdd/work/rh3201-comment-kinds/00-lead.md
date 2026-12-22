# Lead — rh3201-comment-kinds

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1280 (`agent-filed`) |
| Branch | `claude/determined-cerf-gthj2v` |
| Pull request | thoenissen/Reihitsu#2443 |
| Lane | behavior-change |
| Next step | spec author: full draft from the answers, then skeptic |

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

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | The SDK installer's host is not reachable | SDK 11.0.101 taken from Microsoft's package feed and put into `$HOME/.dotnet` | Same official SDK, from a reachable official host | Environment only | — |
| 2 | Shape questions | Consecutive empty lines of mixed kinds (`// First.` / `/* */` / `//` / `// Second.`) | Neither empty line is reported, as for two empty `//` lines today | Follows answer 1A: both kinds count alike; list it in the PR's review notes | Answered pattern 1A | — |
| 3 | Spec | Reference SHARED-COMMENT-001 for what documents a declaration | Yes, under `Uses` | One statement of the rule | Spec wording | — |

## Follow-up candidates

- The RH3201 fix joins a detached `///` comment to a member's documentation (`01-spec-author.md`) — not decided yet.
