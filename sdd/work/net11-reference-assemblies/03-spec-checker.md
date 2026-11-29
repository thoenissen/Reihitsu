Role: spec checker
Commit: 977151b
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 5 (documentation consistent) | `scripts/compile-fixture.sh` line 10 | The header comment still says the fixture project uses "not the .NET 9 reference assemblies of the analyzer tests", which the diff made false. `scripts/README.md` was updated to say both use .NET 11 | implementer |

## Checked
1. Change doc: ok. No behavior a spec covers changes, and none is required.
2. Specs match the diff: ok. The diff touches no `sdd/specs/`.
3. IDs: ok. No requirement changed.
4. Code owners: ok. No spec header is touched.
5. User documentation: finding 1. No rule page is affected, and the `scripts/README.md` text matches the diff.
6. Open questions: ok. The follow-up candidate (`UnionSupport` removal) is recorded under `Follow-up candidates` in `00-lead.md`.
7. Coverage: not applicable, since the diff does not touch `sdd/specs/`; `scripts/lane-check.sh tooling` confirms the lane (no widening). The implementer reported architecture 281 passed.
8. Requirement tags: not applicable. No test was added against a requirement.
9. Leftovers: ok. Only this run's `sdd/work/net11-reference-assemblies/` is present.
