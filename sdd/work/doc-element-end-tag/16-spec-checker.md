Role: spec checker
Commit: fa99e59
Verdict: consistent

Scope: the repair of the two findings of 14-spec-checker.md alone (9a51e2a, with 15-spec-author.md). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings

_None._ Both findings of 14-spec-checker.md are repaired.

- Finding 1: the `Why:` of RH8305-002 states the count the analyzer makes (line of the start tag's start to line of the end tag's start) and no longer claims a required shape for every summary on three lines. The candidate stands in 00-lead.md under *Follow-up candidates* as `register`.
- Finding 2: change doc item 11 lists the kept `///`. It has no *Decisions* entry and needs none: it restores the unchanged FMT-DOC-011 and rests on no maintainer answer.

## Checked

1. Change doc: `Accepted`, item 11 present, no plan added; no new maintainer answer due (above). Item 9's list with item 11 holds under SHARED-FIX-007.
2. Specs match the diff: ok. Item 11's *Before* equals the `scripts/format.sh` output of c0c1e29 and its *After* that of the branch, apart from the final line break. `scripts/apply-fix.sh` RH8305 and RH8307, LF and CRLF, drop the `///` on c0c1e29 and keep it on the branch as the item says; `/// <remarks>/// Only line.</remarks>` stays on both. Further shapes (`////`, a space before `///`, a nested `<para>`) also lose text on c0c1e29 and keep it on the branch, within what the item states.
3. IDs: ok, no ID touched.
4. Code owners: ok, no header touched; `SpecConsistencyTests` passes in the run of check 7.
5. User documentation: ok, no rule page touched.
6. Open questions: ok, 15-spec-author.md raises none.
7. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368". No requirement added.
8. Tags: not affected, no test touched.
9. `sdd/work/`: only this run's folder.
