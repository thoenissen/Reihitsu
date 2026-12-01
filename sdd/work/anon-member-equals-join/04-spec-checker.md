Role: spec checker
Commit: 22b03ea1d56f2fb0c9f324cb3f61f98a38dfb97f
Verdict: consistent

My prompt carried no intended fix or hoped-for verdict to ignore.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None_ | | | | |

## Checked
1. Change doc: ok. No intended behavior changes; none required (decision 2 in `00-lead.md`).
2. Specs match the diff: ok. The diff touches no spec; FMT-BREAK-016, FMT-BREAK-021, FMT-BREAK-030, and FMT-UNSUP-017 already state the behavior the tests pin.
3. IDs: ok. No new ID; all four exist in `sdd/specs/requirement-ids.txt`.
4. Code owners: ok. No spec header touched.
5. User documentation: ok. No rule page affected.
6. Open questions: ok. The skeptic and the test implementer list none; no follow-up candidates.
7. Coverage and consistency: ok. The diff does not touch `sdd/specs/`, so the architecture run is not required. `scripts/lane-check.sh tests`: "LANE CHECK: confirmed — claimed tests, diff needs tests".
8. Test tags: ok. Every new test method carries its requirements as the `Tests` table lists them (016/021, 016/030, 016, 016/021, 016); the two new `#pragma` rows sit in the existing `EveryRowOfTheTableIsUnsupported` test, already tagged FMT-UNSUP-017. No spec author named examples.
9. Nothing left behind: ok. `sdd/work/` holds only `anon-member-equals-join`, which the lead deletes before publishing.
