Role: spec checker
Commit: 729655d
Verdict: #1475: consistent; #1740: consistent

My prompt named no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

## thoenissen/Reihitsu#1475

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| – | – | – | None | – |

### Checked
1 ok (no spec touched, no intended behavior changed, no change doc needed). 2 ok (no spec names `ShiftContinuationExteriorMarkers`; `rg` over the tree outside `sdd/work` finds no reference). 3 ok (no ID touched). 4 ok (no spec header touched). 5 ok (no rule page affected). 6 ok (no output questions in the skeptic's handover). 7 ok (the diff touches no `sdd/specs/`, so the architecture run is not required; the deleted test carried no `[Requirement]` tag). 8 ok (the diff adds no test). 9 ok (only this run's `sdd/work/` is present; the lead deletes it before publishing).

## thoenissen/Reihitsu#1740

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| – | – | – | None | – |

### Checked
1 ok. 2 ok (no spec names `OrderUsings` or `OrderSubset`; `rg` finds no reference). 3 ok. 4 ok. 5 ok. 6 ok. 7 ok (the retargeted test is untagged, and no `Requirement` line appears in the test diff). 8 ok (no test added or newly tagged). 9 ok.

## Whole run
`scripts/lane-check.sh bug-fix`: "LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix". The follow-up candidates (six further uncalled Core statics) are under `Follow-up candidates` in `00-lead.md` and not written into any spec.
