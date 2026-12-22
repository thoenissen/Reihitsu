# Lead — rh3201-comment-kinds

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1280 (`agent-filed`) |
| Branch | `claude/determined-cerf-gthj2v` |
| Pull request | thoenissen/Reihitsu#2443 |
| Lane | behavior-change |
| Next step | waiting for the maintainer's answers to the shape questions 1 to 4 of `01-spec-author.md` (first batch, asked with the same labels); then continue or respawn the spec author for the full draft |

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

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | The SDK installer's host is not reachable | SDK 11.0.101 taken from Microsoft's package feed and put into `$HOME/.dotnet` | Same official SDK, from a reachable official host | Environment only | — |

## Follow-up candidates

- The RH3201 fix joins a detached `///` comment to a member's documentation (`01-spec-author.md`) — not decided yet.
