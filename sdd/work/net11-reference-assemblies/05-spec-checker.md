Role: spec checker
Commit: 7cda22d
Verdict: consistent

Round 1 re-check. The prompt carried no intended fix or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

None. Finding 1 of `03-spec-checker.md` is resolved: the `scripts/compile-fixture.sh` header (lines 9-12) now says the analyzer tests compile against the .NET 11 reference assemblies too but reference neither Roslyn nor Reihitsu. That matches `scripts/README.md`, *The fixture compiler*. No `Net90` or `Net110ReferenceAssemblies` reference remains under `tests`, `src`, or `scripts`.

## Checked
1. Change doc: ok. No spec-covered behavior changes.
2. Specs match the diff: ok. The diff touches no `sdd/specs/`.
3. IDs: ok. No requirement changed.
4. Code owners: ok. No spec header is touched.
5. User documentation: ok. No rule page is affected, and the script header and README agree.
6. Open questions: ok. The `UnionSupport` follow-up is under `Follow-up candidates` in `00-lead.md`.
7. Coverage: not applicable, since the diff does not touch `sdd/specs/`. `scripts/lane-check.sh tooling`: confirmed, no widening.
8. Requirement tags: not applicable. No test was added against a requirement.
9. Leftovers: ok. Only this run's `sdd/work/net11-reference-assemblies/` is present.
