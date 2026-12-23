Role: spec checker
Commit: 5773219
Verdict: #1349: consistent; #1710: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#1349

### Findings

_None._

### Checked

1. Change doc: ok. `sdd/changes/2026-12/rh8306-indexers-partial-parts.md` is required (RH8306-001 to -004 changed), `Accepted`, has `Visible output changes` and no task list; indexer diagnostics, title and message, rule page, and README row are listed, with answers 1A and 2A under `Decisions`.
2. Specs match the diff: ok. Indexer registration and the `bool`/`bool?` exception on indexers are stated by RH8306-001 to -004; title and message match between resources, spec title, analyzer class comment, rule page heading, and README row.
3. IDs: ok. No ID added, retired, or removed; ledger unchanged.
4. Code owners: ok. No owner added, renamed, or removed; `SpecConsistencyTests` is part of the architecture run below.
5. User documentation: ok. `documentation/rules/RH8306.md` states what RH8306-001 to -003 state, has no formatter mention, no corner-case note, keeps the footer; the rule has no code fix, so no `Correction` output to compare.
6. Open questions: ok. Questions 1 and 2 are answered (`00-lead.md`, `Maintainer answers`); no later output question in the spec author's or skeptic's handovers.
7. Coverage: ok, see *Whole run*.
8. Tags: ok. Attributes of the new indexer tests match the test implementer's table; RH8306-001 to -004 are each tagged on new indexer tests.

## thoenissen/Reihitsu#1710

### Findings

_None._

### Checked

1. Change doc: ok. The same doc covers the per-part judgment (RH8306-001, -004, SHARED-DIAG-004, SHARED-DIAG-012), with answer 3A under `Decisions`.
2. Specs match the diff: ok. The removed one-diagnostic-per-member branch is matched by RH8306-001 and -004 and SHARED-DIAG-004; no remaining spec text says RH8306 reports a partial member once or uses SHARED-DIAG-012; `Uses` of RH8306 and `shared/diagnostics.md` follow.
3. IDs: ok. None added or removed.
4. Code owners: ok. `PartialMemberUtilities` stays an owner of `shared/diagnostics.md`; other rules still use SHARED-DIAG-012.
5. User documentation: ok. The rule page does not mention partial members (corner case).
6. Open questions: ok. Question 3 is answered.
7. Coverage: ok, see *Whole run*.
8. Tags: ok. Attributes of the new and retagged partial tests match the table; SHARED-DIAG-004 and SHARED-DIAG-001 are tagged. The two renamed tests and four retagged tests no longer carry SHARED-DIAG-012.

## Whole run

- Check 7: `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367`.
- Check 9: ok. `sdd/work/` holds only `issues-1349-1710-rh8306/`.
- Lane: `scripts/lane-check.sh behavior-change`: `confirmed — claimed behavior-change, diff needs behavior-change`.
- Follow-up candidates: none new. The `register` candidate already in `00-lead.md` (two private `bool`/`bool?` checks) is unchanged.
