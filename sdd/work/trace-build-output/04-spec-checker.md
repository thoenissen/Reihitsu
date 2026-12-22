Role: spec checker
Commit: 07a371f
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `scripts/README.md`, *Formatter pipeline trace*, the added paragraph ("Standard output carries only what the trace itself prints there") | Not true when no .NET 11 SDK is present and `--no-install` is absent: `trace.sh` calls `reihitsu_ensure_dotnet --quiet`, and `scripts/lib/dotnet-env.sh` prints "dotnet: no .NET 11 SDK found, installing channel ..." on standard output regardless of `--quiet`, then runs `dotnet-install.sh` without redirecting its standard output. Established by reading both scripts; no installation was run. | implementer |

## Checked
1. Change doc: ok. Tooling diff, no spec, no visible surface, no change doc.
2. Specs match the diff: no spec covers repository scripts (`cli/reihitsu-format.md` excludes `trace.sh` as a non-goal); script documentation: finding 1.
3. IDs: ok, no requirement or ledger change.
4. Code owners: ok, no spec header touched.
5. User documentation: ok, no rule page affected.
6. Open questions: ok, no output question; the seven other wrappers are under `Follow-up candidates` in `00-lead.md`.
7. Coverage and spec consistency: not applicable, the diff does not touch `sdd/specs/`.
8. Requirement tags: ok, the test table lists no requirement and the new tests carry none (a tool).
9. Left behind: ok, `sdd/work/` holds only `trace-build-output`.
