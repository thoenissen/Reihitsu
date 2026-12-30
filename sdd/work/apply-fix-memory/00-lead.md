# apply-fix-memory

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2493, `agent-filed`: its goals are proposals |
| Branch | `claude/hopeful-ptolemy-8pcyep` (designated by the session) |
| Pull request | thoenissen/Reihitsu#2547 (draft) |
| Lane | tooling |
| Roles run | test implementer, implementer, cleaner, spec checker, auditor, validator |
| Roles skipped | spec author, skeptic: not part of the tooling lane |

Lane reason: the issue names only `scripts/` and `src/Reihitsu.Tooling/`, which the lane check classifies as tooling, and no shipped surface.

## Intake check

The goal does not hold on `main` (b670827). 200 fixtures of about 18 lines each (one class, one documented property, one documented method) in a directory outside the repository, `scripts/apply-fix.sh --diagnostics-only RH8302 <dir>`, 4 cores, 16 GB, nothing next to it, app already built. Peak is the largest `VmHWM` of the app process, sampled every 100 ms.

| Fixtures | Peak of the app process | Wall time with build | Exit | Summary line |
|---|---|---|---|---|
| 1 | about 200 MB of machine memory for the whole script (process not caught by itself) | 3.5 s | 0 | present |
| 200 | 10.3 GB and 11.4 GB (two runs) | 20 s, 19 s | 0 | `200 fixture(s) x 2 endings — 0 diagnostic(s), 400 no-diagnostic` |

The issue reports 5.3 GB for 100 and 6.2 GB for 199; the numbers vary with the machine and the fixtures. The cause was not looked for.

The issue names diagnostics-only mode alone; the code-fix mode runs in the same command and belongs to the check.

## Maintainer comments

Both issue comments carry the agent footer (triage, milestone); neither is a clarification.

## State

Audit passed at 18eac251ef1280e705e94c76c75c5594f8731e81. Next: validator, then publish.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | implementer | The runner's copy of the host reference set stays although the run changes it | Keep the copy; add a sighting to the register entry `trusted-platform-reference-set-copies` and correct its `Output today` | One set needs a shared place outside the test projects, which is not a small adjacent fix | Tooling only | the note's commit |

## Follow-up candidates

- `register`: a sighting for `trusted-platform-reference-set-copies` (cleanup). Named by the lead.
