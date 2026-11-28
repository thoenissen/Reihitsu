Role: spec checker
Commit: fc7d70a
Verdict: consistent

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| - | - | - | None | - |

## Checked
1. Change doc: ok, none required (tooling script and its README only; no intended behavior of a spec'd surface changes).
2. Specs match the diff: ok, the diff touches no `sdd/specs/` file and no spec covers `scripts/usage.sh`; `scripts/README.md` and the script's header comment describe the new columns and `--json` fields as the diff implements them.
3. IDs: ok, no requirement added, changed, or retired.
4. Code owners: ok, no spec header touched; no architecture run needed.
5. User documentation: ok, no rule page affected.
6. Open questions: ok, no handover carries one; `00-lead.md` lists none.
7. Requirements covered: ok, the diff does not touch `sdd/specs/`, so the architecture run is not required.
8. Test tags: ok, the diff adds no test.
9. Left behind: ok, `sdd/work/` holds only `usage-first-context`.
