# Run rh5104-comment-kinds

- Issue: thoenissen/Reihitsu#1433 (`agent-filed`: its goals are proposals)
- Branch: `claude/kind-ptolemy-qzksw4`; draft PR: thoenissen/Reihitsu#2441
- Lane: **behavior-change** — the issue changes what RH5104 reports and rewrites RH5104-001 and RH5104-002, so a change doc is due.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Intake check

Run on `main` (1787428) with `scripts/apply-fix.sh --diagnostics-only RH5104`; the script parses with documentation comments on.

- **Q3** — does not hold yet: `void M() { } /// tail` (last member and in front of another member) and `M(); /// tail` inside a body are not reported; neither are the `/** */` twins.
- **Q5** — does not hold yet: the comment in `M($"""⏎{x}⏎""" /* c */);` and in `M($@"a⏎{x}" /* e */);` is not reported.
- **Q6** — superseded, stated in the issue's comment of 2026-10-25 and by RH5104-005 as it stands. Not part of the run.
- The issue's blocker thoenissen/Reihitsu#951 is closed.

## Context

- thoenissen/Reihitsu#1077 (open) records for RH5104 that a `/** */` that documents nothing is an ordinary block comment (P6, from thoenissen/Reihitsu#1117 Q2). SHARED-COMMENT-001 states the same for every comment kind.
- Environment: the .NET 11 SDK is in `~/.dotnet`; the scripts find it.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | `dotnet-install.sh` is unreachable; stop or install otherwise? | SDK 11.0.101 unpacked into `~/.dotnet` from Microsoft's package feed, checksums and signature verified | Same vendor and version, on an allowed host | Environment only | – |

## Follow-up candidates

None yet.

## Next step

Spec author.
