Role: spec checker
Commit: 4413f4d40fe2a63785d8a0f99a6e18981cfba78a
Verdict: consistent

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict, so I had nothing to set aside.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. Change doc: ok. None added, none required (unreached members of the internal `Reihitsu.Core` removed; no requirement or visible output changes).
2. Specs match the diff: ok. The diff removes only members without a production caller and changes no behavior. A whole-word search for the seven removed member names over `src`, `tests`, `sdd/specs`, `sdd/changes`, and `documentation` finds nothing.
3. IDs: ok. `sdd/specs/` and the ledger are untouched.
4. Code owners: ok. No type is added, removed, or renamed, and no spec header is touched.
5. User documentation: ok. No rule page is affected.
6. Open questions: ok. No spec author ran; the skeptic lists no output question; its open follow-ups (`AttachedParts` model, architecture test) are under `Follow-up candidates` in `00-lead.md`, and `HasPrefix` was taken into the run (decision 3).
7. Requirement coverage: ok, architecture run not required by this check (`sdd/specs/` untouched). No requirement is added.
8. Test tags: ok. The test implementer's table lists no requirement, and the added and renamed tests carry no `[Requirement]`. No spec author named examples.
9. Leftovers: ok. The only tracked files under `sdd/work/` are this run's.

`scripts/lane-check.sh bug-fix`: `LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix`.

## Note on a follow-up candidate
Removing `FluentChainAttachedPart` (second candidate in `00-lead.md`) would also touch specs: the type is listed under `Code owners` in `sdd/specs/shared/fluent-chain-layout.md` and in `sdd/specs/README.md`. SHARED-CHAIN-001 describes attached parts as part of the chain model.
