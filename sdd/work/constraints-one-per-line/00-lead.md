# Lead: constraints-one-per-line

- Run: thoenissen/Reihitsu#1637 (`agent-filed`: its goals are proposals), milestone 1.12.0. Started by the coordinator session (`@parent`).
- Branch: `claude/issue-1637-constraints-one-per-line`; pull request #2592 (draft, claim).
- Lane: behavior change (a new rule with a code fix). Roles: all of the lane; none skipped.
- Intake check: the issue asks for a diagnostic that does not exist, so no script runs its input against the rule and the skeptic keeps the premise check. Observed on `main` at bbc7731 with `scripts/format.sh`: the issue's input becomes the issue's desired output, and a comma that starts a line moves to the end of the line in front of it. The only rule page that deals with constraint clauses is RH5110 (the position of `where`).
- Context: an issue comment (agent text) says this run is separate from thoenissen/Reihitsu#1638 (spacing of the clause's colon, open as pull request #2590) and starts after thoenissen/Reihitsu#1159, which is merged (#2587: RH5126, RH5127). thoenissen/Reihitsu#1631 is closed, so FMT-BREAK-037 and FMT-INDENT-032 exist.
- Next free rule ID on `main`: RH5128 (provisional; the numbers come from the coordinator before the test implementer starts).

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

- `01-spec-author.md`: a wrapped type parameter list is reported by no rule (no damage, no corpus hit) -> `register`.

## State

- Done: claim, intake check, shape questions (`01-spec-author.md`).
- Waiting: output questions 1 to 6 of `01-spec-author.md`, asked of the maintainer in the chat under the same numbers and labels; recommended are 1A, 2A, 3A, 4A, 5A, 6A. No role runs until the maintainer answers.
- Next: record the answers, then the spec author writes the full draft.
