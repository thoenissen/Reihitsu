Role: spec checker
Commit: badb5a1
Verdict: findings

Repair round 1. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Finding 1 of `04-spec-checker.md` is answered by 4f18d20: the README paragraph and the comment in `scripts/trace.sh` now match `scripts/trace.sh` and `scripts/lib/dotnet-env.sh` (established by reading; no installation was run).

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `scripts/README.md`, introduction, the IDE0005 paragraph ("`format.sh` and the script apps, which `dotnet run` builds in Debug") | The diff makes `trace.sh` build its app with `dotnet build` and then run it with `dotnet run --no-build`, so `dotnet run` no longer builds the trace app. The build is still the Debug default, and an IDE0005 error still stops the script; only the named builder is wrong. The header comment of `.github/dotnet-coverage.settings.xml` ("through `dotnet run`, which builds each app in Debug") carries the same wording; its conclusion about Debug copies still holds. | implementer |

## Checked
1. Change doc: ok. Tooling diff, no spec, no visible surface, no change doc.
2. Specs match the diff: no spec covers repository scripts; script documentation: finding 1.
3. IDs: ok, no requirement or ledger change.
4. Code owners: ok, no spec header touched.
5. User documentation: ok, no rule page affected.
6. Open questions: ok, no output question; the follow-up, with the installer output, is under `Follow-up candidates` in `00-lead.md`.
7. Coverage and spec consistency: not applicable, the diff does not touch `sdd/specs/`. `scripts/lane-check.sh tooling`: confirmed.
8. Requirement tags: ok, no requirement listed and none tagged (a tool).
9. Left behind: ok, `sdd/work/` holds only `trace-build-output`.

## Tests run
`scripts/test.sh --project tooling --filter "FullyQualifiedName~TraceScriptBuildOutputTests"`: Passed, 3 of 3.
